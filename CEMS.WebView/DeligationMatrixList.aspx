<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DeligationMatrixList.aspx.cs" Inherits="CEMS.WebView.DeligationMatrixList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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

        .hideGridColumn {
            display: none;
        }
    </style>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:HiddenField runat="server" ID="hfDeligationID" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">
                <div class="row">
                    <div class="col-md-12">
                       <%-- <div class="panel">--%>

                           <%-- <header class="panel-heading">


                                <br />
                            </header>--%>

                          <%--  <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">

                                        <asp:Label ID="lblAssignManager" Visible="false" runat="server" Text="Assign Manager "></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvAssignManager" runat="server" ControlToValidate="txtAssignManager" CssClass="failureNotification" ValidationGroup="vgSubmit">*</asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtAssignManager" Visible="false" runat="server" class="form-control" placeholder="Assign Manager" AutoPostBack="true"></asp:TextBox>

                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetUsers"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtAssignManager"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>
                                </div>--%>
                              <%--  <div class="col-md-4">
                                    <div class="form-group">

                                        <asp:Label ID="lblUserName" Visible="false" runat="server" Text="UserName "></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUserName" CssClass="failureNotification" ValidationGroup="vgSubmit">*</asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtUserName" Visible="false" runat="server" class="form-control" placeholder="User Name" AutoPostBack="true"></asp:TextBox>

                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetUsers"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtUserName"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                    </div>
                                </div>--%>


<%--                            </div>--%>
                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            Deligation Matrix List
                            <span class="tools pull-right">

                                <asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new addNew" runat="server" />

                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                                        </header>


                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <div class="display table table-striped" align="center">
                                                    <div class="chbSelAll">
                                                        <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                                    </div>
                                                    <asp:GridView ID="gvDeligationMaster" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvDeligationMaster_RowCommand">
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


                                                            <asp:TemplateField HeaderText="Manager Name">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblManagerID" Text='<%#DataBinder.Eval(Container.DataItem,"ManagerID") %>' Visible="false" runat="server" />
                                                                    <asp:Label ID="lblAssignManager" Text='<%#DataBinder.Eval(Container.DataItem,"Assign Manager") %>' runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="User Name" AccessibleHeaderText="User Name">
                                                                <ItemTemplate>
                                                                    <asp:HiddenField ID="hfDeligationID" runat="server" Value='<%#DataBinder.Eval(Container.DataItem,"DeligationID")%>' />
                                                                    <asp:Label ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>' Visible="false" runat="server" />
                                                                    <asp:Label ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"User Name") %>' runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkEdit" Text="Edit" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"DeligationID")%>' CommandName="Edit" runat="server" CausesValidation="false"></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>



                                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                <ItemTemplate>
                                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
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
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDeligationMaster').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>

