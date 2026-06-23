<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="createCreditNote.aspx.cs" Inherits="CEMS.WebView.createCreditNote" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

        .container_order {
            width: 100%;
            margin-top: 50px;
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
            <asp:HiddenField ID="hfUserID" runat="server" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />
            <asp:HiddenField runat="server" ID="hfcustomerID" />

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            <%-- Credit Note/Debit Note--%>
                            <label></label>
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" visible="false" value="Add New" id="btnAdd" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>

                        </header>
                        <div class="panel-body">
                            <div role="form" class="forms-title">

                                <div class="row">
                                    <div class="col-md-9">
                                          <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Transaction For</label><br />
                                            <asp:DropDownList ID="ddlTransactionType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlTransactionType_SelectedIndexChanged">
                                                <%--<asp:ListItem Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Credit Note"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Debit Note"></asp:ListItem>--%>
                                            </asp:DropDownList>
                                            <%--<asp:RequiredFieldValidator ID="rfvTransactionType" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlTransactionType" Text="*" ></asp:RequiredFieldValidator>--%>
                                            <asp:RequiredFieldValidator ID="rfvTransactionType" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlTransactionType" InitialValue="Select" Text="*"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="pull-right">
                                            Date:
                                                <asp:Label ID="txtPOCreation" runat="server" OnLoad="txtPOCreation_Load"></asp:Label>
                                        </div>
                                    </div>
                                    <%--<div class="col-md-4">
                                    <div class="form-group">
                                        <label>Date</label>--%>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDate" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtDate" Text="*"></asp:RequiredFieldValidator>
                                    <%-- <cc1:CalendarExtender ID="txtDate1" TargetControlID="txtDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />--%>
                                    <%--</div>
                                </div>--%>
                                </div>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Customer Name</label>
                                            <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtCustomerName_TextChanged"></asp:TextBox>

                                            <%--<asp:DropDownList ID="ddlCust_VenName" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtCustomerName_TextChanged"></asp:DropDownList>--%>

                                          <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustomerName"
                                                UseContextKey="true"
                                                OnClientItemSelected="ClientItemSelected"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>

                                            <asp:RequiredFieldValidator ID="rfvCustomerName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCustomerName" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <%--<div class="col-md-4">
                                    <div class="form-group" aria-required="true">--%>
                                    <%-- <label>User</label>--%>
                                    <asp:TextBox ID="txtUser" runat="server" Enabled="false" CssClass="form-control" Visible="false"></asp:TextBox>

                                    <%--</div>
                                </div>
                            </div>
                            <div class="row">--%>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Bill No</label>
                                            <%--<asp:DropDownList ID="ddlBillNo" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlBillNo_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>--%>
                                            <asp:TextBox ID="txtBillNo" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvBillNo" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtBillNo" Text="*"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                       <div class="col-md-1">
                                            <div class="form-group">
                                                <asp:Button runat="server" class="btn btn-post mtop25 " ID="btnView" OnClick="btnView_Click" Text="View" />
                                            </div>
                                        </div>
                                    <div class="col-md-2 hidden">
                                        <div class="form-group">
                                            <label>SO No</label>
                                            <asp:TextBox ID="txtSoNo" CssClass="form-control" runat="server"></asp:TextBox>


                                        </div>
                                    </div>
                                </div>

                               <%-- <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Amount</label>

                                            <i class="fa fa-rupee"></i>
                                            <asp:TextBox ID="txtCreditAmt" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvCreditAmt" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCreditAmt" Text="*"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>

                                </div>--%>

                                <div class="row">
                                    <div class="col-md-5">
                                        <div class="form-group">
                                            <label>Comments</label>
                                            <asp:TextBox ID="txtComments" Height="50px" CssClass="form-control" runat="server"></asp:TextBox>


                                        </div>
                                    </div>

                                </div>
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
                                    <div class="col-lg-12 col-md-12">
                                        <div class="adv-table">

                                    <asp:GridView ID="gvSOItemsGrid" UseAccessibleHeader="true" runat="server" CssClass="table table-bordered table-striped" OnRowDataBound="gvBillDetails_RowDataBound" AutoGenerateColumns="false">
                                        <Columns>


                                            <asp:TemplateField HeaderText="ItemId" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>' />
                                                
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                         
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Billed Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBilledQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="CrediteNote Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCNQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CNQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="UOM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUOMName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                                                   
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="C N Qty">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtbillQty" AutoPostBack="true" onkeypress="return ValDigit(this);" OnTextChanged="txtbillQty_TextChanged"  runat="server" />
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
                                            </div>
        </div>
        </div>

                                <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnMakeCredit_Click" CssClass="btn btn-primary pull-right" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <%--   <header class="panel-heading">
                        Credit Note/Debit Note List
                            <span class="tools pull-right">
                                <%--<asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" />--%>
                        <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                        <%--<asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" />--%
                            </span>
                    </header>--%>
                        <div class="panel-body">
                            <div class="adv-table">

                                <asp:GridView runat="server" Width="100%" DataKeyNames="CreditNoteID" EmptyDataText="There is No Record" class="table table-bordered table-striped" ID="gvCreaditNote" AutoGenerateColumns="False" UseAccessibleHeader="true" OnRowCommand="gvCreaditNote_RowCommand">

                                    <Columns>


                                        <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkbox" runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="CreditNoteID" Visible="false" AccessibleHeaderText="CreditNoteID">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCreditNoteID" Text='<%#DataBinder.Eval(Container.DataItem,"CreditNoteID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField HeaderText="Credit Memo Number" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Credit Memo Number">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCreditMemoNumber" Text='<%#DataBinder.Eval(Container.DataItem,"CreditNoteNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Transaction Type" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Transaction Type">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTransactionType" Text='<%#DataBinder.Eval(Container.DataItem,"TransactionType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--  <asp:TemplateField HeaderText="User" AccessibleHeaderText="User">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblUser" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bill No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bill No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBillNo" Text='<%#DataBinder.Eval(Container.DataItem,"BillNO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Comments" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Comments">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblComments" Text='<%#DataBinder.Eval(Container.DataItem,"Comments") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="SO No" Visible="false" AccessibleHeaderText="SO No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSoNo" Text='<%#DataBinder.Eval(Container.DataItem,"SoNO") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Amount" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Amount">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAmount" Text='<%#DataBinder.Eval(Container.DataItem,"Amount","{0:n2}") %>'></asp:Label>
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
                    </section>
                </div>
            </div>

        </div>
    </section>
    <script type="text/javascript">
        $("#divCreditData").hide();
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divCreditData").show();
            }
            else {
                $(this).val("Add New");
                $("#divCreditData").hide();
            }

        });


        $("#divCreditData").hide();
        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divCreditData").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divCreditData").hide();

            }
        });

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });
        }


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCreaditNote').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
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
