using System;

namespace SekolahApp
{
    public class Guru : Orang
    {
        public string MataPelajaran { get; set; }

        public Guru(string nama, int umur, string mataPelajaran)
            : base(nama, umur)
        {
            MataPelajaran = mataPelajaran;
        }

        public void Mengajar()
        {
            Console.WriteLine("[Mengajar] " + Nama + " sedang mengajar mata pelajaran " + MataPelajaran + ".");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[Guru] " + Nama + " sedang mengajar " + MataPelajaran + " di kelas.");
        }

        public override void InfoOrang()
        {
            Console.WriteLine("+---------------------------------+");
            Console.WriteLine("  Nama           : " + Nama);
            Console.WriteLine("  Umur           : " + Umur + " tahun");
            Console.WriteLine("  Tipe           : " + this.GetType().Name);
            Console.WriteLine("  Mata Pelajaran : " + MataPelajaran);
            Console.WriteLine("+---------------------------------+");
        }
    }
}
