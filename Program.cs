using RecorridoBFS;

class Program
{
    static void Main(string[] args)
    {
        Grafo grafo = new Grafo(4);
        //Conexiones del grafo
        grafo.AgregarArista(0, 1);
        grafo.AgregarArista(0, 2);
        grafo.AgregarArista(1, 2);
        grafo.AgregarArista(2, 0);
        grafo.AgregarArista(2, 3);
        grafo.AgregarArista(3, 3);
        Console.WriteLine("======RECORRIDO BFS======\n");
        Console.Write("Ingrese el vertice inicial (0 - 3): ");
        int inicio=Convert.ToInt32(Console.ReadLine());
        Console.Write("\nRecorrido BFS: ");
        grafo.BFS(inicio);
        Console.WriteLine("\n\nRecorrido finalizado. ");
        Console.ReadKey();
    }
}
