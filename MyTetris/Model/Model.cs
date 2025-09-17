using System.Drawing;

namespace MyTetris.Model
{
    class Model
    {
        // Creo un istanza di Griglia
        private Griglia griglia = new Griglia();

        public Griglia Griglia
        {
            get { return griglia; }
        }

        // Creo un'istanza di FabbricaPezzo
        private FabbricaPezzo fabbrica = new FabbricaPezzo();

        // Pezzo corrente, che il giocatore sta muovendo
        private Pezzo pezzoCorrente;
        public Pezzo PezzoCorrente
        {
            get { return pezzoCorrente; }
        }

        // Pezzo successivo a quello corrente
        private Pezzo pezzoSuccessivo;
        public Pezzo PezzoSuccessivo
        {
            get { return pezzoSuccessivo; }
        }

        // Variabile per capire se il gioco è in pausa
        private bool giocoInCorso = false;
        public bool GiocoInCorso
        {
            get { return giocoInCorso; }
            set { giocoInCorso = value; }
        }

        // Variabile che tiene traccia del punteggio
        private int punteggio;
        public int Punteggio
        {
            get { return punteggio; }
            private set { punteggio = value;}
        }

        // Variabile che tiene traccia del livello
        private int livello;
        public int Livello
        {
            get { return livello; }
            private set { livello = value; }
        }

        // Variabile che tiene traccia delle linee
        private int linee;
        public int Linee
        {
            get { return linee; }
            private set { linee = value; }
        }

        // COSTRUTTORE
        public Model()
        {
            // Inizializzo il gioco
            pezzoCorrente = null;
            pezzoSuccessivo = null;
            giocoInCorso = true;
            punteggio = 0;
            livello = 1;
            EstraiPezzo();
        }

        // METODI

        // Metodo per estrarre un pezzo
        public void EstraiPezzo()
        {
            // Al primo avvio estraggo due pezzi
            if (pezzoCorrente == null && pezzoSuccessivo == null)
            {
                pezzoCorrente = fabbrica.EstraiPezzo();
                pezzoSuccessivo = fabbrica.EstraiPezzo();
            }
            // Se non è il primo avvio assegno al pezzo corrente il valore del pezzo successivo
            // e al pezzo successivo assegno un nuovo valore
            else
            {
                pezzoCorrente = pezzoSuccessivo;
                pezzoSuccessivo = fabbrica.EstraiPezzo();
            }
        }

        // Metodo per posizionare un pezzo nella griglia
        private void PosizionaPezzo()
        {
            foreach (var blocco in pezzoCorrente.Blocco)
                if (blocco.Y < 0)
                    FineGioco();
                else
                    griglia.Campo[blocco.Y, blocco.X] = pezzoCorrente.Colore;
        }

        // Metodo per controllare se ho realizzato una linea completa
        private void ControllaLinea()
        {
            // Numero delle linee da eliminare
            int cont = 0;
            // Vettore di bool rappresentanti le liee da eliminare inizializzate tutti true (da eliminare)
            bool daEliminare;
            // Scorro le linee
            for (int linea = 0; linea < Griglia.RIGHE; linea++)
            {
                // Inizializzo a true (da eliminare)
                daEliminare = true;
                // Scorro le colonne
                for (int colonna = 0; (colonna < Griglia.COLONNE && (daEliminare)); colonna++)
                    // Controllo se l'entry della matrice è vuota (colore nero)
                    if (griglia.Campo[linea, colonna] == Color.Black)
                        // Se è vuota la linea non è da eliminare 
                        daEliminare = false;

                // Al termine del controllo verifico se la linea è da eliminare
                if (daEliminare)
                {
                    // Aggiorno il contatore che arriverà massimo a 4
                    cont++;

                    // Faccio scorrere la linea da eliminare fino in cima (linea 0)
                    for (int rimuovi = linea; rimuovi > 0; rimuovi--)
                        for (int colonna = 0; colonna < Griglia.COLONNE; colonna++)
                            // Scambio la linea da eliminare con quella sopra
                            griglia.Campo[rimuovi, colonna] = griglia.Campo[rimuovi - 1, colonna];

                    // Ora che la linea da eliminare è in cima imposto a nero i suoi campi
                    for (int colonna = 0; colonna < Griglia.COLONNE; colonna++)
                        griglia.Campo[0, colonna] = Color.Black;
                    
                }
            }
            AggiornaPunteggio(cont);
            AggiornaLivello();
            linee += cont;
        }
        // Metodo per aggiornare il livello
        private void AggiornaLivello()
        {
            if ((punteggio / (livello * 100)) >= 1)
                livello++;
        }

        // Metodo per aggiornare il punteggio, se segno piu di una linea alla volta ottengo più punti
        private void AggiornaPunteggio(int cont)
        {
            switch (cont)
            {
                case 1:
                    punteggio += 10;
                    break;
                case 2:
                    punteggio += 22;
                    break;
                case 3:
                    punteggio += 36;
                    break;
                case 4:
                    punteggio += 50;
                    break;
            }
        }

        // Metodo per terminare il gioco
        private void FineGioco()
        {
            giocoInCorso = false;
        }

        // METODI PER ESEGUIRE/CONTROLLARE IL MOVIMENTO DEL PEZZO CORRENTE

        // Metodo per muovere un blocco in una direzione
        private void Muovi(int x, int y)
        {
            for (int i = 0; i < 4; i++)
                pezzoCorrente.Blocco[i] = new Point(pezzoCorrente.Blocco[i].X += x,
                                                    pezzoCorrente.Blocco[i].Y += y);
        }

        // Metodo per muovere, se possibile, un pezzo verso sinistra
        public void ControlloMuoviSx()
        {
            bool controllo = true;
            foreach (var blocco in pezzoCorrente.Blocco)
                if ((blocco.X == 0) ||
                    (blocco.Y > 0 && griglia.Campo[blocco.Y, blocco.X - 1] != Color.Black))
                    controllo = false;
            if (controllo)
                // Sottraggo 1 alla cordinata x di ogni blocco
                Muovi(-1, 0);
        }

        // Metodo per muovere, se possibile, un pezzo verso destra
        public void ControlloMuoviDx()
        {
            bool controllo = true;
            foreach (var blocco in pezzoCorrente.Blocco)
                if ((blocco.X == Griglia.COLONNE - 1) ||
                   (blocco.Y > 0 && griglia.Campo[blocco.Y, blocco.X + 1] != Color.Black))
                    controllo = false;
            if (controllo)
                // Aggiungo 1 alla coordinata x di ogni blocco 
                Muovi(1, 0);
        }

        // Metodo per controllare se posso muovere un pezzo verso il basso 
        private bool ControlloMuoviGiu()
        {
            bool controllo = true;
            // Controllo se il pezzo può essere mosso
            foreach (var blocco in pezzoCorrente.Blocco)
                if ((blocco.Y == Griglia.RIGHE - 1) ||
                    (griglia.Campo[blocco.Y + 1, blocco.X] != Color.Black))
                    controllo = false;
            return controllo;
        }

        // Metodo per muovere un pezzo verso il basso
        public bool MuoviGiu()
        {
            bool pezzoPosizionato = false;

            // Controllo di non aver perso
            if (griglia.Campo[0, Griglia.COLONNE / 2] != Color.Black)
            {
                FineGioco();
            }
            else
            {
                // Controllo se il pezzo non sia arrivato in fondo o si appoggia su altri pezzi
                if (ControlloMuoviGiu())
                {
                    Muovi(0, +1);
                }
                else
                {
                    // Se un pezzo non può essere spostato verso il basso significa che lo devo posizionare
                    PosizionaPezzo();
                    pezzoPosizionato = true;
                    ControllaLinea();
                }
            }
            return pezzoPosizionato;
        }

        // Metodo che esegue la rotazione la controlla e poi la convalida
        public void RuotaPezzo()
        {
            bool controllo = true;

            // Copio il pezzo corrente in un pezzo temporaneo
            Point[] temp = new Point[4];
            int angolo = pezzoCorrente.Angolo;
            for (int i = 0; i < 4; i++)
                temp[i] = PezzoCorrente.Blocco[i];
            // Ruoto il pezzo temporaneo e controllo le coordinate dei blocchi
            pezzoCorrente.Ruota();
            // Controllo che il pezzo non sia uscito lateralmente dalla griglia 
            // o che non sia sopra un pezzo gia posizionato
            foreach (var blocco in pezzoCorrente.Blocco)
                if ((blocco.X > Griglia.COLONNE - 1) ||
                    (blocco.X < 0) ||
                    (blocco.Y > 21) ||
                    (blocco.Y > 0 && (griglia.Campo[blocco.Y, blocco.X] != Color.Black)))
                    controllo = false;
            // Se la rotazione non è possibile ripristino i valori iniziali
            if (!controllo)
            {
                for (int i = 0; i < 4; i++)
                    pezzoCorrente.Blocco[i] = temp[i];
                pezzoCorrente.Angolo = angolo;
            }
        }
    }
}