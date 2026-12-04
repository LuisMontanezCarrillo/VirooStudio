# Bloque A · Lo que hay que cablear y lo que hay que comprobar en la sala

Ajustes posteriores a las pruebas con estudiantes del 29 de septiembre de 2026.
Plan avalado el 14 de octubre de 2026. Ver `handshake_ajustes_tras_pruebas.md`.

El bloque A cierra lo que obligó a detener las pruebas. Son tres arreglos y dos
de ellos **no necesitan que usted toque nada**.

| | Qué se arregló | Qué le toca a usted |
|---|---|---|
| **A1** | El aro del suelo que no se veía con las gafas | Nada |
| **A2** | El gatillo, también en el cuestionario | Nada |
| **A3** | Que la dispersión no viaje de un reto al siguiente | La parte 2 de este documento |

Todo el código compila. Verificado con el compilador de Unity contra los
ensamblados reales del proyecto, los de VIROO incluidos.

---

# Parte 1 · Lo que ya está hecho

## A1 · El aro del suelo

**Qué pasaba.** Con las gafas puestas se veía el cartel y no se veía el aro. O
sea que el componente sí corría: lo que fallaba era cómo se dibujaba el disco.

**Por qué.** El aro era un cilindro creado en tiempo de ejecución al que se le
modificaba el material a mano para volverlo translúcido. El proyecto renderiza en
**Single Pass Instanced**, modo en el que el material tiene que saber dibujarse en
los dos ojos de una sola pasada. Un material manipulado por código es justo lo
que se ve bien en la vista mono del editor y falla en el visor. El cartel no
sufre el problema porque es un lienzo de interfaz.

**Qué se hizo.** El aro se construye ahora igual que el cartel: un lienzo en
espacio de mundo tendido en el suelo, con una textura generada por código. Una
textura son datos, no una variante de shader: no se elimina al compilar y no
depende del modo estéreo.

**No hay nada que cablear.** La guía sigue creándose sola.

## A2 · El gatillo

**Qué pasaba.** El cuestionario seguía exigiendo el botón lateral del mando, pese
a que `GatilloComoSelect` ya estaba en la escena.

**Por qué.** Ese componente solo reasignaba `selectInput`, que es lo que escuchan
los ocho `XRSimpleInteractable` de la escena (casillero, maniquí, lavamanos,
logos, pausa). Los botones del cuestionario son interfaz de Unity y van por
`uiPressInput`, que nunca se tocaba. La escena tiene **diez** lienzos con
`TrackedDeviceGraphicRaycaster`, o sea diez sitios que dependían de esa entrada.

**Qué se hizo.** Ahora reasigna las tres entradas: `selectInput`, `activateInput`
y `uiPressInput`. Se le quitó la ventana de 25 segundos, que dejaba sin reasignar
a quien entrara tarde a la sala, y se le añadió registro del binding original.

**No hay nada que cablear.**

---

# Parte 2 · A3, la reunión de llegada al reto 3 (ya cableada: solo comprobar)

## Qué pasaba

Esto es lo mismo que A1, visto dos retos más tarde:

1. No se ve la marca, así que el participante no va a ella.
2. Se agota la espera y el código avisa: *"Se agotaron los N s de espera a X m de
   la marca. Se avanza igualmente."*
3. El teletransporte de VIROO conserva las posiciones relativas, de modo que esa
   desviación viaja al reto siguiente y se suma a la del salto anterior.

**Una sospecha que resultó falsa.** Se pensaba que el contenido del reto 3 estaba
demasiado lejos. Medido sobre la escena, el tablero queda **entre 0,72 m y
1,87 m** de los puntos de llegada. No está mal colocado.

**Qué se hizo en el código.** `ReunionEnElCentro` tiene una casilla nueva,
**Solo Reunir**. Con ella marcada, la reunión no hace saltar a nadie: solo pide a
cada uno que vaya a su marca y, al llegar, dispara **Al Terminar La Reunión**.

**Qué hay cableado.** Una reunión de ese tipo en el destino del salto al reto 3,
enganchada a lo que ocurre justo después de aterrizar. **Ya está hecho**: cuando
se escribió esta guía había que montarlo, y se montó. Lo que queda es comprobar
que sigue en su sitio, y de eso van las comprobaciones de más abajo.

**Por qué no cuesta tiempo.** Si nadie viene desviado, cada uno está ya sobre su
marca al aterrizar y la reunión termina en el acto.

---

## Lo que hay en la escena ahora mismo

Leído del archivo de escena, no de memoria. Le sirve para reconocer el terreno
antes de tocarlo.

| Objeto en la jerarquía | Qué lleva |
|---|---|
| `Root / Avance_Reto1` | Un `ReunionEnElCentro` y un `AvanceEnGrupo`, los del paso del reto 1 al 2 |
| `Root / Avance_Reto2` | Un `ReunionEnElCentro` y un `AvanceEnGrupo`, los del paso del reto 2 al 3 |

Los cuatro puntos de llegada del reto 3 están en:

```
Root / Planta_Piloto / Punto_Inicio_Escena3
Root / Planta_Piloto / Punto_Inicio_Escena3 / Punto_Inicio_Escena3_B
Root / Planta_Piloto / Punto_Inicio_Escena3 / Punto_Inicio_Escena3_C
Root / Planta_Piloto / Punto_Inicio_Escena3 / Punto_Inicio_Escena3_D
```

Fíjese en que **B, C y D son hijos del primero**. Hay que desplegar
`Punto_Inicio_Escena3` con la flechita para verlos.

---

## El orden de las marcas importa, y no es el que parece

**Esto es lo que había que mirar antes de escribir la guía, y la versión anterior
de este documento lo tenía mal.**

`ReunionEnElCentro` reparte las marcas por orden: al primer participante le toca
el elemento 0 del array, al segundo el 1, y así. Así que el orden decide a dónde
se le pide ir a cada uno.

> **Cifras rehechas el 4 de diciembre de 2026.** Las de antes estaban calculadas
> **para dos visores**, y además una de ellas dependía de `Marca_Reto2_B`, que se
> movió 20 cm el 3 de diciembre para que el silo de leche cruda no tapara el
> tablero. Las de abajo son para **cuatro** y con las posiciones de hoy.

Cómo se calcula: en el reto 2 cada uno está sobre su `Marca_Reto2_*`, desplazado
respecto de `Punto_Destino_Planta`, que es donde aterrizó el grupo al llegar al
reto 2. El salto conserva ese desplazamiento, así que se le suma a
`Punto_Inicio_Escena3` para saber dónde cae cada uno.

| Participante | Está sobre | Aterriza desplazado | Marca asignada | Tiene que andar |
|---|---|---|---|---|
| 1.º | `Marca_Reto2_A` | 1,02 m izq. | `_B` (elem. 0) | **0,12 m** |
| 2.º | `Marca_Reto2_B` | 0,49 m der. | `_C` (elem. 1) | **0,41 m** |
| 3.º | `Marca_Reto2_C` | 1,02 m izq., 1,00 m atrás | `Punto_Inicio_Escena3` (elem. 2) | **1,43 m** |
| 4.º | `Marca_Reto2_D` | 0,49 m der., 1,00 m atrás | `_D` (elem. 3) | **1,96 m** |

**Por qué este orden y no otro.** Los dos primeros aterrizan prácticamente encima
de `_B` y `_C`, de modo que su reunión termina sola. Los dos últimos vienen de la
fila de atrás del reto 2 y por eso tienen que caminar: eso es geometría, no un
error de cableado, porque las cuatro marcas de llegada están casi en línea
mientras las del reto 2 están en dos filas separadas 1 m.

Se comprobó la única alternativa razonable —intercambiar los elementos 2 y 3— y
sale **peor**: el tercero tendría que andar 2,16 m en vez de 1,43, y el máximo del
grupo subiría de 1,96 m a 2,16 m. El orden actual es el mejor de los dos.

**Y el orden obvio sería un error.** Si se pusiera primero `Punto_Inicio_Escena3`
y luego `_B`, al primero se le pediría caminar 1,02 m hacia la derecha y al segundo
1,59 m hacia la izquierda: **se cruzarían**, dos personas a ciegas dentro de sendos
visores, que es exactamente lo que el diseño de marcas separadas existe para
evitar.

**Con el orden actual no se cruza nadie.** Los únicos dos recorridos que podrían
cortarse son los del tercero y el cuarto, que van en diagonales opuestas; resueltas
las dos rectas, se cortan **más allá del final** del recorrido del tercero, así que
dentro de los tramos que cada uno recorre no hay cruce.

Una salvedad honesta: este cálculo da por supuesto que el teletransporte de VIROO
conserva el desplazamiento de cada persona respecto al punto que ancla el salto.
Es lo que dice la documentación del proyecto y lo que explica lo que usted vio,
pero no lo he podido ejecutar. La consola de la sala lo confirmará, porque imprime
a cuántos metros de su marca está cada uno.

---

## Las comprobaciones

> ### ⚠️ ESTO YA NO HAY QUE CABLEARLO. NO LO CREE.
>
> **Esta parte decía «cree el objeto `Reunion_Llegada_Reto3`», y el objeto ya
> existe.** Está en `Escena 1.unity`, línea **43757**, montado y enganchado. Se
> reescribió el **4 de diciembre de 2026**, cuando la auditoría de cierre lo
> detectó.
>
> **Si sigue los pasos en su versión antigua, crea un duplicado**: dos componentes
> de reunión en lugar de uno, la reunión se convoca dos veces y el comportamiento
> pasa a ser impredecible el día de la prueba.
>
> Lo que sigue es **la misma información convertida en comprobación**: los valores
> son los que tiene que haber, de modo que sirve para verificar que nadie los ha
> movido. Si alguno no cuadra, ahí está escrito cuál debe ser y por qué.

### 0 · Preparar

1. Abra Unity y cargue **`Assets/Scenes/Escena 1.unity`**.
2. Abra la consola: menú **Window → General → Console**. Déjela visible.
3. Compruebe que no hay errores rojos de compilación. Si los hay, pare y avíseme.

### 1 · Que el objeto está donde debe

1. En la ventana **Hierarchy**, escriba `Reunion_Llegada_Reto3` en el buscador.
2. Tiene que aparecer, como **hijo de `Avance_Reto2`**.
3. Al seleccionarlo, el Inspector muestra **un** componente **Reunión en el
   centro**, y solo uno.

> **Si apareciera más de uno**, o hubiera dos objetos con ese nombre, alguien
> siguió la versión antigua de esta guía. Deje uno y borre el resto: el bueno es el
> que esté enganchado al evento del punto 3.
>
> **Si no apareciera nada**, borre el texto del buscador y despliegue `Root` →
> `Avance_Reto2` a mano; el buscador de la jerarquía a veces no encuentra objetos
> desactivados.

4. Borre el texto del buscador antes de seguir.

> **Su posición da igual**, y por eso no se comprueba. Este componente no usa su
> propia transformada para nada: solo mira las marcas que tiene asignadas.
>
> **Y tiene que estar en un hijo, no sobre `Avance_Reto2`.** Ese objeto ya tiene su
> propia reunión, y además el componente busca un `AvanceEnGrupo` en su mismo
> objeto y se lo asignaría solo. Aquí ese campo tiene que quedar vacío.

### 2 · Que los campos siguen bien

**2.1 · Marcas.** Es lo único delicado, y lo único que conviene mirar con calma.

Despliegue **Marcas**. Tiene que haber **cuatro**, en **este orden exacto**:

| Hueco | Qué tiene que haber |
|---|---|
| `Element 0` | **`Punto_Inicio_Escena3_B`** |
| `Element 1` | **`Punto_Inicio_Escena3_C`** |
| `Element 2` | `Punto_Inicio_Escena3` (el padre) |
| `Element 3` | `Punto_Inicio_Escena3_D` |

El orden no es cosmético y está explicado en la sección anterior:
`ReunionEnElCentro` reparte por índice, así que el orden decide a quién se le pide
ir a dónde. Un orden distinto hace que dos personas se cruzen a ciegas.

> **Para verlos en la jerarquía**, despliegue `Root` → `Planta_Piloto` →
> `Punto_Inicio_Escena3`: **B, C y D son hijos del primero**.
>
> **Si algún hueco dijera `None (Transform)`**, se perdió la referencia. Arrastre
> el que falte desde la jerarquía, respetando el orden de la tabla.

**2.2 · El resto.**

| Campo en el Inspector | Valor que debe tener | Por qué |
|---|---|---|
| **Radio** | `0.8` | El mismo que usan las otras dos reuniones |
| **Mirar Hacia** | **vacío** (`None`) | Ya llegan mirando bien: el salto no gira a nadie y en el reto 2 ya se les exigió la orientación |
| **Esperar A Que Termine** | **vacío** (`None`) | No hay locución que respetar al aterrizar |
| **Espera Adicional** | `0` | |
| **Caminar Mientras Habla** | **desmarcado** | No hay locución, así que no aplica |
| **Avance** | **vacío** (`None`) | Esta reunión no hace saltar a nadie. Si hubiera algo aquí, **saltarían otra vez** |
| **Espera Maxima** | `20` | Veinte segundos para colocarse. Ver la nota de abajo: este valor se fijó cuando había dos visores |
| **Solo Reunir** | **MARCADO** | Sin esto el componente da error por no tener Avance |
| **Guia Automatica** | **marcado** | Es lo que dibuja el aro y el cartel |
| **Log** | **marcado** | Déjelo encendido para la sesión en la sala |

> **Sobre «Espera Maxima = 20».** Cuando se escribió ese valor había **dos**
> visores, y el que más lejos aterrizaba quedaba a 0,21 m: veinte segundos
> sobraban. Con **cuatro**, el tercero y el cuarto aterrizan en la fila de atrás y
> tienen que caminar bastante más —ver la tabla de la sección anterior—. Sigue
> pareciendo suficiente, pero es uno de los valores a mirar en la sala: si alguien
> no llega a tiempo, la consola lo dice con *«Se agotaron los 20 s de espera a X m
> de la marca»*, y ahí tiene el número exacto para subirlo con criterio.
>
> **Si «Solo Reunir» no apareciera**, Unity no ha recompilado. Vuelva a la ventana
> de Unity y espere a que termine la barrita de abajo a la derecha.

### 3 · Que sigue enganchado al salto

1. Seleccione **`Avance_Reto2`** en la jerarquía.
2. En el Inspector, componente **Avance en grupo**, sección **Avisos para la
   interfaz**, evento **`Despues Del Salto`**.
3. Entre sus filas tiene que haber **una** que se lea exactamente así:

   ```
   Runtime Only  |  Reunion_Llegada_Reto3  |  ReunionEnElCentro.Convocar
   ```

> **Verificado el 4 de diciembre** leyendo el archivo de escena: ese evento apunta
> al `ReunionEnElCentro` de la línea 43789, que es el que está en
> `Reunion_Llegada_Reto3` (línea 43757). Está bien.
>
> **Si esa fila faltara**, se repone así: **+** en el evento, arrastre
> `Reunion_Llegada_Reto3` al hueco `None (Object)`, y en el desplegable
> `No Function` elija **`ReunionEnElCentro` → `Convocar ()`**. Ojo: la sección de
> `ReunionEnElCentro`, no las de `GameObject` ni `Transform`; y `Convocar ()`, no
> `Convocar` bajo el encabezado *Static Parameters*.
>
> **Si hubiera dos filas con ese mismo `Convocar`**, la reunión se convoca dos
> veces. Borre una.

### 4 · Guardar solo si ha cambiado algo

Si no ha tenido que tocar nada, **no guarde**: así el archivo de escena no cambia y
no aparece un diff que luego haya que explicar. Si repuso algún campo, **Ctrl+S**.

---

## Comprobación sin visor, antes de ir al laboratorio

Esto se puede hacer usted solo, en el editor, y detecta casi cualquier error de
cableado.

1. Pulse **Play**.
2. Avance hasta el reto 2 o fuerce el avance con **Ctrl+Shift+F**.
3. Cuando el grupo salte al reto 3, mire la consola. Debe ver, **en este orden**:

   ```
   [ReunionEnElCentro] Anunciando el fin (...)          <- la reunión del reto 2
   [AvanceEnGrupo] ...                                   <- el salto
   [ReunionEnElCentro] Reunidos en el destino (...)      <- la reunión nueva
   ```

4. La tercera línea, **"Reunidos en el destino"**, es la prueba de que quedó bien.

| Lo que ve | Qué significa | Qué hacer |
|---|---|---|
| Aparece "Reunidos en el destino" | Cableado correcto | Siga al laboratorio |
| No aparece la tercera línea | El evento `Despues Del Salto` no quedó enganchado | Repita el paso 5 |
| *"Falta el AvanceEnGrupo: el grupo no avanzará"* | Se le olvidó marcar **Solo Reunir** | Vuelva al paso 4.2 |
| Salta dos veces al reto 3 | Puso algo en el campo **Avance** | Vacíelo |
| *"No hay AvanceEnGrupo asignado"* como aviso amarillo | Lo mismo: falta **Solo Reunir** | Vuelva al paso 4.2 |

**Lo que NO hace falta cablear:** el reinicio entre tandas. `ReinicioDeExperiencia`
busca por su cuenta todo lo que sepa reiniciarse, así que el componente nuevo
entra solo. No lo añada a ninguna lista.

---

## Las esperas, ya alineadas

Había **dos esperas distintas** con el mismo nombre en componentes vecinos. Cuando
usted pidió bajar la espera a 45, la bajé en el **Avance en grupo**, pero el
`ReunionEnElCentro` de al lado seguía en **60 segundos**: si alguien no encontraba
su marca, la reunión lo esperaba un minuto entero antes de rendirse. Eso era parte
de la transición larga que usted midió.

El 27 de octubre de 2026 las puse en 45 en los dos sitios. Estado actual de las
tres esperas de la escena:

| Objeto | Componente | Espera Maxima | Por qué |
|---|---|---|---|
| `Root / Avance_Reto1` | `ReunionEnElCentro` | **45 s** | alineada con su avance |
| `Root / Avance_Reto1` | `AvanceEnGrupo` | 45 s | ya estaba |
| `Root / Avance_Reto2` | `ReunionEnElCentro` | **45 s** | alineada con su avance |
| `Root / Avance_Reto2` | `AvanceEnGrupo` | 45 s | ya estaba |
| `Root / Reunion_Llegada_Reto3` | `ReunionEnElCentro` | 20 s | es una recolocación, no una puerta: nadie se queda atrás por ella |

Las dos de 45 están cambiadas en el archivo de escena. Si Unity tenía la escena
abierta sin guardar, descártela y vuelva a abrirla para que el Inspector muestre
el valor nuevo.

---

# Parte 3 · Lista de comprobación en la sala

Esto es lo único que yo no puedo hacer. **Nada del bloque A está verificado hasta
que se compruebe con las gafas puestas**, porque el defecto de A1 consistía
precisamente en verse bien en el editor y no verse en el visor.

Basta una sesión corta, con dos visores y usted en el escritorio. Deje la consola
visible.

### 1. El aro, que es lo que detuvo las pruebas

- [ ] Al terminar el reto 1, con las gafas puestas, **¿se ve el aro en el suelo?**
- [ ] ¿Cambia de color, de amarillo a verde, al pisarlo?
- [ ] ¿Se sigue viendo el cartel con los metros que faltan?

**Si el aro sigue sin verse**, apunte si el cartel sí se ve. Esa pareja de datos
distingue entre un problema de dibujo y uno de posición, y sin ella volveríamos a
adivinar.

### 2. El gatillo

- [ ] Casillero, maniquí y lavamanos responden **al gatillo**.
- [ ] Los botones **A, B y C del cuestionario** responden **al gatillo**.
- [ ] El botón lateral **ya no hace falta** en ningún sitio.
- [ ] Copie de la consola las líneas que empiezan por `[GatilloComoSelect]`. Dicen
      qué entrada usa de verdad el rig de VIROO, y es la primera vez que lo vamos
      a saber.

### 3. La llegada al reto 3

- [ ] La transición al reto 3 **ya no es caótica**.
- [ ] Copie la línea de la consola que dice a cuántos metros de su marca está cada
      uno al aterrizar. **Es el dato que confirma o desmiente el cálculo de arriba.**
- [ ] Nadie tiene que salirse de la zona por la que se camina para llegar a su
      marca.
- [ ] El tablero queda al alcance desde donde cada uno acaba.

### 4. Lo que conviene anotar aunque no sea del bloque A

- [ ] ¿Se oye la voz por encima del ruido de la planta? (Es el bloque B, y la peor
      nota del instrumento: 4,5 sobre 7.)
- [ ] ¿Cuánto tarda la transición del reto 1 al reto 2, de principio a fin?
- [ ] ¿Alguien refiere molestia, y de qué tipo?

---

## Si algo sale mal

Apunte **qué vio**, no qué cree que falla. En la sesión del 29 de septiembre el
dato que más sirvió fue uno pequeño: que el cartel se veía y el aro no. Eso solo
se sabe mirando.
