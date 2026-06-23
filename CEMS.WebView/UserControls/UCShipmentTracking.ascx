<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCShipmentTracking.ascx.cs" Inherits="CEMS.WebView.UserControls.UCShipmentTracking" %>
<style type="text/css">
    .hideGridColumn {
        display: none;
    }
</style>
<asp:Panel ID="P1" runat="server" ScrollBars="Both" Height="200%" Width="100%">
    <div class="box-body table-responsive">
        <table class="display table table-striped" id="dynamic-table-other">
            <thead>
                <tr>
                    <td>
                        <asp:GridView ID="gvSOPacking" DataKeyNames="ID" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                            <Columns>
                                <asp:TemplateField HeaderText="ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="BillItemId" HeaderText="Bill ItemId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                <asp:BoundField DataField="SONumber" HeaderText="So Number" />
                                <asp:BoundField DataField="BillNumber" HeaderText="Bill Number" />
                                <asp:BoundField DataField="ItemID" HeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                <asp:BoundField DataField="BilledQty" HeaderText="Billed Qty" />
                                <asp:BoundField DataField="CustomerID" HeaderText="Customer ID"  HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                <asp:BoundField DataField="FromDate" HeaderText="FromDate" />
                                <asp:BoundField DataField="Todate" HeaderText="To Date"/>
                                <%--<asp:BoundField DataField="materialTypeID" HeaderText="Material Type ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />--%>
                                <%--<asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" Text="Delete" runat="server"  OnClick="lnkDelete_Click" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Deleterow" CausesValidation="false"></asp:LinkButton>
                                    <asp:LinkButton ID="lnkDelete" Text="Delete" runat="server"  OnClick="lnkDelete_Click" ></asp:LinkButton> 
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>

                    </td>

                </tr>
            </thead>
        </table>
    </div>
</asp:Panel>