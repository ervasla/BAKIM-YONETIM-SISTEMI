<%@ Page Title="Gelen Arızalar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GelenArizalar.aspx.cs" Inherits="BakimYonetimSistemi.GelenArizalar" %>
<%@ Register Src="~/Kontroller/TalepListesi.ascx" TagPrefix="uc" TagName="TalepListesi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <p class="text-muted mb-0">Henüz kimseye atanmamış yeni arıza bildirimleri. Bir kaydı açıp üstlenerek çalışmaya başlayabilirsiniz.</p>
    </div>
    <uc:TalepListesi ID="talepListesi" runat="server" Mod="GelenArizalar" />
</asp:Content>