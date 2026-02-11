namespace Cronometro
{
    public partial class frmCronometro : Form
    {
        int milisg = 0;
        public frmCronometro()
        {
            InitializeComponent();

        }
        
        private void tpCronometro_Tick(object sender, EventArgs e)
        {
            milisg += tpCronometro.Interval;
            TimeSpan tp = TimeSpan.FromMilliseconds(milisg);
            lbTiempo.Text = tp.ToString(@"mm\:ss\:fff");
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {

            tpCronometro.Start();

        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tpCronometro.Stop();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            milisg = 0;
            lbTiempo.Text = "00:00:00";
        }
    }
}
