<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Anasayfa.aspx.cs" Inherits="BakimYonetimSistemi.Anasayfa" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#0f172a" />
    <meta name="robots" content="noindex, nofollow" />
    <title>Bakım Yönetim Portalı</title>
    <link rel="icon" href="~/favicon.ico" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Arial, sans-serif;
        }

        body, html {
            background-color: #0f172a;
            color: #333;
            height: 100%;
            overflow-x: hidden;
        }

        /* --- HEADER --- */
        .top-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 12px 4%;
            background: #ffffff;
            border-bottom: 3px solid #e53935;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            height: 70px;
            position: relative;
            z-index: 50;
        }

        .header-left {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .logo-box {
            display: flex;
            align-items: center;
            gap: 12px;
            text-decoration: none;
        }

        .logo-circle {
            width: 44px;
            height: 44px;
            background: #1a2a3a;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #e53935;
            font-size: 20px;
            font-weight: bold;
        }

        .logo-text {
            color: #111;
            font-size: 19px;
            font-weight: 800;
            letter-spacing: 0.5px;
        }

        .logo-subtext {
            font-size: 10px;
            color: #d32f2f;
            display: block;
            font-weight: 700;
        }

        .nav-menu {
            display: flex;
            gap: 18px;
            list-style: none;
            align-items: center;
        }

        .nav-menu a, .nav-menu summary {
            text-decoration: none;
            color: #2c3e50;
            font-weight: 700;
            font-size: 13px;
            text-transform: uppercase;
            padding: 8px 12px;
            border-radius: 4px;
            transition: all 0.2s ease;
            display: flex;
            align-items: center;
            gap: 6px;
            cursor: pointer;
            white-space: nowrap;
        }

        .nav-menu a:hover, .nav-menu summary:hover {
            background-color: #f0f4f8;
            color: #e53935;
        }

        .bildirim-sayaci {
            background: #e53935;
            color: #fff;
            border-radius: 10px;
            padding: 1px 6px;
            font-size: 11px;
        }

        /* Tüm menü açılır listesi */
        .tum-menu { position: relative; }
        .tum-menu summary { list-style: none; }
        .tum-menu summary::-webkit-details-marker { display: none; }
        .tum-menu-liste {
            position: absolute;
            right: 0;
            top: calc(100% + 8px);
            background: #fff;
            border: 1px solid #e2e8f0;
            border-top: 3px solid #e53935;
            border-radius: 8px;
            box-shadow: 0 10px 25px rgba(0,0,0,0.15);
            min-width: 240px;
            padding: 8px;
            max-height: 70vh;
            overflow-y: auto;
        }
        .tum-menu-liste .grup {
            font-size: 10px;
            font-weight: 800;
            color: #94a3b8;
            letter-spacing: 1px;
            padding: 8px 12px 4px;
            text-transform: uppercase;
        }
        .tum-menu-liste a { text-transform: none; font-weight: 600; }

        /* --- ORTA ALAN --- */
        .main-container {
            max-width: 100%;
            height: calc(100vh - 70px);
            padding: 20px 2%;
            display: grid;
            grid-template-columns: 400px 1fr;
            gap: 20px;
        }

        .news-box {
            background-color: #ffffff;
            border-radius: 12px;
            padding: 18px;
            color: #1e293b;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            height: fit-content;
            max-height: 100%;
            overflow-y: auto;
            border: 1px solid #f87171;
        }

        .news-box-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            padding-bottom: 10px;
            margin-bottom: 12px;
            border-bottom: 1px solid #fee2e2;
        }

        .news-box-title {
            font-size: 14px;
            color: #dc2626;
            display: flex;
            align-items: center;
            gap: 6px;
            margin: 0;
            font-weight: 700;
        }

        .acil-sayac {
            background: #fee2e2;
            color: #b91c1c;
            border: 1px solid #fca5a5;
            border-radius: 999px;
            padding: 1px 8px;
            font-size: 11px;
            font-weight: 800;
        }

        .acil-card {
            background: #ffffff !important;
            border: 1px solid #e2e8f0;
            border-left: 4px solid #dc2626 !important;
            padding: 11px 12px;
            border-radius: 8px;
            margin-bottom: 10px;
            display: flex;
            flex-direction: column;
            gap: 8px;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.04);
            text-decoration: none;
            color: #1e293b;
            transition: box-shadow 0.15s ease, border-color 0.15s ease;
        }

        .acil-card:last-of-type { margin-bottom: 0; }

        a.acil-card:hover {
            box-shadow: 0 4px 12px rgba(220, 38, 38, 0.15);
            border-color: #fca5a5;
        }

        .acil-ust {
            display: flex;
            align-items: center;
            gap: 6px;
            flex-wrap: wrap;
        }

        .acil-ikon {
            color: #dc2626;
            font-size: 14px;
            --fa-beat-scale: 1.25;
            flex-shrink: 0;
        }

        .talep-no-badge {
            background-color: #ef4444;
            color: #ffffff;
            padding: 2px 7px;
            border-radius: 4px;
            font-weight: 800;
            font-size: 11px;
            white-space: nowrap;
        }

        .birim-rozet {
            background-color: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
            padding: 2px 6px;
            border-radius: 4px;
            font-weight: 600;
            font-size: 11px;
        }

        .durum-rozet {
            display: inline-flex;
            align-items: center;
            padding: 2px 7px;
            border-radius: 999px;
            font-size: 10.5px;
            font-weight: 700;
            white-space: nowrap;
        }
        .durum-acik { background: #dbeafe; color: #1e40af; }
        .durum-atandi { background: #e0e7ff; color: #3730a3; }
        .durum-inceleniyor { background: #fef3c7; color: #92400e; }
        .durum-devam { background: #ffedd5; color: #9a3412; }
        .durum-danisman { background: #ede9fe; color: #5b21b6; }
        .durum-cozuldu { background: #dcfce7; color: #166534; }
        .durum-kapatildi { background: #e2e8f0; color: #334155; }
        .durum-iptal { background: #f1f5f9; color: #64748b; }

        .acil-zaman {
            font-size: 11px;
            color: #64748b;
            font-weight: 600;
            margin-left: auto;
            white-space: nowrap;
        }

        .acil-detay-kutu {
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 6px;
            padding: 7px 9px;
            display: flex;
            flex-direction: column;
            gap: 4px;
            font-size: 12px;
        }

        .acil-detay-satir {
            display: flex;
            align-items: baseline;
            gap: 6px;
            color: #1e293b;
            line-height: 1.35;
            min-width: 0;
        }

        .acil-detay-satir i {
            width: 13px;
            text-align: center;
            color: #64748b;
            font-size: 11px;
            flex-shrink: 0;
        }

        .acil-detay-satir strong {
            color: #475569;
            font-weight: 700;
        }

        .acil-konum, .acil-soluk {
            color: #64748b;
            font-weight: 500;
        }

        .acil-uyarilar {
            display: flex;
            flex-wrap: wrap;
            gap: 5px;
            margin-top: 2px;
        }

        .acil-uyari-rozet {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            background: #fee2e2;
            color: #b91c1c;
            border: 1px solid #fca5a5;
            border-radius: 4px;
            padding: 1px 6px;
            font-size: 10.5px;
            font-weight: 700;
        }

        .acil-kartlama-rozet {
            display: inline-flex;
            align-items: center;
            gap: 4px;
            background: #fef3c7;
            color: #92400e;
            border: 1px solid #fcd34d;
            border-radius: 4px;
            padding: 1px 6px;
            font-size: 10.5px;
            font-weight: 600;
        }

        .acil-aciklama {
            font-size: 12.5px;
            color: #334155;
            font-weight: 500;
            line-height: 1.4;
            overflow-wrap: anywhere;
        }

        .acil-meta {
            display: flex;
            flex-wrap: wrap;
            gap: 4px 12px;
            font-size: 11px;
            color: #64748b;
            border-top: 1px dashed #e2e8f0;
            padding-top: 6px;
        }

        .acil-meta span {
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }

        .acil-atanmadi {
            color: #b45309;
            font-weight: 600;
        }

        /* Sağ kolon: üstte slayt (kalan yüksekliği alır), altta özet sayaçları */
        .sag-kolon {
            display: flex;
            flex-direction: column;
            gap: 16px;
            min-height: 0;
        }

        .ozet-kartlar {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 16px;
        }

        .ozet-kart {
            background: #ffffff;
            border-radius: 12px;
            padding: 14px 16px;
            display: flex;
            align-items: center;
            gap: 14px;
            text-decoration: none;
            color: #1e293b;
            border-bottom: 4px solid var(--renk);
            box-shadow: 0 4px 15px rgba(0,0,0,0.08);
            transition: transform 0.15s ease, box-shadow 0.15s ease;
        }

        .ozet-kart:hover { transform: translateY(-2px); box-shadow: 0 8px 20px rgba(0,0,0,0.18); }

        .ozet-kart i {
            width: 42px;
            height: 42px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 18px;
            flex-shrink: 0;
            color: var(--renk);
            background: var(--zemin);
        }

        .ozet-kart b { display: block; font-size: 24px; line-height: 1.1; font-weight: 800; }
        .ozet-kart span { font-size: 12px; color: #64748b; font-weight: 600; }

        .ozet-kart.mavi    { --renk: #2563eb; --zemin: #dbeafe; }
        .ozet-kart.turuncu { --renk: #ea580c; --zemin: #ffedd5; }
        .ozet-kart.sari    { --renk: #ca8a04; --zemin: #fef9c3; }
        .ozet-kart.yesil   { --renk: #16a34a; --zemin: #dcfce7; }

        .slider-container {
            position: relative;
            width: 100%;
            flex: 1;
            min-height: 0;
            border-radius: 12px;
            overflow: hidden;
            box-shadow: 0 10px 25px rgba(0,0,0,0.3);
            background-color: #0f172a;
        }

        .slide {
            position: absolute;
            width: 100%;
            height: 100%;
            opacity: 0;
            transition: opacity 0.8s ease-in-out;
        }

        .slide.active { opacity: 1; }

        .slide img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }

        .slide-overlay {
            position: absolute;
            bottom: 0; left: 0; right: 0;
            padding: 25px;
            background: linear-gradient(transparent, rgba(0, 0, 0, 0.85));
            color: white;
            font-weight: bold;
            font-size: 18px;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .slider-dots {
            position: absolute;
            bottom: 20px;
            right: 25px;
            display: flex;
            gap: 6px;
            z-index: 10;
        }

        .dot {
            width: 8px;
            height: 8px;
            background-color: rgba(255,255,255,0.5);
            border-radius: 50%;
            cursor: pointer;
            transition: background 0.3s, width 0.3s;
        }

        .dot.active {
            background-color: #e53935;
            width: 22px;
            border-radius: 10px;
        }

        /* --- TELEFON / TABLET UYUMU --- */
        .menu-dugmesi { display: none; }

        @media (max-width: 1100px) {
            .nav-menu .uzun { display: none; }
            .main-container { grid-template-columns: 340px 1fr; }
            .ozet-kartlar { gap: 10px; }
            .ozet-kart { padding: 10px 12px; gap: 10px; }
            .ozet-kart i { width: 34px; height: 34px; font-size: 15px; }
            .ozet-kart b { font-size: 20px; }
        }

        @media (max-width: 900px) {
            .ozet-kartlar { grid-template-columns: repeat(2, 1fr); }
        }

        /* Dar pencerelerde yalnızca üst menü sadeleşir; fotoğraf ve acil kutusu düzeni eskisi gibi kalır */
        @media (max-width: 900px) {
            .top-header { padding: 10px 14px; }
            .logo-text { font-size: 15px; }
            .nav-menu .kisa { display: none; }
        }

        /* Yalnızca telefon genişliğinde alt alta dizilir */
        @media (max-width: 600px) {
            .top-header { height: 64px; }
            .main-container {
                height: auto;
                grid-template-columns: 1fr;
                padding: 14px;
                gap: 14px;
            }
            .sag-kolon { order: -1; gap: 14px; }
            .slider-container { flex: none; height: 56vw; min-height: 220px; }
            .slide-overlay { font-size: 14px; padding: 16px; }
            .slider-dots { bottom: 12px; right: 14px; gap: 4px; }
            .dot { width: 6px; height: 6px; }
            .dot.active { width: 16px; }
            .news-box { max-height: none; }
        }

        @media (max-width: 480px) {
            .logo-subtext { display: none; }
            .nav-menu { gap: 4px; }
            .nav-menu a, .nav-menu summary { padding: 8px; }
            .nav-menu .metin { display: none; }
            .ust-profil-metin { display: none; }
        }

        .ust-profil {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 4px 10px 4px 5px !important;
            border: 1px solid #e2e8f0;
            border-radius: 999px;
            background: #f8fafc;
            text-decoration: none;
            transition: background .15s, border-color .15s;
        }
        .ust-profil:hover {
            background: #eef2ff;
            border-color: #cbd5e1;
        }
        .ust-profil-avatar {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            background: #0f172a;
            color: #ffffff;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            font-size: 11px;
            font-weight: 700;
            letter-spacing: 0.4px;
            flex-shrink: 0;
        }
        .ust-profil-metin {
            display: flex;
            flex-direction: column;
            line-height: 1.15;
            text-align: left;
        }
        .ust-profil-ad {
            font-size: 12px;
            font-weight: 700;
            color: #0f172a;
            white-space: nowrap;
        }
        .ust-profil-rol {
            font-size: 10.5px;
            font-weight: 600;
            color: #64748b;
            white-space: nowrap;
        }
        @media (max-width: 900px) {
            .ust-profil-metin { display: none; }
            .ust-profil { padding: 4px !important; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" style="height: 100%;">

        <!-- HEADER -->
        <header class="top-header">
            <div class="header-left">
                <a href="<%= ResolveUrl("~/Anasayfa") %>" class="logo-box">
                    <div class="logo-circle"><i class="fa-solid fa-bolt"></i></div>
                    <div>
                        <span class="logo-text">BAKIM YÖNETİM SİSTEMİ</span>
                        <span class="logo-subtext">SAHA &amp; BAKIM PORTALI</span>
                    </div>
                </a>
            </div>

            <!-- Üst Menü (kullanıcının rolüne göre) -->
            <ul class="nav-menu">
                <asp:Literal ID="litHizliMenu" runat="server" />
                <li>
                    <a href="<%= ResolveUrl("~/Bildirimler") %>" title="Bildirimler">
                        <i class="fa-regular fa-bell"></i><span class="metin uzun">BİLDİRİMLER</span>
                        <asp:Literal ID="litBildirimSayaci" runat="server" />
                    </a>
                </li>
                <li>
                    <details class="tum-menu">
                        <summary title="Tüm menü"><i class="fa-solid fa-bars"></i><span class="metin">MENÜ</span></summary>
                        <div class="tum-menu-liste">
                            <asp:Literal ID="litTumMenu" runat="server" />
                            <div class="grup">Hesabım</div>
                            <a href="<%= ResolveUrl("~/Profil") %>"><i class="fa-solid fa-user"></i> Profilim (<asp:Literal ID="litKullanici" runat="server" />)</a>
                            <asp:LinkButton ID="btnCikis" runat="server" OnClick="btnCikis_Click" style="color: #dc2626 !important; text-decoration: none;">
                                <i class="fa-solid fa-right-from-bracket"></i> Çıkış Yap
                            </asp:LinkButton>
                        </div>
                    </details>
                </li>
                <li>
                    <a href="<%= ResolveUrl("~/Profil") %>" class="ust-profil" title="Profilim">
                        <span class="ust-profil-avatar"><asp:Literal ID="litProfilBasharf" runat="server" /></span>
                        <span class="ust-profil-metin">
                            <span class="ust-profil-ad"><asp:Literal ID="litProfilAdSoyad" runat="server" /></span>
                            <span class="ust-profil-rol"><asp:Literal ID="litProfilRol" runat="server" /></span>
                        </span>
                    </a>
                </li>
            </ul>
        </header>

        <!-- ORTA ALAN -->
        <div class="main-container">

            <!-- SOL KISIM: KÜÇÜK ACİL ARIZA BİLDİRİM KUTUSU -->
            <div class="news-box" id="acilKutusu">
                <div class="news-box-header">
                    <h2 class="news-box-title">
                        <i class="fa-solid fa-triangle-exclamation fa-beat"></i> ACİL BİLDİRİMLER
                    </h2>
                    <% if (AcilSayisi > 0) { %>
                        <span class="acil-sayac" title="Aktif acil bildirim sayısı"><%= AcilSayisi %></span>
                    <% } %>
                </div>

                <asp:Repeater ID="rptAcilArizalar" runat="server">
                    <ItemTemplate>
                        <%# KartAc(Eval("IS_TALEBI_ID")) %>
                            <div class="acil-ust">
                                <i class="fa-solid fa-circle-exclamation fa-beat acil-ikon"></i>
                                <span class="talep-no-badge">#<%# Bicim.Html(Eval("IS_TALEP_NO")) %></span>
                                <%# Eval("BIRIM_ADI") != DBNull.Value ? "<span class=\"birim-rozet\">" + Bicim.Html(Eval("BIRIM_ADI")) + "</span>" : "" %>
                                <%# Bicim.Durum(Eval("DURUM")) %>
                                <span class="acil-zaman" title="Bildirim zamanı"><%# Bicim.TarihSaat(Eval("OLUSTURMA_TARIHI")) %></span>
                            </div>

                            <div class="acil-detay-kutu">
                                <div class="acil-detay-satir">
                                    <i class="fa-solid fa-gear"></i>
                                    <span><strong>Ekipman:</strong> <%# EkipmanBilgisi(Eval("Ekipman_kodu"), Eval("Ekipman_adi"), Eval("EKIPMAN_KONUM")) %></span>
                                </div>
                                <div class="acil-detay-satir">
                                    <i class="fa-solid fa-wrench"></i>
                                    <span><strong>Arıza Türü:</strong> <%# ArizaBilgisi(Eval("Ariza_kodu"), Eval("Ariza_adi")) %></span>
                                </div>
                                <%# DurmaVeKartlamaRozetleri(Eval("EKIPMAN_DURUMU"), Eval("UNITE_DURUMU"), Eval("KARTLAMA_ACIKLAMASI")) %>
                            </div>

                            <div class="acil-aciklama"><%# Bicim.Kisalt(Eval("ACIKLAMA"), 160) %></div>

                            <div class="acil-meta">
                                <span title="Bildiren personel"><i class="fa-regular fa-user"></i> <%# Bicim.BosIse(Eval("OLUSTURAN_ADI")) %></span>
                                <%# AtananBilgisi(Eval("ATANAN_ADI")) %>
                                <%# ArizaZamaniBilgisi(Eval("TALEP_TARIHI"), Eval("TALEP_SAATI")) %>
                            </div>
                        <%# BaglantiVar ? "</a>" : "</div>" %>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Panel ID="pnlAcilYok" runat="server" Visible="false" Style="text-align: center; padding: 20px 5px; color: #4ade80;">
                    <i class="fa-solid fa-circle-check" style="font-size: 24px; margin-bottom: 8px;"></i>
                    <p style="font-size: 11px; font-weight: 600;">Aktif acil bildirim bulunmamaktadır.</p>
                </asp:Panel>
            </div>

            <!-- SAĞ KISIM: SLIDER + ÖZET SAYAÇLARI -->
            <div class="sag-kolon">
            <div class="slider-container" id="slider">
                <div class="slide active"><img src="images/santral1.jpg" alt="Santral 1" /><div class="slide-overlay"><i class="fa-solid fa-industry"></i> Termik Santral Saha Operasyonları</div></div>
                <div class="slide"><img src="images/santral2.jpg" alt="Santral 2" /><div class="slide-overlay"><i class="fa-solid fa-water"></i> Hidroelektrik Santrallerimiz (HES)</div></div>
                <div class="slide"><img src="images/santral3.jpg" alt="Santral 3" /><div class="slide-overlay"><i class="fa-solid fa-wind"></i> Rüzgar Enerji Santralleri (RES)</div></div>
                <div class="slide"><img src="images/santral4.jpg" alt="Santral 4" /><div class="slide-overlay"><i class="fa-solid fa-mountain"></i> Baraj Havzası & Ünite Yapıları</div></div>
                <div class="slide"><img src="images/santral5.jpg" alt="Santral 5" /><div class="slide-overlay"><i class="fa-solid fa-bolt"></i> Enerji Üretim Tesisleri</div></div>
                <div class="slide"><img src="images/santral6.jpg" alt="Santral 6" /><div class="slide-overlay"><i class="fa-solid fa-gears"></i> Türbin ve Ekipman Alanları</div></div>
                <div class="slide"><img src="images/santral7.jpg" alt="Santral 7" /><div class="slide-overlay"><i class="fa-solid fa-industry"></i> Ünite ve Şalt Tesisleri</div></div>
                <div class="slide"><img src="images/santral8.jpg" alt="Santral 8" /><div class="slide-overlay"><i class="fa-solid fa-water"></i> Baraj ve Su Tutma Yapıları</div></div>
                <div class="slide"><img src="images/santral9.jpg" alt="Santral 9" /><div class="slide-overlay"><i class="fa-solid fa-mountain"></i> Santral Genel Saha Görünümü</div></div>
                <div class="slide"><img src="images/santral10.jpg" alt="Santral 10" /><div class="slide-overlay"><i class="fa-solid fa-bolt"></i> Elektrik Üretim Sahası</div></div>
                <div class="slide"><img src="images/santral11.jpg" alt="Santral 11" /><div class="slide-overlay"><i class="fa-solid fa-industry"></i> Santral Kontrol Binası</div></div>
                <div class="slide"><img src="images/santral12.jpg" alt="Santral 12" /><div class="slide-overlay"><i class="fa-solid fa-water"></i> HES Türbin ve Havza Yapısı</div></div>
                <div class="slide"><img src="images/santral13.jpg" alt="Santral 13" /><div class="slide-overlay"><i class="fa-solid fa-gears"></i> Saha Bakım ve Operasyon</div></div>
                <div class="slide"><img src="images/santral14.jpg" alt="Santral 14" /><div class="slide-overlay"><i class="fa-solid fa-camera"></i> Tesislerimizden Genel Görünüm</div></div>

                <div class="slider-dots">
                    <span class="dot active" onclick="setSlide(0)"></span>
                    <span class="dot" onclick="setSlide(1)"></span>
                    <span class="dot" onclick="setSlide(2)"></span>
                    <span class="dot" onclick="setSlide(3)"></span>
                    <span class="dot" onclick="setSlide(4)"></span>
                    <span class="dot" onclick="setSlide(5)"></span>
                    <span class="dot" onclick="setSlide(6)"></span>
                    <span class="dot" onclick="setSlide(7)"></span>
                    <span class="dot" onclick="setSlide(8)"></span>
                    <span class="dot" onclick="setSlide(9)"></span>
                    <span class="dot" onclick="setSlide(10)"></span>
                    <span class="dot" onclick="setSlide(11)"></span>
                    <span class="dot" onclick="setSlide(12)"></span>
                    <span class="dot" onclick="setSlide(13)"></span>
                </div>
            </div>

            <div class="ozet-kartlar" id="ozetKartlari">
                <asp:Literal ID="litOzetKartlar" runat="server" />
            </div>
            </div>
        </div>

    </form>

    <!-- JAVASCRIPT KODLARI -->
    <script type="text/javascript">
        // SLIDER
        var currentSlide = 0;
        var slides = document.querySelectorAll('.slide');
        var dots = document.querySelectorAll('.dot');
        var slideTimer;

        function showSlide(index) {
            slides.forEach(function (slide) { slide.classList.remove('active'); });
            dots.forEach(function (dot) { dot.classList.remove('active'); });

            slides[index].classList.add('active');
            dots[index].classList.add('active');
            currentSlide = index;
        }

        function nextSlide() {
            var next = (currentSlide + 1) % slides.length;
            showSlide(next);
        }

        function setSlide(index) {
            showSlide(index);
            restartTimer();
        }

        function startTimer() {
            slideTimer = setInterval(nextSlide, 2500);
        }

        function restartTimer() {
            clearInterval(slideTimer);
            startTimer();
        }

        var sliderBox = document.getElementById('slider');
        if (sliderBox) {
            sliderBox.addEventListener('mouseenter', function () { clearInterval(slideTimer); });
            sliderBox.addEventListener('mouseleave', function () { startTimer(); });
        }
        startTimer();

        // ACİL BİLDİRİMLER: sayfa yenilenmeden her 30 saniyede bir güncellenir (slayt etkilenmez)
        setInterval(function () {
            fetch(window.location.href, { credentials: 'same-origin', cache: 'no-store' })
                .then(function (r) { return r.ok && !r.redirected ? r.text() : null; })
                .then(function (html) {
                    if (!html) return;
                    var belge = new DOMParser().parseFromString(html, 'text/html');
                    ['acilKutusu', 'ozetKartlari'].forEach(function (id) {
                        var yeni = belge.getElementById(id), eski = document.getElementById(id);
                        if (yeni && eski) eski.innerHTML = yeni.innerHTML;
                    });
                })
                .catch(function () { });
        }, 30000);

        // Menü dışına tıklanınca açılır menüyü kapat
        document.addEventListener('click', function (e) {
            var m = document.querySelector('.tum-menu');
            if (m && m.open && !m.contains(e.target)) m.open = false;
        });
    </script>
</body>
</html>
