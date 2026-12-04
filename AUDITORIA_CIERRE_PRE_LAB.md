# Auditoría de cierre antes de volver al laboratorio VIROO

**Fecha:** 3 de diciembre de 2026
**Alcance:** las once observaciones de las pruebas de usuario del 29 de septiembre
de 2026 (docentes y estudiantes), más las afirmaciones de
`AUDITORIA_AJUSTES_TRAS_PRUEBAS.md` y de las guías de bloque (A, B1, B2, B3, B4,
D1, D2), verificadas contra el código y contra `Assets/Scenes/Escena 1.unity`.
**Método:** siete agentes de solo lectura sobre el repositorio; toda afirmación
consecuente la volví a comprobar yo mismo antes de escribirla aquí. No se usó la
web: todo se verifica contra el repositorio.

Este documento **no sustituye** a `AUDITORIA_AJUSTES_TRAS_PRUEBAS.md`, que sigue
siendo el registro de las once observaciones, ni a las guías de bloque, que siguen
siendo las instrucciones de cada ajuste. Lo que hace es verificarlas y decir qué
queda.

---

## 1. Resumen general

🔶 **Revisar antes de ir al laboratorio.** El simulador no está listo, pero lo que
falta no es código: es escena y es una decisión suya.

La conclusión estructural de la auditoría es una sola frase: **la escena va por
detrás del código.** Varias cosas están «hechas» en C# y nunca se trajeron a
`Escena 1.unity`, de modo que el repositorio parece más avanzado de lo que está.

Y hay algo que no estaba en la lista de once y pesa más que cualquiera de ellas:
**las dos reuniones de transición tienen dos marcas para cuatro participantes**, y
el reparto es `i %= marcas.Length`, así que dos estudiantes van a la misma marca
con un radio de 0,8 m. Con dos visores nunca se vio. Con cuatro es un choque
físico.

También corrijo aquí **seis afirmaciones mías** de la auditoría anterior y de las
guías que el repositorio desmiente. Están en el apartado 2, y una de ellas le
ahorra trabajo: el mando del moderador sí funciona.

---

## 2. Tabla de verificación

### 2.1 Mis propias afirmaciones anteriores

| Afirmación | Clasificación | Evidencia o motivo | Corrección |
|---|---|---|---|
| «El tablero ya dice de quién es y cuántos lotes lleva el grupo» (fila 8 en 🟡) | ❌ Incorrecta | `duenoLbl`, `lotesLbl` y `conteoDeLotes` no aparecen **ni una vez** en `Escena 1.unity`, y `EscribirDeQuienEsEsteTablero` sale en `if (duenoLbl == null) return;`. El GUID de `ConteoDeLotes.cs` (`e581f244…`) aparece **cero** veces en la escena | Fila 8 revertida a ⬜ en `AUDITORIA_AJUSTES_TRAS_PRUEBAS.md`; recuentos ajustados (🟡 2→1, ⬜ 1→2) |
| «El `MandoDelModerador` de la escena está entero sin cablear: Ctrl+Shift+G y el reinicio entre parejas no funcionan» | ❌ Incorrecta | Los campos vacíos son **el diseño**: `Awake` (líneas 82-86) los rellena con `FindFirstObjectByType` / `FindObjectsByType`, y el tooltip lo dice. Además la cadena del reinicio sí está cableada en la escena: `avisoDeReinicio: {fileID: 1782916819}`, `saltoAlInicio`, `puntoDeInicio`, y el `exposedEvent` de la acción de difusión llama a `ReinicioDeExperiencia.ReiniciarAqui` | **El mando funciona. No hay nada que cablear.** Un trabajo menos en su lista |
| «No existe ningún AudioMixer en el proyecto» (en presente) | 🔶 Exagerada por desactualizada | Era cierto el día de la prueba. Hoy existe `Assets/Audio/MezcladorPrincipal.mixer` con los grupos Voz, Planta e Interfaz | Párrafo pasado a pretérito en `AUDITORIA_AJUSTES_TRAS_PRUEBAS.md`, con el estado actual en recuadro |
| «La rejilla de botones pasa de dos columnas a una» (bloque D1) | 🔶 Exagerada | En el **generador** eran dos columnas, pero en ejecución ya era una: `AplicarRejillaDeUnaColumna` la reconstruye en `Start`. Lo que D1 arregla es que el editor y el tablero dejen de decir cosas distintas | Recuadro de precisión en `BLOQUE_D1_BOTONES.md` |
| «INICIAR y DETENER a 16, los de dos líneas a 13, Reiniciar lote a 14» | ❌ Incorrecta | `minFontSize = 18f` del tablero sube en `Awake` todo lo que esté por debajo dentro de `PanelControl`: los tres tamaños **nunca llegaban a verse** | Los nueve rótulos pasan a `LetraDelBoton = 18`, y la fila de la tabla lo explica |
| «Celda de 238 × 48» | ❌ Incorrecta | El alto real es 54 (`AltoDeCelda`), y ahora se copia también al componente | Corregido, con el cálculo del techo: 8 × (54 + 6) + 12 = 492 de 504 disponibles |

### 2.2 Las guías de bloque

| Afirmación | Clasificación | Evidencia o motivo | Corrección |
|---|---|---|---|
| `BLOQUE_B4`: «el compresor está instalado con Threshold −18, **Ratio 3**, Attack 10, Release 150, Make up +4» | ❌ Incorrecta en un dato | El efecto `Compressor` de Unity expone **cuatro** parámetros (`Threshold`, `Attack`, `Release`, `Make up gain`, líneas 198-205 del `.mixer`); **no tiene `Ratio`**. Los otros cuatro valores sí coinciden con el snapshot (−18, 10, 150, +4) | «Ratio 3» retirado, con el aviso de que no lo busque en la ventana. «Los otros cuatro valores» → «los otros tres» |
| `BLOQUE_A` Parte 2: seis pasos para **crear** `Reunion_Llegada_Reto3` | ❌ Incorrecta | El objeto **ya existe** en la escena (línea 43859), con su `ReunionEnElCentro`, cuatro marcas, `soloReunir: 1` y `esperaMaxima: 20`, y ya está enganchado al `DespuesDelSalto` de `Avance_Reto2` (línea 38199 → `Convocar`). La misma guía lo da por existente 150 líneas más abajo | **Hecho (4 dic).** Reescrita como comprobación, opción (a): los siete pasos pasan de «cree esto» a «compruebe que está así», conservando todos los valores. Lleva un aviso en caja al principio de que no hay que crear nada. De paso se rehizo su tabla de distancias, que estaba calculada para **dos** visores y con la posición de `Marca_Reto2_B` anterior al movimiento del 3 de diciembre |
| `PRUEBA_VIROO_CHECKLIST.md` | ⚠️ No verificable como vigente | Es de agosto de 2026 y está escrita para la **primera** visita: no menciona ningún bloque de noviembre ni nada posterior a las pruebas del 29 de septiembre | **Hecho (4 dic).** No se reescribió encima, porque es el registro de aquella prueba: se le puso un aviso en la cabecera y se escribió **`PRUEBA_VIROO_LISTA_DIC2026.md`** para esta visita |

### 2.3 Las once observaciones

| # | Observación | Estado verificado | Qué falta |
|---|---|---|---|
| 1 | Texto ilegible en el visor | ✅ en código | comprobar con gafas |
| 2 | El gatillo no pulsaba la interfaz | ⚠️ **sin probar que haga falta** | `UI Press` ya está en `{TriggerButton}` en el asset que carga el rig de VIROO: la reasignación de `uiPressInput` **no hace nada**. O el defecto era otro, o ya estaba resuelto |
| 3 | Transición larga entre retos | ✅ en código | las tres esperas en 45 / 45 / 20 |
| 4 | Reto 3 fuera de la malla | 🟡 parcial | sin medir con cuatro visores |
| 5 | Audio: el ruido tapa la explicación | ✅ en código | los tres vídeos en modo Direct, apartado 3.4 |
| 6 | Los botones no se leían como botones | ✅ en código | menú 13 + Ctrl+S + las siete comprobaciones en Play |
| 7 | Guía numérica | ✅ en código | — |
| 8 | El tablero es grupal | ✅ y **verificado en la escena** el 4 de diciembre | `Root/ConteoDeLotes` existe con `ConteoDeLotes` + `UnityEventAction`, y las tres etiquetas del tablero están asignadas |
| 9 | Sin reinicio entre parejas | ✅ y **verificado en la escena** | — |
| 10 | Logos sin interacción | ❌ **esta fila estaba mal; era un fallo real** | Corregido el 4 de diciembre. Ver la nota de abajo |
| 11 | Una molestia intensa sobre once | ⬜ | nada limita la duración total |

> **La observación 10 la di por buena y no lo era.** Aquí decía «a propósito»,
> apoyándome en una nota de la lista de agosto que dice que los dos canvas
> informativos de los logos 3D no llevan raycaster XR porque no tienen botones.
> Esa nota habla del **canvas**, y yo la extendí al **objeto**, que es otra cosa.
>
> El 4 de diciembre Luis probó a hacer clic en las gafas del reto 1 y no pasaba
> nada. `Root/Planta_Piloto/Logo proyecto 3D` no tenía ni `BoxCollider` ni
> `XRSimpleInteractable`, mientras que su gemelo de escena 2, el mismo modelo,
> sí los tiene. El rayo lo atravesaba. Y el objeto ya traía puesto todo lo que
> debía ocurrir al pulsarlo —el canvas con la ficha «Reto 1 (3 puntos clave)» y
> el `AudioSource` con `VOff2_InstruccionReto`— sin que nadie lo encendiera.
>
> Encima faltaba el paso 1 del guion: `Guion_Reto1` tiene cinco pasos y solo
> cuatro los cumplía alguien. El índice 1, «Acércate a las gafas RV y haz clic»,
> no lo cumplía nada, y `cumplirMarcaLosAnteriores` lo marcaba solo al abrir el
> casillero. El paso se daba por hecho sin que el estudiante hubiera podido
> hacerlo, y por eso el letrero parecía ir bien.
>
> O sea que quien lo reportó en septiembre tenía razón y esta auditoría lo
> descartó. Arreglado y comprobado en Play; además se encendió el signo de
> interrogación que flota sobre el logo, que estaba apagado y es lo que avisa de
> que ahí hay algo que consultar.

---

## 3. Riesgos principales, por orden de impacto

### 3.1 🔴 Dos marcas para cuatro participantes

`Avance_Reto1` y `Avance_Reto2` tienen cada uno un `ReunionEnElCentro` con **dos**
marcas y `radio: 0.8`:

| Reunión | Marcas | Posición local | Padre |
|---|---|---|---|
| `Avance_Reto1` | `Marca_Reto1_A` · `Marca_Reto1_B` | x −3,08 y x −1,08 · z −7,26 | `Root` |
| `Avance_Reto2` | `Marca_Reto2_A` · `Marca_Reto2_B` | x −1,19 y x +0,81 · z 0 | `Punto_Destino_Planta` |

`ReunionEnElCentro.cs:406` reparte con `i %= marcas.Length`, así que los
participantes 0 y 2 reciben **la misma marca**, y los 1 y 3 la otra. Dos personas
caminando al mismo punto dentro de un radio de 0,8 m, con el visor puesto.

Con dos visores esto era invisible. Es la razón más fuerte para no ir al
laboratorio con cuatro antes de arreglarlo.

> Contraste útil: `Reunion_Llegada_Reto3` sí tiene **cuatro** marcas
> (`Punto_Inicio_Escena3`, `_B`, `_C` y `_D`). Ya sabe cómo se hace; falta
> replicarlo en las dos de transición.

### 3.2 🟠 El grupo puede esperar para siempre

`AvanceEnGrupo.Update()` empieza con:

```csharp
if (_yaSalto || _instanteDelPrimerAnuncio < 0f) return;
```

El tope de 45 s **empieza a contar con el primer anuncio**. Si ninguno de los
cuatro termina el reto, `_instanteDelPrimerAnuncio` sigue en −1, el `Update` sale
arriba y el grupo no avanza nunca.

Atenuante real: **Ctrl+Shift+F** (`ForzarAvance`) sí funciona, y lo he verificado
contra la escena. De modo que esto no es un bloqueo, sino una dependencia del
moderador. Decida usted si quiere además un tope absoluto en el código.

### 3.3 🟠 El tablero de pasos del reto 3 sale en otra parte

`Guion_Reto3` tiene `ancla: {fileID: 0}` y
`desplazamientoDelAncla: {x: 2.75, y: 0.8, z: -1}`. Ese desplazamiento se calculó
**desde la pantalla del simulador**, no desde el origen del mundo. Con el ancla
vacía, `GuionDePasos` cae en su propio `Transform`, que está en (0, 0, 0) bajo
`Root`: el panel aparece a 80 cm del suelo y a unos doce metros del simulador, que
vive cerca de z ≈ +11. No da ningún error. Sale, pero en otra parte.

**Arreglado en el origen:** `RecablearElPasoDelReto3` ahora reasigna
`guion.ancla = canvas`, de modo que el menú 13 lo repara y la próxima regeneración
no vuelve a romperlo. Pero hasta que no ejecute el menú 13, la escena sigue como
está.

### 3.4 🟡 Dos `Missing Prefab` y tres vídeos fuera del mezclador

- ~~Dos objetos `Logo Simulador VR (Missing Prefab with guid: f599cdf4…)` en las
  líneas 46576 y 49544 de la escena.~~ **Resuelto, y las dos citas de línea ya no
  valen.** Los dos objetos se borraron el 3 de diciembre en `12cb397`; ese GUID
  aparece **cero** veces en la escena de hoy. La escena se reserializó en ese
  mismo commit, de modo que 46576 y 49544 apuntan ahora a otra cosa. El borrado
  se llevó por delante el collider de las gafas del reto 1 —su efecto, no
  previsto, y ya corregido el 4 de diciembre poniendo collider e interactable en
  `Logo proyecto 3D`—; está contado en el paso 0.1 de
  `BLOQUE_B1_GUION_CABLEADO.md`.
- Tres `VideoPlayer` con `m_AudioOutputMode: 2` (**Direct**) y
  `m_TargetAudioSources` vacío: dos en objetos `PantallaLed` (líneas 14586 y
  23653) y uno en `Canvas_VideoEsc3` (línea 59475, desactivado al inicio). En modo
  Direct el sonido no pasa por ningún `AudioSource`, así que queda **fuera del
  mezclador y fuera del árbitro de voces**: no se agacha cuando habla la guía.

---

## 4. Lo que ya está corregido en el código

Todo esto está en el árbol de trabajo, sin confirmar, a la espera de su visto
bueno.

| Qué | Dónde |
|---|---|
| Los nueve botones del tablero 2D se leen como botones (bloque D1): borde + relleno blanco + `ColorBlock`, una sola columna de 238 × 54 calculada, los nueve rótulos a 18 pt | `PasteurizerSimDashboardBuilder.cs` |
| Tres defectos que yo mismo había metido en D1: el relleno se multiplicaba por sí mismo y salía negro, el botón EMPEZAR perdía su verde, y el generador y el tablero decían cosas distintas sobre la letra y el alto de celda | id. |
| El menú 13 repara además el ancla del guion del reto 3 | `RecablearElPasoDelReto3` |
| El texto del diálogo y del `Debug.Log` ya no dicen «grid 2 columnas» | id. |
| **`StartPlant` repone un ciclo CIP agotado**, y dice en qué modo arranca. Antes la planta se ponía «en marcha» y `Step()` salía por el `return` del CIP sin tocar nada: planta muerta, bomba «en marcha» y ninguna locución correctiva | `PasteurizerSimEngine.cs` |
| **`ToggleMode` con enclavamiento y aviso.** Era el único botón del tablero sin ninguno de los dos, y está justo encima de DETENER | id. |
| Las dos voces de la explicación (carrusel y cuestionario) llegan al bus `Voz` en vez de a `Interfaz` | `MezcladorDeAudio.cs` |
| Los dos shaders de overlay de TMP, incluidos en el build | `GraphicsSettings.asset` |
| `RefreshLotesDelGrupo` deja de barrer la escena entera cada fotograma: ahora cada 0,5 s | `PasteurizerSimDashboard.cs` |
| Documentos corregidos: fila 8 y recuentos, párrafo del AudioMixer, «Ratio 3», y tres afirmaciones del bloque D1 | los `.md` correspondientes |

---

## 5. Lo que hay que hacer en el editor, con pasos exactos

> **Al día 4 de diciembre, de este apartado ya no queda nada abierto salvo 5.5,
> que es decisión suya.** Cuando se escribió, yo no podía tocar el editor. Con
> `com.unity.pipeline` sí puedo, así que 5.1, 5.2, 5.3 y 5.4 están hechos y
> **verificados leyendo la escena, no el documento**:
>
> | | estado comprobado el 4 de diciembre |
> |---|---|
> | 5.1 marcas | `Avance_Reto1`, `Avance_Reto2` y `Reunion_Llegada_Reto3`, **4 marcas cada una** |
> | 5.2 tablero | regenerado; los **10 botones** se aclaran al pulsar (luma normal 0,204 → pulsada 0,642), `ColorTint` y `targetGraphic` en todos |
> | 5.3 contador | `Root/ConteoDeLotes` con `ConteoDeLotes` + `UnityEventAction`; `duenoLbl`, `lotesLbl` y `conteoDeLotes` asignados |
> | 5.4 Missing Prefab | **cero** componentes perdidos en toda la escena |
>
> Y un barrido de **todos** los `UnityEvent` de la escena: ninguna llamada con
> destino nulo ni método vacío.
>
> Lo de abajo se conserva como registro de lo que había que hacer.

Nada de esto lo puedo hacer yo: son cambios en `Escena 1.unity` y en sus
componentes.

### 5.1 Las dos marcas que faltan en cada reunión de transición

Para `Avance_Reto1`:

1. En la jerarquía, seleccione `Marca_Reto1_A` y `Marca_Reto1_B` (están bajo
   `Root`).
2. **Ctrl+D** para duplicar las dos. Renombre los duplicados con **F2** a
   `Marca_Reto1_C` y `Marca_Reto1_D`.
3. Colóquelos. Las dos existentes están separadas 2 m en X (−3,08 y −1,08) con
   z −7,26. La separación que ya eligió funciona; lo que no sé es qué hay a los
   lados, así que **mírelo en la vista de escena antes de fijar nada**. Una opción
   compacta es dejar C y D detrás, con el mismo X que A y B y z −8,76, formando un
   rectángulo de 2 × 1,5 m.
4. Seleccione `Avance_Reto1`, busque el componente **Reunión en el centro** y, en
   **Marcas**, pulse **+** dos veces. Arrastre `Marca_Reto1_C` y `Marca_Reto1_D` a
   los dos huecos nuevos.

Repita con `Avance_Reto2`: sus marcas están bajo `Punto_Destino_Planta`, en
x −1,19 y x +0,81 con z 0.

> **El orden del array importa.** `i %= marcas.Length` reparte por índice, así que
> A-B-C-D deben quedar en ese orden en la lista.

> **Para juzgar la colocación sin ponerse el visor:** con la reunión
> seleccionada, el `OnDrawGizmosSelected` del componente dibuja en naranja una
> línea entre **cada par** de marcas (`ReunionEnElCentro.cs:503-506`). Esa es
> exactamente la separación que tendrán los participantes al saltar. Si alguna
> línea le parece corta, lo es.

### 5.2 Regenerar el tablero 2D

1. Salga de Play.
2. Menú **Viroo → Pasteurizador HTST → 13. Crear Dashboard Simulador en el TV**.
3. **Ctrl+S.** Sin guardar, nada de esto llega al build.
4. Entre en Play y recorra las siete comprobaciones de `BLOQUE_D1_BOTONES.md`. La
   que más importa es la 2: **al pulsar, el relleno del botón se aclara**.

Esto repara también el ancla del reto 3 (3.3). Mire ese panel con el gizmo antes
de la sesión: el desplazamiento se eligió contra la pared del fondo.

### 5.3 El contador de lotes del grupo (fila 8)

No hay guía escrita para este componente, así que van los pasos completos.

1. Clic derecho sobre `Root` → **Create Empty**. **F2** y nómbrelo
   `ConteoDeLotes`.
2. **Add Component** → escriba `Conteo` → elija **Conteo de lotes**.
3. En el mismo objeto, **Add Component** → **UnityEventAction** (es el componente
   de difusión de VIROO; sin él, cada visor contaría solo sus propios lotes).
4. Seleccione el TV (`Simulador`), componente **Pasteurizer Sim Engine**, sección
   de eventos. En **`Al Cerrar El Lote`** pulse **+**, arrastre `ConteoDeLotes` al
   hueco de objeto y, en el desplegable, elija
   **`ConteoDeLotes` → `AnunciarMiLote ()`**.
5. Seleccione `_SimDashboard` (hijo del TV), componente **Pasteurizer Sim
   Dashboard**, y rellene los campos `Dueno Lbl`, `Lotes Lbl` y `Conteo De Lotes`.
   Si el menú 13 ya creó las dos etiquetas, basta con arrastrar `ConteoDeLotes` al
   tercer campo.
6. **Ctrl+S.**

> Hágalo **después** del 5.2: regenerar el tablero borra `_SimDashboard` y con él
> cualquier referencia que apunte dentro.

### 5.4 Los dos `Missing Prefab`

**Hecho el 3 de diciembre** (`12cb397`): se borraron los dos. No hace falta el
menú 12 para esto.

Con una lección que conviene no perder: el commit justificó el borrado con que
*«no tenían ningún renderer»*, y eso era verdad, pero un objeto sin renderer
puede seguir siendo lo único clicable de la zona. Uno de los dos llevaba el
`XR Simple Interactable` de las gafas del reto 1, y al día siguiente clicar las
gafas no hacía nada. Arreglado el 4 de diciembre añadiendo `BoxCollider` y
`XRSimpleInteractable` a `Logo proyecto 3D`, con sus cuatro filas. **Antes de
borrar un objeto «sin renderer», mire si tiene collider y quién apunta a él.**

### 5.5 Los tres vídeos, si decide traerlos al mezclador

Para cada uno de los tres (`PantallaLed` ×2 y `Canvas_VideoEsc3`):

1. Seleccione el objeto, componente **Video Player**.
2. **Audio Output Mode**: de `Direct` a **`Audio Source`**.
3. **Add Component** → **Audio Source**, en el mismo objeto.
4. Arrastre ese `AudioSource` al hueco **Audio Source** de la pista 0 del Video
   Player.
5. **Ctrl+S.**

No hay que tocar el mezclador: `MezcladorDeAudio.RefrescarLasVoces()` detecta
cualquier `VideoPlayer` en modo `AudioSource` y manda su fuente al bus `Voz`
automáticamente.

---

## 6. Lo que es decisión suya

1. **Los tres vídeos.** Traerlos al mezclador los pone bajo el árbitro de voces
   (se agachan cuando habla la guía), pero cambia su volumen relativo, que usted ya
   había ajustado a oído. Si prefiere no tocar lo que ya sonaba bien, se quedan en
   Direct y lo anotamos como decisión, no como pendiente.
2. ~~**El tope absoluto de espera** (3.2).~~ **Resuelto el 4 de diciembre.**
   Decidió aviso a los 120 s y avance a los 300 s, con los dos umbrales en
   `AvanceEnGrupo`. Implementado, compilado, cableado en `Escena 1` y comprobado
   en modo Play: el reto 1 se arma al empezar, el reto 2 lo arma el salto del
   reto 1, y disparando `DespuesDelSalto` la red del reto 2 pasa de desarmada a
   armada. Ya no depende solo de Ctrl+Shift+F.
3. ~~**La Parte 2 de `BLOQUE_A`.**~~ **Resuelto el 3 de diciembre.** Reescrita
   como comprobación, conservando todos los valores y con un aviso al principio
   de que no hay que crear nada.
4. **La observación 2** (el gatillo). La reasignación de `uiPressInput` no hace
   nada porque ya estaba puesta. Conviene probar el gatillo en la sala **antes** de
   tocar nada más: puede que el defecto fuera otro.
5. **La observación 11** (duración). Nada limita hoy la duración **total** de la
   sesión; la red del punto 2 solo cubre el caso de que nadie termine un reto. El
   límite de la práctica completa es diseño, no código.

---

## 7. Recomendación final

🔶 **Revisar antes de ir al laboratorio**, y en este orden:

~~1. Las cuatro marcas (5.1).~~ **Hecho.** Cuatro en cada una de las tres
   reuniones.
~~2. El menú 13 y las siete comprobaciones en Play (5.2).~~ **Tablero
   regenerado**, y la comprobación 2, la que más importaba, verificada desde
   aquí: los 10 botones se aclaran al pulsar. Las otras seis son de mirar.
~~3. El contador de lotes (5.3).~~ **Hecho y cableado.**
~~4. Los `Missing Prefab` (5.4).~~ **Cero componentes perdidos en la escena.**
5. Las decisiones del apartado 6, que **siguen abiertas** y son de observar en la
   sala, no de corregir antes: los tres vídeos en Direct, el gatillo
   (observación 2) y la duración total (observación 11).

**Lo que queda abierto a 4 de diciembre** no son ajustes, son tres decisiones
suyas del apartado 6 y una guía desactualizada:
`Assets/Scripts/Multiusuario/CABLEADO.md` dice que el `Después del salto` de
`Avance_Reto1` «quedará con cinco entradas» y tiene **ocho**. Es una guía de
construir desde cero, como lo era la Parte 2 del bloque A; reescribirla es
decisión suya.

Lo demás ya está en el código, pero **nada está verificado hasta que se compruebe
con las gafas puestas**: el defecto original del bloque A consistía precisamente
en verse bien en el editor y no verse en el visor. Esa frase sigue siendo la más
importante de toda la auditoría, y lo verificado desde el editor no la deroga.
