using System;

namespace SekolahApp
{
    public class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public Orang(string nama, int umur)
        {
            Nama = nama;
            Umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine("[Orang] " + Nama + " sedang melakukan aktivitas sehari-hari.");
        }

        public virtual void InfoOrang()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("  Nama  : " + Nama);
            Console.WriteLine("  Umur  : " + Umur + " tahun");
            Console.WriteLine("  Tipe  : " + this.GetType().Name);
            Console.WriteLine("---------------------------------");
        }
    }
}
