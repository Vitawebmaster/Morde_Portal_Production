<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DetailedSummaryReportForDealers.aspx.cs" Inherits="CEMS.WebView.DetailedSummaryReportForDealers" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .stepwizard-step p {
            margin-top: 10px;
        }

        .stepwizard-row {
            display: table-row;
        }

        .stepwizard {
            display: table;
            width: 100%;
            position: relative;
        }

        .stepwizard-step button[disabled] {
            opacity: 1 !important;
            filter: alpha(opacity=100) !important;
        }

        .stepwizard-row:before {
            top: 14px;
            bottom: 0;
            position: absolute;
            content: " ";
            width: 100%;
            height: 1px;
            background-color: #ccc;
            z-order: 0;
        }

        .stepwizard-step {
            display: table-cell;
            text-align: center;
            position: relative;
        }

        .btn-circle {
            width: 30px;
            height: 30px;
            text-align: center;
            padding: 6px 0;
            font-size: 12px;
            line-height: 1.428571429;
            border-radius: 15px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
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

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <div class="panel-body">
                                    <header>
                                        <br />
                                    </header>
                                    <br />
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-lg-9">
                                                <div class="col-lg-12">
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>Document Type(*)</label>
                                                                <asp:DropDownList ID="ddlDocumnetType" class="form-control" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlDocumnetType_SelectedIndexChanged">
                                                                    <asp:ListItem Text="Select" Value="0" />
                                                                    <asp:ListItem Text="Primary Purchase Orders" Value="1" />
                                                                    <asp:ListItem Text="Secondary Sales Orders" Value="2" />
                                                                    <asp:ListItem Text="Secondary Billing List" Value="3" />
                                                                    <asp:ListItem Text="Primary Goods Receipts" Value="4" />
                                                                    <asp:ListItem Text="Primary Invoice" Value="5" />
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvDocumnetType" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="ddlDocumnetType" InitialValue="0" Text="Select the Document Type" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>From Date</label>
                                                                <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator111" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="txtFromDate" Text="**" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>To Date</label>
                                                                <asp:TextBox ID="txtToDate" class="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator211" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="txtToDate" Text="**" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>


                                                        <div class="col-lg-3 hidden">
                                                            <div class="form-group">
                                                                <label>Product Category</label>
                                                                <asp:DropDownList ID="ddlProductCategory" class="form-control" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>Product Division</label>
                                                                <asp:DropDownList ID="ddlProductDivision" OnSelectedIndexChanged="ddlProductDivision_SelectedIndexChanged" AutoPostBack="true" class="form-control" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>Product Description</label>
                                                                <asp:DropDownList ID="ddlProductDescription" class="form-control" runat="server"></asp:DropDownList>


                                                            </div>
                                                        </div>

                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                            </div>
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                            </div>
                                                        </div>
                                                    </div>

                                                 

                                                   
                                                </div>
                                            </div>
                                            <div class="col-lg-3">
                                                <div class="col-lg-12">
                                                    <div class="row">
                                                        <div class="col-lg-6">
                                                            <h4>
                                                                <label>Total Value : </label>
                                                            </h4>
                                                        </div>
                                                        <div class="col-lg-6 pull-right">
                                                            <h4>
                                                                <asp:Label Visible="true" ID="lbltotalValue" Font-Bold="true" runat="server" />
                                                            </h4>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="form-group">
                                                            <div class="col-lg-6">
                                                                <h4>
                                                                    <label>Total Quantity : </label>
                                                                </h4>
                                                            </div>
                                                            <div class="col-lg-6 pull-right">
                                                                <h4>
                                                                    <asp:Label Visible="true" ID="lblQuantity" Font-Bold="true" runat="server" />
                                                                </h4>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">

                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnclear" CssClass="btn btn-primary " OnClick="btnclear_Click" runat="server" Text="clear" />
                                            </div>
                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnsearch" CssClass="btn btn-primary " ValidationGroup="btnsumbmit" OnClick="btnsearch_Click" runat="server" Text="Search" />
                                            </div>


                                        </div>


                                    </div>
                                </div>
                            </div>



                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            Report
                                            <div class="col-md-1 pull-right">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </div>
                                        </header>
                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered"
                                                    EmptyDataText="Data Not Found" runat="server" ID="gvsummaryreport" AutoGenerateColumns="true" OnRowDataBound="gvsummaryreport_RowDataBound"
                                                    UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <%--  <FooterStyle  Font-Bold="true"  BackColor="#e4e4e4"  HorizontalAlign="Right" />--%>
                                                    <Columns>
                                                        <%--     <asp:TemplateField HeaderText="Product Description" AccessibleHeaderText="Product Description">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProductDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                             <FooterTemplate>Total
                                                                <asp:Label ID="lblProduct_Description"  runat="server" />
                                                            </FooterTemplate>   
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Opening Stock" ItemStyle-CssClass="text-right" AccessibleHeaderText="Opening Stock">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOpeningStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Opening Stock") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:Label ID="lblOpening_Stock" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Receipts" ItemStyle-CssClass="text-right" AccessibleHeaderText="Receipts">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblReceipts" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Reciept") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate >
                                                                <asp:Label ID="lbl_Receipts" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Stock - In - Transit" ItemStyle-CssClass="text-right" AccessibleHeaderText="Stock - In - Transit">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblStockInTransit" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Stock In Transit") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:Label ID="lbl_StockInTransit" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total Stock" ItemStyle-CssClass="text-right" AccessibleHeaderText="Total Stock">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Total Stock") %>'></asp:Label>
                                                            </ItemTemplate>
                                                             <FooterTemplate>
                                                                <asp:Label ID="lbl_TotalStock" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Secondary Sale" ItemStyle-CssClass="text-right" AccessibleHeaderText="Secondary Sale">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSecondarySale" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Secondary Sale") %>'></asp:Label>
                                                            </ItemTemplate>
                                                             <FooterTemplate>
                                                                <asp:Label ID="lbl_SecondarySale" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Closing Stock" ItemStyle-CssClass="text-right" AccessibleHeaderText="Closing Stock">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblClosingStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Closing Stock") %>'></asp:Label>
                                                            </ItemTemplate>
                                                             <FooterTemplate>
                                                                <asp:Label ID="lbl_ClosingStock" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Orders in Hand" ItemStyle-CssClass="text-right" AccessibleHeaderText="Orders in Hand">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblOrdersinHand" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Orders in Hand") %>'></asp:Label>
                                                            </ItemTemplate>
                                                              <FooterTemplate>
                                                                <asp:Label ID="lbl_OrdersinHand" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Closing Stock On" ItemStyle-CssClass="text-right" AccessibleHeaderText="Closing Stock">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblClosingStockon" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Closing Stock as on") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <FooterTemplate>
                                                                <asp:Label ID="lbl_ClosingStockon" runat="server" />
                                                            </FooterTemplate>
                                                        </asp:TemplateField>--%>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>



                        </div>
                    </div>

                </div>



                </div>
            </section>

        </ContentTemplate>
    </asp:UpdatePanel>




    <script>

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };
    </script>

</asp:Content>


