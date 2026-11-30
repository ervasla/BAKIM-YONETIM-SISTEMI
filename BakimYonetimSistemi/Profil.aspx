<%@ Page Title="Profilim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profil.aspx.cs" Inherits="BakimYonetimSistemi.Profil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3" style="max-width:1100px">
        <div class="col-lg-7">
            <div class="kart mb-3">
                <div class="kart-govde d-flex align-items-center gap-3">
                    <span class="avatar" style="width:64px;height:64px;font-size:22px"><asp:Literal ID="litBasharf" runat="server" /></span>
                    <div>
                        <div class="h5 fw-bold mb-0"><asp:Literal ID="litAdSoyad" runat="server" /></div>
                        <div class="text-muted"><asp:Literal ID="litRol" runat="server" /></div>
                    </div>
                </div>
            </div>

            <div class="kart mb-3">
                <div class="kart-baslik"><h2>Hesap Bilgileri</h2></div>
                <div class="kart-govde">
                    <dl class="bilgi-listesi">
                        <div><dt>Kullanıcı Adı</dt><dd><asp:Literal ID="litKullaniciAdi" runat="server" /></dd></div>
                        <div><dt><asp:Literal ID="litBirimEtiket" runat="server" Text="Birim" /></dt><dd><asp:Literal ID="litBirim" runat="server" /></dd></div>
                        <asp:PlaceHolder ID="phUzmanlik" runat="server" Visible="false">
                            <div><dt>Uzmanlık</dt><dd><asp:Literal ID="litUzmanlik" runat="server" /></dd></div>
                        </asp:PlaceHolder>
                        <div><dt>Son Giriş</dt><dd><asp:Literal ID="litSonGiris" runat="server" /></dd></div>
                        <div><dt>Hesap Oluşturma</dt><dd><asp:Literal ID="litOlusturma" runat="server" /></dd></div>
                    </dl>
                    <p class="text-muted small mb-0 mt-3">
                        <i class="fa-solid fa-circle-info me-1"></i>Ad, soyad, rol ve birim bilgileriniz Bakım Onarım Şefi tarafından güncellenir.
                    </p>
                </div>
            </div>

            <div class="kart">
                <div class="kart-baslik"><h2>İletişim Bilgileri</h2></div>
                <asp:Panel ID="pnlIletisim" runat="server" CssClass="kart-govde" DefaultButton="btnKaydet">
                    <div class="row g-3">
                        <div class="col-sm-6">
                            <label class="form-label" for="<%= txtEposta.ClientID %>">E-posta</label>
                            <asp:TextBox ID="txtEposta" runat="server" TextMode="Email" CssClass="form-control" MaxLength="150" autocomplete="email" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label" for="<%= txtTelefon.ClientID %>">Telefon</label>
                            <asp:TextBox ID="txtTelefon" runat="server" TextMode="Phone" CssClass="form-control" MaxLength="20" autocomplete="tel" placeholder="05xx xxx xx xx" />
                        </div>
                    </div>
                    <div class="d-flex flex-wrap gap-2 mt-3">
                        <asp:Button ID="btnKaydet" runat="server" Text="Bilgilerimi Kaydet" CssClass="btn btn-vurgu" OnClick="btnKaydet_Click" />
                        <a class="btn btn-outline-secondary" href="<%= ResolveUrl("~/SifreDegistir") %>"><i class="fa-solid fa-key me-1"></i>Şifremi Değiştir</a>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <div class="col-lg-5">
            <div class="kart">
                <div class="kart-baslik"><h2><i class="fa-solid fa-user-shield me-2 text-secondary"></i>Kişisel Verilerim (KVKK)</h2></div>
                <div class="kart-govde">
                    <dl class="bilgi-listesi mb-3">
                        <div><dt>Aydınlatma Metni Onayı</dt><dd><asp:Literal ID="litKvkkTarih" runat="server" /></dd></div>
                        <div><dt>Metin Sürümü</dt><dd><asp:Literal ID="litKvkkSurum" runat="server" /></dd></div>
                    </dl>
                    <p class="small text-muted">
                        KVKK'nın 11. maddesi kapsamında sistemde hakkınızda tutulan kişisel verilerin dökümünü indirebilirsiniz.
                        Şifreniz geri döndürülemez biçimde saklandığı için dökümde yer almaz.
                    </p>
                    <div class="d-grid gap-2">
                        <asp:LinkButton ID="btnVeriIndir" runat="server" CssClass="btn btn-lacivert" OnClick="btnVeriIndir_Click" CausesValidation="false">
                            <i class="fa-solid fa-download me-1"></i>Kişisel verilerimin dökümünü indir
                        </asp:LinkButton>
                        <a class="btn btn-outline-secondary" href="<%= ResolveUrl("~/KvkkAydinlatma") %>" target="_blank" rel="noopener">
                            <i class="fa-solid fa-file-shield me-1"></i>Aydınlatma metnini oku
                        </a>
                    </div>
                    <p class="small text-muted mt-3 mb-0">
                        Verilerinizin düzeltilmesi, silinmesi veya anonimleştirilmesi talepleriniz için Bakım Onarım Şefi'ne ya da veri sorumlusuna başvurabilirsiniz.
                    </p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
