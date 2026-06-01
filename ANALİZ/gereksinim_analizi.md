# Gereksinim Analizi — Translate Uygulaması

**Tarih:** 2026-06-01  
**Proje Türü:** Okul Projesi  
**Durum:** Analiz Tamamlandı

---

## 1. Proje Özeti

Google Translate benzeri, modern arayüzlü bir **Windows Forms masaüstü çeviri uygulaması**. Kullanıcı metin girer, kaynak ve hedef dili seçer; C# backend üzerinden ücretsiz çeviri API'sine istek atılır ve sonuç anlık olarak gösterilir.

---

## 2. Kapsam

### Dahil
- WinForms masaüstü uygulaması (C#)
- ASP.NET Web API backend (C#) — WinForms ile HttpClient üzerinden haberleşir
- Ücretsiz çeviri API entegrasyonu (Google Translate'in ücretsiz gayri resmi endpoint'i)
- 5 dil desteği
- 2 seçilebilir renk teması

### Hariç
- Web uygulaması (kapsam dışı bırakıldı)
- Kullanıcı giriş/kayıt sistemi
- Çeviri geçmişi / veritabanı
- Bulut deployment

---

## 3. Fonksiyonel Gereksinimler

| ID | Gereksinim | Öncelik |
|----|-----------|---------|
| F1 | Kullanıcı kaynak metin girebilmeli | Zorunlu |
| F2 | Kaynak dil ve hedef dil seçilebilmeli (dropdown) | Zorunlu |
| F3 | "Çevir" butonuna basınca çeviri yapılmalı | Zorunlu |
| F4 | Çeviri sonucu metin kutusunda görüntülenmeli | Zorunlu |
| F5 | Desteklenen 5 dil: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca | Zorunlu |
| F6 | Açık / Koyu tema seçimi (uygulama içinden) | Zorunlu |
| F7 | API hatası durumunda kullanıcıya bildirim gösterilmeli | Zorunlu |

---

## 4. Teknik Gereksinimler

### 4.1 Backend — ASP.NET Web API
- **Platform:** .NET 8 (kurulu sürüme göre ayarlanacak)
- **Endpoint:** `POST /api/translate`
  - Request: `{ text, sourceLang, targetLang }`
  - Response: `{ translatedText }`
- **Çeviri API:** Google Translate gayri resmi endpoint  
  `https://translate.googleapis.com/translate_a/single?client=gtx&...`  
  *(API anahtarı gerektirmez, okul projesi için yeterlidir)*
- Harici HTTP isteği için `HttpClient` kullanılacak

### 4.2 Frontend — Windows Forms
- **Platform:** .NET 8 / Windows Forms
- **İletişim:** `HttpClient` ile ASP.NET API'ye istek
- **UI Bileşenleri:**
  - Kaynak metin kutusu (sol, büyük)
  - Hedef metin kutusu (sağ, büyük, readonly)
  - Kaynak dil dropdown (sol üst)
  - Hedef dil dropdown (sağ üst)
  - Çevir butonu
  - Tema değiştirme butonu/toggle
- **Tasarım:** Google Translate düzeni, modern görünüm

### 4.3 Proje Yapısı
```
translate-app/
├── TranslateApp.API/        ← ASP.NET Web API projesi
│   └── Controllers/
│       └── TranslateController.cs
├── TranslateApp.WinForms/   ← Windows Forms projesi
│   └── Forms/
│       └── MainForm.cs
```

---

## 5. Desteklenen Diller

| Kod | Dil |
|-----|-----|
| `tr` | Türkçe |
| `en` | İngilizce |
| `de` | Almanca |
| `fr` | Fransızca |
| `es` | İspanyolca |

---

## 6. UI / UX Gereksinimleri

- Google Translate'e benzer iki panelli düzen
- Görsel olarak modern: köşe yuvarlaklığı, gölge efektleri, temiz font
- **Tema Seçenekleri:**
  - Açık Tema: beyaz / açık gri arka plan, koyu metin, mavi vurgu rengi
  - Koyu Tema: koyu gri (#1E1E2E) arka plan, açık metin, mor/indigo vurgu rengi
- Tema seçimi kalıcı olabilir (uygulama kapanıp açılınca hatırlasın — opsiyonel)

---

## 7. Hata Yönetimi

| Durum | Davranış |
|-------|----------|
| İnternet yok / API ulaşılamıyor | Form içinde kırmızı uyarı etiketi göster |
| Boş metin ile çeviri | "Lütfen metin girin" uyarısı |
| API rate limit / beklenmedik yanıt | "Çeviri yapılamadı, lütfen tekrar deneyin" mesajı |

---

## 8. Kısıtlar ve Riskler

| Risk | Açıklama | Önlem |
|------|----------|-------|
| Gayri resmi API | Google resmi olarak desteklemez, değişebilir | Proje okul amaçlı, kabul edilebilir risk |
| 2 saatlik süre | Sıkışık takvim | Önce API + temel çeviri, sonra tema |
| Rate limit | Yoğun kullanımda Google engelleyebilir | Test için yeterli, üretim değil |

---

## 9. Geliştirme Öncelik Sırası

1. ASP.NET Web API kurulumu + `/api/translate` endpoint
2. Google Translate ücretsiz endpoint entegrasyonu
3. WinForms ana form (düzen + dil dropdownları + çevir butonu)
4. WinForms ↔ API HttpClient bağlantısı
5. Hata yönetimi UI
6. Açık / Koyu tema sistemi

---

*Bu belge, 25 soruluk analiz sürecinin çıktısıdır. Kaynak: `analiz_master.md`*
