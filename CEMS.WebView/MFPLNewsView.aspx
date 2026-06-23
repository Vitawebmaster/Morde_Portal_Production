<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MFPLNewsView.aspx.cs" Inherits="CEMS.WebView.MFPLNewsView" %>

 <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
            <asp:ScriptManager runat="server"></asp:ScriptManager>       
     <uc1:uscmsgbox id="uscMsgBox2" runat="server" class="panel-heading" />


    <div class="row">
        <div class="col-md-12">
            <section class="panel">
                <header class="panel-heading">
                    MFPL News List
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                </header>
                <div class="panel-body">
                    <div class="adv-table">
                        <%--  <div class="display table table-striped" align="center">--%>
                        <div class="chbSelAll">
                            <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                        </div>
                        <asp:GridView CssClass="table table-striped table-bordered" OnRowCommand="gvMFPLNewsView_RowCommand" ID="gvMFPLNewsView" runat="server" AutoGenerateColumns="false">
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
                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="MFPLNewsID">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMFPLNewsID" Text='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="AssignedTo" AccessibleHeaderText="AssignedTo" Visible="false">

                                    <ItemTemplate>

                                        <asp:Label runat="server" Visible="false" ID="lblAssignedToID" Text='<%#DataBinder.Eval(Container.DataItem,"NewsAsssignmentID") %>'></asp:Label>
                                        <asp:Label runat="server" ID="lblAssignedTo" Text='<%#DataBinder.Eval(Container.DataItem,"NewsDescription") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Title" AccessibleHeaderText="Title">

                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTitle" Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublishedDate" AccessibleHeaderText="PublishedDate">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPdate" Text='<%#DataBinder.Eval(Container.DataItem,"WhenEntered") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="YoutubeLink" AccessibleHeaderText="YoutubeLink" Visible="false">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="YoutubeLink" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"YoutubeLink") %>' NavigateUrl='<%#DataBinder.Eval(Container.DataItem,"YoutubeLink") %>'></asp:HyperLink>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Photo" AccessibleHeaderText="Photo" Visible="false">
                                     <ItemTemplate>
                                        <%-- <asp:HyperLink ID="lblgvPhotoooo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Photo") %>' NavigateUrl='<%#"~/MFPLNewsImages/Photo"+DataBinder.Eval(Container.DataItem,"Photo") %>'></asp:HyperLink>--%>
                                            <asp:Image Width="120" ImageUrl='<%#"~/MFPLNewsImages/"+DataBinder.Eval(Container.DataItem,"Photo") %>' runat="server" ID="lblgvPhotoooo" />
                                            <asp:HiddenField runat="server" ID="hfgvPhoto" Value='<%#DataBinder.Eval(Container.DataItem,"Photo") %>' />
                                        </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Video" AccessibleHeaderText="Video" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblVideo" Text='<%#DataBinder.Eval(Container.DataItem,"Video") %>'></asp:Label>
                                        <asp:HiddenField runat="server" ID="hfgvVideo" Value='<%#DataBinder.Eval(Container.DataItem,"Video") %>' />

                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status" SortExpression="IsActive">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                  <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="cmdView" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>'   runat="server" CausesValidation="false" ID="lnkView"  Text="View" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete" AccessibleHeaderText="Delete">
                                            <ItemTemplate>
                                                 <asp:LinkButton CommandName="cmdDelete" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"MFPLNewsID") %>' runat="server" CausesValidation="false" ID="lnkDelete" Text="Delete" />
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
