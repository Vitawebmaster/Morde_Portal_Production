<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="LeaveManagement.aspx.cs" Inherits="CEMS.WebView.LeaveManagement" %>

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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <%--<div class="col-md-12">
                <div class="panel pull-right">
                    <header class="panel-heading">
                        <span>
                            <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" /></span>
                    </header>
                </div>
            </div>--%>
            <div class="row">
                <div class="col-md-5">
                    <div class="panel">
                        <header class="panel-heading">
                            <span class="title-tools pull-right ">
                                <%--<asp:LinkButton ID="lnkHelp" runat="server" Text="Help" OnClick="lnkHelp_Click"></asp:LinkButton>--%>
                                <%--<asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />--%>
                                <%--<button class="btn btn-new" type="button" id="Button1" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                            </span>
                        </header>
                        <div class="panel-body">
                            <h4>
                                <asp:Label ID="lblUSerName" runat="server" />
                                <span class="text-muted small">
                                    <br />
                                    <%--   Designation-  <asp:Label ID="lblDesignation"  runat="server" /></span>--%></h4>

                            <div class="profile-pic text-center">
                                <%-- <img alt="" src="Images/Userlogo.ico">--%>
                            </div>
                            <ul class="p-info">
                                <li>
                                    <%--<div class="title">Gender</div>
                                    <div class="desk">Male</div>--%>
                                </li>
                                <li>
                                    <%--<div class="title">Founder</div>
                                    <div class="desk">MFPL Pvt. Ltd.</div>--%>
                                </li>
                                <li>
                                    <%--<div class="title">Education</div>
                                    <div class="desk">MCOM</div>--%>
                                </li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="col-md-7">
                    <section class="panel">
                        <header class="panel-heading">
                            Leaves Balance
                  <span class="tools pull-right">
                     <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                      <a href="javascript:;" class="fa fa-chevron-down"></a>
                      <%--<a href="javascript:;" class="fa fa-times"></a>--%>
                  </span>
                            <span></span>
                        </header>
                        <div class="panel-body">
                            <section id="unseen">
                                <div class="adv-table">
                                    <div class="display table table-striped" align="center">
                                        <div class="chbSelAll">
                                            <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                        </div>
                                        <asp:GridView ID="gvLeaveInfo" CssClass="table table-striped table-bordered" runat="server" AutoGenerateColumns="false">
                                            <Columns>
                                                <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                 <ItemTemplate>
                                                     <div class="icheck">
                                                         <div class="minimal-blue">
                                                             <div class="checkbox ">
                                                                 <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                             </div>
                                                         </div>
                                                     </div>
                                                 </ItemTemplate>
                                             </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblLeaveType" Text='<%#DataBinder.Eval(Container.DataItem,"Leave Types") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Opening Balances" AccessibleHeaderText="Opening Balances">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="Label2" Text='<%#DataBinder.Eval(Container.DataItem,"Yearly Leave") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Availed" AccessibleHeaderText="Availed">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAvailed" Text='<%#DataBinder.Eval(Container.DataItem,"Availed") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Balance" AccessibleHeaderText="Balance">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBalance" Text='<%#DataBinder.Eval(Container.DataItem,"Balance") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </section>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Leaves
                  <span class="tools pull-right">
                      <button class="btn btn-primary" type="button" onclick="window.location.href='Leave_Application.aspx'">Apply for Leave</button>
                      <button class="btn btn-primary" type="button" onclick="window.location.href='CompOff.aspx'">Apply for CompOff</button>
                  </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="CheckBox1" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView CssClass="table table-striped table-bordered" ID="gvLeaveRequest" runat="server" OnRowCommand="gvLeaveRequest_RowCommand" OnRowDataBound="gvLeaveRequest_RowDataBound" AutoGenerateColumns="false">
                                        <Columns>
                                            <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                 <ItemTemplate>
                                                     <div class="icheck">
                                                         <div class="minimal-blue">
                                                             <div class="checkbox ">
                                                                 <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                             </div>
                                                         </div>
                                                     </div>
                                                 </ItemTemplate>
                                             </asp:TemplateField>--%>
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

                                            <asp:TemplateField HeaderText="Leave ID" AccessibleHeaderText="Leave Id">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLeaveID" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Name" Visible="false" AccessibleHeaderText="Name">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Leave Applied Date" AccessibleHeaderText="Leave Applied Date">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLeave_Applied_Date" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Applied_Date") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Leave Type" AccessibleHeaderText="Leave Type">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLeave_Type" Text='<%#DataBinder.Eval(Container.DataItem,"Leave_Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="No.Of Days " AccessibleHeaderText="No.Of Days">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblNoOfDays" Text='<%#DataBinder.Eval(Container.DataItem,"No Of Days") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="My comment " AccessibleHeaderText="My Comment">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMyComment" Text='<%#DataBinder.Eval(Container.DataItem,"My Comment") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMngr_Status" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Status") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Manager Comments" AccessibleHeaderText="Manager Comments">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMngr_Comments" Text='<%#DataBinder.Eval(Container.DataItem,"Mngr_Comments") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cancel" AccessibleHeaderText="Cancel">
                                                <ItemTemplate>
                                                    <div class="divCreateButtonContainer">
                                                        <asp:LinkButton ID="lnkEdit" runat="server" Text="Cancel Leave" CommandArgument='<%#Eval("Leave_ID") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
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

    </section>
    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvLeaveRequest').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>

</asp:Content>
