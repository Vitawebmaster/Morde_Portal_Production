<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpenceManagement.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.ExpenceManagement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <!-- Employee information panel start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-2">
                                    <div class="profile-pic text-center">
                                        <img alt="" src="images/user.png">
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <ul class="p-info">
                                        <li>
                                            <label>Employee Name: </label>
                                            <asp:Label ID="lblEmployeeName" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtEmployeeName" Visible="false" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </li>
                                        <li>
                                            <label>Create Expense Date:</label>
                                            <asp:Label ID="lblExpenseDate" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtReportDate" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>

                                        </li>
                                        <li>
                                            <label>Location:</label>
                                            <asp:Label ID="lblLocation" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtlocation" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </li>
                                    </ul>
                                </div>

                                <div class="col-md-3">
                                    <ul class="p-info">
                                        <li>
                                            <label>Designation:</label>
                                            <asp:Label ID="lblDesignation" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtDesignation" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </li>
                                        <li>
                                            <label>Report Status:</label>
                                            <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlStatus" Visible="false" runat="server" Enabled="false" CssClass="form-control"></asp:DropDownList>
                                        </li>
                                    </ul>
                                </div>
                                <div class="col-md-4">
                                    <div class="profile-pic pull-right">
                                        <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />

                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <asp:TextBox ID="txtUserID" Visible="false" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Employee information panel end -->
            <!-- Expence report list start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            My Expenses
                  <span class="tools pull-right">

                      <asp:Button runat="server" class="btn btn-primary" ID="btnCreateExpenceReport" OnClick="btnCreateExpenceReport_Click" Text="Create Expense Report" />
                      <asp:Button runat="server" class="btn btn-primary" ID="btnApplyForAdvance" Text="ApplyForAdvance" OnClick="btnApplyForAdvance_Click" />
                  </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <asp:Panel ID="Panel1" runat="server" ScrollBars="both" Height="500" Width="100%">
                                    <table class="display table table-striped" id="dynamic-table">
                                        <thead>

                                            <asp:GridView ID="gvexpenses" runat="server" BorderColor="#0073bf" UseAccessibleHeader="true" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                <Columns>
                                                    <asp:TemplateField AccessibleHeaderText="ExpReportID" HeaderText="ExpReportID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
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

                                                    <asp:TemplateField AccessibleHeaderText="Expense Type" HeaderText="Expense Type" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblExpenseType" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Type") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Transport Type" HeaderText="Transport Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTransportType" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_Type") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Mode Of Transport" HeaderText="Mode Of Transport">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblModeOfTransport" Text='<%#DataBinder.Eval(Container.DataItem,"Mode_Of_Transport") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Transport Daily Limit" HeaderText="Transport Daily Limit">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTransportDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_DailyLimit","{0:n2}") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Lodging Type" HeaderText="Lodging Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_Type") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="City Type" HeaderText="City Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCityType" Text='<%#DataBinder.Eval(Container.DataItem,"CityType") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Lodging DailyLimit" HeaderText="Lodging DailyLimit">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLodgingDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_DailyLimit","{0:n2}") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField AccessibleHeaderText="Amount Spend" HeaderText="Amount Spend">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAmountSpend" Text='<%#DataBinder.Eval(Container.DataItem,"Amount_Spend","{0:n2}") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Comment" HeaderText="Comment">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblComment" Text='<%#DataBinder.Eval(Container.DataItem,"Comment") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Food Limit" HeaderText="Food Limit">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFoodLimit" Text='<%#DataBinder.Eval(Container.DataItem,"FoodLimit","{0:n2}") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Reciept" HeaderText="Reciept">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Reciept") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Vendor Name" HeaderText="Vendor Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVendorName" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor_Name") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Monthly Entitlement" HeaderText="Monthly Entitlement">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMonthlyEntitlement" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlement") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Monthly DaliyLimit " HeaderText="Monthly DaliyLimit ">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMonthlyDaliyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyDaliyLimit","{0:n2}") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="UploadImage " HeaderText="UploadImage ">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblUploadImage" Text='<%#DataBinder.Eval(Container.DataItem,"UploadImage") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField AccessibleHeaderText="Manager Status " HeaderText="Manager Status ">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField AccessibleHeaderText="Manager_Comment" HeaderText="Manager_Comment">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </thead>

                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
            <!-- Expence report list end -->
        </div>
    </section>
    <script type="text/javascript">

        $(document).ready(function () {
            function Comma(Num) { //function to add commas to textboxes
                Num += '';
                Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
                Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
                x = Num.split('.');
                x1 = x[0];
                x2 = x.length > 1 ? '.' + x[1] : '';
                var rgx = /(\d+)(\d{3})/;
                while (rgx.test(x1))
                    x1 = x1.replace(rgx, '$1' + ',' + '$2');
                return x1 + x2;
            }
        });
    </script>

</asp:Content>
