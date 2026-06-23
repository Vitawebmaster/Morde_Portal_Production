<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="AdminLeave" CodeBehind="AdminLeave.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager2" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel ID="upDetails" runat="server">
        <ContentTemplate>

            <div class="wrapper" style="overflow-x: scroll">
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">


                            <header class="panel-heading">

                                <asp:HiddenField runat="server" ID="hfDiscountID" />
                                <asp:HiddenField runat="server" ID="hfchkEdit" />
                                <asp:HiddenField runat="server" ID="hfItemID" />


                                <%--  <span class="title-tools pull-right">
                            <button class="btn btn-new addNew" id="btnAddNew" type="button"><i class="fa fa-plus"></i>Add New</button>
                        </span>--%>

                                <br />
                            </header>
                            <div class="row">
                                <div class="col-md-12">

                                    <div class="col-sm-12">

                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-md-3 hidden">
                                                    <label hidden="hidden">LeaveType ID</label>
                                                    <asp:TextBox ID="txtLeaveTypeID" ReadOnly="true" AutoPostBack="true" runat="server" Visible="false" CssClass="form-control"></asp:TextBox>

                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Type Of Leave</label>
                                                        <asp:TextBox ID="txtTypeOfLeave" AutoPostBack="true" ToolTip="Enter type of leave like PL, CL, SL" runat="server" CssClass="form-control error"></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="REVtxtTypeOfLeave" runat="server"
                                                            ControlToValidate="txtTypeOfLeave" ErrorMessage="Characters only"
                                                            ForeColor="Red" ValidationExpression="[a-zA-Z]+"> </asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Description</label>
                                                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control error"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Eligible Days</label>
                                                        <asp:TextBox ID="txtEligibleDays" AutoPostBack="true" ToolTip="Eligible Days" runat="server" CssClass="form-control error"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <label>.</label>
                                                    <div class="form-group">
                                                        <asp:Button runat="server" ID="Button1" ValidationGroup="btnClear" Text="Submit" OnClick="btnAdd_Click" CssClass="btn btn-primary" />
                                                        <%--      <span class="tools pull-right">--%>

                                                        <asp:Button Text="Clear" CssClass="btn btn-primary" CausesValidation="false" ID="btnCancel" CommandName="Delete" OnClick="btnCancel_Click" runat="server" />
                                                        <%--    </span>--%>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                    </div>



                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Leave Type List
                                    <span class="tools pull-right">
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClick="btnActivate_Click" OnClientClick="return CheckSelection(this.id)" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClick="btnDeactivate_Click" OnClientClick="return CheckSelection(this.id)" />
                                        <%--<asp:Button Text="Clear" CssClass="btn btn-primary" CausesValidation="false" ID="btnCancel" CommandName="Delete" OnClick="btnCancel_Click" runat="server" />--%>
                                    </span>
                            </header>
                            <div class="table table-responsive no-padding" align="center">

                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                </div>

                                <asp:GridView ID="gvAdminLeave" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvAdminLeave_RowCommand">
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
                                        <asp:TemplateField HeaderText="LeaveType ID" AccessibleHeaderText="LeaveType ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveTypeID" Text='<%#DataBinder.Eval(Container.DataItem,"LeaveType_ID") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Type Of Leave" AccessibleHeaderText="Type Of Leave">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTypeOfLeave" Text='<%#DataBinder.Eval(Container.DataItem,"Type Of Leave") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Eligible Days" AccessibleHeaderText="Eligible Days">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEligibleDays" Text='<%#DataBinder.Eval(Container.DataItem,"Eligible Days") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" Text="Edit" CommandArgument='<%#Eval("LeaveType_ID")%>' CommandName="EditLeave" runat="server" CausesValidation="false"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandArgument='<%#Eval("LeaveType_ID")%>' CommandName="DeleteLeave" CausesValidation="false" OnClick="lnkDelete_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>




                                    </Columns>
                                </asp:GridView>
                            </div>
                        </section>


                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>


    <%--</div>--%>


    <script type="text/javascript">


        $(document).ready(function () {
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

            $(".addNew").click(function () {

                $(".collapse").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divDiscount").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divDiscount").hide();
                }

            });

            $(function () {
                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();
                $('#gvUser').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvAdminLeave').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



    </script>

</asp:Content>

