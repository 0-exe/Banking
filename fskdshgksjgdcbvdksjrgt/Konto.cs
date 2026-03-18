namespace fskdshgksjgdcbvdksjrgt
{
    public class Konto
    {
        public string _KundeName {get; set;}
        public string _IBAN {get; set;}
        public  double _Kontostand {get; set;} = 0.0;
        public double _dispoLimit {get; set;}
        public List<string> transaktionsprotokoll = new List<string>();

        public Konto(string kundeName, string iban, double dispoLimit)
        {
            _KundeName = kundeName;
            _IBAN = iban;
            _dispoLimit = -1 * dispoLimit;
        }

        public bool Einzahlen(double betrag)
        {
            if (betrag > 0)
            {
                _Kontostand += betrag;
                transaktionsprotokoll.Add($" +{betrag:F2}€ | neu {_Kontostand:F2}€");
                return true;
            }
            return false;
        }

        public bool Abheben(double betrag)
        {
            if (betrag > 0 && betrag <= _Kontostand)
            {
                _Kontostand -= betrag;
                transaktionsprotokoll.Add($" -{betrag:F2}€ | neu {_Kontostand:F2}€");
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
