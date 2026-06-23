<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="AssignLeave" CodeBehind="AssignLeave.aspx.cs" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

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

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <div class="wrapper">

        <section class="content">
            <%--<div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">
                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="box-header">
                                <h3 class="box-title">Assign Yearly Leave</h3>
                            </div>
                        </div>
                    </div>--%>
            <%--<div class="wrapper">--%>
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                        </header>
                        <%--   <div class="col-sm-12">
                        <div class="box box-primary box-header">--%>
                        <%--<div class="box-body">--%>
                        <%--<div class="box-header col-sm-2">
                                    <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                                </div>--%>
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <div class="panel-body" id="collapseExample">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Leave Type</label>
                                                    <%--  <asp:Label ID="Label1" runat="server" Font-Bold="true" Text="Leave Type"></asp:Label>--%>
                                                    <asp:DropDownList ID="ddlLeaveType" OnSelectedIndexChanged="ddlLeaveType_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Year</label>
                                                    <%--  <asp:Label ID="lblYear" runat="server" Font-Bold="true" Text="Year"></asp:Label>--%>
                                                    <asp:DropDownList ID="ddlAddLeaveForYear" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>


                                            <%--<div class="box-body">--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <br />
                                                    <%--<label>Enter Name</label>--%>
                                                    <label>.</label>
                                                    <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click1" Text="Assign Leave" CssClass="btn btn-primary pull-right" />
                                                    <asp:TextBox ID="txtName" Visible="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetName"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtName"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                </div>
                                            </div>



                                            <%--<div class="col-sm-2">
                                <asp:Button runat="server" ID="btnAssignLeave" Visible="false" ValidationGroup="btnAssignLeave" OnClick="btnAssignLeave_Click" Text="Assign Leave" CssClass="btn btn-primary" />
                            </div>

                            <div class="box-header col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click1" Text="Assign Leave" CssClass="btn btn-primary" />
                            </div>

                            <div class="col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClick="btnActivate_Click" OnClientClick="return CheckSelection(this.id)" />
                            </div>

                            <div class="col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClick="btnDeactivate_Click" OnClientClick="return CheckSelection(this.id)" />
                            </div>--%>

                                            <%--<div class="col-sm-2">
                                    <asp:DropDownList ID="ddlAddLeaveForYear" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>--%>
                                            <%--</div>--%>

                                            <%--</div>--%>


                                            <%--   <div class="Box-Body">
                        <div class="container_order" id="divDiscount">--%>
                                            <%-- <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                <ContentTemplate>--%>
                                            <%--<div class="box-body">
                                        <div class="col-lg-12">
                                            <div class="box-footer col-sm-2">
                                                <label>Enter Name</label>
                                                <asp:TextBox ID="txtName" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="autoVendorName" runat="server" ServiceMethod="GetName"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                            </div>



                                            <%--<div class="box-footer col-sm-2">
                                                <label>Leave Type</label><br />
                                                <asp:DropDownList ID="ddlLeaveType" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>--%>
                                            <%--  </div>
                                    </div>--%>
                                            <%--    </ContentTemplate>
                            </asp:UpdatePanel>--%>
                                            <%--    </div>
                    </div>--%>
                                        </div>



                                        <%--<asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click1" Text="Assign Leave" CssClass="btn btn-primary pull-right" />--%>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <%--</div>--%>
        </section>

        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Assign Leave List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="display table table-striped" align="center">
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>

                                <%--<div class="box-body table-responsive no-padding" align="center">
        <div class="chbSelAll">
            <asp:CheckBox runat="server" Visible="false" ID="chboxGrid" onclick="javascript:HeaderClick(this);" />
        </div>--%>
                                <asp:GridView ID="gvAssignYearlyLeave" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="true">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="40px">

                                            <HeaderTemplate>
                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                            </HeaderTemplate>

                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="User ID" AccessibleHeaderText="User ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveTypePL" Text='<%#DataBinder.Eval(Container.DataItem,"Leave Type PL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Eligible PL" AccessibleHeaderText="Eligible PL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEligiblePL" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible PL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveTypeCL" Text='<%#DataBinder.Eval(Container.DataItem,"Leave Type CL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Eligible CL" AccessibleHeaderText="Eligible CL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEligibleCL" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible CL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="LeaveType" AccessibleHeaderText="LeaveType">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveTypeSL" Text='<%#DataBinder.Eval(Container.DataItem,"Leave Type SL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Eligible SL" AccessibleHeaderText="Eligible SL">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEligibleSL" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible SL") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField HeaderText="CL" AccessibleHeaderText="CL">
                    <ItemTemplate>
                        <asp:TextBox ID="gvtxtCL" runat="server"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="PL" AccessibleHeaderText="PL">
                    <ItemTemplate>
                        <asp:TextBox ID="gvtxtPL" runat="server"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="SL" AccessibleHeaderText="SL">
                    <ItemTemplate>
                        <asp:TextBox ID="gvtxtSL" runat="server"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>--%>



                                        <%--<asp:TemplateField HeaderText="Submit">
                    <ItemTemplate>--%>
                                        <%--<asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("LeaveType_ID")%>' CommandName="EditLeave" CausesValidation="false"></asp:LinkButton>--%>
                                        <%--<asp:ImageButton ID="btnSubmit" runat="server" Height="30px" Width="60px" ImageUrl="~/Images/Submit.jpg" OnClick="btnSubmit_Click"/>
                    </ItemTemplate>
                </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="Delete">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandArgument='<%#Eval("UserID")%>' CommandName="DeleteLeave" CausesValidation="false"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:Button ID="btnDeleted" runat="server" Text="Delete" OnClick="btnDeleted_Click"/>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField ItemStyle-Width="40px">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkboxSelectAll" runat="server" onclick="CheckAllEmp(this);" />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemTemplate>
                            <asp:CheckBox ID="chkAll" runat="server"></asp:CheckBox>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                                        <%--<asp:TemplateField HeaderText="Assign Leave">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkAssignLeave" runat="server" Text="Delete" CommandArgument='<%#Eval("UserID")%>' CommandName="DeleteLeave" CausesValidation="false" OnClick="lnkAssignLeave_Click"></asp:LinkButton>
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

        <%--<div class="box-body table-responsive no-padding" align="center">
        <div class="chbSelAll">
            <asp:CheckBox runat="server" Visible="false" ID="CheckBox1" onclick="javascript:HeaderClick(this);" />
        </div>
        <asp:GridView ID="gvAssignLeave" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="true">
            <Columns>
                <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                    <ItemTemplate>
                        <div class="GridCheckBox">
                            <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="User ID" AccessibleHeaderText="User ID">
                    <ItemTemplate>
                        <asp:Label ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                    <ItemTemplate>
                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                    <ItemTemplate>
                        <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Assign Leave">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkAssignLeave" runat="server" Text="Delete" CommandArgument='<%#Eval("UserID")%>' CommandName="DeleteLeave" CausesValidation="false" OnClick="lnkAssignLeave_Click"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                    <ItemTemplate>
                        <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>

    </div>--%>

        <%-- <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
        <ContentTemplate>--%>

        <%-- <script type="text/javascript">
        function CheckAllEmp(Checkbox) {
            var GridVwHeaderChckbox = document.getElementById("<%=GridVwHeaderChckbox.ClientID %>");
            for (i = 1; i < GridVwHeaderChckbox.rows.length; i++) {
                GridVwHeaderChckbox.rows[i].cells[3].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
            }
        }
    </script>--%>
    </div>

    <script type="text/javascript">


<%--        function CheckAllEmp(Checkbox) {
            
            var GridVwHeaderChckbox = document.getElementById("<%=gvAssignYearlyLeave.ClientID %>");
            
            for (i = 1; i < gvAssignYearlyLeave.rows.length; i++) {
                gvAssignYearlyLeave.rows[i].cells[4].getElementsByTagName("INPUT")[0].checked = Checkbox.checked;
            }
        }--%>



        $("#divDiscount").hide();
        $(function () {

            //
            //$("#ctl00_ContentPlaceHolder1_txtDOB").datepick({ dateFormat: 'dd M yyyy' });


            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divDiscount").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divDiscount").hide();

            }
        });

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvAssignYearlyLeave").dataTable();

            $('#gvAssignYearlyLeave').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divDiscount").show();
            }
            else {
                $(this).val("Add New");
                $("#divDiscount").hide();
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


        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvAssignYearlyLeave').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#dvGridWidth').width($('#dvScreenWidth').width());
        });


    </script>



    <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

