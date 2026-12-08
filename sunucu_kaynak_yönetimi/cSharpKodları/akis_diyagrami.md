## Akış Diyagramı

```mermaid
flowchart TD
    A([Başla]) --> B[Görevleri sırala:<br/>Öncelik azalan, Id artan]
    B --> C{Sırada görev var mı?}
    C -- Hayır --> Z([Bitir: atanamayanları döndür])
    C -- Evet --> D[Sıradaki görevi al]
    D --> E{Denenmemiş sunucu var mı?<br/>Id sırasıyla}
    E -- Hayır --> F[Görevi atanamayanlar<br/>listesine ekle]
    F --> C
    E -- Evet --> G{Kalan CPU >= görev CPU<br/>VE<br/>Kalan RAM >= görev RAM?}
    G -- Hayır --> E
    G -- Evet --> H[Görevi sunucuya ata<br/>Kalan kapasiteden düş]
    H --> C
```

Ctrl + shift + V ile tabloyu açıp kapatabilirsiniz