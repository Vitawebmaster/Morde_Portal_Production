<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="StockDispositionRequestList.aspx.cs" Inherits="CEMS.WebView.StockDispositionRequestList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upnorange">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">

                            <header class="panel-heading">
                                <div class="col-md-1 pull-left">
                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnorange" DisplayAfter="0">
                                        <ProgressTemplate>

                                            <img src="Images/ajax-loader.gif" />

                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </div>

                                <span class="col-md-0 pull-right">
                                <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                </span>
                                
                                <span class="col-md-0 pull-right">
                                    <asp:Button ID="btnAdd" runat="server" Text="Add New" CssClass="btn btn-primary addNew" OnClick="btnAdd_Click" />
                                </span>
                                
                                <br />

                            </header>
                            <div class="panel-body">
                                <div class="adv-table">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                    </div>

                                    <asp:GridView ID="gvStockDesposeList" UseAccessibleHeader="true" PageSize="5" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowDataBound="gvStockDesposeList_RowDataBound" OnRowCommand="gvStockDesposeList_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document ID" AccessibleHeaderText="Document ID" HeaderStyle-CssClass="text-center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStockSDisposeID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDisposeID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Stock Disposition No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Stock Disposition No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStockSDisposeNO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDispositionNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Warehouse Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="WH Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWareHouseName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="text-center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Stock (Kg)" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Stock (Kg)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCurrentStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"currentStock") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Stock UOM" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Stock UOM" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStockUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockUOM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dispose Qty (Kg)" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Dispose Qty (Kg)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDisposeQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"QtyDispose") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dispose UOM" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Dispose UOM" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDisposeUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DisposeUOM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reason" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Reason">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReasonCode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Request Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Request Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comment" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Comment">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblComment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ApproveComment") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="View" AccessibleHeaderText="View" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>

                                    <%-- </div>--%>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="imgHelp" />
        </Triggers>
    </asp:UpdatePanel>
    <script>
        $(document).ready(function () {

            $(function () {
                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvStockDesposeList").dataTable();
                $('#example2').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            })
        })
    </script>

</asp:Content>
