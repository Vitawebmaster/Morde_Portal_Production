<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DisplayPurchaseOrdersReport.aspx.cs" Inherits="CEMS.WebView.DisplayPurchaseOrdersReport" %>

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
                                                        <label>Total PO Quantity </label>

                                                        <asp:Label ID="lblPOQuantity" Font-Bold="true" runat="server"></asp:Label></h4>
                                                </div>
                                            </div>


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
                                                        <label>Total Balance Quantity</label>
                                                        <asp:Label ID="lblBalance" Font-Bold="true" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-3" id="dealer" runat="server">
                                                <div class="form-group">
                                                    <label>Distributor</label>

                                                    <asp:DropDownList ID="ddlDistributor" OnSelectedIndexChanged="ddlDistributor_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3" id="Div1" runat="server">
                                                <div class="form-group">
                                                    <label>P O Number</label>

                                                    <asp:DropDownList ID="ddlPONumber" CssClass="form-control" runat="server">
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
                                            <%-- <div class="col-md-3">
                                            <div class="form-group">
                                                <label>P O Month</label>

                                              
                                                <asp:DropDownList ID="ddlPOMonth" CssClass="form-control" runat="server">
                                                    </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>P O Date</label>

                                                <asp:DropDownList ID="ddlPODate" CssClass="form-control" runat="server">
                                                    </asp:DropDownList>
                                            </div>
                                        </div>--%>
                                        </div>


                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Product Description</label>
                                                    <asp:TextBox ID="txtProductDescription" Placeholder="Product Description" OnTextChanged="txtProductDescription_TextChanged" AutoPostBack="true" CssClass="form-control" runat="server"> </asp:TextBox>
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
                                                    <label>PO Status</label>

                                                    <asp:DropDownList ID="ddlPOStatus" CssClass="form-control" runat="server">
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

                                                        <asp:TemplateField HeaderText="PONumber" SortExpression="PONumber" AccessibleHeaderText="PONumber">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPONumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Date" SortExpression="[PO Date]" AccessibleHeaderText="PO Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPODate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[PO Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Product Description" SortExpression="[Product Description]" AccessibleHeaderText="Product Description">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProductDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Product Description]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Quantity KG" SortExpression="[P O Quantity KG]" ItemStyle-CssClass="text-right" AccessibleHeaderText="PO Quantity KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOQuantityKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[P O Quantity KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoiced Qty KG" SortExpression="[Invoiced Qty KG]" ItemStyle-CssClass="text-right" AccessibleHeaderText="Invoiced Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoicedQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoiced Qty KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Balance Qty KG" SortExpression="[Balance Qty KG]" ItemStyle-CssClass="text-right" AccessibleHeaderText="Balance Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBalanceQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Balance Qty KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Po Status" SortExpression="POStatus" ItemStyle-CssClass="text-right" AccessibleHeaderText="Po Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPoStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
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
                            <!--gridview-->

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>


        </div>



    </section>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "More Details") {
                    $(this).val("Hide");
                    $("#collapsethree").show();
                }
                else {
                    $(this).val("More Details");
                    $("#collapsethree").hide();
                }

            });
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

            pageLoad();
        });
        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtPODelvDate").datepick({ dateFormat: 'dd M yyyy' });
        }

        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }
        function DisplayItemPriceInfo(index) {
            //alert(index);
            // call ajax method
            var input = {
                "id": index
            };

            $.ajax({
                type: "POST",
                url: "POForMFPL.aspx/DisplayItemPriceInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#compose-modal").html(data.d);
                }
            });
        }
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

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
