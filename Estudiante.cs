using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoModificado
{
    internal class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Calificacion { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}, Calificación: {Calificacion}";
        }
    }
    public class Repositorio<T>
    {
        private T[] arreglo = new T[10];
        private int contador = 0;

        // Agregar elemento
        public string Agregar(T item)
        {
            if (contador < arreglo.Length)
            {
                arreglo[contador] = item;
                contador++;
                return "Elemento agregado con éxito";
            }
            else
            {
                return "Lleno (máximo 10 elementos)";
            }
        }

        // Eliminar por índice
        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < contador)
            {
                for (int i = indice; i < contador - 1; i++)
                {
                    arreglo[i] = arreglo[i + 1];
                }
                arreglo[contador - 1] = default(T);
                contador--;
            }
        }

        // Listar todos
        public List<T> Listar()
        {
            List<T> lista = new List<T>();
            for (int i = 0; i < contador; i++)
            {
                lista.Add(arreglo[i]);
            }
            return lista;
        }

        // Obtener elemento por índice
        public T Obtener(int indice)
        {
            if (indice >= 0 && indice < contador)
                return arreglo[indice];
            return default(T);
        }

        // Cantidad de elementos
        public int Contar()
        {
            return contador;
        }
    }

}
