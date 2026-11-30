<%@ Page Title="Yetki Yönetimi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="YetkiYonetimi.aspx.cs" Inherits="BakimYonetimSistemi.YetkiYonetimi" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">

    <div class="kart mb-3">
        <div class="kart-govde d-flex flex-wrap gap-3 align-items-start">
            <span class="istatistik p-0 border-0" style="flex:0 0 auto">
                <span class="ikon ikon-mor"><i class="fa-solid fa-user-shield"></i></span>
            </span>
            <div style="flex:1 1 320px">
                <p class="mb-2">Hangi rolün hangi ekranları görebileceğini buradan belirleyin. İşaretlenmeyen ekranlar o rolün menüsünde görünmez ve adres yazılarak da açılamaz.</p>
                <ul class="small text-muted mb-0 ps-3">
                    <li><strong>Bakım Onarım Şefi</strong> sistemin kilitlenmemesi için tüm ekranlara her zaman erişir.</li>
                    <li><strong>Ana Sayfa, Arıza Detayı, Bildirimler ve Profilim</strong> tüm roller için zorunludur.</li>
                    <li>Arıza kayıtlarında ayrıca kayıt bazlı kural geçerlidir: herkes yalnızca kendisiyle ilgili kayıtları görür.</li>
                </ul>
            </div>
        </div>
    </div>

    <div class="kart">
        <div class="kart-baslik">
            <h2>Rol - Ekran Yetkileri</h2>
            <div class="d-flex gap-2 flex-wrap">
                <asp:LinkButton ID="btnVarsayilan" runat="server" CssClass="btn btn-sm btn-outline-secondary" OnClick="btnVarsayilan_Click"
                    data-onay="Tüm rol yetkileri sistemin varsayılan ayarlarına döndürülecek. Devam edilsin mi?">
                    <i class="fa-solid fa-rotate-left me-1"></i>Varsayılanlara Dön
                </asp:LinkButton>
                <asp:LinkButton ID="btnKaydet" runat="server" CssClass="btn btn-sm btn-vurgu" OnClick="btnKaydet_Click">
                    <i class="fa-solid fa-floppy-disk me-1"></i>Kaydet
                </asp:LinkButton>
            </div>
        </div>
        <div class="table-responsive">
            <table class="table tablo yetki-tablosu mb-0">
                <thead>
                    <tr>
                        <th>Ekran</th>
                        <th>Personel</th>
                        <th>Bakım Personeli</th>
                        <th>Dış Danışman</th>
                        <th title="Şef tüm ekranlara erişir">Şef</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptEkranlar" runat="server">
                        <ItemTemplate>
                            <%# GrupSatiri(Eval("GRUP")) %>
                            <tr>
                                <td>
                                    <asp:HiddenField ID="hfEkranId" runat="server" Value='<%# Eval("EKRAN_ID") %>' />
                                    <i class="fa-solid <%# Bicim.Html(Eval("IKON")) %> text-muted me-2" style="width:18px"></i>
                                    <span class="fw-semibold"><%# Bicim.Html(Eval("EKRAN_ADI")) %></span>
                                    <%# Zorunlu(Eval("EKRAN_KODU")) ? "<span class=\"badge text-bg-light border ms-1\">Zorunlu</span>" : "" %>
                                </td>
                                <td><asp:CheckBox ID="chkPersonel" runat="server" ToolTip="Personel"
                                        Checked='<%# Zorunlu(Eval("EKRAN_KODU")) || Convert.ToBoolean(Eval("R1")) %>'
                                        Enabled='<%# !Zorunlu(Eval("EKRAN_KODU")) %>' /></td>
                                <td><asp:CheckBox ID="chkBakim" runat="server" ToolTip="Bakım Personeli"
                                        Checked='<%# Zorunlu(Eval("EKRAN_KODU")) || Convert.ToBoolean(Eval("R2")) %>'
                                        Enabled='<%# !Zorunlu(Eval("EKRAN_KODU")) %>' /></td>
                                <td><asp:CheckBox ID="chkDanisman" runat="server" ToolTip="Dış Danışman"
                                        Checked='<%# Zorunlu(Eval("EKRAN_KODU")) || Convert.ToBoolean(Eval("R4")) %>'
                                        Enabled='<%# !Zorunlu(Eval("EKRAN_KODU")) %>' /></td>
                                <td><input type="checkbox" checked="checked" disabled="disabled" title="Şef tüm ekranlara erişir" /></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <div class="kart-govde border-top d-flex justify-content-end">
            <asp:LinkButton ID="btnKaydetAlt" runat="server" CssClass="btn btn-vurgu" OnClick="btnKaydet_Click">
                <i class="fa-solid fa-floppy-disk me-1"></i>Yetkileri Kaydet
            </asp:LinkButton>
        </div>
    </div>
</asp:Content>
