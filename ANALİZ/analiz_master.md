# Proje Analiz Master Belgesi

---

## ROUND 1 — Keşif Soruları

1. Bu proje ne tür bir uygulama olacak? (web uygulaması, masaüstü, mobil, CLI, API vb.)
cevap:Hem masaüstü hem de bir web tabanlı proje olacak
2. Uygulamanın temel amacı nedir? Kısaca bir cümleyle açıklar mısın?
cevap:Translate uygulaması yapacağız çoklu dil desteği sağlayarak verdiğimiz cümleyi istediğimiz dildde yazarak istediğimiz dile çevirmesini sağlamak
örnek uygulama: Google translate

3. Hedef kullanıcı kitlesi kimler? (bireysel kullanıcılar, şirket içi ekip, geliştiriciler vb.)
cevap:Bu bir okul projesi kitle yok

4. Hangi programlama dili veya teknoloji yığınını kullanmayı düşünüyorsun?
cevap: frontend bilmiyorum nextjs olabilir backend c# olacak

5. Projenin teslim süresi veya öncelik seviyesi hakkında bir beklentin var mı?
cevap: 2 saat


---

## ROUND 2 — Teknik Derinleşme Soruları

6. Çeviri işlemi için bir API kullanacak mısın? (Google Translate API, DeepL, Microsoft Translator vb.) Yoksa kendi çeviri mantığını mı yazacaksın?
Google translate olması gerek ama ücret ödemek istemiyorum.
7. Masaüstü uygulama için hangi teknolojiyi düşünüyorsun? (WPF, WinForms, Electron, ya da Next.js'in masaüstüne sarmalanmış hali gibi bir çözüm mü?)
windows form olacak
8. Kaç dil desteği olacak? Belirli diller mi zorunlu (örn. Türkçe, İngilizce, Almanca) yoksa dinamik bir liste mi?
Türkçe ingilzce almanca fransızca ispanyolca yeterli
9. Kullanıcı giriş/kayıt sistemi (authentication) olmasını istiyor musun? Yoksa direkt çeviri ekranı mı açılsın?
girişe gerek yok açılsın direkt
10. 2 saatlik süreye bakınca hangi özellik kesinlikle olmalı, hangisi olsa iyi olur? (öncelik sıralaması)
hepsini yapacaz.

---

## ROUND 3 — Mimari ve API Soruları

11. Ücretsiz çeviri alternatifi olarak MyMemory API (ücretsiz, kayıt gerektirmez) veya LibreTranslate (açık kaynak, kendi sunucuna kurulabilir) gibi seçenekleri düşünür müsün? Google Translate'in resmi ücretsiz katmanı yok, bu yüzden alternatif gerekli.
google translate den sen bağla
12. WinForms uygulaması ve Next.js web uygulaması aynı C# backend API'yi mi kullanacak? Yani ortak bir ASP.NET Web API mi olacak?
aynısını kullanması yeterli çok uğraşmak istemiyorum
13. Çeviri geçmişi tutulacak mı? (kullanıcı önceki çevirilerine bakabilsin) Varsa bir veritabanı gerekir — SQLite yeter mi?
hayır logları tutmayacaz geçmiş olmaycak
14. WinForms arayüzünde nasıl bir tasarım istiyorsun? (Sol taraf kaynak metin, sağ taraf çeviri, ortada dil seçimi — Google Translate benzeri mi?)
evet google çeviri benzeri olsun ancak daha modern olmalı. yapı itibariyle benzer olsa da.
15. Web uygulaması sadece local'de mi çalışacak yoksa bir yere deploy edilecek mi? (Vercel, Azure, localhost vb.)
localde çalısacak.

---

## ROUND 4 — Teknik Detay Soruları

16. C# backend için hangi .NET sürümünü kullanacaksın? (.NET 8 veya .NET 9 önerilir — yoksa seçim sana bırakayım mı?)
seçimi sana bırakıyrum hata vermemesi yeterli ve pc de olan sürüm neyse o olsun
17. Next.js için TypeScript mi JavaScript mi tercih edersin?
typescript
18. WinForms arayüzünde renk teması/stili hakkında bir fikrin var mı? (koyu tema / açık tema / mavi tonları vb.) "Modern" derken aklında belirli bir görsel var mı?
tema renkleri seçilebilsin custom olsun iki seçenek koyalım.
19. ASP.NET Web API ile WinForms arasındaki iletişimde HttpClient mi kullanacaksın yoksa başka bir yöntem (gRPC, SignalR vb.) düşünüyor musun?
httpclient
20. Proje klasör yapısı nasıl olsun? (tek bir Solution içinde hem WinForms hem API hem de Next.js mı, yoksa ayrı ayrı mı?)ayrı ayrı 


ben vaz geçtim sadece windows form projesi olsun webde çalısmasını istemiyorum

Önemliii

---

## ROUND 5 — Son Detaylar (WinForms Odaklı)

21. Arayüzde hangi butonlar/aksiyonlar olsun? (Çevir butonu zorunlu — peki "Dilleri Değiştir" (swap), "Kopyala", "Temizle" gibi butonlar da olsun mu?)
22. Çeviri API'si hata verirse (internet yok, limit doldu vb.) kullanıcıya nasıl bir mesaj gösterilsin? (MessageBox, form içi uyarı etiketi vb.)
23. İki tema seçeneği için renk paleti fikrin var mı? (örn. "Açık tema: beyaz/mavi" ve "Koyu tema: koyu gri/mor" gibi — yoksa ben mi seçeyim?)
24. Metin kutularında karakter sınırı olsun mu? (örn. max 500 karakter) Yoksa sınırsız mı?
25. Ek bir özellik ister misin? (örn. her zaman üstte kal "Always on Top", klavye kısayolu Ctrl+Enter ile çevir, uygulama simge tepsisine küçülsün vb.)

---
