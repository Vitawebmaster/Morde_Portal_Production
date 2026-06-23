<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="DealerMaster2" CodeBehind="DealerMaster2.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

<%--    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>
    <script src="Scripts/datepicker.js"></script>--%>
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .stepwizard-step p {
            margin-top: 10px;
        }

        .stepwizard-row {
            display: table-row;
        }

        .stepwizard {
            display: table;
            width: 100%;
            position: relative;
        }

        .stepwizard-step button[disabled] {
            opacity: 1 !important;
            filter: alpha(opacity=100) !important;
        }

        .stepwizard-row:before {
            top: 14px;
            bottom: 0;
            position: absolute;
            content: " ";
            width: 100%;
            height: 1px;
            background-color: #ccc;
            z-order: 0;
        }

        .stepwizard-step {
            display: table-cell;
            text-align: center;
            position: relative;
        }

        .btn-circle {
            width: 30px;
            height: 30px;
            text-align: center;
            padding: 6px 0;
            font-size: 12px;
            line-height: 1.428571429;
            border-radius: 15px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />
    <asp:HiddenField runat="server" ID="hfDealerID" />

    <section class="content" style="overflow-x: scroll">

        <div class="row">
            <div class="col-lg-12" style="margin: 20px 0;">

                <div class="col-lg-12">
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblContactPerson" runat="server" Text="Dealer Master" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="col-lg-2">
                    <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBack_Click" CausesValidation="false" CssClass="btn btn-primary nextBtn btn-lg pull-Left" runat="server" />

                </div>
            </div>
        </div>


        <div class="col-lg-12" id="divDealerInfo">

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                        <asp:View runat="server" ID="ViewStep1">
                            <div class="row setup-content" id="step-1">

                                <div class="col-xs-12">

                                    <div id="upSoHeaer">

                                        <div class="box box-primary">


                                            <div class="box-header">
                                                <h3>Step1</h3>
                                                <asp:TextBox runat="server" ID="txtDealerId" Text="0" Visible="false" />
                                            </div>

                                            <div class="box-body">


                                                <div class="box-body">


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Name</label>
                                                            <asp:TextBox ID="txtDealerName" runat="server" class="form-control" placeholder="Name"></asp:TextBox>
                                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvName" ErrorMessage="***" ControlToValidate="txtDealerName"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Sales Organization:</label>
                                                            <asp:TextBox ID="txtSalesOrganization" runat="server" class="form-control" placeholder="Sales Organization"></asp:TextBox>
                                                            <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ErrorMessage="***" ID="rfvSalesOrganization" ControlToValidate="txtSalesOrganization"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                </div>




                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Distributor Channel</label>
                                                        <asp:TextBox runat="server" ID="txtDistributorChannel" class="form-control" placeholder="Distributor Channel"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvDistributorChannel" ErrorMessage="***" ControlToValidate="txtDistributorChannel"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Division</label>

                                                        <asp:TextBox runat="server" ID="txtDivision" class="form-control" placeholder="Division"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Account Group</label>
                                                        <asp:TextBox runat="server" ID="txtAccountGroup" class="form-control" placeholder="Account Group"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvAccountGroup" ErrorMessage="***" ControlToValidate="txtAccountGroup"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Search Term</label>
                                                        <asp:TextBox runat="server" ID="txtSearchTerm" class="form-control" placeholder="Search Term"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ID="rfvSearchTerm" ErrorMessage="***" ControlToValidate="txtSearchTerm"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Street2</label>
                                                        <asp:TextBox runat="server" ID="txtStreet2" class="form-control" placeholder="Street2"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Street3</label>
                                                        <asp:TextBox runat="server" ID="txtStreet3" class="form-control" placeholder="Street3"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvStreet3" ErrorMessage="***" ControlToValidate="txtStreet3"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Street4</label>
                                                        <asp:TextBox runat="server" ID="txtStreet4" class="form-control" placeholder="Street4"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvStreet4" ErrorMessage="***" ControlToValidate="txtStreet4"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Street5</label>
                                                        <asp:TextBox runat="server" ID="txtStreet5" class="form-control" ErrorMessage="***" placeholder="Street5"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Postal Code</label>
                                                        <asp:TextBox runat="server" ID="txtPostalCode"  class="form-control" placeholder="Postal Code"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvPostalCode" ErrorMessage="***" ControlToValidate="txtPostalCode"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Country</label>
                                                        <asp:DropDownList runat="server" ID="ddlCountry" class="form-control"></asp:DropDownList>
                                                        <asp:RequiredFieldValidator InitialValue="0" runat="server" ID="rfvCountry" ErrorMessage="***" ControlToValidate="ddlCountry"></asp:RequiredFieldValidator>
                                                    </div>

                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Region(State Name)</label>
                                                        <asp:DropDownList runat="server" ID="ddlStateName" class="form-control" OnSelectedIndexChanged="ddlStateName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                        <asp:RequiredFieldValidator runat="server" InitialValue="0" ValidationGroup="vgSave1" ID="rfvRegionState" ErrorMessage="***" ControlToValidate="ddlStateName"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Region(State Code)</label>
                                                        <asp:TextBox ID="txtRegionStateCode" runat="server" class="form-control" placeholder="Region(State Code)"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvRegion" ErrorMessage="***" ControlToValidate="txtRegionStateCode"></asp:RequiredFieldValidator>

                                                    </div>

                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>City</label>
                                                        <%--<asp:TextBox runat="server" ID="txtCity" class="form-control" placeholder="City"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave1" ID="rfvCity" ErrorMessage="***" ControlToValidate="txtCity"></asp:RequiredFieldValidator>
                                                   --%> 
                                                        <asp:DropDownList runat="server" ID="ddlCity" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>





                                                <div class="form-group">
                                                    &nbsp;
                                                       
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                                                       
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave1" ValidationGroup="vgSave1" OnClick="btnSave1_Click" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" ValidationGroup="vgSubmit" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />


                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                                                       
                                                </div>

                                            </div>


                                        </div>


                                    </div>

                                </div>

                            </div>
                        </asp:View>
                        <asp:View runat="server" ID="ViewStep2">
                            <div class="row setup-content" id="step-2">


                                <div class="col-xs-12">
                                    <div class="box box-primary ">
                                        <div class="box-header">
                                            <h3 class="box-title">STEP 2</h3>
                                        </div>

                                        <!-- /.box-header -->

                                        <div class="box-body">
                                            <div class="box-body">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Terms of Payment</label>
                                                        <asp:TextBox ID="txtTermsofPayment" runat="server" class="form-control" placeholder="Terms of Payment"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <%-- <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Sales District (Zone)</label>
                                                   
                                                    <asp:DropDownList runat="server" ID="ddlSalesDistrict" class="form-control"></asp:DropDownList>
                                                </div>
                                               </div>--%>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Sales Office</label>
                                                        <asp:TextBox ID="txtSalesOffice" runat="server" class="form-control" placeholder="Sales Office"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>ABC class</label>
                                                        <asp:TextBox ID="txtABCclass" runat="server" class="form-control" placeholder="ABC class"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Currency</label>
                                                        <asp:TextBox ID="txtCurrency" runat="server" class="form-control" placeholder="Currency"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Price Group</label>
                                                        <%--<asp:TextBox ID="txtPriceGroup" runat="server" class="form-control" placeholder="Price Group"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlPriceGroup" runat="server" class="form-control" ></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Cu Pr Proc</label>
                                                        <asp:TextBox ID="txtCuPrProc" runat="server" class="form-control" placeholder="Cu Pr Proc"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Price List (Group)</label>
                                                        <asp:TextBox ID="txtPriceListGroup" runat="server" class="form-control" placeholder="Price List (Group)"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>MAX. no of par. Delivery</label>
                                                        <asp:TextBox ID="txtMAXnoofparDelivery" runat="server" class="form-control" placeholder="MAX. no of par. Delivery"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Incoterms 1</label>
                                                        <%--<asp:TextBox ID="txtIncoterms1" runat="server" class="form-control" placeholder="Incoterms 1"></asp:TextBox>--%>
                                                        <asp:DropDownList runat="server" ID="ddlIncoterms1" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Incoterms 2</label>
                                                        <%--<asp:TextBox ID="txtIncoterms2" runat="server" class="form-control" placeholder="Incoterms 2 "></asp:TextBox>--%>
                                                        <asp:DropDownList runat="server" ID="ddlIncoterms2" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Ac Assgn Grp</label>
                                                        <asp:TextBox ID="txtAcAssgnGrp" runat="server" class="form-control" placeholder="Ac Assgn Grp"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Tax Class</label>
                                                        <asp:TextBox ID="txtTaxClass" runat="server" class="form-control" placeholder="Tax Class"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave2" ValidationGroup="vgSubmit" OnClick="btnSave2_Click" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep2" OnClick="btnNextStep2_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnBackStep2" OnClick="btnBackStep2_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />

                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>

                                            </div>

                                        </div>

                                    </div>

                                </div>
                        </asp:View>

                        <asp:View runat="server" ID="ViewStep3">

                            <div class="row setup-content" id="step-3">
                                <div class="col-xs-12">

                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">STEP 3</h3>
                                            </div>
                                            <!-- /.box-header -->
                                            <div class="box-body">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>SE / SSE</label>
                                                        <asp:TextBox ID="txtSE_SSE" runat="server" class="form-control" placeholder="SE / SSE"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>ASM</label>
                                                        <asp:TextBox ID="txtASM" runat="server" class="form-control" placeholder="ASM"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>RSM</label>
                                                        <asp:TextBox ID="txtRSM" runat="server" class="form-control" placeholder="RSM"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>ZSM</label>
                                                        <asp:TextBox ID="txtZSM" runat="server" class="form-control" placeholder="ZSM"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave3" OnClick="btnSave3_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep3" OnClick="btnNextStep3_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnBackStep3" OnClick="btnBackStep3_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />

                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                            </div>

                                        </div>

                                    </div>

                                </div>



                            </div>
                        </asp:View>
                        <asp:View runat="server" ID="ViewStep4">
                            <div class="row setup-content" id="step-4">
                                <div class="col-xs-12">

                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">STEP 4</h3>
                                            </div>
                                            <!-- /.box-header -->
                                            <div class="box-body">



                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>ECC No.</label>
                                                        <asp:TextBox ID="txtECCNo" runat="server" class="form-control" placeholder="ECC No."></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Excise Reg. No.</label>
                                                        <asp:TextBox ID="txtExciseRegNo" runat="server" class="form-control" placeholder="Excise Reg. No."></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Excise range</label>
                                                        <asp:TextBox ID="txtExciserange" runat="server" class="form-control" placeholder="Excise range"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Excise division</label>
                                                        <asp:TextBox ID="txtExcisedivision" runat="server" class="form-control" placeholder="Excise division"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Excise Commissionerate</label>
                                                        <asp:TextBox ID="txtExciseCommissionerate" runat="server" class="form-control" placeholder="Excise Commissionerate"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Excise Indicator</label>
                                                        <asp:TextBox ID="txtExciseIndicator" runat="server" class="form-control" placeholder="Excise Indicator"></asp:TextBox>
                                                    </div>
                                                </div>




                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>VAT Number/LST</label>
                                                        <asp:TextBox ID="txtVATNumberLST" runat="server" class="form-control" placeholder="VAT Number/LST"></asp:TextBox>
                                                    </div>
                                                </div>





                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>PAN Reference No.</label>
                                                        <asp:TextBox ID="txtPANReferenceNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>

                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Permanent accnt. No.</label>
                                                        <asp:TextBox ID="txtPermanentaccntNo" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave4" ID="rfvPermanentAcno" ErrorMessage="***" ControlToValidate="txtPermanentaccntNo"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>CST Number</label>
                                                        <asp:TextBox ID="txtCSTNumber" runat="server" class="form-control" placeholder="CST Number"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave4" ID="rfvCstNumber" ErrorMessage="***" ControlToValidate="txtCSTNumber"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Consignee Category</label>
                                                        <asp:TextBox ID="txtConsigneeCategory" runat="server" class="form-control" placeholder="Consignee Category"></asp:TextBox>
                                                        <asp:RequiredFieldValidator runat="server" ValidationGroup="vgSave4" ID="rfvConsigneeCategory" ErrorMessage="***" ControlToValidate="txtConsigneeCategory"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>


                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave4" OnClick="btnSave4_Click" ValidationGroup="vgSave4" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep4" OnClick="btnNextStep4_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnBackStep4" OnClick="btnBackStep4_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />

                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                            </div>

                                        </div>

                                    </div>



                                </div>



                            </div>

                        </asp:View>
                        <asp:View runat="server" ID="ViewStep5">
                            <div class="row setup-content" id="step-5">
                                <div class="col-xs-12">

                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">STEP 5</h3>
                                            </div>
                                            <!-- /.box-header -->

                                            <div class="box-body">
                                                <div class="box-body">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Country</label>
                                                            <%-- <asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Consignee Category"></asp:TextBox>--%>
                                                            <asp:DropDownList runat="server" ID="ddlCountry1" class="form-control"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Bank key</label>
                                                            <asp:TextBox ID="txtBankkey" runat="server" class="form-control" placeholder="Bank key"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Bank A/c No.</label>
                                                            <asp:TextBox ID="txtBankACNo" runat="server" class="form-control" placeholder="Bank A/c No"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>
                                                                Street Name
                                                            </label>
                                                            <asp:TextBox ID="txtStreetName" runat="server" class="form-control" placeholder="Street Name"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>City</label>
                                                            <asp:TextBox ID="txtCity1" runat="server" class="form-control" placeholder="City"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Bank Branch</label>
                                                            <asp:TextBox ID="txtBankBranch" runat="server" class="form-control" placeholder="Bank Branch"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>MICR</label>
                                                            <asp:TextBox ID="txtMICR" runat="server" class="form-control" placeholder="MICR"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>IFSC</label>
                                                            <asp:TextBox ID="txtIFSC" runat="server" class="form-control" placeholder="IFSC"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Batch & Expiry Print</label>
                                                            <asp:TextBox ID="txtBatch_ExpiryPrint" runat="server" class="form-control" placeholder="Batch & Expiry Print"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Permanent accnt. No.</label>
                                                            <asp:TextBox ID="txtPermanentAcNo" runat="server" class="form-control" placeholder="Permanent accnt. No."></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>PAN Reference No.</label>
                                                            <asp:TextBox ID="txtPanNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>
                                                        </div>
                                                    </div>



                                                    <div class="form-group">
                                                        &nbsp;
                               
                                                    </div>
                                                    <div class="col-sm-12">
                                                        <asp:Button runat="server" ID="btnSave5" OnClick="btnSave5_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                        <asp:Button runat="server" ID="btnNextStep5" OnClick="btnNextStep5_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                        <asp:Button runat="server" ID="btnBackStep5" OnClick="btnBackStep5_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />

                                                    </div>

                                                    <div class="form-group">
                                                        &nbsp;
                               
                                                    </div>
                                                    <div class="form-group">
                                                        &nbsp;
                               
                                                    </div>
                                                    <div class="form-group">
                                                        &nbsp;
                               
                                                    </div>
                                                    <div class="form-group">
                                                        &nbsp;
                               
                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                    </div>

                                </div>
                        </asp:View>

                        <asp:View runat="server" ID="ViewStep6">
                            <div class="row setup-content" id="step-6">
                                <div class="col-xs-12">

                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">STEP 6</h3>
                                            </div>
                                            <!-- /.box-header -->


                                            <div class="box-body">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>FSSAI License</label>
                                                        <asp:TextBox ID="txtFSSAILicense" runat="server" class="form-control" placeholder="FSSAI License"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvFSSI" runat="server" ValidationGroup="vgSave6" ErrorMessage="***" ControlToValidate="txtFSSAILicense"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>



                                                <div class="form-group col-sm-4">
                                                    <label>Valid From</label>
                                                    <div class="input-group">
                                                        <div class="input-group-addon">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <asp:TextBox ID="txtValidfrom" runat="server" class="form-control" placeholder="Valid from" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvValidfrom" ValidationGroup="vgSave6" ErrorMessage="***" runat="server" ControlToValidate="txtValidfrom"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>

                                                <div class="form-group col-sm-4">
                                                    <label>Valid to</label>
                                                    <div class="input-group">
                                                        <div class="input-group-addon">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>
                                                        <asp:TextBox ID="txtValidto" runat="server" class="form-control" placeholder="Valid To" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvValidto" ValidationGroup="vgSave6" ErrorMessage="***" ControlToValidate="txtValidto" runat="server"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>



                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Service Tax Regn. No.</label>
                                                        <asp:TextBox ID="txtServiceTaxRegnNo" runat="server" class="form-control" placeholder="Service Tax Regn. No."></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>


                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave6" OnClick="btnSave6_Click" ValidationGroup="vgSave6" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep6" OnClick="btnNextStep6_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnBackStep6" OnClick="btnBackStep6_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />

                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                               
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </div>

                            </div>
                        </asp:View>
                        <asp:View runat="server" ID="ViewStep7">
                            <div class="row setup-content" id="step-7">
                                <div class="col-xs-12">

                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">Contact Data</h3>
                                            </div>
                                            <!-- /.box-header -->

                                            <div class="box-body">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Name</label>
                                                        <asp:TextBox ID="txtName" runat="server" class="form-control" placeholder="Name"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Designation</label>
                                                        <asp:TextBox ID="txtDesignation" runat="server" class="form-control" placeholder="Designation"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Contact Number - Landline</label>
                                                        <asp:TextBox ID="txtContactNumberLandline" runat="server" class="form-control" placeholder="Contact Number - Landline"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Contact Number - Mobile</label>
                                                        <asp:TextBox ID="txtContactNumberMobile" runat="server" class="form-control" placeholder="Contact Number - Mobile"></asp:TextBox>
                                                    </div>
                                                </div>



                                                <div class="form-group">
                                                    &nbsp;
                                                           
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnBackStep7" OnClick="btnBackStep7_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                                                           
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                                                           
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                                                           
                                                </div>
                                            </div>
                                        </div>

                                    </div>


                                </div>


                            </div>
                        </asp:View>
                    </asp:MultiView>

                </ContentTemplate>
            </asp:UpdatePanel>



        </div>



    </section>
    <script type="text/javascript">

      
     
    </script>

</asp:Content>

