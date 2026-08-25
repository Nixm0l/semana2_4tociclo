using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana02.Entidad
{
    internal class nodo
    {
        public string dato;
        public nodo siguiente;
        public nodo anterior;


        //al crear un objeto Nodo se debe de enviar el VALOR DE TIPO STRING

        public nodo(string dato)
        {
            this.dato = dato;
            siguiente = null;
            anterior= null; 
        }

        
    }
}
