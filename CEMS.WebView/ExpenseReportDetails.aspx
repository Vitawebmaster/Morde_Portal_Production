<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpenseReportDetails.aspx.cs" Inherits="CEMS.WebView.ExpenseReportDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="wrapper">

        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Header Data
                      <span class="tools pull-right"></span>
                        <label>&nbsp;</label>
                        <span class="title-tools pull-right"></span>
                    </header>
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <label>Creation Date</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblCreatedDate" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Expense Date</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblExpenseDate" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Tour Name</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblTourName" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Total Amount Spent</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblTotAmt" runat="server" />
                                    </div>
                                </div>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <label>Employee Name</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblEmpName" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <label>Tour Type</label>
                                    <div class="form-control">
                                        <asp:Label ID="lblTourType" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Food Expense
                      <span class="tools pull-right"></span>
                        <label>&nbsp;</label>
                        <span class="title-tools pull-right"></span>
                    </header>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvFood" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                <Columns>
                                    <asp:BoundField DataField="Expense_Report_Details_ID" HeaderText="Expense_Report_Details_ID" Visible="false" />
                                    <asp:BoundField DataField="Expense_Type" HeaderText="Expense Type" />
                                    <asp:BoundField DataField="ExpenseLimit" HeaderText="Expense Limit" />
                                    <%--<asp:BoundField DataField="Amount_Spend" HeaderText="Amount Spend" />--%>
                                     <asp:TemplateField HeaderText="Amount Spend" >
                                        <ItemTemplate>
                                            <asp:Label Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount_Spend")),2) %>' runat="server" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                    <asp:BoundField DataField="FoodReceipt" HeaderText="Receipt" />
                                    <%--<asp:BoundField DataField="Receipt" HeaderText="Image" />--%>
                                     <asp:TemplateField HeaderText="Image" >
                                        <ItemTemplate>
                                            <asp:Image Width="120"  ImageUrl='<%#"~/ExpenceImage/"+DataBinder.Eval(Container.DataItem,"Receipt") %>'  runat="server" ID="lblgvPhotoooo" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Manager_Status" HeaderText="Status" />
                                    <asp:BoundField DataField="Commnet" HeaderText="Commnet" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--------------------------------%>
        <div class="row"> 
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Travel Expense
                      <span class="tools pull-right"></span>
                        <label>&nbsp;</label>
                        <span class="title-tools pull-right"></span>
                    </header>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvTempAddExpenseGrid" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                <Columns>
                                    <asp:BoundField DataField="Expense_Report_Details_ID" HeaderText="Expense_Report_Details_ID" Visible="false" />
                                    <asp:BoundField DataField="Expense_Type" HeaderText="Expense Type" />
                                    <asp:BoundField DataField="Transport_Type" HeaderText="Transport Type" />
                                    <asp:BoundField DataField="Mode_Of_Transport" HeaderText="Mode Of Transport" />
                                    <asp:BoundField DataField="ExpenseLimit" HeaderText="Expense Limit" />
                                    <%--<asp:BoundField DataField="Amount_Spend" HeaderText="Amount Spend" />--%>
                                     <asp:TemplateField HeaderText="Amount Spend" >
                                        <ItemTemplate>
                                            <asp:Label Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount_Spend")),2) %>' runat="server" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                    <asp:BoundField DataField="Attach_Reciept" HeaderText="Receipt" />
                                    <%--<asp:BoundField DataField="Receipt" HeaderText="Image" />--%>
                                      <asp:TemplateField HeaderText="Image" >
                                        <ItemTemplate>
                                            <asp:Image Width="120" ImageUrl='<%#"~/ExpenceImage/"+DataBinder.Eval(Container.DataItem,"Receipt") %>' runat="server" ID="lblgvPhotoooo" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Manager_Status" HeaderText="Status" />
                                    <asp:BoundField DataField="Comment" HeaderText="Comment" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <%--------------------------------%>
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Lodging Expense
                      <span class="tools pull-right"></span>
                        <label>&nbsp;</label>
                        <span class="title-tools pull-right"></span>
                    </header>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvLodging" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                <Columns>
                                    <asp:BoundField DataField="Expense_Report_Details_ID" HeaderText="Expense_Report_Details_ID" Visible="false" />
                                    <asp:BoundField DataField="Expense_Type" HeaderText="Expense Type" />
                                    <asp:BoundField DataField="ExpenseLimit" HeaderText="Expense Limit" />
                                    <%--<asp:BoundField DataField="Amount_Spend" HeaderText="Amount Spend" />--%>
                                     <asp:TemplateField HeaderText="Amount Spend" >
                                        <ItemTemplate>
                                            <asp:Label Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount_Spend")),2) %>' runat="server" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Lodging_Type" HeaderText="Lodging Type" />
                                    <asp:BoundField DataField="CityType" HeaderText="City Type" />
                                    <asp:BoundField DataField="LodgingReceipt" HeaderText="Receipt" />
                                    <%--<asp:BoundField DataField="UploadLodgingImage" HeaderText="Image" />--%>
                                     <asp:TemplateField HeaderText="Image" >
                                        <ItemTemplate>
                                            <asp:Image Width="120" ImageUrl='<%#"~/ExpenceImage/"+DataBinder.Eval(Container.DataItem,"UploadLodgingImage") %>' runat="server" ID="lblgvPhotoooo" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Manager_Status" HeaderText="Status" />
                                    <asp:BoundField DataField="LodgingComment" HeaderText="Comment" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <%--------------------------------%>
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Other Expense
                      <span class="tools pull-right"></span>
                        <label>&nbsp;</label>
                        <span class="title-tools pull-right"></span>
                    </header>
                    <div class="panel-body">
                        <div class="col-md-12">
                            <asp:GridView ID="gvOther" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                                <Columns>
                                    <asp:BoundField DataField="Expense_Report_Details_ID" HeaderText="Expense_Report_Details_ID" Visible="false" />
                                    <asp:BoundField DataField="Expense_Type" HeaderText="Expense Type" />
                                    <asp:BoundField DataField="ExpenseLimit" HeaderText="Expense Limit" />
                                    <%--<asp:BoundField DataField="Amount_Spend" HeaderText="Amount Spent" />--%>
                                     <asp:TemplateField HeaderText="Amount Spend" >
                                        <ItemTemplate>
                                            <asp:Label Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount_Spend")),2) %>' runat="server" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="MonthlyEntitlement" HeaderText="Monthly Entitlement" />
                                    <asp:BoundField DataField="MonthlyDaliyLimit" HeaderText="Monthly Daily Limit" />
                                    <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                                    <asp:BoundField DataField="OtherReceipt" HeaderText="Receipt" />
                                    <%--<asp:BoundField DataField="UploadOtherImage" HeaderText="Image" />--%>
                                    <asp:TemplateField HeaderText="Image" >
                                        <ItemTemplate>
                                            <asp:Image Width="120" ImageUrl='<%#"~/ExpenceImage/"+DataBinder.Eval(Container.DataItem,"UploadOtherImage") %>' runat="server" ID="lblgvPhotoooo" />
                                           
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Manager_Status" HeaderText="Status" />
                                    <asp:BoundField DataField="Comment" HeaderText=" Comment" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>
