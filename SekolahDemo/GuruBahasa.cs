using System;

namespace SekolahApp
{
    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur)
            : base(nama, umur, "Bahasa Indonesia")
        {
        }

        public void MengajarBahasa()
        {
            Console.WriteLine("[GuruBahasa] " + Nama + " sedang mengajarkan tata bahasa, membaca, dan menulis esai.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[GuruBahasa] " + Nama + " sedang mengoreksi karangan siswa.");
        }
    }
}
