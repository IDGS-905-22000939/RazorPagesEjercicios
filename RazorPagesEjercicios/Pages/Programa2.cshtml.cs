using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesEjercicios.Pages
{
    public class Programa2Model : PageModel
    {
        [BindProperty]
        public string MensajeOriginal { get; set; } = string.Empty;

        [BindProperty]
        public int Desplazamiento { get; set; }

        public string MensajeResultado { get; set; } = string.Empty;

        public void OnPost(string accion)
        {
            string abecedario = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
            string mensaje = MensajeOriginal.ToUpper();
            string resultado = "";

            foreach (char c in mensaje)
            {
                if (char.IsLetter(c) && abecedario.Contains(c))
                {
                    int index = abecedario.IndexOf(c);
                    int newIndex;

                    if (accion == "codificar")
                        newIndex = (index + Desplazamiento) % abecedario.Length;
                    else 
                        newIndex = (index - Desplazamiento + abecedario.Length) % abecedario.Length;

                    resultado += abecedario[newIndex];
                }
                else
                {
                    resultado += c;
                }
            }

            MensajeResultado = resultado;
        }
    }
}
