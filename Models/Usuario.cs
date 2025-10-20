namespace TP07_AhorcadORTZielSiro.Models
{
    public class Juego
    {
        private List<Palabra> ListaPalabras { get; set; }
        private List<Usuario> Jugadores { get; set; }
        private Usuario JugadorActual { get; set; }
        public string PalabraActual { get; private set; }

        public Juego()
        {
            ListaPalabras = new List<Palabra>();
            Jugadores = new List<Usuario>();
            LlenarListaPalabras();
        }

        private void LlenarListaPalabras()
        {
            // Dificultad 1 (palabras cortas, 4-5 letras)
            ListaPalabras.Add(new Palabra("GATO", 1));
            ListaPalabras.Add(new Palabra("CASA", 1));
            ListaPalabras.Add(new Palabra("MESA", 1));
            ListaPalabras.Add(new Palabra("PERRO", 1));
            ListaPalabras.Add(new Palabra("LIBRO", 1));
            ListaPalabras.Add(new Palabra("FLOR", 1));
            ListaPalabras.Add(new Palabra("AGUA", 1));
            ListaPalabras.Add(new Palabra("LUNA", 1));
            ListaPalabras.Add(new Palabra("CIELO", 1));
            ListaPalabras.Add(new Palabra("PLAYA", 1));

            // Dificultad 2 (palabras medianas, 6-7 letras)
            ListaPalabras.Add(new Palabra("VENTANA", 2));
            ListaPalabras.Add(new Palabra("LAPICES", 2));
            ListaPalabras.Add(new Palabra("JARDIN", 2));
            ListaPalabras.Add(new Palabra("CAMINO", 2));
            ListaPalabras.Add(new Palabra("TECLADO", 2));
            ListaPalabras.Add(new Palabra("PELOTA", 2));
            ListaPalabras.Add(new Palabra("ESCUELA", 2));
            ListaPalabras.Add(new Palabra("CIUDAD", 2));
            ListaPalabras.Add(new Palabra("PLANETA", 2));
            ListaPalabras.Add(new Palabra("PALABRA", 2));

            // Dificultad 3 (palabras largas, 8-9 letras)
            ListaPalabras.Add(new Palabra("COMPUTADORA", 3));
            ListaPalabras.Add(new Palabra("ELEFANTE", 3));
            ListaPalabras.Add(new Palabra("AEROPUERTO", 3));
            ListaPalabras.Add(new Palabra("TELEFONO", 3));
            ListaPalabras.Add(new Palabra("AVENTURA", 3));
            ListaPalabras.Add(new Palabra("CASCADA", 3));
            ListaPalabras.Add(new Palabra("GUITARRA", 3));
            ListaPalabras.Add(new Palabra("UNIVERSO", 3));
            ListaPalabras.Add(new Palabra("MARIPOSA", 3));
            ListaPalabras.Add(new Palabra("MONTAÑA", 3));

            // Dificultad 4 (palabras muy largas o complejas, 10+ letras)
            ListaPalabras.Add(new Palabra("PROGRAMACION", 4));
            ListaPalabras.Add(new Palabra("DINOSAURIO", 4));
            ListaPalabras.Add(new Palabra("REFRIGERADOR", 4));
            ListaPalabras.Add(new Palabra("EXTRAORDINARIO", 4));
            ListaPalabras.Add(new Palabra("ARQUITECTURA", 4));
            ListaPalabras.Add(new Palabra("DEMOCRACIA", 4));
            ListaPalabras.Add(new Palabra("TECNOLOGIA", 4));
            ListaPalabras.Add(new Palabra("MATEMATICA", 4));
            ListaPalabras.Add(new Palabra("BIBLIOTECA", 4));
            ListaPalabras.Add(new Palabra("HELICOPTERO", 4));
        }

        public void InicializarJuego(string usuario, int dificultad)
        {
            JugadorActual = new Usuario(usuario);
            JugadorActual.CantidadIntentos = 0;
            PalabraActual = CargarPalabra(dificultad);
        }

        private string CargarPalabra(int dificultad)
        {
            var palabrasDificultad = ListaPalabras.Where(p => p.Dificultad == dificultad).ToList();
            Random rand = new Random();
            int indice = rand.Next(palabrasDificultad.Count);
            return palabrasDificultad[indice].Texto;
        }

        public void FinJuego(int intentos)
        {
            if (JugadorActual != null)
            {
                JugadorActual.CantidadIntentos = intentos;
                Jugadores.Add(JugadorActual);
            }
        }

        public List<Usuario> DevolverListaUsuarios()
        {
            return Jugadores.OrderBy(u => u.CantidadIntentos).ToList();
        }
    }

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

    public class Usuario
    {
        public string Nombre { get; set; }
        public int CantidadIntentos { get; set; }

        public Usuario(string nombre)
        {
            Nombre = nombre;
            CantidadIntentos = 0;
        }
    }
}