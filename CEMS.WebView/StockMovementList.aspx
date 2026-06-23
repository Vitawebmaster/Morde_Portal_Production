<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="StockMovementList.aspx.cs" Inherits="CEMS.WebView.StockMovementList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <section class="content" style="overflow-x: scroll">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">
                            <div class="col-md-1 pull-left">
                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                    <ProgressTemplate>

                                        <img src="Images/ajax-loader.gif" />

                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                            </div>
                             <span class="tools pull-right">
                                    <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                    <asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new addNew" runat="server" />
                                </span>
                            <%--  <div class="col-md-1 pull-right ">

                                
                         </div>--%>
                            <br />
                        </header>


                        <%-- <div>
                        <table class="table table-bordered table-striped">
                            <tr>
                                <td>
                                    <div class="col-sm-2">
                                        <div class="form-group">--%>
                        <%--<asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-primary pull-left" runat="server" />--%>
                        <%--</div>

                                    </div>
                                </td>
                            </tr>
                        </table>
                    </div>--%>
                        <%--</div>--%>




                        <%-- <div class="box-body table-responsive">--%>
                        <div class="panel-body">
                            <div class="adv-table">

                                <asp:GridView ID="gvStockMovement" runat="server" UseAccessibleHeader="true" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Stock Movement ID" AccessibleHeaderText="Stock Movement ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStockMovementID" Text='<%#DataBinder.Eval(Container.DataItem,"StockMovementID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="To WareHouse ID" AccessibleHeaderText="To WareHouse ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToWHID" Text='<%#DataBinder.Eval(Container.DataItem,"ToWHID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="From WareHouse ID" AccessibleHeaderText="From WareHouse ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromWHID" Text='<%#DataBinder.Eval(Container.DataItem,"FromWHID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product Code" AccessibleHeaderText="Product Code" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--    <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="From Warehouse" HeaderStyle-CssClass="text-center" AccessibleHeaderText="From WareHouse">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromWH" Text='<%#DataBinder.Eval(Container.DataItem,"FromWH") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="To Warehouse" HeaderStyle-CssClass="text-center" AccessibleHeaderText="To WareHouse">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToWH" Text='<%#DataBinder.Eval(Container.DataItem,"ToWH") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Quantity" AccessibleHeaderText="Quantity" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQty" Text='<%#DataBinder.Eval(Container.DataItem,"Qty") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <%--</div>--%>

                                <%--</div>--%>
                            </div>
                            <%--</div>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </section>
                   </ContentTemplate>
             <Triggers>
            <asp:PostBackTrigger ControlID="imgHelp" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvStockMovement").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


    </script>
</asp:Content>
