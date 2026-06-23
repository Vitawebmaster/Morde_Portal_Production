<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ASMFeedBackList1.aspx.cs" Inherits="CEMS.WebView.ASMFeedBackList1" %>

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
                    <asp:GridView ID="GridView1" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand" OnRowDataBound="GridView1_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="NationalTargetID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNationalTargetID" Text='<%#DataBinder.Eval(Container.DataItem,"NationalTargetID") %>'></asp:Label>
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

                            <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-left">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Tonns" ItemStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTonns" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns","{0:n2}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Revenue" ItemStyle-CssClass="text-right">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRevenue" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue","{0:n2}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Create" ItemStyle-CssClass="text-left">
                                <ItemTemplate>
                                    <asp:LinkButton CommandName="Create" CommandArgument='<%#Eval("ID") + "," + Eval("NationalTargetID") %>' runat="server" CausesValidation="false" ID="lnkCreate" Text="Create" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                         </div>
                </section>
            </div>
        </div>
    </div>

</asp:Content>
