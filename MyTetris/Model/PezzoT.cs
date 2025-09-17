using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTetris.Model
{
    class PezzoT : Pezzo
    {
        // Variabili
        private Point[] blocco = new Point[4];
        private Color colore;
        private int angolo;

        // COSTRUTTORE
        public PezzoT()
        {
            // Inizializzo il colore
            colore = Color.Magenta;
            angolo = 0;
            // Inizializzo le coordinate iniziali cosi da avere il pezzo centrale alla griglia
            blocco[0] = new Point(Griglia.COLONNE / 2, 1);
            blocco[1] = new Point(Griglia.COLONNE / 2 -1 , 0);
            blocco[2] = new Point(Griglia.COLONNE / 2 , 0);
            blocco[3] = new Point(Griglia.COLONNE / 2 +1, 0);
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

        /* ROTAZIONE DEL PEZZO SU 2
        *     0     90°     180    270°
        *             
        *             1      0      3
        *   1 2 3   0 2    3 2 1    2 0             
        *     0       3             1
        */

        public override void Ruota()
        {
            bool rotazione = true;
            switch (angolo)
            {
                // Pezzo con angolazione 0 deve essere portato a 90
                case 0:
                    blocco[0].X -= 1;
                    blocco[0].Y -= 1;
                    blocco[1].X += 1;
                    blocco[1].Y -= 1;
                    blocco[3].X -= 1;
                    blocco[3].Y += 1;
                    break;
                // Pezzo con angolazione 90 deve essere portato a 180
                case 90:
                    blocco[0].X += 1;
                    blocco[0].Y -= 1;
                    blocco[1].X += 1;
                    blocco[1].Y += 1;
                    blocco[3].X -= 1;
                    blocco[3].Y -= 1;
                    break;
                // Pezzo con angolazione 180 deve essere portato a 270
                case 180:
                    blocco[0].X += 1;
                    blocco[0].Y += 1;
                    blocco[1].X -= 1;
                    blocco[1].Y += 1;
                    blocco[3].X += 1;
                    blocco[3].Y -= 1;
                    break;
                // Pezzo con angolazione 270 deve essere portato a 0
                case 270:
                    blocco[0].X -= 1;
                    blocco[0].Y += 1;
                    blocco[1].X -= 1;
                    blocco[1].Y -= 1;
                    blocco[3].X += 1;
                    blocco[3].Y += 1;
                    break;
                default:
                    rotazione = false;
                    break;
            }
            // Se ho eseguito la rotazione aggiorno l'orientazione del pezzo
            if (rotazione)
                // Aggiorno l'angolo
                angolo = (angolo + 90) % 360;
        }

    }
}
