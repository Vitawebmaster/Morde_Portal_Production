<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpenseApprovalNew.aspx.cs" Inherits="CEMS.WebView.ExpenseApprovalNew" EnableEventValidation="false" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfAdvReqId" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <section class="content" style="overflow-x: scroll">
        
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">

            <!-- Pending & approved inventory start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active">
                                    <a href="#Pending_Request" data-toggle="tab">Pending Expense </a>
                                </li>
                                <li class="">
                                    <a href="#Approved_Request" data-toggle="tab">Approved Expense </a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">
                                <div class="tab-pane active" id="Pending_Request">
                                    <header class="panel-heading">
                                        <%--Manager Approval  --%>
                                        <asp:Label ID="lblExpenseReportDetails" runat="server" Text="Expense Report Details" Visible="false"></asp:Label>
                                    </header>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div role="form" class="forms-title">
                                                    <div style="overflow-x: scroll">
                                                        <asp:GridView runat="server" UseAccessibleHeader="true" ID="gvExpenseApproveRejectMngrUpStatus" CssClass="table table-striped table-bordered" Style="text-align: center;" AutoGenerateColumns="false" AllowPaging="true" PageSize="10">
                                                            <PagerStyle CssClass="gvPagerCss" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Exp ID" AccessibleHeaderText="Exp ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblExpID1" Text='<%#DataBinder.Eval(Container.DataItem,"Exp ID") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Report Date" AccessibleHeaderText="Report Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblReportDate1" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tour Name" AccessibleHeaderText="Tour Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Tour Type" AccessibleHeaderText="Tour Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Type") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Expense Type" AccessibleHeaderText="Expense Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblExpenseType" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Type") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="Transport Type" AccessibleHeaderText="Transport Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransportType" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_Type") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Mode Of Transport" AccessibleHeaderText="Mode Of Transport">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblModeOfTransport" Text='<%#DataBinder.Eval(Container.DataItem,"Mode_Of_Transport") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Transport DailyLimit" AccessibleHeaderText="Transport DailyLimit">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTransportDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_DailyLimit") %>' runat="server" />

                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Lodging Type" AccessibleHeaderText="Lodging Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_Type") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="CityType" AccessibleHeaderText="CityType">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCityType" Text='<%#DataBinder.Eval(Container.DataItem,"CityType") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Lodging DailyLimit" AccessibleHeaderText="Lodging DailyLimit">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLodgingDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_DailyLimit") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="FoodLimit" AccessibleHeaderText="FoodLimit">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFoodLimit" Text='<%#DataBinder.Eval(Container.DataItem,"FoodLimit") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <%--  <asp:TemplateField HeaderText=" FoodLimit">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFoodLimit" Text='<%#DataBinder.Eval(Container.DataItem,"FoodLimit") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>



                                                                <asp:TemplateField HeaderText="MonthlyEntitlement" AccessibleHeaderText="MonthlyEntitlement">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMonthlyEntitlement" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlement") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="MonthlyDaliyLimit" AccessibleHeaderText="MonthlyDaliyLimit">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMonthlyDaliyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyDaliyLimit") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Amount Spend" AccessibleHeaderText="Amount Spend">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAmountSpend" Text='<%#DataBinder.Eval(Container.DataItem,"Amount_Spend") %>' runat="server" />

                                                                    </ItemTemplate>
                                                                </asp:TemplateField>





                                                                <asp:TemplateField HeaderText="Vendor Name" AccessibleHeaderText="Vendor Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblVendorName" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor_Name") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Reciept" AccessibleHeaderText="Reciept">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Reciept") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Attach Reciept" AccessibleHeaderText="Attach Reciept">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAttachReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Attach_Reciept") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Comment" AccessibleHeaderText="Comment">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblComment" Text='<%#DataBinder.Eval(Container.DataItem,"Comment") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="Manager status" AccessibleHeaderText="Manager status">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerstatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_status") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Manager Comment" AccessibleHeaderText="Manager Comment">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <%--  <asp:TemplateField HeaderText="Vendor">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVendor1" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Paid From">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPaidFrom1" Text='<%#DataBinder.Eval(Container.DataItem,"Paid_From") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblStatus1" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Amount">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAmount1" Text='<%#DataBinder.Eval(Container.DataItem,"Amount") %>' runat="server" />
                                                                        </ItemTemplate>

                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Expense Discription">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblExpenseDiscription1" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Discription") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Manager Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerStatus1" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>

                                                                <%-- <asp:TemplateField HeaderText="Manager Comment">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerComment1" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                                                        <ContentTemplate>
                                                            <%--<header class="panel-heading">--%>
                                                            <%--Manager Approval  --%>
                                                            <asp:Label ID="lblManagerApprovalForm1" runat="server" Text="Manager Approval Form" Font-Bold="true" Visible="false"></asp:Label>

                                                            <%--</header>--%>
                                                            <div class="row">
                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <asp:Label ID="lblMngrStatus" Visible="false" Font-Bold="true" Text="Manager Status" runat="server"></asp:Label>
                                                                        <asp:DropDownList ID="ddlMngrStatus" Visible="false" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                                                    </div>
                                                                </div>


                                                                <div class="col-md-4">
                                                                    <div class="form-group">
                                                                        <asp:Label ID="lblManagerComment" Visible="false" Font-Bold="true" Text="Manager Comment" runat="server"></asp:Label>
                                                                        <asp:TextBox ID="TxtManagerComment" Visible="false" runat="server" CssClass="form-control" Height="70px" TextMode="MultiLine" Width="345px"></asp:TextBox>
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>

                                                    <div class="row">
                                                        <div class="col-md-12 text-right">
                                                            <%--<asp:Button runat="server" ID="btnUpdate" ValidationGroup="btnUpdate" Text="Update" OnClick="btnUpdate_Click" class="btn btn-primary" />
                                                <asp:Button runat="server" ID="btnCancel" ValidationGroup="btnUpdate" Text="Cancel" OnClick="btnCancel_Click" class="btn btn-primary" />--%>
                                                            <asp:Button runat="server" ID="btnUpdate" Visible="false" ValidationGroup="btnUpdate" Text="Update" class="btn btn-primary" OnClick="btnUpdate_Click" />
                                                            <asp:Button runat="server" ID="btnCancel" Visible="false" ValidationGroup="btnCancel" Text="Cancel" class="btn btn-primary" OnClick="btnCancel_Click" />
                                                        </div>
                                                    </div>

                                                    <%--  <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                                </div>
                                                <div class="panel-body">
                                                    <div class="adv-table">

                                                        <div class="box-body table-responsive" align="center">
                                                            <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" Style="text-align: center;" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="mGrid" AutoGenerateColumns="false">--%>
                                                            <asp:GridView ID="gvExpenseApproveReject" runat="server" UseAccessibleHeader="true" Width="100%" CssClass="table table-striped table-bordered" BorderColor="#0073bf" Style="text-align: center;" AutoGenerateColumns="false" OnRowCommand="gvExpenseApproveReject_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Exp ID" AccessibleHeaderText="Exp ID">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Employee Name" AccessibleHeaderText="Employee Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEmpName" Text='<%#DataBinder.Eval(Container.DataItem,"Emp_Name") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Report Date" AccessibleHeaderText="Report Date">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblReport_Date" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Manager Comment" AccessibleHeaderText="Manager Comment">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lnkEdit" runat="server" Text="View" CommandArgument='<%#Eval("Exp_Report_ID") %>' CommandName="ViewRow" CausesValidation="false"></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                </Columns>
                                                            </asp:GridView>
                                                            <%--<asp:Button ID="btnSubmit" Text="Submit" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" OnClick="btnSubmit_Click" />--%>
                                                        </div>
                                                    </div>
                                                </div>
                                            </section>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane" id="Approved_Request">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <asp:GridView ID="gvexpapprove" runat="server" UseAccessibleHeader="true" Width="100%" CssClass="table table-striped table-bordered" BorderColor="#0073bf" Style="text-align: center;" AutoGenerateColumns="false" OnRowCommand="gvExpenseApproveReject_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Exp ID" AccessibleHeaderText="Exp ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Employee Name" AccessibleHeaderText="Employee Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblEmpName" Text='<%#DataBinder.Eval(Container.DataItem,"Emp_Name") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Report Date" AccessibleHeaderText="Report Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblReport_Date" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Manager Comment" AccessibleHeaderText="Manager Comment">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <%-- <asp:TemplateField HeaderText="View">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="View" CommandArgument='<%#Eval("Exp_Report_ID") %>' CommandName="ViewRow" CausesValidation="false"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                            </Columns>
                                                        </asp:GridView>
                                                        <%-- //grid--%>
                                                    </div>
                                                </div>
                                            </section>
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

    <script type="text/javascript">


        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvExpenseApproveReject").dataTable();
            $('#gvExpenseApproveReject').dataTable({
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
            $("#ctl00_ContentPlaceHolder1_gvexpapprove").dataTable();
            //$("#example1").dataTable();
            $('#gvexpapprove').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


    </script>
</asp:Content>
