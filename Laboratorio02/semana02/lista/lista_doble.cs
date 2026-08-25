using semana02.Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana02.lista
{
    internal class lista_doble
    {
        private nodo cabeza;
        private nodo cola;                 


        public lista_doble()
        {
            cabeza = null;
            cola = null;
        }

        public void insertar_al_inicio(string dato)
        {
            nodo nuevo_nodo = new nodo(dato);

            if (cabeza == null && cola==null)
            {
                cabeza = nuevo_nodo;
                cola = nuevo_nodo;
                return;
            }
            nuevo_nodo.siguiente = cabeza;
            cabeza.anterior = nuevo_nodo;
            cabeza = nuevo_nodo;
        }

        public void mostrar()
        {
            nodo temp = cabeza;
            Console.Write(" null <=> ");

            while (temp != null)
            {
                Console.Write(temp.dato + " <=> ");
                temp = temp.siguiente;
            }
            Console.Write("null");
        }

        public void mostrar_inverso()
        {
            Console.WriteLine();
            nodo temp = cola;
            Console.Write(" null <=> ");

            while (temp != null)
            {
                Console.Write(temp.dato + " <=> ");
                temp = temp.anterior;
            }

            Console.Write("null");

        }
    }

}
