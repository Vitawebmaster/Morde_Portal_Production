<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" MasterPageFile="~/CEMS.master" Inherits="SampleChat._Default" %>

<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
	<link href="/styles/chat.css" rel="stylesheet" type="text/css" />
</head>
<body>
	<h1>Sample chat client</h1>
	<p>In order to test the chat client you will need multiple browsers (IE, FF, Chrome) in order to simulate multiple sessions.</p>
	<p>For each browser session, click on a different user to login.</p>
	<h2>Login as</h2>
<%--	<ul>
		<li><a href="ChatTest.aspx?u=1&amp;n=User 1">User 1</a></li>
		<li><a href="ChatTest.aspx?u=2&amp;n=User 2">User 2</a></li>
		<li><a href="ChatTest.aspx?u=3&amp;n=User 3">User 3</a></li>
		<li><a href="ChatTest.aspx?u=4&amp;n=User 4">User 4</a></li>
	</ul>

    <asp:l
</body>
</html>--%>




<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
        }

        .hideGridColumn {
            display: none;
        }

        #div1 {
            /*background-color: lightblue;*/
            /*height:100px;*/
            font-size: 50px;
            color: orange;
            /*border: 1px solid #AF9D72;*/
        }

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 500px;
            height: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                </header>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                       

                    </section>
                </div>

            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">

                        <%--      <div class="panel-body">
                            <div class="adv-table">
                                <asp:GridView runat="server" Width="100%" 
                                    EmptyDataText="There is No Record" class="table table " ID="gvOnlineusers"
                                     AutoGenerateColumns="true" >

                                    <Columns>
                                     




<%--
                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Debit Memo Number" AccessibleHeaderText="Debit Memo Number" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDebitMemoNumber" Text='<%#DataBinder.Eval(Container.DataItem,"DebiteNoteNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Transaction For" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Transaction For">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTransactionType" Text='<%#DataBinder.Eval(Container.DataItem,"TransactionType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="User" Visible="false" HeaderStyle-CssClass="text-center" AccessibleHeaderText="User">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUser" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Date" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Visible="false" ID="lblDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiveNO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Comments" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Comments">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblComments" Text='<%#DataBinder.Eval(Container.DataItem,"Comments") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PO No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO No" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPoNo" Text='<%#DataBinder.Eval(Container.DataItem,"PoNO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Amount">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAmount" Text='<%#DataBinder.Eval(Container.DataItem,"DebitAmount","{0:n2}" ) %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Generate PDF" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkGeneratePDF" OnClick="lnkGenenratePDF_Click" Text="Pdf" runat="server"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="View" AccessibleHeaderText="View" HeaderStyle-CssClass="text-center">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                </asp:GridView>

                            </div>
                        </div>
                    </section>--%>
                         <div class="col-md-3">
                            <div class="form-group">
                                <label>My Status</label>
                                <asp:DropDownList ID="DDlstatus" runat="server" OnSelectedIndexChanged="DDlstatus_SelectedIndexChanged" AutoPostBack="true" class="form-control" ></asp:DropDownList>
                            </div>
                        </div>
                      <br />
                         <br />
                        <section id="unseen">

                            <asp:Repeater runat="server" ID="childRepeater" OnItemCommand="childRepeater_ItemCommand">
                                <HeaderTemplate>
                                    <table class="table">
                                        <thead>
                                            <tr>
                                                <th class="text-center">Online</th>
                                            </tr>
                                        </thead>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tbody>
                                        <tr>

                                            <td>
                                                <asp:Label Visible="false" ID="lblid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Userid") %>' />
                                                <%--     <asp:HyperLink ID="hyperlink1" Font-Size="Larger" Font-Bold="true" runat="server" NavigateUrl='<%#"~/"+ DataBinder.Eval (Container.DataItem, "PageUrl")%>' Text='<%# DataBinder.Eval(Container.DataItem, "Title")%>'>
                                                        </asp:HyperLink>--%>
                                            </td>

                                            <td>
                                                <%-- <asp:Label Visible="true" ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' />--%>
                                                <asp:LinkButton ID="hyperlink1" OnClick="hyperlink1_Click" runat="server" CommandArgument='<%# Eval("Userid") %>' Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'>
                                                </asp:LinkButton>
                                            </td>

                                            <td>
                                                <asp:Label Visible="true" ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"status") %>' />
                                                <%--     <asp:HyperLink ID="hyperlink1" Font-Size="Larger" Font-Bold="true" runat="server" NavigateUrl='<%#"~/"+ DataBinder.Eval (Container.DataItem, "PageUrl")%>' Text='<%# DataBinder.Eval(Container.DataItem, "Title")%>'>
                                                        </asp:HyperLink>--%>
                                            </td>
                                        </tr>
                                    </tbody>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>

                                </FooterTemplate>
                            </asp:Repeater>

                        </section>
                    </section>
                </div>
            </div>

        </div>
    </section>

    <script type="text/javascript">

    </script>

</asp:Content>

