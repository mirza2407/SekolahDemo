using System;

namespace SekolahApp
{
    public class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur)
            : base(nama, umur, "Matematika")
        {
        }

        public void MengajarHitung()
        {
            Console.WriteLine("[GuruMatematika] " + Nama + " sedang mengajarkan operasi hitung: penjumlahan, perkalian, aljabar.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[GuruMatematika] " + Nama + " sedang menyiapkan soal-soal matematika untuk ujian.");
        }
    }
}
