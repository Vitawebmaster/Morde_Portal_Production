<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="AccountStatement.aspx.cs" Inherits="CEMS.WebView.AccountStatement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <section class="content" style="overflow-x: scroll">
        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
            <ContentTemplate>
                
                <div class="wrapper">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                    <!-- Dealer replenisment form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">

                                    <span class="title-tools pull-right">
                                        <button class="btn btn-new" type="button" value="add new" id="btnadd" data-toggle="collapse" href="#collapseexample" aria-expanded="false" aria-controls="collapseexample"><i class="fa fa-plus"></i>Add new</button>
                                    </span>
                                    <br />
                                    <span></span>
                                </header>
                                <div class="panel-body collapse" id="collapseexample">

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Customer Name</label>
                                                <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" ValidationGroup="btnSummary"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetCustomerName"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtCustomerName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:RequiredFieldValidator ID="rfvcustomerName" runat="server" ValidationGroup="btnSummary" ControlToValidate="txtCustomerName" Text="*"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" ValidationGroup="btnSummary"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" Text="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group" aria-required="true">
                                                <label>To Date</label>
                                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" ValidationGroup="btnSummary"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" Text="*"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>





                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSummary" Text="Summary" OnClick="btnSummary_Click" />
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDetails" Text="Details" OnClick="btnDetails_Click" />
                                    <div id="divSamp">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- Dealer replenisment form end -->

                    <!-- Dealer replenisment list start -->
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Account Statement List
                            
                                </header>
                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView ID="gvAccountStatement" EmptyDataText="There Is No Record" UseAccessibleHeader="true" runat="server" class="display table table-striped" AutoGenerateColumns="false">
                                            <Columns>

                                                <%-- <asp:TemplateField ItemStyle-Width="40px">

                                                        <HeaderTemplate>
                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <div class="GridCheckBox">
                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                            </div>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Bill ID" AccessibleHeaderText="Bill ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBillID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BillID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SO Number" AccessibleHeaderText="SO Number">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSONumber" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SONumber") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PaymentTerm" AccessibleHeaderText="PaymentTerm">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPaymentTermId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentTerm") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total BillAmount" AccessibleHeaderText="Total BillAmount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalBillAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TotalBillAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="BalanceAmount" AccessibleHeaderText="BalanceAmount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBalanceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="SO Date" AccessibleHeaderText="SO Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSODate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SODate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Bill Date" AccessibleHeaderText="Bill Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBillDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BillDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Due Date" AccessibleHeaderText="Due Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDueDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DueDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                        <asp:GridView ID="gvAccountStatementDetail" runat="server" UseAccessibleHeader="true" class="display table table-striped" AutoGenerateColumns="false">
                                            <Columns>
                                                <%--<asp:TemplateField ItemStyle-Width="40px">

                                                        <HeaderTemplate>
                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <div class="GridCheckBox">
                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                            </div>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Transaction Type" AccessibleHeaderText="Transaction Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTransactionType" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TransactionType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mode" AccessibleHeaderText="Mode">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPaymentMode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Document No" AccessibleHeaderText="Document No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblInstrumentNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DocumentNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Amount" AccessibleHeaderText="Amount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Amount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                    <!-- Dealer replenisment list end -->
                </div>
                    
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        };
        $(document).ready(function () {
            $(function () {
                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvAccountStatement").dataTable();
                //$("#example1").dataTable();
                $('#gvAccountStatement').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

            $(function () {
                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvAccountStatementDetail").dataTable();
                //$("#example1").dataTable();
                $('#gvAccountStatementDetail').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

        });

  
    </script>
</asp:Content>
