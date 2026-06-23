<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ARPaymentReport.aspx.cs" Inherits="CEMS.WebView.ARPaymentReport" %>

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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>


                <div class="wrapper">
                    <header>
                        <div class="col-md-1 pull-right">
                                        <br />
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                        <br />
                    </header>
                    <div class="row">


                        <section class="panel">
                            <div class="panel-body">

                                <div class="row">
                                    <div class="col-md-4 pull-left">
                                        <div class="form-group">
                                            <h4>
                                                <label>Total Amount : </label>
                                                <asp:Label runat="server" Font-Bold="true" ID="lbl_TotalInvoiceAmount" /></h4>


                                        </div>
                                    </div>
                                     
                             <%--   </div>

                                <div class="row">--%>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <h4>
                                                <label>Total Amount Recieved : </label>
                                                <asp:Label runat="server" Font-Bold="true" ID="lbl_RecievedAmount" /></h4>


                                        </div>
                                    </div>


                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Customer Name</label>
                                            <asp:TextBox runat="server" ID="txtCustomerName" class="form-control" OnTextChanged="txtSearchTerm_TextChanged" AutoPostBack="true" placeholder="Customer Name" />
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
                                            <br />
                                            <asp:Button runat="server" ID="btnSaerch" OnClick="btnSaerch_Click"
                                                Text="Search" CssClass="btn btn-primary" />
                                            <asp:Button runat="server" ID="btnClear" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-primary" />

                                        </div>
                                    </div>
                                   
                                </div>
                            </div>




                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">

                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView ID="gvARReport" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Customer Name" 	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Mode" 	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Payment Mode">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymentMode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Instrument No" 	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Instrument No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInstrumentNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sales Order Number" 	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Sales Order Number">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSalesOrderNumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Bill Number" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bill Number">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBillNumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BillNumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total Invoice Amtount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Total Invoice Amtount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalInvoiceAmtount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Bill Date" 	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bill Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBillDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"BillDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Recieved Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Recieved Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRecievedAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RecievedAmount","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Balance Amount"	HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Balance Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBalenceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>




                                                    </Columns>
                                                </asp:GridView>



                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                        </section>


                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>


    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }
        $(document).ready(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvPNReport").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });


        });
         function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }


    </script>
</asp:Content>

