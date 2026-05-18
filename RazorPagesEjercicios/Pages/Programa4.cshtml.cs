using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesEjercicios.Pages
{
    public class Programa4Model : PageModel
    {
        public List<int> ArregloAleatorio { get; set; } = new();
        public List<int> ArregloOrdenado { get; set; } = new();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public double Mediana { get; set; }
        public List<int> Moda { get; set; } = new();

        public void OnPost()
        {
            Random random = new();
            ArregloAleatorio = Enumerable.Range(1, 20)
                                         .Select(_ => random.Next(0, 101))
                                         .ToList();

            Suma = ArregloAleatorio.Sum();
            Promedio = ArregloAleatorio.Average();

            ArregloOrdenado = ArregloAleatorio.OrderBy(n => n).ToList();

            if (ArregloOrdenado.Count % 2 == 0)
            {
                int mid1 = ArregloOrdenado[9];
                int mid2 = ArregloOrdenado[10];
                Mediana = (mid1 + mid2) / 2.0;
            }
            else
            {
                Mediana = ArregloOrdenado[ArregloOrdenado.Count / 2];
            }

            Moda = ArregloAleatorio
                .GroupBy(n => n)
                .OrderByDescending(g => g.Count())
                .Where(g => g.Count() == ArregloAleatorio.GroupBy(x => x).Max(x => x.Count()))
                .Select(g => g.Key)
                .ToList();
        }
    }
}
