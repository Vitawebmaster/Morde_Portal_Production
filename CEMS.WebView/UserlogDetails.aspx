<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="UserlogDetails.aspx.cs" Inherits="CEMS.WebView.UserlogDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

     <style type="text/css">
        .hideGridColumn {
            display: none;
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
     <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>



    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        <span class="tools pull-right">
                          
                        </span>
                        <br />
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server"  UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvUserlogDeatils" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>
                                   

                                    <asp:TemplateField HeaderText="ID"  AccessibleHeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="IPAddress"  AccessibleHeaderText="IPAddress">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblIPAddress" Text='<%#DataBinder.Eval(Container.DataItem,"IPAddress") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                   


                                    <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Country" AccessibleHeaderText="Country">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCountry" Text='<%#DataBinder.Eval(Container.DataItem,"Country") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    
                                    <asp:TemplateField HeaderText="Logintime" AccessibleHeaderText="Logintime">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblLogintime" Text='<%#DataBinder.Eval(Container.DataItem,"Logintime") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="logouttime" AccessibleHeaderText="logouttime">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lbllogouttime" Text='<%#DataBinder.Eval(Container.DataItem,"logouttime") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                  
                                </Columns>

                            </asp:GridView>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    </div>
</asp:Content>
