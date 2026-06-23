<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="MyExpense" CodeBehind="MyExpense.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="content"  style="overflow-x: scroll">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
 
        <div class="wrapper">
       
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            My Expence <span class="text-muted small"></span>
                            <span class="tools pull-right">
                                <a href="javascript:;" class="fa fa-chevron-down"></a>
                                <a href="javascript:;" class="fa fa-times"></a>
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>User Name</label>
                                        <asp:TextBox ID="txtUserName" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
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
                            My Expences
                  
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <asp:Panel ID="Panel1" runat="server" ScrollBars="both" Height="200" Width="100%">
                                <table class="display table table-striped" id="dynamic-table" >
                                    <thead>

                                        <asp:GridView ID="gvexpenses" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="ExpReportID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tour Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Tour Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Expense Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblExpenseType" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Transport Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTransportType" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Mode Of Transport">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblModeOfTransport" Text='<%#DataBinder.Eval(Container.DataItem,"Mode_Of_Transport") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Transport Daily Limit">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTransportDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_DailyLimit") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lodging Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="City Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCityType" Text='<%#DataBinder.Eval(Container.DataItem,"CityType") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Lodging DailyLimit">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLodgingDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_DailyLimit") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Amount Spend">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAmountSpend" Text='<%#DataBinder.Eval(Container.DataItem,"Amount_Spend") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Comment">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblComment" Text='<%#DataBinder.Eval(Container.DataItem,"Comment") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Food Limit">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFoodLimit" Text='<%#DataBinder.Eval(Container.DataItem,"FoodLimit") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Reciept">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Reciept") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>





                                                <asp:TemplateField HeaderText="Vendor Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblVendorName" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor_Name") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Monthly Entitlement">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMonthlyEntitlement" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlement") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Monthly DaliyLimit ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMonthlyDaliyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyDaliyLimit") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="UploadImage ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUploadImage" Text='<%#DataBinder.Eval(Container.DataItem,"UploadImage") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Manager Status ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Manager_Comment">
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
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                           <%-- My Expences--%>
                 
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <asp:Panel ID="Panel2" runat="server" ScrollBars="both" Height="200" Width="100%">
                                <table class="display table table-striped" id="dynamic-table1">
                                    <thead>
                                        <asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" OnRowCommand="gvExpenseApproveReject_RowCommand">
                    <Columns>

                        <asp:TemplateField HeaderText="ExpReportID" >
                            <ItemTemplate>
                                <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Employee Name" >
                            <ItemTemplate>
                                <asp:Label ID="lblEmpName" Text='<%#DataBinder.Eval(Container.DataItem,"Emp_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Report Date" >
                            <ItemTemplate>
                                <asp:Label ID="lblReportDate" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date")%>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Location" >
                            <ItemTemplate>
                                <asp:Label ID="lblLocation" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Designation" >
                            <ItemTemplate>
                                <asp:Label ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Report Status" >
                            <ItemTemplate>
                                <asp:Label ID="lblReportStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Report Name" >
                            <ItemTemplate>
                                <asp:Label ID="lblReportName" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                      

                         <asp:TemplateField HeaderText="Total Amount" >
                            <ItemTemplate>
                                <asp:Label ID="lblTotalAmount" Text='<%#DataBinder.Eval(Container.DataItem,"TotalAmount") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        
                         <asp:TemplateField HeaderText="Manager Status" >
                            <ItemTemplate>
                                <asp:Label ID="lblMngrStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                       <asp:TemplateField HeaderText="Tour Name">
                            <ItemTemplate>
                                <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tour Type">
                            <ItemTemplate>
                                <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Type") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                     

                        <asp:TemplateField HeaderText="View">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="View" CommandArgument='<%#Eval("Exp_Report_ID") %>' CommandName="ViewRow" CausesValidation="false"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="Emp Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                            <ItemTemplate>
                                <asp:Label ID="lblEmpName" Text='<%#DataBinder.Eval(Container.DataItem,"Emp_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tour Name">
                            <ItemTemplate>
                                <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tour Type">
                            <ItemTemplate>
                                <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Type") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Expense Type">
                            <ItemTemplate>
                                <asp:Label ID="lblExpenseType" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Type") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Transport Type">
                            <ItemTemplate>
                                <asp:Label ID="lblTransportType" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_Type") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mode Of Transport">
                            <ItemTemplate>
                                <asp:Label ID="lblModeOfTransport" Text='<%#DataBinder.Eval(Container.DataItem,"Mode_Of_Transport") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Transport Daily Limit">
                            <ItemTemplate>
                                <asp:Label ID="lblTransportDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Transport_DailyLimit") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Lodging Type">
                            <ItemTemplate>
                                <asp:Label ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_Type") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="City Type">
                            <ItemTemplate>
                                <asp:Label ID="lblCityType" Text='<%#DataBinder.Eval(Container.DataItem,"CityType") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Lodging DailyLimit">
                            <ItemTemplate>
                                <asp:Label ID="lblLodgingDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"Lodging_DailyLimit") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Amount Spend">
                            <ItemTemplate>
                                <asp:Label ID="lblAmountSpend" Text='<%#DataBinder.Eval(Container.DataItem,"Amount_Spend") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Comment">
                            <ItemTemplate>
                                <asp:Label ID="lblComment" Text='<%#DataBinder.Eval(Container.DataItem,"Comment") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Food Limit">
                            <ItemTemplate>
                                <asp:Label ID="lblFoodLimit" Text='<%#DataBinder.Eval(Container.DataItem,"FoodLimit") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Reciept">
                            <ItemTemplate>
                                <asp:Label ID="lblReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Reciept") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>


                            <%--<asp:TemplateField HeaderText="Attach Reciept">
                                <ItemTemplate>
                                    <asp:Label ID="lblAttachReciept" Text='<%#DataBinder.Eval(Container.DataItem,"Attach_Reciept") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>


                       <%-- <asp:TemplateField HeaderText="Vendor Name">
                            <ItemTemplate>
                                <asp:Label ID="lblVendorName" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor_Name") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Monthly Entitlement">
                            <ItemTemplate>
                                <asp:Label ID="lblMonthlyEntitlement" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlement") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Monthly DaliyLimit ">
                            <ItemTemplate>
                                <asp:Label ID="lblMonthlyDaliyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyDaliyLimit") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>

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
       <%-- </div>--%>

            </div>
         </section>




<%--        <script type="text/javascript">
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

            $(function () {
                $(".no-print").hide();
                //Datemask dd/mm/yyyy
                $("#datemask").inputmask("dd/mm/yyyy", { "placeholder": "dd/mm/yyyy" });
                //Datemask2 mm/dd/yyyy
                $("#datemask2").inputmask("mm/dd/yyyy", { "placeholder": "mm/dd/yyyy" });
                //Money Euro
                $("[data-mask]").inputmask();

                //Date range picker
                $('#reservation').daterangepicker();
                //Date range picker with time picker
                $('#reservationtime').daterangepicker({ timePicker: true, timePickerIncrement: 30, format: 'MM/DD/YYYY h:mm A' });
                //Date range as a button
            });
        </script>--%>
</asp:Content>



