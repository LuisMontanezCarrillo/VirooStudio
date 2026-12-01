using System;
using UnityEngine;
using UnityEngine.Events;
using Viroo.Interactions;

namespace ViroLab.Multiusuario
{
    /// <summary>
    /// Lleva la cuenta de cuántos participantes han completado su lote en el
    /// simulador, y la muestra en el tablero de cada uno.
    ///
    /// POR QUÉ EXISTE
    /// --------------
    /// Tras las pruebas quedó la nota 8: «el tablero no es individual, unas gafas
    /// resuelven y las demás ven». La lectura que se le dio entonces fue que
    /// había que repartir el mando de un tablero compartido, y se decidió rotar
    /// el control por fases.
    ///
    /// Al ir a hacerlo apareció que la premisa no se sostiene. El simulador NO
    /// está en red: en todo Assets/Scripts/Pasteurizador no hay una sola
    /// referencia a VIROO, y los nueve botones llaman directamente al motor
    /// local. Cada visor corre su propia planta. No hay mando que repartir
    /// porque nadie puede operar el tablero de otro, ni quedarse sin el suyo.
    ///
    /// Lo que sí había, con toda probabilidad, era un efecto social: cuatro
    /// personas delante de una pantalla, uno toma la iniciativa y el resto mira,
    /// aunque los cuatro tengan los botones vivos.
    ///
    /// LO QUE SE HACE EN SU LUGAR
    /// --------------------------
    /// En vez de que cada estudiante ejecute una de las seis fases y observe las
    /// otras cinco, cada uno ejecuta las seis en su propia planta, y el grupo ve
    /// cuántos han terminado. Para un aprendizaje de procedimiento eso enseña
    /// más: los enclavamientos del simulador —por qué la bomba de producto no
    /// arranca hasta que el calefactor llegó a temperatura— solo se entienden
    /// topándose con ellos, y quien solo pulsó «Energía» no se topó con ninguno.
    ///
    /// Y le da al instrumento algo más fuerte que los turnos: constancia de que
    /// cada participante ejecutó el procedimiento completo, no de que cada uno
    /// pulsó un botón.
    ///
    /// CÓMO VIAJA EL AVISO
    /// -------------------
    /// Con el mismo mecanismo que ya usa AvanceEnGrupo y que está probado en
    /// sala: un UnityEventAction de VIROO. Al ejecutarlo, su UnityEvent corre en
    /// TODOS los clientes, incluido el de quien lo lanzó. No lleva datos, solo
    /// dice «ha pasado algo», que es justo lo que hace falta aquí: cada cliente
    /// suma uno.
    ///
    /// Hace falta UNA sola acción, no seis. Compartir las seis pulsaciones del
    /// procedimiento habría exigido seis acciones y habría dejado las
    /// temperaturas derivando entre visores, porque corren en el Update de cada
    /// cliente.
    /// </summary>
    [AddComponentMenu("ViroLab/Multiusuario/Conteo de lotes")]
    public class ConteoDeLotes : MonoBehaviour, IReiniciable
    {
        [Header("Acción de VIROO")]
        [Tooltip("UnityEventAction (de difusión) cuyo evento debe llamar a " +
                 "RegistrarLote de ESTE componente. Es el aviso de «cerré mi " +
                 "lote» que viaja a todos los clientes. Si se deja vacío se " +
                 "busca en este mismo objeto.")]
        public ObjectAction anuncioDeLote;

        [Header("Cuenta")]
        [Tooltip("Cuántos participantes se espera que completen su lote. Cero " +
                 "significa contarlos automáticamente con el mismo criterio que " +
                 "AvanceEnGrupo, que descarta a quien no esté en una sala VR. " +
                 "Ponlo a mano SOLO si en el ensayo la cuenta no coincide con el " +
                 "número de estudiantes con visor.")]
        public int participantesEsperados = 0;

        [Header("Avisos")]
        [Tooltip("Se dispara en todos los clientes cuando cambia la cuenta. El " +
                 "entero es cuántos lotes van completados.")]
        public UnityEventInt AlCambiarLaCuenta;

        [Tooltip("Se dispara una sola vez, cuando todos los participantes han " +
                 "completado su lote.")]
        public UnityEvent AlCompletarlosTodos;

        [Serializable] public class UnityEventInt : UnityEvent<int> { }

        [Header("Diagnóstico")]
        [Tooltip("Escribir en consola cada lote que entra. Déjelo encendido para " +
                 "la sesión de comprobación en sala.")]
        public bool log = true;

        private int _lotes;
        private bool _yaAnuncie;
        private bool _yaAvisoDelFinal;

        // ================================================================
        //  Puesta a punto
        // ================================================================

        private void Reset() { BuscarLoQueFalte(); }

        private void Awake()
        {
            // Red de seguridad, por la misma razón que en AvanceEnGrupo: olvidar
            // el arrastre no se nota hasta que alguien ya cerró su lote y la
            // cuenta se queda en cero.
            BuscarLoQueFalte();

            if (anuncioDeLote == null)
                Debug.LogWarning("[ConteoDeLotes] Sin acción de difusión: ni asignada ni en " +
                                 "este objeto. Añade un UnityEventAction o la cuenta no " +
                                 "saldrá de este visor.", this);
        }

        private void BuscarLoQueFalte()
        {
            // El TeleportAllAction tambien es un ObjectAction, de modo que si
            // alguna vez conviven en el mismo objeto hay que coger el que no lo
            // sea. Es la misma precaución que toma AvanceEnGrupo.
            if (anuncioDeLote != null) return;
            foreach (var a in GetComponents<ObjectAction>())
                if (a is not TeleportAllAction) { anuncioDeLote = a; break; }
        }

        // ================================================================
        //  Entrada: lo llama el motor al cerrar el lote
        // ================================================================

        /// <summary>
        /// El participante local ha completado su lote. Difunde el aviso al
        /// resto. Conéctalo a PasteurizerSimEngine.AlCerrarElLote.
        ///
        /// Se avisa una sola vez por tanda aunque el estudiante procese varios
        /// lotes: lo que se mide es que haya ejecutado el procedimiento, no
        /// cuántas veces lo repitió.
        /// </summary>
        public void AnunciarMiLote()
        {
            if (_yaAnuncie) return;
            _yaAnuncie = true;

            if (anuncioDeLote == null)
            {
                // Sin acción no hay red, pero el contador local debe seguir
                // funcionando: en el editor, y en una sesión de un solo visor,
                // es lo único que hay.
                Debug.LogWarning("[ConteoDeLotes] Falta la acción de aviso, así que el " +
                                 "resto de la sala no se va a enterar. Se cuenta solo el " +
                                 "lote local.", this);
                RegistrarLote();
                return;
            }

            if (log) Debug.Log("[ConteoDeLotes] Anunciando mi lote al resto de la sala.", this);
            anuncioDeLote.Execute();
        }

        // ================================================================
        //  Recepción: lo llama el UnityEvent de la acción difundida
        // ================================================================

        /// <summary>
        /// Alguien ha completado su lote. Se ejecuta en TODOS los clientes,
        /// incluido el de quien lo anunció. Conéctalo al evento del
        /// UnityEventAction.
        /// </summary>
        public void RegistrarLote()
        {
            _lotes++;

            int total = Esperados();
            if (log)
                Debug.Log($"[ConteoDeLotes] Lotes completados: {_lotes} de {total}. " +
                          $"En la sala: {SesionViroo.Retrato()}", this);

            AlCambiarLaCuenta?.Invoke(_lotes);

            if (_lotes >= total && !_yaAvisoDelFinal)
            {
                _yaAvisoDelFinal = true;
                if (log) Debug.Log("[ConteoDeLotes] Todos han completado su lote.", this);
                AlCompletarlosTodos?.Invoke();
            }
        }

        // ================================================================
        //  Consulta, para el tablero
        // ================================================================

        /// Cuántos lotes van completados en la sala.
        public int Completados => _lotes;

        /// <summary>
        /// Cuántos se esperan. El cero del Inspector significa contarlos con
        /// SesionViroo, que es lo normal; un número a mano es la válvula de
        /// seguridad para el caso en que la cuenta automática no coincida.
        /// </summary>
        public int Esperados()
        {
            if (participantesEsperados > 0) return participantesEsperados;
            return SesionViroo.ParticipantesConectados();
        }

        /// El marcador tal cual va al tablero: «2 de 4».
        public string Marcador() => $"{_lotes} de {Esperados()}";

        // ================================================================
        //  Reinicio entre tandas
        // ================================================================

        public void ReiniciarAlInicio()
        {
            _lotes = 0;
            _yaAnuncie = false;
            _yaAvisoDelFinal = false;
            AlCambiarLaCuenta?.Invoke(0);
            if (log) Debug.Log("[ConteoDeLotes] Cuenta a cero para la tanda siguiente.", this);
        }
    }
}
