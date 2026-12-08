using System;
using System.Collections.Generic;
using System.Linq;

class Sunucu
{
    public string Ad { get; set; }
    public int ToplamCpu { get; set; }
    public int ToplamRam { get; set; }
    public int KalanCpu { get; set; }
    public int KalanRam { get; set; }
    public List<Gorev> AtananGorevler { get; set; } = new List<Gorev>();
}

class Gorev
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public int Cpu { get; set; }
    public int Ram { get; set; }
    public int Oncelik { get; set; }
    public string AtanamamaNedeni { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            List<Sunucu> sunucular = SunuculariOlustur();
            List<Gorev> gorevler = GorevleriOlustur();
            List<Gorev> atanamayanlar = new List<Gorev>();

            // 1. Önce Oncelik büyükten küçüğe (5 -> 1)
            // 2. Oncelik eşitse Id küçükten büyüğe
            var siraliGorevler = gorevler
                .OrderByDescending(g => g.Oncelik)
                .ThenBy(g => g.Id)
                .ToList();

            foreach (var gorev in siraliGorevler)
            {
                if (gorev.Cpu <= 0 || gorev.Ram <= 0)
                {
                    gorev.AtanamamaNedeni = "Geçersiz kaynak değeri (CPU veya RAM 0 ya da negatif).";
                    atanamayanlar.Add(gorev);
                    continue;
                }

                bool atandiMi = false;

                foreach (var sunucu in sunucular)
                {
                    if (sunucu.KalanCpu >= gorev.Cpu && sunucu.KalanRam >= gorev.Ram)
                    {
                        sunucu.AtananGorevler.Add(gorev);
                        sunucu.KalanCpu -= gorev.Cpu;
                        sunucu.KalanRam -= gorev.Ram;
                        atandiMi = true;
                        break;
                    }
                }

                if (!atandiMi)
                {
                    gorev.AtanamamaNedeni = AtanamamaNedeniniBelirle(gorev, sunucular);
                    atanamayanlar.Add(gorev);
                }
            }

            SonuclariYazdir(sunucular, atanamayanlar);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }

    static string AtanamamaNedeniniBelirle(Gorev gorev, List<Sunucu> sunucular)
    {
        int enYuksekCpu = sunucular.Max(s => s.ToplamCpu);
        int enYuksekRam = sunucular.Max(s => s.ToplamRam);

        if (gorev.Cpu > enYuksekCpu || gorev.Ram > enYuksekRam)
        {
            return $"İstenen kaynak (CPU: {gorev.Cpu}, RAM: {gorev.Ram} GB), sistemdeki en yüksek sunucu kapasitesini (Maks CPU: {enYuksekCpu}, Maks RAM: {enYuksekRam} GB) aşıyor.";
        }

        return "Daha yüksek öncelikli görevler atandığı için hiçbir sunucuda yeterli kalan CPU/RAM kalmadı.";
    }

    static List<Sunucu> SunuculariOlustur()
    {
        return new List<Sunucu>
        {
            new Sunucu { Ad = "Server-A", ToplamCpu = 4, ToplamRam = 8, KalanCpu = 4, KalanRam = 8 },
            new Sunucu { Ad = "Server-B", ToplamCpu = 8, ToplamRam = 16, KalanCpu = 8, KalanRam = 16 },
            new Sunucu { Ad = "Server-C", ToplamCpu = 16, ToplamRam = 32, KalanCpu = 16, KalanRam = 32 }
        };
    }

    static List<Gorev> GorevleriOlustur()
    {
        return new List<Gorev>
        {
            new Gorev { Id = 1, Ad = "Task-A", Cpu = 2, Ram = 4, Oncelik = 3 },
            new Gorev { Id = 2, Ad = "Task-B", Cpu = 4, Ram = 8, Oncelik = 5 },
            new Gorev { Id = 3, Ad = "Task-C", Cpu = 1, Ram = 2, Oncelik = 1 },
            new Gorev { Id = 4, Ad = "Task-D", Cpu = 8, Ram = 16, Oncelik = 4 },
            new Gorev { Id = 5, Ad = "Task-E", Cpu = 2, Ram = 4, Oncelik = 2 },
            new Gorev { Id = 6, Ad = "Task-F", Cpu = 32, Ram = 64, Oncelik = 5 }
        };
    }

    static void SonuclariYazdir(List<Sunucu> sunucular, List<Gorev> atanamayanlar)
    {
        Console.WriteLine("=== SUNUCU ATAMALARI VE KALAN KAPASİTELER ===");
        foreach (var sunucu in sunucular)
        {
            Console.WriteLine($"\n{sunucu.Ad} -> Kalan CPU: {sunucu.KalanCpu}/{sunucu.ToplamCpu}, Kalan RAM: {sunucu.KalanRam}/{sunucu.ToplamRam} GB");
            if (sunucu.AtananGorevler.Count == 0)
            {
                Console.WriteLine("  Atanan görev yok.");
            }
            else
            {
                foreach (var g in sunucu.AtananGorevler)
                {
                    Console.WriteLine($"  - [Id:{g.Id}] {g.Ad} (CPU: {g.Cpu}, RAM: {g.Ram} GB, Öncelik: {g.Oncelik})");
                }
            }
        }

        Console.WriteLine("\n=== ATANAMAYAN GÖREVLER ===");
        if (atanamayanlar.Count == 0)
        {
            Console.WriteLine("  Tüm görevler atandı.");
        }
        else
        {
            foreach (var g in atanamayanlar)
            {
                Console.WriteLine($"  - [Id:{g.Id}] {g.Ad} (CPU: {g.Cpu}, RAM: {g.Ram} GB, Öncelik: {g.Oncelik})");
                Console.WriteLine($"    Neden: {g.AtanamamaNedeni}");
            }
        }
    }
}