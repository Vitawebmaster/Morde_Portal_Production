<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="true" CodeBehind="StockMovementReport.aspx.cs" Inherits="CEMS.WebView.StockMovementReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>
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
    </style>
 
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <%-- <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">
                    <div class="box-header">
                        <h3 class="box-title">Stock Movement Report</h3>
                    </div>
                </div>
                <div class="Box-Body">--%>

        <%--      <div class="col-sm-12">--%>

        <div class="wrapper">
            <!-- Stock Movement Report  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                       
                           <%-- <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>--%>
                        </header>
                        <%--  <div class="box-header">

                        <div class="container_order" id="divInvoiceList">--%>

<%--                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upGRL">
                            <ContentTemplate>--%>
                                <div class="panel-body>
                                    <form role="form" class="forms-title">
                                            <div class="panel-body" >
                                        <div class="col-sm-12">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <label>WareHouse Name</label>
                                                    <asp:DropDownList runat="server" ID="ddlWHName" class="form-control" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </div>
                                                <%--<asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                        <asp:ListItem Text="Byculla" Value="Byculla"></asp:ListItem>
                                                        <asp:ListItem Text="Thane" Value="Thane"></asp:ListItem>--%>
                                            </div>
                                            <%-- <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Invoice No:</label>
                                                    <asp:TextBox ID="txtInvoiceNo" class="form-control" runat="server"></asp:TextBox>

                                                </div>
                                            </div>--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Item No:</label>
                                                    <asp:TextBox ID="txtItemNo" AutoPostBack="true" class="form-control" runat="server"> </asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtItemNo"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>From Date:</label>
                                                    <asp:TextBox ID="txtFromDate" runat="server" Class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>To Date:</label>
                                                    <asp:TextBox ID="txtToDate" runat="server" Class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                                   </div>
                                                </div>
                                             </form>
                                </div>
                          <%--  </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Stock Movement Report List
                           <%-- <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate"  />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" />
                            </span>--%>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <%--  <div class="display table table-striped" align="center">--%>
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>
                                <asp:GridView runat="server" Width="100%" EmptyDataText="There is No Record" CssClass="table table-striped table-bordered" ID="gvStockMovementReport" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="40px">
                                            <HeaderTemplate>
                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description" SortExpression="Description" AccessibleHeaderText="Description ">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transaction Date" SortExpression="POReceiptDate" AccessibleHeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPOReceiptDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOM Name" SortExpression="UOMName" AccessibleHeaderText="UOMName">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transaction Type" SortExpression="ObjectType" AccessibleHeaderText="ObjectType">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblObjectType" Text='<%#DataBinder.Eval(Container.DataItem,"ObjectType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="WareHouse Name" SortExpression="WHName" AccessibleHeaderText="WHName">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblWHName" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity" SortExpression="ReceiptQty" AccessibleHeaderText="Qty">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblReceiptQty" Text='<%#DataBinder.Eval(Container.DataItem,"Qty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="Reversal Qty" SortExpression="ReversalQty" AccessibleHeaderText="ReversalQty">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblReversalQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReversalQty") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Object No" SortExpression="Object No" AccessibleHeaderText="ObjectNo">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblObjectNo" Text='<%#DataBinder.Eval(Container.DataItem,"ObjectNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:TemplateField HeaderText="Return Qty" SortExpression="ReturnQty" AccessibleHeaderText="ReturnQty">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblReturnQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReturnQty") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                                        <%--<asp:TemplateField HeaderText="SAP Item No" SortExpression="SAPItemNo" AccessibleHeaderText="SAPItemNo">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblSAPItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"SAPItemNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Item Description" SortExpression="ItemDesc" AccessibleHeaderText="ItemDesc">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblItemDesc" Text='<%#DataBinder.Eval(Container.DataItem,"ItemDesc") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Invoice Qty" SortExpression="InvoiceQty" AccessibleHeaderText="InvoiceQty">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Unit Measure" SortExpression="UOMID" AccessibleHeaderText="UOMID">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblUOMID" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="MRP" SortExpression="MRP" AccessibleHeaderText="MRP">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblMRP" Text='<%#DataBinder.Eval(Container.DataItem,"MRP") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="CST" SortExpression="CST" AccessibleHeaderText="CST">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblCST" Text='<%#DataBinder.Eval(Container.DataItem,"CST") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                                        --%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>

    </section>
    <script>
       function pageLoad() {
         
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'yyyy-mm-dd' });


        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvStockMovementReport').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
