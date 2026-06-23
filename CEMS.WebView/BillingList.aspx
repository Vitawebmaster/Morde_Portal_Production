<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="BillingList.aspx.cs" Inherits="CEMS.WebView.BillingList" %>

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

        <asp:HiddenField runat="server" ID="hfcustomerID" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <%-- <div class="row" style="margin: 0; padding: 0;">
            <div class="Box-Body">
                <div class="box box-primary">
                    <div class="box-header">
                        <div class="col-lg-12">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <asp:Label ID="lblBillingList" runat="server" Text="Billing List" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                </div>
                            </div>

                        </div>
                    </div>--%>
        <div class="wrapper">
            <!-- Billing List form start -->
            <%--       <asp:UpdatePanel ID="upBL" runat="server">
                <ContentTemplate>--%>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <div class="panel-body" id="collapseExample">
                            <br />
                            <div role="form" class="forms-title">
                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <h4>
                                                <label>Total Value : </label>

                                                <asp:Label ID="lblTotalValue" Font-Bold="true" runat="server"></asp:Label></h4>


                                        </div>
                                    </div>
                                    <%--        </div>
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
                                    <div class="col-md-3 hidden">
                                        <div class="form-group">

                                            <label>Filter By</label>
                                            <asp:DropDownList runat="server" ID="ddlSearchBy" class="form-control" OnSelectedIndexChanged="ddlSearchBy_SelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                <asp:ListItem Text="Bill No" Value="BillNo"></asp:ListItem>
                                                <asp:ListItem Text="Bill Date" Value="BillDate"></asp:ListItem>
                                                <asp:ListItem Text="Customer Name" Value="CustomerName"></asp:ListItem>
                                                <%--<asp:ListItem Text="Bill Amount" Value="BillAmount"></asp:ListItem>
                                                        <asp:ListItem Text="Bill Status" Value="BillStatus"></asp:ListItem>--%>
                                                <asp:ListItem Text="SO Number" Value="SONumber"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Bill No</label>
                                            <asp:TextBox ID="txtBillNo" class="form-control" runat="server"></asp:TextBox>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Customer Name</label>
                                            <asp:TextBox ID="txtCustomerName" class="form-control" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" runat="server"></asp:TextBox>

                                            <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustomerName"
                                                UseContextKey="true"
                                                OnClientItemSelected="ClientItemSelected"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>SO Number</label>
                                            <asp:TextBox ID="txtSONumber" onkeypress="return onlyNumbers(this);" class="form-control" runat="server"></asp:TextBox>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtInvoiceNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>From Date</label>
                                            <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>
                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>To Date</label>
                                            <asp:TextBox ID="txtToDate" class="form-control" runat="server"></asp:TextBox>
                                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtProductNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Object type</label>
                                            <asp:DropDownList ID="ddlObjectType" class="form-control" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row pull-right">
                                        <div class="col-md-4">
                                            <br />
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                                        </div>
                                        <div class="col-md-4">
                                            <br />
                                            <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text="Clear" OnClick="Button1_Click" CssClass="btn btn-primary pull-right" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            <%--     </ContentTemplate>
            </asp:UpdatePanel>--%>





            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">
                            List
                          
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">
                                <%--<div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>--%>
                                <asp:GridView runat="server" Width="100%" DataKeyNames="BillId" OnRowDataBound="gvBillingList_RowDataBound" EmptyDataText="There Is No Record" CssClass="table table-striped table-bordered" ID="gvBillingList" AutoGenerateColumns="false" UseAccessibleHeader="true" AllowSorting="true" OnSorting="gvBillingList_Sorting" OnRowCommand="gvBillingList_RowCommand">
                                    <PagerStyle CssClass="gvPagerCss" />
                                    <Columns>
                                        <%--   <asp:TemplateField ItemStyle-Width="40px">
                                                
                                                <HeaderTemplate>
                                                    <asp:CheckBox  onclick="selectall(this);" ID="chkboxSelectAll"  runat="server" />
                                                </HeaderTemplate> 
                                                                                                
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Customer Name" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="CustomerName" AccessibleHeaderText="CustomerName">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Object Type" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="ObjectType" AccessibleHeaderText="Object Type" Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblObjectType" Text='<%#DataBinder.Eval(Container.DataItem,"ObjectType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sales Order Number" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="SalesOrderNo" AccessibleHeaderText="SalesOrderID">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="Label1" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderNo") %>'></asp:Label>
                                                <asp:Label runat="server" ID="lblSalesOrderID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Bill No" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="billNumber" AccessibleHeaderText="BillId">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="Label2" Text='<%#DataBinder.Eval(Container.DataItem,"billNumber") %>'></asp:Label>
                                                <asp:Label runat="server" Visible="false" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%-- <asp:TemplateField HeaderText="CustomerId" SortExpression="CustomerId" AccessibleHeaderText="CustomerId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCustomerId" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerId") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>--%>


                                        <asp:TemplateField HeaderText="Bill Date" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="BillDate" AccessibleHeaderText="WhenCreated">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblWhenCreated" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"BillDate").ToString()).ToString("dd MM yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bill Amount" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="TotalInvoiceAmount" ItemStyle-CssClass="text-right" AccessibleHeaderText="TotalAmt">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblTotalAmt" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount","{0:n2}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Quantity" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="Quantity" ItemStyle-CssClass="text-right" AccessibleHeaderText="Quantity">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity","{0:n2}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Generate PDF" AccessibleHeaderText="Generate PDF" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkGeneratePDF" OnClick="lnkGenenratePDF_Click" Text="Pdf" runat="server"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="View" AccessibleHeaderText="View" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>


                    </div>
                </div>
            </div>
        </div>



    </section>


    <script>
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        };

        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

        //function selectall(chk) {
        //    $('#ctl00_ContentPlaceHolder1_gvBillingList').find("input:checkbox").each(function () {
        //        if (this != chk) {
        //            this.checked = chk.checked;
        //        }
        //    });
        //}

        $("#ctl00_ContentPlaceHolder1_gvBillingList").dataTable();
        $('#gvCalculateLeave').dataTable({
            "bPaginate": true,
            "bLengthChange": false,
            "bFilter": false,
            "bSort": true,
            "bInfo": true,
            "bAutoWidth": false
        });
    </script>
</asp:Content>
