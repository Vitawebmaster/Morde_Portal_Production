<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" Inherits="AdavaceRequestPaymentStatus" CodeBehind="AdavaceRequestPaymentStatus.aspx.cs" %>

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
        <section class="content"  style="overflow-x: scroll">
            <div class="row" style="margin: 0; padding: 0;">
                <div class="box box-primary">
                    <div class="box-header">
                        <div class="container_order">
                            <div class="stepwizard">
                                <div class="stepwizard-row setup-panel">
                                    <%--<div class="stepwizard-step">
                                                        <a href="#step-1" type="button" class="btn btn-primary btn-circle">1</a>
                                                        <p>Step 1</p>
                                                    </div>--%>
                                    <%--<div class="stepwizard-step">
                                                        <a href="#step-2" type="button" class="btn btn-default btn-circle" disabled="disabled">2</a>
                                                        <p>Step 2</p>
                                                    </div>
                                                    <div class="stepwizard-step">
                                                        <a href="#step-3" type="button" class="btn btn-default btn-circle" disabled="disabled">3</a>
                                                        <p>Step 3</p>
                                                    </div>--%>
                                    <div class="col-lg-12">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <asp:Label ID="lblPaymentApproval" runat="server" Text="Payment Approval" Font-Bold="true" Font-Names="Calibri" Font-Size="X-Large"></asp:Label>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <%--<asp:form role="form" action="" method="post">--%>
                            <%--<div class="row setup-content" id="step-1">--%>

                            <div class="col-lg-12">
                                <asp:HiddenField ID="hfAdvReqId1" runat="server" />
                                <!-- Bill to Start -->
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lbUserName" Visible="false" Font-Bold="true" Text="User Name" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtUserName" Visible="false" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <%--<div class="box-header">
                                        <h3 class="box-title" id="TitleUserLeaveApplication">Advance Request Payment Status</h3>
                                    </div>--%>
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblAdvReqPayStat" runat="server" Text="Advance Request Payment Status" Font-Bold="true" Font-Names="Castellar" Visible="false" Font-Underline="true"></asp:Label>
                                    </div>
                                </div>
                            </div>


                            <div class="col-lg-12">
                                <div class="box-body">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <asp:Label ID="lblName" Visible="false" Font-Bold="true" Text="Name" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtName" Visible="false" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <asp:Label ID="lblDate" Visible="false" Font-Bold="true" Text="Date" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtDate" Visible="false" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                            <cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <asp:Label ID="lblAdvanceAmmountRequest" Visible="false" Font-Bold="true" Text="Adv Amt Request" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtAdvanceAmmountRequest" Visible="false" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <asp:Label ID="lblStatus" Visible="false" Font-Bold="true" Text="Status" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlStatus" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <asp:Label ID="lblReasonforAdvanced" Visible="false" Font-Bold="true" Text="Reason for Advanced" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtReasonforAdvanced" Visible="false" ReadOnly="true" runat="server" Class="TextBox" Height="70px" Width="335px" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>
                            </div>


                            <div class="col-lg-12">
                                <div class="col-sm-5">
                                    <div class="form-group">
                                        <asp:Label ID="lblMngrAppforPaymentStatus" runat="server" Text="Manager Approval for Payment Status" Font-Bold="true" Font-Names="Castellar" Visible="false" Font-Underline="true"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-12">
                                <%--<h3 class="box-title" id="TitleManagerApprovalforPaymentStatus">Manager Approval for Payment Status</h3>--%>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblMngrStatus" Visible="false" Font-Bold="true" Text="Manager Status" runat="server"></asp:Label>
                                        <asp:DropDownList ID="ddlMngrStatus" Visible="false" Enabled="false" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList></td>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblManagerComment" Visible="false" Font-Bold="true" Text="Manager Comment" runat="server"></asp:Label>
                                        <asp:TextBox ID="TxtManagerComment" Visible="false" ReadOnly="true" runat="server" CssClass="form-control" Height="70px" TextMode="MultiLine" Width="425px"></asp:TextBox>
                                    </div>
                                </div>

                            </div>

                            <div class="col-lg-12">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblFinancAppforPayStat" runat="server" Text="Financial Approval for Payment Status" Font-Bold="true" Font-Names="Castellar" Visible="false" Font-Underline="true"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <%--<h3 class="box-title" id="TitleFinancialApprovalforPaymentStatus">Financial Approval for Payment Status</h3>--%>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblFinancialStatus" Visible="false" Font-Bold="true" Text="Financial Status" runat="server"></asp:Label>
                                        <asp:DropDownList ID="ddlFinancialStatus" Visible="false" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList></td>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblfinanceamount" Visible="false" Font-Bold="true" Text="Financial Amount" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtfinanceamount" Visible="false" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblFinancialComment" Visible="false" Font-Bold="true" Text="Financial Comment" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtFinancialComment" Visible="false" runat="server" Class="TextBox" Height="70px" TextMode="MultiLine" Width="325px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                                <ContentTemplate>--%>
                            <div class="col-lg-12">
                                <div class="col-sm-1">
                                    <div class="form-group">
                                        <asp:Button runat="server" ID="btnUpdate" Visible="false" ValidationGroup="btnUpdate" Text="Update" OnClick="btnUpdate_Click" CssClass="btn btn-primary" />
                                        <%--<asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-center" Text="Submit"/>--%>
                                    </div>
                                </div>

                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button runat="server" ID="btnCancel" Visible="false" ValidationGroup="btnUpdate" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-primary" />
                                    </div>
                                </div>
                            </div>
                            <%--</ContentTemplate>
                            </asp:UpdatePanel>--%>
                            <!-- /.box-body -->
                            <%--</form>--%>

                            <%--</div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </body>

    <form role="form">
        <div class="col-lg-12">

            <div class="box-body table-responsive no-padding" align="center">
                <table class="table table-hover">
                    <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" Style="text-align: center;" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="mGrid" AutoGenerateColumns="false">--%>
                   
                     <asp:GridView ID="gvPaymentStaus" runat="server" CssClass="table table-striped table-bordered" BorderColor="#0073bf" Style="text-align: center;" OnRowCommand="gvPaymentStaus_RowCommand" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="Advance Request Id">
                                <ItemTemplate>
                                    <asp:Label ID="lblAdvanceRequestId" Text='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="User Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"User_Name") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Adv Ammount Request">
                                <ItemTemplate>
                                    <asp:Label ID="lblAdvAmmountRequest" Text='<%#DataBinder.Eval(Container.DataItem,"AdvAmmountRequest") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Reason for Advanced">
                                <ItemTemplate>
                                    <asp:Label ID="lblReasonforAdvanced" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonforAdvanced") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Manager Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Manager Comment">
                                <ItemTemplate>
                                    <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Financial_Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblFinancialStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Financial_Status") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Financial_Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblFinancialAmount" Text='<%#DataBinder.Eval(Container.DataItem,"Financial_Amount") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Financial_Comment">
                                <ItemTemplate>
                                    <asp:Label ID="lblFinancialComment" Text='<%#DataBinder.Eval(Container.DataItem,"Financial_Comment") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <div class="divCreateButtonContainer">
                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("Adv_Req_Id") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </table>
            </div>
        </div>
    </form>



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

      
    </script>
</asp:Content>
