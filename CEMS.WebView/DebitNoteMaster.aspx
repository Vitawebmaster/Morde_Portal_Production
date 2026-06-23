<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DebitNoteMaster.aspx.cs" EnableEventValidation="false" MasterPageFile="~/CEMS.master" Inherits="CEMS.WebView.DebitNoteMaster" %>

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
            <asp:HiddenField ID="hfUserID" runat="server" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />
            <asp:HiddenField runat="server" ID="hfcustomerID" />
            <!-- Dealer replenisment form start -->
            <%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                <ContentTemplate>--%>
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            <%--Credit Note/Debit Note--%>
                            <label></label>
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" visible="false" value="Add New" id="btnAdd" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>

                        </header>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Transaction For</label><br />
                                            <asp:DropDownList ID="ddlTransactionType" OnSelectedIndexChanged="ddlTransactionType_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control">
                                                <%-- <asp:ListItem Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Credit Note"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Debit Note"></asp:ListItem>--%>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvTransactionType" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlTransactionType" Text="*"></asp:RequiredFieldValidator>
                                            <%--<asp:RequiredFieldValidator ID="rfvTransactionType" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlTransactionType" InitialValue="Select" Text="*"></asp:RequiredFieldValidator>--%>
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
                                    <%-- </div>
                                </div>--%>
                                </div>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Customer Name</label>
                                            <%-- <asp:TextBox ID="txtCustomerName" runat="server" CssClass="form-control" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true"></asp:TextBox>--%>
                                            <asp:TextBox ID="ddlCust_VenName" runat="server" OnTextChanged="ddlCust_VenName_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlCust_VenName" Text="*"></asp:RequiredFieldValidator>
                                            <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="ddlCust_VenName"
                                                UseContextKey="true"
                                                OnClientItemSelected="ClientItemSelected"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>
                                        </div>
                                    </div>
                                    <%--<div class="col-md-4">
                                    <div class="form-group" aria-required="true">--%>
                                    <%-- <label>User</label>--%>
                                    <asp:TextBox ID="txtUser" runat="server" Enabled="false" CssClass="form-control" Visible="false"></asp:TextBox>

                                    <%--</div>
                                </div>--%>



                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Invoice No</label>
                                            <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control"></asp:TextBox>
                                            <%--OnTextChanged="txtInvoiceNo_TextChanged"  --%>
                                            <%-- <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetInvoiceNumber"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtInvoiceNo"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>--%>

                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtInvoiceNo" Text="*"></asp:RequiredFieldValidator>
                                            <%--<asp:DropDownList ID="ddlInvoiceNo" OnSelectedIndexChanged="ddlInvoiceNo_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <%--<label>PO No</label>
                                                    <asp:TextBox ID="txtPONo" runat="server" CssClass="form-control"></asp:TextBox>--%>
                                            <%-- <cc1:AutoCompleteExtender ID="AutoPONumber" runat="server" ServiceMethod="GetPONumber"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtPONo"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>--%>
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtPONo" Text="*"></asp:RequiredFieldValidator>--%>
                                            <%--<asp:DropDownList ID="ddlPoNo" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Amount</label>
                                            :
                                        
                                       <i class="fa fa-rupee"></i><%--<asp:Label runat="server" ID="txtCreditAmt"/>--%>


                                            <asp:TextBox ID="txtCreditAmt" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvCreditAmt" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCreditAmt" Text="*"></asp:RequiredFieldValidator>

                                        </div>

                                    </div>

                                </div>

                                <div class="row">
                                    <div class="col-md-5">
                                        <div class="form-group">
                                            <label>Comments</label>
                                            <asp:TextBox ID="txtComments" Height="50px" CssClass="form-control" runat="server"></asp:TextBox>


                                        </div>
                                    </div>

                                </div>


                                <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                    
                        <div class="panel-body">
                            <div class="adv-table">
                                <asp:GridView runat="server" DataKeyNames="ID" Width="100%" EmptyDataText="There is No Record" class="table table-bordered table-striped" ID="gvDebitNote" AutoGenerateColumns="False" OnRowCommand="gvDebitNote_RowCommand">

                                    <Columns>
                                 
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
                    </section>
                </div>
            </div>
            <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>

            <!-- Dealer replenisment list end -->
        </div>
    </section>

    <script type="text/javascript">
        $(document).ready(function () {
            $("#divDebitData").hide();
            $(".addNew").click(function () {
                $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });
                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divDebitData").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divDebitData").hide();
                }

            });
            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divDebitData").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divDebitData").hide();

            }


        });
        $(function () {


            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDebitNote").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDebitNote').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });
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
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }
    </script>

</asp:Content>
