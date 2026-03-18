namespace fskdshgksjgdcbvdksjrgt
{
    public partial class Form1 : Form
    {

        Bank bank = new Bank();
        Konto konto1 = new Konto("Alice", "DE92", 0);
        Konto konto2 = new Konto("Bob", "DE93", 0);;
        Konto konto3 = new Konto("Hans", "DE94", 0);



        public Form1()
        {
            InitializeComponent();
          
            AktualisiereAnzeige();
        }

        private void BtnEinzahlung_Click(object sender, EventArgs e)
        {
            double betrag = (double)numBetrag.Value;

            if (konto1.Einzahlen(betrag))
            {
                AktualisiereAnzeige();
            }
            else
            {
                MessageBox.Show("Betrag muss größer als 0 sein!");
            }
        }

        private void BtnAbhebung_Click(object sender, EventArgs e)
        {
            double betrag = (double)numBetrag.Value;

            if (konto1.Abheben(betrag))
            {
                AktualisiereAnzeige();
            }
            else
            {
                MessageBox.Show("Betrag muss positiv sein und darf nicht größer als der Kontostand sein!");
            }
        }

        private void AktualisiereAnzeige()
        {
          
            lstProtokoll.Items.Clear();
            foreach (var transaktion in konto1.GetTransaktionsprotokoll())
            {
                lstProtokoll.Items.Add(transaktion);
            }



        }

        private void lblBobKontostand_Click(object sender, EventArgs e)
        {

        }

        private void lblKundeName_Click(object sender, EventArgs e)
        {

        }

        private void numBetragBob_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numBetragCharlie_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numBetrag_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numTransfer_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblCharlie_Click(object sender, EventArgs e)
        {

        }

        private void lstProtokoll_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
