# Translate App 🌍

Translate App, metin çeviri işlemlerini gerçekleştirmek üzere **.NET** platformunda geliştirilmiş, çok katmanlı bir uygulamadır. Güçlü bir arka plan API'si (Backend) ve kullanıcı dostu bir Windows Forms (Masaüstü) istemcisinden oluşur.

## 🏗️ Mimari (Architecture)

Proje istemci-sunucu (client-server) mimarisine dayanmaktadır. Windows Forms istemcisi, çeviri işlemleri için RESTful mimarideki ASP.NET Core API'si ile iletişim kurar.

```mermaid
graph TD
    Client[💻 TranslateApp.WinForms] -->|HTTP İstekleri| API[🚀 TranslateApp.API]
    API -->|Çeviri Mantığı / Dış API| Service[⚙️ TranslationService]
    Service -.-> API
    API -.->|JSON Yanıtı| Client
```

## ✨ Özellikler
- **ASP.NET Core Web API**: Uygulamanın beyni olarak çalışır ve çeviri endpoint'lerini dışarıya açar.
- **Windows Forms İstemci**: Son kullanıcıların rahatça kullanabileceği, tema (AppTheme) destekli görsel bir arayüz sunar.
- **Odak Ayrımı (Separation of Concerns)**: Arayüz ile iş mantığının API üzerinden temiz bir şekilde birbirinden ayrılması.

## 🔄 Akış Diyagramı (Workflow)

Bir çeviri isteğinin başından sonuna nasıl işlendiğini gösteren dizi diyagramı (Sequence Diagram):

```mermaid
sequenceDiagram
    actor Kullanıcı
    participant WinForms as WinForms İstemci
    participant API as Web API (TranslateController)
    participant Service as TranslationService

    Kullanıcı->>WinForms: Metin girer ve "Çevir"e tıklar
    WinForms->>API: HTTP İsteği (Metin, Kaynak Dil, Hedef Dil)
    API->>Service: Çeviri İşlemini Başlat
    Service-->>API: Çevrilmiş Metni Döndür
    API-->>WinForms: HTTP 200 OK (JSON)
    WinForms-->>Kullanıcı: Çevrilen Metni Ekranda Göster
```

## 🚀 Başlangıç

### Gereksinimler
- [.NET SDK](https://dotnet.microsoft.com/)
- Visual Studio 2022 veya Visual Studio Code

### Kurulum ve Çalıştırma

1. **Projeyi Klonlayın:**
   ```bash
   git clone https://github.com/osmantat1/translate-app.git
   ```

2. **API'yi Çalıştırın:**
   Terminalde `TranslateApp.API` klasörüne gidin ve sunucuyu başlatın:
   ```bash
   cd TranslateApp.API
   dotnet run
   ```

3. **Masaüstü İstemciyi Çalıştırın:**
   Yeni bir terminal açıp `TranslateApp.WinForms` klasörüne gidin ve uygulamayı başlatın:
   ```bash
   cd TranslateApp.WinForms
   dotnet run
   ```

## 📂 Proje Yapısı

```text
translate-app/
├── ANALİZ/                 # Proje analiz ve gereksinim dokümanları
├── TranslateApp.API/       # ASP.NET Core Web API Projesi
│   ├── Controllers/        # API Uç Noktaları (Endpoints)
│   └── Services/           # İş Mantığı (Business Logic)
└── TranslateApp.WinForms/  # Masaüstü İstemci Projesi
    ├── Services/           # API ile haberleşen Client Wrapper
    └── Theme/              # Arayüz Temalandırma Ayarları
```