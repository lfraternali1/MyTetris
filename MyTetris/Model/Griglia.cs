using System.Drawing;

namespace MyTetris.Model
{
    // Classe che rappresenta la griglia di gioco
    public class Griglia
    {
        // Costanti
        public const int RIGHE = 22;
        public const int COLONNE = 10;
        // Il campo di gioco è rappresentato come una griglia, quindi come una matrice COLONNE*RIGHE
        private static Color[,] campo = new Color[RIGHE, COLONNE];
        public Color[,] Campo
        {
            get { return campo; }
        }

        // COSTRUTTORE
        public Griglia()
        {
            // Inizializzo la griglia
            SvuotaGriglia();
        }

        // Metodo per svuotare la griglia
        private void SvuotaGriglia()
        {
            for (int i = 0; i < RIGHE; i++)
                for (int j = 0; j < COLONNE; j++)
                        campo[i, j] = Color.Black;
        }
    }
}
