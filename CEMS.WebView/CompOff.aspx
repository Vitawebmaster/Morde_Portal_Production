<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CompOff.aspx.cs" MasterPageFile="~/CEMS.master" Inherits="CEMS.WebView.CompOff" %>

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
    <%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>--%>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content" style="overflow-x: scroll">
        <%--  <div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="box-header">
                                        <h3 class="box-title">Comp Off Request</h3>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>

        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Compensatory Leave Application
                            <span class="title-tools pull-right">
                                
                     <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" CausesValidation="false" OnClick="imgHelp_Click"/>
                                <%-- <button class="btn btn-new" type="button" id="Button1" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                            </span>
                        </header>
                        <%-- <div class="row" style="margin: 0; padding: 0;"></div>
                        <div class="col-sm-12">
                            <div class="box-footer col-sm-2">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>
                        </div>--%>

                        <%--  <div class="col-sm-3">
                        <div class="form-group">
                            &nbsp;
                        </div>
                    </div>
                    <div class="container_order" id="divUser">
                        <div class="box-body">
                            <div class="col-lg-12">--%>
                        <div class="panel-body">
                            <div class="row">

                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>User ID</label>
                                        <asp:TextBox ID="txtUID" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>Date</label>
                                        <asp:TextBox ID="txtAppliedDate" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%--<cc1:CalendarExtender ID="calInvDate" TargetControlID="txtAppliedDate" Format="dd/MM/yyyy" runat="server" />--%>
                                    </div>
                                </div>

                                <%-- <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Status</label>--%>
                                <asp:DropDownList ID="ddlStatus" Visible="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                <%-- </div>
                                        </div>--%>
                                <%-- <div class="col-md-3">
                                            <div class="form-group">--%>
                                <%--   <label>Name</label>--%>

                                <asp:TextBox ID="txtName" Visible="false" runat="server" CssClass="form-control"></asp:TextBox>
                                <%-- </div>
                                        </div>--%>
                            </div>
                            <div class="row">
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>Work Date From</label><asp:RequiredFieldValidator runat="server" ID="reqName" ControlToValidate="txtWorkFrom" ErrorMessage="*" />
                                        <asp:TextBox ID="txtWorkFrom" runat="server" OnTextChanged="txtWorkFrom_TextChanged" CssClass="form-control"></asp:TextBox>
                                        <%--<cc1:CalendarExtender ID="CalendarExtender2" TargetControlID="txtWorkFrom" Format="dd/MM/yyyy" runat="server" />--%>
                                    </div>
                                </div>
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>Work Date To</label>
                                        <asp:TextBox ID="txtWorkTo" runat="server" CssClass="form-control" OnTextChanged="txtWorkTo_TextChanged"></asp:TextBox>
                                        <%--<cc1:CalendarExtender ID="CalendarExtender3" TargetControlID="txtWorkTo" Format="dd/MM/yyyy" runat="server" />--%>
                                    </div>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upNOD" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>No Of Days</label>
                                                <asp:TextBox ID="txtNoOfDays" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>Leave Types</label><asp:RequiredFieldValidator ControlToValidate="ddlLeaveTypes" ID="RequiredFieldValidator1"
                                            CssClass="errormesg" ErrorMessage="*"
                                            InitialValue="0" runat="server" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:DropDownList ID="ddlLeaveTypes" AutoPostBack="true" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                            <asp:ListItem Value="6">Comp Off</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Details of Work</label><asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="txtComment" ErrorMessage="*" />
                                        <asp:TextBox ID="txtComment" runat="server" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="325px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <%-- <div class="row">
                                        <div class="col-md-12">--%>
                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary pull-right" Text="Submit" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnBack" runat="server" CssClass="btn btn-primary pull-right" Text="Back" OnClick="btnBack_Click" />
                            <%--</div>
                                    </div>--%>

                            <%--<div class="col-sm-2">
                                        <div class="form-group">
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-center" Text="Clear" OnClick="btnClear_Click" />
                                        </div>
                                    </div>--%>
                        </div>
                    </div>

                    <%--</div>--%>
                </div>
                <%-- <div class="table table-responsive no-padding" align="center">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
                            </div>--%>


                <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="mGrid" AutoGenerateColumns="false">--%>
            </div>

        </div>
        </body>
    </section>
    <%--   </ContentTemplate>
    </asp:UpdatePanel>--%>

    <script type="text/javascript">

        $(function () {

            $("#ctl00_ContentPlaceHolder1_txtWorkFrom").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtWorkTo").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtAppliedDate").datepick({ da: 'mm-dd-yyyy' });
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


    </script>
</asp:Content>
