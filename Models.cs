using System;
using System.Drawing;

namespace AplikasiPerpustakaan
{
    public class Buku
    {
        public string ID { get; set; } = string.Empty;
        public string Judul { get; set; } = string.Empty; 
        public string Author { get; set; } = string.Empty;
        public int TahunTerbit { get; set; }
        public string Penerbit { get; set; } = string.Empty;
        public string Ringkasan { get; set; } = string.Empty;
        public Image? Gambar { get; set; }
    }

    public class Peminjam
    {
        public string ID { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string NoHp { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = "Aktif";
        public string Alamat { get; set; } = string.Empty;
        public Image? Foto { get; set; }
    }

    public class PeminjamanBuku
    {
        public string ID { get; set; } = string.Empty;
        public string NamaPeminjam { get; set; } = string.Empty;
        public string JudulBuku { get; set; } = string.Empty;
        public DateTime TglPinjam { get; set; }
        public DateTime TglKembali { get; set; }
        public string Status { get; set; } = "dipinjam";
    }
}