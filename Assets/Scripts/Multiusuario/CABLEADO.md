# Bloque C · Cómo está cableado el multiusuario, y cómo comprobarlo

> # ⚠️ NO HAY QUE CONSTRUIR NADA
>
> **Esta guía ya no dice qué hacer: dice qué hay.** Todo lo que describe está
> montado en `Assets/Scenes/Escena 1.unity` y comprobado el 4 de diciembre de
> 2026 leyendo la escena, no el documento.
>
> Si sigue los pasos de la versión anterior creará objetos duplicados y romperá
> el circuito. Lo que hay que hacer con esta guía es **comprobar** que cada
> valor sigue donde dice, y **entender** por qué está así cuando toque cambiar
> algo.

Hasta el 4 de diciembre esto era una guía de construir desde cero, escrita en
noviembre, cuando yo no podía tocar el editor. Desde entonces se construyó todo
y se cambiaron cosas, así que la guía había quedado describiendo una escena que
ya no existe. El **anexo A** lista una por una las afirmaciones que eran falsas,
porque saber en qué se equivocó un documento vale tanto como el documento.

---

## Cómo usar esta guía

Cada parte tiene la misma forma:

- **Dónde está**, con la ruta completa en la jerarquía.
- **Qué debe tener**, componente a componente y campo a campo. Esos valores son
  los que hay hoy en la escena; si encuentra otro, es que alguien lo cambió.
- **Por qué está así**, cuando el motivo no es evidente. Esta parte es la que
  evita que alguien lo "arregle" y lo rompa.

Lo que **no** cubre: el simulador del reto 3 (`BLOQUE_D1_BOTONES.md`), los
guiones de la zona de alistamiento (`BLOQUE_A_CABLEADO_Y_COMPROBACION.md`) y el
cuestionario.

---

## Mapa · Los ocho objetos de este bloque

Todos cuelgan de `Root`, salvo donde se diga.

| Objeto | Para qué |
|---|---|
| `Marca_Reto1_A` … `_D` | dónde se coloca cada uno antes de saltar al reto 2 |
| `Punto_Destino_Planta/Marca_Reto2_A` … `_D` | lo mismo, antes de saltar al reto 3 |
| `Punto_Inicio_Escena3` y sus tres hijos | dónde cae cada uno al llegar al reto 3 |
| `Avance_Reto1` | espera al grupo y lo teletransporta del reto 1 al 2 |
| `Avance_Reto2` | lo mismo, del reto 2 al 3 |
| `Avance_Reto2/Reunion_Llegada_Reto3` | los reparte al llegar, sin teletransportar |
| `Reinicio_Experiencia` | deja todo como al empezar, para la tanda siguiente |
| `Mando_Moderador` | los tres atajos de teclado del moderador |
| `ConteoDeLotes` | cuenta los lotes de los cuatro, no los de cada uno |
| `Guion_Reto1`, `_Reto2`, `_Reto3` | el panel de pasos de cada reto |

---

## Parte 1 · Las marcas del suelo

Son objetos vacíos. Solo cuenta su posición.

### 1.1 Reto 1 → reto 2 · cuelgan de `Root`

| Marca | Posición en el mundo |
|---|---|
| `Marca_Reto1_A` | −3,08 · 0,00 · −7,26 |
| `Marca_Reto1_B` | −1,08 · 0,00 · −7,26 |
| `Marca_Reto1_C` | −3,08 · 0,00 · −6,26 |
| `Marca_Reto1_D` | −1,08 · 0,00 · −6,26 |

Rectángulo de 2,00 × 1,00 m. **La separación más corta entre dos cualesquiera es
1,00 m**, entre A–C y entre B–D.

### 1.2 Reto 2 → reto 3 · cuelgan de `Planta_Piloto/Punto_Destino_Planta`

| Marca | Posición en el mundo |
|---|---|
| `Marca_Reto2_A` | −1,13 · 0,00 · −0,36 |
| `Marca_Reto2_B` | +0,38 · 0,00 · −0,36 |
| `Marca_Reto2_C` | −1,13 · 0,00 · −1,36 |
| `Marca_Reto2_D` | +0,38 · 0,00 · −1,36 |

Rectángulo de 1,51 × 1,00 m, también con 1,00 m de separación mínima.

> **Por qué B y D están en +0,38 y no en +0,58.** Se movieron 20 cm el 3 de
> diciembre. Desde donde estaban antes, la vista de `Marca_Reto2_B` hacia el
> destino chocaba con el silo. Se comprobó con un rayo y quedó libre.

### 1.3 Llegada al reto 3 · `Planta_Piloto/Punto_Inicio_Escena3` y sus hijos

| Marca | Posición en el mundo |
|---|---|
| `Punto_Inicio_Escena3` (el padre) | −2,72 · 0,00 · +1,30 |
| `Punto_Inicio_Escena3_B` | −3,62 · 0,00 · +1,30 |
| `Punto_Inicio_Escena3_C` | −1,82 · 0,00 · +1,30 |
| `Punto_Inicio_Escena3_D` | −2,72 · 0,00 · +2,20 |

> **Aquí la separación mínima es 0,90 m, la más apretada de las tres.** Con
> cuatro cascos puestos es poco. Si en la sala alguien se roza, es este sitio.
> Mídalo antes que ningún otro.

### 1.4 Cómo comprobar la colocación sin ponerse el visor

Seleccione la reunión correspondiente. Su `OnDrawGizmosSelected` dibuja en
naranja una línea entre **cada par** de marcas
(`ReunionEnElCentro.cs`, en el bloque de gizmos). Esa es exactamente la
separación que tendrán los participantes. Si una línea le parece corta, lo es.

---

## Parte 2 · `Avance_Reto1`

Ruta: **`Root/Avance_Reto1`**. Cuatro componentes, en este orden.

### 2.1 `UnityEventAction` (de VIROO, `Viroo.Interactions`)

| Campo | Valor |
|---|---|
| `delay` | 0 |
| `startsEnabled` | ✔ |
| `Exposed Event` | 1 entrada: `Avance_Reto1` → `AvanceEnGrupo.RegistrarAnuncio()` |

> **Qué pinta aquí.** Es el altavoz de red: lo que entra por `Exposed Event` se
> ejecuta **en todos los clientes a la vez**, no solo en el que lo disparó. Sin
> él, cada visor contaría sus propios anuncios y el grupo nunca cuadraría.

### 2.2 `TeleportAllAction` (de VIROO)

| Campo | Valor |
|---|---|
| `teleportPosition` | `Planta_Piloto/Punto_Destino_Planta` |

> **Este componente no expone ningún evento en el inspector.** Tiene un
> `OnActionExecuted`, pero es un evento de C#, no un `UnityEvent` serializado.
> Por eso `AvanceEnGrupo` lleva su propio campo `Después del salto`: es la única
> forma de enganchar algo al final del teletransporte desde el editor.
>
> **Y no rota a nadie.** No tiene campo de rotación. De ahí viene la decisión de
> la parte 4.3 sobre cómo se mide la orientación.

### 2.3 `AvanceEnGrupo`

| Campo | Valor |
|---|---|
| `anuncioDeFin` | el `UnityEventAction` de este mismo objeto |
| `saltoDeGrupo` | el `TeleportAllAction` de este mismo objeto |
| `destino` | `Planta_Piloto/Punto_Destino_Planta` |
| `esperarATodos` | ✔ |
| `participantesEsperados` | 0 *(0 = los que haya conectados)* |
| `esperaMaxima` | 45 |
| `avisoDeAtasco` | **120** |
| `esperaAbsoluta` | **300** |
| `armarAlEmpezar` | **✔** |
| `margenAntesDelSalto` | 1 |
| `margenTrasElSalto` | 0,35 |
| `log` | ✔ |

**`Antes del salto`** — 1 entrada:

| # | Objeto | Función |
|---|---|---|
| 0 | `Fundido` | `FundidoDePantalla.OscurecerAhora()` |

**`Al quedar en espera`** — 1 entrada:

| # | Objeto | Función |
|---|---|---|
| 0 | `Guion_Reto1` | `GuionDePasos.Cerrar()` |

**`Después del salto`** — **8 entradas, y el orden importa**:

| # | Objeto | Función | Argumento |
|---|---|---|---|
| 0 | `Planta_Piloto/Canvas_Esc1` | `GameObject.SetActive` | **false** |
| 1 | `Planta_Piloto/Canvas _Esc2` | `GameObject.SetActive` | **true** |
| 2 | `Planta_Piloto/Bisagra_Puerta` | `ControladorPuerta.CerrarInstante()` | — |
| 3 | `Planta_Piloto/RoomTone_PlantaPiloto` | `AudioSource.Play()` | — |
| 4 | `Fundido` | `FundidoDePantalla.AclararAhora()` | — |
| 5 | `Guion_Reto2` | `GuionDePasos.Mostrar()` | — |
| 6 | `Planta_Piloto/Logo proyecto 3D (Esc2)` | `XRSimpleInteractable.set_enabled` | **true** |
| 7 | `Avance_Reto2` | `AvanceEnGrupo.ArmarLaRedDeSeguridad()` | — |

> **Por qué `AclararAhora` va en la 4 y no al final.** Las entradas de un
> `UnityEvent` se ejecutan en el orden de la lista. Con el aclarado en la 4, el
> cambio de lienzo y el cierre de la puerta ya han ocurrido cuando la pantalla
> empieza a aclarar, así que el participante no ve la puerta cerrarse de golpe
> delante de él. Las entradas 5, 6 y 7 son posteriores a propósito: ninguna se
> ve, así que da igual que ocurran con la imagen ya clara.
>
> **Por qué la 7 existe.** Es lo que arma la red de seguridad del reto 2. No se
> puede armar desde su propio `Awake` porque los dos objetos de avance están
> activos desde que carga la escena: un reloj propio haría vencer el tope del
> reto 2 durante el reto 1 y mandaría al grupo a la escena 3 sin haber hecho
> ninguno de los dos.
>
> **El margen antes del salto es 1 segundo, no 2.** Si lo sube, suba también la
> duración del fundido, o el teletransporte ocurrirá antes de que la pantalla
> esté negra.

### 2.4 `ReunionEnElCentro`

| Campo | Valor |
|---|---|
| `marcas` | **A, B, C, D en ese orden** (`Marca_Reto1_A` … `_D`) |
| `radio` | 0,8 |
| `mirarHacia` | `Planta_Piloto/Canvas _Esc2` |
| `toleranciaDeGiro` | 35 |
| `esperarAQueTermine` | `Planta_Piloto/Lavamanos/SND_Click_Lavamanos` |
| `esperaAdicional` | 0 |
| `esperaMaximaDelAudio` | 30 |
| `caminarMientrasHabla` | ✔ |
| `avance` | el `AvanceEnGrupo` de este mismo objeto |
| `esperaMaxima` | 45 |
| `soloReunir` | ✘ |
| `guiaAutomatica` | ✔ |

> **El orden del array importa.** El reparto es `i %= marcas.Length`, por índice
> de participante. Cambiar el orden cambia quién va a dónde y, con él, cuánto
> anda cada uno.
>
> **`mirarHacia` apunta al lienzo de la escena 2**, a 0,81 m del punto de
> destino y 5° de su +Z. Es lo que tienen que estar mirando para que la puerta
> de orientación dé el paso por bueno.
>
> **La tolerancia de 35° nunca se ha probado con casco.** Es el valor con más
> riesgo de toda esta guía: si queda corto, el grupo se atasca mirando casi bien.

---

## Parte 3 · `Avance_Reto2`

Ruta: **`Root/Avance_Reto2`**. Mismos cuatro componentes.

### 3.1 `UnityEventAction` y `TeleportAllAction`

Igual que en el reto 1, salvo:

| Campo | Valor |
|---|---|
| `Exposed Event` | `Avance_Reto2` → `AvanceEnGrupo.RegistrarAnuncio()` |
| `teleportPosition` | `Planta_Piloto/Punto_Inicio_Escena3` |

### 3.2 `AvanceEnGrupo`

Los mismos valores que el reto 1 **con una diferencia que no es un descuido**:

| Campo | Valor |
|---|---|
| `destino` | `Planta_Piloto/Punto_Inicio_Escena3` |
| `esperaMaxima` | 45 |
| `avisoDeAtasco` | 120 |
| `esperaAbsoluta` | 300 |
| `armarAlEmpezar` | **✘ — sin marcar, a propósito** |
| `margenAntesDelSalto` | 1 |
| `margenTrasElSalto` | 0,35 |

> La red de este avance **la arma el salto del reto 1**, no su propio `Start`.
> Es la entrada 7 de la parte 2.3. Si marca `armarAlEmpezar` aquí, el tope de
> 300 s empezará a contar mientras el grupo sigue en el reto 1.

**`Antes del salto`** — 1 entrada: `Fundido` → `OscurecerAhora()`.

**`Al quedar en espera`** — vacío. *(En el reto 1 cierra el panel de pasos; aquí
no hace falta, porque de eso se encarga la entrada 4 de abajo.)*

**`Después del salto`** — 5 entradas:

| # | Objeto | Función | Argumento |
|---|---|---|---|
| 0 | `Planta_Piloto/Canvas_Esc3` | `GameObject.SetActive` | **true** |
| 1 | `Fundido` | `FundidoDePantalla.AclararAhora()` | — |
| 2 | `Avance_Reto2/Reunion_Llegada_Reto3` | `ReunionEnElCentro.Convocar()` | — |
| 3 | `Guion_Reto2` | `GuionDePasos.Cumplir` | **3** |
| 4 | `Guion_Reto2` | `GuionDePasos.Cerrar()` | — |

### 3.3 `ReunionEnElCentro`

| Campo | Valor |
|---|---|
| `marcas` | `Marca_Reto2_A`, `_B`, `_C`, `_D`, en ese orden |
| `radio` | 0,8 |
| `mirarHacia` | `Planta_Piloto/Canvas_Esc3` |
| `toleranciaDeGiro` | 35 |
| `esperarAQueTermine` | `Planta_Piloto/Canvas_Cuestionario` (su `AudioSource`) |
| `esperaMaximaDelAudio` | 30 |
| `caminarMientrasHabla` | ✔ |
| `avance` | el `AvanceEnGrupo` de este mismo objeto |
| `esperaMaxima` | 45 |
| `soloReunir` | ✘ |

---

## Parte 4 · `Avance_Reto2/Reunion_Llegada_Reto3`

Es **hija de `Avance_Reto2`**, no de `Root`. Un solo componente,
`ReunionEnElCentro`, y es el único de los tres que **no teletransporta**.

| Campo | Valor |
|---|---|
| `marcas` | `Punto_Inicio_Escena3_B`, `_C`, **`Punto_Inicio_Escena3` (el padre)**, `_D` |
| `radio` | 0,8 |
| `mirarHacia` | **vacío** |
| `toleranciaDeGiro` | 35 *(no se usa: sin `mirarHacia` no hay giro que medir)* |
| `esperarAQueTermine` | vacío |
| `caminarMientrasHabla` | ✘ |
| `avance` | **vacío** |
| `esperaMaxima` | **20** |
| `soloReunir` | **✔** |

> **`soloReunir` y `avance` vacío es lo que la hace distinta.** Convoca, reparte
> y se calla. No hay salto detrás porque el grupo ya ha llegado: el salto lo hizo
> `Avance_Reto2` justo antes, y esta reunión solo los separa para que no se
> amontonen en el punto de caída.
>
> **El orden del array no es A-B-C-D, y es deliberado.** Está como
> **B, C, el padre, D**. Con ese reparto los cuatro andan 0,12 / 0,41 / 1,43 /
> 1,96 m. Intercambiando los elementos 2 y 3 el que más anda sube a 2,16 m, así
> que esto es mejor. Las dos únicas trayectorias que podrían cruzarse, la del
> tercero y la del cuarto, se cruzan **más allá** del final del tramo del
> tercero, así que dentro de lo que cada uno recorre no hay cruce.
>
> **`esperaMaxima` 20 está en observación.** Se fijó cuando el que más lejos
> caía estaba a 0,21 m. Hoy el cuarto anda 1,96 m. Veinte segundos siguen
> pareciendo de sobra, pero cronométrelo en la sala.

---

## Parte 5 · `Reinicio_Experiencia`

Ruta: **`Root/Reinicio_Experiencia`**. Cuatro componentes.

| Componente | Campo | Valor |
|---|---|---|
| `UnityEventAction` | `Exposed Event` | `Reinicio_Experiencia` → `ReinicioDeExperiencia.ReiniciarAqui()` |
| `TeleportAllAction` | `teleportPosition` | `Root/RoomCenterStart` (−2,08 · 0 · −7,26) |
| `FotoDeLaEscena` | `raices` | `[Root]` |
| | `incluirComponentes` | ✔ |
| `ReinicioDeExperiencia` | `avisoDeReinicio` | el `UnityEventAction` de este objeto |
| | `saltoAlInicio` | el `TeleportAllAction` de este objeto |
| | `puntoDeInicio` | `Root/RoomCenterStart` |
| | `duracionFundido` | 0,8 |
| | `margenTrasElSalto` | 0,5 |
| | `margenAntirrebote` | 3 |

> **`incluirComponentes` marcado es lo que hace que el reinicio sirva.** En
> `Awake`, `FotoDeLaEscena` guarda el `activeSelf` de unos 2.500 objetos **y el
> `enabled` de unos 700 componentes**. Sin eso, los casilleros y el maniquí
> seguirían deshabilitados en la tanda siguiente: se apagan a sí mismos al
> pulsarlos (`set_enabled(false)` sobre su propio `XRSimpleInteractable`), y nada
> más volvería a encenderlos.
>
> Lo mismo vale para el signo de interrogación del logo del reto 1, que se apaga
> al consultarlo: la foto lo devuelve.

---

## Parte 6 · `Mando_Moderador`

Ruta: **`Root/Mando_Moderador`**. Un solo componente, `MandoDelModerador`.

| Campo | Valor |
|---|---|
| `reinicio` | **vacío** |
| `avances` | **vacío** |
| `reuniones` | **vacío** |
| `teclaDeReinicio` | `R` |
| `teclaDeAvanceForzado` | `F` |
| `teclaDeReunionForzada` | `G` |
| `exigirCtrlYMayusculas` | ✔ |
| `confirmacionDoble` | ✔ |
| `ventanaDeConfirmacion` | 4 |

> **Los tres campos vacíos están bien así.** `Awake()` los rellena solo:
> `FindFirstObjectByType` para el reinicio y `FindObjectsByType` con
> `FindObjectsInactive.Include` para los otros dos
> (`MandoDelModerador.cs:80-86`). Dejarlos vacíos evita que se queden apuntando
> a un objeto borrado.
>
> Al arrancar escribe en consola: `[MandoDelModerador] Listo. N avance(s) y
> M reunión(es) bajo control.` **Debe decir 2 avances y 3 reuniones.** Si dice
> 0, no encuentra los objetos y ningún atajo funcionará.

### 6.1 Los atajos, y su límite

| Atajo | Qué hace |
|---|---|
| **Ctrl+Mayús+F** | fuerza el avance del grupo |
| **Ctrl+Mayús+G** | da la reunión por buena |
| **Ctrl+Mayús+R** | reinicia para la tanda siguiente; **pide la combinación dos veces**, con 4 s de margen |

> # ⚠️ Solo funcionan desde el PC
>
> `MandoDelModerador.Update()` empieza con `if (t == null) return;`, con el
> comentario «sin teclado (visor autónomo) no hay nada que leer». Sin teclado no
> lee nada. **Quien modere tiene que estar en el ordenador durante toda la
> sesión**, nunca dentro de un visor.
>
> Desde el 4 de diciembre esto ya no es la única red: `avisoDeAtasco` y
> `esperaAbsoluta` cubren el caso de que nadie termine. Pero el atajo sigue
> siendo lo único que desatasca **al momento**, sin esperar los cinco minutos.

---

## Parte 7 · Los guiones de pasos

Tres objetos bajo `Root`, un `GuionDePasos` cada uno.

| | `Guion_Reto1` | `Guion_Reto2` | `Guion_Reto3` |
|---|---|---|---|
| `titulo` | ZONA DE ALISTAMIENTO | PLANTA PILOTO | SIMULADOR HTST |
| pasos | 5 | 4 | 3 |
| `empezarOculto` | ✘ | ✔ | ✔ |
| `cumplirMarcaLosAnteriores` | **✔** | ✘ | ✔ |
| `segundosAntesDeOcultar` | 4 | 2 | 2 |
| `ancla` | vacío | vacío | `_SimDashboard` + (2,75 · 0,80 · −1,00) |
| `colocacion` | `FijoMirandoAlUsuario` en los tres |

### 7.1 Quién cumple cada paso

**`Guion_Reto1`** — los cinco pasos tienen dueño desde el 4 de diciembre:

| Paso | Lo cumple |
|---|---|
| 0 · reproduce el vídeo | `Smart led TV/Youtube Logo` → `Cumplir(0)` |
| 1 · acércate a las gafas y haz clic | `Logo proyecto 3D` → `Cumplir(1)` |
| 2 · guarda objetos personales | `Lockers/locker room (3)` → `Cumplir(2)` |
| 3 · equipa dotación | `Vitrina/Maniqui` → `Cumplir(3)` |
| 4 · higieniza manos y botas | `Lavamanos` → `Cumplir(4)` |

> **El paso 1 no lo cumplía nadie hasta el 4 de diciembre**, y no se notaba
> porque `cumplirMarcaLosAnteriores` lo marcaba solo al abrir el casillero: se
> daba por hecho sin que el estudiante hubiera podido hacerlo. `Logo proyecto 3D`
> no tenía ni `BoxCollider` ni `XRSimpleInteractable`, así que el rayo lo
> atravesaba.

**`Guion_Reto2`**:

| Paso | Lo cumple |
|---|---|
| 0 · revisa el carrusel hasta el último slide | `Canvas_carrusel` → `ControladorCarrusel.AlLlegarALaUltima` |
| 1 · recorre el pasteurizador 3D | `Guia_Numerica` → `AlCompletarElRecorrido` |
| 2 · abre el cuestionario en el logo | `Logo proyecto 3D (Esc2)` |
| 3 · responde las cinco preguntas | `Avance_Reto2.DespuesDelSalto`. Está cableado también en `GestorCuestionario.OnTransitionComplete`, pero esa vía no se ejecuta |

> **CORRECCIÓN DEL 4 DE DICIEMBRE.** Aquí dije que lo normal es que el paso 3 lo
> cumpla el cuestionario y que la llamada del salto es el cinturón. **Es al
> revés**, y lo comprobé después de escribirlo.
>
> La fila existe en los dos sitios, pero la del cuestionario está muerta:
> `GestorCuestionario.reunion` **sí** está asignado en la escena, a
> `Root/Avance_Reto2[ReunionEnElCentro]`, de modo que `TransicionAEscena3` sale
> por el `yield break` de `GestorCuestionario.cs:241` y nunca llega al
> `OnTransitionComplete?.Invoke()` de la línea 290. Sus tres llamadas
> persistentes —`Canvas_Esc3.SetActive`, `Cumplir(3)` y `Cerrar`— no se
> disparan nunca.
>
> Quien marca el paso de verdad es `Avance_Reto2.DespuesDelSalto`, que repite
> esas mismas tres llamadas. **No hay fallo que corregir**: el paso se marca
> igual y el estudiante no nota nada. Pero el cinturón es la vía del
> cuestionario, no la del salto, y si algún día se vacía `reunion` esa vía
> revive y entonces sí habrá dos dueños. `BLOQUE_B2_GUION_RETO2.md` ya lo
> contaba bien; este documento lo contaba mal.

**`Guion_Reto3`**:

| Paso | Lo cumple |
|---|---|
| 0 · mira el vídeo del procedimiento | `Manager_Escena3` → `GestorEscena3.AlDarPorVistoElVideo` |
| 1 · pulsa EMPEZAR en el simulador | `_SimDashboard/_StartOverlay` → `AlPulsarEmpezar` |
| 2 · procesa un lote hasta vaciar el tanque | `Simulador` → `PasteurizerSimEngine.AlCerrarElLote` |

---

## Parte 8 · La comprobación en Play

Antes del laboratorio, con el editor en Play y un solo cliente. No necesita
visor.

- [ ] **8.1** En consola, al arrancar: `[MandoDelModerador] Listo. 2 avance(s) y
      3 reunión(es) bajo control.`
- [ ] **8.2** En consola, al arrancar: `[FotoDeLaEscena] Guardados … objetos y …
      componentes como estado de partida.` El segundo número **no puede ser 0**.
- [ ] **8.3** En consola, al arrancar: la red de seguridad del reto 1 se arma.
      La del reto 2 **no**, hasta que se salte.
- [ ] **8.4** Seleccione cada una de las tres reuniones y mire los gizmos
      naranjas. Ninguna línea por debajo de 0,90 m.
- [ ] **8.5** Haga el reto 1 entero con el ratón: vídeo, gafas, casillero,
      maniquí, lavamanos. Los cinco pasos del panel tienen que ir marcándose.
- [ ] **8.6** Ctrl+Mayús+R dos veces: todo vuelve al estado de partida,
      casilleros y maniquí incluidos, y el signo de interrogación reaparece.
- [ ] **8.7** Cero errores en consola al terminar.

---

## Anexo A · Lo que decía la versión de noviembre y ya no era cierto

Se corrigió el 4 de diciembre comparando el documento con la escena. Vale la
pena leerlo: es el mismo patrón que apareció en la Parte 2 del bloque A y en la
auditoría de cierre.

| Decía | Es |
|---|---|
| «Quedarán **cinco** entradas» en `Después del salto` de `Avance_Reto1` | **ocho** |
| «El `Margen antes del salto` de **2 segundos**» | **1** |
| Marcas: duplicar hasta tener **dos** por reunión | **cuatro** en cada una de las tres |
| `A-B-C-D` en el array, siempre | cierto en los dos avances; en `Reunion_Llegada_Reto3` es **B, C, padre, D**, y es mejor así |
| Nada sobre `avisoDeAtasco`, `esperaAbsoluta` ni `armarAlEmpezar` | existen desde el 4 de diciembre, en 120 / 300 |
| Nada sobre `mirarHacia` de `Avance_Reto1` | apunta a `Canvas _Esc2` desde el 3 de diciembre |
| Nada sobre los guiones de pasos ni el conteo de lotes | existen y están cableados |

Y lo que **sí** seguía siendo cierto, que es la mitad del valor de la guía
vieja: que `TeleportAllAction` no expone eventos ni rota a nadie, que el
`UnityEventAction` es lo que difunde por red, que el orden del array reparte por
índice, y que `AclararAhora` tiene que ir después del cambio de lienzo.

---

## Anexo B · Si algo no sale

| Síntoma | Dónde mirar |
|---|---|
| El grupo no avanza aunque todos terminen | ¿`esperarATodos` marcado y `participantesEsperados` en 0? ¿Llega `RegistrarAnuncio` al `Exposed Event`? |
| Avanza con uno solo | el `UnityEventAction` no está difundiendo: compruebe que `anuncioDeFin` apunta a él |
| Saltan a oscuras y la pantalla no aclara | la entrada de `AclararAhora` se ha movido o se ha borrado |
| Se atascan mirando casi bien | `toleranciaDeGiro`, 35° hoy; súbalo antes que bajar la exigencia |
| La segunda tanda empieza con los casilleros apagados | `incluirComponentes` de `FotoDeLaEscena` desmarcado |
| Los atajos no responden | ¿está en el PC y no en un visor? ¿la consola dijo 2 avances y 3 reuniones? |
| El panel de pasos no aparece en el reto 2 o 3 | `empezarOculto` está marcado a propósito; lo enciende `Mostrar()` |
