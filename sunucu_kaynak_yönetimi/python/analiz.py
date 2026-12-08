import csv


def csv_verisi_oku(dosya_yolu):
    kayitlar = []

    with open(dosya_yolu, mode="r", encoding="utf-8") as dosya:
        okuyucu = csv.DictReader(dosya)

        for satir in okuyucu:
            sunucu = satir["Sunucu"].strip()
            cpu = float(satir["CPU_Kullanim"])
            ram = float(satir["RAM_Kullanim"])

            kayitlar.append({
                "sunucu": sunucu,
                "cpu": cpu,
                "ram": ram
            })

    return kayitlar


def ortalama_kullanimlari_hesapla(kayitlar):
    sunucu_verileri = {}

    for kayit in kayitlar:
        ad = kayit["sunucu"]
        if ad not in sunucu_verileri:
            sunucu_verileri[ad] = {"cpu_toplam": 0.0, "ram_toplam": 0.0, "adet": 0}

        sunucu_verileri[ad]["cpu_toplam"] += kayit["cpu"]
        sunucu_verileri[ad]["ram_toplam"] += kayit["ram"]
        sunucu_verileri[ad]["adet"] += 1

    ortalamalar = {}
    for ad, veri in sunucu_verileri.items():
        adet = veri["adet"]
        ortalamalar[ad] = {
            "ortalama_cpu": veri["cpu_toplam"] / adet,
            "ortalama_ram": veri["ram_toplam"] / adet
        }

    return ortalamalar


def yuksek_kullanimlari_bul(kayitlar, esik=85.0):
    yuksek_kayitlar = []

    for kayit in kayitlar:
        if kayit["cpu"] >= esik or kayit["ram"] >= esik:
            yuksek_kayitlar.append(kayit)

    return yuksek_kayitlar


def main():
    dosya_yolu = "kullanim.csv"

    try:
        kayitlar = csv_verisi_oku(dosya_yolu)

        if not kayitlar:
            print("CSV dosyasında işlenecek kayıt bulunamadı.")
            return

        ortalamalar = ortalama_kullanimlari_hesapla(kayitlar)
        yuksek_kayitlar = yuksek_kullanimlari_bul(kayitlar, esik=85.0)

        print("=== SUNUCU BAZLI ORTALAMA KULLANIMLAR ===")
        for sunucu, degerler in ortalamalar.items():
            print(
                f"{sunucu} -> Ortalama CPU: %{degerler['ortalama_cpu']:.2f}, "
                f"Ortalama RAM: %{degerler['ortalama_ram']:.2f}"
            )

        print("\n=== %85 VE ÜZERİ CPU VEYA RAM KULLANIMI OLAN KAYITLAR ===")
        if not yuksek_kayitlar:
            print("Eşiği aşan kayıt yok.")
        else:
            for kayit in yuksek_kayitlar:
                print(
                    f"{kayit['sunucu']} -> CPU: %{kayit['cpu']:.0f}, "
                    f"RAM: %{kayit['ram']:.0f}"
                )

    except FileNotFoundError:
        print(f"Hata: '{dosya_yolu}' dosyası bulunamadı. Dosya yolunu kontrol edin.")
    except ValueError:
        print("Hata: CSV dosyasındaki CPU veya RAM değerleri sayıya çevrilemedi.")
    except Exception as hata:
        print(f"Beklenmeyen bir hata oluştu: {hata}")


if __name__ == "__main__":
    main()