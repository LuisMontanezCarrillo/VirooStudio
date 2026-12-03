# Bloque D1 · Que los botones del tablero 2D se lean como botones

Cierra la nota 6 de [AUDITORIA_AJUSTES_TRAS_PRUEBAS.md](AUDITORIA_AJUSTES_TRAS_PRUEBAS.md):
*«No se reconocen los botones de control del pasteurizador 2D»*.

**Reparto:** el código ya está escrito y compila. Lo que queda es ejecutar un
menú y mirar el resultado en Play. Son unos diez minutos, y hay que hacerlo
**antes** de la sesión en la sala, porque hasta que no se regenere el tablero la
escena sigue teniendo los botones viejos.

Todo lo que se afirma aquí está leído del repositorio: los valores salen del
código del generador y del YAML de `Escena 1.unity`.

---

## Por qué existe este bloque

Los nueve controles **sí eran botones de Unity**: `PasteurizerSimDashboard.cs`
declara nueve campos `Button` y la escena los tenía cableados. El hallazgo de la
sala no era que faltara el componente, sino que nada en la pantalla decía que
aquello se pudiera pulsar. Tres causas, todas verificadas en la escena:

1. **Eran rectángulos planos sobre un panel casi del mismo color.** Sin borde,
   sin relieve, sin separación visible del fondo del panel (`CTile`).

2. **Al pulsar no pasaba nada visible.** Los veinte `Selectable` de la escena
   usan `Transition = ColorTint` con el `ColorBlock` por omisión, cuyo
   `pressedColor` es un multiplicador de 0,784. Sobre un relleno ya oscuro
   (0,16 · 0,21 · 0,28) eso oscurece unas milésimas: en la práctica, nada.

3. **Y aunque el tinte hubiera servido, se borraba.** `SetBtnColor` escribía
   `GetComponent<Image>().color` del propio botón —la misma imagen que
   `targetGraphic` usa para el tinte— **en cada fotograma**. El tinte de
   pulsación vivía una fracción de fotograma y el siguiente `Update` lo pisaba.

A eso se sumaba un problema de medida: los rótulos crecieron en noviembre
(«Válvula de llenado», «CALENTANDO 65 grados») y seguían metidos en celdas de
50 de alto. El texto se partía a mitad de palabra, y un rectángulo con el texto
cortado se lee como etiqueta, no como botón.

> **Precisión sobre las columnas.** En el generador la rejilla eran dos columnas
> de 121 × 50, pero **eso no es lo que corría**: el propio tablero reconstruye la
> rejilla en `Start` con `AplicarRejillaDeUnaColumna`, que ya la dejaba en una
> sola columna con `altoBotonUnaColumna = 50`. Lo que el bloque D1 arregla no es
> el número de columnas, sino que el generador y el tablero dejen de decir cosas
> distintas: ahora los dos usan 54 de alto y 18 pt de letra.

---

## La idea de la solución

**Separar la imagen que dice el estado de la imagen que responde al dedo.**

Antes había una sola imagen por botón, y dos cosas peleaban por ella. Ahora cada
botón tiene dos:

```
StartBtn            <- Image = BORDE   (lo pinta SetBtnColor: el estado)
└── Relleno         <- Image = RELLENO (es el targetGraphic: el tinte al pulsar)
    └── Label
```

- El **borde** es la imagen del propio objeto del botón, cubre toda la celda y es
  quien recoge el clic. `SetBtnColor` le escribe el color de estado cada
  fotograma, como antes: verde si está activo, azul si está disponible, gris si
  todavía no procede.
- El **relleno** es un hijo metido 4 unidades hacia dentro (`GrosorDelBorde`), con
  `raycastTarget = false`, y es el `targetGraphic` del `Button`. Nadie más lo
  toca, así que el tinte de pulsación por fin sobrevive.

Lo importante de esta estructura: **no hay que cablear nada nuevo en el
Inspector.** Los nueve `Button` siguen siendo los mismos componentes en los
mismos objetos, y los campos serializados de `PasteurizerSimDashboard` siguen
apuntando a ellos. `SetBtnColor` tampoco cambió de cuerpo: escribe la imagen del
objeto, que ahora resulta ser el borde.

---

## Lo que cambió en el código

### `Assets/Scripts/Pasteurizador/Editor/PasteurizerSimDashboardBuilder.cs`

| Qué | Dónde |
|---|---|
| Paleta nueva: `CBtnRelleno` (0,16 · 0,21 · 0,28), `CBtnBorde` (0,33 · 0,50 · 0,62), `GrosorDelBorde = 4` | líneas 36-38 |
| El grid del generador pasa de 2 columnas a **una**, con celda de 238 × 54 calculada —no escrita a mano— desde el ancho real del panel, y el 54 se copia al componente (`dash.altoBotonUnaColumna`) para que lo que se ve en el editor sea lo que corre | el bloque de `anchoDelPanel` |
| `BloqueDeColor(reposo)`: `ColorBlock` de contraste alto — resaltado +25 % hacia blanco, pulsado +55 %, inhabilitado −45 % hacia negro, `colorMultiplier = 1`, `fadeDuration = 0,05` | antes de `BuildButton` |
| `BuildButton` reescrito: borde + `Relleno` + `Label`, `transition = ColorTint`, `targetGraphic = relleno` | `BuildButton` |
| Los nueve rótulos pasan a una sola constante, `LetraDelBoton = 18`. Antes había tres tamaños escritos a mano (16, 14, 13) que **nunca llegaban a verse**: `minFontSize = 18f` del tablero sube en `Awake` todo lo que esté por debajo dentro de `PanelControl`, así que escribir 13 solo engañaba a quien lo leyera | el bloque de llamadas a `BuildButton` |
| INICIAR verde (0,20 · 0,55 · 0,30) y DETENER rojo (0,65 · 0,20 · 0,20) **por `ColorBlock`**, no escribiendo `Image.color` —si no, el tinte volvería a borrarlos | tras crear los botones |
| El generador reasigna `dash.colorBtnOn / colorBtnOff / colorBtnDis` | antes de `dash.duenoLbl` |

El ancho de celda se calcula porque una celda más ancha que su contenedor se sale
del panel sin avisar: el `GridLayoutGroup` no recorta ni reduce. El panel no se
estira —`anchorMin.x` y `anchorMax.x` valen 0 los dos—, así que su ancho es
`offsetMax.x − offsetMin.x` = 280 − 10 = 270, el área de botones deja 16 a la
derecha y el grid 8 a cada lado: 238.

El alto, 54, es el techo y no una preferencia: ocho botones en una columna ocupan
8 × (54 + 6) + 12 = 492 unidades, y del borde inferior del botón de energía (−88)
a la cabecera de los deslizadores (−592) hay 504. Con 56 ya se solaparían.

La reasignación de los tres colores hace falta porque Unity serializa el valor de
la instancia: cambiar el valor por omisión en el script **no toca** el componente
que ya está en la escena. Sin eso, el tablero regenerado seguiría usando los tres
colores viejos.

El cuadro negro que llevaba DETENER delante se retiró: la fuente del proyecto no
trae ese símbolo y salía como un rectángulo vacío. Es lo mismo que pasó con el
triángulo y la flecha circular en noviembre.

### `Assets/Scripts/Pasteurizador/Simulator/PasteurizerSimDashboard.cs`

Dos cambios:

1. Los tres campos de color se redefinieron con un comentario que dice que
   **pintan el borde**, para que nadie los interprete como el fondo del botón.

2. `SetBtnColor` se llama ahora para **los siete botones que tienen estado**, no
   solo para los dos que lo tenían:

```csharp
SetBtnColor(energyBtn,   engine.energyOn);
SetBtnColor(startBtn,    engine.running,     disabled: !engine.energyOn && !engine.running);
SetBtnColor(stopBtn,     false,              disabled: !engine.running);
SetBtnColor(fillBtn,     engine.fillOn,      disabled: !engine.CanFill()      && !engine.fillOn);
SetBtnColor(hotPumpBtn,  engine.pumpHotOn,   disabled: !engine.CanStartHot()  && !engine.pumpHotOn);
SetBtnColor(coldPumpBtn, engine.pumpColdOn,  disabled: !engine.CanStartCold() && !engine.pumpColdOn);
SetBtnColor(milkPumpBtn, engine.pumpMilkOn,  disabled: !engine.CanStartMilk() && !engine.pumpMilkOn);
```

**`disabled` no apaga el botón: solo lo dice.** Ningún botón se vuelve
`interactable = false`, y es una decisión, no un olvido. Las cuatro locuciones
correctivas de la guía por voz —`VO_Sim_E1_FaltaEnergia`,
`VO_Sim_E2_FaltaIniciar`, `VO_Sim_E3_FaltaTemp`, `VO_Sim_E4_FaltaNivel`— solo
suenan si el participante **pulsa** fuera de orden. Un botón inhabilitado no
dispara su `onClick`, y entonces el estudiante que se equivoca no recibe ninguna
explicación: ni sonora ni de ninguna clase. El gris dice «todavía no procede»; si
se pulsa de todos modos, la voz dice por qué.

---

## Qué hay que hacer en Unity

### 1. Salir de Play

Si el editor está en Play, **salga primero**. Todo lo que se escriba en el
Inspector con Play activo se descarta al salir; es la misma advertencia de
[BLOQUE_B4_AFINACION_AUDIO.md](BLOQUE_B4_AFINACION_AUDIO.md). El generador se
niega a ejecutarse en Play y lo avisa con un diálogo, pero conviene no llegar ahí.

### 2. Abrir la escena correcta

`Assets/Scenes/Escena 1.unity`. El objeto `Simulador` tiene que existir en la
jerarquía: es el TV donde vive el tablero. Si no está, el generador avisa y no
hace nada.

### 3. Ejecutar el menú

> **Viroo → Pasteurizador HTST → 13. Crear Dashboard Simulador en el TV**

Si el paso 13 no aplicara los cambios —ha pasado— hay un segundo menú que busca y
borra todos los `_SimDashboard` de la escena, incluidos los huérfanos:

> **Viroo → Pasteurizador HTST → 14. ⟳ FORZAR Rebuild Dashboard (si paso 13 no aplicó)**

**El paso 13 borra `_SimDashboard` entero y lo construye de nuevo.** No es un
parche incremental. Eso tiene tres consecuencias que el propio generador ya
atiende, y conviene saberlas:

- **Vuelve a colocar el tablero** en el TV: `localScale` 0,0018 uniforme,
  `anchoredPosition3D` (−0,1 · 0,4 · 0,45) y rotación local (0 · 90 · 0). Son
  valores medidos en la escena, no estimados.
- **Vuelve a cablear la fila del reto 3.** `_StartOverlay` va dentro de
  `_SimDashboard`, así que nace vacío y la fila *Al Pulsar Empezar →
  GuionDePasos.Cumplir(1)* se perdería. El generador la repone en
  `RecablearElPasoDelReto3`. Pasó el 30 de noviembre de 2026 y se detectó
  contando las filas de evento del archivo de escena: 73 antes, 72 después.
- **Reasigna los tres colores de estado** del componente.

### 4. Guardar la escena

`Ctrl+S`. Sin esto no hay nada hecho.

---

## Comprobación en Play, antes de la sala

Entre en Play y mire el tablero del TV. Son siete comprobaciones; las tres
primeras son las del hallazgo.

1. **Se ven como botones.** Cada uno tiene un borde azul claro de 4 unidades
   alrededor de un relleno oscuro. El borde es lo que los separa del panel.

2. **Al pulsar, el relleno se aclara visiblemente** y vuelve al soltar. Esto es lo
   que no pasaba antes. Pruébelo con el ratón sobre el canvas; no hace falta el
   visor.

3. **Los rótulos caben enteros.** Ninguna palabra partida en «Válvula de
   llenado», «Bomba de producto» ni «Modo de operación». Si alguno se parte, el
   problema es la celda, no la letra: mire `cellW` en el generador.

4. **Los bordes dicen el estado.** Con el lote detenido, ENERGÍA e INICIAR en azul
   (disponibles) y los tres de bombas en gris (todavía no procede). Pulse ENERGÍA:
   su borde pasa a verde. Arranque: INICIAR en verde y DETENER deja el gris.

5. **INICIAR sigue verde y DETENER rojo** en reposo. El color vive en el relleno,
   no en el borde: el borde de los dos lo pisa `SetBtnColor` con el color del
   estado. Dos averías distintas, y conviene no confundirlas:
   - si los dos salen del mismo azul oscuro que los demás, se perdió la
     asignación de `ColorBlock` de INICIAR y DETENER en el generador;
   - si salen **casi negros todos los botones**, alguien volvió a pintar el
     relleno con `CBtnRelleno` en vez de `Color.white`. El tinte del `Selectable`
     se escribe en el `CanvasRenderer` y **multiplica** el color del `Graphic`:
     poner el mismo valor en los dos sitios lo eleva al cuadrado.

6. **Ningún botón está apagado.** Todos responden al clic en todo momento, incluso
   los grises. Pulse una bomba antes de que proceda: tiene que sonar la locución
   correctiva que corresponda. Si no suena nada y el botón no reacciona, alguien
   puso `interactable = false` y se perdió la explicación por voz.

7. **La línea de arriba sigue diciendo de quién es el tablero** y cuántos lotes
   lleva el grupo. La regeneración borra y repone esas etiquetas; si quedaran en
   blanco, `duenoLbl` o `lotesLbl` no se reasignaron.

Si algo de esto falla, el sitio donde mirar es
`PasteurizerSimDashboardBuilder.cs`, no la escena: la escena es un resultado del
generador y se puede volver a producir cuantas veces haga falta.

---

## Lo que este bloque no resuelve

- **El tamaño del texto en el visor.** Las medidas de arriba son unidades de
  canvas a escala 0,0018, es decir, unos 1,8 mm por unidad en el mundo. Si en la
  sala el texto se lee corto o largo, se ajusta subiendo las letras del generador
  y regenerando; no hay nada que medir desde aquí.
- **La imagen borrosa** del visor (nota 10 de la auditoría), que está fuera del
  proyecto.
- **El orden de los controles.** Siguen en el orden del proceso, que es el de
  siempre. La numeración del paso en curso la pone el propio tablero en los
  rótulos, cada fotograma.
