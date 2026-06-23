<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerE1PriceList.aspx.cs" Inherits="CEMS.WebView.DealerE1PriceList" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }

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
            width: 600px;
            height: 250px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">
                <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
                <asp:HiddenField ID="hfId" runat="server" />
                <asp:HiddenField ID="hfUserID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />

                <div class="wrapper">
                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <!-- Dealer E1 Margin form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <div class="panel-body">
                                    <div class="row"></div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <header class="panel-heading">

                                                    <span class="tools pull-left">
                                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                                            <ProgressTemplate>

                                                                <img src="Images/ajax-loader.gif" />

                                                            </ProgressTemplate>
                                                        </asp:UpdateProgress>
                                                    </span>
                                                    <span class="tools pull-right">
                                                        <asp:Button class="btn btn-primary" type="button" runat="server" ID="btnAdd" Text="Add New" OnClick="btnAdd_Click" />
                                                        <asp:Button runat="server" class="btn btn-primary" Visible="false" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                                        <asp:Button runat="server" class="btn btn-primary" Visible="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                                    </span>
                                                    <br />
                                                </header>
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowCommand="gvDealerE1Price_RowCommand" runat="server" ID="gvDealerE1Price" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                            <PagerStyle CssClass="gvPagerCss" />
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

                                                                <%--    <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                                <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="Customer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <%--     <asp:TemplateField HeaderText="Item ID" AccessibleHeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>


                                                                <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <%--  <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="E1 Price" AccessibleHeaderText="E1 Price">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblE1Price" Text='<%#DataBinder.Eval(Container.DataItem,"E1Price","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                                <%--   <asp:TemplateField HeaderText="Start date" AccessibleHeaderText="Start date">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStartdate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"StartDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">

                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblEndDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"EndDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                            <ItemTemplate>

                                                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>


                                                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                                    <ItemTemplate>
                                                                        <%--<asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" Text="Edit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server"></asp:LinkButton>--%>
                                                                        <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("CustomerID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="View" />
                                                                        <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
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



                            </div>


                        </div>
                    </div>

                </div>


            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerE1Price').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;

                   
                   
                }
                

            });
        }
    </script>
</asp:Content>
