<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ctrlExpenseFood.ascx.cs" Inherits="CEMS.WebView.UserControls.ctrlExpenseFood" %>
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
                <asp:GridView ID="gvFood" runat="server" DataKeyNames="ID" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblFoodId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="Report_Name" HeaderText="ReportName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                        <asp:BoundField DataField="Tour_Name" HeaderText="TourName"  HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                        <asp:BoundField DataField="Tour_Type" HeaderText="TourType"   HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                       <asp:BoundField DataField="TotalAmount" HeaderText="TotalAmount"  HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                        <asp:BoundField DataField="FoodDailyLimit" HeaderText="Food Daily Limit" />
                        <asp:BoundField DataField="AmountSpend" HeaderText="Food AmountSpend" />
                        <asp:BoundField DataField="FoodVender" HeaderText="Food Vendor" />
                        <asp:BoundField DataField="FoodReceipt" HeaderText="Food Reciept" />
                        <asp:BoundField DataField="UploadFoodImage" HeaderText="UploadFoodImage" />
                        <asp:BoundField DataField="FoodComment" HeaderText="Food Comment" />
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
</div></asp:Panel>