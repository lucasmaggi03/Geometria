using System;
using System.Collections.Generic;
using System.Text;

namespace Geometria
{
    public class Triangulo
    {
        private double lado_uno;
        private double lado_dos;
        private double lado_tres;

        public double LadoUno
        {
            get
            {
                return lado_uno; 
            }
            set
            {
                lado_uno = value;
            }
        }

        public double LadoDos
        {
            get
            {
                return lado_dos;
            }
            set
            {
                lado_dos = value;
            }
        }

        public double LadoTres
        {
            get
            {
                return lado_tres;
            }
            set
            {
                lado_tres = value;
            }
        }

        public double CalcularPerimetro()
        {
            return lado_uno + lado_dos + lado_tres;
        }

        public double CalcularSuperficie()
        {
            return (lado_uno * lado_dos) / 2;
        }
    }
}
