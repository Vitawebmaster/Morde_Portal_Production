<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="SalesOrderBilling" CodeBehind="SalesOrderBilling.aspx.cs" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .hideGridColumn {
            display: none;
        }

        #div1 {
            font-size: 35px;
            color: black;
        }

        #div2 {
            font-size: 35px;
            color: black;
        }

        #div3 {
            font-size: 35px;
            color: black;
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>

    <div class="wrapper" style="overflow-x: scroll">
        <div class="col-md-0 pull-right">
            <asp:ImageButton runat="server" ID="imgHelp" Height="30px" CausesValidation="false" Width="30px" ToolTip="Help" OnClick="imgHelp_Click" ImageUrl="~/Images/symbol_help.png" />
        </div>
        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div role="form" class="forms-title">


                                <div class="panel-body">


                                    <div class="row">
                                        <div class="col-md-3 pull-left">
                                            <div class="form-group">


                                                <label>Sales Order Number</label>
                                                <asp:TextBox ID="txtSearchSalesOrderNo" Height="40px" CssClass="form-control" onkeypress="return onlyNumbers(this);" PlaceHolder="Sales Order Number" runat="server" />

                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <asp:Button runat="server" class="btn btn-post mtop25 " ID="btnsearch" Text="View" OnClick="btnCreateLead_Click" />
                                            </div>
                                        </div>
                                        <div class="col-md-3 pull-left">
                                            <div class="form-group ">
                                                <br />
                                                <asp:CheckBox Text="Cash Sale" ID="chkCashSale" Checked="false" Visible="false" runat="server" />

                                            </div>
                                        </div>
                                        <div class="col-md-3 pull-right">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox runat="server" ID="txtBillDate" AutoPostBack="true" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <label>&nbsp;</label>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-md-3">
                                            <label id="lblbill" runat="server" visible="false">Bill To :</label>
                                            <div class="form-group">

                                                <h4>
                                                    <asp:Label ID="lblCustName" runat="server" /></h4>
                                                <h4>
                                                    <asp:Label ID="lblCustAddress1" runat="server" /></h4>
                                                <h4>
                                                    <asp:Label ID="lblCustAddress2" runat="server" /></h4>
                                                <h4>
                                                    <asp:Label ID="lblCustAddress3" runat="server" /></h4>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <label id="lblShipTo" runat="server" visible="false">Ship To :</label>
                                            <asp:Label ID="lblDealerName" runat="server" />
                                            <h4>
                                                <asp:Label ID="lblDealerAddress" runat="server" /></h4>
                                            <h4>
                                                <asp:Label ID="lblDealerCity" runat="server" /></h4>
                                            <h4>
                                                <asp:Label ID="lblDealerPin" runat="server" /></h4>
                                            <h4>
                                                <asp:Label ID="lblDealerState" runat="server" /></h4>
                                            <h4>
                                                <asp:Label ID="lblDealerCounty" runat="server" /></h4>
                                        </div>
                                        <div class="col-md-3 pull-right">
                                            <div class="form-group">

                                                <label>Invoice Amount</label>
                                                :
                                      <%--  </div>--%>
                                                <div class="form-group pull-right">


                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="txtTotalPrice" /></strong>


                                                </div>
                                            </div>
                                            <div class="form-group">

                                                <label>Total Net Amount</label>
                                                :
                                     
                                       
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="txtTotNetAmt" OnTextChanged="txtTotNetAmt_TextChanged" AutoPostBack="true" /></strong>


                                                </div>
                                            </div>

                                             <div class="form-group">

                                                <label>CGST</label>
                                                :
                                     
                                       
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="lblTotalCGST"  /></strong>


                                                </div>
                                            </div>
                                             <div class="form-group">

                                                <label>SGST</label>
                                                :
                                     
                                       
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="lblTotalSGST"  /></strong>


                                                </div>
                                            </div>
                                             <div class="form-group">

                                                <label>IGST</label>
                                                :
                                     
                                       
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="lblTotalIGST"  /></strong>


                                                </div>
                                            </div>
                                            <div class="form-group">
                                                <label>Tax Amount</label>
                                                :  <%--</div>--%>
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee"></i>
                                                        <asp:Label runat="server" ID="txtTaxAmt" /></strong>
                                                </div>
                                            </div>
                                        </div>


                                    </div>
                                    <div class="row">

                                        <div class="col-md-9">
                                            &nbsp;
                                        </div>
                                        <div class="col-md-1 ">
                                            <div class="form-group">
                                                <label>Disc(INR)</label>
                                                <%-- <asp:TextBox CssClass="form-control" ID="txtRoundOff" runat="server" />--%>
                                            </div>

                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">

                                                <asp:TextBox CssClass="form-control" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" AutoPostBack="true" OnTextChanged="txtRoundOff_TextChanged" onkeypress="return ValDigit(this);" ID="txtRoundOff" runat="server" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">



                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Ship From</label>:
                                        <asp:DropDownList runat="server" CssClass="form-control pull-left" ID="ddlWarehouse"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ErrorMessage="Please Select Warehouse" InitialValue="0" ValidationGroup="vgSubmit" ControlToValidate="ddlWarehouse" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Payment Term</label>
                                                <%--<asp:DropDownList runat="server" AutoPostBack="true" CssClass="form-control " OnSelectedIndexChanged="ddlPaymentTerms_SelectedIndexChanged" ID="ddlPaymentTerms"></asp:DropDownList>--%>
                                                <asp:TextBox ID="txtPaymentTerm" runat="server" OnTextChanged="txtPaymentTerm_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Due Date</label>:
                                        <asp:TextBox runat="server" Enabled="false" CssClass="form-control" ID="txtDueDate"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Sale Type</label>

                                                <asp:DropDownList ID="ddlSOType" Enabled="false" CssClass="form-control" runat="server">
                                                    <asp:ListItem Text="Select" Value="0" />
                                                    <asp:ListItem Text="VAT Sale" Value="1" />
                                                    <asp:ListItem Text="CST Sale" Value="2" />
                                                    <asp:ListItem Text="E1 Sale" Value="3" />
                                                    <asp:ListItem Text="Excise" Value="4" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                       <%-- <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Tax Type</label>
                                                <asp:DropDownList runat="server" Enabled="false" CssClass="form-control" ID="ddltaxType">
                                                    <asp:ListItem Text="Select" Value="0" />
                                                    <asp:ListItem Text="VAT" Value="1" />
                                                    <asp:ListItem Text="CST" Value="2" />
                                                    <asp:ListItem Text="No VAT" Value="3" />
                                                </asp:DropDownList>

                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Tax (%)</label>:
                                        <asp:TextBox ID="txtTaxValue" Enabled="false" CssClass="form-control" runat="server" />
                                            </div>
                                        </div>--%>


                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-4 hidden">
                                        <div class="form-group">
                                            <label>Free Of Charge</label>
                                            <asp:DropDownList runat="server" CssClass="form-control " ID="ddlFreeOfCharge"></asp:DropDownList>
                                        </div>
                                    </div>


                                </div>



                                <asp:TextBox Class="form-control" Rows="3" ID="txtCustName" runat="server" Visible="false" />

                                <asp:TextBox CssClass="form-control" ID="txtSONo" Visible="false" runat="server" />

                                <div class="row">
                                    <div class="col-sm-4 pull-right text-right">
                                        <asp:Button Text="Calculate" Visible="false" ID="btnCalcPrice" CssClass="btn btn-primary" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Sales Order Details
                                <span class="tools pull-right">
                                    <div class="col-md-1 ">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                </span>
                                <%--  <span class="tools pull-right">
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                        </span>--%>
                            </header>
                            <div class="row">
                            <div class="panel-body">
                                <div class="adv-table">

                                    <asp:GridView ID="gvSOItemsGrid" UseAccessibleHeader="true" runat="server" CssClass="table table-bordered table-striped" OnRowDataBound="gvBillDetails_RowDataBound" AutoGenerateColumns="false">
                                        <Columns>


                                            <asp:TemplateField HeaderText="ItemId" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>' />
                                                    <asp:Label ID="lblSOItemId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SOItemId") %>' />
                                                    <asp:Label ID="lblMFPLDiscId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"MFPLDiscID") %>' />
                                                    <asp:Label ID="lblSalesOrderItemStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderItemStatus") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ItemCode" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SO Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSOQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SOQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="UOM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUOMName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                    <asp:Label ID="lblUOMId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMId") %>' CssClass="hideGridColumn" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Billed Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBilledQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Bill Qty">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtbillQty" AutoPostBack="true" onkeypress="return ValDigit(this);" OnTextChanged="txtbillQty_TextChanged" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MFPL Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMFPLDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"MFPLDiscAmt")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dealers Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealersDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"DealerDiscAmt")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"DiscountAmount")).ToString("#,##0.##") %>' /><%--DiscountAmount--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Price/Unit" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetAmountPerUnit" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetAmountPerUnit")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Price" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetPrice" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetPrice")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Net Amount" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NetAmount") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--dkawhdh--%>
                                                <asp:TemplateField HeaderText="CGST(%)" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCGST" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CGST") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SGST(%)" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSGST" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SGST") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                <asp:TemplateField HeaderText="IGST(%)" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIGST" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"IGST") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                <asp:TemplateField HeaderText="CGST Value" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCGSTValue" runat="server"  />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SGST Value" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSGSTValue" runat="server"  />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                <asp:TemplateField HeaderText="IGST Value" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIGSTValue" runat="server"  />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="gvSobillingView" UseAccessibleHeader="true" runat="server" CssClass="table table-bordered table-striped" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SO Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSOQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SOQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="UOM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUOMName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Billed Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBilledQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MFPL Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMFPLDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"MFPLDiscAmt")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Dealers Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealersDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"DealerDiscAmt")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Disc Amt" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalDiscAmt" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"DiscountAmount")).ToString("#,##0.##") %>' /><%--DiscountAmount--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Price/Unit" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetAmountPerUnit" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetAmountPerUnit")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Price" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetPrice" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetPrice")).ToString("#,##0.##") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                        </Columns>
                                    </asp:GridView>

                                </div>
                                <div class="row">
                                    <div class="col-md-12 ">
                                        <br />
                                        <span class="title-tools pull-left">
                                            <%--<asp:Button runat="server" ID="btnPDF" Text="PDF" OnClick="btnPDF_Click"  CssClass="btn btn-primary" />--%>
                                        </span>
                                        <span class="title-tools pull-right">
                                            <asp:Button runat="server" ID="btnBack" Text="Back" OnClick="btnBack_Click" Visible="false" CssClass="btn btn-primary" />
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                        </span>
                                    </div>
                                </div>

                            </div>
                            </div>
                        </section>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </div>



    <script>

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtBillDate").datepick({
                dateFormat: 'dd M yyyy',

                onSelect: function (date) {
                    var dueDate = new Date(date);
                    var paymentTerm = $("#ctl00_ContentPlaceHolder1_txtPaymentTerm").val().trim();

                    if (paymentTerm == "") {
                        paymentTerm = 0;
                    }
                    paymentTerm = parseInt(paymentTerm);
                    dueDate.setDate(dueDate.getDate() + paymentTerm);
                    var result = dueDate.format('dd MMM yyyy');

                    $("#ctl00_ContentPlaceHolder1_txtDueDate").val(result);
                }
            });
        }
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }

        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }

    </script>
</asp:Content>

