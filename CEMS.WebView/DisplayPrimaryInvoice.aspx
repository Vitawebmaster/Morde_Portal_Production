<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DisplayPrimaryInvoice.aspx.cs" Inherits="CEMS.WebView.DisplayPrimaryInvoice" %>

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
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">

                    <section class="panel">
                        <header class="panel-heading">
                            Header Data
                                  <span class="tools pull-right">
                                      <%--<div class="profile-pic pull-left">
                                     <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                   </div>--%>
                                      <a class="fa fa-chevron-down" href="javascript:;"></a>
                                  </span>
                        </header>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <asp:UpdatePanel runat="server" ID="updatepanel4">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <h4>
                                                        <label>Total Invoiced Quantity</label>

                                                        <asp:Label ID="lblInvoiced" Font-Bold="true" runat="server"></asp:Label></h4>

                                                </div>
                                            </div>


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <h4>
                                                        <label>Total Reciept Quantity</label>
                                                        <asp:Label ID="lblReciept" Font-Bold="true" runat="server"></asp:Label>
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


                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Select Date Criteria For</label>

                                                    <asp:DropDownList ID="ddlSelectDateCriteriaFor" CssClass="form-control" runat="server">
                                                        <asp:ListItem Text="select" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Invoice Date" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="Delivery Date" Value="2"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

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

                                                    <asp:TextBox ID="txtProductDescription" OnTextChanged="txtProductDescription_TextChanged" AutoPostBack="true" CssClass="form-control" runat="server"> </asp:TextBox>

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
                                                    <label>Invoice Status</label>

                                                    <asp:DropDownList ID="ddlInvoiceStatus" CssClass="form-control" runat="server">
                                                        <asp:ListItem Value="0" Text="Select" />
                                                        <asp:ListItem Value="1" Text="Invoiced" />
                                                        <asp:ListItem Value="2" Text="Delivered" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>PO Type</label>

                                                    <asp:DropDownList ID="ddlPotype" CssClass="form-control" runat="server">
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
                                                                <td style="width: 85%">
                                                                    <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                                </td>
                                                                <td style="width: 15%">
                                                                    <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>

                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnDownloadToExcel" />
                                    </Triggers>
                                </asp:UpdatePanel>

                            </div>
                        </div>
                    </section>
                    <asp:UpdatePanel runat="server" Visible="true" ID="viewdata">
                        <ContentTemplate>
                            <div class="row">
                                <div class="row">
                                    <div class="col-md-12">
                                        <section class="panel">

                                            <div class="panel-body">
                                                <div class="adv-table">

                                                    <asp:GridView ID="gvDisplayPrimaryInvoice" AllowSorting="true" OnSorting="gvDisplayPrimaryInvoice_Sorting" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="DealerName" SortExpression="DealerName" AccessibleHeaderText="DealerName">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Location" SortExpression="Location" AccessibleHeaderText="Location">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="InvoiceNo" SortExpression="InvoiceNo" AccessibleHeaderText="InvoiceNo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:TemplateField HeaderText="Invoice Date" SortExpression="[Invoice Date]" AccessibleHeaderText="Invoice Date">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Date]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Description" SortExpression="Description" AccessibleHeaderText="Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="InvoiceQty" SortExpression="InvoiceQty" ItemStyle-CssClass="text-right" AccessibleHeaderText="InvoiceQty">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInvoiceQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Delivery Date" SortExpression="[Delivery Date]" AccessibleHeaderText="Delivery Date">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDeliveryDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivery Date]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="ReceiptQty" SortExpression="ReceiptQty" ItemStyle-CssClass="text-right" AccessibleHeaderText="ReceiptQty">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblReceiptQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="E1 Customer" SortExpression="[E1 Customer]" AccessibleHeaderText="E1 Customer">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblE1Customer" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[E1 Customer]") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>

                                                </div>
                                            </div>

                                        </section>
                                    </div>
                                </div>
                            </div>
                            <!--Grid view-->
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">
        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        }
       <%-- function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }--%>


        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>

</asp:Content>


