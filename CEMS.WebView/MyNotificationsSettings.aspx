<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MyNotificationsSettings.aspx.cs" Inherits="CEMS.WebView.MyNotificationsSettings" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>


                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <div class="wrapper">
                    <header></header>
                    <div class="row">


                        <section class="panel">

                            <div class="row">
                                <div class="col-md-12">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button runat="server" ID="btnUpdate" OnClick="btnUpdate_Click" Text="Update" CssClass="btn btn-primary pull-right" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <br />
                            

                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">

                                        <div class="panel-body">
                                            <div class="adv-table">



                                                <asp:GridView ID="gvMyNotification" OnRowDataBound="gvMyNotification_RowDataBound" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Id" Visible="false" AccessibleHeaderText="Id">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Transaction Name" AccessibleHeaderText="Transaction Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTransactionName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TransactionName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Email Notification" AccessibleHeaderText="Email Notification">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ckboxEmail" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Web Notification" AccessibleHeaderText="Web Notification">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ckboxWeb" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="SMS Notification" AccessibleHeaderText="SMS Notification">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ckboxSMS" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                        </section>


                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>


    </section>
    <script type="text/javascript">

      
    </script>
</asp:Content>
