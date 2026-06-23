<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="NotificationConfigruation.aspx.cs" Inherits="CEMS.WebView.NotificationConfigruation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        .hideGridColumn {
            display: none;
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

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <section class="panel">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                    </header>
                </div>
                <header class="panel-heading">

                    <span class="tools pull-right">
                        <asp:Button Text="Save" runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />

                    </span>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label>User Name</label>
                                    <asp:DropDownList runat="server" ID="ddlUserName" CssClass="form-control"></asp:DropDownList>

                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <br />
                                    <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" Text="View" CssClass="btn btn-primary"  />

                                </div>
                            </div>

                        </div>
                    </div>
                    <br />
                </header>

                <div class="panel-body">
                    <div class="adv-table">

                        <asp:GridView runat="server" UseAccessibleHeader="true" OnRowDataBound="gvNotificationConfig_RowDataBound" CssClass="table table-striped table-bordered" ID="gvNotificationConfig" AutoGenerateColumns="false">

                            <Columns>


                                <asp:TemplateField ItemStyle-Width="40px">

                                    <%-- <HeaderTemplate>
                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                    </HeaderTemplate>--%>

                                    <ItemTemplate>
                                        <div class="GridCheckBox">
                                            <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                        </div>
                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Access Module ID" AccessibleHeaderText="AccessModuleID">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAccessModuleID" Text='<%#DataBinder.Eval(Container.DataItem,"AccessModuleID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Title" AccessibleHeaderText="Title">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTitle" Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Notification" AccessibleHeaderText="Notification">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkNotification"></asp:CheckBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email Notification" AccessibleHeaderText="EmailNotification">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkEmailNotification"></asp:CheckBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sms Notification" AccessibleHeaderText="SmsNotification">
                                    <ItemTemplate>
                                        <asp:CheckBox runat="server" ID="chkSmsNotification"></asp:CheckBox>
                                    </ItemTemplate>
                                </asp:TemplateField>







                            </Columns>
                        </asp:GridView>

                    </div>
                </div>

            </section>
        </div>
    </div>
</asp:Content>
