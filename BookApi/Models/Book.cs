namespace BookApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Judul { get; set; }
        public string Penulis { get; set; }
        public int TahunTerbit { get; set; }
        public bool Tersedia { get; set; }
    }
}
