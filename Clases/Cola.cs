using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        public Nodo frente = null;
        public Nodo final = null;

        public void insertar(string letra)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = letra;
            if (frente == null)
            {
                frente = final = nuevo;
            }
            else
            {
                final.siguiente = nuevo;
                final = nuevo;
            }
        }

        public string Eliminar()
        {
            if (frente == null)
            {
                return " ";
            }
            else
            {
                string valor = frente.dato;
                frente = frente.siguiente;

                if (frente == null)
                {
                    final = null;
                }
                return valor;
            }
        }
        public bool EstaVacia()
        {
            if (frente == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

