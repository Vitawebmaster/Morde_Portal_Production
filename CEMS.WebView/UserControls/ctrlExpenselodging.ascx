<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ctrlExpenselodging.ascx.cs" Inherits="CEMS.WebView.UserControls.ctrlExpenselodging" %>
<style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
<table class="display table table-striped" id="dynamic-table-other">
    <thead>
        <tr>
            <td>
                <asp:GridView ID="gvLodging" runat="server" DataKeyNames="ID" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                    <Columns>
                         <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblIdLodging" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Report_Name" HeaderText="Report Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                        <asp:BoundField DataField="Tour_Name" HeaderText="Tour Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                        <asp:BoundField DataField="Tour_Type" HeaderText="Tour Type" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                        <asp:BoundField DataField="Lodging_Type" HeaderText="Lodging Type" />
                        <asp:BoundField DataField="City_Type" HeaderText="City Type" />
                        <asp:BoundField DataField="Lodging_Daily_Limit" HeaderText="Lodging Daily Limit" />
                        <asp:BoundField DataField="Amount_Spend" HeaderText="Amount Spend" />
                        <asp:BoundField DataField="Vendor" HeaderText="Vendor" />
                        <asp:BoundField DataField="Receipt" HeaderText="Receipt" />
                        <asp:BoundField DataField="UploadLodgingImage" HeaderText="UploadLodgingImage" />
                        <asp:BoundField DataField="LodgingComment" HeaderText="Comment" />



                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDelete" Text="Delete" OnClick="lnkDelete_Click" runat="server"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

            </td>

        </tr>
    </thead>
</table>
