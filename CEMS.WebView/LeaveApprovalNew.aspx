<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="LeaveApprovalNew.aspx.cs" Inherits="CEMS.WebView.LeaveApprovalNew" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfAdvReqId" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">

            <!-- Pending & approved inventory start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active">
                                    <a href="#Pending_Request" data-toggle="tab">Pending Leave Request</a>
                                </li>
                                <li class="">
                                    <a href="#Approved_Request" data-toggle="tab">Approved Leave Request</a>
                                </li>

                                <li class="">
                                    <a href="#ApprovedReject_CompOff" data-toggle="tab">Comp Off Approval</a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">

                                <div class="tab-pane active" id="Pending_Request">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div id="divAdminExpenseManagement" runat="server" visible="false">
                                                    <div role="form" class="forms-title">
                                                        <header class="panel-heading">
                                                            <%--User Leave Application--%>
                                                            <asp:Label ID="lblUserLeaveApplication" runat="server" Text="User Leave Application" Visible="false"></asp:Label>
                                                        </header>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblName" Font-Bold="true" Text="Name" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtName" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblLeaveID" Font-Bold="true" Text="Leave ID" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtLeaveID" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblAppliedDate" Font-Bold="true" Text="Applied Date" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtAppliedDate" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblStatus" Font-Bold="true" Text="Status" runat="server"></asp:Label>
                                                                    <asp:DropDownList ID="ddlStatus" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblLeaveFrom" Font-Bold="true" Text="Leave From" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtLeaveFrom" Enabled="false" runat="server" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblLeaveTo" Font-Bold="true" Text="Leave To" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtLeaveTo" Enabled="false" runat="server" AutoPostBack="true" CssClass="form-control"></asp:TextBox>

                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblNoOfDays" Font-Bold="true" Text="No Of Days" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtNoOfDays" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblDayType" Font-Bold="true" Text="Day Type" runat="server"></asp:Label>
                                                                    <asp:DropDownList ID="ddlDayType" Enabled="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblHalfType" Font-Bold="true" Text="Half Type" runat="server"></asp:Label>
                                                                    <asp:DropDownList ID="ddlHalfType" Enabled="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>

                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblLeaveTypes" Font-Bold="true" Text="Leave Types" runat="server"></asp:Label>
                                                                    <asp:DropDownList ID="ddlLeaveTypes" Enabled="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblComment" Font-Bold="true" Text="Comment" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtComment" ReadOnly="true" runat="server" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="325px"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblShortLeaveFromDate" Font-Bold="true" runat="server" Text="Short Leave From Date"></asp:Label>
                                                                    <asp:TextBox ID="txtShortLeaveFromDate" runat="server" Enabled="false" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblShortLeaveFromTime" Font-Bold="true" runat="server" Text="Short Leave From Time"></asp:Label>
                                                                    <asp:TextBox ID="txtShortLeaveFromTime" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblShortLeaveToDate" Font-Bold="true" runat="server" Text="Short Leave To Date"></asp:Label>
                                                                    <asp:TextBox ID="txtShortLeaveToDate" runat="server" Enabled="false" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblShortLeaveToTime" Font-Bold="true" runat="server" Text="Short Leave To Time"></asp:Label>
                                                                    <asp:TextBox ID="txtShortLeaveToTime" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <header class="panel-heading">
                                                            <%--Manager Approval  --%>
                                                            <asp:Label ID="lblManagerApproval" runat="server" Text="Manager Approval" Visible="false"></asp:Label>
                                                        </header>
                                                        <div class="row">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblMngrStatus" Font-Bold="true" Text="Manager Status" runat="server"></asp:Label>
                                                                    <asp:DropDownList ID="ddlMngrStatus" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblManagerComment" Font-Bold="true" Text="Manager Comment" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="TxtManagerComment" runat="server" CssClass="form-control" Height="45px" TextMode="MultiLine" Width="335px"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-md-12 text-right">
                                                                <asp:Button runat="server" ID="btnUpdate" ValidationGroup="btnUpdate" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                                                                <asp:Button runat="server" ID="btnCancel" ValidationGroup="btnUpdate" Text="Cancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" />

                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--  <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                                </div>
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <div class="table table-responsive no-padding" align="center">

                                                            <div class="chbSelAll">
                                                                <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                            </div>

                                                            <asp:GridView ID="gvLeaveApproval" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvLeaveApproval_RowCommand">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblLeaveID" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_ID") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Leave Applied Date" AccessibleHeaderText="Leave Applied Date">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblLeaveAppliedDate" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Applied_Date") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Leave Status" AccessibleHeaderText="Leave Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblLeaveStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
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

                                                                    <asp:TemplateField HeaderText="No Of Days" AccessibleHeaderText="No Of Days" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNoOfDays" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfDays") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="User Comment" AccessibleHeaderText="User Comment" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblUserComment" Text='<%#DataBinder.Eval(Container.DataItem,"User Comment") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Short Leave From Date" AccessibleHeaderText="Short Leave From Date" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblShortLeaveFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveFromDate") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Short Leave From Time" AccessibleHeaderText="Short Leave From Time" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblShortLeaveFromTime" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveFromTime") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Short Leave To Date" AccessibleHeaderText="Short Leave To Date" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblShortLeaveToDate" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveToDate") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Short Leave To Time" AccessibleHeaderText="Short Leave To Time" Visible="false">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblShortLeaveToTime" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveToTime") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Manager Comments" AccessibleHeaderText="Manager Comments">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerComments" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Comments") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                                        <ItemTemplate>
                                                                            <div class="divCreateButtonContainer">
                                                                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("Leave_ID") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>

                                                    </div>
                                                </div>
                                            </section>
                                        </div>
                                    </div>
                                </div>
                                <div class="tab-pane" id="Approved_Request">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div class="panel-body">
                                                    <div class="adv-table">

                                                        <asp:GridView ID="gvapprove" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvLeaveApproval_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLeaveID" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_ID") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Leave Applied Date" AccessibleHeaderText="Leave Applied Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLeaveAppliedDate" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Applied_Date") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Leave Status" AccessibleHeaderText="Leave Status" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLeaveStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Status") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>' runat="server" />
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

                                                                <asp:TemplateField HeaderText="No Of Days" AccessibleHeaderText="No Of Days" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNoOfDays" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfDays") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="User Comment" AccessibleHeaderText="User Comment">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserComment" Text='<%#DataBinder.Eval(Container.DataItem,"User Comment") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Short Leave From Date" AccessibleHeaderText="Short Leave From Date" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblShortLeaveFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveFromDate") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Short Leave From Time" AccessibleHeaderText="Short Leave From Time" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblShortLeaveFromTime" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveFromTime") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Short Leave To Date" AccessibleHeaderText="Short Leave To Date" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblShortLeaveToDate" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveToDate") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Short Leave To Time" AccessibleHeaderText="Short Leave To Time" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblShortLeaveToTime" Text='<%#DataBinder.Eval(Container.DataItem,"ShortLeaveToTime") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Status") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Manager Comments" AccessibleHeaderText="Manager Comments">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblManagerComments" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Comments") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>

                                                    </div>
                                                </div>
                                            </section>
                                        </div>
                                    </div>
                                </div>

                                <div class="tab-pane" id="ApprovedReject_CompOff">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div class="panel-body">
                                                    <div class="adv-table">

                                                        <asp:GridView ID="gvCompOffApproval" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowDataBound="gvCompOffApproval_RowDataBound" OnRowCommand="gvCompOffApproval_RowCommand">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCompOffID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="UserId" AccessibleHeaderText="UserId" Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserId" Text='<%#DataBinder.Eval(Container.DataItem,"UserId") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Worked From" AccessibleHeaderText="Worked From">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblWorkedFrom" Text='<%#DataBinder.Eval(Container.DataItem,"Worked From") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Worked To" AccessibleHeaderText="Worked To">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblWorkedTo" Text='<%#DataBinder.Eval(Container.DataItem,"Worked To") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="User Comment" AccessibleHeaderText="User Comment">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserComment" Text='<%#DataBinder.Eval(Container.DataItem,"User Comment") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="No Of Days" AccessibleHeaderText="No Of Days">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNoOfDays" Text='<%#DataBinder.Eval(Container.DataItem,"No Of Days") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Type Of Leave" AccessibleHeaderText="Type Of Leave">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblTypeOfLeave" Text='<%#DataBinder.Eval(Container.DataItem,"Type Of Leave") %>' runat="server" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Approve" AccessibleHeaderText="Approve">
                                                                    <ItemTemplate>
                                                                        <div class="divCreateButtonContainer">
                                                                            <asp:LinkButton ID="lnkApprove" runat="server" Text="Approve" CommandArgument='<%#Eval("ID") %>' CommandName="Approve" CausesValidation="false"></asp:LinkButton>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Reject" AccessibleHeaderText="Reject">
                                                                    <ItemTemplate>
                                                                        <div class="divCreateButtonContainer">
                                                                            <asp:LinkButton ID="lnkReject" runat="server" Text="Reject" CommandArgument='<%#Eval("ID") %>' CommandName="Reject" CausesValidation="false"></asp:LinkButton>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                        </asp:GridView>

                                                    </div>
                                                </div>
                                            </section>
                                        </div>
                                    </div>
                                </div>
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
            $("#ctl00_ContentPlaceHolder1_gvLeaveApproval").dataTable();
            //$("#example1").dataTable();
            $('#gvLeaveApproval').dataTable({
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
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvapprove").dataTable();
            //$("#example1").dataTable();
            $('#gvapprove').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });




        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvLeaveApproval').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>

</asp:Content>
