using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        Nodo cima = null;
        public void Agregar(string texto)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = texto;
            nuevo.siguiente = cima;
            cima = nuevo;
        }
        public string Quitar()
        {
            if (cima == null)
            {
                return " ";
            }
            else
            {
                string valor = cima.dato;
                cima = cima.siguiente;
                return valor;
            }
        }
        public bool EstaVacia()
        {
            if (cima == null)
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

