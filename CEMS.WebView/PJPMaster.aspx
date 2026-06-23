<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PJPMaster.aspx.cs" Inherits="CEMS.WebView.PJPMaster" %>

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
                            <%-- <asp:Button ID="btnBACK" Text=" Create Concern " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />--%>
                        </span>
                        <span class="title-tools pull-right">
                            <asp:Button runat="server" ID="btnPJP" CausesValidation="false" OnClick="btnPJP_Click" Text="Tour Plan" CssClass="btn btn-primary pull-right" />

                        </span>
                        <br />
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvPJPMaster" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>


                                    <asp:TemplateField HeaderText="PJPId" Visible="false" AccessibleHeaderText="PJPId">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPJPId" Text='<%#DataBinder.Eval(Container.DataItem,"PJPId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="Name" Visible="false" AccessibleHeaderText="UserId">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblUserId" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>




                                    <asp:TemplateField HeaderText="RegionName" AccessibleHeaderText="RegionId">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblRegionId" Text='<%#DataBinder.Eval(Container.DataItem,"RegionName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CitiesMarketName" AccessibleHeaderText="CitiesMarketName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCitiesMarketName" Text='<%#DataBinder.Eval(Container.DataItem,"CitiesMarketName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="FirstMonth" AccessibleHeaderText="FirstMonth">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblFirstMonth" Text='<%#DataBinder.Eval(Container.DataItem,"FirstMonth") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="SecondMonth" AccessibleHeaderText="SecondMonth">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblSecondMonth" Text='<%#DataBinder.Eval(Container.DataItem,"SecondMonth") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ThirdMonth" AccessibleHeaderText="ThirdMonth">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblThirdMonth" Text='<%#DataBinder.Eval(Container.DataItem,"ThirdMonth") %>'></asp:Label>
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
