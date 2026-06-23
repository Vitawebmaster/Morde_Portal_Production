<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="SalesOrderView.aspx.cs" Inherits="CEMS.WebView.SalesOrderView" %>
<!DOCTYPE html>
  
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta charset="UTF-8" />
    <title></title>
    <%--<style type="text/css">
        .hideGridColumn {
            display: none;
        }
          </style>--%>
<%--<style>
table {
    border-collapse: collapse;
    width: 100%;
}

th, td {
    text-align: left;
    padding: 8px;
}





th {
    border-top-style: dotted;
    
    border-bottom-style: dotted;

}
</style>--%>
</head>
    
<body style="background-color: #f4f4f4; overflow-x: scroll">
<form id="form1" runat="server">
    <asp:Label ID="lblMsg" runat="server"></asp:Label>
    <asp:Label ID="lblmsg1" runat="server"></asp:Label>
<div   style="margin: 2 2 2 2;">
        <div>
            
           <%--<table width='100%' cellspacing='0' cellpadding='2'>
               <tr> <td align='center' style='background-color: #18B5F0' colspan = '2'> <h3>Bill Document</h3></td></tr>
               
               <tr><td colspan = '2'></td></tr>
                <tr><td><b>Bill No: </b>
               </td><td align = 'right'><b>Bill Date: </b>
                   
                   </td>
                    </tr>
                
                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Dealer Name: </b>

                   </td><td align='right'><b>Bill Amount:</b></td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Address: </b>

                   </td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Bill To: </b>

                   </td><td align='right'><b>Ship To:</b></td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Customer Name: </b>

                   </td><td align='right'><b>Customer Name:</b></td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Address: </b>

                   </td><td align='right'><b>Address:</b></td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr><td><b>Currency: </b> INR

                   </td><td align='right'><b>Payment Terms:</b> 30 days</td></tr>

                <tr><td colspan ='2'></td></tr>
               <tr>

                   <td align='right'><b>Due Date:</b> 25/02/2016</td></tr>
               
            </table>
           --%>        
             
               <%--<tr><td>Bill no</td>
                   <td></td>
                   <td></td>
                   <td>Bill Date</td>
                   <td></td>
               </tr>
               <tr><td>Dealer Name</td>
                   <td></td>
                   <td>Bill Amount</td>
                   <td></td>
               </tr>
               <tr><td>Address</td>
                   <td></td>
               </tr>
               <tr><td>Bill To</td>
                   <td></td>
                   <td></td>
                   <td>Ship To</td>
                   <td></td>
               </tr>
               <tr><td>Customer Name</td>
                   <td></td>
                   <td></td>
                   <td>Customer Name</td>
                   <td></td>
               </tr>
               <tr><td>Address</td>
                   <td></td>
                   <td></td>
                   <td>Address</td>
                   <td></td>
               </tr>
               <tr><td>Currency:</td>
                   <td>INR</td>
                   <td></td>
                   <td>Payment Terms</td>
                   <td></td>
               </tr>
               <tr><td></td>
                   <td></td>
                   <td></td>
                   <td>Due Date</td>
                   <td></td>
               </tr>



                   
               
           </table>      
            --%>
<%--<div>      
            <h2><center><u>Bill Document</u></center></h2>
</div>
<div style="height:220px;">
<table border= '0px' width="100%" cellspacing="7" cellpadding="0">

<tr><td style=" width:20px">Dealer Name<br/> 2/14 Haji Baug Nehru Road<br/> Vakola Santacruz(E) Mumbai 55</td>
<td style=" width:20px"></td>
<td style=" width:20px"></td>
<td style=" width:20px"></td>
<td style=" width:20px">Bill No: 123 <br/> Bill Date: 13/02/2015 <br/> Invoice No:1003</td>

</tr>
<tr><td style=" width:20px">Bill To: Naeem Ansari <br/>A-19 Shelter CHS Near Police Station <br/> Kalina Santacruz(E) Mumbai</td>
<td style=" width:20px"></td>
<td style=" width:20px"></td>
<td style=" width:20px"></td>
<td style=" width:20px">Ship To: Naeem Ansari <br/>A-19 Shelter CHS Near Police Station <br/> Kalina Santacruz(E) Mumbai</td>
</tr>
<tr><td style=" width:20px"><b>Currency: </b> INR </td><td style=" width:20px"></td><td><b>Payment Terms:</b> 30 days</td><td style=" width:20px"> <b>Due Date:</b> 25/02/2016</td><td><b>Bill Amount: 1950</b></td>
<td style=" width:20px"></td>
</tr>
</table>
</div>
<br/>
<div style="height:400px;overflow:auto";>
<table>
<tr>
<th>Item Description</th>
<th>Quantity</th>
<th>Discount</th>
<th>Amount</th>
</tr>
<tr>
<td>Butterscotch</td>
<td>5kg</td>
<td>10</td>
<td>450</td>
</tr>
<tr>
<td>Caramel</td>
<td>10kg</td>
<td>0</td>
<td>550</td>
</tr>
<tr>
<td>Orange</td>
<td>15kg</td>
<td>10</td>
<td>950</td>
</tr>
</table>
</div>
<br/>
<br/>
<hr style="border-top: dotted" />
<table border= "0px" width="100%" cellspacing="7" cellpadding="0">
<tr><td style=" width:25px">Totals Items: 30</td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px">Total Amount: </td>
 <td style=" width:25px"><b></b> 1950</td></tr>
 <tr>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px">Taxes: </td>
<td style=" width:25px"><b></b>20</td>
</tr>
<tr>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px">Bill Amount: </td>
<td style=" width:25px"><b></b>1970</td>
</tr>
<tr>
<td style=" width:25px" colspan='2'>Rs.One Thousand Nine Hundred and Fifty</td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
<td style=" width:25px"></td>
</tr>
</table>--%>

           
            
       </div>
     <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="GridView1" AutoGenerateColumns="false" UseAccessibleHeader="true">
                        <PagerStyle CssClass="gvPagerCss" />
                        <Columns>


                            <asp:TemplateField HeaderText="Bill No" SortExpression="BillId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  AccessibleHeaderText="BillId">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Description" SortExpression="Description" AccessibleHeaderText="Description">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                         
                            <asp:TemplateField HeaderText="Quantity" SortExpression="BilledQty" AccessibleHeaderText="BilledQty">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBilledQty" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Measure" SortExpression="UOMName" AccessibleHeaderText="UOMName">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="TotalDiscountAmt" SortExpression="TotalDiscountAmt" AccessibleHeaderText="TotalDiscountAmt">

                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblTotalDiscountAmt" Text='<%#DataBinder.Eval(Container.DataItem,"TotalDiscountAmt") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>    
                            
                            <asp:TemplateField HeaderText="NetAmount" SortExpression="NetAmount" AccessibleHeaderText="NetAmount">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNetAmount" Text='<%#DataBinder.Eval(Container.DataItem,"NetAmount") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                       
                        </Columns>
                    </asp:GridView>

           <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="gvBillingList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                        <PagerStyle CssClass="gvPagerCss" />
                        <Columns>


                            <asp:TemplateField HeaderText="Bill No" SortExpression="BillId" AccessibleHeaderText="BillId">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sales Order Number" SortExpression="SalesOrderID" AccessibleHeaderText="SalesOrderID">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSalesOrderID" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                         
                            <asp:TemplateField HeaderText="Customer Name" SortExpression="CustomerName" AccessibleHeaderText="CustomerName">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Bill Date" SortExpression="WhenCreated" AccessibleHeaderText="WhenCreated">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblWhenCreated" Text='<%#DataBinder.Eval(Container.DataItem,"WhenCreated") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Bill Amount" SortExpression="TotalAmt" AccessibleHeaderText="TotalAmt">

                                <ItemTemplate>

                                    <asp:Label runat="server" ID="lblTotalAmt" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>                           
                        </Columns>
                    </asp:GridView>

       <%-- <table width='100%' cellspacing='0' cellpadding='2'>
     <tr><td colspan = '2'></td></tr>
                <tr><td> </td>
                    <td align = 'right'><b>Total Amount: </b>
                
                   </td>
                    </tr>

            <tr><td colspan = '2'></td></tr>
                <tr><td> </td>
                    <td align = 'right'><b>Taxes: </b>
                 
                   </td>
                    </tr>

            <tr><td colspan = '2'></td></tr>
                <tr><td>   </td>
                    <td align = 'right'><b>Bill Amount: </b>
         
                   </td>
                    </tr>
            

                    
           </table>--%>
    </div>
</form>
    </body>
</html>