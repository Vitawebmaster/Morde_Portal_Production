<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DisplaySecondarySalesInvoice.aspx.cs" Inherits="CEMS.WebView.DisplaySecondarySalesInvoice" %>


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
                                                    <label>Total Quantity:-</label>
                                                    <asp:Label ID="lblQuantity" Font-Bold="true" runat="server"></asp:Label>
                                                </h4>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Invoice Amount:-</label>

                                                    <asp:Label ID="lblTotalInvoiceAmt" Font-Bold="true" runat="server"></asp:Label></h4>

                                            </div>
                                        </div>




                                    </div>
                                    <div class="row">
                                        <div class="col-md-3" id="dealer" runat="server">
                                            <div class="form-group">
                                                <label runat="server" id="lbldealer">Distributor Name</label>

                                                <asp:DropDownList ID="ddlDistributor" runat="server" class="form-control">
                                                </asp:DropDownList>


                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Product Discription</label>

                                                <asp:TextBox ID="txtProductDescription" runat="server" class="form-control" OnTextChanged="txtProductDescription_TextChanged" Placeholder="Product Discription" AutoPostBack="true" />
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

                                                <asp:TextBox ID="txtCustomerName" runat="server" class="form-control" OnTextChanged="txtCustomerName_TextChanged" Placeholder="Customer Name" AutoPostBack="true" />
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
                                    </div>

                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>From Date</label>

                                                <asp:TextBox ID="txtFromDate" runat="server" class="form-control" Placeholder="From Date" />
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>To Date</label>

                                                <asp:TextBox ID="txtToDate" runat="server" class="form-control" Placeholder="To Date" />
                                            </div>
                                        </div>




                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <table>
                                                    <tr>
                                                        <br />
                                                    </tr>
                                                    <tr>
                                                        <td style="width:60%">
                                                            <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                            <asp:Button runat="server" ID="btnClear" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-primary" />
                                                        </td>
                                                        <td style="width: 25%">
                                                            <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                        </td>
                                                    </tr>
                                                </table>

                                            </div>
                                        </div>
                                        <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                <ProgressTemplate>

                                                    <img src="Images/ajax-loader.gif" />

                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                    </div>

                                    <div class="row">

                                        <section class="panel">

                                            <div class="panel-body">
                                                <div class="adv-table">

                                                    <asp:GridView ID="gvDisplaySecondarySalesInvoice" AllowSorting="true" OnSorting="gvDisplaySecondarySalesInvoice_Sorting" EmptyDataText="There Is No Record"
                                                        UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Distributor Name" SortExpression="[Distributor Name]" AccessibleHeaderText="Distributor Name">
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

                                                            <asp:TemplateField HeaderText="Invoice Number" SortExpression="[Invoice Number]" AccessibleHeaderText="SalesOrderNo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoiceNumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Number]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Invoice Date" SortExpression="[Invoice Date]" AccessibleHeaderText="S O Date">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Date]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Product Description" SortExpression="[Product Description]" AccessibleHeaderText="Product Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblProductDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Product Description]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Quantity KG" ItemStyle-HorizontalAlign="Right" SortExpression="[Quantity KG]" AccessibleHeaderText="Quantity KG">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblQuantityKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Quantity KG]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total Invoice Amount" ItemStyle-HorizontalAlign="Right" SortExpression="[Total Invoice Amount]" AccessibleHeaderText="Total Invoice Amount">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblTotalInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Total Invoice Amount]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </section>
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

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>





