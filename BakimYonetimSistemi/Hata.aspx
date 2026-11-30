<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Hata.aspx.cs" Inherits="BakimYonetimSistemi.Hata" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="robots" content="noindex, nofollow" />
    <link rel="stylesheet" href="~/Content/bootstrap.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/fontawesome/css/all.min.css" runat="server" />
    <link rel="stylesheet" href="~/Content/bakim.css?v=1" runat="server" />
</head>
<body>
    <div class="giris-sayfasi">
        <div class="giris-kutusu text-center">
            <div class="marka-logo mx-auto mb-3" style="width:64px;height:64px;font-size:28px;border-radius:18px">
                <i class="fa-solid <%= Ikon %>"></i>
            </div>
            <div class="display-6 fw-bold text-secondary"><%= Kod %></div>
            <h1 class="h5 fw-bold mt-2"><%: Baslik %></h1>
            <p class="text-muted"><%: Aciklama %></p>
            <a class="btn btn-vurgu px-4" href="<%= ResolveUrl("~/") %>"><i class="fa-solid fa-house me-1"></i>Ana Sayfaya Dön</a>
        </div>
    </div>
</body>
</html>
