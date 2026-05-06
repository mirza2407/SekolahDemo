using System;

namespace SekolahApp
{
    public class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas)
            : base(nama, umur, kelas)
        {
        }

        public void Main()
        {
            Console.WriteLine("[SiswaSD] " + Nama + " mengikuti kegiatan upacara bendera dan bermain.");
        }

        public void UjianNasional()
        {
            Console.WriteLine("[SiswaSD] " + Nama + " sedang mengerjakan Ujian Nasional SD (UASBN).");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[SiswaSD] " + Nama + " (Kelas " + Kelas + ") bermain sambil belajar di SD.");
        }
    }
}
