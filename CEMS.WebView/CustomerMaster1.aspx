<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="CustomerMaster1.aspx.cs" Inherits="CEMS.WebView.CustomerMaster1" %>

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
    <asp:ScriptManager runat="server" />
    <asp:HiddenField runat="server" ID="hfCustomerID" />

    <asp:HiddenField ID="hfUserID" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel runat="server" ID="update2">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <div role="form" class="forms-title">

                                <header class="panel-heading">


                                    <span class="tools pull-right">

                                        <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />
                                    </span>
                                    <br />
                                </header>
                                <asp:TextBox runat="server" ID="txtCustomerId" Text="0" Visible="false" />
                                <asp:TextBox runat="server" ID="txtShiptToID" Text="0" Visible="false" />
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">


                                                <label>Customer Name</label>
                                                <asp:TextBox ID="txtCustomerName" runat="server" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" class="form-control" Width="400px" Height="50px" placeholder="Customer Name" BorderColor="#ffcccc" Font-Size="X-Large" BorderStyle="None" Font-Underline="true"></asp:TextBox>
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

                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="rfvCustomerName" ControlToValidate="txtCustomerName"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>



                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Alias1</label>
                                                <asp:TextBox ID="txtAlias" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                            </div>

                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Alias 2</label>
                                                <asp:TextBox ID="txtAlias2" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                            </div>
                                        </div>




                                    </div>

                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Address1</label>

                                                <asp:TextBox runat="server" ID="txtAddress1" class="form-control" TextMode="MultiLine" placeholder="Address1"></asp:TextBox>

                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="RequiredFieldValidator1" ControlToValidate="txtAddress1"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>






                                    </div>

                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Address2</label>
                                                <asp:TextBox runat="server" ID="txtAddress2" class="form-control" TextMode="MultiLine" placeholder="Address2"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <label>State</label>

                                                <asp:DropDownList ID="ddlRegion" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:RequiredFieldValidator runat="server" InitialValue="0" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="RequiredFieldValidator2" ControlToValidate="ddlRegion"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>District</label>

                                                <asp:DropDownList ID="ddlDistrict" runat="server" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator runat="server" InitialValue="0" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="rfvddlDistrict" ControlToValidate="ddlDistrict"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Pin Code</label>
                                                <asp:TextBox ID="txtpincode" onkeypress="return ValDigit(this);" MaxLength="6" runat="server" class="form-control" placeholder="Pin Code"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="rfvtxtpincode" ControlToValidate="txtpincode"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Location</label>
                                                <asp:TextBox ID="txtLocation" onkeypress="return isNumberKey(event)" runat="server" class="form-control" placeholder="Location"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="RequiredFieldValidator4" ControlToValidate="txtLocation"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Distributor Name</label>
                                                <asp:DropDownList ID="ddlDistributorName" runat="server" class="form-control" AutoPostBack="true" OnTextChanged="ddlDistributorName_TextChanged"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Sales Employee</label>

                                                <asp:DropDownList runat="server" ID="ddlSalesEmployee" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" InitialValue="0" ErrorMessage="***" ID="RequiredFieldValidator3" ControlToValidate="ddlSalesEmployee"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Email</label>
                                                <asp:TextBox ID="txtEmail" runat="server" class="form-control" placeholder="Email"></asp:TextBox>

                                                <asp:RegularExpressionValidator
                                                    ID="regEmail"
                                                    ControlToValidate="txtEmail"
                                                    Text="(Invalid email)" ValidationGroup="vgSubmit" SetFocusOnError="true"
                                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                    runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Mobile No</label>
                                                <asp:TextBox ID="txtMobile" runat="server" class="form-control" AutoPostBack="true" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Mobile No" OnTextChanged="txtMobile_TextChanged"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgSubmit" ErrorMessage="***" ID="RequiredFieldValidator20" ControlToValidate="txtMobile"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Phone No</label>
                                                <asp:TextBox ID="txtPhone" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Phone No"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                </div>
                                <header class="panel-heading">
                                    CRM Details
                        

                                </header>



                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Segment 2</label>
                                                <asp:DropDownList ID="ddlSegment2" OnSelectedIndexChanged="ddlSegment2_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Segment 1</label>

                                                <asp:DropDownList ID="ddlSegment1" OnSelectedIndexChanged="ddlSegment1_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Sub-Segment Type</label>

                                                <asp:DropDownList ID="ddlIndustry1" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Terms of Payment(No.Of Days)</label>
                                                <asp:TextBox ID="txtTermsofPayment" onkeypress="return onlyNumbers(this);" runat="server" class="form-control" placeholder="Terms of Payment"></asp:TextBox>

                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">



                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lblcustgroup" runat="server">Customer Group</label>

                                                <asp:DropDownList ID="ddlCustomerGroup" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>CPC Details</label>

                                                <asp:DropDownList ID="ddlCPC" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Type</label>


                                                <asp:DropDownList ID="ddlCustomerType" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>Price Condition</label>
                                                <asp:TextBox runat="server" ID="txtPriceCondition" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" class="form-control" placeholder="Price Condition"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Status</label>
                                                <asp:DropDownList runat="server" ID="ddlCustomerStatus" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">



                                                <asp:DropDownList ID="ddlIndustry2" Visible="false" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:DropDownList ID="ddlIndustry3" runat="server" Visible="false" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">


                                                <asp:DropDownList ID="ddlIndustry4" Visible="false" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>


                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer SAP No</label>
                                                <asp:TextBox ID="txtCustomerSAPNo" runat="server" onkeypress="return onlyNumbers(this);" class="form-control" placeholder="Customer SAP No"></asp:TextBox>

                                            </div>
                                        </div>

                                    </div>

                                </div>


                                <div class="panel-body">
                                    <header class="panel-heading">
                                        Ship To 
                                      <asp:CheckBox runat="server" ID="chkShipto" OnCheckedChanged="chkShipto_CheckedChanged" AutoPostBack="true" onkeydown="return (event.keyCode!=13);"></asp:CheckBox>
                                    </header>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Ship To Customer</label><%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>
                                                <asp:LinkButton runat="server" ID="lnkNew" CausesValidation="false" Text="New" OnClick="lnkNew_Click" Style="padding-left: 50px"></asp:LinkButton>
                                                <asp:TextBox ID="txtShipttoName" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Ship To Name"></asp:TextBox>

                                                <asp:DropDownList ID="ddlShiptoname" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlShiptoname_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Address1</label>
                                                <asp:TextBox ID="ShipToAddress1" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Address1"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Address2</label>
                                                <asp:TextBox ID="ShipToAddress2" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Address2"></asp:TextBox>
                                            </div>

                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Location</label>
                                                <asp:TextBox ID="ShipToLocation" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Location"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="rfvShipToLocation" runat="server" ControlToValidate="ShipToLocation"
                                                    ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Please Enter character Only" ValidationGroup="Submit" Display="Dynamic" SetFocusOnError="true" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:DropDownList ID="ddlShipToState" AutoPostBack="true" OnSelectedIndexChanged="ddlShipToState_SelectedIndexChanged" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="State"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>District</label>
                                                <asp:DropDownList ID="ddlshipToDstrict" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="District"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Mobile No</label>
                                                <asp:TextBox ID="txtToMobilNo" onkeypress="return onlyNumbers(this);" runat="server" MaxLength="10" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Mobil No"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Phone No</label>
                                                <asp:TextBox ID="txtShipPhoneNo" onkeypress="return onlyNumbers(this);" runat="server" MaxLength="10" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Mobil No"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:TextBox ID="txtDistributor" runat="server" Visible="false" class="form-control" placeholder="Distributor" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">


                                                <asp:TextBox ID="txtReceivingPoint" runat="server" Visible="false" class="form-control" placeholder="Receiving Point"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:TextBox ID="txtUnloadingPoint" runat="server" Visible="false" class="form-control" placeholder="Unloading Point"></asp:TextBox>

                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">


                                                <asp:TextBox ID="txtDepartmentNo" runat="server" Visible="false" class="form-control" placeholder="Department Number"></asp:TextBox>

                                            </div>
                                        </div>


                                    </div>
                                </div>

                                <header class="panel-heading">
                                    Tax Details
                                </header>

                                <div class="panel-body">
                                    <div class="row">
                                        <%--    <div class="col-md-3">
                                            <div class="form-group">
                                                <label>ECC No.</label>
                                                <asp:TextBox ID="txtEccNo" runat="server" class="form-control" placeholder="ECC No"></asp:TextBox>

                                            </div>
                                        </div>--%>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Is GST Registered</label>

                                                <asp:DropDownList ID="ddlIsGST" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Is SEZ</label>

                                                <asp:DropDownList ID="ddlIsSEZ" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="0">No</asp:ListItem>
                                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>GSTI Number</label>
                                                <asp:TextBox ID="txtGSTIN" runat="server" class="form-control" placeholder="GSTIN"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Permanent accnt. No.</label>
                                                <asp:TextBox ID="txtPermanentAcNo" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                            </div>
                                        </div>
                                        <%--   <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Excise range </label>
                                                <asp:TextBox ID="txtExciserange" runat="server" class="form-control" placeholder="Excise range"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Excise division</label>
                                                <asp:TextBox ID="txtExcisedivision" runat="server" class="form-control" placeholder="Excise division"></asp:TextBox>
                                            </div>
                                        </div>--%>
                                    </div>

                                    <%--  <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Excise Commissionerate</label>
                                                <asp:TextBox ID="txtExciseCommissionerate" runat="server" class="form-control" placeholder="Excise Commissionerate"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Excise Indicator</label>
                                                <asp:TextBox ID="txtExciseIndicator" runat="server" class="form-control" placeholder="Excise Indicator"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>CST Number</label>
                                                <asp:TextBox ID="txtCSTNumber" runat="server" class="form-control" placeholder="CST Number"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>VAT Number/LST</label>
                                                <asp:TextBox ID="txtVATNumberOrLST" runat="server" class="form-control" placeholder="VAT Number/LST"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>--%>

                                    <div class="row">



                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>PAN Reference No.</label>
                                                <asp:TextBox ID="txtPanReferenceNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>
                                            </div>
                                        </div>


                                   
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>FSSAI License</label>
                                                <asp:TextBox ID="txtFSSAILicense" runat="server" class="form-control" placeholder="FSSAI License"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Valid From</label>
                                                <asp:TextBox ID="txtValidfrom" runat="server" class="form-control" placeholder="Valid from" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>


                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Valid to</label>

                                                <asp:TextBox ID="txtValidto" runat="server" class="form-control" placeholder="Valid To" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                </div>


                                <header class="panel-heading">
                                    Bank Details
                                </header>

                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bank A/c No</label>
                                                <asp:TextBox ID="txtBankAcNo" runat="server" class="form-control" placeholder="Bank A/c No"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bank Name</label>
                                                <asp:TextBox ID="txtBankName" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Bank Name"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Bank Branch</label>
                                                <asp:TextBox ID="txtBankBranch" runat="server" class="form-control" placeholder="Bank Branch"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>IFSC</label>
                                                <asp:TextBox ID="txtIFSC" runat="server" class="form-control" placeholder="IFSC"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>MICR</label>
                                                <asp:TextBox ID="txtMICR" runat="server" class="form-control" placeholder="MICR"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">



                                                <asp:DropDownList runat="server" Visible="false" ID="ddlCountry" class="form-control"></asp:DropDownList>
                                            </div>

                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:TextBox ID="txtBankkey" Visible="false" runat="server" class="form-control" placeholder="Bank key"></asp:TextBox>
                                            </div>
                                        </div>






                                    </div>

                                    <div class="row">

                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Bank Address</label>
                                                <asp:TextBox ID="txtStreetName" runat="server" class="form-control" placeholder="Bank Address"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>City</label>
                                                <asp:TextBox ID="txtCity" runat="server" class="form-control" placeholder="City"></asp:TextBox>

                                            </div>
                                        </div>



                                    </div>

                                    <div class="row">


                                        <div class="col-md-3">
                                            <div class="form-group">

                                                <asp:TextBox ID="txtBatchExpiryPrint" runat="server" Visible="false" class="form-control" placeholder="Batch & Expiry Print"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                        </div>
                                        <div class="col-md-3">
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="checkbox">
                                        </div>
                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvContactCustomer" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                            <Columns>

                                                <asp:TemplateField HeaderText="ContactPersonID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblContactPersonID" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPersonID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="CustomerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ContactPerson">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblContactPerson" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPerson") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Email">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEmail" Text='<%#DataBinder.Eval(Container.DataItem,"Email") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="PhoneNo">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPhoneNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhoneNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="MobileNo">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblMobileNo" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="LandLineNo">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblLandLineNo" Text='<%#DataBinder.Eval(Container.DataItem,"LandLineNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Designation">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                            </Columns>
                                        </asp:GridView>

                                        <div class="box-body">
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </section>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">

        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerID.ClientID %>").value = e.get_value();
        }

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return true;

            return false;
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

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtValidfrom").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtValidto").datepick({ dateFormat: 'dd M yyyy' });

        };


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
