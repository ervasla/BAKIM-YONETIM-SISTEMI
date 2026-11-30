<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TalepListesi.ascx.cs" Inherits="BakimYonetimSistemi.Kontroller.TalepListesi" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<div class="kart mb-3">
    <div class="kart-govde">
        <asp:Panel ID="pnlFiltre" runat="server" DefaultButton="btnFiltrele" CssClass="filtre-cubugu">
            <div class="arama">
                <label class="form-label" for="<%= txtAra.ClientID %>">Ara</label>
                <asp:TextBox ID="txtAra" runat="server" CssClass="form-control" MaxLength="100"
                    placeholder="Kayıt no, açıklama veya ekipman..." />
            </div>
            <div>
                <label class="form-label" for="<%= ddlDurum.ClientID %>">Durum</label>
                <asp:DropDownList ID="ddlDurum" runat="server" CssClass="form-select" />
            </div>
            <div>
                <label class="form-label" for="<%= ddlOncelik.ClientID %>">Öncelik</label>
                <asp:DropDownList ID="ddlOncelik" runat="server" CssClass="form-select">
                    <asp:ListItem Value="">Tümü</asp:ListItem>
                    <asp:ListItem Value="Acil">Acil</asp:ListItem>
                    <asp:ListItem Value="Normal">Normal</asp:ListItem>
                </asp:DropDownList>
            </div>
            <asp:PlaceHolder ID="phYonetimFiltreleri" runat="server" Visible="false">
                <div>
                    <label class="form-label" for="<%= ddlBirim.ClientID %>">Birim</label>
                    <asp:DropDownList ID="ddlBirim" runat="server" CssClass="form-select" />
                </div>
                <div>
                    <label class="form-label" for="<%= ddlPersonel.ClientID %>">Atanan Personel</label>
                    <asp:DropDownList ID="ddlPersonel" runat="server" CssClass="form-select" />
                </div>
            </asp:PlaceHolder>
            <div class="d-flex gap-2" style="flex:0 0 auto">
                <asp:LinkButton ID="btnFiltrele" runat="server" CssClass="btn btn-lacivert" OnClick="btnFiltrele_Click">
                    <i class="fa-solid fa-magnifying-glass"></i><span class="ms-1">Filtrele</span>
                </asp:LinkButton>
                <asp:LinkButton ID="btnTemizle" runat="server" CssClass="btn btn-outline-secondary" OnClick="btnTemizle_Click" ToolTip="Filtreleri temizle">
                    <i class="fa-solid fa-rotate-left"></i>
                </asp:LinkButton>
                <asp:LinkButton ID="btnDisaAktar" runat="server" CssClass="btn btn-outline-success" OnClick="btnDisaAktar_Click"
                    Visible="false" ToolTip="Excel (CSV) olarak indir">
                    <i class="fa-solid fa-file-excel"></i>
                </asp:LinkButton>
            </div>
        </asp:Panel>
    </div>
</div>

<div class="mb-2 px-1 text-muted small"><asp:Literal ID="litToplam" runat="server" /></div>

<div class="talep-listesi">
    <asp:Repeater ID="rptTalepler" runat="server">
        <ItemTemplate>
            <a class="talep-satir <%# Convert.ToString(Eval("ONCELIK_DURUMU")) == "Acil" && TalepDurumu.AktifMi(Convert.ToString(Eval("DURUM"))) ? "acil" : "" %>"
               href="<%# ResolveUrl("~/ArizaTalepDetay?id=" + Eval("IS_TALEBI_ID")) %>">
                <span class="no"><%# Bicim.Html(Eval("IS_TALEP_NO")) %></span>
                <span class="rozetler"><%# Bicim.Oncelik(Eval("ONCELIK_DURUMU")) %><%# Bicim.Durum(Eval("DURUM")) %></span>
                <span class="aciklama"><%# Bicim.Kisalt(Eval("ACIKLAMA"), 160) %></span>
                <span class="meta">
                    <span><i class="fa-solid fa-building"></i> <%# Bicim.BosIse(Eval("Birim_adi")) %></span>
                    <span><i class="fa-solid fa-gear"></i> <%# Bicim.BosIse(Eval("EKIPMAN")) %></span>
                    <span><i class="fa-solid fa-user-gear"></i> <%# Bicim.BosIse(Eval("ATANAN_ADI"), "Atanmadı") %></span>
                    <span title="<%# Bicim.TarihSaat(Eval("OLUSTURMA_TARIHI")) %>"><i class="fa-regular fa-clock"></i> <%# Bicim.Gecen(Eval("OLUSTURMA_TARIHI")) %></span>
                </span>
            </a>
        </ItemTemplate>
    </asp:Repeater>
</div>

<asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="kart bos-durum">
    <i class="fa-regular fa-folder-open d-block"></i>
    <asp:Literal ID="litBosMesaj" runat="server" />
</asp:Panel>

<asp:Panel ID="pnlSayfalama" runat="server" CssClass="d-flex justify-content-center align-items-center gap-2 mt-3">
    <asp:LinkButton ID="btnOnceki" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnOnceki_Click">
        <i class="fa-solid fa-chevron-left"></i> Önceki
    </asp:LinkButton>
    <span class="small text-muted"><asp:Literal ID="litSayfa" runat="server" /></span>
    <asp:LinkButton ID="btnSonraki" runat="server" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnSonraki_Click">
        Sonraki <i class="fa-solid fa-chevron-right"></i>
    </asp:LinkButton>
</asp:Panel>
