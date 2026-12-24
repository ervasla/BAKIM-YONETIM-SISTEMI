<%@ Page Title="Bana Aktarılanlar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Islerim.aspx.cs" Inherits="BakimYonetimSistemi.Islerim" %>
<%@ Register Src="~/Kontroller/TalepListesi.ascx" TagPrefix="uc" TagName="TalepListesi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
        <p class="text-muted mb-0">Size atanmış arızalar. İlk kontrolü yaptıktan sonra kaydı açarak 'Çözüldü' veya 'Devam Ediyor' bildirimi verin.</p>
    </div>
    <uc:TalepListesi ID="talepListesi" runat="server" Mod="Islerim" />
</asp:Content>