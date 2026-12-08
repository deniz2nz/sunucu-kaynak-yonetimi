-- 1. TABLOLARI OLUŞTURMA VE İLİŞKİ TANIMLAMA
CREATE TABLE Sunucular (
    id INT PRIMARY KEY,
    ad VARCHAR(50) NOT NULL,
    cpu_kapasite INT NOT NULL,
    ram_kapasite INT NOT NULL
);

CREATE TABLE Gorevler (
    id INT PRIMARY KEY,
    ad VARCHAR(50) NOT NULL,
    cpu_gereksinimi INT NOT NULL,
    ram_gereksinimi INT NOT NULL,
    oncelik INT NOT NULL,
    atanan_sunucu_id INT NULL,
    CONSTRAINT fk_gorev_sunucu
        FOREIGN KEY (atanan_sunucu_id) REFERENCES Sunucular(id)
);

-- 2. ÖRNEK VERİLERİ EKLEME
INSERT INTO Sunucular (id, ad, cpu_kapasite, ram_kapasite) VALUES
(1, 'Server-A', 4, 8),
(2, 'Server-B', 8, 16),
(3, 'Server-C', 16, 32);

-- C# algoritmamızdaki atama mantığına paralel örnek atamalar:
-- Task-B (id=2, oncelik=5) -> Server-A (id=1)
-- Task-D (id=4, oncelik=4) -> Server-B (id=2)
-- Task-A (id=1, oncelik=3), Task-E (id=5, oncelik=2), Task-C (id=3, oncelik=1) -> Server-C (id=3)
-- Task-F (id=6, oncelik=5) -> Atanamadı (NULL)
INSERT INTO Gorevler (id, ad, cpu_gereksinimi, ram_gereksinimi, oncelik, atanan_sunucu_id) VALUES
(1, 'Task-A', 2, 4, 3, 3),
(2, 'Task-B', 4, 8, 5, 1),
(3, 'Task-C', 1, 2, 1, 3),
(4, 'Task-D', 8, 16, 4, 2),
(5, 'Task-E', 2, 4, 2, 3),
(6, 'Task-F', 32, 64, 5, NULL);

-- 3. ÖNCELİĞİ 3 VE ÜZERİ OLAN GÖREVLERİ LİSTELEME
SELECT id, ad, cpu_gereksinimi, ram_gereksinimi, oncelik
FROM Gorevler
WHERE oncelik >= 3
ORDER BY oncelik DESC, id ASC;

-- 4. JOIN İLE SUNUCULARI VE ATANMIŞ GÖREVLERİ LİSTELEME
-- LEFT JOIN kullanıyoruz ki görevi olmasa bile sunucular listede görünsün.
SELECT
    s.ad AS sunucu_adi,
    g.ad AS gorev_adi,
    g.oncelik,
    g.cpu_gereksinimi,
    g.ram_gereksinimi
FROM Sunucular s
LEFT JOIN Gorevler g ON s.id = g.atanan_sunucu_id
ORDER BY s.id ASC, g.oncelik DESC;

-- 5. HER SUNUCUYA ATANAN GÖREV SAYISINI HESAPLAMA
SELECT
    s.ad AS sunucu_adi,
    COUNT(g.id) AS atanan_gorev_sayisi
FROM Sunucular s
LEFT JOIN Gorevler g ON s.id = g.atanan_sunucu_id
GROUP BY s.id, s.ad
ORDER BY s.id ASC;
```[cite: 1]

---
