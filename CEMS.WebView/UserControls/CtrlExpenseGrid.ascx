<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlExpenseGrid.ascx.cs" Inherits="CEMS.WebView.UserControls.CtrlExpenseGrid" %>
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
                    <asp:GridView ID="gvTempAddExpenseGrid" DataKeyNames="ID" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                        <Columns>
                            <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblFoodId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%--<asp:boundfield datafield="id" headertext="id" />--%>
                            <asp:BoundField DataField="Report_Name" HeaderText="ReportName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="UserId" HeaderText="UserId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Emp_Name" HeaderText="EmpName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Report_Date" HeaderText="ReportDate" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Location" HeaderText="Location" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Designation" HeaderText="Designation" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Status" HeaderText="Status" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                            <asp:BoundField DataField="Tour_Name" HeaderText="TourName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                            <asp:BoundField DataField="Tour_Type" HeaderText="TourType" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                            <asp:BoundField DataField="Transport_Type" HeaderText="TransportType" />
                            <asp:BoundField DataField="Mode_Of_Transport" HeaderText="ModeOfTransport" />
                            <asp:BoundField DataField="Transport_DailyLimit" HeaderText="TransportDailyLimit" />
                            <%--<asp:BoundField DataField="Lodging_Type" HeaderText="LodgingType" />
                            <asp:BoundField DataField="Lodging_DailyLimit" HeaderText="LodgingDailyLimit" />
                            <asp:BoundField DataField="FoodLimit" HeaderText="FoodDailyLimit" />--%>
                            <asp:BoundField DataField="Amount_Spend" HeaderText="AmountSpend" />
                            <asp:BoundField DataField="Vendor_Name" HeaderText="VendorName" />
                            <asp:BoundField DataField="Attach_Reciept" HeaderText="AttachReciept" />
                           
                            <%--<asp:BoundField DataField="CityType" HeaderText="CityType" />
                            <asp:BoundField DataField="MonthlyEntitlement" HeaderText="MonthlyEntitlement" />
                            <asp:BoundField DataField="MonthlyDailyLimit" HeaderText="MonthlyDailyLimit" />--%>
                            <asp:BoundField DataField="TotalAmount" HeaderText="TotalAmount" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  />
                            <asp:BoundField DataField="UploadImage" HeaderText="UploadImage" />
                            <asp:BoundField DataField="Comment" HeaderText="Comment" />

                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <%--<asp:LinkButton ID="lnkDelete" Text="Delete" runat="server"  OnClick="lnkDelete_Click" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"ID") %>' CommandName="Deleterow" CausesValidation="false"></asp:LinkButton>--%>

                                    <asp:LinkButton ID="lnkDelete" Text="Delete" runat="server"  OnClick="lnkDelete_Click" ></asp:LinkButton>
 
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