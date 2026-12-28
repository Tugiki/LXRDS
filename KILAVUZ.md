# LXRDS • Android prototipi

## İlk maç

ARM64 Android telefonda LXRDS.apk dosyasını aç. Oyun dikey oynanır. Giriş ekranının altındaki düğmeye bas. Oyna → Antrenman ile sunucusuz dene. Antrenman rakibi rastgele yasal bir hamle seçer. Zafer sayacını yalnızca PvP değiştirir. Story kapalıdır.

## İki telefonla oyna

1. İki telefonu ve Windows bilgisayarı aynı güvenilir özel ağa bağla. Bilgisayarda .NET 11 ASP.NET Core çalışma zamanı gerekir. Geliştirme bilgisayarında SDK kurulu.
2. PvP klasöründe Baslat.cmd çalıştır. Listeden bilgisayarın Wi-Fi adaptörünün IPv4 adresini gir. Pencere açık kalsın.
3. İki telefonda da Ayarlar ekranına pencerede yazan adresi girip kaydet. Örneğin `http://192.168.1.10:5080`. Telefonda 127.0.0.1 telefonun kendisidir.
4. Oyna → PvP ekranında aynı beş rakamı girip MATCHMAKE düğmesine basın. Açık eşleşme için ikiniz de kodu boş bırakın. Özel kod aynı kuyruktaki oyuncuları filtreler.
5. Sunucuyu Ctrl+C ile kapat. Bilgisayarın yerel ağdaki 5080 numaralı TCP portuna erişim gerekebilir. Misafir ağlarında cihazlar birbirine ulaşamayabilir.

Bu geliştirme paketi yerel test içindir. HTTP şifrelenmez. Sunucuyu internete açma. Genel yayına geçmeden önce HTTPS, hesap doğrulaması, oturum kurtarma, istek sınırları ve kalıcı veritabanı eklenmeli. Zaferler sunucu dizininde wins.json içinde tutulur. Cihazdaki profil anahtarı silinirse ilerlemeye erişim kaybolur. Profiller sunucular arasında taşınmaz.

## Oynanış

Geri sayımda hamle yapılamaz. CLASH yazısı çıkınca 0,5 saniye içinde bir yön veya yetenek düğmesine dokun. İlk geçerli dokunuş kilitlenir. Önceden basılı tutmak sayılmaz. Zamanı kaçırırsan turu boş geçersin. PvP'de hamle bu süre içinde sunucuya ulaşmalıdır. İki telefonda ve sunucuda aynı sürümü kullan.

Aynı yön çarpışır ve yalnızca geri sayım 2 saniyeden yarımşar saniye azalarak 0,5 saniyeye iner. Diğer sonuçlar süreyi sıfırlar. Tur animasyonu ayrıca 1,1 saniyedir. Yukarı hamle 2 kat vurur. Ardından 1 tur kilitlenir. İki başarılı yukarı denemesinden sonra kilit 3 tura çıkar. Aradaki yan hamleler sayacı bozmaz. İki tarafın da canı biterse beraberlik olur. 6 boş tur, maçtan çıkış veya 4 saniyeyi aşan bağlantı kaybı yenilgi sayılır.

| Sınıf | Zafer | Yetenek |
|---|---:|---|
| Warrior | 0 | Parry üst saldırıyı engeller ve kritik hasarın 1,5 katını vurur. Arka arkaya iki hatadan sonra bir tur kilitlenir. |
| Rogue | 1 | Dodge saldırıyı engeller. Başarıdan sonraki tur kritik vurabilir. Üç ardışık kullanımdan sonra iki tur bekler. |
| Knight | 2 | Shield Bash engeller ve kalkan hasarı verir. İki tur bekler. |
| Cleric | 3 | Hasar uygulanmadan önce en fazla 3 can yeniler. İki tur bekler. |

## Unity ile geliştirme

Unity Hub üzerinden LXRDS klasörünü Unity 6000.6.9f1 ile aç. Assets/LXRDS.unity sahnesini açıp Game görünümünü dikey ayarla. Hierarchy içinde Interface altındaki ekranları seç. Kapalı panelleri düzenlerken etkinleştirip diğerlerini gizleyebilirsin. Caption metinleri, Image renkleri ve RectTransform konumları değiştirilebilir. Kod nesneleri adlarıyla bulur. Adları değiştirirsen Menu.cs ve Battle.cs yollarını da güncelle. Bazı metinler oyun durumuna göre koddan gelir.

LXRDS nesnesindeki Game bileşeninde Heroes, Items, Server ve üç ses alanı bulunur. Ses klibi verilmezse Effects.cs ses üretir. Assets/Kit altında gerçek düzenlenebilir prefablar bulunur. Editor/Forge.cs ve Setup.Generate ilk kurulum içindir. Generate çalıştırmak sahneyi yeniden oluşturur ve elle yapılan düzenlemeleri silebilir.

- Yeni sınıf için Warrior.prefab kopyala. Hero içindeki Title, Portrait, Stats, Skill ve Description alanlarını değiştir. Boş portrede model görüntüsü oluşturulur. Mevcut dört yetenekten birini seç. Yeni bir yetenek için Combat.cs içinde Ability ve Strike kurallarını genişlet. Prefabı Heroes listesinin sonuna ekle.
- Yeni sınıfa bir silah ve ikinci el prefabı da kopyala. Owner değerini yeni sınıfın sıfırdan başlayan liste numarasına ayarla. Başlangıç eşyalarında Wins 0 olmalı. Owner -1 tüm sınıflar içindir. İki elle kullanılan silahlar için Support prefabı boş olabilir.
- Eşya için aynı yuvadan bir prefab kopyala. Mesh, Icon, Title ve Stats alanlarını düzenle. Items sonuna ekle. Slot sırası 0 silah, 1 ikinci el, 2 kask, 3 zırh, 4 eldiven, 5 pantolon, 6 bot. Health ve Damage sınıf değerlerine eklenir. Shield kalkan hasarıdır. Liste sırasını değiştirmek eski kayıtları etkiler.
- Sahneyi kaydet. LXRDS → Export catalog ile Server/catalog.json üret. Bu dosyayı PvP klasörüne de kopyala. Sunucuyu yeniden başlat ve istemciyi tekrar derle. Android için Build Profiles altında Development Build ile yerel HTTP testi yapılabilir.
- Sunucu kaynağı Server/Program.cs, ortak kurallar LXRDS/Assets/Scripts/Combat.cs içindedir. Tests klasöründe `dotnet run` ile kuralları doğrula. Sunucuyu yeniden derlemek için Server içinde `dotnet publish -c Release -o ../PvP` çalıştır.

Bu ilk sürümde karakterler geometrik parçalardan oluşur. Animasyonlar kodla üretilir. Bazı ekipmanlar ortak model kullanır. Eldiven yuvası kol üstü plakaları değiştirir. Sınıf ücretleri zafer eşiğidir, zafer harcanmaz.

## Vuruş geri bildirimi

LXRDS nesnesinin Game bileşeninde Combat feedback bölümünden Hurt Sound, Hurt Volume ve Blood Drops değerlerini düzenleyebilirsin. Ses alanı boşken oyun kısa bir “ugh” sesi sentezler. Blood Drops değerini 0 yapmak kan damlacıklarını kapatır. Darbe, animasyon başladıktan 0,46 saniye sonra gerçekleşir. Bu sürümle birlikte güncel PvP sunucusunu kullan.

Rakip darbe aldığında zırhı kırmızı parlar ve RAKİP etiketi kaybettiği canı gösterir. Sen darbe aldığında SEN etiketi görünür, ekranın kenarları kızarır ve kamera kısa süre sarsılır. İki savaşçı aynı anda hasar alırsa iki işaret de görünür. Hasarsız çarpışmada ekran kızarmaz.

Kılıçlar aynı yönde çarpıştığında iki tarafın kılıcı da geriye seker. Temastan sonraki 0,16 saniye boyunca hareket ve kıvılcımlar normal hızın %55’inde oynar. Sonraki 0,10 saniyede hız kademeli olarak normale döner. Bu efekt hamle süresini ve sunucu saatini etkilemez.

Saldırıda ve kalkan darbesinde kamera ellerle birlikte ileri gider, temas anında en ileri konuma ulaşır ve tur bitmeden başlangıç konumuna döner. Game bileşenindeki Attack Step alanının varsayılan değeri 0,46 Unity birimidir. Bu hareket hasar veya menzil hesabını değiştirmez.

Game bileşeninde Red Screen ile kızarma yoğunluğunu, Shake ile sarsıntıyı, Trail Strength ile kılıç izini ayarlayabilirsin. Zırh parlaması sabit kırmızı kullanır. Yeni modeller Assets/Foundry klasöründe, sınıf ve ekipman prefabları Assets/Kit klasöründedir.

## Can barları ve geri sayım

Hierarchy içinde LXRDS nesnesini seç. Game bileşenindeki Hud grubundan oyuncu ve rakip renklerini, sayaç renklerini, metinleri, büyüme miktarını (Punch) ve ses düzeyini (Tick Volume) değiştirebilirsin. Tick, Final Tick ve Release alanlarına ayrı ses klipleri atanabilir. Ses düzeyini 0 yapmak yalnızca geri sayım seslerini kapatır.

Barlar darbe anında güncellenir. Beyaz iz kaybedilen canı, işaretli sayı net can değişimini gösterir. Can %25 veya altına inince sayı nabız gibi atar. Halka önce geri sayımı, ardından yeşil renkte yarım saniyelik CLASH süresini gösterir.
