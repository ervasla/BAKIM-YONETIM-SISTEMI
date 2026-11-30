<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KvkkOnay.aspx.cs" Inherits="BakimYonetimSistemi.KvkkOnay" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#0f172a" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Kişisel Verilerin Korunması | Bakım Onarım</title>
    <link rel="icon" href="~/favicon.ico" runat="server" />
    <link rel="stylesheet" href="~/Content/bootstrap.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/bakim.css?v=1" runat="server" />
</head>
<body>
    <form id="form1" runat="server" class="giris-sayfasi">
        <div class="giris-kutusu" style="max-width:640px">
            <div class="marka">
                <span class="marka-logo"><i class="fa-solid fa-user-shield"></i></span>
                <div>
                    <div class="marka-ad">Kişisel Verilerin Korunması</div>
                    <div class="text-muted small">6698 sayılı KVKK kapsamında bilgilendirme</div>
                </div>
            </div>

            <p class="small">Sayın <strong><asp:Literal ID="litAdSoyad" runat="server" /></strong>,</p>
            <p class="small">
                Bakım Onarım Yönetim Sistemi'ni kullanabilmeniz için bazı kişisel verilerinizin işlenmesi gerekmektedir.
                Özetle:
            </p>
            <ul class="small ps-3">
                <li><strong>Ad, soyad, kullanıcı adı, birim/görev</strong> ve varsa <strong>e-posta ve telefon</strong> bilgileriniz işlenir.</li>
                <li>Oluşturduğunuz arıza kayıtları, yaptığınız işlemler, giriş zamanları ve <strong>IP adresiniz</strong> güvenlik amacıyla kayıt altına alınır.</li>
                <li>Yüklediğiniz fotoğraflardaki konum (EXIF) bilgileri otomatik olarak silinir.</li>
                <li>Arıza çözümü gerektiğinde yalnızca ilgili kayıt bilgileri <strong>dış danışman firmayla</strong> paylaşılır. Yurt dışına veri aktarımı yapılmaz.</li>
                <li>KVKK'nın 11. maddesindeki haklarınızı her zaman kullanabilirsiniz.</li>
            </ul>
            <p class="small">
                Ayrıntılı bilgi için
                <a href="<%= ResolveUrl("~/KvkkAydinlatma") %>" target="_blank" rel="noopener">Aydınlatma Metni'nin tamamını okuyun <i class="fa-solid fa-arrow-up-right-from-square small"></i></a>.
            </p>

            <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                Devam etmek için aydınlatma metnini okuduğunuzu onaylamanız gerekiyor.
            </asp:Panel>

            <div class="form-check my-3 p-3 border rounded-3 bg-light">
                <asp:CheckBox ID="chkOkudum" runat="server" CssClass="ms-1" />
                <label class="form-check-label small ms-1" for="chkOkudum">
                    Kişisel Verilerin Korunması Kanunu kapsamındaki <strong>Aydınlatma Metni'ni okudum ve anladım.</strong>
                </label>
            </div>

            <div class="d-flex gap-2 flex-wrap">
                <asp:Button ID="btnOnayla" runat="server" Text="Onaylıyorum, Devam Et" CssClass="btn btn-vurgu flex-grow-1 py-2" OnClick="btnOnayla_Click" />
                <asp:Button ID="btnCikis" runat="server" Text="Çıkış Yap" CssClass="btn btn-outline-secondary py-2" OnClick="btnCikis_Click" formnovalidate="formnovalidate" />
            </div>
            <p class="text-muted small mt-3 mb-0">Metin sürümü: <asp:Literal ID="litSurum" runat="server" /></p>
        </div>
    </form>
</body>
</html>
