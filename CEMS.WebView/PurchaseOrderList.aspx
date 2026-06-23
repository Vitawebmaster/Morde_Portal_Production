<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="PurchaseOrderList.aspx.cs" Inherits="CEMS.WebView.PurchaseOrderList" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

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
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:UpdatePanel ID="upPOL" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <%--    <div class="panel-body ">--%>
                                <div class="panel-body">


                                    <div class="row hidden">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Filter By</label>
                                                <asp:DropDownList runat="server" ID="ddlSearchBy" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchBy_SelectedIndexChanged">
                                                    <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                                    <asp:ListItem Text="Date" Value="Date"></asp:ListItem>
                                                    <asp:ListItem Text="Purchase Order No." Value="PONO"></asp:ListItem>
                                                    <%--  <asp:ListItem Text="Invoice No" Value="InvoiceNo"></asp:ListItem>--%>
                                                    <asp:ListItem Text="Status" Value="Status"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                       <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Value Rs : </label>

                                                    <asp:Label ID="lblTotalValue" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>
                             <%--       </div>
                                    <div class="row">--%>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Quantity in Kg: </label>

                                                    <asp:Label ID="lblTotalQuantity" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Purchase Order No:</label>
                                                <asp:TextBox ID="txtPoNo" class="form-control" runat="server"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Status:</label>
                                                <asp:DropDownList ID="ddlPOStatus1" CssClass="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>
                                        

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>From Date:</label>
                                                <asp:TextBox ID="txtFromDate" runat="server" Class="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>To Date:</label>
                                                <asp:TextBox ID="txtToDate" runat="server" Class="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <%--   <div class="col-md-1">
                                                     <div class="form-group">
                                                         &nbsp;
                                                         </div>
                                                  </div>--%>
                                        <div class="col-md-1">
                                            <br />
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit"
                                                Text="Search" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                        </div>
                                        <div class="col-md-1">
                                            <br />
                                            <asp:Button runat="server" ID="Button1" ValidationGroup="vgSubmit" Text=" Create"
                                                OnClick="Button1_Click" Visible="True" CssClass="btn btn-primary" />
                                        </div>

                                        <div class="col-md-1">
                                            <br />
                                            <asp:Button runat="server" ID="btnclear"  Text=" Clear"
                                                OnClick="btnclear_Click" Visible="True" CssClass="btn btn-primary" />
                                        </div>


                                         <div class="col-md-1">
                                             <br />
                                              <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upPOL" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                             </div>
                                    </div>


                                    <div class="row" style="position: relative;">






                                        <asp:Button runat="server" ID="Button2" ValidationGroup="vgSubmit"
                                            Text="Invoice List" OnClick="Button2_Click" Visible="false" CssClass="btn btn-primary form-control" />


                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    List
                                </header>
                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowDataBound="gvPOList_RowDataBound" HeaderStyle-CssClass="text-center" EmptyDataText="No Record Found" OnRowCommand="gvPOList_RowCommand" runat="server" ID="gvPOList" AutoGenerateColumns="false" UseAccessibleHeader="true" AllowSorting="true" OnSorting="gvPOList_Sorting">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>


                                                <asp:TemplateField HeaderText="PO ID" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="POID" AccessibleHeaderText="PO ID" Visible="false">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOID" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PO Number" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PONumber" SortExpression="PONumber">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="PO Date" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" AccessibleHeaderText="POCuurentDate" SortExpression="POCuurentDate">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOCuurentDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"POCuurentDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Status" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" AccessibleHeaderText="POStatus" SortExpression="POStatus" >

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOStatus" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total Price" HeaderStyle-ForeColor="Gray" AccessibleHeaderText="TotalPrice" ItemStyle-CssClass="text-right" SortExpression="TotalPrice" HeaderStyle-CssClass="text-center">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblTotalPrice" Text='<%#Convert.ToDecimal( DataBinder.Eval(Container.DataItem,"TotalPrice")).ToString("#,##0.##")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Quantity" HeaderStyle-ForeColor="Gray" AccessibleHeaderText="Quantity" ItemStyle-CssClass="text-right" SortExpression="TotalPrice" HeaderStyle-CssClass="text-center">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblQuantity" Text='<%#Convert.ToDecimal( DataBinder.Eval(Container.DataItem,"TotalPrice")).ToString("#,##0.##")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit" HeaderStyle-CssClass="text-center">

                                                    <ItemTemplate>

                                                        <asp:LinkButton ID="imbtngvprospectus" Text="Change" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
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
                            </section>
                        </div>
                    </div>





                </div>





            </ContentTemplate>
        </asp:UpdatePanel>

    </section>
    <script>


       function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        }
    </script>
</asp:Content>
