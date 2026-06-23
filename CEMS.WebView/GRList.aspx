<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="GRList.aspx.cs" Inherits="CEMS.WebView.GRList" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>

    <style type="text/css">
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
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:UpdatePanel ID="upBL" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="wrapper">
                    <!-- Good Receipts List  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">


                                <%-- <div class="Box-Body">
                            <div class="col-sm-12">
                                <div class="container_order" id="divGRList">--%>
                                <%--  <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upGRL">
                        <ContentTemplate>--%>
                                <div class="panel-body ">
                                    <asp:UpdatePanel ID="upGRL" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="panel-body ">
                                                <div role="form" class="forms-title">
                                                    <%--  <div class="panel-body ">--%>
                                                    <%--     <div class="col-sm-12">--%>
                                                    <%--<div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Filter By</label>
                                                <asp:DropDownList runat="server" ID="ddlSearchBy" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchBy_SelectedIndexChanged">
                                                    <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                    <asp:ListItem Text="Date" Value="Date"></asp:ListItem>
                                                    <asp:ListItem Text="PO No" Value="POID"></asp:ListItem>
                                                    <asp:ListItem Text="Invoice No" Value="InvoiceNo"></asp:ListItem>
                                                    <asp:ListItem Text="Item ID" Value="ItemID"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                      </div> --%>
                                                    <div class="row" >

                                                        <div class="col-md-4">
                                                            <div class="form-group">

                                                                <h4>
                                                                    <label>Total Value : </label>

                                                                    <asp:Label ID="lblTotalValue" Font-Bold="true" runat="server"></asp:Label></h4>


                                                            </div>
                                                        </div>
                                                        <%-- </div>
                                                            <div class="row">--%>
                                                        <div class="col-md-4">
                                                            <div class="form-group">

                                                                <h4>
                                                                    <label>Total Quantity in Kg: </label>

                                                                    <asp:Label ID="lblTotalQuantity" Font-Bold="true" runat="server"></asp:Label></h4>


                                                            </div>
                                                        </div>


                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Purchase Order No:</label>
                                                                <asp:TextBox ID="txtPoNo" onkeypress="return onlyNumbers(this);" class="form-control" runat="server"></asp:TextBox>
                                                                <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Invoice No:</label>
                                                                <asp:TextBox ID="txtInvoiceNo" onkeypress="return onlyNumbers(this);" class="form-control" runat="server"></asp:TextBox>
                                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Product Description:</label>
                                                                <asp:TextBox ID="txtProductNo" class="form-control" runat="server"></asp:TextBox>
                                                                <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                                    MinimumPrefixLength="1"
                                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                    TargetControlID="txtProductNo"
                                                                    CompletionListCssClass="completionList"
                                                                    CompletionListItemCssClass="listItem"
                                                                    UseContextKey="true"
                                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                </cc1:AutoCompleteExtender>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--  <div class="box-body">
                            <div class="col-sm-12">
                                <div class="col-sm-4">
                                    <div class="form-group">--%>
                                                    <div class="row">
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>From Date:</label>
                                                                <asp:TextBox ID="txtFromDate" runat="server" Class="form-control"></asp:TextBox>

                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>To Date:</label>
                                                                <asp:TextBox ID="txtToDate" runat="server" Class="form-control"></asp:TextBox>

                                                            </div>

                                                        </div>

                                                        <%-- <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text=" Purchase Order List" OnClick="Button1_Click" CssClass="btn btn-primary pull-right" />
                                        <asp:Button runat="server" ID="Button2" ValidationGroup="vgSubmit" Text="Invoice List" OnClick="Button2_Click" CssClass="btn btn-primary pull-right" />--%>
                                                    </div>
                                                    <%-- </div>--%>
                                                    <%--   </div>--%>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    GR List
                                      <div class="col-md-1 pull-right">
                                          <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upBL" DisplayAfter="0">
                                              <ProgressTemplate>

                                                  <img src="Images/ajax-loader.gif" />

                                              </ProgressTemplate>
                                          </asp:UpdateProgress>
                                      </div>
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <%--  <div class="display table table-striped" align="center">--%>
                                        <div class="chbSelAll">
                                            <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                        </div>
                                        <asp:GridView runat="server" Width="100%"  CssClass="table table-striped table-bordered gvv" ID="gvGRList" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvGRList_RowCommand">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>

                                                <asp:TemplateField HeaderText="GRID" HeaderStyle-CssClass="text-center" Visible="false" SortExpression="POID" AccessibleHeaderText="GoodsReceiptID">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOID" Text='<%#DataBinder.Eval(Container.DataItem,"POReceiptID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="GoodsReceiptID" HeaderStyle-CssClass="text-center" Visible="false" SortExpression="POReceiptID" AccessibleHeaderText="Purchase Order No">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOReceiptID" Text='<%#DataBinder.Eval(Container.DataItem,"POReceiptID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%-- <asp:TemplateField HeaderText="PurchaseOrderDate" SortExpression="PurchaseOrderNo" AccessibleHeaderText="PurchaseOrderDate">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="PurchaseOrderDate" Text='<%#DataBinder.Eval(Container.DataItem,"POCuurentDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="GR No" HeaderStyle-CssClass="text-center" SortExpression="GRNo" AccessibleHeaderText="GRNo">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblGRNo" Text='<%#DataBinder.Eval(Container.DataItem,"GR No") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="GR Date" HeaderStyle-CssClass="text-center" SortExpression="GRDate" AccessibleHeaderText="GRDate">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblGRDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"GR Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="text-center" SortExpression="InvoiceNo" AccessibleHeaderText="InvoiceNo">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%--                                        <asp:TemplateField HeaderText="Invoice Date" SortExpression="InvoiceDate" AccessibleHeaderText="InvoiceDate">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"GR Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Item Description" HeaderStyle-CssClass="text-center" SortExpression="Description" AccessibleHeaderText="Description">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Receipt Qty." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" SortExpression="ReceiptQty" AccessibleHeaderText="ReceiptQty">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblReceiptQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Net Value" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" SortExpression="Net Value" AccessibleHeaderText="Net Value">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblNetValue" Text='<%#DataBinder.Eval(Container.DataItem,"NetValue","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               <%-- <asp:TemplateField  HeaderText="Returned Qty." HeaderStyle-CssClass="text-center" Visible="false" SortExpression="ReversalQty" AccessibleHeaderText="ReversalQty">

                                                    <ItemTemplate>

                                                        <asp:Label  runat="server" ID="lblReversalQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReversalQty","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="View" AccessibleHeaderText="View" HeaderStyle-CssClass="text-center">

                                                    <ItemTemplate>

                                                        <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:TemplateField HeaderText="Status" SortExpression="IsActive" AccessibleHeaderText="Status">

                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                                            </Columns>
                                        </asp:GridView>







                                    </div>

                                </div>
                            </section>
                        </div>
                    </div>

                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
    <script>

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $('.gvv').dataTable();
                    }
                });
            };
        }

        $(document).ready(function () {

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvGRList").dataTable();
            $('#ctl00_ContentPlaceHolder1_gvGRList').dataTable({
                "bPaginate": true,
                "bLengthChange": true,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });

        });



        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvGRList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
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




    </script>
</asp:Content>
