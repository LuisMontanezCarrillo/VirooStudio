# Bloque B4 · Afinar el audio de oído, con el casco puesto

Guion de sesión. Continúa [BLOQUE_B2_AUDIO_CABLEADO.md](BLOQUE_B2_AUDIO_CABLEADO.md),
cuyos seis pasos están completos: el mezclador existe, los tres grupos están
creados, los cuatro parámetros expuestos, el componente puesto en la escena y el
compresor del bus de voz instalado.

Esto no se puede hacer leyendo el repositorio. Es lo único del bloque de audio
que depende del oído, y es justo lo que mueve el número que peor salió.

---

## Por qué esta sesión

En las pruebas del 29 de septiembre de 2026 el sonido fue el ítem peor valorado
del instrumento: **4,55 sobre 7** en «los sonidos me ayudaron a saber en qué
estado estaba el proceso». Los cuatro comentarios dicen dónde duele:

> «Mucho ruido de las máquinas, y poco sonido de la explicación»
> «Bajo volumen»
> «No se escuchó muy bien»
> «Falta más realismo en el tema de los sonidos»

Los tres primeros son cuestión de niveles y se resuelven aquí. El cuarto no: está
explicado al final.

---

## Antes de empezar: la trampa que ya nos costó tres rondas

**Lo que se escribe en el Inspector con Play activo se descarta al salir.** Unity
no avisa. Como toda esta sesión consiste en mover números durante Play, **anote
cada número en la tabla del final** y vuelva a escribirlos con Play detenido al
terminar. Si no lo hace, habrá afinado el audio durante veinte minutos para nada.

Seleccione **`Mezclador_Audio`** en la jerarquía y déjelo seleccionado toda la
sesión. Sus cuatro niveles están en el apartado
`Niveles, en decibelios. Se pueden mover EN VIVO durante Play`.

**Hágalo con el visor, no con los altavoces del PC.** La transmisión inalámbrica
comprime y la respuesta de los auriculares del casco no se parece a la de unos
monitores. Lo que suene bien en el escritorio puede ser ininteligible en la sala.

---

## Punto de partida

| Nivel | Valor de salida | Por qué está ahí |
|---|---|---|
| `Nivel General` | **0 dB** | referencia; no se toca en esta sesión |
| `Nivel Voz` | **+2 dB** | por los comentarios de «bajo volumen» |
| `Nivel Planta` | **−6 dB** | hasta cinco bucles de máquina suenan a la vez y se suman |
| `Nivel Interfaz` | **−3 dB** | clics y avisos, que no deben competir |
| `Agache` | **9 dB** | cuánto baja la planta mientras alguien habla |

**Lo primero, mirar la Console.** Al entrar a Play tiene que aparecer:

```
[MezcladorDeAudio] Con mezclador: los niveles y el agache van en decibelios sobre los buses.
```

Si en su lugar sale un aviso en amarillo que dice **SIN mezclador**, pare: falta
asignar el mixer o alguno de los tres grupos, y nada de lo que mueva en esta
sesión tendrá efecto sobre los buses. Eso lo resuelve la guía anterior.

---

## Orden de la sesión

Los tres niveles se oyen entre sí, de modo que el orden importa: si empieza por
la planta acabará subiendo la voz para taparla y volverá al problema original.

---

### 1 · La voz sola, en silencio de máquinas

**Dónde.** Zona de alistamiento, reto 1. Ahí suena `VOff2_InstruccionReto` y no
hay ningún bucle de planta.

**Qué busca.** Que la instrucción se entienda **sin esfuerzo** y sin que moleste.
Es el nivel de referencia de toda la experiencia: todo lo demás se ajusta contra
esto, no al revés.

**Qué mover.** Solo `Nivel Voz`. Si a +2 dB le parece bajo, suba de dos en dos
hasta +6. Por encima de +8 conviene parar y mirar el compresor, que es el punto 5.

---

### 2 · La planta sola, sin nadie hablando

**Dónde.** Planta piloto, reto 3, con el simulador en marcha y sin narración.
Encienda Energía, Iniciar, Llenado, Calefactor, Refrigerador y Bomba de producto,
que es cuando suenan **los cinco bucles a la vez**: proceso, bomba de producto,
bomba de agua, caldera y vapor.

**Qué busca.** Que la planta se oiga **presente pero no agresiva**. Tiene que
informar de que el equipo está trabajando; no tiene que llenar la sala.

**Qué mover.** Solo `Nivel Planta`. Si con los cinco bucles satura o cansa, baje
de tres en tres hasta −12. Si con el equipo en marcha apenas se nota, suba hasta
−3. No suba de 0.

---

### 3 · Las dos a la vez: el agache

**Dónde.** El mismo sitio, con el simulador en marcha, y deje que entre una
locución de la guía por voz. Hay trece, de modo que no hay que esperar mucho.

**Qué busca.** Que la planta **se agache de forma audible** en cuanto empieza la
frase, que la frase se entienda entera, y que la planta vuelva sin dar un salto.

**Qué mover, y en este orden:**

| Síntoma | Campo | Hacia dónde |
|---|---|---|
| La máquina se come la primera palabra | `Segundos De Bajada` | bajar de 0,15 a 0,08 |
| Se nota un salto al volver la planta | `Segundos De Subida` | subir de 0,70 a 1,2 |
| La voz sigue costando sobre la máquina | `Agache` | subir de 9 a 12 o 15 |
| La planta desaparece y parece que se apagó | `Agache` | bajar de 9 a 6 |

**No suba `Nivel Voz` para resolver esto.** Ese es el error que llevó al 4,55: la
voz se sube, la planta sigue igual de alta, y lo que se consigue es que todo
moleste. Lo que hay que subir aquí es el agache.

---

### 4 · La interfaz

**Dónde.** Cualquier reto, pulsando. Los clics del casillero, del maniquí y del
lavamanos, y los avisos de respuesta equivocada del cuestionario.

**Qué busca.** Que el clic **confirme** sin sobresaltar. Un clic que se oye por
encima de la voz es un clic mal puesto.

**Qué mover.** Solo `Nivel Interfaz`. Si los avisos de error asustan, baje hasta
−8. Si los clics no se notan al pulsar, suba hasta 0.

---

### 5 · El compresor, si la voz todavía cuesta

Es el único ajuste que queda, y está en la ventana del Audio Mixer, en el grupo
**`Voz`**. Ya está instalado con Threshold −18 dB, Attack 10 ms, Release 150 ms y
Make up gain +4 dB. Son los cuatro únicos mandos que tiene: el compresor de Unity
**no expone Ratio**, así que no lo busque en la ventana.

**Cómo juzgarlo.** Si la voz suena plana, apretada o como si respirara, **suba el
Threshold** hacia −12. Si sigue costando entenderla sobre la planta, **bájelo**
hacia −24. Toque solo el Threshold: los otros tres valores no hace falta
moverlos.

---

## La tabla, para anotar mientras afina

Llévela a mano y escriba cada número **en el momento**, no al final.

| Campo | Sale en | Lo dejé en |
|---|---|---|
| `Nivel Voz` | +2 | |
| `Nivel Planta` | −6 | |
| `Nivel Interfaz` | −3 | |
| `Agache` | 9 | |
| `Segundos De Bajada` | 0,15 | |
| `Segundos De Subida` | 0,70 | |
| Threshold del compresor | −18 | |

**Al salir de Play:** vuelva a escribir los seis primeros en `Mezclador_Audio`,
con Play **detenido**, y guarde con `Ctrl+S`. El Threshold del compresor vive en
el `.mixer` y ese sí se guarda solo, pero confírmelo abriendo la ventana del
Audio Mixer.

---

## Lo que esta sesión NO arregla

**«Falta más realismo en el tema de los sonidos».** Ningún nivel resuelve ese
comentario, y conviene no pretender que sí.

Las cinco fuentes de bucle de la planta se crean con **`spatialBlend = 0`**, es
decir sonido plano: suenan igual en cualquier punto de la sala
(`Assets/Scripts/Pasteurizador/Simulator/PasteurizerFxController.cs:83`). En una
sala donde se camina a escala 1:1, eso no informa de **qué máquina está haciendo
qué**, que es exactamente lo que pregunta el ítem peor valorado.

### Sonido 3D por máquina: pospuesto a conciencia

**Decisión del 26 de noviembre de 2026.** Primero la afinación de niveles; el
sonido 3D después, si queda holgura. No es un olvido ni una tarea sin dueño: es
una mejora identificada, dimensionada y aplazada por una razón.

**En qué consiste.** `spatialBlend` es un valor de 0 a 1 en cada `AudioSource`.
En 0 el sonido es plano y llega igual esté donde esté el estudiante; en 1 tiene
posición, suena desde donde está el objeto y baja al alejarse.
`PasteurizerFxController` crea **siete fuentes en ejecución** y las siete salen
con `spatialBlend = 0f`
(`Assets/Scripts/Pasteurizador/Simulator/PasteurizerFxController.cs:83`). Y las
siete cuelgan del objeto que lleva el controlador, que es **`Simulador`**, el
televisor de la pared: el pasteurizador 3D está a casi tres metros de ahí. Hoy el
ruido del equipo sale de una pantalla.

**Hacerlo bien es colgar cada bucle de su máquina** y ajustar la caída de cada
una. Las piezas existen con nombre propio: el prefab anida los 33 OBJ del modelo,
de modo que en la jerarquía se pueden arrastrar.

| Bucle | Pieza del modelo |
|---|---|
| `FX_ProcLoop` | `06_Intercambiador_Placas` |
| `FX_PumpLoop` | `04_Bomba_Alimentacion` |
| `FX_WaterLoop` | `12_BombaAguaCal_P03`, `12_BombaAguaFria_P04` |
| `FX_BoilerLoop` | `12_Caldera_Vapor` |
| `FX_VaporLoop` | `11_Reg_Presion_Vapor` |

`FX_Touch` y `FX_OneShot` se quedan planos: son realimentación de la interacción,
no ruido de máquina.

**No vale con poner las cinco en 3D tal cual.** Cuelgan todas del mismo objeto,
así que lo único que se conseguiría es que **todo** el sonido de planta se
desvanezca al alejarse del televisor. Eso no es realismo: es un defecto nuevo, y
además deja el ruido en el sitio equivocado.

**Lo que costaría:** entre 3 y 5 horas efectivas en dos sesiones. Código, 45
minutos; localizar y arrastrar las cinco piezas, media hora; y entre una y dos
horas de ajuste de distancias caminando por la planta, que es lo único que no se
puede acotar, porque cada máquina necesita su mínima y su máxima y eso se juzga
de oído.

**Por qué va después y no antes, que es lo que de verdad decide el orden.** Poner
las fuentes en 3D **reduce** el volumen percibido cuando el estudiante no está
pegado a la máquina, porque empieza a haber caída con la distancia. Eso choca de
frente con «bajo volumen» y «no se escuchó muy bien», dos de los cuatro
comentarios. Hacerlo antes de afinar significaría afinar los niveles sobre un
sistema que va a cambiar, y tener que afinarlos otra vez.

**Y el cálculo de riesgo, dicho en claro.** Esta mejora atiende el cuarto
comentario, que es el más blando de los cuatro: «falta más realismo» no dice que
algo no funcione. A cambio arriesga los tres que sí señalan un problema concreto.
Si la fecha aprieta, no entra.

---

## Lo otro que queda abierto en audio

Cinco archivos de sonido del proyecto no los usa nadie. No es urgente, pero
conviene decidir qué son antes de la entrega:

| Archivo | Qué parece |
|---|---|
| `UI_Laser_Click.ogg` | clic del puntero láser, sin conectar |
| `MUS_Onboarding_LoFi.ogg` | música de fondo, sin conectar |
| `MUS_Onboarding_LoFi (1).ogg` | copia del anterior, en otra carpeta |
| `FX_Tablero Caldero.ogg` | efecto que `PasteurizerFxController` no usa |
| `FX_Guardar_Objetos (2).ogg` | efecto suelto, con el `(2)` de una copia |

### `AMB_Antesala_Loop.ogg` también está suelto, y eso está bien

Es el sexto archivo sin usar, y se deja fuera de la tabla de arriba **a
propósito**, porque no es un descuido sino una decisión tomada.

La zona de alistamiento **no lleva ambiente propio**: en la realidad es un
espacio aislado, sin ruido ni sonido de fondo característico, y la experiencia
reproduce eso. El silencio de esa zona es deliberado.

El rastro en el repositorio lo confirma. El `AudioSource` que llevaba ese clip se
llamaba `Sonido_Ambiente_lobby` y estaba **desactivado** en la Escena 1; el 21 de
julio de 2026, en el commit `5c0cb31` «Room tone», se le cambió el clip por el de
la planta piloto, se bajó el volumen y se encendió, y dos días después se
renombró a `RoomTone_PlantaPiloto`. Es decir, el ambiente de antesala nunca llegó
a sonar en la escena que se ejecuta, y el clip quedó huérfano por esa reutilización.

**No lo conecte y no lo borre sin más.** El único ambiente de la experiencia es
el de la planta piloto, y es así por diseño.

Sobre la música, una advertencia: el sonido fue el ítem peor valorado y dos de
los cuatro comentarios piden **menos** capas, no más. Añadir música de fondo
compite con la narración justo donde ya duele.
