#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ViroLab.Pasteurizador.Simulator;

namespace ViroLab.Pasteurizador.EditorTools
{
    /// Construye el Dashboard del simulador HTST como Canvas WorldSpace
    /// hijo del GameObject "Simulador" (el TV en la pared). Reproduce el
    /// layout de web/index.html con tiles HUD cibernéticos: topbar de
    /// lecturas, secuencia de 6 pasos LED, válvulas FDV, botones de
    /// control, sliders de target/flow, métricas de lote.
    public static class PasteurizerSimDashboardBuilder
    {
        private const string TvName = "Simulador";

        // ---- paleta HUD ----
        private static readonly Color CBgDark   = new Color(0.04f, 0.06f, 0.10f, 0.95f);
        private static readonly Color CTile     = new Color(0.07f, 0.10f, 0.14f, 0.85f);
        private static readonly Color CTileEdge = new Color(0.00f, 0.55f, 0.85f, 0.65f);
        private static readonly Color CCyan     = new Color(0.00f, 0.88f, 1.00f, 1.00f);
        private static readonly Color CTextHi   = new Color(0.92f, 0.96f, 1.00f, 1.00f);
        private static readonly Color CTextLo   = new Color(0.62f, 0.75f, 0.85f, 1.00f);
        private static readonly Color CTextDim  = new Color(0.45f, 0.55f, 0.65f, 1.00f);

        // ---- BOTONES (bloque D1) ----
        // El objeto del boton lleva el BORDE y el relleno va en un hijo. El motivo
        // es que el tinte de pulsacion de Unity se escribe sobre el targetGraphic,
        // y el Dashboard escribe el color de estado cada fotograma: cuando los dos
        // caen sobre la misma imagen, el estado pisa al tinte y pulsar no se nota.
        // Separados, el borde dice en que estado esta y el relleno responde al dedo.
        private static readonly Color CBtnRelleno = new Color(0.16f, 0.21f, 0.28f, 1.00f);
        private static readonly Color CBtnBorde   = new Color(0.33f, 0.50f, 0.62f, 1.00f);
        private const float GrosorDelBorde = 4f;   // unidades de canvas; 1 u = 1,8 mm
        // Los dos valores que el Dashboard reaplica en Awake y en Start. Si no
        // coinciden con los suyos, el editor ensena una cosa y corre otra.
        private const int LetraDelBoton = 18;      // = minFontSize del Dashboard
        private const float AltoDeCelda = 54f;     // = altoBotonUnaColumna

        // ---- layout (en unidades de canvas) ----
        // Canvas total 1600x900 (16:9 TV), scale 0.0018 -> 2.88m x 1.62m
        private const float CanvasW = 1600f;
        private const float CanvasH = 900f;

        // COLOCACION EN LA ESCENA
        // Estos tres valores estaban ajustados a mano en Escena 1.unity y se
        // perdieron al regenerar el tablero el 30 de noviembre de 2026: con la
        // escala de fabrica (0,001), sin giro y con Z negativo, el tablero quedaba
        // plano contra el muro del fondo y medio metro por detras de el, de modo
        // que lo atravesaba. Quedan aqui para que sobrevivan a la proxima
        // regeneracion, que es lo que no ocurrio esta vez.
        //
        // El giro de 90 grados en Y es lo que lo pone de cara al estudiante: los
        // ejes locales del objeto 'Simulador' no miran hacia la sala.
        private const float WorldScale = 0.0018f;
        private static readonly Vector3 PosicionLocal = new Vector3(-0.1f, 0.4f, 0.45f);
        private static readonly Vector3 GiroLocal     = new Vector3(0f, 90f, 0f);

        // Para dejar cableado el paso del reto 3; ver RecablearElPasoDelReto3.
        private const string NombreDelGuionDelReto3 = "Guion_Reto3";
        private const int PasoDelReto3AlEmpezar = 1;

        [MenuItem("Viroo/Pasteurizador HTST/13. Crear Dashboard Simulador en el TV", priority = 130)]
        public static void Build()
        {
            // CHECK 1: NO debe estar en Play mode (los cambios se pierden al salir)
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Pasteurizador HTST",
                    "⚠️ Estás en PLAY MODE.\n\n" +
                    "Salí de Play (pulsá el botón Play arriba para detenerlo) y\n" +
                    "después ejecutá este menú de nuevo. Los cambios hechos en\n" +
                    "Play se PIERDEN al salir.",
                    "OK, salgo de Play");
                return;
            }

            var tv = GameObject.Find(TvName);
            if (tv == null)
            {
                EditorUtility.DisplayDialog("Pasteurizador HTST",
                    $"No encontré GameObject '{TvName}' en escena.\n" +
                    "Seleccioná el TV de Smart led TV y renombralo a 'Simulador' o\n" +
                    "modificá la constante TvName en el script.", "OK");
                return;
            }

            // Borrar dashboard previo (idempotente)
            var existing = tv.transform.Find("_SimDashboard");
            if (existing != null)
            {
                Debug.Log($"<color=yellow>[SimDashboard]</color> Borrando _SimDashboard previo...");
                Object.DestroyImmediate(existing.gameObject);
            }
            Debug.Log("<color=cyan>[SimDashboard]</color> Construyendo dashboard nuevo " +
                      "(una columna de botones, español)...");

            // Asegurar el engine en el TV (necesario para que el Dashboard.engine != null)
            var engine = tv.GetComponent<PasteurizerSimEngine>();
            if (engine == null) engine = Undo.AddComponent<PasteurizerSimEngine>(tv);

            // Crear el Canvas hijo
            var canvasGO = new GameObject("_SimDashboard",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(PasteurizerSimDashboard));
            canvasGO.transform.SetParent(tv.transform, false);
            var rt = (RectTransform)canvasGO.transform;
            rt.sizeDelta = new Vector2(CanvasW, CanvasH);
            rt.pivot = new Vector2(0.5f, 0.5f);
            // Colocacion medida en la escena; ver el comentario de PosicionLocal.
            rt.anchoredPosition3D = PosicionLocal;
            rt.localRotation = Quaternion.Euler(GiroLocal);
            rt.localScale = Vector3.one * WorldScale;

            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var cam = Camera.main;
            if (cam == null && Camera.allCameras.Length > 0) cam = Camera.allCameras[0];
            canvas.worldCamera = cam;

            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            // Fondo negro semitransparente full
            var bg = AddImage(canvasGO.transform, "Background", CBgDark);
            Stretch(bg.rectTransform);

            // ----------------------------------------------------------------
            // FRANJA DEL PARTICIPANTE (sobre la topbar)
            // ----------------------------------------------------------------
            // Dos lineas finas que no estorban las lecturas: a la izquierda, de
            // quien es este tablero; a la derecha, como va el grupo. Nacen de la
            // nota 8 de la auditoria, y del hallazgo de que el simulador no esta
            // en red: los cuatro visores tienen los botones vivos a la vez y
            // seguramente nadie lo sabia.
            var franja = NewContainer(canvasGO.transform, "FranjaParticipante",
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0.5f, 1),
                new Vector2(0, -4), new Vector2(-20, 26));

            var duenoLbl = AddText(franja, "Dueno", "Este tablero es tuyo",
                                   15, CCyan, TextAlignmentOptions.Left);
            duenoLbl.rectTransform.anchorMin = new Vector2(0, 0);
            duenoLbl.rectTransform.anchorMax = new Vector2(0.5f, 1);
            duenoLbl.rectTransform.offsetMin = new Vector2(12, 0);
            duenoLbl.rectTransform.offsetMax = Vector2.zero;

            var lotesLbl = AddText(franja, "Lotes", "",
                                   15, CTextLo, TextAlignmentOptions.Right);
            lotesLbl.rectTransform.anchorMin = new Vector2(0.5f, 0);
            lotesLbl.rectTransform.anchorMax = new Vector2(1, 1);
            lotesLbl.rectTransform.offsetMin = Vector2.zero;
            lotesLbl.rectTransform.offsetMax = new Vector2(-12, 0);

            // ----------------------------------------------------------------
            // TOPBAR (alto 160px)
            // ----------------------------------------------------------------
            // Baja 26 px para dejar sitio a la franja de arriba.
            var topbar = NewContainer(canvasGO.transform, "TopBar",
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0.5f, 1),
                new Vector2(0, -36), new Vector2(-20, 160));

            // Tile 1: Temp Calentamiento (grande)
            var (tile1, _) = BuildTile(topbar, "TileTempCal", "TEMP. CALENTAMIENTO",
                new Vector2(0, 0), new Vector2(0.20f, 1));
            var heatDisplay = AddText(tile1, "HeatDisplay", "0.0 °C", 48, CCyan, TextAlignmentOptions.Center);
            heatDisplay.fontStyle = FontStyles.Bold;
            Stretch(heatDisplay.rectTransform, new Vector4(8, 8, -8, -30));

            // Tile 2: Secuencia (6 pasos)
            var (tile2, _) = BuildTile(topbar, "TileSeq", "SECUENCIA",
                new Vector2(0.205f, 0), new Vector2(0.45f, 1));
            var stepRow = NewContainer(tile2, "Steps",
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(0.5f, 0.5f),
                new Vector2(0, -8), new Vector2(-16, -38));
            var hlg = stepRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4; hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;
            string[] stepNames = { "Start", "Llenado", "Calefactor", "Refrig.", "B.Prod.", "Válido" };
            var dots = new Image[6];
            var lbls = new TMP_Text[6];
            for (int i = 0; i < 6; i++)
            {
                var col = NewContainer(stepRow, $"Step{i+1}",
                    Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero);
                var vlg = col.gameObject.AddComponent<VerticalLayoutGroup>();
                vlg.spacing = 2; vlg.childAlignment = TextAnchor.MiddleCenter;
                var dot = AddImage(col, "Dot", CTextDim);
                dot.rectTransform.sizeDelta = new Vector2(16, 16);
                var le = dot.gameObject.AddComponent<LayoutElement>();
                le.preferredWidth = 16; le.preferredHeight = 16;
                var lbl = AddText(col, "Lbl", stepNames[i], 16, CTextHi, TextAlignmentOptions.Center);
                var le2 = lbl.gameObject.AddComponent<LayoutElement>();
                le2.preferredHeight = 14;
                dots[i] = dot;
                lbls[i] = lbl;
            }

            // Tile 3: Lecturas (6 kv)
            var (tile3, _) = BuildTile(topbar, "TileReads", "LECTURAS",
                new Vector2(0.455f, 0), new Vector2(0.70f, 1));
            var (heatTempT, holdTempT, outTempT, holdTimeT, psiT, pulmonLvlT)
                = BuildKVGrid6(tile3,
                    ("T.Cal", "20.0 C"), ("T.Ret", "20.0 C"),
                    ("T.Sal", "10.0 C"), ("t.Ret", "0.0 s"),
                    ("PSI",   "0"),      ("Pulm.", "80 %"));

            // Tile 4: Válvulas (3 kv) + Trap
            var (tile4, _) = BuildTile(topbar, "TileValves", "VÁLVULAS",
                new Vector2(0.705f, 0), new Vector2(0.85f, 1));
            var (vProdT, vRetT, vDesT, trapT) = BuildKVGrid4(tile4,
                ("Prod.", "CERR"), ("Retor.", "CERR"), ("Desv.", "CERR"), ("Trap", "CERR"));

            // Tile 5: Estado (alarma + CIP)
            var (tile5, _) = BuildTile(topbar, "TileStatus", "ESTADO",
                new Vector2(0.855f, 0), new Vector2(1f, 1));
            var alarmT = AddText(tile5, "AlarmTxt", "OK", 28,
                new Color(0.20f, 0.92f, 0.55f), TextAlignmentOptions.Center);
            alarmT.fontStyle = FontStyles.Bold;
            alarmT.rectTransform.anchorMin = new Vector2(0, 0.5f);
            alarmT.rectTransform.anchorMax = new Vector2(1, 1);
            alarmT.rectTransform.offsetMin = new Vector2(4, -36);
            alarmT.rectTransform.offsetMax = new Vector2(-4, -4);
            var cipT = AddText(tile5, "CipTxt", "N/A", 16, CTextLo, TextAlignmentOptions.Center);
            cipT.rectTransform.anchorMin = new Vector2(0, 0);
            cipT.rectTransform.anchorMax = new Vector2(1, 0.5f);
            cipT.rectTransform.offsetMin = new Vector2(4, 4);
            cipT.rectTransform.offsetMax = new Vector2(-4, -4);

            // ----------------------------------------------------------------
            // PANEL CONTROL (izquierda, ancho 280px, debajo topbar)
            // ----------------------------------------------------------------
            var panel = NewContainer(canvasGO.transform, "PanelControl",
                new Vector2(0, 0), new Vector2(0, 1),
                new Vector2(0, 0.5f),
                new Vector2(10, 0), new Vector2(280, -180));
            // ajustamos top
            var panelRT = panel;
            panelRT.anchorMin = new Vector2(0, 0); panelRT.anchorMax = new Vector2(0, 1);
            panelRT.pivot = new Vector2(0, 1);
            panelRT.offsetMin = new Vector2(10, 10);
            panelRT.offsetMax = new Vector2(280, -180);
            panelRT.anchoredPosition = new Vector2(10, -180);

            var panelBg = AddImage(panel, "Bg", CTile);
            Stretch(panelBg.rectTransform);
            var panelTitle = AddText(panel, "Title", "CONTROL", 23, CCyan, TextAlignmentOptions.Center);
            panelTitle.fontStyle = FontStyles.Bold;
            panelTitle.rectTransform.anchorMin = new Vector2(0, 1);
            panelTitle.rectTransform.anchorMax = new Vector2(1, 1);
            panelTitle.rectTransform.offsetMin = new Vector2(8, -32);
            panelTitle.rectTransform.offsetMax = new Vector2(-8, -8);

            // ===== BOTÓN GRANDE "ENERGÍA" arriba (full width, destacado) =====
            var energyArea = NewContainer(panel, "EnergyArea",
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0.5f, 1),
                new Vector2(0, -36), new Vector2(-16, 0));
            energyArea.sizeDelta = new Vector2(-16, 44);
            var energyBtn = BuildButton(energyArea, "EnergyBtn", "1. ENERGÍA: OFF", LetraDelBoton, out var energyLbl);
            var energyBtnRT = energyBtn.GetComponent<RectTransform>();
            energyBtnRT.anchorMin = Vector2.zero; energyBtnRT.anchorMax = Vector2.one;
            energyBtnRT.offsetMin = new Vector2(8, 0); energyBtnRT.offsetMax = new Vector2(-8, 0);
            // Hacer el botón energía más alto y bold
            var energyLE = energyBtn.GetComponent<LayoutElement>();
            if (energyLE != null) energyLE.preferredHeight = 44;

            // ===== Los botones, en UNA sola columna =====
            // Los rotulos crecieron en noviembre ("Valvula de llenado",
            // "CALENTANDO 65 grados") y seguian metidos en celdas de 121 x 50:
            // el texto se partia a mitad de palabra y los botones parecian
            // etiquetas. En una columna caben enteros en dos lineas.
            //
            // El ancho se calcula, no se escribe a mano, porque una celda mas
            // ancha que su contenedor se sale del panel sin avisar: el grid no
            // recorta ni reduce. El panel NO se estira (anchorMin.x y anchorMax.x
            // valen 0 los dos), de modo que su ancho es offsetMax.x - offsetMin.x.
            const float anchoDelPanel = 270f;   // 280 - 10, ver panelRT mas arriba
            const float margenDelArea = 16f;    // lo que btnArea deja a la derecha
            const float gridPadding = 8f;       // a cada lado, dentro del area
            const float gridSpacing = 6f;
            float cellW = anchoDelPanel - margenDelArea - 2 * gridPadding;   // 238
            // El Dashboard REAPLICA la rejilla en Start, con su propio campo
            // altoBotonUnaColumna: dos numeros distintos significan que lo que se
            // ve en el editor no es lo que corre. Se usa el mismo aqui y alla.
            // 54 es el techo: ocho botones son 8 x (54 + 6) + 12 = 492 unidades, y
            // del borde inferior del boton de energia (-88) a la cabecera de los
            // deslizadores (-592) hay 504.
            float cellH = AltoDeCelda;

            var btnArea = NewContainer(panel, "ButtonsGrid",
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0.5f, 1),
                new Vector2(0, -88), new Vector2(-16, 0));
            btnArea.sizeDelta = new Vector2(-margenDelArea, (cellH + gridSpacing) * 8 + 12);
            var grid = btnArea.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(cellW, cellH);
            grid.spacing = new Vector2(gridSpacing, gridSpacing);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 1;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.padding = new RectOffset((int)gridPadding, (int)gridPadding, 0, 0);

            // Los tamanos van en LetraDelBoton y no en un numero suelto porque el
            // Dashboard sube a minFontSize (18) cuanto este por debajo dentro de
            // PanelControl, en Awake: escribir 13 aqui solo enganaba a quien lo
            // leyera, y el rotulo corria a 18 de todas formas.
            //
            // Sin triangulo ni flecha circular delante: la fuente del proyecto no
            // los tiene y salian como un cuadro vacio. Ver PasteurizerSimDashboard.
            // El cuadro negro delante de DETENER se retira por lo mismo que el
            // triangulo y la flecha: la fuente del proyecto no lo trae.
            // Los rotulos de aqui son solo el estado inicial; el Dashboard los
            // reescribe cada fotograma con el numero de paso y el motivo.
            var startBtn    = BuildButton(btnArea, "StartBtn",    "INICIAR", LetraDelBoton, out _);
            var stopBtn     = BuildButton(btnArea, "StopBtn",     "DETENER", LetraDelBoton, out _);
            var modeBtn     = BuildButton(btnArea, "ModeBtn",     "Modo de operación\nProducción", LetraDelBoton, out var modeLbl);
            var fillBtn     = BuildButton(btnArea, "FillBtn",     "Válvula de llenado\nCERRADA", LetraDelBoton, out var fillLbl);
            var hotPumpBtn  = BuildButton(btnArea, "HotPumpBtn",  "Calefactor\nAPAGADO", LetraDelBoton, out var hotPumpLbl);
            var coldPumpBtn = BuildButton(btnArea, "ColdPumpBtn", "Refrigerador\nAPAGADO", LetraDelBoton, out var coldPumpLbl);
            var milkPumpBtn = BuildButton(btnArea, "MilkPumpBtn", "Bomba de producto\nAPAGADA", LetraDelBoton, out var milkPumpLbl);
            var resetBtn    = BuildButton(btnArea, "ResetBtn",    "Reiniciar lote", LetraDelBoton, out _);

            // Iniciar y Detener llevan color propio. Va en el ColorBlock, que es lo
            // que el tinte de pulsacion modula; si se escribiera sobre la imagen, la
            // pulsacion lo borraria en el fotograma siguiente.
            startBtn.colors = BloqueDeColor(new Color(0.20f, 0.55f, 0.30f));  // verde
            stopBtn.colors  = BloqueDeColor(new Color(0.65f, 0.20f, 0.20f));  // rojo

            // ===== Sliders abajo del panel =====
            var sliderArea = NewContainer(panel, "Sliders",
                new Vector2(0, 0), new Vector2(1, 0),
                new Vector2(0.5f, 0),
                new Vector2(0, 8), new Vector2(-16, 110));
            sliderArea.sizeDelta = new Vector2(-16, 110);
            var vlgS = sliderArea.gameObject.AddComponent<VerticalLayoutGroup>();
            vlgS.spacing = 8; vlgS.childForceExpandHeight = false; vlgS.childForceExpandWidth = true;
            // IMPORTANTE: sin childControlWidth el grupo no asigna ancho a las filas y el
            // texto se parte letra por letra en vertical (Setpoint / Caudal).
            vlgS.childControlWidth = true; vlgS.childControlHeight = true;
            vlgS.padding = new RectOffset(8, 8, 4, 4);

            var (targetSlider, targetVal) = BuildSlider(sliderArea, "Target", "Setpoint (L)", 10f, 100f, 50f);
            var (flowSlider, flowVal)     = BuildSlider(sliderArea, "Flow",   "Caudal (L/s)",   0.1f, 2f, 0.5f);

            // ----------------------------------------------------------------
            // PANEL MÉTRICAS DE LOTE (derecha, 280px, sólo números)
            // ----------------------------------------------------------------
            var metrics = NewContainer(canvasGO.transform, "PanelMetrics",
                new Vector2(1, 0), new Vector2(1, 1),
                new Vector2(1, 1),
                new Vector2(-10, -180), new Vector2(0, 0));
            metrics.anchorMin = new Vector2(1, 0); metrics.anchorMax = new Vector2(1, 1);
            metrics.pivot = new Vector2(1, 1);
            metrics.offsetMin = new Vector2(-280, 10);
            metrics.offsetMax = new Vector2(-10, -180);
            metrics.anchoredPosition = new Vector2(-10, -180);

            var metricsBg = AddImage(metrics, "Bg", CTile);
            Stretch(metricsBg.rectTransform);
            var metricsTitle = AddText(metrics, "Title", "MÉTRICAS DE LOTE", 18, CCyan, TextAlignmentOptions.Center);
            metricsTitle.fontStyle = FontStyles.Bold;
            metricsTitle.rectTransform.anchorMin = new Vector2(0, 1);
            metricsTitle.rectTransform.anchorMax = new Vector2(1, 1);
            metricsTitle.rectTransform.offsetMin = new Vector2(8, -28);
            metricsTitle.rectTransform.offsetMax = new Vector2(-8, -8);

            var mFilled = BuildMetricRowFull(metrics, 0, "Procesado",    "0.0 L");
            var mFinal  = BuildMetricRowFull(metrics, 1, "Final",        "0.0 L");
            var mRecirc = BuildMetricRowFull(metrics, 2, "Recirculado",  "0.0 L");
            var mEvap   = BuildMetricRowFull(metrics, 3, "Evaporado",    "0.000 L");
            var mLoss   = BuildMetricRowFull(metrics, 4, "Pérdida",      "0.0 L");
            var mYield  = BuildMetricRowFull(metrics, 5, "Rendimiento",  "-- %");

            // Los tanques visuales y pulmón van en el plant (no acá)
            Image tankInFill = null, tankOutFill = null, pulmonFill = null;
            TMP_Text tankInVolTxt = null, tankOutVolTxt = null;

            // ----------------------------------------------------------------
            // PLANT - DIAGRAMA SVG (centro, todo el espacio entre paneles)
            // ----------------------------------------------------------------
            var plantArea = NewContainer(canvasGO.transform, "PlantArea",
                new Vector2(0, 0), new Vector2(1, 1),
                new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            plantArea.anchorMin = new Vector2(0, 0); plantArea.anchorMax = new Vector2(1, 1);
            plantArea.pivot = new Vector2(0.5f, 0.5f);
            // Margen reducido para que el plant SE VEA COMPLETO
            plantArea.offsetMin = new Vector2(300, 60);
            plantArea.offsetMax = new Vector2(-300, -170);

            var plantBg = AddImage(plantArea, "Bg", new Color(0.93f, 0.95f, 0.98f, 1f));
            Stretch(plantBg.rectTransform);

            // Construir el SVG del plant dentro de plantArea
            var plantSize = plantArea.rect.size;
            if (plantSize.x <= 0 || plantSize.y <= 0)
            {
                // Si el RectTransform aún no se calculó (frame 0), usar el cálculo manual
                plantSize = new Vector2(CanvasW - 600, CanvasH - 240);
            }
            var plantRefs = PasteurizerSimPlantBuilder.Build(plantArea, plantSize);

            // ----------------------------------------------------------------
            // HINT (al pie, ancho completo entre paneles)
            // ----------------------------------------------------------------
            var hintBg = AddImage(canvasGO.transform, "HintBar", new Color(0, 0, 0, 0.6f));
            hintBg.rectTransform.anchorMin = new Vector2(0, 0);
            hintBg.rectTransform.anchorMax = new Vector2(1, 0);
            hintBg.rectTransform.pivot = new Vector2(0.5f, 0);
            hintBg.rectTransform.offsetMin = new Vector2(380, 10);
            hintBg.rectTransform.offsetMax = new Vector2(-380, 50);
            var hintTxt = AddText(hintBg.transform, "HintTxt", "Encender Energía y luego Start.",
                21, CTextHi, TextAlignmentOptions.Center);
            Stretch(hintTxt.rectTransform, new Vector4(12, 4, -12, -4));

            // ----------------------------------------------------------------
            // CONECTAR REFERENCIAS DEL DASHBOARD
            // ----------------------------------------------------------------
            var dash = canvasGO.GetComponent<PasteurizerSimDashboard>();
            dash.engine = engine;
            // Colores de estado del borde (bloque D1). Se asignan aqui porque
            // Unity serializa el valor de la instancia: cambiar el valor por
            // defecto en el C# no toca un componente que ya existe en la escena.
            dash.colorBtnOn  = new Color(0.13f, 0.72f, 0.45f);   // verde: esta activo
            dash.colorBtnOff = CBtnBorde;                        // azul apagado: disponible
            dash.colorBtnDis = new Color(0.28f, 0.32f, 0.38f);   // gris: todavia no procede
            dash.altoBotonUnaColumna = AltoDeCelda;
            dash.duenoLbl = duenoLbl;
            dash.lotesLbl = lotesLbl;
            // El contador de lotes no se asigna aqui: vive en su propio objeto de
            // la escena, junto a su accion de VIROO, y el tablero lo busca solo
            // al arrancar. Asi regenerar el tablero no puede dejarlo colgando.
            dash.heatDisplay = heatDisplay;
            dash.stepDots = dots;
            dash.stepLabels = lbls;
            dash.heatTemp = heatTempT;
            dash.holdTemp = holdTempT;
            dash.outTemp = outTempT;
            dash.holdTime = holdTimeT;
            dash.psi = psiT;
            dash.pulmonLvl = pulmonLvlT;
            dash.vProdTxt = vProdT;
            dash.vRetTxt = vRetT;
            dash.vDesTxt = vDesT;
            dash.trapStateTxt = trapT;
            dash.alarmTxt = alarmT;
            dash.cipTxt = cipT;
            dash.energyBtn = energyBtn; dash.energyLbl = energyLbl;
            dash.startBtn = startBtn;
            dash.stopBtn = stopBtn;
            dash.modeBtn = modeBtn; dash.modeLbl = modeLbl;
            dash.fillBtn = fillBtn; dash.fillLbl = fillLbl;
            dash.hotPumpBtn = hotPumpBtn; dash.hotPumpLbl = hotPumpLbl;
            dash.coldPumpBtn = coldPumpBtn; dash.coldPumpLbl = coldPumpLbl;
            dash.milkPumpBtn = milkPumpBtn; dash.milkPumpLbl = milkPumpLbl;
            dash.resetBatchBtn = resetBtn;
            dash.targetSlider = targetSlider; dash.targetVal = targetVal;
            dash.flowSlider = flowSlider; dash.flowVal = flowVal;
            dash.mFilled = mFilled; dash.mFinal = mFinal; dash.mRecirc = mRecirc;
            dash.mEvap = mEvap; dash.mLoss = mLoss; dash.mYield = mYield;
            dash.tankInFill = tankInFill; dash.tankInVolTxt = tankInVolTxt;
            dash.tankOutFill = tankOutFill; dash.tankOutVolTxt = tankOutVolTxt;
            dash.pulmonFill = pulmonFill;
            dash.hintTxt = hintTxt;

            // ----------------------------------------------------------------
            // CONECTAR REFS DEL PLANT
            // ----------------------------------------------------------------
            dash.plantTankInFill  = plantRefs.tankInFill;
            dash.plantTankOutFill = plantRefs.tankOutFill;
            dash.plantPulmonFill  = plantRefs.pulmonFill;
            dash.plantTankInVolTxt  = plantRefs.tankInVolTxt;
            dash.plantTankOutVolTxt = plantRefs.tankOutVolTxt;
            dash.plantRetDisplay  = plantRefs.retDisplay;
            dash.pumpMilkBlade    = plantRefs.pumpMilkBlade;
            dash.pumpHotBlade     = plantRefs.pumpHotBlade;
            dash.flameIcon        = plantRefs.flameIcon;
            dash.refriLed         = plantRefs.refriLed;
            dash.trapDrip         = plantRefs.trapDrip;
            dash.psiNeedle        = plantRefs.psiNeedle;
            dash.psiTextOnGauge   = plantRefs.psiText;
            dash.plantRetFlowOverlay = plantRefs.retFlow;
            dash.pipeInlet        = plantRefs.pipeInlet;
            dash.pipeRawSegments       = plantRefs.pipeRaw;
            dash.pipeToHeatSegments    = plantRefs.pipeToHeat;
            dash.pipeToRetSegments     = plantRefs.pipeToRet;
            dash.pipeFromRetSegments   = plantRefs.pipeFromRet;
            dash.pipeToCoolingSegments = plantRefs.pipeToCooling;
            dash.pipeOutSegments       = plantRefs.pipeOut;
            dash.pipeReturnSegments    = plantRefs.pipeReturn;
            dash.pipeHotSupplySegments = plantRefs.pipeHotSupply;
            dash.pipeHotReturnSegments = plantRefs.pipeHotReturn;
            dash.pipeHotBackSegments   = plantRefs.pipeHotBack;
            dash.pipeColdSegments      = plantRefs.pipeCold;
            dash.pipeColdReturnSegments= plantRefs.pipeColdReturn;
            dash.pipeMakeupSegments    = plantRefs.pipeMakeup;
            dash.pipePulmonOutSegments = plantRefs.pipePulmonOut;
            dash.valveProdHandle = plantRefs.valveProdHandle;
            dash.valveRetHandle  = plantRefs.valveRetHandle;
            dash.valveDesHandle  = plantRefs.valveDesHandle;
            dash.valveFillHandle = plantRefs.valveFillHandle;
            dash.valveProdBody = plantRefs.valveProdBody;
            dash.valveRetBody  = plantRefs.valveRetBody;
            dash.valveDesBody  = plantRefs.valveDesBody;
            dash.valveFillBody = plantRefs.valveFillBody;

            // ----------------------------------------------------------------
            // VENTANA EMERGENTE INICIAL (botón EMPEZAR) — arranca la guía por voz
            // ----------------------------------------------------------------
            BuildStartOverlay(canvasGO.transform);
            RecablearElPasoDelReto3(canvasGO.transform);

            EditorSceneManager.MarkSceneDirty(tv.scene);
            Selection.activeObject = canvasGO;

            EditorUtility.DisplayDialog("Pasteurizador HTST",
                "Tablero reconstruido.\n\n" +
                "El panel CONTROL tiene:\n" +
                "  • el botón ENERGÍA a todo lo ancho, arriba\n" +
                "  • 8 botones en UNA columna, con el nombre completo:\n" +
                "      INICIAR · DETENER\n" +
                "      Modo de operación · Válvula de llenado\n" +
                "      Calefactor · Refrigerador\n" +
                "      Bomba de producto · Reiniciar lote\n" +
                "  • 2 deslizadores abajo (consigna y caudal)\n\n" +
                "GUARDE LA ESCENA (Ctrl+S): sin eso no hay nada hecho.\n\n" +
                "Después entre a Play y recorra las siete\n" +
                "comprobaciones de BLOQUE_D1_BOTONES.md. La que más\n" +
                "importa: al pulsar, el relleno del botón se aclara.",
                "OK");

            Debug.Log("<color=lime>[SimDashboard]</color> Reconstrucción completa: 8 botones " +
                      "en una columna, borde de estado y relleno que responde a la pulsación. " +
                      "Guarde la escena con Ctrl+S.");
        }

        /// <summary>
        /// Deja cableada la fila que marca el segundo paso del tablero del reto 3.
        ///
        /// POR QUE ESTA AQUI
        /// -----------------
        /// Regenerar el tablero borra _SimDashboard entero, y _StartOverlay va
        /// dentro: nace con un PasteurizerStartOverlay nuevo y vacio. La fila que
        /// alguien haya cableado a mano -Al Pulsar Empezar -> GuionDePasos.Cumplir(1)-
        /// se va con el componente viejo, sin aviso y sin que se note mirando la
        /// escena. Paso el 30 de noviembre de 2026 y se detecto contando las filas
        /// de evento del archivo antes y despues: 73 contra 72.
        ///
        /// Ponerla aqui significa que el generador deja el tablero listo en vez de
        /// dejarlo a medias. Si el objeto del guion no esta en la escena no se
        /// hace nada y se avisa, porque esto no debe impedir construir el tablero.
        /// </summary>
        private static void RecablearElPasoDelReto3(Transform canvas)
        {
            var overlayTf = canvas.Find("_StartOverlay");
            var overlay = overlayTf != null ? overlayTf.GetComponent<PasteurizerStartOverlay>() : null;
            if (overlay == null) return;
            if (overlay.AlPulsarEmpezar == null) overlay.AlPulsarEmpezar = new UnityEngine.Events.UnityEvent();

            // El guion del reto 3 no se busca por tipo: hay tres GuionDePasos en la
            // escena, uno por reto, y el que marca este paso es el del reto 3.
            var objetoDelGuion = GameObject.Find(NombreDelGuionDelReto3);
            if (objetoDelGuion == null)
            {
                Debug.LogWarning($"<color=yellow>[SimDashboard]</color> No encontre " +
                                 $"'{NombreDelGuionDelReto3}' en la escena, asi que la fila " +
                                 "de Al Pulsar Empezar queda vacia. Cablee a mano " +
                                 "Al Pulsar Empezar -> GuionDePasos.Cumplir(1), o revise " +
                                 "BLOQUE_B3_GUION_RETO3.md.", overlay);
                return;
            }

            var guion = objetoDelGuion.GetComponent<ViroLab.Multiusuario.GuionDePasos>();
            if (guion == null)
            {
                Debug.LogWarning($"<color=yellow>[SimDashboard]</color> " +
                                 $"'{NombreDelGuionDelReto3}' no tiene el componente " +
                                 "GuionDePasos. La fila de Al Pulsar Empezar queda vacia.",
                                 objetoDelGuion);
                return;
            }

            // Se limpia antes de anadir para que ejecutar el menu dos veces seguidas
            // no deje la fila duplicada y el paso se marque dos veces.
            int cuantas = overlay.AlPulsarEmpezar.GetPersistentEventCount();
            for (int i = cuantas - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(overlay.AlPulsarEmpezar, i);

            UnityEventTools.AddIntPersistentListener(
                overlay.AlPulsarEmpezar, guion.Cumplir, PasoDelReto3AlEmpezar);

            Debug.Log($"<color=cyan>[SimDashboard]</color> Al Pulsar Empezar cableado a " +
                      $"{NombreDelGuionDelReto3}.Cumplir({PasoDelReto3AlEmpezar}).", overlay);

            // Y el ancla del mismo guion, por la misma razon que la fila de arriba.
            //
            // El tablero de pasos del reto 3 se coloca respecto a _SimDashboard: su
            // desplazamiento (2,75 / 0,8 / -1) se calculo desde la pantalla del
            // simulador, no desde el origen del mundo. Regenerar borra _SimDashboard,
            // de modo que la referencia queda en nulo, y entonces GuionDePasos usa su
            // propio Transform -que esta en el origen, sin mover- y el panel aparece
            // centrado a 80 cm del suelo y a varios metros de la pantalla. No da
            // ningun error: sale, pero en otra parte. Paso ya una vez.
            if (guion.ancla != canvas)
            {
                Undo.RecordObject(guion, "ancla del guion del reto 3");
                guion.ancla = canvas;
                EditorUtility.SetDirty(guion);
                Debug.Log($"<color=cyan>[SimDashboard]</color> Ancla de " +
                          $"{NombreDelGuionDelReto3} apuntada al tablero. Mire el panel " +
                          "con el gizmo antes de la sesion: el desplazamiento se eligio " +
                          "contra la pared del fondo. Ver BLOQUE_B3_GUION_RETO3.md.", guion);
            }
        }

        // ====================================================================
        //  RECONSTRUCCIÓN TOTAL (mismo método pero con menú más visible)
        // ====================================================================
        [MenuItem("Viroo/Pasteurizador HTST/14. ⟳ FORZAR Rebuild Dashboard (si paso 13 no aplicó)", priority = 131)]
        public static void ForceRebuild()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Pasteurizador HTST",
                    "⚠️ Estás en PLAY MODE.\n\nSalí de Play y volvé a intentarlo.",
                    "OK");
                return;
            }

            // 1) Buscar TODOS los _SimDashboard en escena (por si quedaron huérfanos)
            var allCanvases = Object.FindObjectsByType<PasteurizerSimDashboard>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            int killed = 0;
            foreach (var d in allCanvases)
            {
                Debug.Log($"<color=yellow>[ForceRebuild]</color> Borrando dashboard previo: {d.gameObject.name} (parent: {d.transform.parent?.name})");
                Object.DestroyImmediate(d.gameObject);
                killed++;
            }

            // 2) Buscar engines huérfanos
            var allEngines = Object.FindObjectsByType<PasteurizerSimEngine>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var e in allEngines)
            {
                // Solo borrar si el GameObject ya NO existe en TV
                if (e.gameObject.name != TvName)
                {
                    Debug.Log($"<color=yellow>[ForceRebuild]</color> Borrando engine huérfano: {e.gameObject.name}");
                    Object.DestroyImmediate(e);
                }
            }

            Debug.Log($"<color=cyan>[ForceRebuild]</color> Limpieza: {killed} dashboards eliminados. Reconstruyendo...");

            // 3) Re-ejecutar Build normal
            Build();
        }

        // ====================================================================
        //  Builders auxiliares
        // ====================================================================
        private static RectTransform NewContainer(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
            Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return rt;
        }

        private static (Transform tile, Image border) BuildTile(Transform parent, string name, string title,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            var tile = NewContainer(parent, name, anchorMin, anchorMax,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            tile.offsetMin = new Vector2(4, 4); tile.offsetMax = new Vector2(-4, -4);

            var border = AddImage(tile, "Border", CTileEdge);
            Stretch(border.rectTransform);
            var bg = AddImage(tile, "Bg", CTile);
            var bgRT = bg.rectTransform;
            bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = new Vector2(2, 2); bgRT.offsetMax = new Vector2(-2, -2);

            var titleTxt = AddText(tile, "Title", title, 16, CTextLo, TextAlignmentOptions.Center);
            titleTxt.fontStyle = FontStyles.Bold;
            titleTxt.rectTransform.anchorMin = new Vector2(0, 1);
            titleTxt.rectTransform.anchorMax = new Vector2(1, 1);
            titleTxt.rectTransform.offsetMin = new Vector2(4, -22);
            titleTxt.rectTransform.offsetMax = new Vector2(-4, -4);
            return (tile, border);
        }

        private static (TMP_Text, TMP_Text, TMP_Text, TMP_Text, TMP_Text, TMP_Text)
            BuildKVGrid6(Transform parent, params (string key, string val)[] entries)
        {
            var grid = NewContainer(parent, "KVGrid",
                new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            grid.offsetMin = new Vector2(8, 8); grid.offsetMax = new Vector2(-8, -28);
            var glg = grid.gameObject.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(120, 40);
            glg.spacing = new Vector2(8, 4);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.childAlignment = TextAnchor.UpperCenter;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 3;

            var results = new TMP_Text[6];
            for (int i = 0; i < entries.Length; i++)
            {
                var (key, val) = entries[i];
                var cell = NewContainer(grid, $"Cell_{i}",
                    Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero);
                var k = AddText(cell, "K", key, 14, CTextDim, TextAlignmentOptions.Left);
                k.rectTransform.anchorMin = new Vector2(0, 0); k.rectTransform.anchorMax = new Vector2(1, 0.5f);
                k.rectTransform.offsetMin = new Vector2(2, 2); k.rectTransform.offsetMax = new Vector2(-2, -2);
                var v = AddText(cell, "V", val, 23, CTextHi, TextAlignmentOptions.Right);
                v.fontStyle = FontStyles.Bold;
                v.rectTransform.anchorMin = new Vector2(0, 0.5f); v.rectTransform.anchorMax = new Vector2(1, 1);
                v.rectTransform.offsetMin = new Vector2(2, 2); v.rectTransform.offsetMax = new Vector2(-4, -2);
                results[i] = v;
            }
            return (results[0], results[1], results[2], results[3], results[4], results[5]);
        }

        private static (TMP_Text, TMP_Text, TMP_Text, TMP_Text)
            BuildKVGrid4(Transform parent, params (string key, string val)[] entries)
        {
            var grid = NewContainer(parent, "KVGrid",
                new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            grid.offsetMin = new Vector2(8, 8); grid.offsetMax = new Vector2(-8, -28);
            var glg = grid.gameObject.AddComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(80, 36);
            glg.spacing = new Vector2(6, 4);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;

            var results = new TMP_Text[4];
            for (int i = 0; i < entries.Length; i++)
            {
                var (key, val) = entries[i];
                var cell = NewContainer(grid, $"Cell_{i}",
                    Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                    Vector2.zero, Vector2.zero);
                var k = AddText(cell, "K", key, 13, CTextDim, TextAlignmentOptions.Left);
                k.rectTransform.anchorMin = new Vector2(0, 0); k.rectTransform.anchorMax = new Vector2(1, 0.5f);
                k.rectTransform.offsetMin = new Vector2(2, 2); k.rectTransform.offsetMax = new Vector2(-2, -2);
                var v = AddText(cell, "V", val, 18, CTextHi, TextAlignmentOptions.Right);
                v.fontStyle = FontStyles.Bold;
                v.rectTransform.anchorMin = new Vector2(0, 0.5f); v.rectTransform.anchorMax = new Vector2(1, 1);
                v.rectTransform.offsetMin = new Vector2(2, 2); v.rectTransform.offsetMax = new Vector2(-4, -2);
                results[i] = v;
            }
            return (results[0], results[1], results[2], results[3]);
        }

        /// Ventana emergente inicial con el botón EMPEZAR (arranca la narración por voz).
        private static void BuildStartOverlay(Transform canvas)
        {
            var overlay = NewContainer(canvas, "_StartOverlay",
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            // velo que cubre el tablero
            var veil = AddImage(overlay, "Veil", new Color(0.02f, 0.04f, 0.07f, 0.94f));
            Stretch(veil.rectTransform);
            // AddImage deja raycastTarget en false para todo, lo que aqui es un
            // defecto: el velo debe interceptar el rayo del mando para que no se
            // alcancen los botones del tablero mientras la ventana esta abierta.
            veil.raycastTarget = true;

            // caja central
            var box = NewContainer(overlay, "Box",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1000, 420));
            var bg = AddImage(box, "Bg", CTile);
            Stretch(bg.rectTransform);

            var title = AddText(box, "Title", "SIMULADOR DE PASTEURIZACIÓN HTST", 46, CCyan, TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;
            title.rectTransform.anchorMin = new Vector2(0, 1);
            title.rectTransform.anchorMax = new Vector2(1, 1);
            title.rectTransform.pivot = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -40);
            title.rectTransform.sizeDelta = new Vector2(-60, 80);

            var sub = AddText(box, "Sub",
                "Pulsa EMPEZAR y sigue las indicaciones de voz para operar la planta.",
                26, CTextLo, TextAlignmentOptions.Center);
            sub.rectTransform.anchorMin = new Vector2(0, 1);
            sub.rectTransform.anchorMax = new Vector2(1, 1);
            sub.rectTransform.pivot = new Vector2(0.5f, 1);
            sub.rectTransform.anchoredPosition = new Vector2(0, -140);
            sub.rectTransform.sizeDelta = new Vector2(-120, 90);

            var btn = BuildButton(box, "BtnEmpezar", "EMPEZAR", 34, out _);
            var brt = (RectTransform)btn.transform;
            brt.anchorMin = new Vector2(0.5f, 0);
            brt.anchorMax = new Vector2(0.5f, 0);
            brt.pivot = new Vector2(0.5f, 0);
            brt.anchoredPosition = new Vector2(0, 55);
            brt.sizeDelta = new Vector2(400, 95);
            // Por el ColorBlock y no por la imagen: tras el bloque D1 la imagen del
            // objeto es el BORDE, de modo que pintarla dejaba el boton mas grande de
            // la experiencia -400 x 95, lo primero que ve el estudiante- como un
            // rectangulo oscuro con un filete verde de 7 mm.
            btn.colors = BloqueDeColor(new Color(0.16f, 0.55f, 0.30f));

            var so = overlay.gameObject.AddComponent<PasteurizerStartOverlay>();
            so.panel = overlay.gameObject;
            so.startButton = btn;
            so.guide = Object.FindObjectOfType<PasteurizerVoiceGuide>();
        }

        /// Estados de un boton a partir de su color de reposo. La pulsacion tiene
        /// que verse a tres metros y a traves de la compresion del enlace
        /// inalambrico, de modo que el salto es grande a proposito: la version
        /// anterior usaba el ColorBlock de fabrica, cuyo pulsado multiplica por
        /// 0,78 un relleno ya oscuro y no se distinguia de no pulsar.
        private static ColorBlock BloqueDeColor(Color reposo)
        {
            var c = ColorBlock.defaultColorBlock;
            c.normalColor      = reposo;
            c.highlightedColor = Color.Lerp(reposo, Color.white, 0.25f);
            c.pressedColor     = Color.Lerp(reposo, Color.white, 0.55f);
            c.selectedColor    = Color.Lerp(reposo, Color.white, 0.25f);
            c.disabledColor    = Color.Lerp(reposo, Color.black, 0.45f);
            c.colorMultiplier  = 1f;
            c.fadeDuration     = 0.05f;
            return c;
        }

        private static Button BuildButton(Transform parent, string name, string text, int fontSize, out TMP_Text labelOut)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            // LayoutElement solo si NO está en un GridLayoutGroup (el grid ignora LE y usa cellSize)
            // Mantenemos preferredHeight para que VerticalLayout (sliders/energyArea) lo respete.
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 48;
            le.flexibleWidth = 1f;

            // La imagen del propio objeto es el BORDE. El Dashboard le escribe el
            // color de estado (SetBtnColor), y el tinte de pulsacion no la toca.
            var borde = go.GetComponent<Image>();
            borde.color = CBtnBorde;

            // El relleno es el targetGraphic: lo que se aclara al pulsar.
            //
            // BLANCO, no el color de reposo. El tinte de un Selectable no sustituye
            // el color de la imagen: se escribe en el CanvasRenderer, que lo
            // MULTIPLICA por el color del Graphic. Poner el mismo valor en los dos
            // sitios lo eleva al cuadrado, y 0,16 x 0,16 es practicamente negro.
            // El color de reposo lo pone el ColorBlock de abajo. Es el patron de
            // Unity: la imagen de un Button de fabrica tambien viene en blanco.
            var relleno = AddImage(go.transform, "Relleno", Color.white);
            Stretch(relleno.rectTransform, new Vector4(GrosorDelBorde, GrosorDelBorde,
                                                      -GrosorDelBorde, -GrosorDelBorde));
            relleno.raycastTarget = false;   // el clic lo recoge el borde, que cubre todo

            var btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            btn.targetGraphic = relleno;     // sin esto no hay realimentacion de ninguna clase
            btn.colors = BloqueDeColor(CBtnRelleno);

            var lbl = AddText(relleno.transform, "Label", text, fontSize, CTextHi, TextAlignmentOptions.Center);
            lbl.fontStyle = FontStyles.Bold;
            lbl.enableWordWrapping = true;
            lbl.raycastTarget = false;
            // 3 y no 6 a cada lado. El rotulo mas largo que el tablero escribe es
            // el motivo de la bomba de producto -"Faltan 45 grados C (20 de 65)"-,
            // que a 18 pt en negrita mide unas 215 unidades. Con 6 quedaban 218
            // disponibles, y bastaba una cifra mas para partirlo en tres renglones
            // y desbordar la celda.
            Stretch(lbl.rectTransform, new Vector4(3, 2, -3, -2));
            labelOut = lbl;
            return btn;
        }

        private static (Slider, TMP_Text) BuildSlider(Transform parent, string name, string title,
            float minVal, float maxVal, float defVal)
        {
            var container = NewContainer(parent, name,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(0, 38));
            var leC = container.gameObject.AddComponent<LayoutElement>();
            leC.preferredHeight = 38;

            // Title
            var t = AddText(container, "T", title, 14, CTextDim, TextAlignmentOptions.Left);
            t.rectTransform.anchorMin = new Vector2(0, 1); t.rectTransform.anchorMax = new Vector2(0.7f, 1);
            t.rectTransform.pivot = new Vector2(0, 1);
            t.rectTransform.offsetMin = new Vector2(0, -14); t.rectTransform.offsetMax = new Vector2(0, 0);
            // Value display
            var v = AddText(container, "V", defVal.ToString("F1"), 17, CCyan, TextAlignmentOptions.Right);
            v.fontStyle = FontStyles.Bold;
            v.rectTransform.anchorMin = new Vector2(0.7f, 1); v.rectTransform.anchorMax = new Vector2(1, 1);
            v.rectTransform.pivot = new Vector2(1, 1);
            v.rectTransform.offsetMin = new Vector2(-2, -16); v.rectTransform.offsetMax = new Vector2(0, 0);

            // Slider
            var sliderGO = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            sliderGO.transform.SetParent(container, false);
            var sRT = (RectTransform)sliderGO.transform;
            sRT.anchorMin = new Vector2(0, 0); sRT.anchorMax = new Vector2(1, 0);
            sRT.pivot = new Vector2(0.5f, 0);
            sRT.offsetMin = new Vector2(0, 4); sRT.offsetMax = new Vector2(0, 20);
            var slider = sliderGO.GetComponent<Slider>();
            slider.minValue = minVal; slider.maxValue = maxVal; slider.value = defVal;

            // Background
            var sBg = AddImage(sliderGO.transform, "Background", new Color(0.10f, 0.12f, 0.14f, 1f));
            Stretch(sBg.rectTransform);

            // Fill area
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderGO.transform, false);
            var faRT = (RectTransform)fillArea.transform;
            faRT.anchorMin = new Vector2(0, 0.25f); faRT.anchorMax = new Vector2(1, 0.75f);
            faRT.offsetMin = new Vector2(8, 0); faRT.offsetMax = new Vector2(-8, 0);
            var fill = AddImage(fillArea.transform, "Fill", CCyan);
            Stretch(fill.rectTransform);
            slider.fillRect = fill.rectTransform;
            slider.targetGraphic = fill;
            slider.direction = Slider.Direction.LeftToRight;

            // Handle
            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderGO.transform, false);
            var haRT = (RectTransform)handleArea.transform;
            haRT.anchorMin = Vector2.zero; haRT.anchorMax = Vector2.one;
            haRT.offsetMin = new Vector2(8, 0); haRT.offsetMax = new Vector2(-8, 0);
            var handle = AddImage(handleArea.transform, "Handle", Color.white);
            handle.rectTransform.sizeDelta = new Vector2(14, 22);
            slider.handleRect = handle.rectTransform;

            return (slider, v);
        }

        private static TMP_Text BuildMetricRow(Transform parent, int index, string key, string val)
        {
            float topY = -36f - index * 22f;
            var row = NewContainer(parent, $"Row_{index}",
                new Vector2(0, 1), new Vector2(0.65f, 1), new Vector2(0, 1),
                new Vector2(8, topY), new Vector2(-8, 20));
            row.sizeDelta = new Vector2(-16, 20);
            var k = AddText(row, "K", key, 16, CTextDim, TextAlignmentOptions.Left);
            k.rectTransform.anchorMin = Vector2.zero; k.rectTransform.anchorMax = new Vector2(0.55f, 1);
            k.rectTransform.offsetMin = Vector2.zero; k.rectTransform.offsetMax = Vector2.zero;
            var v = AddText(row, "V", val, 17, CTextHi, TextAlignmentOptions.Right);
            v.fontStyle = FontStyles.Bold;
            v.rectTransform.anchorMin = new Vector2(0.55f, 0); v.rectTransform.anchorMax = Vector2.one;
            v.rectTransform.offsetMin = Vector2.zero; v.rectTransform.offsetMax = Vector2.zero;
            return v;
        }

        /// Versión a ancho completo del panel (sin tanques al lado).
        /// La 'value' del rendimiento está alineada a la derecha de toda la fila.
        private static TMP_Text BuildMetricRowFull(Transform parent, int index, string key, string val)
        {
            float topY = -36f - index * 28f;
            var row = NewContainer(parent, $"RowF_{index}",
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, topY), new Vector2(-16, 26));
            row.sizeDelta = new Vector2(-16, 26);
            // Subbg sutil
            var sub = AddImage(row, "Sub", new Color(0.10f, 0.13f, 0.17f, 0.4f));
            Stretch(sub.rectTransform);

            var k = AddText(row, "K", key, 17, CTextDim, TextAlignmentOptions.Left);
            k.rectTransform.anchorMin = Vector2.zero; k.rectTransform.anchorMax = new Vector2(0.55f, 1);
            k.rectTransform.offsetMin = new Vector2(10, 0); k.rectTransform.offsetMax = new Vector2(-4, 0);

            var v = AddText(row, "V", val, 21, CCyan, TextAlignmentOptions.Right);
            v.fontStyle = FontStyles.Bold;
            v.rectTransform.anchorMin = new Vector2(0.45f, 0); v.rectTransform.anchorMax = Vector2.one;
            v.rectTransform.offsetMin = new Vector2(0, 0); v.rectTransform.offsetMax = new Vector2(-10, 0);
            return v;
        }

        private static (Image fill, TMP_Text vol) BuildTank(Transform parent, string name, string title, int slot)
        {
            // Tanques en columna derecha del panel métricas
            float xMin = 0.66f + (slot - 6) * 0.12f;
            float xMax = xMin + 0.10f;

            var container = NewContainer(parent, "Tank_" + name,
                new Vector2(xMin, 0), new Vector2(xMax, 1), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            container.offsetMin = new Vector2(0, 12); container.offsetMax = new Vector2(0, -36);

            var bg = AddImage(container, "Bg", new Color(0.08f, 0.10f, 0.13f, 1f));
            Stretch(bg.rectTransform);
            var t = AddText(container, "T", title, 13, CTextDim, TextAlignmentOptions.Center);
            t.rectTransform.anchorMin = new Vector2(0, 0); t.rectTransform.anchorMax = new Vector2(1, 0);
            t.rectTransform.offsetMin = new Vector2(0, -16); t.rectTransform.offsetMax = new Vector2(0, 0);

            var v = AddText(container, "V", "0 L", 14, CTextHi, TextAlignmentOptions.Center);
            v.rectTransform.anchorMin = new Vector2(0, 1); v.rectTransform.anchorMax = new Vector2(1, 1);
            v.rectTransform.offsetMin = new Vector2(0, -16); v.rectTransform.offsetMax = new Vector2(0, 0);

            // Fill rectangular vertical
            var fill = AddImage(container, "Fill", CCyan);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Vertical;
            fill.fillOrigin = (int)Image.OriginVertical.Bottom;
            fill.fillAmount = 0f;
            fill.rectTransform.anchorMin = new Vector2(0.15f, 0.07f);
            fill.rectTransform.anchorMax = new Vector2(0.85f, 0.85f);
            fill.rectTransform.offsetMin = Vector2.zero; fill.rectTransform.offsetMax = Vector2.zero;

            return (fill, v);
        }

        // ---- generic helpers ----
        private static Image AddImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static TMP_Text AddText(Transform parent, string name, string text,
            int size, Color color, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.color = color; t.alignment = align;
            t.raycastTarget = false;
            return t;
        }

        private static void Stretch(RectTransform rt, Vector4 padding = default)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding.x, padding.y);
            rt.offsetMax = new Vector2(padding.z, padding.w);
        }
    }
}
#endif
