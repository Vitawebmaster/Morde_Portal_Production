<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PrimaryDeliveryPerformanceReport.aspx.cs" Inherits="CEMS.WebView.PrimaryDeliveryPerformanceReport" %>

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
        <asp:HiddenField runat="server" ID="hfDistributorID" />
        <asp:HiddenField runat="server" ID="hfInvoiceStatus" />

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
                                                    <asp:DropDownList ID="ddlDistributor" OnSelectedIndexChanged="ddlDistributor_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control" />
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
                                                    <label>Invoice Status</label>

                                                    <asp:DropDownList ID="ddlInvoiceStatus" OnSelectedIndexChanged="ddlInvoiceStatus_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                                        <asp:ListItem Value="0" Text="Select" />
                                                        <asp:ListItem Value="1" Text="Invoiced" />
                                                        <asp:ListItem Value="2" Text="Delivered" />
                                                    </asp:DropDownList>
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
                                                            <td style="width: 85%">
                                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                                <asp:Button runat="server" ID="btnClear" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-primary" />
                                                            </td>
                                                            <td style="width: 15%">                                                                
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

                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView ID="gvPrimaryDeliveryPerformanceReport" AllowSorting="true" OnSorting="gvPrimaryDeliveryPerformanceReport_Sorting" EmptyDataText="There Is No Record"
                                                    UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Distributor Name" SortExpression="[Distributor Name]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Distributor Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDistributorName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Distributor Name]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Location" SortExpression="Location" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Location">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Number" SortExpression="id" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Number">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Date" SortExpression="[Invoice Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoice Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoiced Qty KG" SortExpression="[Invoiced Qty KG]" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoiced Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoicedQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoiced Qty KG]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Delivery Date" SortExpression="[Delivery Date]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Delivery Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeliveryDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivery Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Delivered Qty KG" SortExpression="[Delivered Qty KG]" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Delivered Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeliveredQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivered Qty KG]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="E1 Customer" SortExpression="[E1 Customer]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="E1 Customer">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblE1Customer" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[E1 Customer]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Delivered in No of Days" SortExpression="[Delivered in No of Days]" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Delivered in No of Days">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDeliveredinNoofDays" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Delivered in No of Days]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Not Delivered Qty KG" SortExpression="[Not Delivered Qty KG]" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Not Delivered Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblNotDeliveredQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Not Delivered Qty KG]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Item Details" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Item Details">
                                                            <ItemTemplate>
                                                                <asp:HyperLink NavigateUrl="#" data-toggle="modal" data-target="#MyDetails" onclick='<%# string.Format("javascript:DisplayInfo(\"{0}\")",Eval("id")) %>' runat="server" ID="lnkDetails" Text="Details" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>

                                                </asp:GridView>



                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                            <!-- GRID VIEW -->
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <%--<div class=""></div>--%>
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

            setTimeout(function () {
                $("#popupopen").click();
            }, 1000);

        }
        function DisplayInfo(id) {


            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "PrimaryDeliveryPerformanceReport.aspx/DisplayInformation",
                data: JSON.stringify({
                    "id": id, "Dealer": $("[id$=hfDistributorID]").val(), "productDescription": $("[id$=hfProductId]").val(), "InvoiceStatus": $("[id$=hfInvoiceStatus]").val(),
                    "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val()
                }),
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



