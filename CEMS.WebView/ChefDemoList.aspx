<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ChefDemoList.aspx.cs" Inherits="CEMS.WebView.ChefDemoList" %>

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
            -moz-opacity: 1;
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
    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <span class="title-tools pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>
                                                <img src="Images/ajax-loader.gif" />
                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered"  OnRowCommand="gvChefDemo_RowCommand" runat="server" ID="gvChefDemo"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="ChefDemoHdrId" AccessibleHeaderText="ChefDemoHdrId">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblChefDemoHdrId" Text='<%#DataBinder.Eval(Container.DataItem,"ChefDemoHdrId") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tour Name" AccessibleHeaderText="Tour Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"TourName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Chef Name" AccessibleHeaderText="Chef Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblChefName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ChefDemoHdrId") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


