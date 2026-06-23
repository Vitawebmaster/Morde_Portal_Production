<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Tasks.aspx.cs" Inherits="CEMS.WebView.Tasks" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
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
    <!--body wrapper start-->
    <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server" />
    <div style="text-align: center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="updatepanel1">
        <ContentTemplate>

            <div class="wrapper">
                <header class="panel-heading" style="font-size: 20px">
                    Tasks
                            <span class="tools pull-right">
                                <asp:Button ID="btnAddNew" Text="Add New" runat="server" CssClass="btn btn-new" data-toggle="modal" OnClick="btnAddNew_Click" href="#myModal" />
                                <asp:Button Text="List View" Visible="false" ID="btnListview" runat="server" OnClick="btnListview_Click" CssClass="btn btn-new" />
                                <asp:Button ID="btnCreatedByme" Text="Created By Me" OnClick="btnCreatedByme_Click" runat="server" CssClass="btn btn-new" />
                                <asp:Button Text="Assigned By Me" ID="btnAssignByMe" OnClick="btnAssignByMe_Click" runat="server" CssClass="btn btn-new" />
                                <asp:Button Text="Assigned To Me" ID="btnAssignToMe" OnClick="AssignToMe_Click" runat="server" CssClass="btn btn-new" />

                            </span>
                </header>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- page end-->
    <!--body wrapper end-->

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myModal" class="modal fade">
        <div class="modal-dialog modal-dialog-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <asp:Button Text="Close" runat="server" CssClass="btn btn-new pull-right" data-dismiss="modal" aria-hidden="true" />
                    <h4 class="modal-title">Add New Task</h4>
                </div>
                <div class="modal-body">
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label>
                                        <h4><strong>Task Name</strong></h4>
                                    </label>
                                    <asp:TextBox runat="server" ID="txtTaskName" CssClass="form-control" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" SetFocusOnError="true" ValidationGroup="vgSubmit" InitialValue="0" ErrorMessage="**" ControlToValidate="txtTaskName" runat="server" />

                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-8">
                                <div class="form-group">
                                    <label>Task Details</label>
                                    <asp:TextBox runat="server" Height="105px" TextMode="MultiLine" ID="txtDetails" CssClass="form-control" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" SetFocusOnError="true" ValidationGroup="vgSubmit" InitialValue="0" ErrorMessage="**" ControlToValidate="txtDetails" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Priority</label>
                                    <asp:DropDownList ID="ddlPriority" CssClass="form-control" runat="server">
                                        <asp:ListItem Selected="True" Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="1">High</asp:ListItem>
                                        <asp:ListItem Value="2">Medium</asp:ListItem>
                                        <asp:ListItem Value="3">Low</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvPriority" ValidationGroup="vgSubmit" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlPriority" runat="server" />
                                </div>
                            </div>
                            <asp:UpdatePanel ID="UpStatus" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Status</label>
                                            <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvStatus" ValidationGroup="vgSubmit" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlStatus" runat="server" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </div>

                        <div class="row">

                            <div class="col-md-3">
                                <div class="form-group">
                                    <label>Timebound</label>
                                    <asp:DropDownList ID="ddlTimebound" CssClass="form-control" runat="server">
                                        <asp:ListItem Selected="True">Select</asp:ListItem>
                                        <asp:ListItem Value="1">YES</asp:ListItem>
                                        <asp:ListItem Value="0">NO</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvTimebound" SetFocusOnError="true" ValidationGroup="vgSubmit" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlTimebound" runat="server" />

                                </div>
                            </div>

                            <asp:UpdatePanel ID="upDate" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Start Date</label>
                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvStartDate" ValidationGroup="vgSubmit" ErrorMessage="***" ControlToValidate="txtStartDate" runat="server"></asp:RequiredFieldValidator>

                                            <cc1:CalendarExtender ID="calStartDate" TargetControlID="txtStartDate" Format="dd/MM/yyyy" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">

                                            <label>Target Date</label>
                                            <asp:TextBox ID="txtTargetDate" runat="server" CssClass="form-control" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvTatgetDate" ValidationGroup="vgSubmit" ErrorMessage="***" ControlToValidate="txtTargetDate" runat="server"></asp:RequiredFieldValidator>
                                            <cc1:CalendarExtender ID="caltrdDate" TargetControlID="txtTargetDate" Format="dd/MM/yyyy" runat="server" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </div>
                        <hr />
                       <%-- <div class="row" visible="false">
                            <div class="col-md-4" >
                                <div class="form-group">
                                    <label>Assign To</label><br />
                                    <div style="height: 250px; overflow: scroll">
                                        <asp:CheckBoxList ID="chkAssignTo" runat="server" CssClass="form-Control">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>
                        </div>--%>

                        <asp:UpdatePanel ID="Ass" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-5">
                                        <div class="form-group" id="Lb1" runat="server">
                                            <label>Assigned To</label>
                                            <div>
                                                <asp:ListBox ID="ListBox1" runat="server" Height="200px" Width="300px" SelectionMode="Multiple"></asp:ListBox>
                                            </div>
                                            <div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-1">
                                        <label>.</label>
                                        <table>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Button ID="btn1" OnClick="btn1_Click" runat="server" Text=">" Width="45px" />
                                                </td>
                                            </tr>

                                            <%--  <tr>
                                                    <td>
                                                        <asp:Button ID="btn2" runat="server" Text=">>" Width="45px" />
                                                    </td>
                                                </tr>--%>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btn3" OnClick="btn3_Click" runat="server" Text="<" Width="45px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <%-- <tr>
                                                    <td>
                                                        <asp:Button ID="btn4" runat="server" Text="<<" Width="45px" />
                                                    </td>
                                                </tr>--%>
                                        </table>
                                    </div>

                                    <div class="col-md-5">
                                        <label>Task Assigned to user</label>
                                        <div>
                                            <asp:ListBox ID="ListBox2" runat="server" Height="200px" Width="300px" SelectionMode="Multiple"></asp:ListBox>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>



                <div class="modal-footer">
                    <span class="tools pull-right">
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-new" />
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-new" />
                    </span>
                </div>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-md-12">
            <div class="panel">
                <header class="panel-heading">
                </header>
                <asp:UpdatePanel ID="upPopup" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
                                </div>
                                <asp:GridView ID="gvTasks" runat="server" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" OnRowCommand="gvTasks_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksName" AccessibleHeaderText="TasksName">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TaskName")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksDetails" AccessibleHeaderText="TasksDetails">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksDetails" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Details")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by">
                                            <ItemTemplate>
                                                <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Created By")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Priority" AccessibleHeaderText="Priority">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPriority" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Priority")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Timebound" HeaderText="Timebound">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTimebound" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Timebound")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created On" AccessibleHeaderText="Created On">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreatedOn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CreatedOn")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Start Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Target Date" AccessibleHeaderText="Target Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTargetDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Target Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LnkeditgvTasks" Text="Edit" runat="server" CommandArgument='<%# Eval("ID") %>' CausesValidation="false" CommandName="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                </div>
                                <asp:GridView ID="gvAssignToMe" runat="server" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" OnRowCommand="gvAssignToMe_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksName" AccessibleHeaderText="TasksName">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TaskName")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksDetails" AccessibleHeaderText="TasksDetails">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksDetails" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Details")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Created by")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Priority" AccessibleHeaderText="Priority">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPriority" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Priority")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Timebound" HeaderText="Timebound">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTimebound" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Timebound")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created On" AccessibleHeaderText="Created On">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreatedOn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CreatedOn")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Start Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Target Date" AccessibleHeaderText="Target Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTargetDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Target Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" Text="Edit" runat="server" CommandArgument='<%# Eval("ID") %>' CausesValidation="false" CommandName="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" ID="CheckBox2" Visible="false" />
                                </div>
                                <asp:GridView ID="gvAssignByMe" runat="server" UseAccessibleHeader="true" OnRowCommand="gvAssignByMe_RowCommand" CssClass="table table-striped table-bordered" AutoGenerateColumns="False">
                                    <Columns>

                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksName" AccessibleHeaderText="TasksName">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TaskName")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="TasksDetails" AccessibleHeaderText="TasksDetails">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTasksDetails" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Details")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreatedby" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Created By")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Priority" AccessibleHeaderText="Priority">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPriority" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Priority")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField AccessibleHeaderText="Timebound" HeaderText="Timebound">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTimebound" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Timebound")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Created On" AccessibleHeaderText="Created On">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreatedOn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CreatedOn")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Start Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Target Date" AccessibleHeaderText="Target Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTargetDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Target Date")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" Text="Edit" runat="server" CommandArgument='<%# Eval("ID") %>' CausesValidation="false" CommandName="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <script type="text/javascript">

        function pageLoad() {
            
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd/mm/yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtTargetDate").datepick({ dateFormat: 'dd/mm/yyyy' });
        };

        function DisplayInfo(id) {
            
            //alert(index);
            // call ajax method
            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "Tasks.aspx/DisplayInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#myModal").html(data.d);
                }
            });
        }
    </script>
</asp:Content>
