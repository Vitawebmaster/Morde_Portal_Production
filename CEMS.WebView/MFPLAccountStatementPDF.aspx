<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MFPLAccountStatementPDF.aspx.cs" Inherits="CEMS.WebView.MFPLAccountStatementPDF" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="UTF-8" />
    <title></title>

</head>

<body style="background-color: #f4f4f4; overflow-x: scroll">
    <form id="form1" runat="server">
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
        <asp:Label ID="lblmsg1" runat="server"></asp:Label>
        <div style="margin: 2 2 2 2;">
            <div>
            </div>
            <asp:GridView ID="gvGridView1" EmptyDataText="There Is No Record" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                <PagerStyle CssClass="gvPagerCss" />
                <Columns>


                    <asp:TemplateField HeaderText="Document Date" AccessibleHeaderText="Document Date">
                        <ItemTemplate>
                            <asp:Label ID="lblDocumentDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"DocumentDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Document No" AccessibleHeaderText="Document No">
                        <ItemTemplate>
                            <asp:Label ID="lblDocumentno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DocNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Document Type" AccessibleHeaderText="Document Type">
                        <ItemTemplate>
                            <asp:Label ID="lblDocumenttype" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DocType") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Particulars" AccessibleHeaderText="Particulars">
                        <ItemTemplate>
                            <asp:Label ID="lblParticulars" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Text") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Debit Rs" AccessibleHeaderText="Debit Rs">
                        <ItemTemplate>
                            <asp:Label ID="lblDebitRs" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DebitRs") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Credit Rs" AccessibleHeaderText="Credit Rs">
                        <ItemTemplate>
                            <asp:Label ID="lblCreditRs" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CreditRs") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                  

                </Columns>
            </asp:GridView>

       


        </div>
    </form>
</body>
</html>
