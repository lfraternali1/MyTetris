using System.Windows.Forms;

namespace MyTetris.View
{
    public partial class ViewPrincipale : Form
    {
        private delegate void KeyEventHandler(object sender, KeyEventArgs e);
        private delegate void PaintEventHandler(object sender, PaintEventArgs e);
        private delegate void EventHandler(object sender, System.EventArgs e);

        public Timer timer;

        public ViewPrincipale()
        {
            InitializeComponent();
            timer = new Timer
            {
                Enabled = true,
                Interval = 600
            };
            DoubleBuffered = true;
            
        }


        public string Punteggio
        {
            set { labelPunteggio.Text = value; }
        }

        public string Livello
        {
            set { labelLivello.Text = value; }
        }

        public string Linee
        {
            set { labelLinee.Text = value; }
        }

        public int IntervalloTempo
        {
            get { return timer.Interval; }
            set { timer.Interval = value; }
        }
    }
}