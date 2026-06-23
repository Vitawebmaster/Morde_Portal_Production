<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MyFavourites.aspx.cs" Inherits="CEMS.WebView.MyFavourites" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div class="wrapper">
                    <div class="col-md-12">
                        <div class="col-md-12">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="panel">
                                        <header class="panel-heading">


                                            <asp:Button runat="server" ID="btnShowMyProfile" CssClass="btn btn-primary pull-right" OnClick="btnShowMyProfile_Click" Text="My Profile" />

                                            
                                            <br />
                                        </header>
                                        <div class="panel-body">

                                            <br />
                                            <div class="col-md-4">
                                                <asp:Repeater runat="server" ID="childRepeater" >
                                                    <HeaderTemplate>
                                                        <table class="table table-bordered">
                                                            <thead>
                                                                <tr>
                                                                    <th class="text-center">My Favourite</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tbody>
                                                            <tr>

                                                                <td>
                                                                    <asp:Label Visible="false" ID="lblid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>' />
                                                                    <asp:HyperLink ID="hyperlink1" Font-Size="Larger" Font-Bold="true" runat="server" NavigateUrl='<%#"~/"+ DataBinder.Eval (Container.DataItem, "PageUrl")%>' Text='<%# DataBinder.Eval(Container.DataItem, "Title")%>'>
                                                                    </asp:HyperLink>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        </table>

                                                    </FooterTemplate>
                                                </asp:Repeater>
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
