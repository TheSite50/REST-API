namespace REST_API
{
    public record Product
    {
        public int Id { get; set; }

        public required string Typ { get; set; }
        public required string Marka { get; set; }
        public string? Nazwa { get; set; }

        public decimal Cena { get; set; }
        public decimal CenaZakupu { get; set; }

        public int Ilosc { get; set; }

        public DateTime DataZakupu { get; set; }
        public string? Dostawca { get; set; }

    }
}
