<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SifreDegistir.aspx.cs" Inherits="BakimYonetimSistemi.SifreDegistir" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#0f172a" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Şifre Değiştir | Bakım Onarım</title>
    <link rel="icon" href="~/favicon.ico" runat="server" />
    <link rel="stylesheet" href="~/Content/bootstrap.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/bakim.css?v=1" runat="server" />
</head>
<body>
    <form id="form1" runat="server" class="giris-sayfasi">
        <div class="giris-kutusu">
            <div class="marka">
                <span class="marka-logo"><i class="fa-solid fa-key"></i></span>
                <div>
                    <div class="marka-ad">Şifre Değiştir</div>
                    <div class="text-muted small"><asp:Literal ID="litKullanici" runat="server" /></div>
                </div>
            </div>

            <asp:Panel ID="pnlZorunlu" runat="server" Visible="false" CssClass="alert alert-warning py-2 small">
                <i class="fa-solid fa-shield-halved me-1"></i>
                Güvenliğiniz için ilk girişte size verilen geçici şifreyi değiştirmeniz gerekiyor.
            </asp:Panel>
            <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                <asp:Literal ID="litHata" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label zorunlu" for="txtMevcut"><%= Kullanici.SifreDegismeli ? "Size Verilen Geçici Şifre" : "Mevcut Şifre" %></label>
                <asp:TextBox ID="txtMevcut" runat="server" TextMode="Password" CssClass="form-control"
                    autocomplete="current-password" required="required" MaxLength="100" />
            </div>
            <div class="mb-3">
                <label class="form-label zorunlu" for="txtYeni">Yeni Şifre</label>
                <div class="sifre-alani">
                    <asp:TextBox ID="txtYeni" runat="server" TextMode="Password" CssClass="form-control pe-5"
                        autocomplete="new-password" required="required" MaxLength="100" minlength="8" />
                    <button type="button" class="goster" data-sifre-goster="txtYeni" aria-label="Şifreyi göster"><i class="fa-regular fa-eye"></i></button>
                </div>
                <div class="form-text">En az 8 karakter; büyük harf, küçük harf ve rakam içermelidir.</div>
            </div>
            <div class="mb-4">
                <label class="form-label zorunlu" for="txtYeniTekrar">Yeni Şifre (Tekrar)</label>
                <asp:TextBox ID="txtYeniTekrar" runat="server" TextMode="Password" CssClass="form-control"
                    autocomplete="new-password" required="required" MaxLength="100" />
            </div>

            <asp:Button ID="btnKaydet" runat="server" Text="Şifremi Değiştir" CssClass="btn btn-vurgu w-100 py-2" OnClick="btnKaydet_Click" />
            <asp:HyperLink ID="lnkVazgec" runat="server" NavigateUrl="~/Profil" CssClass="btn btn-link w-100 mt-2 text-muted">Vazgeç</asp:HyperLink>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Scripts/bakim.js?v=2") %>"></script>
</body>
</html>
