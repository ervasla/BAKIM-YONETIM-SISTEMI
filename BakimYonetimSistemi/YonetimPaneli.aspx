<%@ Page Title="Yönetim Paneli" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="YonetimPaneli.aspx.cs" Inherits="BakimYonetimSistemi.YonetimPaneli" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3 mb-3">
        <div class="col-6 col-lg-4 col-xxl-2">
            <a class="istatistik" href="<%= ResolveUrl("~/GelenArizalar") %>">
                <span class="ikon ikon-mavi"><i class="fa-solid fa-inbox"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litAtanmayiBekleyen" runat="server" /></span><span class="etiket">Atanmayı Bekleyen</span></span>
            </a>
        </div>
        <div class="col-6 col-lg-4 col-xxl-2">
            <a class="istatistik" href="<%= ResolveUrl("~/ArizaTakipListesi") %>">
                <span class="ikon ikon-kirmizi"><i class="fa-solid fa-bolt"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litAcil" runat="server" /></span><span class="etiket">Açık Acil Arıza</span></span>
            </a>
        </div>
        <div class="col-6 col-lg-4 col-xxl-2">
            <a class="istatistik" href="<%= ResolveUrl("~/ArizaTakipListesi") %>">
                <span class="ikon ikon-sari"><i class="fa-solid fa-screwdriver-wrench"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litDevamEden" runat="server" /></span><span class="etiket">Üzerinde Çalışılan</span></span>
            </a>
        </div>
        <div class="col-6 col-lg-4 col-xxl-2">
            <a class="istatistik" href="<%= ResolveUrl("~/ArizaTakipListesi") %>">
                <span class="ikon ikon-mor"><i class="fa-solid fa-handshake"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litDanismanda" runat="server" /></span><span class="etiket">Dış Danışmanda</span></span>
            </a>
        </div>
        <div class="col-6 col-lg-4 col-xxl-2">
            <a class="istatistik" href="<%= ResolveUrl("~/ArizaTakipListesi") %>">
                <span class="ikon ikon-yesil"><i class="fa-solid fa-circle-check"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litOnayBekleyen" runat="server" /></span><span class="etiket">Kapatma Onayı Bekleyen</span></span>
            </a>
        </div>
        <div class="col-6 col-lg-4 col-xxl-2">
            <div class="istatistik">
                <span class="ikon ikon-gri"><i class="fa-solid fa-box-archive"></i></span>
                <span><span class="deger d-block"><asp:Literal ID="litBuAyKapatilan" runat="server" /></span><span class="etiket">Bu Ay Kapatılan</span></span>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-3">
        <div class="col-lg-8">
            <div class="kart h-100">
                <div class="kart-baslik"><h2><i class="fa-solid fa-chart-column me-2 text-secondary"></i>Son 7 Günde Açılan Arızalar</h2></div>
                <div class="kart-govde">
                    <div class="gun-grafigi"><asp:Literal ID="litGunGrafigi" runat="server" /></div>
                </div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="kart h-100">
                <div class="kart-baslik"><h2><i class="fa-solid fa-stopwatch me-2 text-secondary"></i>Ortalama Çözüm Süresi</h2></div>
                <div class="kart-govde">
                    <div class="display-6 fw-bold"><asp:Literal ID="litOrtalamaSure" runat="server" /></div>
                    <p class="text-muted small mb-0 mt-2">Arıza bildiriminden çözüm bildirimine kadar geçen ortalama süre (tüm zamanlar).</p>
                    <hr />
                    <div class="d-flex justify-content-between small">
                        <span class="text-muted">Toplam kayıt</span><strong><asp:Literal ID="litToplamKayit" runat="server" /></strong>
                    </div>
                    <div class="d-flex justify-content-between small mt-1">
                        <span class="text-muted">Çözülen / kapatılan</span><strong><asp:Literal ID="litCozulenToplam" runat="server" /></strong>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-3">
        <div class="col-lg-7">
            <div class="kart h-100">
                <div class="kart-baslik">
                    <h2><i class="fa-solid fa-triangle-exclamation me-2 text-danger"></i>Dikkat Gerektirenler</h2>
                    <span class="small text-muted">Acil veya 24 saattir atanmamış</span>
                </div>
                <div class="kart-govde">
                    <asp:Literal ID="litDikkat" runat="server" />
                </div>
            </div>
        </div>
        <div class="col-lg-5">
            <div class="kart h-100">
                <div class="kart-baslik"><h2><i class="fa-solid fa-chart-bar me-2 text-secondary"></i>Duruma Göre Dağılım</h2></div>
                <div class="kart-govde">
                    <asp:Literal ID="litDurumDagilimi" runat="server" />
                </div>
            </div>
        </div>
    </div>

    <div class="row g-3">
        <div class="col-lg-7">
            <div class="kart h-100">
                <div class="kart-baslik"><h2><i class="fa-solid fa-users-gear me-2 text-secondary"></i>Personel İş Yükü</h2></div>
                <asp:Literal ID="litPersonel" runat="server" />
            </div>
        </div>
        <div class="col-lg-5">
            <div class="kart h-100">
                <div class="kart-baslik"><h2><i class="fa-solid fa-building me-2 text-secondary"></i>En Çok Arıza Bildiren Birimler</h2></div>
                <div class="kart-govde">
                    <asp:Literal ID="litBirimler" runat="server" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
