<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KvkkAydinlatma.aspx.cs" Inherits="BakimYonetimSistemi.KvkkAydinlatma" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#0f172a" />
    <title>KVKK Aydınlatma Metni ve Çerez Politikası | Bakım Onarım</title>
    <link rel="icon" href="~/favicon.ico" runat="server" />
    <link rel="stylesheet" href="~/Content/bootstrap.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/bakim.css?v=1" runat="server" />
</head>
<body>
    <header class="ust-bar">
        <a class="d-flex align-items-center gap-2 text-decoration-none text-dark" href="<%= ResolveUrl("~/") %>">
            <span class="marka-logo" style="width:36px;height:36px;font-size:15px"><i class="fa-solid fa-screwdriver-wrench"></i></span>
            <strong>BAKIM ONARIM</strong>
        </a>
        <span class="flex-grow-1"></span>
        <a class="btn btn-sm btn-outline-secondary" href="<%= ResolveUrl("~/") %>"><i class="fa-solid fa-arrow-left me-1"></i>Sisteme Dön</a>
    </header>

    <main class="icerik">
        <article class="kart kart-govde metin-sayfasi">
            <h1 class="h4 fw-bold">Kişisel Verilerin Korunması Aydınlatma Metni</h1>
            <p class="text-muted small">Sürüm <%= BakimYonetimSistemi.Altyapi.Kvkk.MetinSurumu %> &middot; Son güncelleme: <%= SonGuncelleme %></p>

            <p>
                Bu aydınlatma metni, 6698 sayılı Kişisel Verilerin Korunması Kanunu'nun ("KVKK") 10. maddesi ve
                Aydınlatma Yükümlülüğünün Yerine Getirilmesinde Uyulacak Usul ve Esaslar Hakkında Tebliğ uyarınca,
                Bakım Onarım Yönetim Sistemi'ni ("Sistem") kullanan çalışanlar, bakım onarım personeli ve dış danışmanlar
                için hazırlanmıştır.
            </p>

            <h2>1. Veri Sorumlusu</h2>
            <p>
                Kişisel verileriniz, veri sorumlusu sıfatıyla <strong><%: VeriSorumlusu %></strong> tarafından
                aşağıda açıklanan kapsamda işlenmektedir.
                <%= string.IsNullOrEmpty(Adres) ? "" : "Adres: " + Server.HtmlEncode(Adres) + "." %>
            </p>

            <h2>2. İşlenen Kişisel Veriler</h2>
            <ul>
                <li><strong>Kimlik:</strong> Ad, soyad.</li>
                <li><strong>İletişim:</strong> Kurumsal e-posta adresi, telefon numarası (isteğe bağlı).</li>
                <li><strong>Mesleki bilgi:</strong> Birim, görev/rol; dış danışmanlar için firma adı ve uzmanlık alanı.</li>
                <li><strong>İşlem güvenliği:</strong> Kullanıcı adı, şifrenin geri döndürülemez özeti (şifrenin kendisi saklanmaz),
                    IP adresi, giriş-çıkış zamanları, başarısız giriş denemeleri ve sistemde yapılan işlemlerin kayıtları.</li>
                <li><strong>Talep / işlem:</strong> Oluşturulan arıza kayıtları, açıklamalar, notlar ve yazışmalar.</li>
                <li><strong>Görsel kayıt:</strong> Arıza kayıtlarına isteğe bağlı eklenen ekipman fotoğrafları.
                    Fotoğraflardaki konum ve cihaz bilgileri (EXIF) yükleme sırasında otomatik olarak silinir.</li>
            </ul>
            <p>
                Sistemde <strong>özel nitelikli kişisel veri</strong> (sağlık, biyometrik veri vb.) ve T.C. kimlik numarası
                işlenmez. Lütfen yüklediğiniz fotoğraflarda kişilerin yüzlerinin veya kimlik bilgilerinin yer almamasına dikkat ediniz.
            </p>

            <h2>3. Kişisel Verilerin İşlenme Amaçları</h2>
            <ul>
                <li>Arıza bildirimlerinin alınması, ilgili personele atanması, takibi ve çözülmesi,</li>
                <li>İç kaynaklarla çözülemeyen arızalar için dış danışman desteğinin sağlanması,</li>
                <li>Kullanıcı hesaplarının ve yetkilerinin yönetilmesi,</li>
                <li>Bilgi güvenliğinin sağlanması, yetkisiz erişimlerin önlenmesi ve tespit edilmesi,</li>
                <li>İş sağlığı ve güvenliği ile ekipman bakım süreçlerine ilişkin kayıtların tutulması,</li>
                <li>İlgili kişilere sistem içi bildirimlerin yapılması,</li>
                <li>Yetkili kurum ve kuruluşlara mevzuattan kaynaklanan bilgi verilmesi.</li>
            </ul>

            <h2>4. Hukuki Sebepler</h2>
            <p>Kişisel verileriniz KVKK'nın 5. maddesinin 2. fıkrasında yer alan aşağıdaki hukuki sebeplere dayanılarak işlenir:</p>
            <ul>
                <li>(c) Bir sözleşmenin kurulması veya ifasıyla doğrudan ilgili olması (iş sözleşmesi ve hizmet sözleşmeleri),</li>
                <li>(ç) Veri sorumlusunun hukuki yükümlülüğünü yerine getirebilmesi (ör. 6331 sayılı İş Sağlığı ve Güvenliği Kanunu),</li>
                <li>(f) İlgili kişinin temel hak ve özgürlüklerine zarar vermemek kaydıyla veri sorumlusunun meşru menfaati
                    (bilgi güvenliği, işlem kayıtları, ekipman sürekliliği).</li>
            </ul>
            <p>Bu hukuki sebepler mevcut olduğundan Sistem kapsamındaki işlemler için ayrıca açık rızanız alınmamaktadır.</p>

            <h2>5. Kişisel Verilerin Aktarılması</h2>
            <ul>
                <li><strong>Dış danışmanlar:</strong> Kurum içinde çözülemeyen arızalar için yalnızca ilgili arıza kaydındaki bilgiler,
                    sözleşmeli dış danışman firmayla KVKK'nın 8. maddesi kapsamında ve amaçla sınırlı olarak paylaşılır.</li>
                <li><strong>Altyapı:</strong> Sistem, kurumun kendi yerel sunucusunda çalışır; verileriniz üçüncü taraf
                    bulut veya barındırma hizmetlerine aktarılmaz.</li>
                <li><strong>Yetkili kurumlar:</strong> Yasal talep olması halinde yetkili kamu kurum ve kuruluşlarına.</li>
                <li><strong>Yurt dışı:</strong> Kişisel verileriniz yurt dışına aktarılmaz. Bu durumun değişmesi halinde
                    KVKK'nın 7499 sayılı Kanun ile değişik 9. maddesindeki şartlara uyulur ve bu metin güncellenir.</li>
            </ul>

            <h2>6. Toplama Yöntemi</h2>
            <p>
                Kişisel verileriniz; hesabınızın oluşturulması sırasında Bakım Onarım Şefi tarafından, Sistem'i kullanırken
                doldurduğunuz formlar aracılığıyla sizin tarafınızdan ve güvenlik kayıtları için otomatik yollarla elektronik ortamda toplanır.
            </p>

            <h2>7. Saklama Süresi ve İmha</h2>
            <ul>
                <li>Kullanıcı hesap bilgileri, görev süresince saklanır. Görev sona erdiğinde hesap pasife alınır ve
                    talep halinde veya saklama süresi dolduğunda kişisel veriler <strong>anonim hale getirilir</strong>.</li>
                <li>Arıza kayıtları, ekipman geçmişinin izlenebilmesi için kayıt tarihinden itibaren 10 yıl saklanır.</li>
                <li>Giriş ve işlem kayıtları 2 yıl süreyle saklanır.</li>
                <li>Süresi dolan veriler, Kişisel Verilerin Silinmesi, Yok Edilmesi veya Anonim Hale Getirilmesi Hakkında
                    Yönetmelik'e uygun olarak periyodik imha süreçleriyle silinir veya anonimleştirilir.</li>
            </ul>

            <h2>8. Veri Güvenliği Tedbirleri</h2>
            <ul>
                <li>Şifreler PBKDF2-SHA256 algoritmasıyla geri döndürülemez şekilde saklanır; sistem yöneticileri dahil hiç kimse şifrenizi göremez.</li>
                <li>Erişim, rol bazlı yetkilendirme ile sınırlandırılır; her kullanıcı yalnızca görevi için gereken ekranları ve kayıtları görür.</li>
                <li>Art arda hatalı giriş denemelerinde hesap geçici olarak kilitlenir; tüm kritik işlemler kayıt altına alınır.</li>
                <li>Fotoğraflar doğrudan erişime kapalı bir alanda saklanır ve yalnızca yetkili kullanıcılara gösterilir.</li>
                <li>Sistem yalnızca kurum içi ağdan erişilebilir şekilde çalıştırılır.</li>
            </ul>

            <h2>9. KVKK Kapsamındaki Haklarınız (Madde 11)</h2>
            <p>Veri sorumlusuna başvurarak;</p>
            <ol type="a">
                <li>Kişisel verilerinizin işlenip işlenmediğini öğrenme,</li>
                <li>İşlenmişse buna ilişkin bilgi talep etme,</li>
                <li>İşlenme amacını ve amacına uygun kullanılıp kullanılmadığını öğrenme,</li>
                <li>Yurt içinde veya yurt dışında aktarıldığı üçüncü kişileri bilme,</li>
                <li>Eksik veya yanlış işlenmişse düzeltilmesini isteme,</li>
                <li>KVKK'nın 7. maddesindeki şartlar çerçevesinde silinmesini veya yok edilmesini isteme,</li>
                <li>(e) ve (f) bentleri uyarınca yapılan işlemlerin, verilerin aktarıldığı üçüncü kişilere bildirilmesini isteme,</li>
                <li>Münhasıran otomatik sistemler vasıtasıyla analiz edilmesi suretiyle aleyhinize bir sonucun ortaya çıkmasına itiraz etme,</li>
                <li>Kanuna aykırı işlenmesi sebebiyle zarara uğramanız halinde zararın giderilmesini talep etme</li>
            </ol>
            <p>haklarına sahipsiniz.</p>

            <h2>10. Başvuru Yöntemi</h2>
            <p>
                Haklarınıza ilişkin taleplerinizi, Veri Sorumlusuna Başvuru Usul ve Esasları Hakkında Tebliğ'e uygun olarak
                kimliğinizi tespit edici bilgilerle birlikte
                <%= string.IsNullOrEmpty(Eposta) ? "veri sorumlusuna yazılı olarak" : "<a href=\"mailto:" + Server.HtmlEncode(Eposta) + "\">" + Server.HtmlEncode(Eposta) + "</a> adresine e-posta ile ya da yazılı olarak" %>
                iletebilirsiniz. Başvurunuz, talebin niteliğine göre en geç <strong>30 gün</strong> içinde ücretsiz olarak sonuçlandırılır.
                Sistem içindeki ad, soyad, e-posta ve telefon bilgilerinizi <em>Profilim</em> ekranından görüntüleyebilir ve iletişim bilgilerinizi güncelleyebilirsiniz.
            </p>

            <h2 id="cerezler">11. Çerez Politikası</h2>
            <p>Sistem reklam, analiz veya takip amaçlı çerez <strong>kullanmaz</strong>. Yalnızca aşağıdaki zorunlu çerez kullanılır:</p>
            <div class="table-responsive">
                <table class="table table-sm tablo">
                    <thead><tr><th>Çerez</th><th>Amaç</th><th>Süre</th><th>Tür</th></tr></thead>
                    <tbody>
                        <tr><td>ASP.NET_SessionId</td><td>Giriş yaptıktan sonra oturumunuzun sürdürülmesi</td><td>Tarayıcı kapanana kadar / 30 dk hareketsizlik</td><td>Zorunlu</td></tr>
                    </tbody>
                </table>
            </div>
            <p>
                Ayrıca çerez bilgilendirme bandını kapattığınızı hatırlamak için tarayıcınızın yerel depolama alanına
                yalnızca "cerezBilgi" değeri yazılır; bu değer kişisel veri içermez.
                Zorunlu çerezler hizmetin sunulması için gerekli olduğundan onayınıza tabi değildir; tarayıcınızdan engellemeniz halinde sisteme giriş yapılamaz.
            </p>
        </article>
    </main>
</body>
</html>
