<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DisplaySecondarySalesOrder.aspx.cs" Inherits="CEMS.WebView.DisplaySecondarySalesOrder" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
        }

        .hideGridColumn {
            display: none;
        }

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 500px;
            height: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:HiddenField runat="server" ID="hfProductId" />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>

                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">

                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total SO Quantity:-</label>

                                                    <asp:Label ID="lblSO" Font-Bold="true" runat="server"></asp:Label></h4>

                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Invoiced Quantity:-</label>
                                                    <asp:Label ID="lblInvoiced" Font-Bold="true" runat="server"></asp:Label>
                                            </div>
                                        </div>



                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Balance Quantity:-</label>
                                                    <asp:Label ID="lblBalance" Font-Bold="true" runat="server"></asp:Label>
                                            </div>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-md-3" id="dealer" runat="server">
                                            <div class="form-group">
                                                <label>Distributor</label>

                                                <asp:DropDownList ID="ddlDistributor" CssClass="form-control" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>From Date</label>

                                                <asp:TextBox ID="txtFromDate" runat="server" class="form-control" Placeholder="From Date" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>To Date</label>

                                                <asp:TextBox ID="txtToDate" runat="server" class="form-control" Placeholder="To Date" />
                                            </div>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Product Description</label>

                                                <asp:TextBox ID="txtProductDescription" OnTextChanged="txtProductDescription_TextChanged" Placeholder="Product Description" AutoPostBack="true" CssClass="form-control" runat="server"> </asp:TextBox>

                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductDescription"
                                                    UseContextKey="true"
                                                    OnClientItemSelected="ClientItemSelectedProduct"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>

                                                <asp:TextBox ID="txtCustomerName" runat="server" OnTextChanged="txtCustomerName_TextChanged" class="form-control" Placeholder="Customer Name" AutoPostBack="true" />
                                                <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtCustomerName"
                                                    UseContextKey="true"
                                                    OnClientItemSelected="ClientItemSelected"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>



                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>SO Status</label>

                                                <asp:DropDownList ID="ddlSOStatus" CssClass="form-control" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>



                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">

                                                    <table>
                                                        <tr>
                                                            <br />
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 40%">
                                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                    <div class="row">
                                        <%--         <div class="row">
                                            <div class="col-md-12">--%>
                                        <section class="panel">

                                            <div class="panel-body">
                                                <div class="adv-table" style="overflow: scroll;">

                                                    <asp:GridView ID="gvDisplayPrimaryInvoice" AllowSorting="true" OnSorting="gvDisplayPrimaryInvoice_Sorting" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AllowPaging="true" PageSize="10" OnPageIndexChanging="gvDisplayPrimaryInvoice_PageIndexChanging" AutoGenerateColumns="false">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Dealer Name" SortExpression="[Distributor Name]" AccessibleHeaderText="Dealer Name">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Distributor Name]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Location" SortExpression="Location" AccessibleHeaderText="Location">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Customer Name" SortExpression="[Customer Name]" AccessibleHeaderText="Customer Name">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Customer Name]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Customer Location" SortExpression="[Customer Location]" AccessibleHeaderText="Customer Location">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCustomerLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Customer Location]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Delivery Address" SortExpression="[Delivery Address]" AccessibleHeaderText="Delivery Address">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDeliveryAddress" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivery Address]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="SalesOrderNo" SortExpression="SalesOrderNo" AccessibleHeaderText="SalesOrderNo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSalesOrderNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderNo") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="S O Date" SortExpression="[S O Date]" AccessibleHeaderText="S O Date">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSODate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[S O Date]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Product Description" SortExpression="[Product Description]" AccessibleHeaderText="Product Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblProductDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Product Description]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="S O Quantity KG" SortExpression="[S O Quantity KG]" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="S O Quantity KG">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSOQuantityKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[S O Quantity KG]"	,"{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Invoiced Qty KG" SortExpression="[Invoiced Qty KG]" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Invoiced Qty KG">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoicedQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoiced Qty KG]"	,"{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Balance Qty KG" SortExpression="[Balance Qty KG]" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Balance Qty KG">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblBalanceQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Balance Qty KG]"	,"{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                        </Columns>
                                                    </asp:GridView>

                                                </div>
                                            </div>

                                        </section>
                                        <%--       </div>
                                        </div>--%>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </div>

            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnDownloadToExcel" />
            </Triggers>

        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">
        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        }
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }


        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
         }
    </script>

</asp:Content>


