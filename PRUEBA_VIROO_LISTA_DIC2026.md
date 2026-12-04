# Segunda prueba en VIROO — lista de comprobaciones

**Fecha de la lista:** 4 de diciembre de 2026
**Rama:** `bloque-a-ajustes-legibilidad-audio`, commit `a9e0679`
**No sustituye a** `PRUEBA_VIROO_CHECKLIST.md`: aquélla es de agosto, está escrita
para la **primera** visita y se deja intacta como registro de aquella prueba.

Esta lista cubre lo que cambió entre las pruebas de usuario del **29 de septiembre
de 2026** y hoy. No repite lo que ya quedó verificado en agosto.

## Cómo usarla

El orden no es decorativo. Está puesto para que un fallo temprano no le haga
perder la sesión entera:

- La **sección 0** se hace en el PC, hoy, antes de salir. Si algo de ahí falla, no
  hay que ir al laboratorio todavía.
- La **sección 1** es lo que invalida la sesión. Si falla, pare y anote; lo demás
  no se puede interpretar.
- La **sección 2** es lo que **nunca** se ha probado con visor puesto. Es donde
  está el riesgo, y por eso va antes que las confirmaciones.
- La **sección 3** confirma correcciones cuyo comportamiento ya se verificó en el
  editor, pero no en la sala.
- La **sección 5** son decisiones abiertas que se resuelven **mirando**, no
  discutiendo. Lleve la sección 6 a mano para apuntar.

Cada punto dice qué tiene que pasar y, si no pasa, **dónde mirar**. Donde pone
«no probado con visor» es literal: nadie lo ha visto con el casco puesto.

---

## 0. En el PC, antes de salir

Esto no necesita visor ni laboratorio. Son las siete comprobaciones de
`BLOQUE_D1_BOTONES.md`, en Play, mirando el tablero del TV. Las tres primeras son
las del hallazgo 6 de las pruebas de usuario.

- [ ] **0.1 Se ven como botones.** Borde azul claro de 4 unidades alrededor de un
      relleno oscuro. El borde es lo que los separa del panel.
- [ ] **0.2 Al pulsar, el relleno se aclara visiblemente** y vuelve al soltar.
      **Esta es la importante**: es exactamente lo que no pasaba antes. Vale con el
      ratón sobre el canvas.
- [ ] **0.3 Los rótulos caben enteros.** Ninguna palabra partida en «Válvula de
      llenado», «Bomba de producto» ni «Modo de operación». Si se parte, el
      problema es la celda (`cellW` en el generador), no la letra.
- [ ] **0.4 Los bordes dicen el estado.** Lote detenido: ENERGÍA e INICIAR en
      azul, las tres bombas en gris. Pulse ENERGÍA → su borde a verde. Arranque →
      INICIAR en verde.
- [ ] **0.5 INICIAR verde y DETENER rojo en reposo.** Dos averías distintas que
      conviene no confundir: si los dos salen del azul oscuro de los demás, se
      perdió el `ColorBlock` en el generador; si salen **casi negros todos**,
      alguien volvió a pintar el relleno con `CBtnRelleno` en vez de `Color.white`
      (el tinte del `Selectable` se escribe en el `CanvasRenderer` y **multiplica**
      el color del `Graphic`: el mismo valor en los dos sitios lo eleva al
      cuadrado).
- [ ] **0.6 Ningún botón apagado.** Todos responden al clic siempre, incluso los
      grises. Pulse una bomba antes de que proceda: **tiene que sonar** la
      locución correctiva. Si no suena y el botón no reacciona, alguien puso
      `interactable = false` y se perdió la explicación por voz.
- [ ] **0.7 La línea de arriba dice de quién es el tablero** y cuántos lotes lleva
      el grupo. Si está en blanco, `duenoLbl` o `lotesLbl` no se reasignaron.

Si algo de 0.1 a 0.7 falla, el sitio donde mirar es
`PasteurizerSimDashboardBuilder.cs`, no la escena: la escena es un resultado del
generador y se vuelve a producir con el menú 13.

- [ ] **0.8 Sin errores de compilación.** La consola de Unity en 0 errores antes
      de empaquetar.

---

## 1. Lo que invalida la sesión

- [ ] **1.1 Arranca en los cuatro visores** y los cuatro se ven entre sí.
- [ ] **1.2 El gatillo funciona.** Observación 2 de las pruebas de usuario.
      **Pruébelo antes de tocar nada.** La reasignación de `uiPressInput` que se
      hizo en su momento no cambió nada porque el valor ya estaba puesto, así que
      es posible que el defecto original fuera otro y siga ahí. Si falla, apunte
      **qué** no responde (¿el rayo no sale? ¿sale y no pulsa? ¿pulsa a veces?):
      de eso depende dónde buscar.
- [ ] **1.3 El tablero del simulador se ve y se puede pulsar** desde donde se
      coloca el estudiante.

---

## 2. Nunca probado con visor

Por orden de riesgo.

- [ ] **2.1 La puerta de orientación del reto 1.** Es **nueva**: hasta ayer el
      reto 1 era el único avance que no comprobaba hacia dónde mira la gente.
      Ahora `Avance_Reto1.mirarHacia` apunta a `Canvas _Esc2`, el splash de la
      escena 2, a 0,81 m y 5° del +Z medidos desde `Punto_Destino_Planta`.

      Qué tiene que pasar: al pisar su marca, si alguien mira a más de **35°** de
      donde toca, **no** se le da por reunido y la guía se lo indica; al corregir
      el giro, avanza.

      No puede atascar la sesión: el tope de `esperaMaxima` (45 s en esta reunión)
      se evalúa **antes** del giro y pasados avanza igualmente con un aviso en
      consola.

      **Lo que hay que decidir mirando:** si 35° se queda incómodo con el casco
      puesto. Se sube en `toleranciaDeGiro` del mismo componente. Apunte cuántos
      de los cuatro tuvieron que corregir y si les costó entender qué se les pedía.

- [ ] **2.2 Cuatro estudiantes, cuatro marcas, sin solaparse.** Antes había dos
      marcas para cuatro visores en las transiciones, así que dos personas
      ocupaban el mismo sitio. Ahora son cuatro en cada una:

      | reunión | marcas | separación mínima |
      |---|---|---|
      | transición reto 1 | `Marca_Reto1_A/B/C/D` | 1,00 m |
      | transición reto 2 | `Marca_Reto2_A/B/C/D` | 1,00 m |
      | llegada escena 3 | `Punto_Inicio_Escena3` + `_B/_C/_D` | 0,90 m |

      Qué mirar: que nadie acabe dentro de otro, y que **1,00 m sea suficiente
      físicamente en la sala del laboratorio**, que es más estrecha que la escena.
      Si se tocan, se separan más; hay sitio libre comprobado alrededor.

- [ ] **2.3 El contador de lotes del grupo.** Es nuevo y está cableado entero
      (cuatro cables). Qué tiene que pasar: al cerrar un lote, **todos** los
      clientes ven subir la cuenta, y el tablero dice de quién es el lote. Si la
      cuenta se queda en 0 en los demás, el cable que falla es
      `exposedEvent → RegistrarLote`.

- [ ] **2.4 El tablero se ve desde las cuatro marcas del reto 2.** Ayer solo se
      veía desde tres: el silo de leche cruda tapaba la línea desde
      `Marca_Reto2_B`. Se movió la columna derecha (B y D) 20 cm. Compruebe que
      desde las cuatro se puede apuntar al tablero sin asomarse.

- [ ] **2.5 El silo ya no tiene pared invisible.** Su collider era una **esfera**
      de 1,51 m alrededor de un cuerpo de 0,98 m de ancho: sobresalía 0,27 m por
      cada lado. Camine pegado al silo: tiene que poder acercarse hasta tocarlo
      visualmente, sin frenar antes.

---

## 3. Correcciones a confirmar en la sala

Verificadas en el editor, no en el casco.

- [ ] **3.1 Los rótulos sin símbolo delante se leen bien.** Mire dos sitios:
      - el botón de parada dice **«Detener»**, sin cuadrado negro delante;
      - la pista de temperatura dice **«Esperar T calentamiento 65 °C o más.»**,
        sin el signo de «mayor o igual».

      **Corregido el 4 de diciembre lo que decía aquí antes.** Se dijo que esos
      símbolos salían como un cuadro vacío porque la fuente no los trae. No es
      así: el atlas de `LiberationSans SDF` es estático y no los trae, pero esa
      fuente tiene un *fallback* dinámico que se alimenta del mismo
      `LiberationSans.ttf`, y ese TTF sí trae `■`, `≥` y `→`. Se dibujaban. Los
      cambios se quedan porque el texto se lee mejor así, no por un fallo de
      dibujo.

      Esto importa para otra cosa: **el cuestionario del reto 2 sigue usando `≥`**
      («≥15 s a ≥72 °C», preguntas 3 y 4). Se verá bien, pero mírelo en el casco
      y apunte si el signo se distingue a la distancia a la que se lee el panel.
      Si aparece un cuadro vacío en cualquier rótulo, apunte **el texto exacto**:
      sería un carácter que no está ni en el atlas ni en el TTF.

- [ ] **3.2 La locución correctiva de temperatura suena.** Pulse la bomba de
      producto con el calefactor en marcha pero frío: tiene que sonar
      `VO_Sim_E3_FaltaTemp`. **Por qué se comprueba aparte:** esa locución se
      elige buscando el texto `"esperar t calentamiento"` dentro de la pista, y
      la pista se reescribió ayer. Se conservó ese trozo a propósito, pero si
      alguien la vuelve a tocar sin saberlo, la locución deja de sonar sin que
      nada avise.

- [ ] **3.3 Los dos enclavamientos nuevos del motor.**
      - Con la planta en marcha, pulse **Modo de operación**: tiene que negarse y
        decir «Detener la planta antes de cambiar de modo». Antes era el único
        botón sin enclavamiento ni aviso, y está justo encima de DETENER.
      - Tras un ciclo CIP completo, pulse **Iniciar** otra vez: los cinco pasos
        tienen que durar sus 315 s, no consumirse en una décima.

- [ ] **3.4 Las cuatro locuciones correctivas, una por una.** Falta energía,
      falta iniciar, falta temperatura, falta nivel. Se disparan al **cambiar** la
      pista, así que pulsar dos veces el mismo botón mal solo suena una vez: eso
      es correcto, no un fallo.

- [ ] **3.5 El guion del reto 3 apunta al tablero.** Su ancla estaba vacía y se
      asignó. Qué mirar: que la indicación del reto 3 señale al tablero y no al
      suelo o a la nada.

- [ ] **3.6 No falta nada a la vista, y las gafas del reto 1 responden.** Se
      borraron dos objetos `Logo Simulador VR` con el prefab roto. No dibujaban
      nada (cero renderers, comprobado), así que **no** tendría que notarse
      ningún hueco. Si echa en falta algún logo, apúntelo.

      **Pero sí se llevaron algo invisible:** uno de los dos tenía el collider y
      el `XR Simple Interactable` de las gafas, y por eso el 4 de diciembre
      clicarlas no hacía nada. Se rehizo sobre `Logo proyecto 3D` y se comprobó
      en Play. **En sala, apunte a las gafas y pulse el gatillo:** debe sonar la
      voz, aparecer el letrero de pasos, marcarse el paso 1 y apagarse el signo
      de interrogación que flota sobre el logo. Es el único de los cinco
      disparadores del reto 1 que nunca se ha probado con mando.

---

## 4. Desatasco del moderador — ensáyelo antes

**Hágalo una vez antes de que entren los estudiantes.** Si el grupo se atasca a
mitad de sesión no es el momento de descubrir que el atajo no llega.

- [ ] **4.1 Ctrl+Shift+F** (avance forzado) desatasca al grupo.
- [ ] **4.2 Ctrl+Shift+G** (reunión forzada) da la reunión por buena.
- [ ] **4.3 Ctrl+Shift+R** (reinicio para la tanda siguiente) pide confirmación.
- [ ] **4.4 El aviso automático de atasco** sale en la consola del PC a los
      **120 segundos** sin que nadie haya anunciado. No mueve a nadie: solo avisa.

**Aviso importante, verificado en el código:** `MandoDelModerador.Update()` sale
inmediatamente si no hay teclado (`Keyboard.current == null`, con el comentario
«sin teclado (visor autonomo) no hay nada que leer»). Es decir: **estos atajos
solo funcionan desde el cliente de escritorio del moderador**, nunca desde un
visor. Quien modere tiene que estar en el PC con el teclado a mano durante toda
la sesión.

**Esto ya no es la única red.** Hasta el 3 de diciembre lo era: si **ninguno** de
los cuatro terminaba un reto, el contador de espera de `AvanceEnGrupo` no
arrancaba siquiera (cuenta desde el primer anuncio, y sin anuncios se queda
en −1), y el grupo esperaba indefinidamente. Desde el 4 de diciembre hay además
una red automática, cableada y comprobada en modo Play:

| | Umbral | Qué hace |
|---|---|---|
| `avisoDeAtasco` | **120 s** sin un solo anuncio | aviso en la consola. No mueve a nadie. |
| `esperaAbsoluta` | **300 s** sin un solo anuncio | el grupo avanza solo. |

Los dos relojes cuentan **solo mientras no haya ningún anuncio**: en cuanto
alguien termina, manda el `esperaMaxima` de 45 s de siempre, así que los dos
mecanismos no se pisan. La red del reto 1 se arma al empezar la escena
(`armarAlEmpezar`); la del reto 2 la arma el salto del reto 1, y no un reloj
propio, porque los dos objetos de avance están activos desde que carga la
escena y un reloj propio habría hecho vencer el tope del reto 2 durante el
reto 1.

Así que el atajo del moderador sigue siendo útil —desatasca **al momento**, sin
esperar los cinco minutos—, pero ya no es lo único que rompe el bloqueo. Si la
red salta en la sala, apunte a qué hora y en qué reto: significa que los cuatro
se quedaron mirando algo que no entendieron.

---

## 5. Decisiones que se resuelven mirando

No hay que decidirlas antes. Hay que **observarlas** y apuntar.

- [ ] **5.1 Los tres vídeos sin mezclador.** Tres `VideoPlayer` están en modo
      Direct con `m_TargetAudioSources` vacío: dos en `PantallaLed` y uno en
      `Canvas_VideoEsc3`. En Direct el sonido no pasa por ningún `AudioSource`, así
      que queda fuera del mezclador y fuera del árbitro de voces: **no se agacha
      cuando habla la guía**.

      Qué apuntar: ¿se pisan de verdad la voz de la guía y el vídeo? ¿Molesta?
      Si molesta, traerlos al mezclador es automático
      (`MezcladorDeAudio.RefrescarLasVoces()` detecta cualquier `VideoPlayer` en
      modo `AudioSource`), pero **cambia su volumen relativo**, que usted ya tenía
      ajustado a oído. Por eso no se ha tocado.

- [ ] **5.2 Cuánto dura la sesión de verdad.** Nada limita hoy la duración
      **total** (observación 11): la red del punto 4 cubre solo el caso de que
      nadie termine, no una tanda lenta en la que los cuatro van avanzando.
      Cronometre una tanda completa de cuatro y apunte dónde se
      va el tiempo. Es diseño de la práctica, no código: con el dato real se
      decide si hace falta un límite y de cuánto.

- [ ] **5.3 El cartel de «Prohibido fumar».** Está delante de `Marca_Reto1_A` (a
      2,7 m) y `Marca_Reto1_C` (a 1,7 m). No afecta a la comprobación de
      orientación —el ángulo se mide desde el destino del salto, no desde la
      marca— pero ahora que el reto 1 **sí** pide girar, dos de los cuatro giran
      hacia un cartel a metro y medio. Mire si desorienta. Si sí, se mueve.

- [ ] **5.4 El tamaño del texto en el casco.** Las medidas del tablero son
      unidades de canvas a escala 0,0018, unos 1,8 mm por unidad en el mundo. Si
      el texto se lee corto o largo, se ajusta subiendo las letras del generador y
      regenerando. No hay nada que medir desde el PC.

---

## 6. Qué traer apuntado

Por cada fallo, estas cuatro cosas. Sin ellas, lo que se trae no es accionable:

1. **En qué visor** y en cuál de los cuatro sitios.
2. **Qué se esperaba y qué pasó**, con el texto exacto si es un rótulo.
3. **Si se repite** al intentarlo otra vez, o fue una vez.
4. **Si pasó a uno o a varios** a la vez. Esto separa un problema de red de un
   problema de la escena, y es lo que más tiempo ahorra después.

Y de las dos cosas que no son fallos sino medidas:

- cuántos de los cuatro tuvieron que corregir el giro en el reto 1 (punto 2.1);
- cuánto duró la tanda completa (punto 5.2).

---

## Lo que esta lista no cubre

- **La imagen borrosa del visor** (nota 10 de la auditoría): está fuera del
  proyecto.
- **El tope absoluto de espera de `AvanceEnGrupo`**: pendiente de decisión. La
  implementación obvia sería dañina, porque `Avance_Reto1` y `Avance_Reto2` están
  los dos activos desde que carga la escena y un tope contado desde `Awake` haría
  saltar al grupo a la escena 3 a mitad del reto 1. Hasta que se decida, la red es
  el punto 4.1.
- **La Parte 2 de `BLOQUE_A`**: manda crear un objeto que ya existe. Pendiente de
  decidir si se reescribe como «comprobar que existe» o se retira.
