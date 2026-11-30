<%@ Page Title="Tüm Arızalar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ArizaTakipListesi.aspx.cs" Inherits="BakimYonetimSistemi.ArizaTakipListesi" %>
<%@ Register Src="~/Kontroller/TalepListesi.ascx" TagPrefix="uc" TagName="TalepListesi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <p class="text-muted mb-0">Sistemdeki tüm arıza kayıtları. Filtreleyebilir ve Excel'e aktarabilirsiniz.</p>
        <a class="btn btn-vurgu" href="<%= ResolveUrl("~/ArizaTalepFormu") %>"><i class="fa-solid fa-circle-plus me-1"></i>Yeni Arıza Bildir</a>
    </div>
    <uc:TalepListesi ID="talepListesi" runat="server" Mod="Tumu" />
</asp:Content>