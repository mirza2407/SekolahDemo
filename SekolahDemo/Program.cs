using System;
using System.Collections.Generic;

namespace SekolahApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================================================");
            Console.WriteLine("     SELAMAT DATANG DI SEKOLAH APP v1.0");
            Console.WriteLine("     Demonstrasi OOP: Inheritance &");
            Console.WriteLine("     Polymorphism dalam C#");
            Console.WriteLine("================================================");
            Console.WriteLine();

            // ------------------------------------------------
            // LANGKAH 1: Buat objek Sekolah
            // ------------------------------------------------
            Console.WriteLine(">> Membuat Objek Sekolah");
            Console.WriteLine("------------------------------------------------");
            Sekolah sekolah = new Sekolah("SMA Negeri 1 Surabaya");
            Console.WriteLine("  Sekolah '" + sekolah.NamaSekolah + "' berhasil dibuat!");
            Console.WriteLine();

            // ------------------------------------------------
            // LANGKAH 2: Buat beberapa objek Orang
            // ------------------------------------------------
            Console.WriteLine(">> Membuat Objek-Objek Orang");
            Console.WriteLine("------------------------------------------------");

            SiswaSD siswaSD1 = new SiswaSD("gavin", 10, "5A");
            SiswaSD siswaSD2 = new SiswaSD("dinar ayu", 11, "6B");
            SiswaSMA siswaSMA1 = new SiswaSMA("Rega putri", 16, "XI IPA 1");
            SiswaSMA siswaSMA2 = new SiswaSMA("Dewi Lestari", 17, "XII IPS 2");
            GuruMatematika guruMath = new GuruMatematika("Pak Hendra", 45);
            GuruBahasa guruBahasa = new GuruBahasa("Bu Sinta", 38);

            Console.WriteLine("  Semua objek berhasil dibuat!");
            Console.WriteLine();

            // ------------------------------------------------
            // LANGKAH 3: Tambahkan ke Sekolah
            // ------------------------------------------------
            Console.WriteLine(">> Mendaftarkan Orang ke Sekolah");
            Console.WriteLine("------------------------------------------------");
            sekolah.TambahOrang(siswaSD1);
            sekolah.TambahOrang(siswaSD2);
            sekolah.TambahOrang(siswaSMA1);
            sekolah.TambahOrang(siswaSMA2);
            sekolah.TambahOrang(guruMath);
            sekolah.TambahOrang(guruBahasa);

            // ------------------------------------------------
            // LANGKAH 4: Tampilkan semua data
            // ------------------------------------------------
            Console.WriteLine();
            Console.WriteLine(">> Menampilkan Semua Data");
            sekolah.DaftarOrang();

            // ------------------------------------------------
            // LANGKAH 5: Demonstrasikan Polymorphism
            // ------------------------------------------------
            Console.WriteLine(">> Demonstrasi POLYMORPHISM");
            Console.WriteLine("================================================");
            Console.WriteLine("  Memanggil Aktivitas() pada setiap objek...");
            Console.WriteLine("  (Method yang sama, perilaku berbeda-beda!)");
            Console.WriteLine("------------------------------------------------");

            List<Orang> semuaOrang = sekolah.GetSemuaOrang();
            foreach (Orang orang in semuaOrang)
            {
                orang.Aktivitas();
            }

            // ------------------------------------------------
            // LANGKAH 6: Panggil method khusus
            // ------------------------------------------------
            Console.WriteLine();
            Console.WriteLine(">> Memanggil Method Khusus Setiap Subclass");
            Console.WriteLine("================================================");

            Console.WriteLine();
            Console.WriteLine("--- Method khusus SiswaSD ---");
            siswaSD1.Belajar();
            siswaSD1.Main();
            siswaSD1.UjianNasional();

            Console.WriteLine();
            Console.WriteLine("--- Method khusus SiswaSMA ---");
            siswaSMA1.Belajar();
            siswaSMA1.Main();
            siswaSMA1.UjianNasional();

            Console.WriteLine();
            Console.WriteLine("--- Method khusus GuruMatematika ---");
            guruMath.Mengajar();
            guruMath.MengajarHitung();

            Console.WriteLine();
            Console.WriteLine("--- Method khusus GuruBahasa ---");
            guruBahasa.Mengajar();
            guruBahasa.MengajarBahasa();

            // ------------------------------------------------
            // BONUS: Type checking dengan is / as
            // ------------------------------------------------
            Console.WriteLine();
            Console.WriteLine(">> Demonstrasi 'is' dan 'as' (Type Checking)");
            Console.WriteLine("================================================");
            foreach (Orang orang in semuaOrang)
            {
                if (orang is Siswa)
                {
                    Siswa s = (Siswa)orang;
                    Console.WriteLine("  " + orang.Nama + " adalah Siswa di kelas: " + s.Kelas);
                }
                else if (orang is Guru)
                {
                    Guru g = (Guru)orang;
                    Console.WriteLine("  " + orang.Nama + " adalah Guru mata pelajaran: " + g.MataPelajaran);
                }
            }

            Console.WriteLine();
            Console.WriteLine("================================================");
            Console.WriteLine("         PROGRAM SELESAI DIJALANKAN");
            Console.WriteLine("================================================");
            Console.WriteLine();
            Console.WriteLine("Tekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}

