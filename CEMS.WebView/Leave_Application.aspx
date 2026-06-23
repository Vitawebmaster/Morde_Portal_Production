<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="Leave_Application" EnableEventValidation="false" CodeBehind="Leave_Application.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 500px;
            height: 200px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <section class="content" style="overflow-x: scroll">
        <asp:UpdatePanel runat="server">
            <ContentTemplate>


                <%--  <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">

                    <div class="box-header">
                        <h3 class="box-title">&nbsp; &nbsp; Leave Application Request</h3>
                    </div>

                    <div class="col-sm-12">
                        <div class="box box-primary">
                            <div class="box-footer col-sm-4">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                                <br />
                            </div>

                            <div class="form-group">
                                &nbsp;
                            </div>
                            <div class="form-group">
                                &nbsp;
                            </div>
                        </div>
                    </div>--%>


                <div class="wrapper">
                    <!-- Tour Limit  form start -->
                    <div class="col-md-12">
                
            </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Leave Application 
                                    <div class="panel pull-right">
                    <%--<header class="panel-heading">--%>
                        <span>
                            <asp:ImageButton runat="server" ID="imgHelp" Height="20px" Width="20px" ToolTip="Help" OnClick="imgHelp_Click1" ImageUrl="~/Images/symbol_help.png"/></span>
                    <%--</header>--%>
                </div>
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="Button1" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                            </span>
                                </header>
                                <%--<button class="btn btn-primary  pull-right" type="button" style="margin-bottom: 20px;" data-toggle="modal" data-target="#compose-modal">Eligible Leaves</button>
                            <div class="modal fade" id="compose-modal" style="z-index: 1500" tabindex="-1" role="dialog" aria-hidden="true">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                                            <h4 class="modal-title"><i class="fa fa-envelope-o"></i>My Eligible Leaves</h4>
                                        </div>
                                        <form action="#" method="post">
                                            <div class="modal-body">
                                                <div class="col-sm-12">
                                                    <asp:GridView ID="gvMyEligibleLeaves" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="true">
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                            <div class="modal-footer clearfix">
                                                <button type="button" class="btn btn-danger" data-dismiss="modal"><i class="fa fa-times"></i>Close</button>
                                            </div>
                                        </form>
                                    </div>
                                </div>
                            </div>--%>
                                <%--  <div class="container_order" id="divUser">--%>
                                <%-- <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                            <ContentTemplate>--%>
                                <%-- <div class="box-body">
                                    <div class="col-lg-12">

                                        <div class="col-sm-3">
                                            <div class="form-group">--%>
                                <%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                            <ContentTemplate>--%>
                                <%-- <div class="panel-body collapse" id="collapseExample">--%>

                                <div class="panel-body">

                                    <div class="row">


                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>User ID</label>
                                                <asp:TextBox ID="txtUID" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtAppliedDate" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                <cc1:CalendarExtender ID="calInvDate" TargetControlID="txtAppliedDate" Format="dd/MM/yyyy" runat="server" />
                                            </div>
                                        </div>
                                        <%-- </div>
                                </div>
                                   </div>--%>
                                        <%--  <div class="col-md-3">
                                    <div class="form-group">--%>
                                        <%--    <label>Status</label>--%>
                                        <asp:DropDownList ID="ddlStatus" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                        <%-- <div class="col-md-3">
                                    <div class="form-group">--%>
                                        <%--  <label>Name</label>--%>
                                        <asp:TextBox ID="txtName" Visible="false" AutoPostBack="true" OnTextChanged="txtName_TextChanged" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%-- </div>
                                </div>--%>

                                        <%--  </div>
                                </div>--%>
                                    </div>

                                    <%--<div class="col-lg-12">--%>
                                    <div class="row">
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                                            <ContentTemplate>
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Leave From</label>
                                                        <asp:TextBox ID="txtLeaveFrom" runat="server" AutoPostBack="true" PlaceHolder="YYYY-MM-DD" CssClass="form-control form-control-inline input-medium default-date-picker" OnTextChanged="txtLeaveFrom_TextChanged"></asp:TextBox>
                                                        <%--<cc1:CalendarExtender ID="CalendarExtender2" TargetControlID="txtLeaveFrom" Format="dd/MM/yyyy" Enabled="true" runat="server" />--%>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Leave To</label>
                                                <asp:TextBox ID="txtLeaveTo" runat="server" AutoPostBack="true" PlaceHolder="YYYY-MM-DD" OnTextChanged="txtLeaveTo_TextChanged" CssClass="form-control"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender3" TargetControlID="txtLeaveTo" Format="dd/MM/yyyy" Enabled="true" runat="server" />--%>
                                            </div>

                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>No Of Days</label>
                                                <asp:TextBox ID="txtNoOfDays" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <%--<label>Leave Types</label>--%>
                                                <asp:Label ID="lblLeaveTypes" Font-Bold="false" runat="server" Text="Leave Types"></asp:Label>
                                                <asp:DropDownList ID="ddlLeaveTypes" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlLeaveTypes_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ControlToValidate="ddlLeaveTypes" ID="RequiredFieldValidator1"
                                                    ValidationGroup="g1" CssClass="errormesg" ErrorMessage="*"
                                                    InitialValue="0" runat="server" Display="Dynamic">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Day Type</label>
                                                <asp:DropDownList ID="ddlDayType" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlDayType_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <asp:Label ID="lblFirstorSecondhalf" Font-Bold="false" runat="server" Text="Day Format"></asp:Label>
                                                <asp:DropDownList ID="ddlHalfType" AutoPostBack="true" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlHalfType_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Reason For Leave</label>
                                                <asp:TextBox ID="txtComment" runat="server" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="325px"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <asp:Button ID="btnBack" runat="server" CssClass="btn btn-primary pull-right" Text="Back" OnClick="btnBack_Click" />
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary pull-right" ValidationGroup="g1" Text="Submit" OnClick="btnSubmit_Click" />
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveFromDate" Font-Bold="true" runat="server" Visible="false" Text="Short Leave From Date"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveFromDate" runat="server" PlaceHolder="YYYY-MM-DD" Visible="false" AutoPostBack="true" CssClass="form-control" OnTextChanged="txtShortLeaveFromDate_TextChanged"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtShortLeaveFromDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtShortLeaveFromDate" Format="yyyy-MM-dd hh:mm:ss tt" runat="server" />--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveFromTime" Font-Bold="true" runat="server" Visible="false" Text="Short Leave From Time"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveFromTime" runat="server" PlaceHolder="HH:MM" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <asp:DropDownList ID="ddlShortLeaveFromTime" Visible="false" runat="server">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveToDate" Font-Bold="true" runat="server" Visible="false" Text="Short Leave To Date"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveToDate" runat="server" PlaceHolder="YYYY-MM-DD" Visible="false" AutoPostBack="true" CssClass="form-control" OnTextChanged="txtShortLeaveToDate_TextChanged"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender4" TargetControlID="txtShortLeaveToDate" Format="dd/MM/yyyy" runat="server" />--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveToTime" Font-Bold="true" runat="server" Visible="false" Text="Short Leave To Time"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveToTime" runat="server" PlaceHolder="HH:MM" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <asp:DropDownList ID="ddlShortLeaveToTime" Visible="false" runat="server">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <%--<asp:Panel ID="pnlParts" runat="server" CssClass="modalPopup" align="center" Style="display: block">
                                    <div style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                                        <table style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                                            <tr>
                                                <td>
                                                    <div class="modal-body">
                                                        <h3>
                                                            <asp:Panel runat="server" Visible="false" ID="panelSuccess">
                                                              
                                                                <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                            </asp:Panel>
                                                            <asp:Panel runat="server" Visible="false" ID="panelFailiure">
                                                               
                                                                <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                                            </asp:Panel>

                                                        </h3>
                                                        <div class="modal-footer">
                                                            <asp:Button runat="server" CausesValidation="false" class="btn btn-primary" Text="OK" ID="btnok" data-dismiss="modal" />
                                                        </div>
                                                    </div>

                                                </td>
                                            </tr>

                                        </table>
                                    </div>
                                </asp:Panel>
                                <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />

                                
                                <cc1:ModalPopupExtender ID="Mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                                    BackgroundCssClass="modalBackground">
                                </cc1:ModalPopupExtender>--%>


                                <%--</ContentTemplate>
                        </asp:UpdatePanel>--%>
                                <%--<div class="col-lg-12">
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Submit" OnClick="btnSubmit_Click" />
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-primary" Text="Clear" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>--%>
                            </div>
                        </div>
                    </div>
                    <%-- </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    <%--<div class="table table-responsive no-padding" align="center">
            <div class="chbSelAll">
                <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
            </div>--%>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Leave Balance
                           <%-- <span class="tools pull-right">
                               <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="mGrid" AutoGenerateColumns="false">--%>
                                            <asp:GridView ID="gvCalculateLeave" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                <Columns>

                                                    <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                    <ItemTemplate>
                                        <div class="GridCheckBox">
                                            <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                                    <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <%--<asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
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

                                                    <asp:TemplateField HeaderText="Balance" AccessibleHeaderText="Balance">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblBalance" Text='<%#DataBinder.Eval(Container.DataItem,"Balance") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--<asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                <ItemTemplate>
                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger  ControlID="imgHelp"/>
            </Triggers>
        </asp:UpdatePanel>
    </section>



    <script type="text/javascript">

        $(function () {

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvCalculateLeave").dataTable();
            $('#gvCalculateLeave').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });



        $("#divUser").hide();

        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divUser").show();
            }
            else {
                $(this).val("Add New");
                $("#divUser").hide();
            }

            //$("#ctl00_ContentPlaceHolder1_txtLeaveFrom").datepick({ dateFormat: 'yyyy/mm/dd' });
            //$("#ctl00_ContentPlaceHolder1_txtLeaveTo").datepick({ dateFormat: 'yyyy/mm/dd' });

        });


        //$(function pageLoad() {
        //    $("#ctl00_ContentPlaceHolder1_txtLeaveFrom").datepicker({ dateFormat: 'yy-mm-dd' });
        //    $("#ctl00_ContentPlaceHolder1_txtLeaveTo").datepicker({ dateFormat: 'yy-mm-dd' });
        //});
        <%--$(function pageLoad1() {

            $("#<%= txtLeaveTo.ClientID %>").datepicker({ dateFormat: 'yyyy-mm-dd' });
        });--%>


        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtLeaveFrom").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtLeaveTo").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtShortLeaveFromDate").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtShortLeaveToDate").datepick({ dateFormat: 'yyyy-mm-dd' });
        }
        //$(document).ready(function () {
        //    var navListItems = $('div.setup-panel div a'),
        //            allWells = $('.setup-content'),
        //            allNextBtn = $('.nextBtn');

        //    allWells.hide();

        //    navListItems.click(function (e) {
        //        e.preventDefault();
        //        var $target = $($(this).attr('href')),
        //                $item = $(this);

        //        if (!$item.hasClass('disabled')) {
        //            navListItems.removeClass('btn-primary').addClass('btn-default');
        //            $item.addClass('btn-primary');
        //            allWells.hide();
        //            $target.show();
        //            $target.find('input:eq(0)').focus();
        //        }
        //    });

        //    allNextBtn.click(function () {
        //        var curStep = $(this).closest(".setup-content"),
        //            curStepBtn = curStep.attr("id"),
        //            nextStepWizard = $('div.setup-panel div a[href="#' + curStepBtn + '"]').parent().next().children("a"),
        //            curInputs = curStep.find("input[type='text'],input[type='url']"),
        //            isValid = true;

        //        $(".form-group").removeClass("has-error");
        //        for (var i = 0; i < curInputs.length; i++) {
        //            if (!curInputs[i].validity.valid) {
        //                isValid = false;
        //                $(curInputs[i]).closest(".form-group").addClass("has-error");
        //            }
        //        }

        //        if (isValid)
        //            nextStepWizard.removeAttr('disabled').trigger('click');
        //    });

        //    $('div.setup-panel div a.btn-primary').trigger('click');
        //});


        //$("#ctl00_ContentPlaceHolder1_txtLeaveFrom").datepick({ dateFormat: 'dd/mm/yyyy' });
        //$("#ctl00_ContentPlaceHolder1_txtLeaveTo").datepick({ dateFormat: 'dd/mm/yyyy' });

    </script>
    <script type="text/javascript" src="js/bootstrap-datepicker/js/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="js/bootstrap-daterangepicker/moment.min.js"></script>
</asp:Content>

