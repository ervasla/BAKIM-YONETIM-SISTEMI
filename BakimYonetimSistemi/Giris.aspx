<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Giris.aspx.cs" Inherits="BakimYonetimSistemi.Giris" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#0f172a" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Giriş | Bakım Onarım Yönetim Sistemi</title>
    <link rel="icon" href="~/favicon.ico" runat="server" />
    <link rel="stylesheet" href="~/Content/bootstrap.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/bakim.css?v=1" runat="server" />
</head>
<body>
    <form id="form1" runat="server" class="giris-sayfasi" autocomplete="off">
        <div style="width:100%;max-width:420px">
            <div class="giris-kutusu">
                <div class="marka">
                    <span class="marka-logo"><i class="fa-solid fa-screwdriver-wrench"></i></span>
                    <div>
                        <div class="marka-ad">BAKIM ONARIM</div>
                        <div class="text-muted small">Yönetim Sistemi</div>
                    </div>
                </div>

                <h1 class="h5 fw-bold mb-1"><asp:Literal ID="litBaslik" runat="server" Text="Hoş geldiniz" /></h1>
                <p class="text-muted small mb-4"><asp:Literal ID="litAltBaslik" runat="server" Text="Devam etmek için kurumsal hesabınızla giriş yapın." /></p>

                <asp:Panel ID="pnlBilgi" runat="server" Visible="false" CssClass="alert alert-success py-2 small">
                    <asp:Literal ID="litBilgi" runat="server" />
                </asp:Panel>
                <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                    <i class="fa-solid fa-circle-exclamation me-1"></i><asp:Literal ID="litHata" runat="server" />
                </asp:Panel>

                <asp:Panel ID="pnlGirisFormu" runat="server" DefaultButton="btnGiris">
                <div class="mb-3">
                    <label class="form-label" for="txtKullanici">Kullanıcı Adı</label>
                    <asp:TextBox ID="txtKullanici" runat="server" CssClass="form-control" MaxLength="50"
                        autocomplete="off" autocapitalize="none" spellcheck="false" required="required" data-oneri-yok="1" />
                </div>
                <div class="mb-4">
                    <label class="form-label" for="txtSifre">Şifre</label>
                    <div class="sifre-alani">
                        <asp:TextBox ID="txtSifre" runat="server" TextMode="Password" CssClass="form-control pe-5"
                            MaxLength="100" autocomplete="off" required="required" data-oneri-yok="1" />
                        <button type="button" class="goster" data-sifre-goster="txtSifre" aria-label="Şifreyi göster">
                            <i class="fa-regular fa-eye"></i>
                        </button>
                    </div>
                </div>

                <asp:Button ID="btnGiris" runat="server" Text="Giriş Yap" CssClass="btn btn-vurgu w-100 py-2"
                    OnClick="btnGiris_Click" />

                <p class="small mt-4 mb-0 text-center">
                    <asp:LinkButton ID="lnkSifremiUnuttum" runat="server" OnClick="lnkSifremiUnuttum_Click" CausesValidation="false">
                        <i class="fa-solid fa-key me-1"></i>Şifremi unuttum
                    </asp:LinkButton>
                </p>
                </asp:Panel>

                <!-- ŞİFREMİ UNUTTUM: talep Bakım Onarım Şefine site içi bildirim olarak gider -->
                <asp:Panel ID="pnlSifreTalep" runat="server" Visible="false" DefaultButton="btnSifreTalep">
                    <div class="mb-3">
                        <label class="form-label zorunlu" for="txtTalepKullanici">Kullanıcı Adı</label>
                        <asp:TextBox ID="txtTalepKullanici" runat="server" CssClass="form-control" MaxLength="50"
                            autocomplete="off" autocapitalize="none" spellcheck="false" required="required" data-oneri-yok="1" />
                    </div>
                    <div class="mb-4">
                        <label class="form-label" for="txtTalepNot">Not (isteğe bağlı)</label>
                        <asp:TextBox ID="txtTalepNot" runat="server" CssClass="form-control" MaxLength="200" TextMode="MultiLine" Rows="2"
                            placeholder="Örn. size ulaşılabilecek dahili numara" />
                    </div>
                    <asp:Button ID="btnSifreTalep" runat="server" Text="Şifre Talebi Gönder" CssClass="btn btn-vurgu w-100 py-2"
                        OnClick="btnSifreTalep_Click" />
                    <p class="small mt-3 mb-0 text-center">
                        <asp:LinkButton ID="lnkGirisDon" runat="server" OnClick="lnkGirisDon_Click" CausesValidation="false">
                            <i class="fa-solid fa-arrow-left me-1"></i>Giriş ekranına dön
                        </asp:LinkButton>
                    </p>
                </asp:Panel>
            </div>
            <div class="giris-alt">
                <a href="<%= ResolveUrl("~/KvkkAydinlatma") %>">KVKK Aydınlatma Metni</a> &middot;
                <a href="<%= ResolveUrl("~/KvkkAydinlatma#cerezler") %>">Çerez Politikası</a>
            </div>
        </div>

        <div class="cerez-bandi" id="cerezBandi" role="dialog" aria-live="polite">
            <span>Bu sistem yalnızca oturumunuzu sürdürmek için zorunlu çerez kullanır. Ayrıntılar için
                <a href="<%= ResolveUrl("~/KvkkAydinlatma#cerezler") %>">Çerez Politikası</a>.</span>
            <button type="button" class="btn btn-sm btn-light ms-auto" id="cerezTamam">Anladım</button>
        </div>
    </form>
    <script src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.min.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/bakim.js?v=2") %>"></script>
    <script>
        // Tarayıcının kayıtlı e-posta / hesap önerilerini göstermemesi için alanlar
        // sayfa açılırken salt okunur gelir, kullanıcı tıklayınca yazılabilir olur.
        document.querySelectorAll("[data-oneri-yok]").forEach(function (a) {
            a.setAttribute("readonly", "readonly");
            var ac = function () { a.removeAttribute("readonly"); };
            a.addEventListener("mousedown", ac);
            a.addEventListener("touchstart", ac);
            a.addEventListener("focus", ac);
        });
    </script>
</body>
</html>
