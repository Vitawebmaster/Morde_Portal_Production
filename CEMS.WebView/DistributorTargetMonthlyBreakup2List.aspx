<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorTargetMonthlyBreakup2List.aspx.cs" Inherits="CEMS.WebView.DistributorTargetMonthlyBreakup2List" %>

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

                        <br>
                        <br>
                        <div class="row">
                            <div class="panel-body">
                                <div class="adv-table">
                                    <asp:GridView ID="gvDistributorTargetMonthlyBreakup" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDistributorTargetMonthlyBreakup_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                            <asp:TemplateField HeaderText="Target Name" ItemStyle-CssClass="text-left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTargetName" Text='<%#DataBinder.Eval(Container.DataItem,"TargetName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="For Year" ItemStyle-CssClass="text-left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblForYear" Text='<%#DataBinder.Eval(Container.DataItem,"For Year") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Title" ItemStyle-CssClass="text-left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblProduct" Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="WhenEntered" ItemStyle-CssClass="text-left">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"WhenEntered") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit" ItemStyle-CssClass="text-left">

                                                <ItemTemplate>
                                                    <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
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
