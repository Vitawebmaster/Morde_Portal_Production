<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="DealerDetailsMaster.aspx.cs" Inherits="CEMS.WebView.DealerDetailsMaster" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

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

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />
    <asp:HiddenField runat="server" ID="hfDealerID" />
    <asp:HiddenField runat="server" ID="hfUserID1" />
    <asp:HiddenField runat="server" ID="hfUserID2" />
    <asp:HiddenField runat="server" ID="hfUserID3" />
    <asp:HiddenField runat="server" ID="hfUserID4" />
    <asp:HiddenField runat="server" ID="hfUserID5" />
    <asp:HiddenField runat="server" ID="hfUserID6" />


    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:UpdatePanel runat="server" ID="upadte1">
        <ContentTemplate>
            <div class="wrapper" style="overflow: scroll!important">
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">


                            <header class="panel-heading">
                                Distributor Address
                          
                                <span class="tools pull-right">
                                    <asp:Button ID="btnBACK" Text=" Home " CausesValidation="false" OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />

                                </span>
                            </header>


                            <asp:TextBox runat="server" ID="txtDealerId" Text="0" Visible="false" />

                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Name</label>
                                            <asp:TextBox ID="txtDealerName" runat="server" class="form-control" placeholder="Name"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvName" ErrorMessage="***" ControlToValidate="txtDealerName"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Sales Organization:</label>
                                            <asp:DropDownList runat="server" ID="ddlSalesOrganisation" class="form-control">
                                            </asp:DropDownList>

                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ErrorMessage="***" ID="rfvSalesOrganization" ControlToValidate="ddlSalesOrganisation"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Distributor Channel</label>
                                            <asp:DropDownList runat="server" ID="ddlDistributionChannel" class="form-control" />

                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvDistributorChannel" ErrorMessage="***" ControlToValidate="ddlDistributionChannel"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Search Term</label>
                                            <asp:TextBox runat="server" ID="txtSearchTerm" class="form-control" placeholder="Search Term"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ID="rfvSearchTerm" ErrorMessage="***" ControlToValidate="txtSearchTerm" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Street2</label>
                                            <asp:TextBox runat="server" ID="txtStreet2" class="form-control" placeholder="Street2"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvStreet2" ErrorMessage="***" ControlToValidate="txtStreet2"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Street3</label>
                                            <asp:TextBox runat="server" ID="txtStreet3" class="form-control" placeholder="Street3"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvStreet3" ErrorMessage="***" ControlToValidate="txtStreet3"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Street4</label>
                                            <asp:TextBox runat="server" ID="txtStreet4" class="form-control" placeholder="Street4"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvStreet4" ErrorMessage="***" ControlToValidate="txtStreet4"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Street5</label>
                                            <asp:TextBox runat="server" ID="txtStreet5" class="form-control" ErrorMessage="***" placeholder="Street5"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Postal Code</label>
                                            <asp:TextBox runat="server" ID="txtPostalCode" onkeypress="return ValDigit(this);" MaxLength="6" class="form-control" placeholder="Postal Code"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvPostalCode" ErrorMessage="***" ControlToValidate="txtPostalCode"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>



                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Country</label>
                                            <asp:DropDownList runat="server" ID="ddlCountry" class="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator InitialValue="0" runat="server" ID="rfvCountry" ErrorMessage="***" ControlToValidate="ddlCountry" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                        </div>

                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Region(State Name)</label>
                                            <asp:DropDownList runat="server" ID="ddlStateName" class="form-control" OnSelectedIndexChanged="ddlStateName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" InitialValue="0" ValidationGroup="vgSubmit" ID="rfvRegionState" ErrorMessage="***" ControlToValidate="ddlStateName"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <div class="col-md-3 hidden">
                                        <div class="form-group">
                                            <label>Region(State Code)</label>
                                            <asp:TextBox ID="txtRegionStateCode" Enabled="false" runat="server" class="form-control" placeholder="Region(State Code)"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvRegion" ErrorMessage="***" ControlToValidate="txtRegionStateCode"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>City</label>



                                            <asp:DropDownList runat="server" ID="ddlCity" CssClass="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvCity" ErrorMessage="***" ControlToValidate="ddlCity"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Cash Limit</label>
                                            <asp:TextBox ID="txtCashLimit" runat="server" class="form-control" placeholder="Cash Limit"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="RequiredFieldValidator20" ErrorMessage="***" ControlToValidate="txtCashLimit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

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
                                            <%--<asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="RequiredFieldValidator1" ErrorMessage="***" ControlToValidate="txtCashLimit"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <header class="panel-heading">
                                SAP Data  
                            </header>




                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Terms of Payment</label>
                                            <%--<asp:TextBox ID="txtTermsofPayment" runat="server" class="form-control" placeholder="Terms of Payment"></asp:TextBox>--%>
                                            <asp:DropDownList runat="server" ID="ddlTermofPayment" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Sales Office</label>
                                            <asp:TextBox ID="txtSalesOffice" runat="server" class="form-control" placeholder="Sales Office"></asp:TextBox>
                                        </div>
                                    </div>
                                    <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>ABC class</label>
                                            <asp:TextBox ID="txtABCclass" runat="server" class="form-control" placeholder="ABC class"></asp:TextBox>
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Currency</label>
                                            <asp:DropDownList runat="server" ID="ddlCurrency" class="form-control">
                                            </asp:DropDownList>
                                            <%-- <asp:TextBox ID="txtCurrency" runat="server" class="form-control" placeholder="Currency"></asp:TextBox>--%>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Price List (Group)</label>
                                            <asp:DropDownList ID="ddlPriceGroup" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Customer Group</label>
                                            <asp:DropDownList runat="server" ID="ddlCustomerGroup" class="form-control">
                                            </asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Incoterms 1</label>

                                            <asp:DropDownList runat="server" ID="ddlIncoterms1" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>SAP Code</label>

                                            <asp:TextBox ID="txtDSAPCode" runat="server" onkeypress="return ValDigit(this);" MaxLength="10" class="form-control" placeholder="SAP Code"></asp:TextBox>
                                            <asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ID="RequiredFieldValidator8" ErrorMessage="***" ControlToValidate="txtDSAPCode"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                                </div>
                                <div class="row">





                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>C Form</label>

                                            <asp:DropDownList runat="server" ID="ddlCForm" class="form-control">
                                                <asp:ListItem Text="Select" Value="0" />
                                                <asp:ListItem Text="Yes" Value="1" />
                                                <asp:ListItem Text="No" Value="2" />
                                            </asp:DropDownList>


                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                    </div>

                                </div>
                            </div>

                            <header class="panel-heading">
                                MFPL Employee
                            </header>

                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>SE / SSE</label>
                                            <asp:DropDownList ID="ddlSE_SEE" runat="server" class="form-control"></asp:DropDownList>

                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>ASM</label>

                                            <asp:DropDownList ID="ddlASM" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>RSM</label>

                                            <asp:DropDownList ID="ddlRSM" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>ZSM</label>

                                            <asp:DropDownList ID="ddlZSM" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Main Amount Manger</label>

                                            <asp:DropDownList ID="ddlManiAM" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Chef</label>


                                            <asp:DropDownList ID="ddlChef" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                </div>

                            </div>

                            <header class="panel-heading">
                                Tax Data
                            </header>

                            <div class="panel-body">


                                <div class="row">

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
                                            <asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>PAN Reference No.</label>
                                            <asp:TextBox ID="txtPANReferenceNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Permanent accnt. No.</label>
                                            <asp:TextBox ID="txtPermanentaccntNo" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvPermanentAcno" ErrorMessage="***" ControlToValidate="txtPermanentaccntNo"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>





                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Consignee Category</label>


                                            <asp:DropDownList ID="ddlConsigneeCategory" CssClass="form-control" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="rfvConsigneeCategory" ErrorMessage="***" ControlToValidate="ddlConsigneeCategory"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Tin Number</label>
                                            <asp:TextBox ID="txtTinNumber" runat="server" class="form-control" placeholder="Tin Number"></asp:TextBox>
                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSubmit" ID="RequiredFieldValidator21" ErrorMessage="***" ControlToValidate="txtTinNumber"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>



                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                </div>
                            </div>


                            <header class="panel-heading">
                                Bank Information
                            </header>

                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">

                                            <label>Country</label>

                                            <asp:DropDownList runat="server" ID="ddlCountry1" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Bank key</label>
                                            <asp:TextBox ID="txtBankkey" runat="server" class="form-control" placeholder="Bank key"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Bank A/c No.</label>
                                            <asp:TextBox ID="txtBankACNo" runat="server" class="form-control" placeholder="Bank A/c No"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>
                                                Street Name
                                            </label>
                                            <asp:TextBox ID="txtStreetName" runat="server" class="form-control" placeholder="Street Name"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>City</label>
                                            <asp:TextBox ID="txtCity1" runat="server" class="form-control" placeholder="City"></asp:TextBox>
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
                                            <label>MICR</label>
                                            <asp:TextBox ID="txtMICR" runat="server" class="form-control" placeholder="MICR"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>IFSC</label>
                                            <asp:TextBox ID="txtIFSC" runat="server" class="form-control" placeholder="IFSC"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Batch & Expiry Print</label>
                                            <asp:TextBox ID="txtBatch_ExpiryPrint" runat="server" class="form-control" placeholder="Batch & Expiry Print"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Permanent accnt. No.</label>
                                            <asp:TextBox ID="txtPermanentAcNo" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>PAN Reference No.</label>
                                            <asp:TextBox ID="txtPanNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                </div>
                            </div>

                            <header class="panel-heading">
                                Service Tax Data
                            </header>

                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>FSSAI License</label>
                                            <asp:TextBox ID="txtFSSAILicense" runat="server" class="form-control" placeholder="FSSAI License"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvFSSI" runat="server" ValidationGroup="vgSubmit" ErrorMessage="***" ControlToValidate="txtFSSAILicense"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">

                                            <label>Valid From</label>

                                            <asp:TextBox ID="txtValidfrom" runat="server" class="form-control" placeholder="Valid from" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvValidfrom" ValidationGroup="vgSubmit" ErrorMessage="***" runat="server" ControlToValidate="txtValidfrom"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Valid to</label>

                                            <asp:TextBox ID="txtValidto" runat="server" class="form-control" placeholder="Valid To" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvValidto" ValidationGroup="vgSubmit" ErrorMessage="***" ControlToValidate="txtValidto" runat="server"></asp:RequiredFieldValidator>
                                         
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Service Tax Regn. No.</label>
                                            <asp:TextBox ID="txtServiceTaxRegnNo" runat="server" class="form-control" placeholder="Service Tax Regn. No."></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            </div>

                            <header class="panel-heading">
                                Contact Data
                            </header>

                            <div class="panel-body">
                                <div class="adv-table">


                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" />
                                    </div>
                                    <asp:GridView Width="100%" CssClass="table table-bordered table-striped" runat="server" ID="gvDealerCP" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>

                                            <asp:TemplateField HeaderText="DealerID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Contact Person ID" AccessibleHeaderText="Contact Person ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblContactPersonID" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPersonID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Contact Person" AccessibleHeaderText="Contact Person">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblContactPerson" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPerson") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Phone No" AccessibleHeaderText="Phone No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblPhoneNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhoneNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mobile No" AccessibleHeaderText="Mobile No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMobileNo" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="LandLine No" AccessibleHeaderText="LandLine No">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLandLineNo" Text='<%#DataBinder.Eval(Container.DataItem,"LandLineNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                        </Columns>
                                    </asp:GridView>
                                    <%-- </div>--%>
                                </div>
                            </div>


                        </section>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">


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
    </script>

</asp:Content>
