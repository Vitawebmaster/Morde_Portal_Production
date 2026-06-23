<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="POItemList.aspx.cs" Inherits="CEMS.WebView.POItemList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .hideGridColumn {
            display: none;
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

        .auto-style1 {
            width: 436px;
        }

        .auto-style2 {
            width: 432px;
        }

        .auto-style3 {
            width: 440px;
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:HiddenField ID="hfModeofTransportID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <asp:HiddenField runat="server" ID="hfitemid" />
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Purchase Order Item List
                         
                                </header>


                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>From Date:</label>
                                                    <asp:TextBox ID="txtFromDate" runat="server" PlaceHolder="DD-MMM-YYYY" CssClass="form-control form-control-inline input-medium default-date-picker"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>To Date:</label>
                                                    <asp:TextBox ID="txtToDate" runat="server" PlaceHolder="DD-MMM-YYYY" CssClass="form-control form-control-inline input-medium default-date-picker"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status:</label>
                                                    <asp:DropDownList ID="ddlPOStatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Item Description</label>
                                                    <asp:TextBox ID="txtDiscription" PlaceHolder="Description" Height="50px" Font-Size="X-Large" AutoPostBack="true" OnTextChanged="txtDiscription_TextChanged" CssClass="form-control" runat="server" />
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDiscription"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <asp:HiddenField runat="server" Value="-1" ID="hdnItemId" />

                                                </div>
                                            </div>

                                        </div>

                                        <asp:Button runat="server" ID="btnSearch" ValidationGroup="vgSubmit" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary pull-right" />

                                    </div>


                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Purchase Order Item List
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView UseAccessibleHeader="true" CssClass="table table-bordered table-striped gvv" runat="server" ID="gvPOItemList" AutoGenerateColumns="false">

                                            <Columns>

                                                <asp:TemplateField HeaderText="PONumber" AccessibleHeaderText="PONumber">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                               <%-- <asp:TemplateField HeaderText="POItem ID" AccessibleHeaderText="POItem ID">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOItemID" Text='<%#DataBinder.Eval(Container.DataItem,"POItem ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="PO Date" AccessibleHeaderText="PO Date">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPODate" Text='<%#DataBinder.Eval(Container.DataItem,"PO Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Delivery Date" AccessibleHeaderText="Delivery Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDeliveryDate" Text='<%#DataBinder.Eval(Container.DataItem,"Delivery Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Basic Price" ItemStyle-CssClass="text-right" AccessibleHeaderText="Basic Price">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBasicPrice"  Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Basic Price")),2).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Qty" ItemStyle-CssClass="text-right" AccessibleHeaderText="Qty">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblQty"  Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Qty")),2).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice Qty" ItemStyle-CssClass="text-right" AccessibleHeaderText="Invoice Qty">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceQty"  Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Invoice Qty")),2).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Balance Qty" ItemStyle-CssClass="text-right" AccessibleHeaderText="Balance Qty">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBalanceQty"  Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Balance Qty")),2).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Value for Balance Qty" ItemStyle-CssClass="text-right" AccessibleHeaderText="Value for Balance Qty">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblValueforBalanceQty"   Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Value for Balance Qty")),2).ToString("#,##0.##") %>'></asp:Label>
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

            </section>
  </contenttemplate>

    </asp:updatepanel>

    <script>


        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvPOItemList").dataTable();
            });

            //On UpdatePanel Refresh
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $('.gvv').dataTable();
                    }
                });
            };
        };

        function ClientItemSelected(sender, e) {
            $get("<%=hfitemid.ClientID %>").value = e.get_value();
        }

     
        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvPOItemList").dataTable();

            $("ctl00_ContentPlaceHolder1_gvPOItemList").dataTable({
                "bPaginate": true,
                "bLengthChange": true,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
    </script>
</asp:Content>
