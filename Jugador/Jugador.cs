using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JugadorNS 
{
    public class Jugador
    {
        // ATRIBUTOS PRIVADOS
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        // CONSTRUCTOR POR DEFECTO
        public Jugador()
        {
        }

        // CONSTRUCTOR CON NOMBRE
        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new NullReferenceException("El nombre no puede ser null");
            }
            this.nombre = nombre;
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }

        // GETTERS
        public string GetNombre()
        {
            return nombre;
        }

        public int GetVida()
        {
            return vida;
        }

        public double GetOro()
        {
            return oro;
        }

        public bool GetNpc()
        {
            return npc;
        }

        public int GetResistencia()
        {
            return resistencia;
        }

        //Setter para poder modificar la resistencia (es privada): 
        public void SetResistencia(int resistencia)
        {
            this.resistencia = resistencia;
        }

        // MÉTODOS
        public void CambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
            {
                throw new NullReferenceException("El nombre no puede ser null");
            }
            this.nombre = nuevoNombre;
        }

        public void AnyadirOro(double cantidad)
        {
            this.oro += cantidad;
        }

        public void QuitarOro(double cantidad)
        {
            if (cantidad > this.oro)
            {
                throw new ArgumentOutOfRangeException("cantidad", "No tienes suficiente oro");
            }
            this.oro -= cantidad;
        }

        public void AsignarNPC()
        {
            this.npc = true;
        }

        public void DesasignarNPC()
        {
            this.npc = false;
        }

        public void AnyadirResistencia()
        {
            if (this.npc)
            {
                throw new Exception("Error de resistencia, este personaje es un npc");
            }
            this.resistencia += 10;
        }

        public void QuitarResistencia()
        {
            if (this.resistencia <= 0)
            {
                throw new ArgumentOutOfRangeException("resistencia", "La resistencia no puede bajar de 0");
            }
            this.resistencia -= 10;
        }
    }
}
