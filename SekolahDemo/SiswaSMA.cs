using System;

namespace SekolahApp
{
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas)
            : base(nama, umur, kelas)
        {
        }

        public void Main()
        {
            Console.WriteLine("[SiswaSMA] " + Nama + " mengikuti kegiatan OSIS dan ekstrakulikuler.");
        }

        public void UjianNasional()
        {
            Console.WriteLine("[SiswaSMA] " + Nama + " mempersiapkan diri untuk Ujian Nasional SMA.");
        }

        public override void Aktivitas()
        {
            Console.WriteLine("[SiswaSMA] " + Nama + " (Kelas " + Kelas + ") belajar intensif untuk persiapan UN.");
        }
    }
}
