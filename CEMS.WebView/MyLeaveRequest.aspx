<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="MyLeaveRequest" CodeBehind="MyLeaveRequest.aspx.cs" %>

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
    <asp:ScriptManager runat="server"></asp:ScriptManager>
    <asp:HiddenField ID="hfUserID" runat="server" />
    <section class="content"  style="overflow-x: scroll">

     <%--   <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">
                    <div class="container_order">
                        <div class="box-header">
                            <h3 class="box-title">My Leave </h3>
                        </div>
                        <div class="row">--%>
         <div class="wrapper">
            <!-- My Leave  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                           My Leave
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                        </header>
                         <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <div class="panel-body collapse" id="collapseExample">
                                    <form role="form" class="forms-title">
                            <%--<div class="col-lg-12" style="margin: 20px 0;">


                                <div class="col-lg-2">--%>
                                         <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                    <label>User Name</label>
                                    <asp:TextBox ID="txtUserName" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                                        </form>

                    </div>
                                </ContentTemplate>
                             </asp:UpdatePanel>
                                             </div>
            </div>

            <%--<div class="col-xs-12">
                <div class="box box-primary ">
                    <div class="table table-responsive ">
                        <div class="checkbox">
                        </div>--%>
                 <div class="row">
                 <div class="col-md-12">
                     <section class="panel">
                         <header class="panel-heading">
                            My leave Request List
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                         </header>

                         <div class="panel-body">
                             <div class="adv-table">
                                 <div class="display table table-striped" align="center">
                                     <div class="chbSelAll">
                                         <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                     </div>
                        <asp:GridView ID="gvMyLeaveRequest" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                            <Columns>

                                <asp:TemplateField HeaderText="Leave_ID" AccessibleHeaderText="Leave_ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveID" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_ID") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Leave Applied Date" AccessibleHeaderText="Leave Applied Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveAppliedDate" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Applied_Date") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Leave Status" AccessibleHeaderText="Leave Status" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Status") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Leave From" AccessibleHeaderText="Leave From" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveFrom" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_From") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Leave To" AccessibleHeaderText="Leave To" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveTo" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_To") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Type Of Day" AccessibleHeaderText="Type Of Day" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTypeOfDay" Text='<%#DataBinder.Eval(Container.DataItem,"Type Of Day") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Full/Half Day" AccessibleHeaderText="Full/Half Day" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFullHalfDay" Text='<%#DataBinder.Eval(Container.DataItem,"Full/Half Day") %>' runat="server" />
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Leave_Type" AccessibleHeaderText="Leave_Type">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="No Of Days" AccessibleHeaderText="No Of Days">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoOfDays" Text='<%#DataBinder.Eval(Container.DataItem,"No Of Days") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="My Comment" AccessibleHeaderText="My Comment">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMyComment" Text='<%#DataBinder.Eval(Container.DataItem,"My Comment") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMngr_Status" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Status") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Manager Comments" AccessibleHeaderText="Manager Comments">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMngrComments" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Comments") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                    <ItemTemplate>--%>
                                <%--  <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("CustomerID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />--%>
                                <%--<asp:LinkButton ID="lbtnEdit" Text="Edit" OnClick="lbtnEdit_Click" CommandArgument='<%# Eval("Leave_ID") %>' CausesValidation="false" runat="server" />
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
                </div>
             
        </div>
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

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvMyLeaveRequest").dataTable();
            //$("#example1").dataTable();
            $('#gvMyLeaveRequest').dataTable({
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

    <%--  <script type="text/javascript">
        $(document).ready(function () {
            $('#dvGridWidth').width($('#dvScreenWidth').width());
        });
    </script>--%>
</asp:Content>

