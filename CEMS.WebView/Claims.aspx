<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Claims.aspx.cs" Inherits="CEMS.WebView.Claims" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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

        <asp:HiddenField ID="hfClaimsId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        		   <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <!--body wrapper start-->
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="wrapper">


                    <div class="row">
                        <div align="center">
                            <header class="panel-heading">
                                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                            </header>
                        </div>
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Claims
                            <span class="title-tools pull-right">
                                <%--  <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>


                                <asp:Button ID="btnBACK" Text=" All Claims " OnClick="btnBACK_Click" CssClass="btn btn-primary" runat="server" />


                            </span>
                                </header>


                                <div class="panel-body">
                                    <form role="form" class="forms-title">

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <label>Product Description</label>


                                                    <asp:TextBox ID="txtProdDesc" runat="server" OnTextChanged="txtProdDesc_TextChanged" AutoPostBack="true" class="form-control"></asp:TextBox>


                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProdDesc"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">


                                                    <label>Product Quantity(kg)</label>
                                                    <asp:TextBox ID="txtProductQuantity" OnLoad="txtStatus_Load" onkeypress="return onlyNumbers(this);" runat="server" class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Claim Amount</label>
                                                    <asp:TextBox ID="txtClaimAmt" onkeypress="return ValDigit(this);" runat="server" class="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="txtClaimAmt" runat="server" ValidationGroup="vgSubmit" />
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Bill No</label>
                                                    <asp:TextBox ID="txtBillno" runat="server" onkeypress="return onlyNumbers(this);" class="form-control"></asp:TextBox>
                                                    <%--    <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetClaimDetails"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtBillno"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Bill Date</label>

                                                    <asp:TextBox ID="txtInvoiceDate" Enabled="false" OnLoad="txtInvoiceDate_Load" runat="server" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%-- <label>Claim Type</label>--%>
                                                    <%--<asp:TextBox ID="txtClaimType" runat="server" class="form-control"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="ddlClaimType" runat="server" CssClass="form-control">
                                                    </asp:DropDownList>
                                                    <label>Customer Name</label>
                                                    <asp:TextBox ID="txtCustName" AutoPostBack="true" runat="server" OnTextChanged="txtCustName_TextChanged" class="form-control"></asp:TextBox>

                                                   	    <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustName"
                                                UseContextKey="true"
                                                OnClientItemSelected="ClientItemSelected"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-md-8">
                                                <div class="form-group">
                                                    <%-- <label>Claim Type</label>--%>
                                                    <%-- <asp:TextBox ID="txtClaimType" runat="server" class="form-control"></asp:TextBox>--%>

                                                    <label>Comment</label>
                                                    <asp:TextBox ID="txtComment" runat="server" class="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="txtComment" runat="server" ValidationGroup="vgSubmit" />

                                                    <%--<label>Product Description</label>


                                                <asp:TextBox ID="txtProdDesc" runat="server" OnTextChanged="txtProdDesc_TextChanged" AutoPostBack="true" class="form-control"></asp:TextBox>


                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProdDesc"
                                                    UseContextKey="true"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%-- <label>Bill Amount</label>--%>
                                                    <asp:TextBox ID="txtInvoiceAmount" runat="server" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<label>So No</label>--%>
                                                    <asp:TextBox ID="txtSONo" runat="server" class="form-control"></asp:TextBox>
                                                    <%-- <label>Bill Date</label>

                                         <asp:TextBox ID="txtInvoiceDate" Enabled="false" OnLoad="txtInvoiceDate_Load" runat="server" class="form-control"></asp:TextBox>--%>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%-- <label>Dealer Name</label>--%>
                                                    <asp:TextBox ID="txtDealerName" Enabled="false" runat="server" class="form-control"></asp:TextBox>
                                                    <%-- <label>Claim Amount</label>
                                                <asp:TextBox ID="txtClaimAmt" runat="server" class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="txtClaimAmt" runat="server" ValidationGroup="vgSubmit" />--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<label>Discount</label>--%>
                                                    <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%-- <label>Customer Name</label>--%>
                                                    <%--<asp:TextBox ID="txtCustName" AutoPostBack="true" runat="server" OnTextChanged="txtCustName_TextChanged" class="form-control"></asp:TextBox>

                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetDetails"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtCustName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>--%>
                                                    <%-- <label>Comment</label>
                                                <asp:TextBox ID="txtComment" runat="server" class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="txtComment" runat="server" ValidationGroup="vgSubmit" />--%>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<label>Claim Date</label>--%>

                                                    <asp:TextBox ID="txtClaimDate" OnLoad="txtClaimDate_Load" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <%-- <label>Product Quantity</label>
                                             <asp:TextBox ID="txtProductQuantity" OnLoad="txtStatus_Load" runat="server" class="form-control"></asp:TextBox>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<label>Status</label>--%>
                                                    <asp:TextBox ID="txtStatus" OnLoad="txtStatus_Load" Enabled="false" runat="server" class="form-control"></asp:TextBox>
                                                </div>
                                            </div>


                                        </div>

                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                    </form>
                                </div>


                            </div>
                        </div>
                    </div>
                    

                </div>

            </ContentTemplate>
        </asp:UpdatePanel>

        <%--</div>--%>
        <%--</div>--%>
    </section>
    <script type="text/javascript">


        $(document).ready(function () {


            $("#ctl00_ContentPlaceHolder1_txtClaimDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtInvoiceDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtSoDate").datepick({ dateFormat: 'dd M yyyy' });




            $("#collapseExample").hide();
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("Add New");
                    $("#collapseExample").hide();
                }

            });
            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }


        });

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvClaims").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvClaims').find("input:checkbox").each(function () {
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
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
         function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

    </script>

</asp:Content>
