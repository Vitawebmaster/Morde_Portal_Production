<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="AdvanceApprovalNew.aspx.cs" Inherits="CEMS.WebView.AdvanceApprovalNew" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField ID="hfAdvReqId" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <section class="content" style="overflow-x: scroll">
        <body onkeypress="return disableCtrlKeyCombination(event);" onkeydown="return disableCtrlKeyCombination(event);">
            <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
            <div class="wrapper">
                <!-- Pending & approved inventory start -->
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading custom-tab dark-tab">
                                <ul class="nav nav-tabs">
                                    <li class="active">
                                        <a href="#Pending_Request" data-toggle="tab">Pending Request</a>
                                    </li>
                                    <li class="">
                                        <a href="#Approved_Request" data-toggle="tab">Approved Request</a>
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
                                                        <%-- <form role="form" class="forms-title">
                                                        --%>
                                                        <header class="panel-heading">
                                                            User Advance Request Approval
                                                         <asp:Label ID="lblUserAdvanceRequest" runat="server" Text="User Advance Request" Visible="false"></asp:Label>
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
                                                                    <asp:Label ID="lblDate" Font-Bold="true" Text="Date" runat="server"></asp:Label>

                                                                    <asp:TextBox ID="txtDate" runat="server" ReadOnly="true" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                                    <cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblAdvanceAmmountRequest" Font-Bold="true" Text="Adv Amt Request" runat="server"></asp:Label>

                                                                    <asp:TextBox ID="txtAdvanceAmmountRequest" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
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
                                                                    <asp:Label ID="lblReasonforAdvanced" Font-Bold="true" Text="Reason for Advanced" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtReasonforAdvanced" ReadOnly="true" runat="server" Class="form-control" Width="235px" TextMode="MultiLine"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <header class="panel-heading">
                                                            <%-- Manager Approval   --%>
                                                            <asp:Label ID="lblManagerApproval1" runat="server" Text="Manager Approval"></asp:Label>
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
                                                                    <asp:TextBox ID="TxtManagerComment" runat="server" CssClass="form-control" TextMode="MultiLine" Width="245px"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                        </div>

                                                        <div class="row">
                                                            <div class="col-md-12 text-right">
                                                                <asp:Button runat="server" ID="btnUpdate" ValidationGroup="btnUpdate" Text="Update" OnClick="btnUpdate_Click" class="btn btn-primary" />
                                                                <asp:Button runat="server" ID="btnCancel" ValidationGroup="btnUpdate" Text="Cancel" OnClick="btnCancel_Click" class="btn btn-primary" />

                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--  <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>

                                                    <div class="panel-body">
                                                        <div class="adv-table">
                                                            <div class="table table-responsive no-padding" align="center">

                                                                <div class="chbSelAll">
                                                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                                </div>

                                                                <asp:GridView ID="gvAdvanseReqApproveReject" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvAdvanseReqApproveReject_RowCommand">
                                                                    <%-- OnRowCommand="gvAdvanseReqApproveReject_RowCommand">--%>
                                                                    <Columns>
                                                                        <%--<asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                                                        <%--                                                                    <asp:TemplateField ItemStyle-Width="40px">

                                                                        <HeaderTemplate>
                                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                                        </HeaderTemplate>

                                                                        <ItemTemplate>
                                                                            <div class="GridCheckBox">
                                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                                            </div>
                                                                        </ItemTemplate>

                                                                    </asp:TemplateField>--%>

                                                                        <asp:TemplateField HeaderText="Adv Req Id" AccessibleHeaderText="Adv Req Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblAdvanceRequestId" Text='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>


                                                                        <asp:TemplateField HeaderText="User Name" AccessibleHeaderText="User Name">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblUserName" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"User_Name") %>' runat="server" />
                                                                                <asp:Label ID="lblUName"  Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Adv Amount Request" AccessibleHeaderText="Adv Amount Request">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblAdvAmmountRequest" Text='<%#DataBinder.Eval(Container.DataItem,"AdvAmmountRequest") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStatus" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                                                                <asp:Label ID="lblExStaus" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Status") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Reason for Advanced" AccessibleHeaderText="Reason for Advanced">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblReasonforAdvanced" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonforAdvanced") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Manager Comment" AccessibleHeaderText="Manager Comment">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                                            <ItemTemplate>
                                                                                <div class="divCreateButtonContainer">
                                                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("Adv_Req_Id") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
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

                                                            <asp:GridView ID="gvApproveRequest" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvAdvanseReqApproveReject_RowCommand">

                                                                <Columns>

                                                                    <%--                         <asp:TemplateField ItemStyle-Width="40px">

                                                                        <HeaderTemplate>
                                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                                        </HeaderTemplate>

                                                                        <ItemTemplate>
                                                                            <div class="GridCheckBox">
                                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                                            </div>
                                                                        </ItemTemplate>

                                                                    </asp:TemplateField>--%>

                                                                    <asp:TemplateField HeaderText="Adv Req Id" AccessibleHeaderText="Adv Req Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAdvanceRequestId" Text='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>


                                                                    <asp:TemplateField HeaderText="User Name" AccessibleHeaderText="User Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"User_Name") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Adv Amount Request" AccessibleHeaderText="Adv Amount Request">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAdvAmmountRequest" Text='<%#DataBinder.Eval(Container.DataItem,"AdvAmmountRequest") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Reason for Advanced" AccessibleHeaderText="Reason for Advanced">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblReasonforAdvanced" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonforAdvanced") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Manager Status" AccessibleHeaderText="Manager Status">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Manager Comment" AccessibleHeaderText="Manager Comment">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblManagerComment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <%--   <asp:TemplateField HeaderText="Edit">
                                                                        <ItemTemplate>
                                                                            <div class="divCreateButtonContainer">
                                                                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("Adv_Req_Id") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>
                                                                </Columns>
                                                            </asp:GridView>
                                                            <%-- //grid--%>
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
        </body>
    </section>
    <script type="text/javascript">




        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvAdvanseReqApproveReject").dataTable();
            $('#gvAdvanseReqApproveReject').dataTable({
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
            $("#ctl00_ContentPlaceHolder1_gvApproveRequest").dataTable();
            $('#gvApproveRequest').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvAdvanseReqApproveReject').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }

        var message = "Function Disabled!";
        ///////////////////////////////////
        function clickIE4() {
            if (event.button == 2) {
                alert(message);
                return false;
            }
        }
        function clickNS4(e) {
            if (document.layers || document.getElementById && !document.all) {
                if (e.which == 2 || e.which == 3) {
                    alert(message);
                    return false;
                }
            }
        }
        if (document.layers) {
            document.captureEvents(Event.MOUSEDOWN);
            document.onmousedown = clickNS4;
        }
        else if (document.all && !document.getElementById) {
            document.onmousedown = clickIE4;
        }
        document.oncontextmenu = new Function("return false")

        function disableCtrlKeyCombination(e) {
            //list all CTRL + key combinations you want to disable
            var forbiddenKeys = new Array('a', 'c', 'x', 'v');
            var key;
            var isCtrl;
            if (window.event) {
                key = window.event.keyCode;     //IE
                if (window.event.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            else {
                key = e.which;     //firefox
                if (e.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            //if ctrl is pressed check if other key is in forbidenKeys array
            if (isCtrl) {
                for (i = 0; i < forbiddenKeys.length; i++) {
                    //case-insensitive comparation
                    if (forbiddenKeys[i].toLowerCase() == String.fromCharCode(key).toLowerCase()) {
                        alert('Key combination CTRL + ' + String.fromCharCode(key) + ' has been disabled.');
                        return false;
                    }
                }
            }
            return true;
        }
    </script>
</asp:Content>
