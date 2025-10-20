
namespace TP07_AhorcadORT.Models
{
    public class Palabra
    {
        public string Texto { get; set; }
        public int Dificultad { get; set; }

        public Palabra(string texto, int dificultad)
        {
            Texto = texto;
            Dificultad = dificultad;
        }
    }
}