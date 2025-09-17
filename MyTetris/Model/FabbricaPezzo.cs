using System;

namespace MyTetris.Model
{
    // Classe per generare un pezzo casualmente
    class FabbricaPezzo
    {
        // Variabile per generare i numeri casuali
        private Random rnd;

        // COSTRUTTORE
        public FabbricaPezzo()
        {
            // Inizializzo
            rnd = new Random();
        }

        // METODI

        // Metodo per estratte un pezzo in maniera casuale
        public Pezzo EstraiPezzo()
        {
            Pezzo pezzoCorrente = null;
            // Creo un pezzo casualmente generando un numero ranndom da 0 a 6
            switch (rnd.Next(0, 7))
            {
                case 0:
                    pezzoCorrente = new PezzoI();
                    break;
                case 1:
                    pezzoCorrente = new PezzoJ();
                    break;
                case 2:
                    pezzoCorrente = new PezzoL();
                    break;
                case 3:
                    pezzoCorrente = new PezzoO();
                    break;
                case 4:
                    pezzoCorrente = new PezzoS();
                    break;
                case 5:
                    pezzoCorrente = new PezzoT();
                    break;
                case 6:
                    pezzoCorrente = new PezzoZ();
                    break;
            }
            return pezzoCorrente;
        }
    }
}
