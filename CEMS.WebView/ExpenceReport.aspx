<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpenceReport.aspx.cs" Inherits="CEMS.WebView.ExpenceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <div class="panel-body">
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
                               <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" ValidationGroup="vgSubmit" OnClick="btnSearch_Click" Text="Search" />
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
                            <div class="adv-table">
                                <asp:Panel ID="Panel1" runat="server">
                                    <asp:GridView ID="gvexpenses" runat="server" ShowHeader="true" UseAccessibleHeader="true" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" OnRowCommand="gvexpenses_RowCommand">
                                        <Columns>
                                            <asp:TemplateField AccessibleHeaderText="ExpReportID" HeaderText="ExpReportID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="Creation Date" HeaderText="Creation Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCreationDate" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Expense Date" HeaderText="Expense Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpenseDate" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Name") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Employee" HeaderText="Employee">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEmployee" Text='<%#DataBinder.Eval(Container.DataItem,"UserName") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Tour Name" HeaderText="Tour Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField AccessibleHeaderText="Tour Type" HeaderText="Tour Type">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Type") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Amount Spend" HeaderText="Amount Spend">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAmountSpend" Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount Spent")),2).ToString("#,##0.##") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField AccessibleHeaderText="Status " HeaderText="Status ">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Manager Comment" HeaderText="Manager Comment">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblManager_Comment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Details " HeaderText="Details ">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkDetails" CommandName="view" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' CausesValidation="false" Text="Details" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </section>
</asp:Content>
