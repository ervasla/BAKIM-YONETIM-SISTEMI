<%@ Page Title="Arıza Bildir" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ArizaTalepFormu.aspx.cs" Inherits="BakimYonetimSistemi.ArizaTalepFormu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3">
        <div class="col-lg-8">
            <div class="kart">
                <div class="kart-baslik">
                    <h2><i class="fa-solid fa-triangle-exclamation text-danger me-2"></i>Yeni Arıza Kaydı</h2>
                    <span class="small text-muted"><span class="text-danger">*</span> zorunlu alan</span>
                </div>
                <div class="kart-govde">
                    <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger">
                        <asp:Literal ID="litHata" runat="server" />
                    </asp:Panel>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label zorunlu" for="<%= ddlBirim.ClientID %>">Arızanın Bulunduğu Birim</label>
                            <asp:DropDownList ID="ddlBirim" runat="server" CssClass="form-select" required="required" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label" for="<%= ddlEkipman.ClientID %>">Ekipman</label>
                            <asp:DropDownList ID="ddlEkipman" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label zorunlu" for="<%= ddlArizaKodu.ClientID %>">Arıza Türü</label>
                            <asp:DropDownList ID="ddlArizaKodu" runat="server" CssClass="form-select" required="required" />
                            <div class="form-check mt-1">
                                <input class="form-check-input" type="checkbox" id="chkTumArizaTurleri" />
                                <label class="form-check-label small text-muted" for="chkTumArizaTurleri">Tüm arıza türlerini göster</label>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label zorunlu d-block">Öncelik</label>
                            <asp:RadioButtonList ID="rblOncelik" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3 pt-2">
                                <asp:ListItem Value="Normal" Selected="True">&nbsp;Normal</asp:ListItem>
                                <asp:ListItem Value="Acil">&nbsp;<span class="text-danger fw-bold">Acil</span></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-12">
                            <label class="form-label zorunlu" for="<%= txtAciklama.ClientID %>">Arıza Açıklaması</label>
                            <asp:TextBox ID="txtAciklama" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"
                                MaxLength="2000" required="required" minlength="10" data-sayac="sayacAciklama"
                                placeholder="Arızayı, ne zaman başladığını ve gözlemlediğiniz belirtileri yazın..." />
                            <div id="sayacAciklama" class="form-text"></div>
                        </div>
                        <div class="col-6 col-md-4">
                            <label class="form-label" for="<%= txtArizaTarihi.ClientID %>">Arıza Tarihi</label>
                            <asp:TextBox ID="txtArizaTarihi" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>
                        <div class="col-6 col-md-4">
                            <label class="form-label" for="<%= txtArizaSaati.ClientID %>">Arıza Saati</label>
                            <asp:TextBox ID="txtArizaSaati" runat="server" TextMode="Time" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label" for="<%= txtBeklenenTarih.ClientID %>">İstenen Bakım Tarihi</label>
                            <asp:TextBox ID="txtBeklenenTarih" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>
                        <div class="col-6">
                            <label class="form-label d-block">Ekipman durdu mu?</label>
                            <asp:RadioButtonList ID="rblEkipmanDurdu" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                                <asp:ListItem Value="Evet">&nbsp;Evet</asp:ListItem>
                                <asp:ListItem Value="Hayır">&nbsp;Hayır</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-6">
                            <label class="form-label d-block">Ünite durdu mu?</label>
                            <asp:RadioButtonList ID="rblUniteDurdu" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                                <asp:ListItem Value="Evet">&nbsp;Evet</asp:ListItem>
                                <asp:ListItem Value="Hayır">&nbsp;Hayır</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="<%= fuFoto.ClientID %>">Fotoğraf <span class="text-muted fw-normal">(isteğe bağlı, en fazla 3 adet, JPG/PNG)</span></label>
                            <asp:FileUpload ID="fuFoto" runat="server" AllowMultiple="true" CssClass="form-control"
                                accept="image/jpeg,image/png" data-foto="1" data-azami="3" data-azami-mb="8" data-onizleme="fotoOnizleme" />
                            <div id="fotoOnizleme" class="foto-izgara"></div>
                            <div class="form-text"><i class="fa-solid fa-user-shield me-1"></i>Fotoğraflardaki konum bilgisi otomatik silinir. Lütfen kişilerin yüzlerinin görünmemesine dikkat edin.</div>
                        </div>
                        <div class="col-12">
                            <label class="form-label d-flex flex-wrap align-items-center" for="<%= txtKartlama.ClientID %>">
                                <span>Kartlama / Etiketleme Açıklaması</span>
                                <span id="kartlamaRozet" class="badge rounded-pill ms-2"></span>
                            </label>
                            <asp:TextBox ID="txtKartlama" runat="server" CssClass="form-control" MaxLength="500"
                                placeholder="Öncelik ve tarihe göre otomatik oluşturulur..." />
                            <div class="form-text">Öncelik (Acil/Normal), tarih ve ekipmana göre otomatik doldurulur; dilerseniz düzenleyebilirsiniz.</div>
                        </div>
                    </div>

                    <div class="d-flex gap-2 mt-4">
                        <asp:Button ID="btnGonder" runat="server" Text="Arıza Kaydını Gönder" CssClass="btn btn-vurgu px-4 py-2"
                            OnClick="btnGonder_Click" data-tek-tik="1" />
                        <a class="btn btn-outline-secondary py-2" href="<%= ResolveUrl("~/Anasayfa") %>">Vazgeç</a>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="kart kart-govde">
                <h3 class="h6 fw-bold"><i class="fa-solid fa-circle-info text-primary me-2"></i>Kaydınızdan sonra ne olur?</h3>
                <ol class="small text-muted ps-3 mb-0">
                    <li class="mb-2">Kayıt bakım onarım ekibinin <strong>Gelen Arızalar</strong> listesine düşer.</li>
                    <li class="mb-2">Bir bakım personeli kaydı üstlenir veya şef tarafından atanır.</li>
                    <li class="mb-2">Personel ilk kontrolü yapar ve arıza sebebini yazarak <strong>çözüldü</strong> ya da <strong>devam ediyor</strong> bildirir.</li>
                    <li class="mb-2">İçeride çözülemeyen arızalar şef tarafından <strong>dış danışmana</strong> aktarılır.</li>
                    <li>Her adımda <i class="fa-regular fa-bell"></i> bildirim alırsınız; durumu <strong>Bildirdiğim Arızalar</strong> ekranından takip edebilirsiniz.</li>
                </ol>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="SayfaScript" runat="server">
    <script>
        (function () {
            var ddlBirim = document.getElementById('<%= ddlBirim.ClientID %>');
            var ddlEkipman = document.getElementById('<%= ddlEkipman.ClientID %>');
            if (!ddlBirim || !ddlEkipman) return;

            var bosMetin = ddlEkipman.options.length > 0 ? ddlEkipman.options[0].text : '-- Ekipman bağımsız / Genel alan --';
            var tumEkipmanlar = [];
            for (var i = 0; i < ddlEkipman.options.length; i++) {
                var o = ddlEkipman.options[i];
                if (!o.value) continue;
                tumEkipmanlar.push({
                    value: o.value,
                    text: o.text,
                    birim: o.getAttribute('data-birim') || ''
                });
            }

            // [FRONTEND - DİNAMİK JS] Seçilen birime göre yalnızca o birime ait ekipmanları listeler
            function filtrele() {
                var birimId = ddlBirim.value;
                var onceki = ddlEkipman.value;

                ddlEkipman.innerHTML = '';
                ddlEkipman.add(new Option(bosMetin, ''));

                if (!birimId) return;

                var seciliKaldi = false;
                for (var j = 0; j < tumEkipmanlar.length; j++) {
                    var ek = tumEkipmanlar[j];
                    if (ek.birim === birimId || ek.birim === '') {
                        ddlEkipman.add(new Option(ek.text, ek.value));
                        if (ek.value === onceki) seciliKaldi = true;
                    }
                }
                if (seciliKaldi) ddlEkipman.value = onceki;
            }

            ddlBirim.addEventListener('change', filtrele);
            filtrele();

            // Ekipmana / birime göre yumuşak Arıza Türü filtresi
            var ddlArizaKodu = document.getElementById('<%= ddlArizaKodu.ClientID %>');
            var chkTumAriza = document.getElementById('chkTumArizaTurleri');
            if (ddlArizaKodu) {
                var arizaBosMetin = ddlArizaKodu.options.length > 0 ? ddlArizaKodu.options[0].text : 'Arıza türü seçiniz';
                var tumArizalar = [];
                for (var a = 0; a < ddlArizaKodu.options.length; a++) {
                    var ao = ddlArizaKodu.options[a];
                    if (!ao.value) continue;
                    tumArizalar.push({
                        value: ao.value,
                        text: ao.text,
                        kod: (ao.getAttribute('data-kod') || ao.text.split(' - ')[0] || '').trim().toUpperCase()
                    });
                }

                var bilinenKodlar = { 'MEK-01': 1, 'ELK-01': 1, 'HID-01': 1, 'PNM-01': 1, 'OTM-01': 1, 'YAZ-01': 1, 'BIN-01': 1, 'AK-101': 1, 'AK-102': 1 };
                var tamKodKurallari = {
                    'EKP-001': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102'],
                    'EKP-002': ['ELK-01', 'OTM-01', 'YAZ-01', 'AK-102'],
                    'EKP-003': ['MEK-01', 'ELK-01', 'AK-101', 'BIN-01'],
                    'EKP-006': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'BIN-01']
                };
                var ekipmanKurallari = {
                    'PRS': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102'],
                    'CNC': ['MEK-01', 'ELK-01', 'HID-01', 'OTM-01', 'YAZ-01', 'AK-101', 'AK-102'],
                    'KMP': ['MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'PNM-01'],
                    'KNV': ['MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102'],
                    'MTP': ['MEK-01', 'ELK-01', 'AK-101'],
                    'BHR': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'BIN-01'],
                    'DPO': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'BIN-01'],
                    'YKM': ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'BIN-01'],
                    'TRF': ['ELK-01', 'OTM-01', 'AK-101', 'AK-102'],
                    'JEN': ['ELK-01', 'MEK-01', 'OTM-01', 'AK-101', 'AK-102'],
                    'SRV': ['YAZ-01', 'ELK-01', 'OTM-01', 'MEK-01'],
                    'YAZ': ['YAZ-01', 'ELK-01', 'OTM-01', 'MEK-01'],
                    'KMR': ['YAZ-01', 'ELK-01', 'OTM-01', 'MEK-01', 'AK-102'],
                    'OLC': ['ELK-01', 'OTM-01', 'YAZ-01', 'MEK-01', 'AK-102'],
                    'KLM': ['ELK-01', 'MEK-01', 'BIN-01', 'AK-102'],
                    'TRN': ['ELK-01', 'MEK-01', 'OTM-01', 'YAZ-01', 'AK-102'],
                    'AYD': ['ELK-01', 'BIN-01'],
                    'TES': ['BIN-01', 'HID-01', 'MEK-01']
                };

                function izinliKodlar() {
                    if (chkTumAriza && chkTumAriza.checked) return null;

                    if (ddlEkipman && ddlEkipman.value) {
                        var ekText = ddlEkipman.options[ddlEkipman.selectedIndex].text || '';
                        var ekParca = ekText.split(' - ')[0].trim().toUpperCase();
                        if (tamKodKurallari[ekParca]) return tamKodKurallari[ekParca];

                        var prefix = ekParca.split('-')[0].trim();
                        if (ekipmanKurallari[prefix]) return ekipmanKurallari[prefix];

                        var ekAd = ekText.toLocaleLowerCase('tr-TR');
                        if (ekAd.indexOf('plc') >= 0 || ekAd.indexOf('pano') >= 0)
                            return ['ELK-01', 'OTM-01', 'YAZ-01', 'AK-102'];
                        if (ekAd.indexOf('fan') >= 0)
                            return ['MEK-01', 'ELK-01', 'AK-101', 'BIN-01'];
                        if (ekAd.indexOf('hidrolik') >= 0 || ekAd.indexOf('pompa') >= 0 || ekAd.indexOf('kazan') >= 0)
                            return ['HID-01', 'MEK-01', 'ELK-01', 'OTM-01', 'AK-101', 'AK-102', 'BIN-01'];
                        if (ekAd.indexOf('matkap') >= 0)
                            return ['MEK-01', 'ELK-01', 'AK-101'];
                    }

                    if (ddlBirim && ddlBirim.value) {
                        var bAd = (ddlBirim.options[ddlBirim.selectedIndex].text || '').toLocaleLowerCase('tr-TR');
                        if (bAd.indexOf('bilgi') >= 0) return ['YAZ-01', 'ELK-01', 'OTM-01', 'BIN-01', 'MEK-01'];
                        if (bAd.indexOf('kalite') >= 0) return ['BIN-01', 'ELK-01', 'OTM-01', 'YAZ-01', 'MEK-01', 'AK-102'];
                        if (bAd.indexOf('idari') >= 0) return ['BIN-01', 'ELK-01', 'MEK-01'];
                        if (bAd.indexOf('elektrik') >= 0) return ['ELK-01', 'OTM-01', 'MEK-01', 'BIN-01', 'AK-101', 'AK-102'];
                        return ['MEK-01', 'ELK-01', 'HID-01', 'PNM-01', 'OTM-01', 'BIN-01', 'AK-101', 'AK-102'];
                    }
                    return null;
                }

                // [FRONTEND - DİNAMİK JS] Seçilen ekipman/birime göre uygun arıza türlerini filtreler
                function arizaTurleriniFiltrele() {
                    var izinli = izinliKodlar();
                    var onceki = ddlArizaKodu.value;
                    ddlArizaKodu.innerHTML = '';
                    ddlArizaKodu.add(new Option(arizaBosMetin, ''));

                    var kaldi = false;
                    for (var k = 0; k < tumArizalar.length; k++) {
                        var ar = tumArizalar[k];
                        if (!izinli || !bilinenKodlar[ar.kod] || izinli.indexOf(ar.kod) >= 0) {
                            ddlArizaKodu.add(new Option(ar.text, ar.value));
                            if (ar.value === onceki) kaldi = true;
                        }
                    }
                    if (kaldi) ddlArizaKodu.value = onceki;
                }

                ddlBirim.addEventListener('change', arizaTurleriniFiltrele);
                ddlEkipman.addEventListener('change', arizaTurleriniFiltrele);
                if (chkTumAriza) chkTumAriza.addEventListener('change', arizaTurleriniFiltrele);
                arizaTurleriniFiltrele();
            }

            // Öncelik + Tarihe göre otomatik Kartlama / Etiketleme ve görsel rozet
            var txtKartlama = document.getElementById('<%= txtKartlama.ClientID %>');
            var kartlamaRozet = document.getElementById('kartlamaRozet');
            var rblOncelik = document.getElementById('<%= rblOncelik.ClientID %>');
            var rblEkipmanDurdu = document.getElementById('<%= rblEkipmanDurdu.ClientID %>');
            var txtTarih = document.getElementById('<%= txtArizaTarihi.ClientID %>');
            var txtSaat = document.getElementById('<%= txtArizaSaati.ClientID %>');

            if (txtKartlama && kartlamaRozet) {
                var elleDegisti = txtKartlama.value.trim().length > 0;
                txtKartlama.addEventListener('input', function () {
                    elleDegisti = txtKartlama.value.trim().length > 0;
                });

                function seciliRadio(kapsayici) {
                    if (!kapsayici) return '';
                    var inp = kapsayici.querySelector('input[type="radio"]:checked');
                    return inp ? inp.value : '';
                }

                function tarihFormatla(val) {
                    if (!val) return '';
                    var p = val.split('-');
                    return p.length === 3 ? (p[2] + '.' + p[1] + '.' + p[0]) : val;
                }

                // [FRONTEND - DİNAMİK JS] Öncelik (Acil/Normal) ve tarihe göre Kırmızı/Sarı Etiket üretir
                function kartlamaGuncelle() {
                    var oncelik = seciliRadio(rblOncelik) || 'Normal';
                    var acil = oncelik === 'Acil';
                    var durdu = seciliRadio(rblEkipmanDurdu) === 'Evet';
                    var tarih = tarihFormatla(txtTarih ? txtTarih.value : '');
                    var saat = txtSaat ? txtSaat.value : '';
                    var zaman = [tarih, saat].filter(Boolean).join(' ');

                    if (acil) {
                        kartlamaRozet.className = 'badge rounded-pill bg-danger text-white ms-2';
                        kartlamaRozet.textContent = 'KIRMIZI ETİKET' + (tarih ? ' • ' + tarih : '');
                    } else {
                        kartlamaRozet.className = 'badge rounded-pill bg-warning text-dark ms-2';
                        kartlamaRozet.textContent = 'SARI ETİKET' + (tarih ? ' • ' + tarih : '');
                    }

                    if (elleDegisti) return;

                    var etiket = acil
                        ? (durdu ? '[KIRMIZI ETİKET - ÇALIŞTIRILMAZ]' : '[KIRMIZI ETİKET]')
                        : '[SARI ETİKET]';

                    var parcalar = [etiket];
                    if (zaman) parcalar.push(zaman);

                    if (ddlEkipman && ddlEkipman.value) {
                        parcalar.push(ddlEkipman.options[ddlEkipman.selectedIndex].text);
                    } else if (ddlBirim && ddlBirim.value) {
                        parcalar.push(ddlBirim.options[ddlBirim.selectedIndex].text + ' (Genel Alan)');
                    }

                    if (ddlArizaKodu && ddlArizaKodu.value) {
                        parcalar.push(ddlArizaKodu.options[ddlArizaKodu.selectedIndex].text);
                    }

                    txtKartlama.value = parcalar.join(' | ');
                }

                [ddlBirim, ddlEkipman, ddlArizaKodu, rblOncelik, rblEkipmanDurdu].forEach(function (el) {
                    if (el) el.addEventListener('change', kartlamaGuncelle);
                });
                [txtTarih, txtSaat].forEach(function (el) {
                    if (el) {
                        el.addEventListener('change', kartlamaGuncelle);
                        el.addEventListener('input', kartlamaGuncelle);
                    }
                });
                kartlamaGuncelle();
            }
        })();
    </script>
</asp:Content>
