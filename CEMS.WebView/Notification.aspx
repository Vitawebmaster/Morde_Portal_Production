<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Notification.aspx.cs" Inherits="CEMS.WebView.Notification" %>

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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />


                    </header>
                </div>

                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">

                                <div class="panel-body">


                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">

                                                <div class="panel-body">
                                                    <div class="adv-table">

                                                        <asp:GridView ID="gvNotification" EmptyDataText="There Is No Record" OnRowDataBound="gvNotification_RowDataBound" OnRowCommand="gvNotification_RowCommand" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                            <Columns>

                                                                <asp:TemplateField HeaderText="Type" AccessibleHeaderText="Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblType" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Type") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Count" AccessibleHeaderText="Count">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Count") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Message" AccessibleHeaderText="Message">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMessage" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"[Message]") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Details" AccessibleHeaderText="Details">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton CommandName="cmdDetails" CommandArgument='<%# Eval("Type") %>' runat="server" CausesValidation="false" ID="lnkcmDetails" Text="Details" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>








                                                            </Columns>
                                                        </asp:GridView>
                                                        <br />
                                                        <br />
                                                        <asp:GridView ID="gvgetnotification" OnRowCommand="gvgetnotification_RowCommand" EmptyDataText="There Is No Record" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                            <Columns>

                                                                <asp:TemplateField HeaderText="No" Visible="false" AccessibleHeaderText="No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"No") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Type" AccessibleHeaderText="Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblType" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Type") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Count" AccessibleHeaderText="Count">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Count") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Message" AccessibleHeaderText="Message">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblMessage" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Message") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Delete" AccessibleHeaderText="Delete">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton CommandName="cmdDelete" CommandArgument='<%# Eval("Type")+","+ Eval("No") %>'  runat="server" CausesValidation="false" ID="lnkcmDetails" Text="Delete" />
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
                </div>

            </ContentTemplate>

        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">

       
    </script>

</asp:Content>


