<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PO_TAT_PerformanceTillDeliveryReport.aspx.cs" Inherits="CEMS.WebView.PO_TAT_PerformanceTillDeliveryReport" %>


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
                                            <div class="col-md-3" id="dealer" runat="server">
                                                <div class="form-group">
                                                    <label runat="server" id="lbldealer">Distributor Name</label>

                                                    <asp:DropDownList ID="ddlDistributor" runat="server" class="form-control" />
                                                </div>
                                            </div>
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
                                                            <td style="width: 40%">
                                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                                <asp:Button runat="server" ID="btnClear" Text="Clear" CssClass="btn btn-primary" OnClick="btnClear_Click" />
                                                            </td>
                                                            <td style="width: 40%">
                                                                <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>
                                            <div class="col-md-1 ">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="viewdata" DisplayAfter="0">
                                                    <ProgressTemplate>
                                                        <img src="Images/ajax-loader.gif" />
                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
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
                                <div class="col-md-12">
                                    <section class="panel">

                                        <div class="panel-body" style="overflow: scroll;">
                                            <div class="adv-table">

                                                <asp:GridView ID="gvPO_TAT_PerformanceTillDeliveryReport" AllowSorting="true" OnSorting="gvPO_TAT_PerformanceTillDeliveryReport_Sorting" EmptyDataText="There Is No Record" AllowPaging="true" PageSize="10" OnPageIndexChanging="gvPO_TAT_PerformanceTillDeliveryReport_PageIndexChanging"
                                                    UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Dealer Name" SortExpression="DealerName" HeaderStyle-CssClass="text-center" AccessibleHeaderText="DealerName">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Location" SortExpression="Location" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Location">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="PONumber" SortExpression="PONumber" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PONumber">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPONumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="P O Creation Date" SortExpression="[P O Creation Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="P O Creation Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOCreationDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[P O Creation Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="P O Raise Date" SortExpression="[P O Raise Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="P O Raise Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPORaiseDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[P O Raise Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Proforma Date" SortExpression="[Proforma Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Proforma Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProformaDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Proforma Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Notification Date" SortExpression="[Payment Notification Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Payment Notification Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymentNotificationDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Payment Notification Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice Date" SortExpression="[Invoice Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Delivery Date" SortExpression="[Delivery Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Delivery Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeliveryDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivery Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="P O Quantity KG" SortExpression="[P O Quantity KG]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="P O Quantity KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOQuantityKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[P O Quantity KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Proforma Quantity Kg" SortExpression="[Proforma Quantity Kg]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Proforma Quantity Kg">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProformaQuantityKg" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Proforma Quantity Kg]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice Quantity Kg" SortExpression="[Invoice Quantity Kg]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Quantity Kg">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceQuantityKg" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Quantity Kg]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Delivery Quantity Kg" SortExpression="[Delivery Quantity Kg]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Delivery Quantity Kg">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeliveryQuantityKg" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivery Quantity Kg]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Creation to Raise PO" SortExpression="[PO Creation to Raise PO]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO Creation to Raise PO">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOCreationtoRaisePO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[PO Creation to Raise PO]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Raise PO to Proforma Invoice" SortExpression="[Raise PO to Proforma Invoice]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Raise PO to Proforma Invoice">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRaisePOtoProformaInvoice" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Raise PO to Proforma Invoice]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Proforma Invoice to Payment Notification" SortExpression="[Proforma Invoice to Payment Notification]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Proforma Invoice to Payment Notification">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProformaInvoicetoPaymentNotification" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Proforma Invoice to Payment Notification]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment to Invoice" SortExpression="[Payment to Invoice]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Payment to Invoice">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymenttoInvoice" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Payment to Invoice]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice to Delivery" SortExpression="[Invoice to Delivery]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice to Delivery">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoicetoDelivery" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice to Delivery]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Proforma Invoice Amt Rs" SortExpression="[Proforma Invoice Amt Rs]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Proforma Invoice Amt Rs">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProformaInvoiceAmtRs" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Proforma Invoice Amt Rs]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Notification Amt" SortExpression="[Payment Notification Amt]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Payment Notification Amt">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPaymentNotificationAmt" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Payment Notification Amt]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>



                                                    </Columns>

                                                </asp:GridView>



                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                            <!--grid data-->
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
        <%--    <div class=""></div>--%>
        <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="MyDetails" class="modal fade">
        </div>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }
        $("[id*=btnModalPopup]").live("click", function () {
            $("#modal_dialog").dialog({
                title: "jQuery Modal Dialog Popup",
                buttons: {
                    Close: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true
            });
            return false;
        });

        function openpopup() {
            debugger;
            setTimeout(function () {
                $("#popupopen").click();
            }, 1000);

        }


        function DisplayInfo(id) {
            debugger;

            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "PrimaryDeliveryPerformanceReport.aspx/DisplayInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    console.log(data.d);
                    $("#MyDetails").html(data.d);
                }
            });
        }

        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>




