<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PhysicalInventoryPdf.aspx.cs" Inherits="CEMS.WebView.PhysicalInventoryPdf" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <asp:Label ID="lblMsg" runat="server"></asp:Label>
    <asp:Label ID="lblmsg1" runat="server"></asp:Label>
    <div  style="margin: 0 0 0 0;">
     <asp:GridView ID="gvPIDetails" runat="server" EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" Font-Size="Larger" PageSize="5" ><%--OnRowDataBound="gvPIDetails_RowDataBound"--%>
                                    <Columns>

                                       <%-- <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PIID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPIID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="PINO" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPINO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PINO") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                       <%-- <asp:TemplateField HeaderText="PIID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPIID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ForPrintingonInvoice") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="UOM">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                       <%-- <asp:TemplateField HeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Warehoues Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWhid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Stock" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStock" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Physical Qty">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtCountQty" runat="server" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
    </div>
    </form>
</body>
</html>
