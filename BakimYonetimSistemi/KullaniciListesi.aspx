<%@ Page Title="Kullanıcılar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="KullaniciListesi.aspx.cs" Inherits="BakimYonetimSistemi.KullaniciListesi" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">

    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <p class="text-muted mb-0">Sistem kullanıcılarını, rollerini ve hesap durumlarını buradan yönetebilirsiniz. Kullanıcıların kendi şifreleri hiçbir ekranda görüntülenmez.</p>
        <asp:LinkButton ID="btnYeni" runat="server" CssClass="btn btn-vurgu" OnClick="btnYeni_Click" CausesValidation="false">
            <i class="fa-solid fa-user-plus me-1"></i>Yeni Kullanıcı
        </asp:LinkButton>
    </div>

    <!-- Geçici şifre belirlendikten sonra yalnızca bir kez gösterilir -->
    <asp:Panel ID="pnlGeciciSonuc" runat="server" Visible="false" CssClass="alert alert-success d-flex flex-wrap align-items-center gap-3 mb-3">
        <i class="fa-solid fa-key fs-3"></i>
        <div class="flex-grow-1">
            <div class="fw-bold"><asp:Literal ID="litGeciciKisi" runat="server" /> için geçici şifre belirlendi.</div>
            <div class="small">Bu bilgileri kişiye <strong>telefonla veya yüz yüze</strong> iletin. Kişi bu şifreyle girdiğinde kendi yeni şifresini belirlemek zorunda kalacak.
                Bu ekrandan ayrıldıktan sonra şifre bir daha gösterilmez.</div>
            <div class="mt-2 d-flex flex-wrap gap-3">
                <span>Kullanıcı adı: <code class="fs-6"><asp:Literal ID="litGeciciKullaniciAdi" runat="server" /></code></span>
                <span>Geçici şifre: <code class="fs-5 fw-bold" id="geciciSifreMetni"><asp:Literal ID="litGeciciSifre" runat="server" /></code></span>
            </div>
        </div>
        <button type="button" class="btn btn-sm btn-success" id="btnGeciciKopyala"><i class="fa-regular fa-copy me-1"></i>Şifreyi Kopyala</button>
    </asp:Panel>

    <!-- Rol sekmeleri -->
    <div class="d-flex flex-wrap gap-2 mb-3">
        <asp:LinkButton ID="btnRolTumu" runat="server" CommandArgument="0" OnCommand="Rol_Command" CausesValidation="false" />
        <asp:LinkButton ID="btnRolPersonel" runat="server" CommandArgument="1" OnCommand="Rol_Command" CausesValidation="false" />
        <asp:LinkButton ID="btnRolBakim" runat="server" CommandArgument="2" OnCommand="Rol_Command" CausesValidation="false" />
        <asp:LinkButton ID="btnRolSef" runat="server" CommandArgument="3" OnCommand="Rol_Command" CausesValidation="false" />
        <asp:LinkButton ID="btnRolDanisman" runat="server" CommandArgument="4" OnCommand="Rol_Command" CausesValidation="false" />
    </div>

    <div class="kart mb-3">
        <div class="kart-govde">
            <asp:Panel ID="pnlFiltre" runat="server" DefaultButton="btnAra" CssClass="filtre-cubugu">
                <div class="arama">
                    <label class="form-label" for="<%= txtAra.ClientID %>">Ara</label>
                    <asp:TextBox ID="txtAra" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ad, soyad veya kullanıcı adı..." />
                </div>
                <div>
                    <label class="form-label" for="<%= ddlDurumFiltre.ClientID %>">Hesap Durumu</label>
                    <asp:DropDownList ID="ddlDurumFiltre" runat="server" CssClass="form-select">
                        <asp:ListItem Value="1">Aktif</asp:ListItem>
                        <asp:ListItem Value="0">Pasif</asp:ListItem>
                        <asp:ListItem Value="">Tümü</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="d-flex gap-2" style="flex:0 0 auto">
                    <asp:LinkButton ID="btnAra" runat="server" CssClass="btn btn-lacivert" OnClick="btnAra_Click" CausesValidation="false">
                        <i class="fa-solid fa-magnifying-glass"></i><span class="ms-1">Filtrele</span>
                    </asp:LinkButton>
                </div>
            </asp:Panel>
        </div>
    </div>

    <div class="mb-2 px-1 text-muted small"><asp:Literal ID="litToplam" runat="server" /></div>

    <div class="kart">
        <div class="table-responsive">
            <asp:Repeater ID="rptKullanicilar" runat="server" OnItemCommand="rptKullanicilar_ItemCommand">
                <HeaderTemplate>
                    <table class="table tablo table-hover">
                        <thead>
                            <tr>
                                <th>Ad Soyad</th>
                                <th>Kullanıcı Adı</th>
                                <th>Rol</th>
                                <th>Birim / Firma</th>
                                <th>Son Giriş</th>
                                <th>Durum</th>
                                <th class="text-end">İşlemler</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr class="<%# Convert.ToBoolean(Eval("KAYIT_DURUM")) ? "" : "pasif" %>">
                        <td>
                            <div class="d-flex align-items-center gap-2">
                                <span class="avatar" style="width:34px;height:34px;font-size:12px"><%# Basharf(Eval("ADI"), Eval("SOYADI")) %></span>
                                <div>
                                    <div class="fw-semibold"><%# Bicim.Html(Eval("ADI")) %> <%# Bicim.Html(Eval("SOYADI")) %></div>
                                    <div class="small text-muted"><%# Bicim.BosIse(Eval("EPOSTA"), "") %></div>
                                </div>
                            </div>
                        </td>
                        <td><code><%# Bicim.Html(Eval("KULLANICI_ADI")) %></code></td>
                        <td><%# RolRozet(Eval("ROL_ID")) %></td>
                        <td><%# BirimVeyaFirma(Eval("ROL_ID"), Eval("Birim_adi"), Eval("FIRMA_ADI")) %></td>
                        <td class="small"><%# Eval("SON_GIRIS") == DBNull.Value ? "<span class=\"text-muted\">Hiç giriş yapmadı</span>" : Bicim.TarihSaat(Eval("SON_GIRIS")) %></td>
                        <td><%# DurumRozet(Eval("KAYIT_DURUM"), Eval("ANONIMLESTIRILDI"), Eval("KILIT_BITIS")) %></td>
                        <td class="text-end text-nowrap">
                            <asp:LinkButton ID="btnDuzenle" runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="Duzenle"
                                CommandArgument='<%# Eval("KULLANICI_ID") %>' ToolTip="Düzenle" CausesValidation="false"
                                Visible='<%# !Convert.ToBoolean(Eval("ANONIMLESTIRILDI")) %>'>
                                <i class="fa-solid fa-pen"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnSifre" runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="Sifre"
                                CommandArgument='<%# Eval("KULLANICI_ID") %>' ToolTip="Şifre sıfırla" CausesValidation="false"
                                Visible='<%# Convert.ToBoolean(Eval("KAYIT_DURUM")) && !Convert.ToBoolean(Eval("ANONIMLESTIRILDI")) %>'>
                                <i class="fa-solid fa-key"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnPasif" runat="server" CssClass="btn btn-sm btn-outline-warning" CommandName="Pasif"
                                CommandArgument='<%# Eval("KULLANICI_ID") %>' ToolTip="Pasife al" CausesValidation="false"
                                data-onay="Bu kullanıcı pasife alınacak ve sisteme giriş yapamayacak. Devam edilsin mi?"
                                Visible='<%# Convert.ToBoolean(Eval("KAYIT_DURUM")) && Convert.ToInt32(Eval("KULLANICI_ID")) != Kullanici.KullaniciId %>'>
                                <i class="fa-solid fa-user-slash"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnAktif" runat="server" CssClass="btn btn-sm btn-outline-success" CommandName="Aktif"
                                CommandArgument='<%# Eval("KULLANICI_ID") %>' ToolTip="Aktifleştir" CausesValidation="false"
                                Visible='<%# !Convert.ToBoolean(Eval("KAYIT_DURUM")) && !Convert.ToBoolean(Eval("ANONIMLESTIRILDI")) %>'>
                                <i class="fa-solid fa-user-check"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnAnonim" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="Anonim"
                                CommandArgument='<%# Eval("KULLANICI_ID") %>' ToolTip="KVKK: Kişisel verileri anonimleştir" CausesValidation="false"
                                data-onay="Bu kullanıcının adı, soyadı, kullanıcı adı ve iletişim bilgileri KALICI olarak anonimleştirilecek. Bu işlem geri alınamaz. Devam edilsin mi?"
                                Visible='<%# !Convert.ToBoolean(Eval("KAYIT_DURUM")) && !Convert.ToBoolean(Eval("ANONIMLESTIRILDI")) %>'>
                                <i class="fa-solid fa-user-secret"></i>
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos-durum">
            <i class="fa-solid fa-users-slash d-block"></i>
            Filtrelere uygun kullanıcı bulunamadı.
        </asp:Panel>
    </div>

    <!-- Kullanıcı ekle / düzenle -->
    <div class="modal fade" id="mdlKullanici" tabindex="-1" aria-labelledby="mdlKullaniciBaslik" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable modal-fullscreen-sm-down">
            <div class="modal-content" style="border-radius:16px">
                <div class="modal-header">
                    <h2 class="modal-title h5 fw-bold" id="mdlKullaniciBaslik"><asp:Literal ID="litModalBaslik" runat="server" /></h2>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Kapat"></button>
                </div>
                <asp:Panel ID="pnlKullaniciFormu" runat="server" CssClass="modal-body" DefaultButton="btnKaydet">
                    <asp:HiddenField ID="hfKullaniciId" runat="server" />
                    <asp:Panel ID="pnlModalHata" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                        <i class="fa-solid fa-circle-exclamation me-1"></i><asp:Literal ID="litModalHata" runat="server" />
                    </asp:Panel>

                    <div class="row g-3">
                        <div class="col-sm-6">
                            <label class="form-label zorunlu" for="<%= txtAdi.ClientID %>">Ad</label>
                            <asp:TextBox ID="txtAdi" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label zorunlu" for="<%= txtSoyadi.ClientID %>">Soyad</label>
                            <asp:TextBox ID="txtSoyadi" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label zorunlu" for="<%= txtKullaniciAdi.ClientID %>">Kullanıcı Adı</label>
                            <asp:TextBox ID="txtKullaniciAdi" runat="server" CssClass="form-control" MaxLength="50"
                                autocapitalize="none" spellcheck="false" autocomplete="off" />
                            <div class="form-text">3-50 karakter; harf, rakam, nokta, tire ve alt çizgi.</div>
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label zorunlu" for="<%= ddlRol.ClientID %>">Rol</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select" />
                        </div>

                        <div class="col-sm-6" id="grpBirim">
                            <label class="form-label" for="<%= ddlBirim.ClientID %>">Birim</label>
                            <asp:DropDownList ID="ddlBirim" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-sm-6 danisman-alani" id="grpFirma">
                            <label class="form-label zorunlu" for="<%= txtFirma.ClientID %>">Firma Adı</label>
                            <asp:TextBox ID="txtFirma" runat="server" CssClass="form-control" MaxLength="150" />
                        </div>
                        <div class="col-sm-6 danisman-alani" id="grpUzmanlik">
                            <label class="form-label" for="<%= txtUzmanlik.ClientID %>">Uzmanlık Alanı</label>
                            <asp:TextBox ID="txtUzmanlik" runat="server" CssClass="form-control" MaxLength="150" placeholder="Örn. Hidrolik sistemler" />
                        </div>

                        <div class="col-sm-6">
                            <label class="form-label" for="<%= txtEposta.ClientID %>">E-posta <span class="text-muted fw-normal">(isteğe bağlı)</span></label>
                            <asp:TextBox ID="txtEposta" runat="server" CssClass="form-control" MaxLength="150" TextMode="Email" autocomplete="off"
                                placeholder="ornek@firma.com" />
                            <div class="form-text">Bildirim ve iletişim için kullanılır.</div>
                        </div>
                        <div class="col-sm-6">
                            <label class="form-label" for="<%= txtTelefon.ClientID %>">Telefon <span class="text-muted fw-normal">(isteğe bağlı)</span></label>
                            <asp:TextBox ID="txtTelefon" runat="server" CssClass="form-control" MaxLength="17" TextMode="Phone"
                                placeholder="05xx xxx xx xx" inputmode="tel" />
                            <div class="form-text">0 ile başlayan 11 haneli Türkiye numarası veya +90 ile uluslararası format.</div>
                        </div>

                        <asp:PlaceHolder ID="phGeciciSifre" runat="server">
                            <div class="col-12">
                                <label class="form-label zorunlu" for="<%= txtGeciciSifre.ClientID %>">Geçici Şifre</label>
                                <asp:TextBox ID="txtGeciciSifre" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                                <div class="form-text">
                                    En az 8 karakter; büyük harf, küçük harf ve rakam içermelidir. Kullanıcı ilk girişte bu şifreyi değiştirmek zorundadır.
                                    Şifre sistemde geri döndürülemez şekilde saklanır, daha sonra kimse tarafından görüntülenemez.
                                </div>
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </asp:Panel>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Vazgeç</button>
                    <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="btn btn-vurgu px-4" OnClick="btnKaydet_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- Şifre sıfırlama -->
    <div class="modal fade" id="mdlSifre" tabindex="-1" aria-labelledby="mdlSifreBaslik" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content" style="border-radius:16px">
                <div class="modal-header">
                    <h2 class="modal-title h5 fw-bold" id="mdlSifreBaslik">Şifre Sıfırla</h2>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Kapat"></button>
                </div>
                <asp:Panel ID="pnlSifreFormu" runat="server" CssClass="modal-body" DefaultButton="btnSifreKaydet">
                    <asp:HiddenField ID="hfSifreKullaniciId" runat="server" />
                    <p class="small mb-3"><strong><asp:Literal ID="litSifreKullanici" runat="server" /></strong> için yeni bir geçici şifre belirleyin.
                        Kullanıcı ilk girişte bu şifreyi değiştirmek zorunda kalacak; varsa hesap kilidi de kaldırılacaktır.</p>
                    <asp:Panel ID="pnlSifreHata" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                        <asp:Literal ID="litSifreHata" runat="server" />
                    </asp:Panel>
                    <label class="form-label zorunlu" for="<%= txtYeniGeciciSifre.ClientID %>">Yeni Geçici Şifre</label>
                    <div class="input-group">
                        <asp:TextBox ID="txtYeniGeciciSifre" runat="server" CssClass="form-control font-monospace" MaxLength="100"
                            autocomplete="off" spellcheck="false" />
                        <button type="button" class="btn btn-outline-secondary" id="btnSifreUret" title="Otomatik geçici şifre oluştur">
                            <i class="fa-solid fa-wand-magic-sparkles me-1"></i>Otomatik Oluştur
                        </button>
                    </div>
                    <div class="form-text">En az 8 karakter; büyük harf, küçük harf ve rakam içermelidir. Kendiniz yazabilir ya da otomatik oluşturabilirsiniz.</div>
                </asp:Panel>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Vazgeç</button>
                    <asp:Button ID="btnSifreKaydet" runat="server" Text="Şifreyi Sıfırla" CssClass="btn btn-vurgu" OnClick="btnSifreKaydet_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="SayfaScript" runat="server">
    <script>
        (function () {
            var rol = document.getElementById("<%= ddlRol.ClientID %>");
            function alanlariGuncelle() {
                var danisman = rol && rol.value === "4";
                document.querySelectorAll(".danisman-alani").forEach(function (d) { d.style.display = danisman ? "" : "none"; });
                var birim = document.getElementById("grpBirim");
                if (birim) birim.style.display = danisman ? "none" : "";
            }
            if (rol) { rol.addEventListener("change", alanlariGuncelle); alanlariGuncelle(); }

            // Telefon alanı: yalnızca rakam, boşluk, +, (, ) kabul eder; max 13 karakter
            var telKutusu = document.getElementById("<%= txtTelefon.ClientID %>");
            if (telKutusu) {
                telKutusu.addEventListener("input", function () {
                    // İzin verilmeyen karakterleri temizle
                    var temiz = this.value.replace(/[^0-9+\s()-]/g, "");
                    // +90 ile başlamıyorsa başına 0 koy, 0 ile başlıyorsa 11 haneyi geç
                    if (temiz !== this.value) this.value = temiz;
                });
                telKutusu.addEventListener("keydown", function (e) {
                    var izin = ["Backspace", "Delete", "ArrowLeft", "ArrowRight", "Tab", "Home", "End"];
                    if (izin.indexOf(e.key) !== -1) return;
                    var gecerli = /^[0-9+\s()\-]$/.test(e.key);
                    if (!gecerli) e.preventDefault();
                });
                telKutusu.addEventListener("blur", function () {
                    var v = this.value.replace(/\s/g, "");
                    // 05xxxxxxxxx → 05xx xxx xx xx formatına çevir
                    var m = v.match(/^(0)(5\d{2})(\d{3})(\d{2})(\d{2})$/);
                    if (m) this.value = m[1] + m[2] + " " + m[3] + " " + m[4] + " " + m[5];
                    // +905xxxxxxxxx → +90 5xx xxx xx xx
                    var m2 = v.match(/^(\+90)(5\d{2})(\d{3})(\d{2})(\d{2})$/);
                    if (m2) this.value = m2[1] + " " + m2[2] + " " + m2[3] + " " + m2[4] + " " + m2[5];
                });
            }

            // Geçici şifre üretici: karışabilecek karakterler (I, l, O, 0, 1) kullanılmaz
            function rastgele(kume) {
                var a = new Uint32Array(1);
                window.crypto.getRandomValues(a);
                return kume.charAt(a[0] % kume.length);
            }
            var uret = document.getElementById("btnSifreUret");
            var sifreKutusu = document.getElementById("<%= txtYeniGeciciSifre.ClientID %>");
            if (uret && sifreKutusu) {
                uret.addEventListener("click", function () {
                    var buyuk = "ABCDEFGHJKLMNPRSTUVYZ", kucuk = "abcdefghjkmnprstuvyz", rakam = "23456789";
                    var s = rastgele(buyuk) + rastgele(kucuk) + rastgele(kucuk) + rastgele(kucuk) + "-";
                    for (var i = 0; i < 4; i++) s += rastgele(rakam);
                    sifreKutusu.value = s;
                    sifreKutusu.focus();
                });
            }

            var kopyala = document.getElementById("btnGeciciKopyala");
            if (kopyala) {
                kopyala.addEventListener("click", function () {
                    var metin = document.getElementById("geciciSifreMetni").textContent.trim();
                    if (navigator.clipboard) navigator.clipboard.writeText(metin).then(function () {
                        kopyala.innerHTML = '<i class="fa-solid fa-check me-1"></i>Kopyalandı';
                    });
                });
            }
        })();
    </script>
</asp:Content>
