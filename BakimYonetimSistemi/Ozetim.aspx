<%@ Page Title="Özetim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ozetim.aspx.cs" Inherits="BakimYonetimSistemi.Ozetim" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="kart kart-govde mb-3 d-flex flex-wrap align-items-center gap-3" style="background:linear-gradient(120deg,#0f172a,#1e293b);color:#fff;border:0">
        <div class="flex-grow-1">
            <div class="small" style="color:#94a3b8"><asp:Literal ID="litTarih" runat="server" /></div>
            <h2 class="h4 fw-bold mb-1">Merhaba, <asp:Literal ID="litAd" runat="server" /></h2>
            <div style="color:#cbd5e1"><asp:Literal ID="litAltBaslik" runat="server" /></div>
        </div>
        <asp:HyperLink ID="lnkAnaIslem" runat="server" CssClass="btn btn-vurgu px-4 py-2" />
    </div>

    <div class="row g-3 mb-3">
        <asp:Repeater ID="rptKartlar" runat="server">
            <ItemTemplate>
                <div class="col-6 col-xl-3">
                    <a class="istatistik" href="<%# ResolveUrl(Eval("Url").ToString()) %>">
                        <span class="ikon <%# Eval("Renk") %>"><i class="fa-solid <%# Eval("Ikon") %>"></i></span>
                        <span>
                            <span class="deger d-block"><%# Eval("Deger") %></span>
                            <span class="etiket d-block"><%# Bicim.Html(Eval("Etiket")) %></span>
                        </span>
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="kart">
        <div class="kart-baslik">
            <h3><asp:Literal ID="litListeBaslik" runat="server" /></h3>
            <asp:HyperLink ID="lnkTumu" runat="server" CssClass="small text-decoration-none">Tümünü gör <i class="fa-solid fa-arrow-right"></i></asp:HyperLink>
        </div>
        <div class="kart-govde">
            <div class="talep-listesi">
                <asp:Repeater ID="rptSonKayitlar" runat="server">
                    <ItemTemplate>
                        <a class="talep-satir <%# Convert.ToString(Eval("ONCELIK_DURUMU")) == "Acil" && TalepDurumu.AktifMi(Convert.ToString(Eval("DURUM"))) ? "acil" : "" %>"
                           href="<%# ResolveUrl("~/ArizaTalepDetay?id=" + Eval("IS_TALEBI_ID")) %>">
                            <span class="no"><%# Bicim.Html(Eval("IS_TALEP_NO")) %></span>
                            <span class="rozetler"><%# Bicim.Oncelik(Eval("ONCELIK_DURUMU")) %><%# Bicim.Durum(Eval("DURUM")) %></span>
                            <span class="aciklama"><%# Bicim.Kisalt(Eval("ACIKLAMA"), 140) %></span>
                            <span class="meta">
                                <span><i class="fa-solid fa-building"></i> <%# Bicim.BosIse(Eval("Birim_adi")) %></span>
                                <span><i class="fa-regular fa-clock"></i> <%# Bicim.Gecen(Eval("SON_GUNCELLEME")) %></span>
                            </span>
                        </a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos-durum">
                <i class="fa-regular fa-circle-check d-block"></i>
                <asp:Literal ID="litBos" runat="server" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
