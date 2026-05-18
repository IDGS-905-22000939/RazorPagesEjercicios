using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesEjercicios.Pages
{
    public class Programa3Model : PageModel
    {
        [BindProperty] public int a { get; set; }
        [BindProperty] public int b { get; set; }
        [BindProperty] public int x { get; set; }
        [BindProperty] public int y { get; set; }
        [BindProperty] public int n { get; set; }

        public double? Resultado { get; set; }

        public void OnPost()
        {
            Resultado = EvaluarBinomio(a, b, x, y, n);
        }

        private double EvaluarBinomio(int a, int b, int x, int y, int n)
        {
            double suma = 0;
            for (int k = 0; k <= n; k++)
            {
                double combinatoria = Factorial(n) / (Factorial(k) * Factorial(n - k));
                double termino = combinatoria * Math.Pow(a * x, n - k) * Math.Pow(b * y, k);
                suma += termino;
            }
            return suma;
        }

        private double Factorial(int num)
        {
            if (num == 0 || num == 1) return 1;
            double result = 1;
            for (int i = 2; i <= num; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
