using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecorridoBFS
{
    internal class Grafo
    {
        private int vertices;
        private List<int>[] listaAdyacencia;
        public Grafo(int cantidadVertices)
        {
            vertices = cantidadVertices;
            listaAdyacencia=new List<int>[vertices];
            for(int i=0; i<vertices; i++)
            {
                listaAdyacencia[i]=new List<int>();
            }
        }
        public void AgregarArista(int origen, int destino)
        {
            listaAdyacencia[origen].Add(destino);
        }
        public void BFS(int inicio)
        {
            bool[]visitado=new bool[vertices];
            Queue<int>cola=new Queue<int>();
            visitado[inicio] = true;
            cola.Enqueue(inicio);
            while(cola.Count > 0)
            {
                int actual=cola.Dequeue();
                Console.Write(actual + " ");
                foreach (int vecino in listaAdyacencia[actual])
                {
                    if (!visitado[vecino])
                    {
                        visitado[vecino]=true;
                        cola.Enqueue(vecino);
                    }
                }
            }
        }
    }
}
