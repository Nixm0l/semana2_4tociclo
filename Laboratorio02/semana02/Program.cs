using semana02.lista;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creamos una lista 
            lista_doble lista = new lista_doble();
            lista.insertar_al_inicio("Pedro");
            lista.insertar_al_inicio("Ana");
            lista.insertar_al_inicio("Luis");
            lista.insertar_al_inicio("Maria");
            lista.mostrar();

            lista.mostrar_inverso();
        }
    }
}
