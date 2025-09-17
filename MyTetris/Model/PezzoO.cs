using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTetris.Model
{
    class PezzoO : Pezzo
    {
        // Variabili
        private Point[] blocco = new Point[4];
        private Color colore;
        private int angolo;

        // COSTRUTTORE
        public PezzoO()
        {
            // Inizializzo il colore
            colore = Color.Yellow;
            angolo = 0;
            // Inizializzo le coordinate iniziali cosi da avere il pezzo centrale alla griglia
            blocco[0] = new Point(Griglia.COLONNE / 2 -1, 0);
            blocco[1] = new Point(Griglia.COLONNE / 2, 0);
            blocco[2] = new Point(Griglia.COLONNE / 2 -1, 1);
            blocco[3] = new Point(Griglia.COLONNE / 2, 1);
        }

        // Metodo get per il colore
        public override Color Colore
        {
            get { return colore; }
        }
        public override Point[] Blocco
        {
            get { return blocco; }
        }
        public override int Angolo
        {
            get { return angolo; }
            set { angolo = value; }
        }

        public override void Ruota()
        {
            // Il quadrato che ruota rimane sempre uguale
            /*
            *      0     90°     180    270°
            *             
            *     0 1    2 0     3 2    1 3
            *     2 3    3 1     1 0    0 2              
            *            
            */
        }
    }
}
