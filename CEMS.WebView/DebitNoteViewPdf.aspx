<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DebitNoteViewPdf.aspx.cs" Inherits="CEMS.WebView.DebitNoteViewPdf" %>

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
    <asp:GridView runat="server" Width="100%" EmptyDataText="There is No Record" class="table table-bordered table-striped" ID="gvDebitNote" AutoGenerateColumns="False">

                            <Columns>
                               
                                 
                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTransactionType" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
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
                                <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="Invoice No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiveNO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                  

                                   <asp:TemplateField HeaderText="Invoice Date" AccessibleHeaderText="Date">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Purchase Order No" AccessibleHeaderText="PO No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPoNo" Text='<%#DataBinder.Eval(Container.DataItem,"PoNO") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                   

                                   <asp:TemplateField HeaderText="Amount" AccessibleHeaderText="Amount">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAmount"  Text='<%#DataBinder.Eval(Container.DataItem,"DebitAmount","{0:f2}") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>

                        </asp:GridView>
    </div>
    </form>
</body>
</html>
