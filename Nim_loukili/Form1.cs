namespace Nim_loukili
{
    public partial class Form1 : Form
    {
        int Hoelzer = 15;
        int AktuellerSpieler = 1;
        public Form1()
        {
            InitializeComponent();
            AnzeigeAktualisieren();
        }
        private void AnzeigeAktualisieren() //Hilfe von KI, Damit der wert auch sinkt und nicht immer 15 bleibt
        {

        }

        private void ZugMachen(int anzahl)           //Hilfe von KI, Damit auch was pasiert
        {
            if (Hoelzer >= anzahl)
            {
                Hoelzer = Hoelzer - anzahl;
                AnzeigeAktualisieren();
                if(Hoelzer == 0)
                {
                    MessageBox.Show("Spieler " + AktuellerSpieler + " hat verloren!");
                }
                else
                {

                }
            }
            else 
            {
                
            }
           
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNeuesSpiel_Click(object sender, EventArgs e)
        {

        }

        private void btnNehmen3_Click(object sender, EventArgs e)
        {

        }

        private void btnNehmen2_Click(object sender, EventArgs e)
        {

        }

        private void btnNehmen1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
