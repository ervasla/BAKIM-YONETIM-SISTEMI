<%@ Page Title="Arıza Detayı" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ArizaTalepDetay.aspx.cs" Inherits="BakimYonetimSistemi.ArizaTalepDetay" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="mb-3 no-print">
        <a href="javascript:history.back()" class="text-decoration-none small"><i class="fa-solid fa-arrow-left me-1"></i>Geri dön</a>
    </div>

    <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger">
        <i class="fa-solid fa-circle-exclamation me-1"></i><asp:Literal ID="litHata" runat="server" />
    </asp:Panel>

    <div class="row g-3">
        <!-- Sol: kayıt bilgileri ve geçmiş -->
        <div class="col-lg-8">
            <div class="kart mb-3">
                <div class="kart-baslik">
                    <div>
                        <div class="small text-muted">Arıza Kaydı</div>
                        <h2 class="h4 mb-0"><asp:Literal ID="litNo" runat="server" /></h2>
                    </div>
                    <div class="d-flex gap-2 flex-wrap">
                        <asp:Literal ID="litOncelik" runat="server" />
                        <asp:Literal ID="litDurum" runat="server" />
                    </div>
                </div>
                <div class="kart-govde">
                    <p class="mb-4" style="font-size:15.5px"><asp:Literal ID="litAciklama" runat="server" /></p>
                    <dl class="bilgi-listesi">
                        <div><dt>Birim</dt><dd><asp:Literal ID="litBirim" runat="server" /></dd></div>
                        <div><dt>Ekipman</dt><dd><asp:Literal ID="litEkipman" runat="server" /></dd></div>
                        <div><dt>Arıza Türü</dt><dd><asp:Literal ID="litArizaTuru" runat="server" /></dd></div>
                        <div><dt>Arıza Zamanı</dt><dd><asp:Literal ID="litArizaZamani" runat="server" /></dd></div>
                        <div><dt>Bildiren</dt><dd><asp:Literal ID="litBildiren" runat="server" /></dd></div>
                        <div><dt>Atanan Personel</dt><dd><asp:Literal ID="litAtanan" runat="server" /></dd></div>
                        <div><dt>Ekipman / Ünite Durdu mu?</dt><dd><asp:Literal ID="litDurdu" runat="server" /></dd></div>
                        <div><dt>İstenen Bakım Tarihi</dt><dd><asp:Literal ID="litBeklenen" runat="server" /></dd></div>
                        <asp:PlaceHolder ID="phKartlama" runat="server">
                            <div><dt>Kartlama</dt><dd><asp:Literal ID="litKartlama" runat="server" /></dd></div>
                        </asp:PlaceHolder>
                        <asp:PlaceHolder ID="phDanismanBilgi" runat="server">
                            <div><dt>Dış Danışman</dt><dd><asp:Literal ID="litDanisman" runat="server" /></dd></div>
                        </asp:PlaceHolder>
                    </dl>
                    <asp:PlaceHolder ID="phFotolar" runat="server">
                        <div class="mt-4">
                            <div class="small text-muted fw-semibold text-uppercase">Bildirim Fotoğrafları</div>
                            <div class="foto-izgara"><asp:Literal ID="litFotolar" runat="server" /></div>
                        </div>
                    </asp:PlaceHolder>
                </div>
            </div>

            <div class="kart">
                <div class="kart-baslik"><h3><i class="fa-solid fa-clock-rotate-left me-2 text-secondary"></i>Kayıt Geçmişi</h3></div>
                <div class="kart-govde">
                    <ul class="zaman-cizelgesi">
                        <asp:Repeater ID="rptGecmis" runat="server">
                            <ItemTemplate>
                                <li class="<%# Convert.ToBoolean(Eval("IC_YAZISMA")) ? "ic" : "" %>">
                                    <span class="nokta"><i class="fa-solid <%# HareketIkonu(Eval("ISLEM_TURU")) %>"></i></span>
                                    <div class="baslik">
                                        <%# Bicim.Html(IslemTuru.Ad(Convert.ToString(Eval("ISLEM_TURU")))) %>
                                        <%# Eval("YENI_DURUM") == DBNull.Value ? "" : " &rarr; " + Bicim.Durum(Eval("YENI_DURUM")) %>
                                    </div>
                                    <div class="kim">
                                        <%# Bicim.BosIse(Eval("KULLANICI_ADSOYAD"), "Sistem") %>
                                        <%# Eval("ROL_ID") == DBNull.Value ? "" : "· " + Bicim.Html(Roller.Ad(Convert.ToInt32(Eval("ROL_ID")))) %>
                                        · <span title="<%# Bicim.TarihSaat(Eval("TARIH")) %>"><%# Bicim.TarihSaat(Eval("TARIH")) %></span>
                                    </div>
                                    <%# HareketMetni(Container.DataItem) %>
                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </div>
            </div>
        </div>

        <!-- Sağ: role ve duruma göre işlemler -->
        <div class="col-lg-4 no-print">
            <asp:PlaceHolder ID="phIslemler" runat="server">
                <div class="kart mb-3">
                    <div class="kart-baslik"><h3><i class="fa-solid fa-bolt me-2 text-warning"></i>İşlemler</h3></div>
                    <div class="kart-govde islem-paneli">

                        <%-- Bakım personeli: havuzdan üstlenme --%>
                        <asp:LinkButton ID="btnUstlen" runat="server" CssClass="btn btn-vurgu" OnClick="btnUstlen_Click" data-tek-tik="1">
                            <i class="fa-solid fa-hand"></i> Bu Arızayı Üstlen
                        </asp:LinkButton>

                        <%-- Bakım personeli: incelemeye başla --%>
                        <asp:LinkButton ID="btnIncelemeBasla" runat="server" CssClass="btn btn-outline-primary" OnClick="btnIncelemeBasla_Click" data-tek-tik="1">
                            <i class="fa-solid fa-magnifying-glass"></i> İncelemeye Başladım
                        </asp:LinkButton>

                        <%-- Bakım personeli: ilk kontrol / durum bildirimi --%>
                        <asp:PlaceHolder ID="phDurumBildir" runat="server">
                            <button type="button" class="btn btn-lacivert" data-bs-toggle="collapse" data-bs-target="#frmDurum">
                                <i class="fa-solid fa-clipboard-check"></i> İlk Kontrol / Durum Bildir
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmDurum">
                                <label class="form-label zorunlu d-block">Sonuç</label>
                                <asp:RadioButtonList ID="rblSonuc" runat="server" RepeatLayout="Flow" CssClass="d-flex flex-column gap-1 mb-3">
                                    <asp:ListItem Value="COZULDU">&nbsp;<span class="text-success fw-semibold">Arıza çözüldü</span></asp:ListItem>
                                    <asp:ListItem Value="DEVAM_EDIYOR">&nbsp;<span class="text-warning fw-semibold">Devam ediyor / çözülemedi</span></asp:ListItem>
                                </asp:RadioButtonList>
                                <p class="form-text"><asp:Literal ID="litDurumZorunluBilgi" runat="server" Text="Arıza çözüldü seçilirse her iki alan da zorunludur (en az 10 karakter). Devam ediyor seçilirse boş bırakılabilir." /></p>
                                <asp:PlaceHolder ID="phOncekiSebep" runat="server" Visible="false">
                                    <div class="alert alert-light border small py-2 px-3 mb-2">
                                        <span class="text-muted fw-semibold d-block">Önceki tespit edilen arıza sebebi:</span>
                                        <asp:Literal ID="litOncekiSebep" runat="server" />
                                    </div>
                                </asp:PlaceHolder>
                                <asp:PlaceHolder ID="phSebepAlani" runat="server">
                                    <label class="form-label" id="lblSebep" for="<%= txtSebep.ClientID %>">Tespit Edilen Arıza Sebebi</label>
                                    <asp:TextBox ID="txtSebep" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-1" MaxLength="2000"
                                        data-sayac="sayacSebep" placeholder="Arızaya neyin yol açtığını yazın..." />
                                    <div id="sayacSebep" class="form-text mb-2"></div>
                                </asp:PlaceHolder>
                                <label class="form-label" id="lblDetay" for="<%= txtDetay.ClientID %>">Yapılan İşlem / Detay</label>
                                <asp:TextBox ID="txtDetay" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-1" MaxLength="2000"
                                    data-sayac="sayacDetay" placeholder="Yapılan kontroller, değiştirilen parçalar, kalan işler..." />
                                <div id="sayacDetay" class="form-text mb-2"></div>
                                <label class="form-label" for="<%= fuDurumFoto.ClientID %>">Fotoğraf (isteğe bağlı)</label>
                                <asp:FileUpload ID="fuDurumFoto" runat="server" AllowMultiple="true" CssClass="form-control mb-1"
                                    accept="image/jpeg,image/png" data-foto="1" data-azami="3" data-onizleme="onizDurum" />
                                <div id="onizDurum" class="foto-izgara mb-2"></div>
                                <asp:Button ID="btnDurumKaydet" runat="server" Text="Bildirimi Kaydet" CssClass="btn btn-vurgu w-100 mt-2" OnClick="btnDurumKaydet_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Dış danışman: değerlendirme --%>
                        <asp:PlaceHolder ID="phDanismanDegerlendir" runat="server">
                            <button type="button" class="btn btn-lacivert" data-bs-toggle="collapse" data-bs-target="#frmDanisman">
                                <i class="fa-solid fa-clipboard-check"></i> Değerlendirme / Çözüm Yaz
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmDanisman">
                                <label class="form-label zorunlu d-block">Sonuç</label>
                                <asp:RadioButtonList ID="rblDanismanSonuc" runat="server" RepeatLayout="Flow" CssClass="d-flex flex-column gap-1 mb-3">
                                    <asp:ListItem Value="COZULDU">&nbsp;<span class="text-success fw-semibold">Arıza çözüldü</span></asp:ListItem>
                                    <asp:ListItem Value="SURUYOR">&nbsp;<span class="text-warning fw-semibold">Çalışma sürüyor (ara rapor)</span></asp:ListItem>
                                </asp:RadioButtonList>
                                <p class="form-text">Arıza çözüldü seçilirse her iki alan da zorunludur (en az 10 karakter). Çalışma sürüyor seçilirse boş bırakılabilir.</p>
                                <label class="form-label" id="lblDanismanSebep" for="<%= txtDanismanSebep.ClientID %>">Arıza Sebebi / Teşhis</label>
                                <asp:TextBox ID="txtDanismanSebep" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-2" MaxLength="2000" />
                                <label class="form-label" id="lblDanismanDetay" for="<%= txtDanismanDetay.ClientID %>">Yapılan İşlem / Öneri</label>
                                <asp:TextBox ID="txtDanismanDetay" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-2" MaxLength="2000" />
                                <label class="form-label" for="<%= fuDanismanFoto.ClientID %>">Fotoğraf (isteğe bağlı)</label>
                                <asp:FileUpload ID="fuDanismanFoto" runat="server" AllowMultiple="true" CssClass="form-control mb-2"
                                    accept="image/jpeg,image/png" data-foto="1" data-azami="3" data-onizleme="onizDanisman" />
                                <div id="onizDanisman" class="foto-izgara mb-2"></div>
                                <asp:Button ID="btnDanismanKaydet" runat="server" Text="Değerlendirmeyi Kaydet" CssClass="btn btn-vurgu w-100 mt-2" OnClick="btnDanismanKaydet_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: personele atama --%>
                        <asp:PlaceHolder ID="phAta" runat="server">
                            <button type="button" class="btn btn-outline-primary" data-bs-toggle="collapse" data-bs-target="#frmAta">
                                <i class="fa-solid fa-user-plus"></i> <asp:Literal ID="litAtaBaslik" runat="server" Text="Personele Ata" />
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmAta">
                                <label class="form-label zorunlu" for="<%= ddlPersonel.ClientID %>">Bakım Onarım Personeli</label>
                                <asp:DropDownList ID="ddlPersonel" runat="server" CssClass="form-select mb-2" />
                                <label class="form-label" for="<%= txtAtaNot.ClientID %>">Not</label>
                                <asp:TextBox ID="txtAtaNot" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control mb-2" MaxLength="1000" />
                                <asp:Button ID="btnAta" runat="server" Text="Ata" CssClass="btn btn-vurgu w-100" OnClick="btnAta_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: dış danışmana aktarma --%>
                        <asp:PlaceHolder ID="phDanismanaAktar" runat="server">
                            <button type="button" class="btn btn-outline-primary" data-bs-toggle="collapse" data-bs-target="#frmAktar">
                                <i class="fa-solid fa-handshake"></i> Dış Danışmana Aktar
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmAktar">
                                <label class="form-label zorunlu" for="<%= ddlDanisman.ClientID %>">Dış Danışman</label>
                                <asp:DropDownList ID="ddlDanisman" runat="server" CssClass="form-select mb-2" />
                                <label class="form-label zorunlu" for="<%= txtAktarNot.ClientID %>">Aktarma Gerekçesi / Talep</label>
                                <asp:TextBox ID="txtAktarNot" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-2" MaxLength="1000"
                                    placeholder="Kurum içinde neden çözülemediğini ve danışmandan beklenenleri yazın..." />
                                <asp:Button ID="btnAktar" runat="server" Text="Danışmana Aktar" CssClass="btn btn-vurgu w-100" OnClick="btnAktar_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: kapatma --%>
                        <asp:PlaceHolder ID="phKapat" runat="server">
                            <button type="button" class="btn btn-success" data-bs-toggle="collapse" data-bs-target="#frmKapat">
                                <i class="fa-solid fa-circle-check"></i> Çözümü Onayla ve Kapat
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmKapat">
                                <label class="form-label" for="<%= txtKapatNot.ClientID %>">Kapanış Notu</label>
                                <asp:TextBox ID="txtKapatNot" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control mb-2" MaxLength="1000" />
                                <asp:Button ID="btnKapat" runat="server" Text="Kaydı Kapat" CssClass="btn btn-success w-100" OnClick="btnKapat_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: yeniden açma --%>
                        <asp:PlaceHolder ID="phYenidenAc" runat="server">
                            <button type="button" class="btn btn-outline-warning" data-bs-toggle="collapse" data-bs-target="#frmYenidenAc">
                                <i class="fa-solid fa-rotate"></i> Yeniden Aç
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmYenidenAc">
                                <label class="form-label zorunlu" for="<%= txtYenidenAcNot.ClientID %>">Yeniden Açma Sebebi</label>
                                <asp:TextBox ID="txtYenidenAcNot" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control mb-2" MaxLength="1000" />
                                <asp:Button ID="btnYenidenAc" runat="server" Text="Yeniden Aç" CssClass="btn btn-warning w-100" OnClick="btnYenidenAc_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: iptal --%>
                        <asp:PlaceHolder ID="phIptal" runat="server">
                            <button type="button" class="btn btn-outline-secondary" data-bs-toggle="collapse" data-bs-target="#frmIptal">
                                <i class="fa-solid fa-ban"></i> Kaydı İptal Et
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmIptal">
                                <label class="form-label zorunlu" for="<%= txtIptalNot.ClientID %>">İptal Sebebi</label>
                                <asp:TextBox ID="txtIptalNot" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control mb-2" MaxLength="1000"
                                    placeholder="Ör. mükerrer kayıt, arıza değil..." />
                                <asp:Button ID="btnIptal" runat="server" Text="İptal Et" CssClass="btn btn-secondary w-100" OnClick="btnIptal_Click"
                                    data-onay="Bu arıza kaydı iptal edilecek. Emin misiniz?" />
                            </div>
                        </asp:PlaceHolder>

                        <%-- Şef: iptal edilmiş kaydı hemen kalıcı sil --%>
                        <asp:PlaceHolder ID="phKaliciSil" runat="server">
                            <asp:LinkButton ID="btnKaliciSil" runat="server" CssClass="btn btn-outline-danger" OnClick="btnKaliciSil_Click"
                                data-onay="Bu iptal edilmiş arıza kaydı ve varsa fotoğrafları kalıcı olarak silinecek. Bu işlem geri alınamaz. Devam edilsin mi?">
                                <i class="fa-solid fa-trash"></i> Kaydı Kalıcı Olarak Sil
                            </asp:LinkButton>
                        </asp:PlaceHolder>

                        <%-- Bildiren personel: ek bilgi --%>
                        <asp:PlaceHolder ID="phNotEkle" runat="server">
                            <button type="button" class="btn btn-outline-secondary" data-bs-toggle="collapse" data-bs-target="#frmNot">
                                <i class="fa-solid fa-comment-medical"></i> Ek Bilgi / Fotoğraf Ekle
                            </button>
                            <div class="collapse border rounded-3 p-3 mb-3" id="frmNot">
                                <asp:TextBox ID="txtNot" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-2" MaxLength="1000"
                                    placeholder="Arızayla ilgili eklemek istediğiniz bilgi..." />
                                <asp:FileUpload ID="fuNotFoto" runat="server" AllowMultiple="true" CssClass="form-control mb-2"
                                    accept="image/jpeg,image/png" data-foto="1" data-azami="3" data-onizleme="onizNot" />
                                <div id="onizNot" class="foto-izgara mb-2"></div>
                                <asp:Button ID="btnNotEkle" runat="server" Text="Ekle" CssClass="btn btn-lacivert w-100" OnClick="btnNotEkle_Click" />
                            </div>
                        </asp:PlaceHolder>

                        <asp:Panel ID="pnlIslemYok" runat="server" CssClass="text-muted small">
                            <i class="fa-solid fa-circle-info me-1"></i>Bu kayıt için şu anda yapabileceğiniz bir işlem yok.
                        </asp:Panel>
                    </div>
                </div>
            </asp:PlaceHolder>

            <%-- İç yazışma: şef, atanan personel ve dış danışman arasında --%>
            <asp:PlaceHolder ID="phMesaj" runat="server">
                <div class="kart mb-3">
                    <div class="kart-baslik"><h3><i class="fa-regular fa-comments me-2 text-primary"></i>İç Yazışma</h3></div>
                    <div class="kart-govde">
                        <p class="small text-muted">Yalnızca şef, atanan personel ve dış danışman görür.</p>
                        <asp:TextBox ID="txtMesaj" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control mb-2" MaxLength="1000"
                            placeholder="Mesajınızı yazın..." />
                        <asp:Button ID="btnMesaj" runat="server" Text="Gönder" CssClass="btn btn-lacivert w-100" OnClick="btnMesaj_Click" />
                    </div>
                </div>
            </asp:PlaceHolder>

            <%-- İletişim bilgileri --%>
            <asp:PlaceHolder ID="phIletisim" runat="server">
                <div class="kart mb-3">
                    <div class="kart-baslik"><h3><i class="fa-solid fa-address-book me-2 text-secondary"></i>İletişim</h3></div>
                    <div class="kart-govde small">
                        <asp:Literal ID="litIletisim" runat="server" />
                    </div>
                </div>
            </asp:PlaceHolder>

            <script>
                (function () {
                    function yildiz(listeId, etiketler) {
                        var liste = document.getElementById(listeId);
                        if (!liste) return;
                        function guncelle() {
                            var secili = liste.querySelector("input:checked");
                            var zorunlu = secili && secili.value === "COZULDU";
                            etiketler.forEach(function (id) {
                                var etiket = document.getElementById(id);
                                if (etiket) etiket.classList.toggle("zorunlu", zorunlu);
                            });
                        }
                        liste.addEventListener("change", guncelle);
                        guncelle();
                    }
                    yildiz("<%= rblSonuc.ClientID %>", ["lblSebep", "lblDetay"]);
                    yildiz("<%= rblDanismanSonuc.ClientID %>", ["lblDanismanSebep", "lblDanismanDetay"]);
                })();
            </script>
            <div class="kart kart-govde small text-muted">
                <div class="d-flex justify-content-between"><span>Oluşturma</span><strong class="text-dark"><asp:Literal ID="litOlusturma" runat="server" /></strong></div>
                <div class="d-flex justify-content-between mt-1"><span>Son güncelleme</span><strong class="text-dark"><asp:Literal ID="litSonGuncelleme" runat="server" /></strong></div>
                <div class="d-flex justify-content-between mt-1"><span>Çözüm</span><strong class="text-dark"><asp:Literal ID="litCozum" runat="server" /></strong></div>
                <div class="d-flex justify-content-between mt-1"><span>Kapanış</span><strong class="text-dark"><asp:Literal ID="litKapanis" runat="server" /></strong></div>
                <button type="button" class="btn btn-sm btn-outline-secondary w-100 mt-3" onclick="window.print()"><i class="fa-solid fa-print me-1"></i>Yazdır</button>
            </div>
        </div>
    </div>
</asp:Content>
