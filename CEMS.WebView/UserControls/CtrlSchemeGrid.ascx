<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlSchemeGrid.ascx.cs" Inherits="CEMS.WebView.UserControls.CtrlSchemeGrid" %>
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
                    <asp:GridView ID="SchemeTempGrid" DataKeyNames="ID" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" BorderColor="#0073bf" RowStyle-Width="100px">
                        <Columns>
                            <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSchemeId" runat="server" Text="<%# Container.DataItemIndex+1 %>">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <%--<asp:boundfield datafield="id" headertext="id" />--%>
                             <asp:BoundField DataField="AssignToID" Visible="false" HeaderText="Assign To ID"  />
                            <asp:BoundField DataField="AssignTo" HeaderText="Assign To Name"  />
                            <asp:BoundField DataField="DealerID"  Visible="false"  HeaderText="Dealer ID"  />
                             <asp:BoundField DataField="DealerName" HeaderText="Dealer Name"  />
                            
                        </Columns>
                    </asp:GridView>

                </td>

            </tr>
        </thead>
    </table>
</div>
    </asp:Panel>