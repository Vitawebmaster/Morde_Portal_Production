<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ctrlExpeseOther.ascx.cs" Inherits="CEMS.WebView.UserControls.ctrlExpeseOther" %>
<style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
<asp:Panel ID="POther" runat="server" ScrollBars="Both" Height="200%" Width="100%">
    <div class="box-body table-responsive">
        <table class="display table table-striped" id="dynamic-table-other">
            <thead>
                <tr>
                    <td>
                        <asp:GridView ID="gvOther"  DataKeyNames="ID" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblOther" runat="server" Text="<%#Container.DataItemIndex+1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Report_Name" HeaderText="ReportName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                <asp:BoundField DataField="Tour_Name" HeaderText="TourName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                                <asp:BoundField DataField="Tour_Type" HeaderText="TourType" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                                <asp:BoundField DataField="TotalAmount" HeaderText="TotalAmount" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                                <asp:BoundField DataField="Monthly_Entitlement" HeaderText="Monthly Entitlement"/>
                                <asp:BoundField DataField="Monthly_Daily_Limit" HeaderText="Monthly Daily Limit"/>
                                <asp:BoundField DataField="Other_Amount_Spend" HeaderText="Other Amount Spend"/>
                                <asp:BoundField DataField="Vendor" HeaderText="Vendor"/>
                                <asp:BoundField DataField="Receipt" HeaderText="Receipt"/>
                                <asp:BoundField DataField="UploadOtherImage" HeaderText="UploadOtherImage"/>
                                <asp:BoundField DataField="Other_Comment" HeaderText="Other Comment"/>
                                <asp:TemplateField HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" OnClick="lnkDelete_Click" Text="Delete" runat="server"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </thead>
        </table>
    </div>
</asp:Panel>
