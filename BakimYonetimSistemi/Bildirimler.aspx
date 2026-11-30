<%@ Page Title="Bildirimler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bildirimler.aspx.cs" Inherits="BakimYonetimSistemi.Bildirimler" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="kart" style="max-width:860px">
        <div class="kart-baslik">
            <h2><i class="fa-regular fa-bell me-2 text-secondary"></i>Bildirimlerim
                <span class="small text-muted fw-normal ms-1"><asp:Literal ID="litOzet" runat="server" /></span></h2>
            <asp:LinkButton ID="btnTumunuOku" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnTumunuOku_Click" CausesValidation="false">
                <i class="fa-solid fa-check-double me-1"></i>Tümünü okundu işaretle
            </asp:LinkButton>
        </div>
        <div class="list-group list-group-flush">
            <asp:Repeater ID="rptBildirimler" runat="server">
                <ItemTemplate>
                    <a class="list-group-item list-group-item-action d-flex gap-3 py-3 <%# Convert.ToBoolean(Eval("OKUNDU")) ? "" : "bg-light" %>"
                       href="<%# Baglanti(Eval("BILDIRIM_ID"), Eval("IS_TALEBI_ID"), Eval("MESAJ")) %>">
                        <span class="avatar flex-shrink-0" style="<%# Convert.ToBoolean(Eval("OKUNDU")) ? "background:#cbd5e1" : "background:#e53935" %>">
                            <i class="fa-solid <%# Convert.ToBoolean(Eval("OKUNDU")) ? "fa-envelope-open" : "fa-bell" %>"></i>
                        </span>
                        <span class="flex-grow-1">
                            <span class="d-block <%# Convert.ToBoolean(Eval("OKUNDU")) ? "text-secondary" : "fw-semibold text-dark" %>"><%# Bicim.Html(Eval("MESAJ")) %></span>
                            <span class="small text-muted">
                                <%# Eval("IS_TALEP_NO") == DBNull.Value ? "" : "<i class=\"fa-solid fa-hashtag\"></i> " + Bicim.Html(Eval("IS_TALEP_NO")) + " &middot; " %>
                                <span title="<%# Bicim.TarihSaat(Eval("TARIH")) %>"><%# Bicim.Gecen(Eval("TARIH")) %></span>
                            </span>
                        </span>
                        <%# Convert.ToBoolean(Eval("OKUNDU")) ? "" : "<span class=\"badge rounded-pill text-bg-danger align-self-center\">Yeni</span>" %>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos-durum">
            <i class="fa-regular fa-bell-slash d-block"></i>Henüz bildiriminiz yok.
        </asp:Panel>
    </div>
    <p class="text-muted small mt-2 px-1">Son 100 bildirim gösterilir.</p>
</asp:Content>
