<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpensesDetailedReport.aspx.cs" Inherits="CEMS.WebView.ExpensesDetailedReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <div class="panel-body">
                            <div class="col-md-12 hidden">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>From Date</label>
                                        <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>To Date</label>
                                        <asp:TextBox runat="server" ID="txtToDate" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Employee Name</label>
                                        <asp:TextBox runat="server" ID="txtEmpName" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Tour Type</label>
                                        <asp:DropDownList runat="server" ID="ddlTourType" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Delay In Submission</label>
                                        <asp:TextBox runat="server" ID="txtDelayInSubmission" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Receipt</label>
                                        <asp:DropDownList runat="server" ID="ddlReceipt" class="form-control">
                                            <asp:ListItem Text="Select" Value="0" />
                                            <asp:ListItem Text="Yes" Value="1" />
                                            <asp:ListItem Text="No" Value="2" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Expense Type</label>
                                        <asp:DropDownList runat="server" ID="ddlExpense" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <br />
                                        <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" OnClick="btnSearch_Click" ValidationGroup="vgSubmit" Text="Search" />
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
                <div class="col-md-12">
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <div class="panel-body">
                            <div class="adv-table" style="overflow-y: scroll">

                                <asp:GridView ID="gvexpenses" PageSize="5" OnRowDataBound="gvexpenses_RowDataBound" AllowPaging="true" OnPageIndexChanging="gvexpenses_PageIndexChanging" runat="server" ShowHeader="true" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField AccessibleHeaderText="ExpReportID" HeaderText="ExpReportID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExp_Report_ID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Creation Date" HeaderText="Creation Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreationDate" Text='<%#DataBinder.Eval(Container.DataItem,"CreationDate") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Expense Date" HeaderText="Expense Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExpenseDate" Text='<%#DataBinder.Eval(Container.DataItem,"ExpenseDate") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Delay in Submission" HeaderText="Delay in Submission">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDelayinSubmission" Text='<%#DataBinder.Eval(Container.DataItem,"Delay in Submission") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Employee" HeaderText="Employee">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployee" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Tour Name" HeaderText="Tour Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField AccessibleHeaderText="Tour Type" HeaderText="Tour Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"TourType") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--<asp:TemplateField AccessibleHeaderText="Total Amount" HeaderText="Total Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalAmount" Text='<%#decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"TotalAmount")),2).ToString("#,##0.##") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>


                                        <asp:TemplateField AccessibleHeaderText="Expense Type" HeaderText="Expense Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTabName" Text='<%#DataBinder.Eval(Container.DataItem,"Expense Type") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Parameter 1 Name" HeaderText="Parameter 1 Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParameter1Name" Text='<%#DataBinder.Eval(Container.DataItem,"Parameter 1 Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Parameter 1 Value" HeaderText="Parameter 1 Value">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParameter1Value" Text='<%#DataBinder.Eval(Container.DataItem,"Parameter 1 Value") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Parameter 2 Name" HeaderText="Parameter 2 Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParameter2Name" Text='<%#DataBinder.Eval(Container.DataItem,"Parameter 2 Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Parameter 2 Value" HeaderText="Parameter 2 Value">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParameter2Value" Text='<%#DataBinder.Eval(Container.DataItem,"Parameter 2 Value") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField AccessibleHeaderText="Expense Limit" HeaderText="Expense Limit">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExpenseLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Expense Limit") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Amount Spend" HeaderText="Amount Spend">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmountSpend" Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount_Spend")),2).ToString("#,##0.##") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField AccessibleHeaderText="Amount Spend Type" HeaderText="Amount Spend Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmountSpendType" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Vendor" HeaderText="Vendor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVendor" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField AccessibleHeaderText="Receipt" HeaderText="Receipt">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReceipt" Text='<%#DataBinder.Eval(Container.DataItem,"Receipt") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Comment" HeaderText="Comment">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCommnet" Text='<%#DataBinder.Eval(Container.DataItem,"Commnet") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Status " HeaderText="Status ">
                                            <ItemTemplate>
                                                <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Manager Comment" HeaderText="Manager Comment">
                                            <ItemTemplate>
                                                <asp:Label ID="lblManager_Comment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager Comment") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField AccessibleHeaderText="Image" HeaderText="Image">
                                            <ItemTemplate>
                                                <%--<asp:Label ID="lblImage" Text='<%#DataBinder.Eval(Container.DataItem,"Image") %>' runat="server" />--%>
                                                <asp:Image Width="120" ImageUrl='<%#"~/ExpenceImage/"+DataBinder.Eval(Container.DataItem,"Image") %>' runat="server" ID="lblgvPhotoooo" />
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
        }
    </script>
</asp:Content>
