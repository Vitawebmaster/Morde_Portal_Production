<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PaymentNotificationReport.aspx.cs" Inherits="CEMS.WebView.PaymentNotificationReport" %>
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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>

                        
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
                <div class="wrapper">
                    <header></header>
                    <div class="row">


                        <section class="panel">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <h4>
                                                <label>Total Amount : </label>
                                                <asp:Label runat="server" Font-Bold="true" ID="lbl_TotalInvoiceAmount" /></h4>


                                        </div>
                                    </div>
                            <%--    </div>
                                <div class="row">--%>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <h4>
                                                <label>Payable To MFPL : </label>
                                                <asp:Label runat="server" Font-Bold="true" ID="lbl_RecievedAmount" /></h4>


                                        </div>
                                    </div>

                                      <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Invoice Type</label>

                                            <asp:DropDownList runat="server" ID="ddlInvoiceType" class="form-control">
                                                <asp:ListItem Text="Select" Value="0" />
                                                <asp:ListItem Text="F2 - Final Invoice" Value="1" />
                                                <asp:ListItem Text="F6 - Proforma Invoice" Value="2" />
                                            </asp:DropDownList>

                                            <asp:RequiredFieldValidator ErrorMessage="*" ControlToValidate="ddlInvoiceType" ValidationGroup="bgsearch" InitialValue="0" runat="server" />
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button runat="server" ID="btnSaerch" OnClick="btnSaerch_Click" ValidationGroup="bgsearch"
                                                Text="Search" CssClass="btn btn-primary" />

                                            <asp:Button runat="server" ID="btnClear" OnClick="btnClear_Click" Text="Clear" CssClass="btn btn-primary" />

                                        </div>
                                    </div>
                                </div>
                            </div>




                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">

                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView ID="gvPNReport" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="InvoiceNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="InvoiceNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="InvoiceNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Amount" ItemStyle-CssClass="text-right" AccessibleHeaderText="InvoiceAmount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Payment Mode" AccessibleHeaderText="Payment Mode">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymentMode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Instrument No" AccessibleHeaderText="Instrument No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInstrumentNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Paid Amount" AccessibleHeaderText="PaidAmt">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaidAmt" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaidAmt") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Balance Amount" AccessibleHeaderText="BalanceAmt">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBalanceAmt" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmt")  %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Payment Date" AccessibleHeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymentDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WhenEntered") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>


                                                <asp:GridView ID="gvF2" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="InvoiceNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Date" AccessibleHeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString() %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Amount" ItemStyle-CssClass="text-right" AccessibleHeaderText="Invoice Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount") %>'></asp:Label>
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
    </script>
</asp:Content>

