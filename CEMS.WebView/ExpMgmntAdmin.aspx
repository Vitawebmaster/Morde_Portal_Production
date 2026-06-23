<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="ExpMgmntAdmin" EnableEventValidation="false" CodeBehind="ExpMgmntAdmin.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <body class="skin-blue">
        <!-- header logo: style can be found in header.less -->
        <%--<header class="header">
                    <a href="index.html" class="logo">
                        <!-- Add the class icon to your logo image or logo icon to add the margining -->
                        CEMS
                    </a>
                </header>--%>
        <%--<div class="wrapper row-offcanvas row-offcanvas-left">--%>
        <!-- Right side column. Contains the navbar and content of the page -->
        <%--<aside class="right-side">--%>
        <!-- Content Header (Page header) -->

        <section class="content" style="overflow-x: scroll">
            <div class="from-section">
                <div class="panel panel-blue margin-bottom-40">

                    <div class="block-content">

                        <div class="box box-primary">
                            <div class="col-lg-12">
                                <div class="col-sm-7">
                                    <div class="form-group">
                                        <asp:Label ID="lblAdminExpenseManagement" runat="server" Text="Admin Expense Management" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                    </div>
                                </div>

                            </div>

                        
                        <%--    <div class="col-sm-4">--%>
                        <div class="col-sm-12">
                            <div id="divAdminExpenseManagement">

                                <table class="table table-bordered table-striped">
                                    <tr>

                                        <td>

                                            <asp:Label ID="ExpenseType" Font-Bold="true" Text="Expense Type" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtExpenseType" runat="server" CssClass="form-control"></asp:TextBox>
                                        </td>
                                        <td>

                                            <asp:Label ID="lblExpenseDetails" Font-Bold="true" Text="Expense Details" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtExpenseDetails" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-left" OnClick="btnAdd_Click" Text="Add"></asp:Button>
                                        </td>

                                    </tr>
                                    
                                    
                                </table>


                            </div>
                        </div>
                        <div class="Header">
                            <table  class="table table-bordered table-striped">
                                <tr>
                                    <td>
                                        
                                  
                                        <asp:Button Text="Update" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnUpdate" CommandName="Update" runat="server" OnClick="btnUpdate_Click" />
                                        
                                  
                                        <asp:Button Text="Delete" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnDelete" CommandName="Delete" runat="server" OnClick="btnDelete_Click" />
                                   
                                        <asp:Button Text="Cancel" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnCancel" CommandName="Cancel" runat="server" OnClick="btnCancel_Click" />
                                    </td>
                                </tr>
                            </table>
                        </div>

                        <%-- </div>--%>
                    </div>
                    </div>
                    <div class="table table-responsive no-padding" align="center">

                        <div class="chbSelAll">
                            <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                        </div>

                        <asp:GridView ID="gvExpMgmntAdmin" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvExpMgmntAdmin_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Expense ID" AccessibleHeaderText="Expense ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExpenseID" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_ID") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Expense Type" AccessibleHeaderText="Expense Type">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExpenseType" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Type") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Expense Details" AccessibleHeaderText="Expense Details">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExpenseDetails" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Details") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("Expense_ID")%>' CommandName="EditHoliday" CausesValidation="false"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>

        </section>

        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <script type="text/javascript">
                    $(function () {

                        $(".no-print").hide();
                        $("#ctl00_ContentPlaceHolder1_gvExpMgmntAdmin").dataTable();
                        $('#gvCreateDelivery').dataTable({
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

                   
                </script>
                </body>
            </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>

