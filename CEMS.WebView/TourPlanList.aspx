<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TourPlanList.aspx.cs" Inherits="CEMS.WebView.TourPlanList" %>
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
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnNewVisit" CausesValidation="false" OnClick="btnNewVisit_Click" Text="New Tour" CssClass="btn btn-primary pull-right" />

                                    </span>

                                      <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnPJP" CausesValidation="false" OnClick="btnPJP_Click" Text="PJP" CssClass="btn btn-primary pull-right" />

                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">



                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvTourPlanList" 
                                                    OnRowCommand="gvTourPlanList_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvTourPlanList_RowDataBound">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>


                                                        <asp:TemplateField HeaderText="Id" HeaderStyle-CssClass="GridHeader" Visible="false" AccessibleHeaderText="Id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblId" Text='<%#DataBinder.Eval(Container.DataItem,"id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Customer Name" Visible="false" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Tour Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Tour Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"TourName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Agenda" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Agenda">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblAgenda" Text='<%#DataBinder.Eval(Container.DataItem,"Agenda") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Start Date" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Start Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStartDate" Text='<%#DataBinder.Eval(Container.DataItem,"StartDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="End Date" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="End Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        
                                                        <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="End Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblstatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="View" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="View">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    <%--      <asp:TemplateField HeaderText="Delete" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Delete">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Delete" Visible="false" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkDelete" Text="Delete" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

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
