<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreditNoteViewPdf.aspx.cs" Inherits="CEMS.WebView.CreditNoteViewPdf" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:Label ID="lblMsg" runat="server"></asp:Label>
    <asp:Label ID="lblmsg1" runat="server"></asp:Label>
    <div style="margin: 0 0 0 0;">
    <asp:GridView runat="server" Width="100%" EmptyDataText="There is No Record" class="table table-bordered table-striped" ID="gvCreditNote" AutoGenerateColumns="False">

                            <Columns>
                               
                                 
                                <asp:TemplateField HeaderText="CreditNoteID" AccessibleHeaderText="CreditNoteID">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCreditNoteID" Text='<%#DataBinder.Eval(Container.DataItem,"CreditNoteID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                
                                <%--<asp:TemplateField HeaderText="Transaction Type" AccessibleHeaderText="Transaction Type">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTransactionType" Text='<%#DataBinder.Eval(Container.DataItem,"TransactionType") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                   <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                   <asp:TemplateField HeaderText="User" AccessibleHeaderText="User">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblUser" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>


                                <asp:TemplateField HeaderText="Bill No" AccessibleHeaderText="Bill No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBillNo" Text='<%#DataBinder.Eval(Container.DataItem,"BillNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                  

                                   <asp:TemplateField HeaderText="Bill Date" AccessibleHeaderText="Bill Date">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBillDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"BillDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Sales Order No" AccessibleHeaderText="SO No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSONo" Text='<%#DataBinder.Eval(Container.DataItem,"SONo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                   

                                   <asp:TemplateField HeaderText="Amount" AccessibleHeaderText="Amount">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAmount"  Text='<%#DataBinder.Eval(Container.DataItem,"Amount","{0:f2}") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>

                        </asp:GridView>
    </div>
    </form>
</body>
</html>
