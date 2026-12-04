# Bloque D2 · La guía numérica sobre el pasteurizador 3D

Este documento reconstruye el cableado del objeto `Guia_Numerica`, que hoy ya
está en `Escena 1.unity`. Se escribe después de haberlo armado, no antes, porque
el montaje original se hizo sobre la marcha en una sesión de trabajo y de esa
sesión no quedó constancia en el repositorio.

Todo lo que se afirma aquí está leído del repositorio: los valores de los campos
salen del YAML de la escena y las rutas, de la jerarquía. No hay nada tomado de
un documento de planeación.

**Si el objeto ya existe y funciona, no hay que hacer nada.** Esta guía sirve
para dos cosas: comprobar que lo que hay es lo que debería haber, y volver a
armarlo si la escena se rehace.

---

## Por qué existe este componente

La nota 7 de `AUDITORIA_AJUSTES_TRAS_PRUEBAS.md` recoge un hallazgo de las
pruebas con estudiantes, respaldado casi literalmente por el instrumento: *«En el
equipo sería importante tener numerado cada uno de los componentes y poder
explorar los componentes en el orden del diagrama presentado anteriormente»*.

El problema real no era estético. Las piezas del pasteurizador 3D son pulsables
todas a la vez y nada indica por dónde empezar ni qué sigue, de modo que cada
estudiante explora a su manera y el orden del proceso —que es justamente lo que
se enseña— no se transmite.

La auditoría daba el hallazgo por costoso porque *«el registro no tiene orden»*.
Eso era cierto de `PasteurizerPartsRegistry`, que indexa por nombre y por
subsistema, pero no de los datos: los títulos de `subsystems.json` ya traían el
número delante, de `1) TANQUE DE RECEPCION DE LECHE CRUDA` hasta la 11. Alguien
dejó el recorrido escrito y el rótulo nunca se construyó; `showLabel` se
declaraba en `PasteurizerSubsystemDatabase` y no lo leía nadie.

---

## Lo que el componente hace solo

Conviene decirlo antes de los pasos, porque reduce el cableado a casi nada.

**La numeración no se cablea.** Se lee de `subsystems.json` al arrancar: se toman
las piezas con `showLabel` marcado, se conservan las que tienen un título que
empieza por `N)` y se ordenan por ese número. Añadir o quitar una pieza del
recorrido se hace en el JSON, no en el Inspector.

El orden sale del título y no del orden del archivo, y la diferencia importa: en
`subsystems.json` el tanque de recepción de leche cruda está casi al final de la
lista, con la clave `12_Silo_LecheCruda`, y sin embargo es el paso 1 del proceso.
Las claves numeran la lista de partes; los títulos numeran el recorrido
didáctico, y son cosas distintas.

**La posición tampoco se cablea.** Sale de la geometría: se unen los límites de
los renderers de cada subsistema y el número se pone encima. No hay once campos
de posición que acertar a mano, que es exactamente donde esto se habría quedado
a medias.

**Las piezas no se tocan.** El componente se suscribe a `OnPartPinned` del
`PasteurizerHoverHandler` que ya existía. No hay que añadir una fila a once
objetos.

**El tablero de control queda fuera sin excluirlo a mano.** Lleva `showLabel`
pero su título no empieza por un número, porque no es un paso del proceso sino
desde donde se supervisan todos.

---

## Antes de empezar

Deje que Unity recompile y confirme en la Console que **no hay errores**. Luego
compruebe que el componente aparece en el menú `Add Component` bajo
`ViroLab / Pasteurizador / Guía numérica del recorrido`. Si no está, no
recompiló y lo demás no tiene sentido.

**La trampa que ya costó tres rondas en otros bloques:** los valores que escriba
en el Inspector **con Play activo se descartan al salir**. Escriba con Play
apagado y pulse `Ctrl+S`.

---

## Paso 1 — Crear el objeto

En la jerarquía, clic derecho sobre **`Root`** → `Create Empty`. Nómbrelo
**`Guia_Numerica`**.

Su ruta queda en `Root / Guia_Numerica`, colgando directamente de la raíz y no
del pasteurizador. Es a propósito: el componente no se mueve con el equipo ni
depende de él, solo lo consulta.

Deje el `Transform` en **Position 0 · 0 · 0**, **Rotation 0 · 0 · 0** y
**Scale 1 · 1 · 1**. Ninguno de los tres se usa: el número se coloca por
geometría y su tamaño es un campo del componente, no del `Transform`.

---

## Paso 2 — Añadir el componente y llenarlo

`Add Component` → `Guía numérica del recorrido`.

### Referencias

| Campo | Valor | Por qué |
|---|---|---|
| `Registry` | **vacío** | se busca solo en `Awake` con `FindFirstObjectByType` |
| `Hover` | **vacío** | igual; es el `PasteurizerHoverHandler` de la escena |

Los dos huecos se dejan vacíos **a propósito**. Es el detalle que más fácil se
pierde al rehacer la escena, porque un campo vacío se lee como un olvido.

### Aspecto

| Campo | Valor en la escena | Por qué |
|---|---|---|
| `Alto Del Numero` | **0.3** | metros; a diez metros un número de 30 cm ocupa 1,7 grados de ángulo visual |
| `Negrita` | **marcada** | es lo que engorda el trazo; subir solo el contorno lo emborrona |
| `Grosor Del Contorno` | **0.32** | da cuerpo y separa la cifra del acero claro del equipo |
| `Holgura Sobre La Pieza` | **0.25** | metros que se levanta sobre la pieza, para no quedar incrustado en la malla |
| `Color Del Numero` | **R 1 · G 0.76 · B 0.18 · A 1** | ámbar; contrasta con el acero y no se confunde con el rojo de alarma |
| `Dibujar Por Encima` | **marcada** | se ve aunque la pieza quede detrás de otra |
| `Giro Suavizado` | **6** | en 0 gira al instante y da tirón |

Los siete valores de arriba están en el YAML de la escena, `negrita: 1` y
`grosorDelContorno: 0.32` incluidos. *(Esto corrige una nota anterior de este
mismo documento, que decía que esos dos no aparecían en el YAML por haberse
añadido después del último guardado. Sí aparecen —comprobado el 4 de diciembre
de 2026— y con el valor de la tabla.)* Los tres campos de aspecto se aplican **en vivo durante Play**, con
guarda de cambio para no escribir en el material sesenta veces por segundo, de
modo que se pueden afinar mirando.

### Hilo hasta la pieza

| Campo | Valor | Por qué |
|---|---|---|
| `Dibujar El Hilo` | **marcada** | ver abajo |
| `Grosor Del Hilo` | **0.012** | metros |

El hilo no es decoración. Un número que se dibuja por encima de todo parece
posado sobre el equipo que tenga delante, aunque esté metros detrás; es una
ilusión de perspectiva, no un error de posición, y la línea la deshace.

### Comportamiento

| Campo | Valor en la escena | Por qué |
|---|---|---|
| `Empezar Oculto` | **sin marcar** | el número aparece al cargar la escena |
| `Avanzar Con Cualquiera` | **marcada** | pulsar otra de las once también avanza |
| `Log` | **marcada** | déjela encendida hasta la sesión en sala |

`Avanzar Con Cualquiera` merece un párrafo. Sin marcar, el número solo avanza
con la pieza correcta y se queda esperando indefinidamente si el estudiante pulsa
otra; marcada, el recorrido se adapta a quien explora por su cuenta en vez de
bloquearse. Es la misma decisión que se tomó en los tableros de pasos con
`Cumplir Marca Los Anteriores`: el estudiante manda, el tablero lo sigue.

---

## Paso 3 — La fila del evento al terminar el recorrido

Una sola fila, y va en el propio `Guia_Numerica`.

### ① Abrir la lista correcta

En el Inspector de `Guia_Numerica`, baje hasta el apartado
**`Al terminar el recorrido`**:

```
  Al terminar el recorrido
     Al Completar El Recorrido    <-- ESTA
     Log
```

### ② Comprobar que está en el sitio correcto

`Al Completar El Recorrido` debe estar **vacía**: `List is Empty`.

### ③ Añadir la fila

El **`+`** de la lista.

### ④ Arrastrar el objeto

En la lupa de la jerarquía escriba `Guion_Reto2`. Su ruta es
`Root / Guion_Reto2`. Borre luego el texto de la lupa y arrastre el objeto al
hueco `None (Object)`.

### ⑤ Elegir el método

`AlCompletarElRecorrido` es un `UnityEvent` **sin argumento**, de modo que el
menú sale **sin partir**: no hay bloque `Dynamic` ni `Static Parameters`, los
componentes aparecen directamente. Elija `GuionDePasos` → **`Cumplir (int)`**.
Señal de acierto: aparece la casilla numérica.

### ⑥ Escribir el número

Escriba **`1`**. No es el valor por omisión, que es 0, así que hay que
cambiarlo. Es el segundo de los cuatro pasos del tablero del reto 2, el que dice
`Recorre el pasteurizador 3D y consulta sus partes`, y el recorrido completo es
justo lo que lo cumple.

### ⑦ Cómo queda

```
  [ Runtime Only  v ]  [ GuionDePasos.Cumplir  v ]
  [ Guion_Reto2 (GuionDePasos) ]
  [ 1 ]
```

`Al Completar El Recorrido`: **1 entrada**.

### ⑧ Guardar

`Ctrl+S`.

---

## Comprobación en Play

Con `Log` marcada, la Console dice si el montaje quedó bien antes de que haya que
mirar el equipo.

**Al arrancar** debe aparecer una línea con el tamaño del recorrido:

```
[GuiaNumerica] Recorrido de 11 piezas, de la 1 a la 11.
```

Si en su lugar sale el aviso de que no encontró ninguna pieza numerada, el
problema está en `subsystems.json`, no en el cableado: o los títulos perdieron
el `N)`, o `showLabel` se desmarcó. El componente se desactiva solo en ese caso.

**Enseguida** sale el diagnóstico de posiciones, una línea por pieza:

```
[GuiaNumerica] 08  12_Tanque_Producto  mallas=1  centro=(...)  tamaño=(0,98, ...)
```

Esa tabla es la herramienta de diagnóstico más útil del componente. Un `tamaño`
desproporcionado o un `mallas` muy alto delatan que se está midiendo más de lo
que se cree, que es exactamente el fallo que puso el número 8 sobre el
intercambiador de placas.

**Al pulsar cada pieza**, una línea por avance, y al final:

```
[GuiaNumerica] Recorrido completo.
```

Después de esa línea, el segundo paso del tablero del reto 2 debe quedar marcado.
Si la línea sale y el paso no se marca, el problema está en la fila del paso 3 y
no en el componente.

**Apague `Log` antes de la sesión en sala.** Deja la Console limpia para lo que
sí hay que vigilar.

---

## Los tres tropiezos, para no repetirlos

Si alguna vez hay que rehacer esto desde cero, estos tres fallos van a volver a
aparecer. Son más caros que la función misma.

**El número sobre la pieza equivocada.** El 8 salía encima del intercambiador de
placas. El prefab conserva los tanques paramétricos antiguos **desactivados**
—`PasteurizerFBXReplacements` los apaga al sustituirlos— y dos nombres distintos
resuelven a `12_Tanque_Producto`, de modo que al medir incluyendo inactivos se
medía el fantasma: veinticuatro mallas y una caja de 4,99 m en lugar de una malla
de 0,98 m. La corrección es saltarse todo renderer apagado o fuera de la
jerarquía activa.

**`Dibujar Por Encima` sin efecto.** TextMeshPro no tiene propiedad `ZTest`; es
otro shader, `TextMeshPro/Distance Field Overlay`. Y el cambio hay que hacerlo
sobre una **copia** del material, porque `fontMaterial` puede venir compartido y
el `ZTest Always` se cuela en los textos de los tableros.

**Números fantasma que no se ocultan nunca.** El 1, el 3 y el 9 se quedaban
colgados en la escena incluso tras pulsar su pieza. La causa era
`HideFlags.DontSave` en el lienzo: esa bandera no solo lo deja fuera del
guardado, también lo salva de destruirse al cargar la escena, de modo que cada
ejecución dejaba el suyo. El lienzo pasa a ser hijo del componente, sin bandera,
y al arrancar se barren los que hayan sobrevivido a una corrida anterior.

---

## Esta fila sustituyó a otra, y conviene saberlo

El paso que pide recorrer el pasteurizador tuvo antes otro criterio. El
`PasteurizerHoverHandler` trae su propio aviso, `Al Explorar Lo Suficiente`, que
se dispara al fijar la parte número `Partes Para Dar Por Explorado`, **tres** por
omisión, y así se cableaba el paso 1 en la primera redacción de
`BLOQUE_B2_GUION_RETO2.md`. Esa guía ya lleva la fila **tachada** en su tabla
resumen, y desde el 4 de diciembre también lleva el aviso en su paso a paso.

Esa fila **ya no está activa**. En la escena, la modificación del prefab deja
`AlExplorarLoSuficiente.m_PersistentCalls.m_Calls.Array.size` en **0**; las
rutas `data[0]` que quedan debajo son huérfanas y Unity no las lee. Es el rastro
normal de haber quitado una fila de un evento que vive en un prefab.

Lo que cambia en la práctica: el paso se marcaba al consultar **tres** piezas y
ahora se marca al consultar las **once**. Es más exigente y es lo coherente con
el hallazgo, porque el objetivo era el recorrido ordenado completo y no una
muestra. Pero si en la sesión de sala las once resultan demasiadas para el tiempo
disponible, el camino de vuelta no es tocar código: basta con subir
`Partes Para Dar Por Explorado` y volver a cablear esa fila, o bajar el recorrido
quitando piezas del `showLabel` en `subsystems.json`.

---

## Lo que queda abierto

`Alto Del Numero` está guardado en la escena en **0,30**, que es el valor con el
que se probó. El código trae 0,42 como predeterminado, pero Unity serializa el
valor de la instancia, de modo que el 0,42 solo se aplicará a componentes nuevos.
Si en la sesión de sala la cifra se queda corta de lejos, el campo a subir es ese,
de 0,05 en 0,05, con Play apagado y `Ctrl+S` después.

El componente implementa `IReiniciable`, así que `ReinicioDeExperiencia` lo
devuelve al número 1 entre tandas sin que haya que cablear nada más.
