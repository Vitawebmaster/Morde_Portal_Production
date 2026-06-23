<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PurchaseReport.aspx.cs" Inherits="CEMS.WebView.PurchaseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <section style="overflow-x: scroll">
        <asp:HiddenField ID="hfTransportId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="wrapper">
            <!-- Bulk upload forms start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active">
                                    <a href="#PO_List" data-toggle="tab">Purchase Orders</a>
                                </li>
                                <li class="">
                                    <a href="#GR_List" data-toggle="tab">Goods Receipt List</a>
                                </li>
                                <li class="">
                                    <a href="#Inv_List" data-toggle="tab">Invoice List</a>
                                </li>
                                <li class="">
                                    <a href="#PO_Details" data-toggle="tab">PO Details</a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">
                                <div class="tab-pane active" id="PO_List">
                                    <br />
                                    <div class="row">
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upGRL">
                                            <ContentTemplate>


                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>From Date:</label>
                                                        <asp:TextBox ID="txtFromDate" runat="server" Class="form-control"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>To Date:</label>
                                                        <asp:TextBox ID="txtToDate" runat="server" Class="form-control"></asp:TextBox>

                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Purchase Order No:</label>
                                                        <asp:TextBox ID="txtPoNo" class="form-control" runat="server"></asp:TextBox>
                                                        <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>




                                                <%-- <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Invoice No:</label>
                                                <asp:TextBox ID="txtInvoiceNo" class="form-control" runat="server"></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                                <%-- </div>
                                        </div>--%>


                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Status:</label>
                                                        <asp:DropDownList ID="ddlPOStatus1" CssClass="form-control" runat="server"></asp:DropDownList>
                                                        <%--<asp:TextBox ID="txtStatus" class="form-control" runat="server"></asp:TextBox>--%>
                                                        <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>







                                                <%--</div>--%>
                                                <%-- <div class="row">--%>
                                            
                                       </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>



                                        <%--</div>--%>


                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" /><%--onclick="btnSubmit_Click"--%>
                                            </div>
                                        </div>
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvPOList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <%-- OnRowCommand="gvPOList_RowCommand"--%>
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="PO ID" AccessibleHeaderText="PO ID" Visible="false">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOID" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Number" AccessibleHeaderText="PONumber">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="InvoiceNo">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="PO Date" AccessibleHeaderText="POCuurentDate">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOCuurentDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"POCuurentDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="POStatus">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOStatus" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Total Price" AccessibleHeaderText="TotalPrice">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTotalPrice" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%-- <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>--%>


                                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                            <ItemTemplate>

                                                                <asp:LinkButton ID="imbtngvprospectus" Text="Change" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="tab-pane" id="GR_List">
                                        <br />
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                            <ContentTemplate>

                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Product Description:</label>
                                                            <asp:TextBox ID="txtProductNo" class="form-control" runat="server"></asp:TextBox>
                                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                            <%--<cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    UseContextKey="true"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Purchase Order No:</label>
                                                            <asp:TextBox ID="TextBox1" class="form-control" runat="server"></asp:TextBox>
                                                            <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>




                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Invoice No:</label>
                                                            <asp:TextBox ID="txtInvoiceNo" class="form-control" runat="server"></asp:TextBox>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>



                                                </div>





                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>From Date:</label>
                                                            <asp:TextBox ID="TextBox2" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>To Date:</label>
                                                            <asp:TextBox ID="TextBox3" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>


                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" />
                                                <%--OnClick="btnSubmit_Click"--%>
                                            </div>
                                        </div>
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="gvGRList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Purchase Order No" SortExpression="POID" AccessibleHeaderText="Purchase Order No">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOID" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <%-- <asp:TemplateField HeaderText="PurchaseOrderDate" SortExpression="PurchaseOrderNo" AccessibleHeaderText="PurchaseOrderDate">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="PurchaseOrderDate" Text='<%#DataBinder.Eval(Container.DataItem,"POCuurentDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                        <asp:TemplateField HeaderText="GR No" SortExpression="GRNo" AccessibleHeaderText="GRNo">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblGRNo" Text='<%#DataBinder.Eval(Container.DataItem,"GR No") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="GR Date" SortExpression="GRDate" AccessibleHeaderText="GRDate">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblGRDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"GR Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="InvoiceNo">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Date" SortExpression="InvoiceDate" AccessibleHeaderText="InvoiceDate">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Item Description" SortExpression="Description" AccessibleHeaderText="Description">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Qty." SortExpression="POQuantity" AccessibleHeaderText="POQuantity">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lbPOQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"PO Qty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="InvoiceQty" SortExpression="InvoiceQty" AccessibleHeaderText="InvoiceQty">

                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="Receipt Qty." SortExpression="ReceiptQty" AccessibleHeaderText="ReceiptQty">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblReceiptQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Returned Qty." SortExpression="ReversalQty" AccessibleHeaderText="ReversalQty">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblReversalQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReversalQty") %>'></asp:Label>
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
                                    </div>
                                    <div class="tab-pane" id="Inv_List">
                                        <br />
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                                            <ContentTemplate>

                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Product Description:</label>
                                                            <asp:TextBox ID="txtItemNo" class="form-control" runat="server"></asp:TextBox>
                                                            <%--AutoPostBack="true" OnTextChanged="txtItemNo_TextChanged"--%>
                                                            <%--<cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtItemNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    UseContextKey="true"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Purchase Order No:</label>
                                                            <asp:TextBox ID="TextBox7" class="form-control" runat="server"></asp:TextBox>
                                                            <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>


                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Invoice No:</label>
                                                            <asp:TextBox ID="TextBox4" class="form-control" runat="server"></asp:TextBox>


                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>


                                                </div>





                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>From Date:</label>
                                                            <asp:TextBox ID="TextBox5" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>To Date:</label>
                                                            <asp:TextBox ID="TextBox6" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="Button2" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" />
                                                <%--OnClick="btnSubmit_Click"--%>
                                            </div>

                                        </div>
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="gvInvoiceList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="Invoice No">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Payer" SortExpression="Payer" AccessibleHeaderText="Payer">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPayer" Text='<%#DataBinder.Eval(Container.DataItem,"Payer") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--                        <asp:TemplateField HeaderText="PONO" SortExpression="PONO" AccessibleHeaderText="PONO">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPONO" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="Invoice Date" SortExpression="InvoiceDate" AccessibleHeaderText="InvoiceDate">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="SAP Item No" SortExpression="SAPItemNo" AccessibleHeaderText="SAPItemNo">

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

                                                        <asp:TemplateField HeaderText="VAT" SortExpression="VAT" AccessibleHeaderText="VAT">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblVAT" Text='<%#DataBinder.Eval(Container.DataItem,"VAT") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="NetValRs" SortExpression="NetValRs" AccessibleHeaderText="NetValRs">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblNetValRs" Text='<%#DataBinder.Eval(Container.DataItem,"NetValRs") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="InvoiceQty" SortExpression="InvoiceQty" AccessibleHeaderText="InvoiceQty">

                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="TaxRs" SortExpression="TaxRs" AccessibleHeaderText="TaxRs">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblTaxRs" Text='<%#DataBinder.Eval(Container.DataItem,"TaxRs") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="SAPSalesOrder" SortExpression="SAPSalesOrder" AccessibleHeaderText="SAPSalesOrder">

                                                            <ItemTemplate>

                                                                <asp:Label runat="server" ID="lblSAPSalesOrder" Text='<%#DataBinder.Eval(Container.DataItem,"SAPSalesOrder") %>'></asp:Label>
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
                                    </div>
                                    <div class="tab-pane" id="PO_Details">
                                        <br />
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel3">
                                            <ContentTemplate>

                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Product Description:</label>
                                                            <asp:TextBox ID="TextBox8" class="form-control" runat="server"></asp:TextBox>
                                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                            <%--<cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    UseContextKey="true"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                        </div>
                                                    </div>
                                                </div>
                                               <%-- <div class="row">
                                                    <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>From Date:</label>
                                                        <asp:TextBox ID="TextBox13" runat="server" Class="form-control"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>To Date:</label>
                                                        <asp:TextBox ID="TextBox14" runat="server" Class="form-control"></asp:TextBox>

                                                    </div>
                                                </div>
                                                </div>--%>

                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Purchase Order No:</label>
                                                            <asp:TextBox ID="TextBox9" class="form-control" runat="server"></asp:TextBox>
                                                            <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                        </div>
                                                    </div>




                                                  
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Status:</label>
                                                        <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server"></asp:DropDownList>
                                                        <%--<asp:TextBox ID="txtStatus" class="form-control" runat="server"></asp:TextBox>--%>
                                                        <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>



                                                </div>





                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>From Date:</label>
                                                            <asp:TextBox ID="TextBox11" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>To Date:</label>
                                                            <asp:TextBox ID="TextBox12" runat="server" Class="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>


                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="Button3" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" />
                                                <%--OnClick="btnSubmit_Click"--%>
                                            </div>
                                        </div>
                                        <div class="panel-body">
                                            <div class="adv-table"><asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="GridView1" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <%-- OnRowCommand="gvPOList_RowCommand"--%>
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="PO ID" AccessibleHeaderText="PO ID" Visible="false">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOID" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Number" AccessibleHeaderText="PONumber">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="InvoiceNo">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="PO Date" AccessibleHeaderText="POCuurentDate">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOCuurentDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"POCuurentDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="POStatus">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPOStatus" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Total Price" AccessibleHeaderText="TotalPrice">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTotalPrice" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%-- <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>--%>


                                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                            <ItemTemplate>

                                                                <asp:LinkButton ID="imbtngvprospectus" Text="Change" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                    </section>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
