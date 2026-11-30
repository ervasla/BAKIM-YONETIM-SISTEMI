<%@ Page Title="Bana Aktarılan Arızalar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DanismanIslerim.aspx.cs" Inherits="BakimYonetimSistemi.DanismanIslerim" %>
<%@ Register Src="~/Kontroller/TalepListesi.ascx" TagPrefix="uc" TagName="TalepListesi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <p class="text-muted mb-0">Kurum içinde çözülemeyerek değerlendirmenize sunulan arıza kayıtları.</p>
    </div>
    <uc:TalepListesi ID="talepListesi" runat="server" Mod="Danisman" />
</asp:Content>