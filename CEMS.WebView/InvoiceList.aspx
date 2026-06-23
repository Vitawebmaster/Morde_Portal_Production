<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="InvoiceList.aspx.cs" Inherits="CEMS.WebView.InvoiceList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
        <%-- <div class="box-body">
            <div class="container_order" id="divGRList">--%>


        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upGRL">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <div class="row hidden">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Filter By</label>
                                                <asp:DropDownList runat="server" ID="ddlSearchBy" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchBy_SelectedIndexChanged">
                                                    <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                    <asp:ListItem Text="Date" Value="Date"></asp:ListItem>
                                                    <asp:ListItem Text="Invoice No" Value="InvoiceNo"></asp:ListItem>
                                                    <asp:ListItem Text="Product Description" Value="ItemNo"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>

                                        </div>
                                    </div>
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

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Invoice No:</label>
                                                <asp:TextBox ID="txtInvoiceNo" class="form-control" runat="server"></asp:TextBox>


                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Product Description:</label>
                                                <asp:TextBox ID="txtItemNo" class="form-control" runat="server"></asp:TextBox>
                                                <%--AutoPostBack="true" OnTextChanged="txtItemNo_TextChanged"--%>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtItemNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    UseContextKey="true"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <%--<cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtItemNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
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
                                        <div class="row">
                                        </div>
                                        <div class="col-md-1 pull-right">

                                            <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text="Clear" OnClick="Button1_Click" CssClass="btn btn-primary fa-pull-right" />
                                        </div>
                                        <div class="col-md-1 pull-right">
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" OnClick="btnSubmit_Click" CssClass="btn btn-primary fa-pull-right" />
                                        </div>
                                    </div>
                                    <%--  <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text=" Purchase Order List" OnClick="Button1_Click" CssClass="btn btn-primary pull-right" />
                                    <asp:Button runat="server" ID="Button2" ValidationGroup="vgSubmit" Text="Gr List" OnClick="Button2_Click" CssClass="btn btn-primary fa-pull-right" />--%>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <div class="row">
                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                    <ContentTemplate>
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Invoice List
                                      <div class="col-md-1 pull-right">
                                          <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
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
                                        <%--   <div class="row" style="position: relative; top=20%;">--%>
                                        <asp:GridView runat="server" Width="100%" EmptyDataText="There Is No Record" OnRowCommand="gvInvoiceList_RowCommand" OnRowDataBound="gvInvoiceList_RowDataBound" CssClass="table table-striped table-bordered" ID="gvInvoiceList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="Invoice No">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                 <asp:TemplateField HeaderText="Invoice Type"  SortExpression="Invoice Type" AccessibleHeaderText="Invoice Type">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceType" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- <asp:TemplateField HeaderText="Payer" SortExpression="Payer" AccessibleHeaderText="Payer">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPayer" Text='<%#DataBinder.Eval(Container.DataItem,"Payer") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                                <%-- <asp:TemplateField HeaderText="PONO" SortExpression="PONO" AccessibleHeaderText="PONO">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPONO" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Invoice Date" SortExpression="InvoiceDate" AccessibleHeaderText="InvoiceDate">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate")).ToString("dd/MMM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Invoice Qty" ItemStyle-CssClass="text-right" SortExpression="InvoiceQty" AccessibleHeaderText="InvoiceQty">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="NetValRs" SortExpression="NetValRs" ItemStyle-CssClass="text-right" AccessibleHeaderText="NetValRs">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblNetValRs" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetValRs")).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>




                                                <asp:TemplateField HeaderText="SAPSalesOrder" SortExpression="SAPSalesOrder" AccessibleHeaderText="SAPSalesOrder">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblSAPSalesOrder" Text='<%#DataBinder.Eval(Container.DataItem,"SAPSalesOrder") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Good Receipt" Visible="false" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center ">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkGr" Text="Receipt" CommandName="cmdReceipt" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </ContentTemplate>

                </asp:UpdatePanel>

            </div>
        </div>
    </section>
    <script>
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        };


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvInvoiceList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
