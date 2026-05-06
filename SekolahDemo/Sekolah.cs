using System;
using System.Collections.Generic;

namespace SekolahApp
{
    public class Sekolah
    {
        public string NamaSekolah { get; set; }
        private List<Orang> daftarOrangList;

        public Sekolah(string namaSekolah)
        {
            NamaSekolah = namaSekolah;
            daftarOrangList = new List<Orang>();
        }

        public void TambahOrang(Orang orang)
        {
            daftarOrangList.Add(orang);
            Console.WriteLine("  >> " + orang.Nama + " (" + orang.GetType().Name + ") berhasil ditambahkan ke " + NamaSekolah + ".");
        }

        public void DaftarOrang()
        {
            Console.WriteLine();
            Console.WriteLine("=================================================");
            Console.WriteLine("  DAFTAR WARGA SEKOLAH: " + NamaSekolah.ToUpper());
            Console.WriteLine("=================================================");
            Console.WriteLine("  Total: " + daftarOrangList.Count + " orang terdaftar");
            Console.WriteLine("-------------------------------------------------");

            int no = 1;
            foreach (Orang orang in daftarOrangList)
            {
                Console.Write("  " + no + ". ");
                no++;
                orang.InfoOrang();
                Console.WriteLine();
            }
        }

        public List<Orang> GetSemuaOrang()
        {
            return daftarOrangList;
        }
    }
}
