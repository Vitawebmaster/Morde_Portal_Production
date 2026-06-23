<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="GoodsReceiptReversal" CodeBehind="GoodsReceiptReversal.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

        .auto-style4 {
            width: 432px;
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

         .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
       <asp:ScriptManager runat="server"></asp:ScriptManager>
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
    <section class="content" style="overflow-x: scroll">
        <%--<div class="box">--%>
 
        <%--<div class="box-primary">--%>

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <%--<div class="box box-primary">--%>
        <%--<div class="box-header">
                        <h3>Goods Reciept Reversal</h3>
                    </div>--%>
        <div class="wrapper">
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <%-- <header class="panel-heading">
                         Goods Reciept Reversal
                        </header>--%>

                        <%--<div class="box-body">--%>
                        <%--<table class="table table-bordered table-striped">--%>
                        <%--<tr>
                                <td class="auto-style4">--%>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Reference No.</label>
                                            <asp:DropDownList runat="server" ID="ddlReversal" class="form-control" ValidationGroup="btnSearch" onkeydown="return (event.keyCode!=13);">
                                                <asp:ListItem Value="InvoiceNo" Text="Invoice No" />
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ID="rfvReversal" ValidationGroup="btnSearch" ControlToValidate="ddlReversal" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <%--</td>
                                <td class="auto-style4">--%>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Reference Primary Invoice No.</label>
                                            <asp:TextBox runat="server" ID="txtReversalBy" onkeydown="return (event.keyCode!=13);" class="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvSearchterm" ValidationGroup="btnSearch" ControlToValidate="txtReversalBy" Text="*" runat="server"></asp:RequiredFieldValidator>
                                            <%--</td>
                                <td>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <br />
                                        <asp:Button ID="btnSearch" Text="Search" onkeydown="return (event.keyCode!=13);" OnClick="btnSearch_Click" runat="server" CssClass="btn btn-primary" />
                                    </div>
                                      <div class="col-md-1">
                                          <br />
                                           <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upRM" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                          </div>
                                </div>
                            </div>
                        </div>
                        <%--</td>
                            </tr>--%>

                        <%--</table>--%>


                        <%--</div>--%>
                        <%--<table>--%>
                        <%--<div class="table table-responsive">--%>
                        <div class="panel-body">
                            <div class="adv-table">
                                <asp:GridView ID="gvReceiptReversal" EmptyDataText="There Is No Record" CssClass="table table-bordered table-striped" UseAccessibleHeader="true" OnRowDataBound="gvReceiptReversal_RowDataBound" AutoGenerateColumns="false" runat="server" onkeydown="return (event.keyCode!=13);">

                                    <Columns>
                                        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox runat="server" ID="chboxGrid" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="POReceiptID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPOReceiptID" Text='<%#DataBinder.Eval(Container.DataItem,"POReceiptID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Warehouse ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblwarehouseID" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UOMID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUOMID" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="InVoice No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Invoice Date" AccessibleHeaderText="Invoice Date" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Good Receipt Date" AccessibleHeaderText="Good Reversal Date" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGResvDate" Text='<%#DataBinder.Eval(Container.DataItem,"POReceiptDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PO Number" AccessibleHeaderText="PO No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="UOM" AccessibleHeaderText="UOM">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Warehouse Name" AccessibleHeaderText="InVoice No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblWarehouseName" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Stock Qty" AccessibleHeaderText="Stock Qty">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStockQty" Text='<%#DataBinder.Eval(Container.DataItem,"Stock") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Received Qty" AccessibleHeaderText="Received Qty">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblReceivedQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Return Qty" AccessibleHeaderText="Return Qty">
                                            <ItemTemplate>
                                                <asp:TextBox runat="server" ID="txtReverseQty" CssClass="TextBox"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                </asp:GridView>


                                <asp:Button ID="btnReverse" Text="Submit" OnClick="btnReverse_Click" runat="server" CssClass="btn btn-primary pull-right" />
                            </div>
                        </div>
                        <%--</div>--%>
                        <%--</table>--%>
                        <%--</div>--%>


                        <%--</div>--%>

                        <%--</div>--%>


                        <%--  <div class="col-lg-2">
        </div>--%>
                    </div>
                </div>
            </div>
        </div>
    </section>
                  </ContentTemplate>
    </asp:UpdatePanel>
    <script>
        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
        });
    </script>
</asp:Content>

