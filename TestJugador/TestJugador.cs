using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
//Para que sepa de done viene Jugador y poder usarlo. "Entra en esa carpeta/namescapse para buscar la clase que necesito" 
using JugadorNS;

namespace TestJugador
{
    [TestClass]
    public class TestJugador
    {
        // TEST 1 - Verificar que al crear un jugador con nombre "Ash", el nombre se asigna correctamente
        [TestMethod]
        public void CrearJugador_ConNombre_NombreAsignadoCorrectamente()
        {
            Jugador jugador = new Jugador("Ash");
            Assert.AreEqual("Ash", jugador.GetNombre());
        }

        // TEST 2 - Comprobar que al añadir oro, la cantidad se incrementa correctamente
        [TestMethod]
        public void AnyadirOro_CantidadValida_OroIncrementaCorrectamente()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AnyadirOro(50);
            Assert.AreEqual(50, jugador.GetOro());
        }

        // TEST 3 - Comprobar que al quitar vida, la cantidad se reduce correctamente
        [TestMethod]
        public void QuitarResistencia_CantidadValida_ResistenciaReduceCorrectamente()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.QuitarResistencia();
            Assert.AreEqual(40, jugador.GetResistencia());
        }

        // TEST 4 - Verificar que inicialmente el atributo npc es false
        [TestMethod]
        public void CrearJugador_ConNombre_NpcEsFalseInicialmente()
        {
            Jugador jugador = new Jugador("Ash");
            Assert.IsFalse(jugador.GetNpc());
        }

        // TEST 5 - Comprobar que al llamar a AsignarNPC(), el atributo npc pasa a ser true
        [TestMethod]
        public void AsignarNPC_Llamado_NpcEsTrue()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            Assert.IsTrue(jugador.GetNpc());
        }

        // TEST 6 - Comprobar que al asignar y luego desasignar NPC, el atributo npc vuelve a ser false
        [TestMethod]
        public void DesasignarNPC_DespuesDeAsignar_NpcEsFalse()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            jugador.DesasignarNPC();
            Assert.IsFalse(jugador.GetNpc());
        }

        // TEST 7 - Verificar que al intentar quitar más oro del disponible, se lanza una excepción
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOro_MasDelDisponible_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.QuitarOro(100);
        }

        // TEST 8 - Verificar que al intentar quitar resistencia cuando no es posible, se lanza una excepción
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistencia_CuandoEsCero_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            // Establecer resistencia a 0 para simular la condición
            jugador.SetResistencia(0);
            jugador.QuitarResistencia();
        }

        // TEST 9 - Verificar que al intentar cambiar el nombre a null, se lanza una excepción
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CambiarNombre_ANull_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.CambiarNombre(null);
        }

        // TEST 10 - Verificar que al crear un jugador con nombre null, se lanza una excepción
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CrearJugador_ConNombreNull_LanzaExcepcion()
        {
            Jugador jugador = new Jugador(null);
        }

        // TEST 11 - Verificar que si npc es true y se intenta añadir resistencia, lanza una excepción
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnyadirResistencia_CuandoEsNPC_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();
            jugador.AnyadirResistencia();
        } 
    }
}
