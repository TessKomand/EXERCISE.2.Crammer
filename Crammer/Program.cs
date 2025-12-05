namespace Crammer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Podaj wielkości macierzy kwadratowej:");
            n = Convert.ToInt32(Console.ReadLine());
            int i;
            int j;
            int k;
            double[,] macierz = new double[n, n];
            do {
                Console.WriteLine("Podaj w jakim miejscu w macierzy chcesz napisać, napisz ją w formacie (x y wartość). Podaj wartości ostatniej wartosci marzeczy (n.n) na końcu. ");
                string[] miejsce = Console.ReadLine().Split(' ');
                i = Convert.ToInt32((miejsce[0])) - 1;
                j = Convert.ToInt32((miejsce[1])) - 1;
                k = Convert.ToInt32((miejsce[2]));
                macierz[i, j] = k;
            } while (!(i == n - 1 && j == n - 1));
        }
    }
}
