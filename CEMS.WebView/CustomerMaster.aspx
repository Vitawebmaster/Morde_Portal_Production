<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerMaster.aspx.cs" Inherits="CEMS.WebView.CustomerMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>
    <%--<script src="Scripts/datepicker.js"></script>--%>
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />
    <asp:HiddenField runat="server" ID="hfCustomerID" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <section class="content" style="overflow-x: scroll">

        <!-- left column -->
        <div class="row">
            <div class="col-lg-12" style="margin: 20px 0;">

                <div class="col-lg-12">
                    <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblContactPerson" runat="server" Text="Customer Master" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="col-lg-2">
                    <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBack_Click" CssClass="btn btn-primary nextBtn btn-lg pull-Left" runat="server" />

                </div>
            </div>
        </div>


        <div class="col-lg-12" id="divCustomerInfo">



            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                        <asp:View runat="server" ID="ViewStep1">
                            <div class="row setup-content" id="step-1">

                                <div class="col-xs-12">
                                    <%--<div id="ctl00_ContentPlaceHolder1_upSOHeader">--%>
                                    <div id="upSoHeaer">

                                        <div class="box box-primary">


                                            <div class="box-header">
                                                <h3>General Information</h3>
                                                <asp:TextBox runat="server" ID="txtCustomerId" Text="0" Visible="false" />
                                            </div>

                                            <div class="box-body">


                                                <div class="box-body">


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Customer Name </label>
                                                            <asp:TextBox ID="txtCustomerName" runat="server" class="form-control" placeholder="Customer Name"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Alias</label>
                                                            <asp:TextBox ID="txtAlias" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                                        </div>

                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Alias 2</label>
                                                        <asp:TextBox ID="txtAlias2" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Segment 1</label>
                                                        <%--<asp:TextBox runat="server" ID="txtSegment1" class="form-control" placeholder="Segment 1"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlSegment1" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Segment 2</label>

                                                        <%-- <asp:TextBox runat="server" ID="txtSegment2" class="form-control" placeholder="Segment 2"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlSegment2" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Customer Group</label>
                                                        <%--<asp:TextBox runat="server" ID="txtAccountGroup" class="form-control" placeholder="Account Group"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlCustomerGroup" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>CPC Details</label>
                                                        <%--<asp:TextBox runat="server" ID="txtCPCDetails" class="form-control" placeholder="CPC Details"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlCPC" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Customer Type</label>

                                                        <%--<asp:TextBox runat="server" ID="txtCustomerType" class="form-control" placeholder="Customer Type"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlCustomerType" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Industry Type 1</label>
                                                        <%-- <asp:TextBox runat="server" ID="txtIndustryType1" class="form-control" placeholder="Industry Type 1"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlIndustry1" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Industry Type 2</label>
                                                        <%--<asp:TextBox runat="server" ID="txtIndustryType2" class="form-control" placeholder="Industry Type 2"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlIndustry2" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Industry Type 3</label>
                                                        <%--<asp:TextBox runat="server" ID="txtIndustryType3" class="form-control" placeholder="Industry Type 3"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlIndustry3" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Industry Type 4</label>
                                                        <%--<asp:TextBox runat="server" ID="txtIndustryType4" class="form-control" placeholder="Industry Type 4"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlIndustry4" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Industry Type 5</label>
                                                        <%--<asp:TextBox runat="server" ID="txtIndustryType5" class="form-control" placeholder="Industry Type 5"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlIndustry5" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>



                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Price Condition</label>
                                                        <asp:TextBox runat="server" ID="txtPriceCondition" class="form-control" placeholder="Price Condition"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="form-group">
                                                    &nbsp;
                                                       
                                                </div>
                                                <div class="form-group">
                                                    &nbsp;
                                                       
                                                </div>
                                                <div class="col-sm-12">
                                                    <asp:Button runat="server" ID="btnSave1" ValidationGroup="vgSubmit" OnClick="btnSave1_Click" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                                    <asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />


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
                                            <h3 class="box-title">Address Details</h3>
                                        </div>
                                        <!-- /.box-header -->
                                        <%--<div class="box-body">--%>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>User Name</label>
                                                <asp:TextBox ID="txtDistributor" runat="server" class="form-control" placeholder="Distributor" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Address 1</label>
                                                <asp:TextBox ID="txtAddress1" runat="server" class="form-control" placeholder="Address 1"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Address 2</label>
                                                <asp:TextBox ID="txtAddress2" runat="server" class="form-control" placeholder="Address 2"></asp:TextBox>
                                            </div>
                                        </div>

                                        <%--</div>--%>
                                    </div>
                                </div>
                                <div class="col-xs-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Location</label>
                                            <asp:TextBox ID="txtLocation" runat="server" class="form-control" placeholder="Location"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>State</label>

                                            <asp:DropDownList ID="ddlRegion" runat="server" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged"></asp:DropDownList>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>District</label>

                                            <asp:DropDownList ID="ddlDistrict" runat="server" class="form-control"></asp:DropDownList>

                                        </div>
                                    </div>

                                </div>
                                <div class="col-xs-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Sales Employee</label>
                                            <asp:TextBox ID="txtSalesEmployee" runat="server" class="form-control" placeholder="Sales Employee"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Receiving Point</label>
                                            <asp:TextBox ID="txtReceivingPoint" runat="server" class="form-control" placeholder="Receiving Point"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Unloading Point</label>
                                            <asp:TextBox ID="txtUnloadingPoint" runat="server" class="form-control" placeholder="Unloading Point"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>
                                <div class="col-xs-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Department Number</label>
                                            <asp:TextBox ID="txtDepartmentNo" runat="server" class="form-control" placeholder="Department Number"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Distributor Name</label>
                                            <asp:TextBox ID="txtDistributorName" runat="server" Enabled="false" class="form-control" placeholder="Receiving Point"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Customer SAP No</label>
                                            <asp:TextBox ID="txtCustomerSAPNo" runat="server" onkeypress="return onlyNumbers(this);" class="form-control" placeholder="Unloading Point"></asp:TextBox>

                                        </div>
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
                        </asp:View>
                        <asp:View runat="server" ID="ViewStep3">

                            <div class="row setup-content" id="step-3">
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
                                                        <label>Contact Person</label>
                                                     <%--   <asp:LinkButton runat="server" ID="lnkButton" Text="Create New Contact" OnClick="lnkButton_Click"></asp:LinkButton>--%>
                                                        <asp:TextBox ID="txtContactPerson" runat="server" class="form-control" placeholder="Contact Person" ></asp:TextBox>

                                                 <%-- <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetContactName"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtContactPerson"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>--%>

                          <%--                              <asp:DropDownList runat="server" ID="ddlContact"   class="form-control" ></asp:DropDownList>--%>

                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Email</label>
                                                        <asp:TextBox ID="txtEmail" runat="server" class="form-control" placeholder="Email"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Phone no</label>
                                                        <asp:TextBox ID="txtPhoneno" runat="server" class="form-control" placeholder="Phone no"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Mobile No. 2</label>
                                                        <asp:TextBox ID="txtMobileno" runat="server" class="form-control" placeholder="Mobile No. 2"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Land Line No.</label>
                                                        <asp:TextBox ID="txtLandLineNo" runat="server" class="form-control" placeholder="Land Line No."></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Key Decision Influncer Level</label>
                                                        <asp:TextBox ID="txtkey" runat="server" class="form-control" placeholder="Key Decision Influncer Level"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Designation</label>
                                                        <asp:TextBox ID="txtDesignation" runat="server" class="form-control" placeholder="Designation"></asp:TextBox>
                                                        <%-- <asp:DropDownList runat="server" ID="ddlDesignation" class="form-control"></asp:DropDownList>--%>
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
                                                <h3 class="box-title">Tax Data</h3>
                                            </div>
                                            <!-- /.box-header -->

                                            <div class="box-body">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>ECC No.</label>
                                                        <asp:TextBox ID="txtEccNo" runat="server" class="form-control" placeholder="ECC No"></asp:TextBox>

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
                                                        <label>
                                                            Excise range

                                                        </label>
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
                                                        <label>CST Number</label>
                                                        <asp:TextBox ID="txtCSTNumber" runat="server" class="form-control" placeholder="CST Number"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>VAT Number/LST</label>
                                                        <asp:TextBox ID="txtVATNumberOrLST" runat="server" class="form-control" placeholder="VAT Number/LST"></asp:TextBox>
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
                                                        <asp:TextBox ID="txtPanReferenceNo" runat="server" class="form-control" placeholder="PAN Reference No."></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="box-body">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>FSSAI License</label>
                                                            <asp:TextBox ID="txtFSSAILicense" runat="server" class="form-control" placeholder="FSSAI License"></asp:TextBox>
                                                        </div>
                                                    </div>



                                                    <div class="form-group col-sm-4">
                                                        <label>Valid From</label>
                                                        <div class="input-group">
                                                            <div class="input-group-addon">
                                                                <i class="fa fa-calendar"></i>
                                                            </div>
                                                            <asp:TextBox ID="txtValidfrom" runat="server" class="form-control" placeholder="Valid from" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-sm-4">
                                                        <label>Valid to</label>
                                                        <div class="input-group">
                                                            <div class="input-group-addon">
                                                                <i class="fa fa-calendar"></i>
                                                            </div>
                                                            <asp:TextBox ID="txtValidto" runat="server" class="form-control" placeholder="Valid To" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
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
                                                <h3 class="box-title">Bank Data</h3>
                                            </div>


                                            <div class="col-sm-4">
                                                <div class="form-group">

                                                    <label>Country</label>

                                                    <asp:DropDownList runat="server" ID="ddlCountry" class="form-control"></asp:DropDownList>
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
                                                    <label>Bank A/c No</label>
                                                    <asp:TextBox ID="txtBankAcNo" runat="server" class="form-control" placeholder="Bank A/c No"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Street Name</label>
                                                    <asp:TextBox ID="txtStreetName" runat="server" class="form-control" placeholder="Street Name"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>City</label>
                                                    <asp:TextBox ID="txtCity" runat="server" class="form-control" placeholder="City"></asp:TextBox>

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
                                                    <asp:TextBox ID="txtBatchExpiryPrint" runat="server" class="form-control" placeholder="Batch & Expiry Print"></asp:TextBox>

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

    <script>
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>



</asp:Content>


