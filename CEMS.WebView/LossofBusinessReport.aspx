<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="LossofBusinessReport.aspx.cs" Inherits="CEMS.WebView.LossofBusinessReport" %>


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
                                                        <label>Total PO Quantity</label>
                                                        <asp:Label ID="lblPO" Font-Bold="true" runat="server"></asp:Label></h4>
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
                                                        <asp:Label ID="lblBalance" Font-Bold="true" runat="server"></asp:Label></h4>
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
                                            <div class="col-md-3" id="Region" runat="server">
                                                <div class="form-group">
                                                    <label>Region</label>
                                                    <asp:DropDownList ID="ddlRegion" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="State" runat="server">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="ASM" runat="server">
                                                <div class="form-group">
                                                    <label>ASM</label>
                                                    <asp:DropDownList ID="ddlASM" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="Executive" runat="server">
                                                <div class="form-group">
                                                    <label>Executive</label>
                                                    <asp:DropDownList ID="ddlExecutive" runat="server" class="form-control" />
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
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <table>
                                                    <tr>
                                                        <br />
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 82%">
                                                            <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                            <asp:Button runat="server" ID="btnClear" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-primary" />
                                                        </td>
                                                        <td style="width: 0%">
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
                                                <asp:GridView ID="gvLossofBusinessReport" EmptyDataText="There Is No Record"
                                                    UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Region Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Region Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblRegionName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RegionName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="State" HeaderStyle-CssClass="text-center" AccessibleHeaderText="State">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblState" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="ASM" HeaderStyle-CssClass="text-center" AccessibleHeaderText="ASM">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblASM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[ASM]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Executive" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Executive">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblExecutive" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Executive]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Dealer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Dealer Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Location" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Location">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblLocation" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Product Description" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Product Description">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProductDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Product Description]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPODate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[PO Date]") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Quantity KG" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO Quantity KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOQuantityKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[PO Quantity KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoiced Qty KG" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoiced Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoicedQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Invoiced Qty KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Balance Qty KG" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Balance Qty KG">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBalanceQtyKG" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Balance Qty KG]","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }


        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>




