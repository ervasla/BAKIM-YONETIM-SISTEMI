<%@ Page Title="Birimler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Birimler.aspx.cs" Inherits="BakimYonetimSistemi.Birimler" %>
<%@ Import Namespace="BakimYonetimSistemi.Altyapi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3">
        <div class="col-lg-4">
            <div class="kart">
                <div class="kart-baslik"><h2><asp:Literal ID="litFormBaslik" runat="server" Text="Yeni Birim" /></h2></div>
                <asp:Panel ID="pnlForm" runat="server" CssClass="kart-govde" DefaultButton="btnKaydet">
                    <asp:HiddenField ID="hfId" runat="server" />
                    <div class="mb-3">
                        <label class="form-label zorunlu" for="<%= txtAd.ClientID %>">Birim Adı</label>
                        <asp:TextBox ID="txtAd" runat="server" CssClass="form-control" MaxLength="150" required="required" />
                    </div>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnKaydet" runat="server" Text="Kaydet" CssClass="btn btn-vurgu flex-grow-1" OnClick="btnKaydet_Click" />
                        <asp:Button ID="btnVazgec" runat="server" Text="Vazgeç" CssClass="btn btn-outline-secondary" OnClick="btnVazgec_Click"
                            Visible="false" formnovalidate="formnovalidate" />
                    </div>
                </asp:Panel>
            </div>
            <p class="text-muted small mt-2 px-1">
                <i class="fa-solid fa-circle-info me-1"></i>Birimler silinmez; geçmiş kayıtlar bozulmasın diye pasife alınır.
                Pasif birimler yeni arıza formlarında görünmez.
            </p>
        </div>
        <div class="col-lg-8">
            <div class="kart">
                <div class="kart-baslik"><h2>Birim Listesi</h2><span class="small text-muted"><asp:Literal ID="litToplam" runat="server" /></span></div>
                <div class="table-responsive">
                    <table class="table tablo">
                        <thead><tr><th>Birim</th><th class="text-center">Ekipman</th><th class="text-center">Arıza</th><th>Durum</th><th class="text-end">İşlem</th></tr></thead>
                        <tbody>
                            <asp:Repeater ID="rptListe" runat="server" OnItemCommand="rptListe_ItemCommand">
                                <ItemTemplate>
                                    <tr class="<%# Convert.ToBoolean(Eval("Kayit_durum")) ? "" : "pasif" %>">
                                        <td class="fw-semibold"><%# Bicim.Html(Eval("Birim_adi")) %></td>
                                        <td class="text-center">
                                            <asp:LinkButton ID="btnEkipmanDetay" runat="server" CommandName="Ekipmanlar" CommandArgument='<%# Eval("Birim_id") %>'
                                                Visible='<%# Convert.ToInt32(Eval("EKIPMAN_SAYISI")) > 0 %>'
                                                CssClass="btn btn-sm btn-outline-primary rounded-pill px-2 py-0 fw-semibold" ToolTip="Ekipmanları göster" CausesValidation="false">
                                                <%# Eval("EKIPMAN_SAYISI") %>
                                            </asp:LinkButton>
                                            <asp:Literal runat="server" Visible='<%# Convert.ToInt32(Eval("EKIPMAN_SAYISI")) == 0 %>' Text="0" />
                                        </td>
                                        <td class="text-center">
                                            <asp:LinkButton ID="btnArizaDetay" runat="server" CommandName="Arizalar" CommandArgument='<%# Eval("Birim_id") %>'
                                                Visible='<%# Convert.ToInt32(Eval("ARIZA_SAYISI")) > 0 %>'
                                                CssClass="btn btn-sm btn-outline-danger rounded-pill px-2 py-0 fw-semibold" ToolTip="Arızaları göster" CausesValidation="false">
                                                <%# Eval("ARIZA_SAYISI") %>
                                            </asp:LinkButton>
                                            <asp:Literal runat="server" Visible='<%# Convert.ToInt32(Eval("ARIZA_SAYISI")) == 0 %>' Text="0" />
                                        </td>
                                        <td><%# Convert.ToBoolean(Eval("Kayit_durum")) ? "<span class=\"durum-rozet durum-cozuldu\">Aktif</span>" : "<span class=\"durum-rozet durum-kapatildi\">Pasif</span>" %></td>
                                        <td class="text-end text-nowrap">
                                            <asp:LinkButton ID="btnDuzenle" runat="server" CommandName="Duzenle" CommandArgument='<%# Eval("Birim_id") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Düzenle" CausesValidation="false"><i class="fa-solid fa-pen"></i></asp:LinkButton>
                                            <asp:LinkButton ID="btnDurum" runat="server" CommandName="Durum" CommandArgument='<%# Eval("Birim_id") %>'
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
                    <i class="fa-solid fa-building d-block"></i>Henüz birim eklenmemiş.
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
