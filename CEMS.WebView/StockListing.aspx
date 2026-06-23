<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="StockListing" CodeBehind="StockListing.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .auto-style1 {
            text-align: justify;
        }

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

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">
                <%--<div class="row" style="margin: 0; padding: 0;">--%>
                <%--<div class="box box-primary">--%>
                <%--<div class="box-header">--%>
                <%--<div class="container_order">--%>

                <%--<div class="box-header">
                                    <h3 class="box-title">Display Stock Status</h3>
                                </div>--%>
                <!--body wrapper start-->

                <div class="wrapper">
                    <!-- Dealer replenisment form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">

                                    <span class="title-tools pull-right"></span>
                                </header>
                                <%--<div class="col-sm-3">
                                    <div class="form-group">--%>
                                <div role="form" class="forms-title">
                                    <div class="panel-body">
                                              <div class="row">
                                                    <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Value : </label>

                                                    <asp:Label ID="lblTotalValue" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>
                               <%--     </div>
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

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Product Description </label>
                                                    <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" />
                                                    <cc1:AutoCompleteExtender ID="autoPartandDes1" runat="server" ServiceMethod="GetDes"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDescription"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        UseContextKey="true"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Warehouse Name</label>
                                                    <asp:DropDownList runat="server" ID="ddlWareHouseName" CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <%-- <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Part No</label>
                                        <asp:TextBox ID="txtPartNo" CssClass="form-control" runat="server" AutoPostBack="true" OnTextChanged="txtPartNo_TextChanged" />
                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetParts"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtPartNo"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>
                                </div>--%>


                                            <%-- <div class="col-sm-3">
                                    <div class="form-group">--%>

                                            <div class="col-md-3">
                                                <br />
                                                <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSearch" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />

                                                <asp:Button runat="server" CssClass="btn btn-primary" Text="Clear" OnClick="btnClear_Click" />
                                            </div>
                                            <div class="col-md-2">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upRM" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>

                                            </div>
                                        </div>
                                        <%--<div class="col-sm-4">
                                    <div class="form-group">
                                        <label>&nbsp </label>--%>
                                        <%--<asp:Button runat="server" CssClass="btn btn-primary" ID="btnSearch" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />

                                        <asp:Button runat="server" CssClass="btn btn-primary" Text="Clear"  OnClick="btnClear_Click" />--%>

                                        <%--</div>
                                </div>--%>

                                        <%-- </div>--%>
                                        <%--</div>--%>
                                        <%--</div>--%>

                                        <%--<div class="col-xs-12">--%>
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <div class="checkbox">
                                                </div>


                                                <asp:GridView runat="server" Width="100%" UseAccessibleHeader="true"  EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" ID="gvStockListing" AutoGenerateColumns="False">

                                                    <Columns>
                                                        <asp:TemplateField HeaderText="StockID" HeaderStyle-CssClass="GridHeader" Visible="false" AccessibleHeaderText="StockID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStockID" Text='<%#DataBinder.Eval(Container.DataItem,"StockID") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="WareHouseName" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="WareHouseName">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblWHName" HeaderStyle-CssClass="GridHeader" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                            </ItemTemplate>

                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Item No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Item No" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPartNumber" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblDescription" HeaderStyle-CssClass="GridHeader" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="UOM" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="UOM">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Stock" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-right" AccessibleHeaderText="Stock">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblStock" Text='<%#DataBinder.Eval(Container.DataItem,"Stock") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Unit cost" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-right" AccessibleHeaderText="Unit cost">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblMAP" HeaderStyle-CssClass="GridHeader" Text='<%#DataBinder.Eval(Container.DataItem,"MAP","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Stock Value" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-right" AccessibleHeaderText="Stock Value">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblStockValue" Text='<%#DataBinder.Eval(Container.DataItem,"StockValue","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <%-- <asp:TemplateField HeaderText="UOM">

                                         <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOM") %>'></asp:Label>
                                    </ItemTemplate>
                                    </asp:TemplateField>--%>
                                                    </Columns>

                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <%--</div>--%>
                                        <%--</div>--%>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>

                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>



    <script type="text/javascript">

        //$(function () {
        //    $(".no-print").hide();
        //    // $(".stepwizard").hide(); ///use for hide the stepwizard
        //    $("#ctl00_ContentPlaceHolder1_gvStockListing").dataTable();
        //    //$("#example1").dataTable();
        //    $('#gvStockListing').dataTable({
        //        "bPaginate": true,
        //        "bLengthChange": false,
        //        "bFilter": false,
        //        "bSort": true,
        //        "bInfo": true,
        //        "bAutoWidth": false
        //    });
        //});


    </script>
</asp:Content>

