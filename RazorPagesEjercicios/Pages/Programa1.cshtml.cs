using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesEjercicios.Pages
{
    public class Programa1Model : PageModel
    {
        [BindProperty]
        public float Peso { get; set; }

        [BindProperty]
        public float Altura { get; set; }

        public float IMC { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
        public string ImagenURL { get; set; } = string.Empty;
        public string Recomendacion { get; set; } = string.Empty;

        public void OnPost()
        {
            if (Altura > 0)
            {
                IMC = Peso / (Altura * Altura);
                Clasificacion = ObtenerClasificacion(IMC);
                ImagenURL = ObtenerImagen(IMC);
                Recomendacion = ObtenerRecomendacion(IMC);
            }
        }

        private string ObtenerClasificacion(float imc)
        {
            if (imc < 18)
                return "Peso Bajo";
            else if (imc < 25)
                return "Peso Normal";
            else if (imc < 27)
                return "Sobrepeso";
            else if (imc < 30)
                return "Obesidad grado I";
            else if (imc < 40)
                return "Obesidad grado II";
            else
                return "Obesidad grado III";
        }

        private string ObtenerImagen(float imc)
        {
            if (imc < 18)
                return "/img/peso_bajo.jpg";
            else if (imc < 25)
                return "/img/peso_normal.jpg";
            else if (imc < 27)
                return "/img/sobrepeso.jpg";
            else if (imc < 30)
                return "/img/obesidad1.jpg";
            else if (imc < 40)
                return "/img/obesidad2.jpg";
            else
                return "/img/obesidad3.jpg";
        }

        private string ObtenerRecomendacion(float imc)
        {
            if (imc < 18)
                return "Oye, tu peso está un poco bajo, no estaría mal que fueras con un nutriólogo para que te ayude a comer mejor y subir un poco de peso sin hacerte daño.";
            else if (imc < 25)
                return "¡Vas muy bien! Sigue comiendo saludable y moviendote, que así se mantiene el peso ideal.";
            else if (imc < 27)
                return "Tampoco es algo grave, pero sí te convendría empezar a caminar más seguido y bajarle un poco a los refrescos y frituras.";
            else if (imc < 30)
                return "Ya es momento de ponerle más atención a lo que comes y tratar de hacer algo de ejercicio. No tiene que ser nada pesado, con empezar poco a poco está bien.";
            else if (imc < 40)
                return "Lo mejor sería que fueras con un médico o nutriólogo para que te den un plan personalizado, porque ya en este punto conviene tener orientación profesional.";
            else
                return "Te recomiendo que vayas con un médico lo antes posible, no para asustarte sino para que te ayuden a mejorar tu salud de forma segura y controlada.";
        }
    }
}
