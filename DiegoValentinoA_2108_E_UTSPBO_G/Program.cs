using System;
using System.Collections.Generic;

abstract class PesananLaundry
{
    private string namaPelanggan;
    private string idNota;
    private string jenisPakaian;

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string IdNota
    {
        get { return idNota; }
        set { idNota = value; }
    }

    public string JenisPakaian
    {
        get { return jenisPakaian; }
        set { jenisPakaian = value; }
    }

    public abstract double HitungTotalNota();

    public void TampilInfo()
    {
        Console.WriteLine($"Pelanggan: {NamaPelanggan} | Nota: {IdNota} | Pakaian: {JenisPakaian}");
        Console.WriteLine($"Total Nota: Rp {HitungTotalNota()}");
    }
}

class LaundryKiloan : PesananLaundry
{
    public double beratKg;
    public double tarifPerKg;

    public override double HitungTotalNota()
    {
        return beratKg * tarifPerKg;
    }
}

class LaundryExpress : PesananLaundry
{
    public double beratKg;
    public double tarifPerKg;
    public double biayaSurcharge;

    public override double HitungTotalNota()
    {
        return (beratKg * tarifPerKg) + biayaSurcharge;
    }
}

class RiwayatLaundry
{
    public string jenisPaket;
    public double beratKg;
    public string tanggalMasuk;

    public RiwayatLaundry(string jenisPaket, double beratKg, string tanggalMasuk)
    {
        this.jenisPaket = jenisPaket;
        this.beratKg = beratKg;
        this.tanggalMasuk = tanggalMasuk;
    }

    public void CetakRiwayat(int nomor)
    {
        Console.WriteLine($"{nomor}. {jenisPaket} | {beratKg} kg | {tanggalMasuk}");
    }
}

class Program
{
    static void Main()
    {
        LaundryExpress pesanan = new LaundryExpress();

        pesanan.NamaPelanggan = "Tari";
        pesanan.IdNota = "L007";
        pesanan.JenisPakaian = "Selimut";
        pesanan.beratKg = 3.5;
        pesanan.tarifPerKg = 7000;
        pesanan.biayaSurcharge = 15000;

        RiwayatLaundry riwayat = new RiwayatLaundry("Express", 3.5, "16-10-2025");

        pesanan.TampilInfo();
        riwayat.CetakRiwayat(1);

        Console.ReadLine();
    }
}