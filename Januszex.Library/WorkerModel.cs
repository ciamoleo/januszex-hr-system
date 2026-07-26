namespace Januszex.Library
{
    public class WorkerModel
    {
        public int IdPracownika { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Miasto { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Narodowość { get; set; }
        public string TypUmowy { get; set; }
        public bool StatusStudenta { get; set; }
        public string IBAN { get; set; }
        public decimal StawkaBazowa { get; set; }
        public string PelneImie => $"{Imie} {Nazwisko}";
    }
}
