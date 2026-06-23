<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="LeaveBalance" CodeBehind="LeaveBalance.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <section class="content"  style="overflow-x: scroll">
                <%--<div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="box-header">
                                        <h3 class="box-title">Leave Balance</h3>
                                    </div>
                                </div>

                            </div>--%>
                <div class="wrapper">
                    <!-- Leave Balance  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Leave Balance
                           <%-- <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>--%>
                                </header>
                                <%--<div class="col-sm-12">
                                <div class="box box-primary">
                                    <div class="box-footer col-sm-2">
                                        <label>Enter Name:</label>
                                        <asp:TextBox ID="txtName" AutoPostBack="true" runat="server" OnTextChanged="txtName_TextChanged" CssClass="form-control"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="autoVendorName" runat="server" ServiceMethod="GetName"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtName"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>


                                    <div class="box-footer col-sm-2">
                                        <label>&nbsp</label>
                                        <br />
                                        <asp:Button runat="server" ID="btnShowCurrentLeave" OnClick="btnShowCurrentLeave_Click" ValidationGroup="btnClear" Text="Show Current Leave" CssClass="btn btn-primary" />
                                    </div>

                                    <div class="box-footer col-sm-2">
                                        <label>&nbsp</label>
                                        <br />
                                        <asp:Button runat="server" ID="btnShowLeaveWithAssign" OnClick="btnShowLeaveWithAssign_Click" ValidationGroup="btnClear" Text="Show Assigned Leaves" CssClass="btn btn-primary" />
                                    </div>

                                    <div class="box-footer col-sm-2">
                                        <label>&nbsp</label>
                                        <br />
                                        <asp:Button runat="server" ID="btnClear" ValidationGroup="btnClear" OnClick="btnClear_Click" Text="Clear" CssClass="btn btn-primary" />
                                    </div>

                                    <div class="box-footer col-sm-2">
                                        &nbsp;
                                    
                                    </div>
                                    <div class="form-group">
                                        &nbsp;
                                       
                                    </div>
                                    <div class="form-group">
                                        &nbsp;
                                       
                                    </div>

                                    <div class="form-group">
                                        &nbsp;
                                       
                                    </div>

                                </div>
                            </div>--%>
                            </div>
                        </div>
                    </div>
                  <%--  <div class="col-xs-12">
                        <div class="box box-primary ">
                            <div class="table table-responsive ">
                                <div class="checkbox">
                                </div>--%>
                      <div class="row">
                 <div class="col-md-12">
                     <section class="panel">
                         <header class="panel-heading">
                              Leave Balance List
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                         </header>
                         <div class="panel-body">
                             <div class="adv-table">
                                 <div class="display table table-striped" align="center">
                                    <%-- <div class="chbSelAll">
                                         <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                     </div>--%>
                                <asp:GridView ID="gvCurrentLeaveBalance" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" runat="server" AutoGenerateColumns="false">
                                    <Columns>
                                        <%--<asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Eligible" AccessibleHeaderText="Eligible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEligible" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Availed" AccessibleHeaderText="Availed">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAvailed" Text='<%#DataBinder.Eval(Container.DataItem,"Availed") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Current Balance" AccessibleHeaderText="Current Balance">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBalance" Text='<%#DataBinder.Eval(Container.DataItem,"Balance") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="User Id" AccessibleHeaderText="User Id">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserId" Text='<%#DataBinder.Eval(Container.DataItem,"User_Id") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CL" AccessibleHeaderText="CL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCL" Text='<%#DataBinder.Eval(Container.DataItem,"CL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Availed CL" AccessibleHeaderText="Availed CL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAvailedCL" Text='<%#DataBinder.Eval(Container.DataItem,"Availed CL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Balance CL" AccessibleHeaderText="Balance CL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceCL" Text='<%#DataBinder.Eval(Container.DataItem,"Balance CL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PL" AccessibleHeaderText="PL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPL" Text='<%#DataBinder.Eval(Container.DataItem,"PL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Availed PL" AccessibleHeaderText="Availed PL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAvailedPL" Text='<%#DataBinder.Eval(Container.DataItem,"Availed PL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Balance PL" AccessibleHeaderText="Balance PL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalancePL" Text='<%#DataBinder.Eval(Container.DataItem,"Balance PL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="SL" AccessibleHeaderText="SL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSL" Text='<%#DataBinder.Eval(Container.DataItem,"SL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Availed SL" AccessibleHeaderText="Availed SL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAvailedSL" Text='<%#DataBinder.Eval(Container.DataItem,"Availed SL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Balance SL" AccessibleHeaderText="Balance SL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceSL" Text='<%#DataBinder.Eval(Container.DataItem,"Balance SL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                            <%--</div>--%>
                            <%-- </div>


                            <div class="col-xs-12">--%>
                            <%-- <div class="box box-primary ">--%>
                            <%--<div class="table table-responsive ">
                                        <div class="checkbox">
                                        </div>
                                        <asp:GridView ID="gvShowLeaveWithAssign" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Availed" AccessibleHeaderText="Availed">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAvailed" Text='<%#DataBinder.Eval(Container.DataItem,"Availed") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Eligible Leave" AccessibleHeaderText="Eligible Leave">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEligibleLeave" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible Leave") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Current Balance" AccessibleHeaderText="Current Balance">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBalance" Text='<%#DataBinder.Eval(Container.DataItem,"Balance") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assign Leave" AccessibleHeaderText="Assign Leave">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAssignLeave" Text='<%#DataBinder.Eval(Container.DataItem,"Assign Leave") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total Balance With Assign Leave" AccessibleHeaderText="Total Balance With Assign Leave">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotalBalanceWithAssignLeave" Text='<%#DataBinder.Eval(Container.DataItem,"Total Balance With Assign Leave") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Leave For Year" AccessibleHeaderText="Leave For Year">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLeaveForYear" Text='<%#DataBinder.Eval(Container.DataItem,"LeaveForYear") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>--%>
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
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvCurrentLeaveBalance").dataTable();
            //$("#example1").dataTable();
            $('#gvCurrentLeaveBalance').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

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
            //Datemask2 dd M yyyy
            $("#datemask2").inputmask("dd M yyyy", { "placeholder": "dd M yyyy" });
            //Money Euro
            $("[data-mask]").inputmask();

            //Date range picker
            $('#reservation').daterangepicker();
            //Date range picker with time picker
            $('#reservationtime').daterangepicker({ timePicker: true, timePickerIncrement: 30, format: 'dd M yyyy h:mm A' });
            //Date range as a button
        });
    </script>

</asp:Content>

