using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Telefono
    {
        public Telefono(string modelo, string marca)
        {
            this.modelo = modelo;
            this.marca = marca; 
        }

        private string modelo;

        private string marca;

        private string numerotelefonico;
       
        private int codigooperador;

        public string Modelo
        {
            get { return modelo; }
        }

        public string Marca
        {
            get {  return marca; }
        }

        public string NumeroTelefonico
        {
            get { return numerotelefonico; }
            set { numerotelefonico = value; }
        }

        public int CodigoOperador
        {
            get { return codigooperador; }
            set
            {
                if (value == 1 || value == 2 || value == 3)
                    codigooperador = value;
                else
                    codigooperador = 0;
            }

            

        }

        public string Llamar()
        {
            return "Realizando llamada...";
        }

        public string Llamar(string contacto)
        {
            return "Llamando a " + contacto;
        }

        
        public override string ToString()
        {
            return $"Marca: {Marca}, Modelo: {Modelo}, Número: {NumeroTelefonico}, Operador: {CodigoOperador}";
        }


    }
}
