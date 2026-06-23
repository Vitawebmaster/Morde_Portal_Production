<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="True" Inherits="packeging" Codebehind="packeging.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />

    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
            <asp:HiddenField runat="server" ID="hfProspectusID" />
            <div class="divFilterContainer">


                <div class="divSearch">
                    Enter Sales Order Number
                    <asp:TextBox ID="txtSearchSalesOrderNo" AutoPostBack="true" OnTextChanged="txtSearchSalesOrderNo_TextChanged" CssClass="TextBox" PlaceHolder="Sales Order Number" runat="server" />
                    Delivery Number
                    <asp:DropDownList ID="ddlDeliveryNo" runat="server" AutoPostBack="true" CssClass="DropDown"></asp:DropDownList>
                </div>
                <div class="divStatus Loader">
                    <asp:UpdateProgress runat="server" AssociatedUpdatePanelID="upRM" DisplayAfter="0">
                        <ProgressTemplate>
                            <img src="Images/ajax-loader.gif" />
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </div>
                <div class="divCreateButtonContainer">
                    <%--<input type="button" class="Button" title="Create" id="btnCreateLead" value="Create"/>--%>
                    <asp:Button runat="server" class="Button" ID="btnCreateLead" Text="Create" OnClick="btnCreateLead_Click" />

                </div>
                <div class="divSuccessToast"></div>
                <div class="divUnSuccessToast"></div>
            </div>

            <%--Overlay Div--%>
            <div class="divOverlay"></div>


            <div class="divFormContainer">
                <div class="divFormHeader">
                    <div class="divFormTitle">
                        <h3>Packeging
                        <asp:Label ID="lblSalesOrderNo" runat="server" /></h3>
                        <div class="divLoader">
                            <asp:UpdateProgress runat="server" AssociatedUpdatePanelID="upSalesOrder" DisplayAfter="0">
                                <ProgressTemplate>
                                    <img src="Images/ajax-loader.gif" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>

                    <div class="divCloseForm"></div>
                </div>


                <div class="divForm ">

                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upSalesOrder">
                        <ContentTemplate>
                            <div class="divDashRepContainer">
                                <asp:GridView CssClass="mGrid Auto" runat="server" ID="gvGoodsIssued" AutoGenerateColumns="false" AllowPaging="true" PageSize="10">
                                    <PagerStyle CssClass="gvPagerCss" />
                                    <Columns>
                                        <asp:TemplateField HeaderText=" Delivery Number">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblDeliveryNo" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Item Id
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblItemId" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Item No
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Description
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                UOM
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Deliverys Quantity
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="gvlblIssueQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Pack
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="gvchkPart" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="Validator">
                            </div>
                            <div class="divDashRepContainer">
                                <table>
                                    <tr>
                                        <td>Packaging Material 
                                  <div class="Validator"></div>
                                            <asp:DropDownList ID="ddlPakagingMaterial" AutoPostBack="true" OnSelectedIndexChanged="ddlPakagingMaterial_SelectedIndexChanged" CssClass="DropDown" runat="server">
                                            </asp:DropDownList>
                                        </td>

                                        <td>Material Type
                                  <div class="Validator"></div>
                                            <asp:DropDownList runat="server" CssClass="DropDown" ID="ddlMaterialType">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Packaging Material No. 
                                 <div class="Validator"></div>
                                            <asp:TextBox runat="server" CssClass="TextBox" ID="txtPackNo" />
                                        </td>

                                        <td>Size
                                  <div class="Validator"></div>
                                            <asp:TextBox runat="server" CssClass="TextBox" ID="txtBoxSize" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>No of Pckages
                                  <div class="Validator"></div>
                                            <asp:TextBox runat="server" CssClass="TextBox" ID="TXtNoOfPackages" />
                                        </td>
                                    </tr>

                                </table>
                                <table>
                                    <tr align="right">

                                        <td colspan="3">
                                            <asp:Button Text="Pack" CssClass="Button" OnClick="btnAdd_Click" CausesValidation="false" ID="btnAdd" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </div>

                            <div class="divDashRepContainer">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="mGrid Auto" runat="server" ID="gvPackedItems" AutoGenerateColumns="false" AllowPaging="true" PageSize="10">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText=" Delivery Number">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlblDelNo" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Item Id
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvitmId" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Item No
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlblItmNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Deliverys Quantity
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlbldelqty" Text='<%#DataBinder.Eval(Container.DataItem,"ItemQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Packing Material
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlblpkmaterial" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            Material No
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlblmatNo" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialTypeId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            No of Package
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="gvlnlNoofPackage" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfpackages") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            UnPack
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="gvchkUnpack" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                    <tr align="right">
                                        <td>
                                            <asp:Button Text="UnPack" ID="btnUnpack" OnClick="btnUnpack_Click" CssClass="Button" runat="server" />
                                        </td>
                                    </tr>
                                </table>


                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>

                <div class="divFormHeader">
                    <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="Button" />
                </div>
            </div>



        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>

