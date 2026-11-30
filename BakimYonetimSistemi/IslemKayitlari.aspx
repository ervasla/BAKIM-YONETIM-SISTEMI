<%@ Page Title="İşlem Kayıtları" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="IslemKayitlari.aspx.cs" Inherits="BakimYonetimSistemi.IslemKayitlari" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="alert alert-info d-flex flex-wrap align-items-center gap-2 small">
        <i class="fa-solid fa-shield-halved"></i>
        <span class="flex-grow-1">Giriş, yetki ve kayıt işlemleri güvenlik amacıyla kaydedilir. KVKK gereği işlem kayıtları <strong>2 yıl</strong> saklanır.</span>
        <asp:LinkButton ID="btnEskileriTemizle" runat="server" CssClass="btn btn-sm btn-outline-danger" OnClick="btnEskileriTemizle_Click"
            data-onay="2 yıldan eski tüm işlem kayıtları kalıcı olarak silinecek. Devam edilsin mi?" CausesValidation="false">
            <i class="fa-solid fa-broom me-1"></i>2 yıldan eski kayıtları temizle
        </asp:LinkButton>
    </div>

    <div class="kart mb-3">
        <div class="kart-govde">
            <asp:Panel ID="pnlFiltre" runat="server" DefaultButton="btnFiltrele" CssClass="filtre-cubugu">
                <div>
                    <label class="form-label" for="<%= txtBaslangic.ClientID %>">Başlangıç</label>
                    <asp:TextBox ID="txtBaslangic" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div>
                    <label class="form-label" for="<%= txtBitis.ClientID %>">Bitiş</label>
                    <asp:TextBox ID="txtBitis" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div>
                    <label class="form-label" for="<%= ddlIslem.ClientID %>">İşlem Türü</label>
                    <asp:DropDownList ID="ddlIslem" runat="server" CssClass="form-select" />
                </div>
                <div>
                    <label class="form-label" for="<%= txtKullanici.ClientID %>">Kullanıcı Adı</label>
                    <asp:TextBox ID="txtKullanici" runat="server" CssClass="form-control" MaxLength="50" placeholder="Ara..." />
                </div>
                <div class="d-flex gap-2" style="flex:0 0 auto">
                    <asp:LinkButton ID="btnFiltrele" runat="server" CssClass="btn btn-lacivert" OnClick="btnFiltrele_Click">
                        <i class="fa-solid fa-magnifying-glass"></i><span class="ms-1">Filtrele</span>
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnTemizle" runat="server" CssClass="btn btn-outline-secondary" OnClick="btnTemizle_Click" ToolTip="Filtreleri temizle">
                        <i class="fa-solid fa-rotate-left"></i>
                    </asp:LinkButton>
                </div>
            </asp:Panel>
        </div>
    </div>

    <div class="kart">
        <div class="kart-baslik"><h2>Kayıtlar</h2><span class="small text-muted"><asp:Literal ID="litToplam" runat="server" /></span></div>
        <div class="table-responsive">
            <table class="table tablo">
                <thead><tr><th>Tarih</th><th>Kullanıcı</th><th>İşlem</th><th>Detay</th><th>IP Adresi</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptKayitlar" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="text-nowrap small"><%# Bicim.TarihSaat(Eval("TARIH")) %></td>
                                <td class="text-nowrap"><%# Bicim.BosIse(Eval("KULLANICI_ADI")) %></td>
                                <td><span class="durum-rozet <%# IslemRengi(Eval("ISLEM")) %>"><%# Bicim.Html(Eval("ISLEM")) %></span></td>
                                <td class="small"><%# Bicim.Html(Eval("DETAY")) %></td>
                                <td class="small text-muted text-nowrap"><%# Bicim.BosIse(Eval("IP_ADRESI")) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos-durum">
            <i class="fa-solid fa-clock-rotate-left d-block"></i>Filtrelere uygun kayıt bulunamadı.
        </asp:Panel>
    </div>

    <asp:Panel ID="pnlSayfalama" runat="server" CssClass="d-flex justify-content-center align-items-center gap-2 mt-3">
        <asp:LinkButton ID="btnOnceki" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnOnceki_Click">
            <i class="fa-solid fa-chevron-left"></i> Önceki
        </asp:LinkButton>
        <span class="small text-muted"><asp:Literal ID="litSayfa" runat="server" /></span>
        <asp:LinkButton ID="btnSonraki" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnSonraki_Click">
            Sonraki <i class="fa-solid fa-chevron-right"></i>
        </asp:LinkButton>
    </asp:Panel>
</asp:Content>
