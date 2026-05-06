using System;

namespace SekolahApp
{
    public class Siswa : Orang
    {
        public string Kelas { get; set; }

        public Siswa(string nama, int umur, string kelas)
            : base(nama, umur)
        {
            Kelas = kelas;
        }

        public void Belajar()
        {
            Console.WriteLine("[Belajar] " + Nama + " (Kelas " + Kelas + ") sedang belajar dengan tekun.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[Siswa] " + Nama + " (Kelas " + Kelas + ") sedang belajar di sekolah.");
        }

        public override void InfoOrang()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("  Nama  : " + Nama);
            Console.WriteLine("  Umur  : " + Umur + " tahun");
            Console.WriteLine("  Tipe  : " + this.GetType().Name);
            Console.WriteLine("  Kelas : " + Kelas);
            Console.WriteLine("---------------------------------");
        }
    }
}
