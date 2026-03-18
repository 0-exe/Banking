namespace fskdshgksjgdcbvdksjrgt
{
    public class Konto
    {
        public string KundeName { get; set; }
        public string IBAN { get; set; }
        public  double Kontostand { get; set; }
        private List<string> transaktionsprotokoll = new List<string>();

        public Konto(string kundeName, string iban, double kontostand)
        {
            KundeName = kundeName;
            IBAN = iban;
            Kontostand = kontostand;
        }

        public bool Einzahlung(double betrag)
        {
            if (betrag > 0)
            {
                Kontostand += betrag;
                transaktionsprotokoll.Add($"Einzahlung: +{betrag:F2}€ | Kontostand: {Kontostand:F2}€");
                return true;
            }
            return false;
        }

        public bool Abhebung(double betrag)
        {
            if (betrag > 0 && betrag <= Kontostand)
            {
                Kontostand -= betrag;
                transaktionsprotokoll.Add($"Abhebung: -{betrag:F2}€ | Kontostand: {Kontostand:F2}€");
                return true;
            }
            return false;
        }

        public List<string> GetTransaktionsprotokoll()
        {
            return transaktionsprotokoll;
        }

        public void ClearProtokoll()
        {
            transaktionsprotokoll.Clear();
        }
    }
}
