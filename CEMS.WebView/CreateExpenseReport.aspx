<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="CreateExpenseReport" EnableEventValidation="false" CodeBehind="CreateExpenseReport.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">


    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnfield1" runat="server" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <section class="content" style="overflow-x: scroll">
        <asp:UpdatePanel runat="server" ID="UpdatePanel1" >

            <ContentTemplate>
                <div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="box-header">
                                <div class="box-primary">
                                    <div class="col-lg-12">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <asp:Label ID="lblEmployeeDetails" runat="server" Text="Employee details" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class=" box-body">
                                        <div class="box-primary">
                                            <div class="box-body">
                                                <%--<asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Always">

                                            <ContentTemplate>--%>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Employee Name: </label>
                                                        <asp:Label ID="lblEmployeeName" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtEmployeeName" Visible="false" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Create Expense Date:</label><asp:Label ID="lblExpenseDate" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtReportDate" Visible="false" AutoPostBack="true" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                        <cc1:CalendarExtender ID="caltxtReportDate" TargetControlID="txtReportDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Location:</label><asp:Label ID="lblLocation" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtlocation" Visible="false" Enabled="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Designation:</label><asp:Label ID="lblDesignation" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtDesignation" Visible="false" Enabled="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Report Status:</label><asp:Label ID="lblStatus" runat="server"></asp:Label>
                                                        <asp:DropDownList ID="ddlStatus" Visible="false" runat="server" Enabled="false" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-lg-12">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Report Name:</label>

                                                            <asp:TextBox ID="txtReportName" runat="server" CssClass="form-control"></asp:TextBox>


                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <asp:Label ID="lblTourName" runat="server" Text="Tour Name " Font-Bold="true"></asp:Label>
                                                            <asp:TextBox ID="txtTourName" runat="server" ReadOnly="false" CssClass="form-control"></asp:TextBox>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Tour Type</label>
                                                            <asp:DropDownList ID="ddlTourType" runat="server" AutoPostBack="true" EnableViewState="true" OnSelectedIndexChanged="ddlTourType_SelectedIndexChanged1" CssClass="form-control"></asp:DropDownList>


                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="col-lg-12">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Total Amount:</label>
                                                            <asp:TextBox ID="txtTotalAmount" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <%--<label>User ID</label>--%>
                                                            <asp:TextBox ID="txtUserID" Visible="false" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                                <%--</ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                            </div>
                                        </div>
                                    </div>


                                </div>
                            </div>
                        </div>

                        <div class="col-xs-12">
                            <div class="box">
                                <div class="box-header">
                                    <h3 class="box-title">Create Expense Report</h3>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="container_order">

                        <%-- <asp:UpdatePanel runat="server" ID="upRM" UpdateMode="Conditional">
                   
                    <ContentTemplate>--%>
                        <div class="box-primary">
                            <div class="box-body">

                                <div class="col-lg-12">
                                </div>


                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Expense Type</label>
                                            <asp:DropDownList ID="ddlExpnseType" requried="requried" Enabled="false" OnSelectedIndexChanged="ddlExpnseType_SelectedIndexChanged1" EnableViewState="true" runat="server" AutoPostBack="true" CssClass="form-control">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblTransportType" runat="server" Text="Transport Type" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlTransportType" requried="requried" runat="server" OnSelectedIndexChanged="ddlTransportType_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblModeofTransport" runat="server" Text="Mode of Transport" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlModeofTransport" OnSelectedIndexChanged="ddlModeofTransport_SelectedIndexChanged" runat="server" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblTransportDailyLimit" runat="server" Text="Transport Daily Limit" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtTransportDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>


                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblLodgingType" runat="server" Text="Lodging Type" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlLodgingType" OnSelectedIndexChanged="ddlLodgingType_SelectedIndexChanged" runat="server" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>


                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblCityType" runat="server" Text="City Type" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlCityType" OnSelectedIndexChanged="ddlCityType_SelectedIndexChanged" runat="server" AutoPostBack="true" CssClass="form-control">
                                                <asp:ListItem>Select</asp:ListItem>
                                                <asp:ListItem>Tier+</asp:ListItem>
                                                <asp:ListItem>Tier1</asp:ListItem>
                                                <asp:ListItem>Tier2</asp:ListItem>
                                                <asp:ListItem>Tier3</asp:ListItem>

                                            </asp:DropDownList>


                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblLodgingDailyLimit" runat="server" Text="Lodging Daily Limit" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtLodgingDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>


                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblFoodDailyLimit" runat="server" Text="Food Daily Limit" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtFoodDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblMonthlyEntitlement" runat="server" Text="MonthlyEntitlement" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlMonthlyEntitlement" OnSelectedIndexChanged="ddlMonthlyEntitlement_SelectedIndexChanged" runat="server" AutoPostBack="true" CssClass="form-control">
                                                <asp:ListItem>Select</asp:ListItem>
                                                <asp:ListItem>Mobile</asp:ListItem>
                                                <asp:ListItem>Internet</asp:ListItem>
                                                <asp:ListItem>Courier</asp:ListItem>
                                                <asp:ListItem>Stationary</asp:ListItem>

                                            </asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblMonthlyDailyLimit" runat="server" Text="MonthlyDailyLimit" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtMonthlyDailyLimit" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>


                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblAmountSpend" runat="server" Text="AmountSpend" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtAmountSpend" onkeypress="return ValDigit(this);" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtAmountSpend_TextChanged"></asp:TextBox>
                                            <%-- <asp:CompareValidator ID="cvTransportType" runat="server" Type="Integer" Display="Dynamic"  ErrorMessage="Please enter less than or equal to Transport limit" ControlToCompare="txtTransportDailyLimit" ControlToValidate="txtAmountSpend" Operator="DataTypeCheck"  ValueToCompare="txtTransportDailyLimit"></asp:CompareValidator>
                                                <asp:CompareValidator ID="CompareValidator2" runat="server" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Please enter less than or equal to Food limit" ControlToCompare="txtFoodDailyLimit" ControlToValidate="txtAmountSpend" Operator="LessThanEqual" Type="Integer" ValueToCompare="txtTransportDailyLimit"></asp:CompareValidator>
                                                <asp:CompareValidator ID="CompareValidator3" runat="server" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Please enter less than or equal to Monthly Limit" ControlToCompare="txtMonthlyDailyLimit" ControlToValidate="txtAmountSpend" Operator="LessThanEqual" Type="Integer" ValueToCompare="txtTransportDailyLimit"></asp:CompareValidator>
                                                <asp:CompareValidator ID="CompareValidator4" runat="server" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Please enter less than or equal to Lodging Limit" ControlToCompare="txtLodgingDailyLimit" ControlToValidate="txtAmountSpend" Operator="LessThanEqual" Type="Integer" ValueToCompare="txtTransportDailyLimit"></asp:CompareValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">


                                            <asp:Label ID="lblVendor" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtVendor" runat="server" CssClass="form-control" OnTextChanged="txtVendor_TextChanged"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">


                                            <asp:Label ID="lblReceipt" runat="server" Text="Receipt" Font-Bold="true"></asp:Label>
                                            <asp:DropDownList ID="ddlReciept" runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlReciept_SelectedIndexChanged">
                                                <asp:ListItem>Select</asp:ListItem>
                                                <asp:ListItem>Yes</asp:ListItem>
                                                <asp:ListItem>No</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lblUploadImage" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                            <asp:FileUpload ID="FileUpload1" requried="requried" runat="server" />
                                            <asp:Button ID="Button1" runat="server" Text="Upload" CssClass="btn btn-primary" OnClick="Button1_Click1" />


                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">


                                            <asp:Label ID="lblComment" runat="server" Text="Comment" Font-Bold="true"></asp:Label>
                                            <asp:TextBox ID="txtComment" runat="server" Class="TextBox" Height="60px" TextMode="MultiLine" Width="280px"></asp:TextBox>

                                        </div>
                                    </div>

                                </div>



                            </div>
                            <div class="col-lg-12">

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Button ID="btnAddExpense" runat="server" Text="+ Add Expense" OnClick="btnAddExpense_Click" CssClass="btn btn-primary" />
                                    </div>
                                </div>


                            </div>

                            <div class="col-lg-12">
                               <%-- <asp:Panel ID="Panel1" runat="server" ScrollBars="both" Height="200" Width="100%">--%>
                                    <div class="box-body table-responsive">
                                        <asp:GridView ID="gvTempAddExpenseGrid" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px" OnRowCommand="gvTempAddExpenseGrid_RowCommand">
                                            <Columns>
                                                <asp:BoundField DataField="ID" HeaderText="ID" />
                                                <asp:BoundField DataField="Report_Name" HeaderText="ReportName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="UserId" HeaderText="UserId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Emp_Name" HeaderText="EmpName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Report_Date" HeaderText="ReportDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Location" HeaderText="Location" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Designation" HeaderText="Designation" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Status" HeaderText="Status" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                <asp:BoundField DataField="Tour_Name" HeaderText="TourName" />
                                                <asp:BoundField DataField="Tour_Type" HeaderText="TourType" />
                                                <asp:BoundField DataField="Expense_Type" HeaderText="ExpenceType" />
                                                <asp:BoundField DataField="Transport_Type" HeaderText="TransportType" />
                                                <asp:BoundField DataField="Mode_Of_Transport" HeaderText="ModeOfTransport" />
                                                <asp:BoundField DataField="Transport_DailyLimit" HeaderText="TransportDailyLimit" />
                                                <asp:BoundField DataField="Lodging_Type" HeaderText="LodgingType" />
                                                <asp:BoundField DataField="Lodging_DailyLimit" HeaderText="LodgingDailyLimit" />
                                                <asp:BoundField DataField="FoodLimit" HeaderText="FoodDailyLimit" />
                                                <asp:BoundField DataField="Amount_Spend" HeaderText="AmountSpend" />
                                                <asp:BoundField DataField="Vendor_Name" HeaderText="VendorName" />
                                                <%-- <asp:BoundField DataField="Reciept" HeaderText="Receipt" />--%>
                                                <asp:BoundField DataField="Attach_Reciept" HeaderText="AttachReciept" />
                                                <asp:BoundField DataField="Comment" HeaderText="Comment" />
                                                <asp:BoundField DataField="CityType" HeaderText="CityType" />
                                                <asp:BoundField DataField="MonthlyEntitlement" HeaderText="MonthlyEntitlement" />
                                                <asp:BoundField DataField="MonthlyDailyLimit" HeaderText="MonthlyDailyLimit" />
                                                <asp:BoundField DataField="TotalAmount" HeaderText="TotalAmount" />
                                                <asp:BoundField DataField="UploadImage" HeaderText="UploadImage" />


                                                <asp:TemplateField HeaderText="Delete">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDelete" Text="Delete" runat="server" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Deleterow" CausesValidation="false"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                               <%-- </asp:Panel>--%>
                                <div class="col-sm-4">
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Visible="false" Text="Submit" OnClick="btnSubmit_Click"></asp:Button>
                                </div>
                            </div>
                            <%-- </ContentTemplate>
                </asp:UpdatePanel>--%>
                        </div>



                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>


    <script type="text/javascript">


        $(document).ready(function () {
            var navListItems = $('div.setup-panel div a'),
                    allWells = $('.setup-content'),
                    allNextBtn = $('.nextBtn');

            allWells.hide();

            navListItems.click(function (e) {
                e.preventDefault();
                var $target = $($(this).attr('href')),
                        $item = $(this);

                if (!$item.hasClass('disabled')) {
                    navListItems.removeClass('btn-primary').addClass('btn-default');
                    $item.addClass('btn-primary');
                    allWells.hide();
                    $target.show();
                    $target.find('input:eq(0)').focus();
                }
            });

            allNextBtn.click(function () {
                var curStep = $(this).closest(".setup-content"),
                    curStepBtn = curStep.attr("id"),
                    nextStepWizard = $('div.setup-panel div a[href="#' + curStepBtn + '"]').parent().next().children("a"),
                    curInputs = curStep.find("input[type='text'],input[type='url']"),
                    isValid = true;

                $(".form-group").removeClass("has-error");
                for (var i = 0; i < curInputs.length; i++) {
                    if (!curInputs[i].validity.valid) {
                        isValid = false;
                        $(curInputs[i]).closest(".form-group").addClass("has-error");
                    }
                }

                if (isValid)
                    nextStepWizard.removeAttr('disabled').trigger('click');
            });

            $('div.setup-panel div a.btn-primary').trigger('click');
        });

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
    </script>
</asp:Content>
