using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ViroLab.Pasteurizador.Simulator
{
    /// <summary>
    /// Pone un número flotando sobre la pieza del pasteurizador que toca
    /// consultar ahora, y lo mueve a la siguiente cuando el estudiante la pulsa.
    ///
    /// POR QUE EXISTE
    /// --------------
    /// Tras las pruebas quedó el hallazgo de que el estudiante no tiene forma de
    /// recorrer el pasteurizador de manera organizada: las piezas son pulsables
    /// todas a la vez y nada dice por dónde empezar ni qué sigue. El resultado es
    /// que cada quien explora a su manera y el orden del proceso, que es
    /// justamente lo que se enseña, no se transmite.
    ///
    /// NO INVENTA LA NUMERACION
    /// ------------------------
    /// El recorrido sale de subsystems.json, que ya lo traía:
    ///
    ///   - 'showLabel' marca las doce piezas que llevan rótulo.
    ///   - 'title' trae el número delante: "1) TANQUE DE RECEPCION DE LECHE CRUDA",
    ///     "2) TANQUE DE BALANCE", y así hasta la 11.
    ///
    /// Alguien dejó eso preparado y el rótulo nunca se construyó: showLabel se
    /// declaraba en PasteurizerSubsystemDatabase y no lo leía nadie. Este
    /// componente es lo que faltaba, no un criterio nuevo.
    ///
    /// El tablero de control lleva showLabel pero no lleva número, porque no es un
    /// paso del proceso sino desde donde se supervisan todos. Se queda fuera del
    /// recorrido sin que haya que excluirlo a mano: no empieza por "N)".
    ///
    /// POR QUE UNO SOLO Y NO LOS ONCE A LA VEZ
    /// ---------------------------------------
    /// Para leerse desde la esquina opuesta de la planta el número tiene que medir
    /// unos 30 cm. Once cifras de 30 cm sobre un equipo de tres metros se pisan
    /// entre sí y tapan el equipo que pretenden señalar. Con uno solo el
    /// estudiante siempre sabe dónde ir, y además el orden se cumple de verdad en
    /// vez de solo sugerirse.
    ///
    /// LA POSICION NO SE CABLEA
    /// ------------------------
    /// Sale de la geometría. PasteurizerPartsRegistry ya agrupa las piezas por
    /// subsistema en BySubsystem, de modo que basta con unir los límites de los
    /// renderers de cada grupo y poner el número encima. No hay once campos que
    /// asignar ni once posiciones que acertar, que es justo donde se habría
    /// quedado a medias.
    /// </summary>
    [AddComponentMenu("ViroLab/Pasteurizador/Guía numérica del recorrido")]
    public class GuiaNumericaPasteurizador : MonoBehaviour, IReiniciable
    {
        // ================================================================
        //  Referencias
        // ================================================================

        [Header("Referencias")]
        [Tooltip("Si se deja vacío se busca solo al arrancar. No hay que cablearlo.")]
        public PasteurizerPartsRegistry registry;

        [Tooltip("Si se deja vacío se busca solo al arrancar. No hay que cablearlo.")]
        public PasteurizerHoverHandler hover;

        // ================================================================
        //  Aspecto
        // ================================================================

        [Header("Aspecto")]
        [Tooltip("Alto del número en metros. Los 0,42 salen de poder leerlo desde la "
                 + "esquina opuesta de la planta, a unos diez metros: ahí un número de "
                 + "42 cm ocupa 2,4 grados de ángulo visual, bien por encima del grado "
                 + "y medio que resultó cómodo en los tableros de pasos. Se partió de "
                 + "0,30 y se subió tras verlo puesto.")]
        [Range(0.05f, 1.5f)] public float altoDelNumero = 0.42f;

        [Tooltip("Marcado: la cifra va en negrita. Es lo que engorda el trazo; subir "
                 + "solo el contorno la emborrona en vez de darle cuerpo.")]
        public bool negrita = true;

        [Tooltip("Grosor del contorno negro. Da cuerpo y separa la cifra del acero "
                 + "claro del equipo. Por encima de 0,35 el trazo empieza a perder "
                 + "definición en la malla de distancia de TextMeshPro.")]
        [Range(0f, 0.5f)] public float grosorDelContorno = 0.32f;

        [Tooltip("Cuánto se levanta el número por encima de la pieza, en metros. "
                 + "Separarlo evita que la cifra quede incrustada en la malla.")]
        [Range(0f, 2f)] public float holguraSobreLaPieza = 0.25f;

        public Color colorDelNumero = new Color(1f, 0.76f, 0.18f, 1f);

        [Tooltip("Marcado: el número se dibuja por encima de la geometría, como la "
                 + "chincheta de un mapa, y se ve aunque la pieza esté detrás de otra. "
                 + "Sin marcar es más realista pero el número desaparece en cuanto el "
                 + "equipo se interpone, que es la mitad de las veces.")]
        public bool dibujarPorEncima = true;

        [Tooltip("Suavizado del giro hacia el usuario. En 0 gira al instante.")]
        [Range(0f, 20f)] public float giroSuavizado = 6f;

        [Header("Hilo hasta la pieza")]
        [Tooltip("Marcado: se dibuja una línea fina desde el número hasta la pieza que "
                 + "señala. Sin ella, un número que flota por encima de todo parece "
                 + "posado sobre el equipo que tenga delante, aunque esté metros "
                 + "detrás: es una ilusión de perspectiva, no un error de posición.")]
        public bool dibujarElHilo = true;

        [Tooltip("Grosor del hilo en metros.")]
        [Range(0.002f, 0.08f)] public float grosorDelHilo = 0.012f;

        // ================================================================
        //  Comportamiento
        // ================================================================

        [Header("Comportamiento")]
        [Tooltip("Marcado: el número no aparece hasta que algo llame a Mostrar(). "
                 + "Útil si el recorrido debe empezar con el reto 2 y no antes.")]
        public bool empezarOculto;

        [Tooltip("Marcado: pulsar una pieza que no es la señalada también hace "
                 + "avanzar, si es una de las once. Sin marcar, solo avanza con la "
                 + "pieza correcta y el número se queda esperando.")]
        public bool avanzarConCualquiera = true;

        [Header("Al terminar el recorrido")]
        [Tooltip("Se dispara una vez cuando se han consultado las once piezas. Sirve "
                 + "para marcar un paso del guion o para encadenar lo que toque.")]
        public UnityEvent AlCompletarElRecorrido;

        [Tooltip("Escribir en consola cada avance. Déjelo encendido para la sesión de "
                 + "comprobación.")]
        public bool log = true;

        // ================================================================
        //  Estado
        // ================================================================

        private readonly List<string> _recorrido = new List<string>();
        private readonly List<int> _numeros = new List<int>();
        private readonly HashSet<string> _vistas = new HashSet<string>();

        private int _indice;
        private bool _completado;
        private bool _visible;
        private bool _reciencolocado;

        private Canvas _lienzo;
        private TextMeshProUGUI _texto;
        private LineRenderer _hilo;
        private Material _materialDelHilo;
        private Material _materialDelNumero;
        private Camera _cam;

        private static readonly Regex NumeroDelTitulo = new Regex(@"^\s*(\d+)\s*\)");

        // ================================================================
        //  Ciclo
        // ================================================================

        private void Awake()
        {
            if (registry == null) registry = FindFirstObjectByType<PasteurizerPartsRegistry>();
            if (hover == null) hover = FindFirstObjectByType<PasteurizerHoverHandler>();
        }

        private void OnEnable()
        {
            if (hover != null && hover.OnPartPinned != null)
                hover.OnPartPinned.AddListener(AlFijarUnaPieza);
        }

        private void OnDisable()
        {
            if (hover != null && hover.OnPartPinned != null)
                hover.OnPartPinned.RemoveListener(AlFijarUnaPieza);
        }

        private void Start()
        {
            ArmarElRecorrido();

            if (_recorrido.Count == 0)
            {
                Debug.LogWarning("[GuiaNumerica] No encontré ninguna pieza numerada en la "
                                 + "base de datos de subsistemas. Revise que los títulos "
                                 + "empiecen por 1), 2) y así, y que showLabel esté "
                                 + "marcado.", this);
                enabled = false;
                return;
            }

            if (log)
            {
                Debug.Log($"[GuiaNumerica] Recorrido de {_recorrido.Count} piezas, "
                          + $"de la {_numeros[0]} a la {_numeros[_numeros.Count - 1]}.", this);
                DiagnosticoDeLasPosiciones();
            }

            if (!empezarOculto) Mostrar();
        }

        private void LateUpdate()
        {
            if (!_visible || _lienzo == null) return;

            var cam = Camara();
            if (cam == null) return;

            Colocar(cam);
        }

        // ================================================================
        //  El recorrido
        // ================================================================

        /// <summary>
        /// Saca de la base de datos las piezas que llevan número y las ordena.
        ///
        /// El orden se toma del número del título y no del orden del archivo: en
        /// subsystems.json el tanque de recepción de leche cruda está casi al final
        /// de la lista, con la clave 12_Silo_LecheCruda, y sin embargo es el paso 1
        /// del proceso. Las claves numeran la lista de partes; los títulos numeran
        /// el recorrido didáctico, y son cosas distintas.
        /// </summary>
        private void ArmarElRecorrido()
        {
            _recorrido.Clear();
            _numeros.Clear();

            if (registry == null || registry.Database == null)
            {
                Debug.LogError("[GuiaNumerica] Falta el PasteurizerPartsRegistry o su base "
                               + "de datos. Sin eso no hay de dónde sacar el recorrido.", this);
                return;
            }

            var pares = new List<KeyValuePair<int, string>>();
            var lista = registry.Database.Subsystems;
            if (lista == null) return;

            for (int i = 0; i < lista.Count; i++)
            {
                var info = lista[i];
                if (info == null || !info.showLabel || string.IsNullOrEmpty(info.title)) continue;

                var m = NumeroDelTitulo.Match(info.title);
                if (!m.Success) continue;   // el tablero de control cae aquí, y es correcto

                if (!int.TryParse(m.Groups[1].Value, out int n)) continue;
                pares.Add(new KeyValuePair<int, string>(n, info.key));
            }

            pares.Sort((a, b) => a.Key.CompareTo(b.Key));

            for (int i = 0; i < pares.Count; i++)
            {
                _numeros.Add(pares[i].Key);
                _recorrido.Add(pares[i].Value);
            }
        }

        /// <summary>
        /// Los límites del equipo entero, uniendo TODOS sus renderers.
        ///
        /// La primera versión tomaba GetComponentInChildren, que devuelve solo el
        /// primero. Para las 860 piezas del skid daba igual, porque cada una lleva
        /// su renderer encima. Para los tanques externos no: son instancias de FBX
        /// cuya malla cuelga de hijos, y si hay varias se medía una sola, de modo
        /// que el número caía donde estuviera esa.
        /// </summary>
        private bool LimitesDe(string clave, out Bounds total, out int cuantos)
        {
            total = new Bounds();
            cuantos = 0;

            if (registry == null || !registry.BySubsystem.TryGetValue(clave, out var partes))
                return false;
            if (partes == null || partes.Count == 0) return false;

            bool hay = false;

            for (int i = 0; i < partes.Count; i++)
            {
                var go = partes[i];
                if (go == null) continue;

                var rends = go.GetComponentsInChildren<Renderer>(true);
                for (int j = 0; j < rends.Length; j++)
                {
                    var r = rends[j];
                    if (r == null) continue;

                    // Solo lo que se VE. El prefab conserva los tanques paramétricos
                    // viejos desactivados, sustituidos por los FBX, y los dos nombres
                    // resuelven al mismo subsistema. Contando los invisibles, el tanque
                    // de producto medía 4,99 m de ancho y su número caía a medio camino
                    // entre el tanque real y el fantasma, encima del intercambiador.
                    // El registro los indexa a propósito, para poder teñirlos; para
                    // colocar un rótulo no sirven.
                    if (!r.enabled || !r.gameObject.activeInHierarchy) continue;

                    cuantos++;
                    if (!hay) { total = r.bounds; hay = true; }
                    else total.Encapsulate(r.bounds);
                }
            }

            return hay;
        }

        // ================================================================
        //  Avance
        // ================================================================

        private void AlFijarUnaPieza(PasteurizerHoverHandler.PartHitInfo hit)
        {
            if (_completado || hit == null || string.IsNullOrEmpty(hit.subsystemKey)) return;

            int donde = _recorrido.IndexOf(hit.subsystemKey);
            if (donde < 0) return;                      // una pieza que no es del recorrido

            if (!avanzarConCualquiera && donde != _indice)
            {
                if (log)
                    Debug.Log($"[GuiaNumerica] Pulsó la {_numeros[donde]} y tocaba la "
                              + $"{_numeros[_indice]}. No avanzo.", this);
                return;
            }

            if (!_vistas.Add(hit.subsystemKey)) return;  // repetida

            if (log)
                Debug.Log($"[GuiaNumerica] Pieza {_numeros[donde]} consultada: "
                          + $"{(hit.subsystem != null ? hit.subsystem.title : hit.partName)}", this);

            Avanzar();
        }

        /// <summary>
        /// Lleva el número a la siguiente pieza que falte por ver.
        ///
        /// Se salta las ya vistas en vez de ir de uno en uno, porque con
        /// 'avanzarConCualquiera' el estudiante puede haber consultado la 5 antes
        /// que la 3, y entonces señalar la 4 y luego la 5 otra vez le diría que
        /// vuelva a algo que ya hizo.
        /// </summary>
        private void Avanzar()
        {
            while (_indice < _recorrido.Count && _vistas.Contains(_recorrido[_indice]))
                _indice++;

            if (_indice >= _recorrido.Count)
            {
                _completado = true;
                Ocultar();
                if (log) Debug.Log("[GuiaNumerica] Recorrido completo.", this);
                AlCompletarElRecorrido?.Invoke();
                return;
            }

            _reciencolocado = true;
            Repintar();
        }

        // ================================================================
        //  Encender y apagar
        // ================================================================

        /// <summary>Enciende el número. Lo puede llamar un evento del Inspector.</summary>
        public void Mostrar()
        {
            if (_completado || _recorrido.Count == 0) return;

            Construir();
            if (_lienzo == null) return;

            _visible = true;
            _reciencolocado = true;
            _lienzo.gameObject.SetActive(true);
            Repintar();
        }

        /// <summary>Apaga el número sin olvidar por dónde iba.</summary>
        public void Ocultar()
        {
            _visible = false;
            if (_lienzo != null) _lienzo.gameObject.SetActive(false);
        }

        /// <summary>
        /// Deja el recorrido como al abrir la experiencia. Lo llama
        /// ReinicioDeExperiencia entre una tanda y la siguiente.
        /// </summary>
        public void ReiniciarAlInicio()
        {
            _vistas.Clear();
            _indice = 0;
            _completado = false;

            if (empezarOculto) { Ocultar(); return; }
            Mostrar();
        }

        // ================================================================
        //  Dibujo
        // ================================================================

        private void Construir()
        {
            if (_lienzo != null) return;

            // Cuelga de este componente, y SIN HideFlags.DontSave.
            //
            // La primera versión usaba DontSave copiando el patrón de GuionDePasos, y
            // ahí está el fallo de los números fantasma: DontSave no significa solo
            // «no guardar», significa además que el objeto **no se destruye al cargar
            // una escena nueva**. Cada corrida de Play dejaba su lienzo atrás, congelado
            // en el número que mostrara, y se acumulaban. Un hijo de este transform se
            // destruye con él y no sobrevive a nada.
            LimpiarLienzosHuerfanos();

            var obj = new GameObject("Guia_Numerica_Lienzo");
            obj.transform.SetParent(transform, false);

            _lienzo = obj.AddComponent<Canvas>();
            _lienzo.renderMode = RenderMode.WorldSpace;
            // Por encima del tablero de pasos (600): si coinciden en pantalla, lo
            // que manda es a dónde hay que ir.
            _lienzo.sortingOrder = 700;

            var txt = new GameObject("Numero");
            txt.transform.SetParent(obj.transform, false);
            _texto = txt.AddComponent<TextMeshProUGUI>();
            _texto.alignment = TextAlignmentOptions.Center;
            _texto.fontSize = 100f;
            _texto.raycastTarget = false;
            _texto.color = colorDelNumero;
            _texto.rectTransform.sizeDelta = new Vector2(AnchoDeLaCaja, AltoDeLaCaja);

            // Contorno negro. Sin él la cifra se pierde sobre el acero claro del
            // equipo, que es casi todo lo que hay detrás.
            _texto.fontMaterial.EnableKeyword("OUTLINE_ON");
            _texto.outlineWidth = grosorDelContorno;
            _texto.outlineColor = new Color32(0, 0, 0, 255);

            if (dibujarPorEncima) PonerZTestSiempre();

            if (dibujarElHilo) ConstruirElHilo(obj);
        }

        /// <summary>
        /// El hilo que une el número con el cuerpo del equipo.
        ///
        /// Es lo que resuelve la queja de fondo: un número que se dibuja por encima
        /// de la geometría parece posado sobre el equipo que tenga delante, aunque
        /// esté metros detrás. Con el hilo se ve de dónde cuelga, y deja de hacer
        /// falta adivinarlo desde el ángulo en que uno esté.
        ///
        /// Cuelga del mismo objeto que el lienzo, pero con useWorldSpace: el lienzo
        /// gira hacia el usuario en cada fotograma y el hilo tiene que quedarse
        /// quieto, apuntando a la pieza.
        /// </summary>
        private void ConstruirElHilo(GameObject padre)
        {
            var go = new GameObject("Hilo");
            go.transform.SetParent(padre.transform, false);

            _hilo = go.AddComponent<LineRenderer>();
            _hilo.useWorldSpace = true;
            _hilo.positionCount = 2;
            _hilo.numCapVertices = 2;
            _hilo.textureMode = LineTextureMode.Stretch;
            _hilo.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _hilo.receiveShadows = false;
            _hilo.sortingOrder = 700;

            // Sprites/Default siempre está incluido en la compilación, de modo que
            // Shader.Find no puede devolver nulo aquí, al contrario que con un shader
            // del proyecto que el compilador podría haber descartado por no usarse.
            var sh = Shader.Find("Sprites/Default");
            if (sh != null)
            {
                _materialDelHilo = new Material(sh) { hideFlags = HideFlags.DontSave };
                _hilo.material = _materialDelHilo;
            }

            var c = colorDelNumero; c.a = 0.75f;
            _hilo.startColor = c;
            _hilo.endColor = c;
        }

        private const float AnchoDeLaCaja = 200f;
        private const float AltoDeLaCaja = 140f;

        /// <summary>
        /// Hace que la cifra atraviese la geometría, como la chincheta de un mapa,
        /// en vez de quedar tapada por el propio equipo la mitad de las veces.
        ///
        /// La propiedad del ZTest no se llama igual en todas las versiones del
        /// shader de TextMeshPro, y SetFloat sobre una propiedad que no existe
        /// **no da error**: devuelve sin hacer nada. Ese es justo el fallo mudo que
        /// se descubre con las gafas puestas, así que se comprueba y se avisa.
        /// </summary>
        private void PonerZTestSiempre()
        {
            var mat = _texto != null ? _texto.fontMaterial : null;
            if (mat == null) return;

            // La primera versión intentaba asignar una propiedad de ZTest y avisaba de
            // que el material no la exponía. No la expone ninguno: TextMeshPro no lo
            // resuelve con una propiedad sino con un SHADER aparte, las variantes
            // "Overlay", que llevan 'ZTest Always' escrito dentro
            // (Assets/TextMesh Pro/Shaders/TMP_SDF Overlay.shader, línea 109).
            foreach (var nombre in ShadersPorEncima)
            {
                var sh = Shader.Find(nombre);
                if (sh == null) continue;

                // Una COPIA propia, y no el material que TextMeshPro comparte. La
                // primera versión le cambiaba el shader a fontMaterial directamente, y
                // eso se filtró: todos los textos del proyecto que comparten ese
                // material pasaron a dibujarse por encima de la geometría, de modo que
                // aparecieron rótulos ajenos flotando sobre el equipo y atravesando las
                // paredes. El número de la guía tiene que ser el único afectado.
                _materialDelNumero = new Material(mat) { hideFlags = HideFlags.DontSave };
                _materialDelNumero.shader = sh;
                _texto.fontMaterial = _materialDelNumero;
                return;
            }

            // Shader.Find solo encuentra lo que esté incluido en la compilación, de modo
            // que en el editor funcionará y en el build de VIROO podría no estar si el
            // shader se descarta por no usarlo nadie más. Se avisa en vez de quedarse
            // callado, y la salida es añadirlo a Always Included Shaders.
            if (log)
                Debug.LogWarning("[GuiaNumerica] No encontré el shader de superposición de "
                                 + "TextMeshPro, de modo que el número quedará tapado "
                                 + "cuando el equipo se interponga. El hilo sigue "
                                 + "señalando la pieza. Si pasa en el build y no en el "
                                 + "editor, añada 'TextMeshPro/Distance Field Overlay' a "
                                 + "Project Settings > Graphics > Always Included "
                                 + "Shaders.", this);
        }

        /// En orden de preferencia: el completo primero, el móvil como respaldo.
        private static readonly string[] ShadersPorEncima =
        {
            "TextMeshPro/Distance Field Overlay",
            "TextMeshPro/Mobile/Distance Field Overlay"
        };

        /// <summary>
        /// Se lleva por delante cualquier lienzo que haya quedado de una corrida
        /// anterior, por si alguno sobrevivió antes de esta corrección. Sin esto, un
        /// proyecto que ya tenga fantasmas seguiría mostrándolos.
        /// </summary>
        private void LimpiarLienzosHuerfanos()
        {
            var sueltos = Object.FindObjectsByType<Canvas>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (sueltos == null) return;

            int cuantos = 0;
            for (int i = 0; i < sueltos.Length; i++)
            {
                var c = sueltos[i];
                if (c == null) continue;
                if (c.name != "Guia_Numerica" && c.name != "Guia_Numerica_Lienzo") continue;
                if (_lienzo != null && c == _lienzo) continue;

                Destroy(c.gameObject);
                cuantos++;
            }

            if (cuantos > 0 && log)
                Debug.Log($"[GuiaNumerica] Retiré {cuantos} número(s) de una corrida "
                          + "anterior que habían sobrevivido.", this);
        }

        private void Repintar()
        {
            if (_texto == null || _indice >= _numeros.Count) return;
            _texto.text = _numeros[_indice].ToString();
            _texto.color = colorDelNumero;
            AplicarElPeso();
        }

        /// <summary>
        /// Negrita y contorno. Se vuelve a aplicar en cada fotograma pero SOLO si el
        /// valor cambió, para que se puedan afinar en vivo durante Play sin escribir
        /// en el material sesenta veces por segundo.
        /// </summary>
        private void AplicarElPeso()
        {
            if (_texto == null) return;

            var estilo = negrita ? FontStyles.Bold : FontStyles.Normal;
            if (_texto.fontStyle != estilo) _texto.fontStyle = estilo;

            if (!Mathf.Approximately(_texto.outlineWidth, grosorDelContorno))
                _texto.outlineWidth = grosorDelContorno;
        }

        private void Colocar(Camera cam)
        {
            if (_indice >= _recorrido.Count) return;
            if (!LimitesDe(_recorrido[_indice], out var caja, out _))
            {
                // La pieza puede estar desactivada en este instante. No se avisa en
                // cada fotograma: se deja el número donde estaba.
                return;
            }

            var meta = new Vector3(caja.center.x,
                                   caja.max.y + holguraSobreLaPieza,
                                   caja.center.z);

            AplicarElPeso();

            var t = _lienzo.transform;
            t.position = meta;

            // El hilo baja hasta el CENTRO del equipo, no hasta su tapa: un trozo
            // corto de línea sobre la tapa no dice de qué cuelga, y el problema era
            // justamente ese.
            if (_hilo != null)
            {
                _hilo.widthMultiplier = grosorDelHilo;
                _hilo.SetPosition(0, meta);
                _hilo.SetPosition(1, caja.center);
            }

            // La caja mide AltoDeLaCaja píxeles de alto, de modo que la escala
            // convierte el alto pedido en metros a unidades de lienzo.
            t.localScale = Vector3.one * (altoDelNumero / AltoDeLaCaja);

            Vector3 contra = meta - cam.transform.position;
            contra.y = 0f;
            if (contra.sqrMagnitude < 0.0001f) return;

            var objetivo = Quaternion.LookRotation(contra.normalized, Vector3.up);
            t.rotation = giroSuavizado > 0f && !_reciencolocado
                ? Quaternion.Slerp(t.rotation, objetivo, Time.deltaTime * giroSuavizado)
                : objetivo;
            _reciencolocado = false;
        }

        /// <summary>
        /// Escribe en consola, al arrancar, dónde ha calculado cada número y con
        /// cuántas mallas.
        ///
        /// Existe porque un número mal colocado y un número bien colocado que la
        /// perspectiva hace parecer mal colocado se ven igual con las gafas puestas,
        /// y no hay forma de distinguirlos discutiendo. Con esto se compara la
        /// posición calculada contra la del equipo en la vista de escena.
        ///
        /// Una pieza con 'mallas=0' es un error de verdad: su clave no tiene ningún
        /// renderer indexado y el número se quedará donde estuviera.
        /// </summary>
        private void DiagnosticoDeLasPosiciones()
        {
            for (int i = 0; i < _recorrido.Count; i++)
            {
                var clave = _recorrido[i];
                if (!LimitesDe(clave, out var b, out int mallas))
                {
                    Debug.LogWarning($"[GuiaNumerica] {_numeros[i]}: '{clave}' no tiene "
                                     + "ninguna malla indexada. El número no se podrá "
                                     + "colocar.", this);
                    continue;
                }

                Debug.Log($"[GuiaNumerica] {_numeros[i]:00}  {clave}  mallas={mallas}  "
                          + $"centro=({b.center.x:F2}, {b.center.y:F2}, {b.center.z:F2})  "
                          + $"tamaño=({b.size.x:F2}, {b.size.y:F2}, {b.size.z:F2})", this);
            }
        }

        private Camera Camara()
        {
            if (_cam != null && _cam.isActiveAndEnabled) return _cam;
            _cam = Camera.main;
            return _cam;
        }
    }
}
