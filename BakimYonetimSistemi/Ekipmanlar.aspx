<%@ Page Title="Ekipmanlar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Ekipmanlar.aspx.cs" Inherits="BakimYonetimSistemi.Ekipmanlar" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3">
        <div class="col-lg-4">
            <div class="kart">
                <div class="kart-baslik"><h2><asp:Literal ID="litFormBaslik" runat="server" Text="Yeni Ekipman" /></h2></div>
                <asp:Panel ID="pnlForm" runat="server" CssClass="kart-govde" DefaultButton="btnKaydet">
                    <asp:HiddenField ID="hfId" runat="server" />
                    <div class="mb-3">
                        <label class="form-label zorunlu" for="<%= txtKod.ClientID %>">Ekipman Kodu</label>
                        <asp:TextBox ID="txtKod" runat="server" CssClass="form-control text-uppercase" MaxLength="50" required="required" placeholder="Örn: PRS-001" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label zorunlu" for="<%= txtAd.ClientID %>">Ekipman Adı</label>
                        <asp:TextBox ID="txtAd" runat="server" CssClass="form-control" MaxLength="150" required="required" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="<%= ddlBirim.ClientID %>">Bağlı Olduğu Birim</label>
                        <asp:DropDownList ID="ddlBirim" runat="server" CssClass="form-select" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label" for="<%= txtKonum.ClientID %>">Konum</label>
                        <asp:TextBox ID="txtKonum" runat="server" CssClass="form-control" MaxLength="150" placeholder="Örn: A Blok - Hat 1" />
                    </div>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="btn btn-vurgu flex-grow-1" OnClick="btnKaydet_Click" />
                        <asp:Button ID="btnVazgec" runat="server" Text="Vazgeç" CssClass="btn btn-outline-secondary" OnClick="btnVazgec_Click"
                            Visible="false" formnovalidate="formnovalidate" />
                    </div>
                </asp:Panel>
            </div>
            <p class="text-muted small mt-2 px-1">
                <i class="fa-solid fa-circle-info me-1"></i>Ekipmanlar silinmez, pasife alınır. Pasif ekipmanlar arıza formunda listelenmez.
            </p>
        </div>
        <div class="col-lg-8">
            <div class="kart">
                <div class="kart-baslik">
                    <h2>Ekipman Listesi</h2>
                    <asp:Panel ID="pnlAra" runat="server" DefaultButton="btnAra" CssClass="d-flex gap-2">
                        <asp:TextBox ID="txtAra" runat="server" CssClass="form-control form-control-sm" placeholder="Kod veya ad ara..." MaxLength="100" />
                        <asp:LinkButton ID="btnAra" runat="server" CssClass="btn btn-sm btn-lacivert" OnClick="btnAra_Click" CausesValidation="false"><i class="fa-solid fa-magnifying-glass"></i></asp:LinkButton>
                    </asp:Panel>
                </div>
                <div class="table-responsive">
                    <table class="table tablo">
                        <thead><tr><th>Kod</th><th>Ekipman</th><th>Birim / Konum</th><th class="text-center">Arıza</th><th>Durum</th><th class="text-end">İşlem</th></tr></thead>
                        <tbody>
                            <asp:Repeater ID="rptListe" runat="server" OnItemCommand="rptListe_ItemCommand">
                                <ItemTemplate>
                                    <tr class="<%# Convert.ToBoolean(Eval("Kayit_durum")) ? "" : "pasif" %>">
                                        <td class="fw-bold text-nowrap"><%# Bicim.Html(Eval("Ekipman_kodu")) %></td>
                                        <td><%# Bicim.Html(Eval("Ekipman_adi")) %></td>
                                        <td class="small"><%# Bicim.BosIse(Eval("Birim_adi")) %><br /><span class="text-muted"><%# Bicim.BosIse(Eval("Konum"), "") %></span></td>
                                        <td class="text-center">
                                            <asp:LinkButton ID="btnArizaDetay" runat="server" CommandName="Arizalar" CommandArgument='<%# Eval("Ekipman_id") %>'
                                                Visible='<%# Convert.ToInt32(Eval("ARIZA_SAYISI")) > 0 %>'
                                                CssClass="btn btn-sm btn-outline-danger rounded-pill px-2 py-0 fw-semibold" ToolTip="Arızaları göster" CausesValidation="false">
                                                <%# Eval("ARIZA_SAYISI") %>
                                            </asp:LinkButton>
                                            <asp:Literal runat="server" Visible='<%# Convert.ToInt32(Eval("ARIZA_SAYISI")) == 0 %>' Text="0" />
                                        </td>
                                        <td><%# Convert.ToBoolean(Eval("Kayit_durum")) ? "<span class=\"durum-rozet durum-cozuldu\">Aktif</span>" : "<span class=\"durum-rozet durum-kapatildi\">Pasif</span>" %></td>
                                        <td class="text-end text-nowrap">
                                            <asp:LinkButton ID="btnDuzenle" runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Ekipman_id") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Düzenle" CausesValidation="false"><i class="fa-solid fa-pen"></i></asp:LinkButton>
                                            <asp:LinkButton ID="btnDurum" runat="server" CommandName="Durum" CommandArgument='<%# Eval("Ekipman_id") %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("Kayit_durum")) ? "btn btn-sm btn-outline-danger" : "btn btn-sm btn-outline-success" %>'
                                                ToolTip='<%# Convert.ToBoolean(Eval("Kayit_durum")) ? "Pasife al" : "Aktifleştir" %>' CausesValidation="false">
                                                <i class="fa-solid <%# Convert.ToBoolean(Eval("Kayit_durum")) ? "fa-ban" : "fa-rotate-left" %>"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlBos" runat="server" Visible="false" CssClass="bos-durum">
                    <i class="fa-solid fa-gears d-block"></i>Kayıtlı ekipman bulunamadı.
                </asp:Panel>
            </div>
        </div>
    </div>

    <div class="modal fade" id="mdlTanimDetay" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-lg modal-dialog-scrollable">
            <div class="modal-content" style="border-radius:16px">
                <div class="modal-header">
                    <h2 class="modal-title h5 fw-bold"><asp:Literal ID="litModalBaslik" runat="server" /></h2>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Kapat"></button>
                </div>
                <div class="modal-body">
                    <asp:Literal ID="litModalIcerik" runat="server" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Kapat</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
