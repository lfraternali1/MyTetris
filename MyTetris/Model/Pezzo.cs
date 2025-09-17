using System.Drawing;

namespace MyTetris.Model
{

    // Ogni pezzo può essere rappresentato come un array di 4 elementi (coppia di coordinate x,y)
    public abstract class Pezzo
    {
        // Colore del pezzo
        public abstract Color Colore { get; }
        // Array con le posizioni (x,y) dei blocchi che formano il pezzo
        public abstract Point[] Blocco { get; }
        // Orientazione del pezzo
        public abstract int Angolo { get; set; }

        // Metodo per ruotare un pezzo. 
        // Questo metodo riscritto per ogni tipo di pezzo dato che ognuno ha una rotazione diversa
        public abstract void Ruota();

        
    }
}
