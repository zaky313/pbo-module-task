using System;
using System.Collections.Generic;

namespace TugasPBO
{
    public class Orang
    {
        public string Nama { get; set; }
        public int Umur { get; set; }

        public Orang(string nama, int umur)
        {
            this.Nama = nama;
            this.Umur = umur;
        }

        public virtual void Aktivitas()
        {
            Console.WriteLine("Orang sedang melakukan sesuatu");
        }

        public void InfoOrang()
        {
            Console.WriteLine($"{Nama} berumur {Umur} tahun");
        }
    }

    public class Pasien : Orang
    {
        public string Keluhan { get; set; }
        public Pasien(string nama, int umur, string keluhan) : base(nama, umur) { this.Keluhan = keluhan; }

        public void CekKeluhan() => Console.WriteLine($"Keluhan: {Keluhan}"); 

        public override void Aktivitas() => Console.WriteLine("Pasien sedang menunggu pemeriksaan");
    }

    public class TenagaMedis : Orang
    {
        public string Spesialisasi { get; set; }
        public TenagaMedis(string nama, int umur, string spesialisasi) : base(nama, umur) { this.Spesialisasi = spesialisasi; }

        public void CekSpesialis() => Console.WriteLine($"Spesialisasi: {Spesialisasi}"); 

        public override void Aktivitas() => Console.WriteLine($"{Nama} sedang bersiap di rumah sakit.");
    }

    public class Dokter : TenagaMedis
    {
        public Dokter(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }
        public override void Aktivitas() => Console.WriteLine("Dokter sedang mendiagnosa pasien");
        public void Diagnosa() => Console.WriteLine($"Dokter {Nama} sedang mendiagnosa penyakit");
    }

    public class Perawat : TenagaMedis
    {
        public Perawat(string nama, int umur, string spesialisasi) : base(nama, umur, spesialisasi) { }
        public override void Aktivitas() => Console.WriteLine("Perawat sedang merawat pasien");
        public void CekPasien() => Console.WriteLine($"Perawat {Nama} mengecek kondisi pasien"); 
    }

    public class PasienAnak : Pasien
    {
        public PasienAnak(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }
        public override void Aktivitas() => Console.WriteLine("Pasien anak sedang bermain di ruang tunggu");
        public void Menangis() => Console.WriteLine($"{Nama} (anak) menangis karena sakit"); 
    }

    public class PasienDewasa : Pasien
    {
        public PasienDewasa(string nama, int umur, string keluhan) : base(nama, umur, keluhan) { }
        public override void Aktivitas() => Console.WriteLine("Pasien dewasa sedang beristirahat");
        public void Konsultasi() => Console.WriteLine($"{Nama} konsultasi dengan dokter"); 
    }

    public class RumahSakit
    {
        public List<Orang> DaftarOrang = new List<Orang>();

        public void TambahOrang(Orang o)
        {
            DaftarOrang.Add(o);
            Console.WriteLine($"{o.Nama} berhasil ditambahkan ke sistem.");
        }

        public void TampilkanDaftar()
        {
            Console.WriteLine("\n=== DAFTAR ORANG DI RUMAH SAKIT ===");
            foreach (var o in DaftarOrang)
            {
                o.InfoOrang();
                o.Aktivitas(); 
                Console.WriteLine("----------------------------------");
            }
        }
    }

    public class Program
    {
        static void Main()
        {
            RumahSakit rs = new RumahSakit();

            Dokter drRusdi = new Dokter("Dr. Rusdi", 43, "Spesialis Anak");
            Perawat fulanah = new Perawat("Fulanah", 31, "Perawat Umum");
            PasienAnak bagus = new PasienAnak("Bagus", 6, "Maag");
            PasienDewasa faiz = new PasienDewasa("Mas Faiz", 27, "Insomnia");

            rs.TambahOrang(drRusdi);
            rs.TambahOrang(fulanah);
            rs.TambahOrang(bagus);
            rs.TambahOrang(faiz);

            rs.TampilkanDaftar();


            Console.WriteLine("\n=== DEMONSTRASI METHOD KHUSUS ===");
            drRusdi.Diagnosa();
            fulanah.CekPasien();
            bagus.Menangis();
            faiz.Konsultasi();

            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}