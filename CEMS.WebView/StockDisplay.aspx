<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="StockDisplay" CodeBehind="StockDisplay.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:ScriptManager runat="server"></asp:ScriptManager>


    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upStockData">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">
                <div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="container_order">
                                 <div class="box-header">
                                    <h3 class="box-title">Stock Display</h3>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>WareHouse No / Name</label>
                                        <asp:DropDownList ID="ddlWHnameNo" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                    </div>
                                </div>

                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Part No</label>
                                        <asp:TextBox runat="server" ID="txtSearchPart" OnTextChanged="txtSearchPart_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="autoPartandDes" runat="server" ServiceMethod="GetParts"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtSearchPart"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>
                                </div>


                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Description</label>
                                        <asp:TextBox runat="server" ID="txtSearchDescription" OnTextChanged="txtSearchDescription_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="autoPartandDes1" runat="server" ServiceMethod="GetDes"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtSearchDescription"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>
                                </div>


                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnCreateLead" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>



                    <div class="col-xs-12">
                        <div class="box box-primary ">
                            <div class="table table-responsive ">
                                <div class="checkbox">
                                </div>

                                <asp:GridView runat="server" EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" ID="gvStockDisplay" AutoGenerateColumns="False" AllowPaging="true" PageSize="40">

                                    <Columns>
                                        <asp:TemplateField HeaderText="StockID" HeaderStyle-CssClass="hideGridColumn" Visible="false" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStockID" Text='<%#DataBinder.Eval(Container.DataItem,"StockID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Part Number" Visible="false" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblPartNumber" Text='<%#DataBinder.Eval(Container.DataItem,"PartNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item No">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"PartNumber") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Stock">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblStock" Text='<%#DataBinder.Eval(Container.DataItem,"Stock") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

<%--

                                        <asp:TemplateField HeaderText="WareHouse No">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblWareHouseNo" Text='<%#DataBinder.Eval(Container.DataItem,"WareHouseNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>





                                        <%--<asp:TemplateField HeaderText="Item Price">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblItemPrice" Text='<%#DataBinder.Eval(Container.DataItem,"ItemPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="WareHouse Name">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblWHName" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ReceiptQty" Visible="false" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblReceiptQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>


