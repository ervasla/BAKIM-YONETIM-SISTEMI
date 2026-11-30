<%@ Page Title="Arıza Bildir" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ArizaTalepFormu.aspx.cs" Inherits="BakimYonetimSistemi.ArizaTalepFormu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="AnaIcerik" runat="server">
    <div class="row g-3">
        <div class="col-lg-8">
            <div class="kart">
                <div class="kart-baslik">
                    <h2><i class="fa-solid fa-triangle-exclamation text-danger me-2"></i>Yeni Arıza Kaydı</h2>
                    <span class="small text-muted"><span class="text-danger">*</span> zorunlu alan</span>
                </div>
                <div class="kart-govde">
                    <asp:Panel ID="pnlHata" runat="server" Visible="false" CssClass="alert alert-danger">
                        <asp:Literal ID="litHata" runat="server" />
                    </asp:Panel>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label zorunlu" for="<%= ddlBirim.ClientID %>">Arızanın Bulunduğu Birim</label>
                            <asp:DropDownList ID="ddlBirim" runat="server" CssClass="form-select" required="required" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label" for="<%= ddlEkipman.ClientID %>">Ekipman</label>
                            <asp:DropDownList ID="ddlEkipman" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label zorunlu" for="<%= ddlArizaKodu.ClientID %>">Arıza Türü</label>
                            <asp:DropDownList ID="ddlArizaKodu" runat="server" CssClass="form-select" required="required" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label zorunlu d-block">Öncelik</label>
                            <asp:RadioButtonList ID="rblOncelik" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3 pt-2">
                                <asp:ListItem Value="Normal" Selected="True">&nbsp;Normal</asp:ListItem>
                                <asp:ListItem Value="Acil">&nbsp;<span class="text-danger fw-bold">Acil</span></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-12">
                            <label class="form-label zorunlu" for="<%= txtAciklama.ClientID %>">Arıza Açıklaması</label>
                            <asp:TextBox ID="txtAciklama" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control"
                                MaxLength="2000" required="required" minlength="10" data-sayac="sayacAciklama"
                                placeholder="Arızayı, ne zaman başladığını ve gözlemlediğiniz belirtileri yazın..." />
                            <div id="sayacAciklama" class="form-text"></div>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="<%= txtKartlama.ClientID %>">Kartlama / Etiketleme Açıklaması</label>
                            <asp:TextBox ID="txtKartlama" runat="server" CssClass="form-control" MaxLength="500"
                                placeholder="Varsa ekipmana takılan arıza kartı bilgisi" />
                        </div>
                        <div class="col-6 col-md-4">
                            <label class="form-label" for="<%= txtArizaTarihi.ClientID %>">Arıza Tarihi</label>
                            <asp:TextBox ID="txtArizaTarihi" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>
                        <div class="col-6 col-md-4">
                            <label class="form-label" for="<%= txtArizaSaati.ClientID %>">Arıza Saati</label>
                            <asp:TextBox ID="txtArizaSaati" runat="server" TextMode="Time" CssClass="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label" for="<%= txtBeklenenTarih.ClientID %>">İstenen Bakım Tarihi</label>
                            <asp:TextBox ID="txtBeklenenTarih" runat="server" TextMode="Date" CssClass="form-control" />
                        </div>
                        <div class="col-6">
                            <label class="form-label d-block">Ekipman durdu mu?</label>
                            <asp:RadioButtonList ID="rblEkipmanDurdu" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                                <asp:ListItem Value="Evet">&nbsp;Evet</asp:ListItem>
                                <asp:ListItem Value="Hayır">&nbsp;Hayır</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-6">
                            <label class="form-label d-block">Ünite durdu mu?</label>
                            <asp:RadioButtonList ID="rblUniteDurdu" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                                <asp:ListItem Value="Evet">&nbsp;Evet</asp:ListItem>
                                <asp:ListItem Value="Hayır">&nbsp;Hayır</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="<%= fuFoto.ClientID %>">Fotoğraf <span class="text-muted fw-normal">(isteğe bağlı, en fazla 3 adet, JPG/PNG)</span></label>
                            <asp:FileUpload ID="fuFoto" runat="server" AllowMultiple="true" CssClass="form-control"
                                accept="image/jpeg,image/png" data-foto="1" data-azami="3" data-azami-mb="8" data-onizleme="fotoOnizleme" />
                            <div id="fotoOnizleme" class="foto-izgara"></div>
                            <div class="form-text"><i class="fa-solid fa-user-shield me-1"></i>Fotoğraflardaki konum bilgisi otomatik silinir. Lütfen kişilerin yüzlerinin görünmemesine dikkat edin.</div>
                        </div>
                    </div>

                    <div class="d-flex gap-2 mt-4">
                        <asp:Button ID="btnGonder" runat="server" Text="Arıza Kaydını Gönder" CssClass="btn btn-vurgu px-4 py-2"
                            OnClick="btnGonder_Click" data-tek-tik="1" />
                        <a class="btn btn-outline-secondary py-2" href="<%= ResolveUrl("~/Anasayfa") %>">Vazgeç</a>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="kart kart-govde">
                <h3 class="h6 fw-bold"><i class="fa-solid fa-circle-info text-primary me-2"></i>Kaydınızdan sonra ne olur?</h3>
                <ol class="small text-muted ps-3 mb-0">
                    <li class="mb-2">Kayıt bakım onarım ekibinin <strong>Gelen Arızalar</strong> listesine düşer.</li>
                    <li class="mb-2">Bir bakım personeli kaydı üstlenir veya şef tarafından atanır.</li>
                    <li class="mb-2">Personel ilk kontrolü yapar ve arıza sebebini yazarak <strong>çözüldü</strong> ya da <strong>devam ediyor</strong> bildirir.</li>
                    <li class="mb-2">İçeride çözülemeyen arızalar şef tarafından <strong>dış danışmana</strong> aktarılır.</li>
                    <li>Her adımda <i class="fa-regular fa-bell"></i> bildirim alırsınız; durumu <strong>Bildirdiğim Arızalar</strong> ekranından takip edebilirsiniz.</li>
                </ol>
            </div>
        </div>
    </div>
</asp:Content>
