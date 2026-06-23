<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorForecastList.aspx.cs" Inherits="CEMS.WebView.DistributorForecastList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div class="panel-body">
                        <asp:Button runat="server" CssClass="btn btn-primary pull-right" ID="btnCreate" OnClick="btnCreate_Click" Text="Create"></asp:Button>
                        <br />
                        <br />

                        <div class="row">
                            <div class="panel-body">
                                <div class="adv-table">
                                    <asp:GridView ID="gvDistributorForecastList" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDistributorForecastList_RowCommand" OnRowDataBound="gvDistributorForecastList_RowDataBound">
                                        <Columns>
                                           <%-- <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTemplateID" Text='<%#DataBinder.Eval(Container.DataItem,"TemplateID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Template Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTemplateName" Text='<%#DataBinder.Eval(Container.DataItem,"TemplateName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="FromYear">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblFromYear" Text='<%#DataBinder.Eval(Container.DataItem,"Year") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="From Month">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblFromMonth" Text='<%#DataBinder.Eval(Container.DataItem,"FromMonth") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ToYear">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblToYear" Text='<%#DataBinder.Eval(Container.DataItem,"Year") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="To Month">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblToMonth" Text='<%#DataBinder.Eval(Container.DataItem,"ToMonth") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        
                                            <asp:TemplateField HeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Distributor Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit">

                                                <ItemTemplate>
                                                    <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("TemplateID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                                </ItemTemplate>

                                            </asp:TemplateField>


                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>

            </div>
        </div>
    </div>
</asp:Content>
