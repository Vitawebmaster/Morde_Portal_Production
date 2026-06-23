<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="EditTasks.aspx.cs" Inherits="CEMS.WebView.EditTasks" %>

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
      <asp:HiddenField ID="hfUpload" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>


    <%--   <asp:Button Text="Close" runat="server" CssClass="btn btn-new pull-right" data-dismiss="modal" aria-hidden="true" />--%>
    <%-- <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>--%>
    <div class="wrapper" style="overflow-x: scroll">
        <!-- Customer list start -->
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div role="form" class="forms-title">

                        <header class="panel-heading" style="font-size: 20px">
                            Edit Tasks 
                        </header>
                        <div class="panel-body">
                            <div class="row">
                                <%--  <section class="panel">
            <div class="row">--%>
                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="col-md-5">
                                            <div class="form-group">
                                                <label>
                                                    <h4><strong>Task Name</strong></h4>
                                                </label>
                                                <asp:TextBox runat="server" ID="txtTaskName" CssClass="form-control" />


                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-8">
                                            <div class="form-group">
                                                <label>Task Details</label>
                                                <asp:TextBox runat="server" Height="105px" TextMode="MultiLine" ID="txtDetails" CssClass="form-control" />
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

                                                <%-- <select id="Priority" class="form-control">
								<option value="1">High</option>
								<option value="2">Medium</option>
								<option value="3">Low</option>
    
								</select>--%>
                                            </div>
                                        </div>
                                        <asp:UpdatePanel ID="UpStatus" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Status</label>
                                                        <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlStatus" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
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


                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Start Date</label>
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                <%-- <cc1:CalendarExtender ID="txtStartDate" TargetControlID="txtStartDate" Format="dd/MM/yyyy" runat="server" />--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <label>Target Date</label>
                                                <asp:TextBox ID="txtTargetDate" runat="server" CssClass="form-control" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                                <%-- <cc1:CalendarExtender ID="caltrdDate" TargetControlID="txtTargetDate" Format="dd/MM/yyyy" runat="server" />--%>
                                            </div>
                                        </div>
                                    </div>

                                    <%--<div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group" id="assign" runat="server">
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
                                                <div class="col-md-4">
                                                    <div class="form-group" id="Lb1" runat="server">
                                                        <label>Assigned to</label>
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

                                                <div class="col-md-4">
                                                    <label>Task Assigned to user</label>
                                                    <div>
                                                        <asp:ListBox ID="ListBox2" runat="server" Height="200px" Width="300px" SelectionMode="Multiple"></asp:ListBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="form-group">
                                                <label>History</label><br />
                                                <asp:TextBox Height="205px" runat="server" TextMode="MultiLine" ID="txtHistory" CssClass="form-control" />
                                            </div>
                                        </div>
                                    </div>

                                    <asp:UpdatePanel ID="up" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="row" id="divComment">
                                                <div class="col-md-10">
                                                    <div class="form-group">
                                                        <label>Comment</label><br />
                                                        <asp:TextBox runat="server" Height="205px" TextMode="MultiLine" ID="txtComment" CssClass="form-control" />
                                                        <asp:RequiredFieldValidator ID="rfvComment" ValidationGroup="vgSubmit" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="txtComment" runat="server" />
                                                    </div>
                                                </div>
                                            </div>


                                            <asp:Label ID="lblUploadImage" runat="server" Text="Upload Image" Font-Bold="true"></asp:Label>
                                            <asp:FileUpload ID="flFileUpload" runat="server" />

                                               <asp:Label runat="server" ID="StatusLabel" Visible="false" Font-Bold="true" Text="Upload status: " />

                                            <span class="tools pull-right">
                                                <%-- <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-new" />--%>
                                                <asp:Button ID="btnSubmit" runat="server" Text="Update" OnClick="btnSubmit_Click" CssClass="btn btn-new" />
                                            </span>
                                        </ContentTemplate>
                                          <Triggers>
                                           <asp:PostBackTrigger ControlID="btnSubmit" />
                                              </Triggers>
                                    </asp:UpdatePanel>


                                </div>

                            </div>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>



</asp:Content>
