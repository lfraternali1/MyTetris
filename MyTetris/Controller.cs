using MyTetris.View;
using MyTetris.Model;
using System.Drawing;
using System.Windows.Forms;

namespace MyTetris.Controller
{
    class Controller
    {
        // Costante dimensione dei blocchi
        private const int GRANDEZZABLOCCHI = 22;

        // Istanza di model
        private Model.Model model;
        // Istanza di view
        private ViewPrincipale view;
        // Pennello per colorare i blocchi
        private SolidBrush brush = new SolidBrush(Color.White);
        // Rettangolo che contiene l'anteprima del pezzo successivo
        private Rectangle anteprima = new Rectangle(250, 168, 100, 100);
        // Rettangolo che contiene la griglia
        private Rectangle grigliaContainer = new Rectangle(0,
                                                           0,
                                                           GRANDEZZABLOCCHI * (Griglia.COLONNE + 1),
                                                           GRANDEZZABLOCCHI * (Griglia.RIGHE + 1));
        // Variabile che tiene traccia se il pezzo è posizionato
        private bool pezzoPosizionato = false;
        // Vriabile che tiene traccia se il gioco è in pausa
        private bool giocoInPausa = false;
        // Variabile che tiene traccia del livello
        private int livello;


        // COSTRUTTORE
        public Controller()
        {
            // Inizializzo la view
            view = new ViewPrincipale();
            // Gestisco la pressione dei tasti
            view.KeyDown += new KeyEventHandler(Tetris_Form_KeyDown);
            // Gestisco l' aggiornamento della vista
            view.Paint += new PaintEventHandler(DisegnaView);
            // Gestione del timer
            view.timer.Tick += new System.EventHandler(Tetris_Form_Tick);
        }

        // METODI 
        // Metodo per inizializzare il gioco
        public void InizioGioco()
        {
            // Inizializzo il gioco
            model = new Model.Model();
            view.Punteggio = "Punteggio: " + model.Punteggio.ToString();
            view.Linee = "Linee: " + model.Linee.ToString();
            view.Livello = "Livello: " + model.Livello.ToString();
            livello = model.Livello;
            // Mostro la View principale
            view.ShowDialog();
        }

        // Gestione della pressione dei tasti
        private void Tetris_Form_KeyDown(object sender, KeyEventArgs e)
        {
            // Se il gioco non è in pausa
            if (!giocoInPausa)
                switch (e.KeyData)
                {

                    // Per ogni movimento devo spostare il pezzo quindi ridisegnarlo
                    case Keys.Up:
                        // Rotazione
                        model.RuotaPezzo();
                        break;
                    case Keys.Down:
                        MuoviGiu();
                        break;
                    // Movimento a sinistra
                    case Keys.Left:
                        model.ControlloMuoviSx();
                        break;
                    // Movimento a destra
                    case Keys.Right:
                        model.ControlloMuoviDx();
                        break;
                    // Metto il gioco in pausa
                    case Keys.P:
                        Pausa();
                        break;
                }
            // Riprendo il gioco
            else if (e.KeyData == Keys.P)
                Pausa();
                

            view.Invalidate(grigliaContainer);
            view.Update();
        }

        // Timer che porta giu il pezzo ogni intervallo di tempo
        private void Tetris_Form_Tick(object sender, System.EventArgs e)
        {
            MuoviGiu();
        }

        // Metodo per mettere in pausa
        private void Pausa()
        {
            if (view.timer.Enabled == true)
            {
                // Metto il gioco in pausa
                giocoInPausa = true;
                // Disattivo il timer
                view.timer.Enabled = false;
            }
            else
            {
                // Riprendo il gioco
                giocoInPausa = false;
                // Riattivo il timer
                view.timer.Enabled = true;

            }
        }

        // Disegno gli elementi nella View
        private void DisegnaView(object sender,  PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Gestione dell'evento Paint
            // Disegno la griglia con i pezzi già posizionati 
            DisegnaGriglia(g, e);
            // Disegna il pezzo corrente
            DisegnaPezzoCorrente(model.PezzoCorrente, g, e);
            // Disegno il rettangolo dove posiziono il pezzo successivo
            brush.Color = Color.Black;
            g.FillRectangle(brush, anteprima);
            // Disegna il pezzo successivo
            DisegnaPezzoSuccessivo(model.PezzoSuccessivo, g, e);
        }

        // Metodo per disegnare la griglia con i pezzi posizionati
        private void DisegnaGriglia(Graphics g, PaintEventArgs e)
        {
            for (int i = 0; i < model.Griglia.Campo.GetLength(0); i++)
                for (int j = 0; j < model.Griglia.Campo.GetLength(1); j++)
                {
                    brush.Color = model.Griglia.Campo[i, j];
                    g.FillRectangle(brush, new Rectangle(1 + (j * (GRANDEZZABLOCCHI + 1)),
                                                         1 + (i * (GRANDEZZABLOCCHI + 1)),
                                                         GRANDEZZABLOCCHI,
                                                         GRANDEZZABLOCCHI));
                }
        }

        /* Metodo per disegnare il pezzo corrente */
        private void DisegnaPezzoCorrente(Pezzo p, Graphics g, PaintEventArgs e)
        {
            brush.Color = p.Colore;
            for (int linea = 0; linea < 4; linea++)
                g.FillRectangle(brush,
                                new Rectangle(1 + p.Blocco[linea].X * (GRANDEZZABLOCCHI + 1),
                                              1 + p.Blocco[linea].Y * (GRANDEZZABLOCCHI + 1),
                                              GRANDEZZABLOCCHI,
                                              GRANDEZZABLOCCHI));
        }

        // Metodo per disegnare il pezzo successivo
        private void DisegnaPezzoSuccessivo(Pezzo p, Graphics g, PaintEventArgs e)
        {
            brush.Color = p.Colore;
            // Centro meglio i pezzi quadrato e linea
            if ((p.GetType() == typeof(PezzoI)) || (p.GetType() == typeof(PezzoO)))
                for (int linea = 0; linea < 4; linea++)
                    e.Graphics.FillRectangle(brush,
                                             new Rectangle(260 + (p.Blocco[linea].X - 3) * 20,
                                                           168 + (p.Blocco[linea].Y + 2) * 20,
                                                           20,
                                                           20));
            else

                for (int linea = 0; linea < 4; linea++)
                    e.Graphics.FillRectangle(brush,
                                             new Rectangle(250 + (p.Blocco[linea].X - 3) * 20,
                                                           168 + (p.Blocco[linea].Y + 2) * 20,
                                                           20,
                                                           20));
        }

        // Metodo per diminuire intervallo di tempo al crescere del livello senza scendere sotto i 200
        private void DiminuisciIntervallo()
        {
            if (view.timer.Interval >= 200)
                view.timer.Interval -= 50;
        }

        // Metodo che muove in giu il pezzo corrente e aggiorna informazioni
        private void MuoviGiu()
        {
            // Controllo che il gioco sia in corso
            if (model.GiocoInCorso)
            {
                // Controllo se il pezzo è posizionato
                if (!pezzoPosizionato)
                {
                    // Se non è posizionato viene spostato verso il basso
                    pezzoPosizionato = model.MuoviGiu();
                    // Ricontrollo il posizionamento
                    if (pezzoPosizionato)
                    {
                        view.Invalidate(grigliaContainer);
                        // Ora che il pezzo è posizionato seleziono il pezzo successivo
                        model.EstraiPezzo();
                        // Imposto a falso la proprietà che mi indica se ho posizionato il pezzo nella griglia
                        pezzoPosizionato = false;

                        // Aggiorno il punteggio
                        view.Punteggio = "Punteggio: " + model.Punteggio.ToString();
                        // Aggiorno le linee
                        view.Linee = " Linee " + model.Linee.ToString();
                        // Aggiono il livello
                        if (livello != model.Livello)
                        {
                            livello = model.Livello;
                            DiminuisciIntervallo();
                            view.Livello = "Livello: " + model.Livello.ToString();
                        }
                    }
                }
            }
            else
            {
                // Gioco terminato
                this.view.timer.Enabled = false;
                MessageBox.Show("PUNTEGGIO FINALE: " + model.Punteggio);

            }
            // Ridisegno griglia e anteprima
            view.Invalidate(grigliaContainer);
            view.Invalidate(anteprima);
            view.Update();
        }
    }
}