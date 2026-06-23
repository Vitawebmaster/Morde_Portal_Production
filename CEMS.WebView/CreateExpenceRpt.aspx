<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateExpenceRpt.aspx.cs" Inherits="CEMS.WebView.CreateExpenceRpt" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/CtrlExpenseGrid.ascx" TagPrefix="uc1" TagName="CtrlExpenseGrid" %>
<%@ Register Src="~/UserControls/ctrlExpenseFood.ascx" TagPrefix="uc1" TagName="ctrlExpenseFood" %>
<%@ Register Src="~/UserControls/ctrlExpenselodging.ascx" TagPrefix="uc1" TagName="ctrlExpenselodging" %>
<%@ Register Src="~/UserControls/ctrlExpeseOther.ascx" TagPrefix="uc1" TagName="ctrlExpeseOther" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>

    <asp:HiddenField ID="hdnfield1" runat="server" />
    <asp:HiddenField ID="hdnfield2" runat="server" />
    <asp:HiddenField ID="hdnfield3" runat="server" />
    <asp:HiddenField ID="hdnfield4" runat="server" />



    <div class="wrapper">

        <!-- Employee information panel start -->
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Create Expense
                        <%--Atul Patil <span class="text-muted small">- Accounts Officer </span>--%>
                        <span class="tools pull-right">
                            <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />
                            <a href="javascript:;" class="fa fa-chevron-down"></a>
                            <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click"/>
                            <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                        </span>
                    </header>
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

                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!-- Employee information panel end -->
        <!-- Expence application start -->

        <%-- <asp:UpdatePanel runat="server" ID="Up1">
            <ContentTemplate>--%>

        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div role="form" class="forms-title">
                        <!-- Expence report form start -->
                        <header class="panel-heading">
                            Expense Report Form
                        </header>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Expense On Date </label>

                                        <asp:TextBox ID="txtReportName" runat="server" CssClass="form-control" placeholder="Enter Expence Date"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvReportName" SetFocusOnError="true" ValidationGroup="hdrData" runat="server" Text="*" ControlToValidate="txtReportName"></asp:RequiredFieldValidator>


                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                          <label>Tour Name  </label>
                                      <%--  <asp:Label ID="lblTourName" runat="server" Text="Tour Name "></asp:Label>--%>
                                        <asp:TextBox ID="txtTourName" runat="server" ReadOnly="false" CssClass="form-control" placeholder="Enter Tour Name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvTourName" SetFocusOnError="true" ValidationGroup="hdrData" runat="server" Text="*" ControlToValidate="txtTourName"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Tour Type (*)</label>
                                        <asp:DropDownList ID="ddlTourType" runat="server" CssClass="form-control"></asp:DropDownList>

                                        <asp:RequiredFieldValidator ID="rfvTourType" SetFocusOnError="true" runat="server" Text="*" ValidationGroup="hdrData" InitialValue="Select" ControlToValidate="ddlTourType"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Total Amount:</label>
                                        <asp:TextBox ID="txtTotalAmount" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>


                            </div>
                            <div class="row">
                               

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>State</label>

                                            <asp:DropDownList ID="ddlState" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" placeholder="Location" CssClass="form-control" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>City</label>

                                            <asp:DropDownList ID="ddlCityCode" placeholder="Location" CssClass="form-control" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <asp:TextBox ID="txtUserID" Visible="false" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                        </div>
                                    </div>

                                

                            </div>

                        </div>
                        <!-- Expence report form end -->
                    </div>
                </section>
            </div>
        </div>
        <!-- Expence application end -->
        <!-- Tour type forms start -->
        <div class="row">
            <div class="col-md-12">
                <asp:HiddenField ID="hdnActiveTabIndex" Value="0" runat="server" />
                <section class="panel">
                    <header class="panel-heading custom-tab dark-tab">

                        <ul class="nav nav-tabs" id="tabContainer">

                            <li class="active" onclick="ManageMyTab.SetToActive(0);" id="tab0">
                                <a href="#tabContainerData_0" data-toggle="tab">Travel</a>
                            </li>
                            <li class="" id="tab1" onclick="ManageMyTab.SetToActive(1);">
                                <a href="#tabContainerData_1" data-toggle="tab">Food</a>
                            </li>
                            <li class="" id="tab2" onclick="ManageMyTab.SetToActive(2);">
                                <a href="#tabContainerData_2" data-toggle="tab">Lodging</a>
                            </li>
                            <li class="" id="tab3" onclick="ManageMyTab.SetToActive(3);">
                                <a href="#tabContainerData_3" data-toggle="tab">Monthly Entitlements</a>
                            </li>
                        </ul>
                    </header>
                    <div class="panel-body">
                        <div class="tab-content" id="tabContainerData">

                            <%-- <div id="tabContainerData">--%>
                            <div class="tab-pane active" id="tabContainerData_0">
                                <asp:UpdatePanel ID="updateTravel" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div role="form" class="forms-title">


                                            <div class="row">

                                                <div class="col-md-3">

                                                    <div class="form-group">
                                                        <asp:Label ID="lblTransportType" runat="server" Text="Transport Type" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlTransportType" AutoPostBack="true" requried="requried" runat="server" OnSelectedIndexChanged="ddlTransportType_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvTransportType" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlTransportType" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblModeofTransport" runat="server" Text="Mode of Transport" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlModeofTransport" AutoPostBack="true" onchange="checkdata();" runat="server" CssClass="form-control"
                                                            OnSelectedIndexChanged="ddlModeofTransport_SelectedIndexChanged1">
                                                        </asp:DropDownList>
                                                        <%--<asp:RequiredFieldValidator ID="rfvModeofTransport" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlModeofTransport" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblTransportDailyLimit" runat="server" Text="Transport Daily Limit" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtTransportDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%-- <asp:RequiredFieldValidator ID="rfvTransportDailyLimit" runat="server" Text="*" ControlToValidate="txtTransportDailyLimit" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>

                                                <%-- </ContentTemplate>
                                          </asp:UpdatePanel>--%>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblAmountSpend" runat="server" Text="Amount Spend" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtAmountSpend" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" runat="server" onkeypress="return ValDigit(this);" OnTextChanged="txtAmountSpend_TextChanged" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvAmountSpend" runat="server" Text="*" ControlToValidate="txtAmountSpend" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>
                                                        <%--<asp:CompareValidator ID="cv" runat="server" ControlToValidate="txtAmountSpend" Type="Integer" Operator="DataTypeCheck" ErrorMessage="Value must be an integer!" ValidationGroup="Mutiview1" />--%>


                                                        <%-- <asp:RegularExpressionValidator id="RegularExpressionValidator1" ControlToValidate="txtAmountSpend" ValidationExpression="\d+" Display="Static" EnableClientScript="true" ValidationGroup="Mutiview1" ErrorMessage="Please enter numbers only" runat="server"/>--%>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblVendor" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtVendor" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvVendor" runat="server" Text="*" ControlToValidate="txtVendor" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblReceipt" runat="server" Text="Receipt" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlReciept" runat="server" CssClass="form-control">
                                                            <asp:ListItem>Select</asp:ListItem>
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem>No</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvReceipt" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlReciept" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>


                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblUploadImage" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                                        <asp:FileUpload ID="FileUpload1" runat="server" />
                                                        <%-- <asp:RequiredFieldValidator ID="rfvFileUpload1" runat="server" ControlToValidate="FileUpload1" Text="*" ValidationGroup="Mutiview1">  </asp:RequiredFieldValidator>--%>

                                                        <br />
                                                        <asp:Button ID="btnTravelUpload" Visible="false" runat="server" Text="Upload" CssClass="btn btn-primary" OnClick="btnTravelUpload_Click" />

                                                        <br />
                                                        <br />
                                                        <asp:Label runat="server" ID="StatusLabel" Visible="false" Font-Bold="true" Text="Upload status: " />

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblComment" runat="server" Text="Comment" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtComment" runat="server" Class="TextBox" Height="60px" TextMode="MultiLine" Width="260px"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvComment" runat="server" Text="*" ControlToValidate="txtComment" ValidationGroup="Mutiview1"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12 text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="btnAddExpense" runat="server" Text=" Add Expense" ValidationGroup="Mutiview1" OnClick="btnAddExpense_Click" CssClass="btn btn-primary" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="form-group">

                                                        <uc1:CtrlExpenseGrid runat="server" ID="CtrlExpenseGrid" />

                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                    </ContentTemplate>
                                    <Triggers>
                                        <%--   <asp:AsyncPostBackTrigger ControlID="btnAsyncUpload"
                                            EventName="Click" />--%>
                                        <asp:PostBackTrigger ControlID="btnAddExpense" />
                                    </Triggers>
                                </asp:UpdatePanel>


                            </div>

                            <div class="tab-pane" id="tabContainerData_1">
                                <div role="form" class="forms-title">
                                    <asp:UpdatePanel ID="updateFood" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblFoodDailyLimit" runat="server" Text="Food Daily Limit" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtFoodDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvFoodDailyLimit" runat="server" Text="*" ControlToValidate="txtFoodDailyLimit" ValidationGroup="Food"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblFoodAmmountSpend" runat="server" Text="Amount Spend" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtFoodAmmountSpend" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" OnTextChanged="txtFoodAmmountSpend_TextChanged" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvFoodAmmountSpend" onkeypress="return ValDigit(this);" runat="server" Text="*" ControlToValidate="txtFoodAmmountSpend" ValidationGroup="Food"></asp:RequiredFieldValidator>
                                                        <%--<asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtFoodAmmountSpend" Type="Integer" Operator="DataTypeCheck" ErrorMessage="Value must be an integer!" ValidationGroup="Food" />--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblFoodVender" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtFoodVender" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvFoodVender" runat="server" Text="*" ControlToValidate="txtFoodVender" ValidationGroup="Food"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblc" runat="server" Text="Receipt" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlFoodReceipt" runat="server" CssClass="form-control">
                                                            <asp:ListItem>Select</asp:ListItem>
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem>No</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvddlFoodReceipt" runat="server" Text="*" ControlToValidate="ddlFoodReceipt" InitialValue="Select" ValidationGroup="Food"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblFoodUploadImage" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                                        <asp:FileUpload ID="FileUpload2" requried="requried" runat="server" />
                                                        <%--<asp:RequiredFieldValidator ID="rfvFileUpload2" runat="server" ControlToValidate="FileUpload2" Text="*" ValidationGroup="Food"></asp:RequiredFieldValidator>--%>

                                                        <br />
                                                        <asp:Button ID="btnFoodUpload" Visible="false" runat="server" Text="Upload" CssClass="btn btn-primary" OnClick="btnFoodUpload_Click" />
                                                        <br />
                                                        <br />
                                                        <asp:Label runat="server" ID="StatusLabel2" Visible="false" Font-Bold="true" Text="Upload status: " />


                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblFoodComment" runat="server" Text="Comment" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtFoodComment" runat="server" Class="TextBox" Height="60px" TextMode="MultiLine" Width="200px"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvFoodComment" runat="server" Text="*" ControlToValidate="txtFoodComment" ValidationGroup="Food"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>


                                            </div>
                                            <div class="row">
                                                <div class="col-md-12 text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="btnFoodAddExpense" runat="server" ValidationGroup="Food" Text="Add Expense" CssClass="btn btn-primary" OnClick="btnFoodAddExpense_Click" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="form-group">
                                                        <uc1:ctrlExpenseFood runat="server" ID="ctrlExpenseFood" />
                                                    </div>
                                                </div>

                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--   <asp:AsyncPostBackTrigger ControlID="btnAsyncUpload"
                                            EventName="Click" />--%>
                                            <asp:PostBackTrigger ControlID="btnFoodAddExpense" />
                                        </Triggers>
                                    </asp:UpdatePanel>

                                </div>
                            </div>

                            <div class="tab-pane" id="tabContainerData_2">
                                <div role="form" class="forms-title">

                                    <asp:UpdatePanel ID="updateLodging" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="row">

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingType" runat="server" Text="Lodging Type" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlLodgingType" runat="server" CssClass="form-control"></asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvLodgingType" runat="server" Text="*" ControlToValidate="ddlLodgingType" InitialValue="Select" ValidationGroup="Lodging"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>


                                                <%--  <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                                            <ContentTemplate>--%>
                                                <div class="col-md-3">

                                                    <div class="form-group">
                                                        <asp:Label ID="lblCityType" runat="server" Text="City Type" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlCityType" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlCityType_SelectedIndexChanged"></asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvCityType" runat="server" Text="*" ControlToValidate="ddlCityType" InitialValue="0" ValidationGroup="Lodging"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingDailyLimit" runat="server" Text="Lodging Daily Limit" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtLodgingDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvLodgingDailyLimit" runat="server" Text="*" ControlToValidate="txtLodgingDailyLimit" ValidationGroup="Lodging"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>

                                                <%-- </ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingAmountSpend" runat="server" Text="Amount Spend" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtLodgingAmountSpend" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" OnTextChanged="txtLodgingAmountSpend_TextChanged" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvLodgingAmountSpend" runat="server" Text="*" ControlToValidate="txtLodgingAmountSpend" ValidationGroup="Lodging"></asp:RequiredFieldValidator>
                                                        <%--<asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtLodgingAmountSpend" Type="Integer" Operator="DataTypeCheck" ValidationGroup="Lodging" ErrorMessage="Value must be an integer!" />--%>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingVendor" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtLodgingVendor" runat="server" CssClass="form-control"></asp:TextBox>

                                                        <%--<asp:RequiredFieldValidator ID="rfvLodgingVendor" runat="server" Text="*" ControlToValidate="txtLodgingVendor" ValidationGroup="Lodging"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingReceipt" runat="server" Text="Receipt" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlLodgingReceipt" runat="server" CssClass="form-control">
                                                            <asp:ListItem>Select</asp:ListItem>
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem>No</asp:ListItem>
                                                        </asp:DropDownList>

                                                        <asp:RequiredFieldValidator ID="rfvLodgingReceipt" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlLodgingReceipt" ValidationGroup="Lodging"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingUpload" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                                        <asp:FileUpload ID="FileUpload3" requried="requried" runat="server" />
                                                        <asp:Button ID="btnLodgingUpload" Visible="false" runat="server" Text="Upload" CssClass="btn btn-primary" OnClick="btnLodgingUpload_Click" />
                                                        <%-- <asp:RequiredFieldValidator ID="rfvFileUpload3" runat="server" ControlToValidate="FileUpload3" Text="*" ValidationGroup="Lodging">  </asp:RequiredFieldValidator>--%>

                                                        <br />
                                                        <br />
                                                        <asp:Label runat="server" ID="StatusLabel3" Visible="false" Font-Bold="true" Text="Upload status: " />


                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblLodgingComment" runat="server" Text="Comment" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtLodgingComment" runat="server" Class="TextBox" Height="60px" TextMode="MultiLine" Width="200px"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvLodgingComment" runat="server" Text="*" ControlToValidate="txtLodgingComment" ValidationGroup="Lodging"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12 text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="btnLodgingAddExpense" ValidationGroup="Lodging" onkeyup="sum();" runat="server" OnClick="btnLodgingAddExpense_Click" Text=" Add Expense" CssClass="btn btn-primary" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="form-group">
                                                        <uc1:ctrlExpenselodging runat="server" ID="ctrlExpenselodging" />
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--   <asp:AsyncPostBackTrigger ControlID="btnAsyncUpload"
                                            EventName="Click" />--%>
                                            <asp:PostBackTrigger ControlID="btnLodgingAddExpense" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                            <div class="tab-pane" id="tabContainerData_3">
                                <div role="form" class="forms-title">
                                    <asp:UpdatePanel ID="Updateother" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="row">
                                                <%-- <asp:UpdatePanel runat="server" ID="UpdatePanel2">
                                            <ContentTemplate>--%>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblMonthlyEntitlement" runat="server" Text="Monthly Entitlement" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlMonthlyEntitlement" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlMonthlyEntitlement_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvMonthlyEntitlement" runat="server" Text="*" InitialValue="0" ControlToValidate="ddlMonthlyEntitlement" ValidationGroup="Other"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblMonthlyDailyLimit" runat="server" Text="Monthly Limit" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtMonthlyDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvMonthlyDailyLimit" runat="server" Text="*" ControlToValidate="txtMonthlyDailyLimit" ValidationGroup="Other"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                                <%--</ContentTemplate>
                                            </asp:UpdatePanel>--%>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOtherAmountSpend" runat="server" Text="Amount Spend" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtOtherAmountSpend" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" OnTextChanged="txtOtherAmountSpend_TextChanged" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvOtherAmountSpend" runat="server" Text="*" ControlToValidate="txtOtherAmountSpend" ValidationGroup="Other"></asp:RequiredFieldValidator>
                                                        <%--  <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtOtherAmountSpend" Type="Integer" Operator="DataTypeCheck" ValidationGroup="Other" ErrorMessage="Value must be an integer!" />--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOtherVendor" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtOtherVendor" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvOtherVendor" runat="server" Text="*" ControlToValidate="txtOtherVendor" ValidationGroup="Other"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOtherReceipt" runat="server" Text="Receipt" Font-Bold="true"></asp:Label>
                                                        <asp:DropDownList ID="ddlOtherReceipt" runat="server" CssClass="form-control">
                                                            <asp:ListItem>Select</asp:ListItem>
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem>No</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvOtherReceipt" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlOtherReceipt" ValidationGroup="Other"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOtherUpload" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                                        <asp:FileUpload ID="FileUpload4" requried="requried" runat="server" />
                                                        <%-- <asp:RequiredFieldValidator ID="rfvFileUpload4" runat="server" ControlToValidate="FileUpload4" Text="*" ValidationGroup="Other">   </asp:RequiredFieldValidator>--%>

                                                        <asp:Button ID="btnOtherUpload" runat="server" Visible="false" Text="Upload" CssClass="btn btn-primary" OnClick="btnOtherUpload_Click" />
                                                        <br />
                                                        <br />
                                                        <asp:Label runat="server" ID="StatusLabel4" Visible="false" Font-Bold="true" Text="Upload status: " />

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblOtherComment" runat="server" Text="Comment" Font-Bold="true"></asp:Label>
                                                        <asp:TextBox ID="txtOtherComment" runat="server" Class="TextBox" Height="60px" TextMode="MultiLine" Width="200px"></asp:TextBox>
                                                        <%--<asp:RequiredFieldValidator ID="rfvOtherComment" runat="server" Text="*" ControlToValidate="txtOtherComment" ValidationGroup="Other"></asp:RequiredFieldValidator>--%>
                                                    </div>
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-md-12 text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="btnOtherAddExpense" ValidationGroup="Other" onkeyup="sum();" OnClick="btnOtherAddExpense_Click" runat="server" Text=" Add Expense" CssClass="btn btn-primary" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="form-group">
                                                        <uc1:ctrlExpeseOther runat="server" ID="ctrlExpeseOther" />
                                                    </div>
                                                </div>
                                            </div>


                                        </ContentTemplate>
                                        <Triggers>

                                            <asp:PostBackTrigger ControlID="btnOtherAddExpense" />
                                        </Triggers>
                                    </asp:UpdatePanel>

                                </div>

                            </div>
                            <%--</div>--%>
                        </div>
                    </div>
                </section>
            </div>
        </div>
        <!-- Tour type forms end -->
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Create Expense List
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                        </div>
                    </div>
                </section>

                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="hdrData" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" Text="Submit"></asp:Button>

            </div>


        </div>

        <%-- </ContentTemplate>
        </asp:UpdatePanel>--%>
    </div>
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { getsavetab(); });
        function getsavetab() {
            
            $("#tab1").removeClass("active");
            var tabitem = localStorage.getItem("tab");
            $("#Travel").removeClass("active");
            $("#Food").removeClass("active");
            $("#Lodging").removeClass("active");
            $("#Other").removeClass("active");
            if (tabitem == "tab1") {
                $("#Travel").addClass("active");
            }
            else if (tabitem == "tab2") {
                $("#Food").addClass("active");
            }
            else if (tabitem == "tab3") {
                $("#Lodging").addClass("active");
            }
            else if (tabitem == "tab4") {
                $("#Other").addClass("active");
            }
            $("#" + tabitem).addClass("active");

        }


        function gettab(id) {

            localStorage.setItem("tab", "tab" + id)

        }

        var data = "";
        function checkdata() {

            data = $("#ctl00_ContentPlaceHolder1_ddlModeofTransport").val();
            setTimeout(function () {
                $("#ctl00_ContentPlaceHolder1_ddlModeofTransport").val(data);
            }, 1000);
        }

        var ManageMyTab = {
            TabContainerId: '#tabContainer',
            TabContainerDataId: '#tabContainerData',
            SetToActive: function (id) {

                $('#ctl00_ContentPlaceHolder1_hdnActiveTabIndex').val(id);
                ManageMyTab.InActiveAll();
                $(ManageMyTab.TabContainerId + " li").each(function (index) {
                    console.log(index);
                    if (id == index) {
                        $(this).addClass("active");
                        $("#tabContainerData_" + id).addClass("active");
                    }
                });

            },
            InActiveAll: function () {
                $(ManageMyTab.TabContainerId + " li").each(function (index) {
                    $(this).removeClass("active");
                })
                $(ManageMyTab.TabContainerDataId + " div").each(function (index) {
                    $(this).removeClass("active");
                })
            }
        };

        $(document).ready(function () {
            ManageMyTab.SetToActive($('#ctl00_ContentPlaceHolder1_hdnActiveTabIndex').val());
        })

        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }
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

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtReportName").datepick({ dateFormat: 'dd M yyyy' });//txtBillDate

        }

    </script>
</asp:Content>
