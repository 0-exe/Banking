namespace fskdshgksjgdcbvdksjrgt
{
    public partial class Form1 : Form
    {
        private Konto konto;

        public Form1()
        {
            InitializeComponent();
            // Starte mit initialisiertem Konto
            konto = new Konto("Hugo", "DE92", 0);
            AktualisiereAnzeige();
        }

        private void BtnEinzahlung_Click(object sender, EventArgs e)
        {
            double betrag = (double)numBetrag.Value;

            if (konto.Einzahlung(betrag))
            {
                AktualisiereAnzeige();
                numBetrag.Value = 0;
            }
            else
            {
                MessageBox.Show("Betrag muss größer als 0 sein!");
            }
        }

        private void BtnAbhebung_Click(object sender, EventArgs e)
        {
            double betrag = (double)numBetrag.Value;

            if (konto.Abhebung(betrag))
            {
                AktualisiereAnzeige();
                numBetrag.Value = 0;
            }
            else
            {
                MessageBox.Show("Betrag muss positiv sein und darf nicht größer als der Kontostand sein!");
            }
        }

        private void AktualisiereAnzeige()
        {
            lblKundeName.Text = konto.KundeName;
            lblIBAN.Text = konto.IBAN;

            lstProtokoll.Items.Clear();
            foreach (var transaktion in konto.GetTransaktionsprotokoll())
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
    }
}
