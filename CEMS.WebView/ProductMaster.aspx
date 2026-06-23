<%@ Page Title="Product Management" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="CEMS.WebView.ProductMaster" CodeBehind="ProductMaster.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
  
   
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField runat="server" ID="hfProductID" />

    <section class="content" style="overflow-x: scroll">

        <!-- left column -->
        <div class="row">
            <div class="col-lg-12" style="margin: 20px 0;">
                
                <div class="col-lg-2">
                    <asp:Button ID="btnBACK" Text=" Back " OnClick="btnBack_Click" CssClass="btn btn-primary nextBtn btn-lg pull-Left"  runat="server"  />

                </div>
            </div>
        </div>


        <div class="col-lg-12" id="divProductInfo">


            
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
                                        <h3>Basic Data </h3>
                                        <asp:TextBox runat="server" ID="txtProductId" Text="0" Visible="true"  />
                                    </div>

                                    <div class="box-body">


                                        <div class="box-body">


                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Material code</label>
                                                    <asp:TextBox ID="txtMaterialcode" runat="server" class="form-control" placeholder="Material code" OnTextChanged="txtMaterialcode_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                     <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtMaterialcode"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                </div>
                                            </div>


                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Material Description</label>
                                                    <asp:TextBox ID="txtMaterialDescription" runat="server" class="form-control" placeholder="Material Description"></asp:TextBox>
                                                </div>

                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>For Printing on Invoice</label>

                                                <asp:TextBox runat="server" ID="txtForPrintingonInvoice" class="form-control" placeholder="For Printing on Invoice"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Actual Product Code</label>

                                                <asp:TextBox runat="server" ID="txtActualProductCode" class="form-control" placeholder="Actual Product Code"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Original Nomenclature of the Product</label>

                                                <asp:TextBox runat="server" ID="txtOriginalNomenclatureoftheProduct" class="form-control" placeholder="Original Nomenclature of the Product"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Division </label>

                                                <asp:TextBox runat="server" ID="txtDivision" class="form-control" placeholder="Division "></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Sales Org</label>

                                                <asp:TextBox runat="server" ID="txtSlaesOrg" class="form-control" placeholder="Slaes Org"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Dist Channel</label>
                                                <asp:TextBox runat="server" ID="txtDistrChannel" class="form-control" placeholder="Distr Channel"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Sales Unit</label>
                                                <asp:TextBox runat="server" ID="txtSalesUnit" class="form-control" placeholder="Sales Unit"></asp:TextBox>
                                            </div>
                                        </div>
                                           <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>StateID</label>
                                                <asp:TextBox runat="server" ID="txtStateID" class="form-control" placeholder="StateID"></asp:TextBox>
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
                                    <h3 class="box-title">Attribute 1</h3>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Production Lead Time</label>
                                            <asp:TextBox ID="txtProductionLeadTime" runat="server" class="form-control" placeholder="Production Lead Time"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Batch Management</label>
                                            <asp:TextBox ID="txtBatchManagement" runat="server" class="form-control" placeholder="Batch Management"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>GR processing time</label>
                                            <asp:TextBox ID="txtGRprocessingtime" runat="server" class="form-control" placeholder="GR processing time"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Safety Stock Required</label>
                                            <asp:TextBox ID="txtSafetyStockRequired" runat="server" class="form-control" placeholder="Safety Stock Required"></asp:TextBox>
                                        </div>
                                    </div>


                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Minimum Shelf Life</label>
                                            <asp:TextBox ID="txtMinimumShelfLife" runat="server" class="form-control" placeholder="Minimum Shelf Life"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Total Shelf Life in Number of Days</label>
                                            <asp:TextBox ID="txtTotalShelfLifeinNumberofDays" runat="server" class="form-control" placeholder="Total Shelf Life in Number of Days"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Valuation Class</label>
                                            <asp:TextBox ID="txtValuationClass" runat="server" class="form-control" placeholder="Valuation Class"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Storage condition</label>
                                            <asp:TextBox ID="txtStoragecondition" runat="server" class="form-control" placeholder="Storage condition"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="form-group">
                                        &nbsp;
                               
                                    </div>
                                    <div class="col-sm-12">
                                        <asp:Button runat="server" ID="btnSave2" ValidationGroup="vgSubmit" OnClick="btnSave2_Click" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                        <asp:Button runat="server" ID="btnNextStep2"  OnClick="btnNextStep2_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                        <asp:Button runat="server" ID="btnBackStep2"  OnClick="btnBackStep2_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                       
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
                                        <h3 class="box-title">Attribute 2</h3>
                                    </div>
                             
                                    <div class="box-body">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Tax Data/VAT</label>
                                                <asp:TextBox ID="txtTaxDataVAT" runat="server" class="form-control" placeholder="Tax Data/VAT"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>MRP Abatement %</label>
                                                <asp:TextBox ID="txtMRPAbatement" runat="server" class="form-control" placeholder="MRP Abatement %"></asp:TextBox>
                                            </div>
                                        </div>

                                          <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>ED %</label>
                                                <asp:TextBox ID="txtED" runat="server" class="form-control" placeholder="ED %"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Tarriff Classification</label>
                                                <asp:TextBox ID="txtMaterialTarriffClassification" runat="server" class="form-control" placeholder="Material Tarriff Classification"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Brand</label>
                                                <asp:TextBox ID="txtBrand" runat="server" class="form-control" placeholder="Brand"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Commission Group</label>
                                                <asp:TextBox ID="txtCommissionGroup" runat="server" class="form-control" placeholder="Commission Group"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group">
                                            &nbsp;
                               
                                        </div>
                                        <div class="col-sm-12">
                                            <asp:Button runat="server" ID="btnSave3" OnClick="btnSave3_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnNextStep3"  OnClick="btnNextStep3_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnBackStep3"  OnClick="btnBackStep3_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            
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
                                        <h3 class="box-title">Material Groups</h3>
                                    </div>
                                    <!-- /.box-header -->
                                    <div class="box-body">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group</label>
                                                <asp:TextBox ID="txtMaterialGroup" runat="server" class="form-control" placeholder="Material Group"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group 1</label>
                                                <asp:TextBox ID="txtMaterialGroup1" runat="server" class="form-control" placeholder="Material Group 1"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group 2</label>
                                                <asp:TextBox ID="txtMaterialGroup2" runat="server" class="form-control" placeholder="Material Group 2"></asp:TextBox>
                                            </div>
                                        </div>

                                          <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group 3</label>
                                                <asp:TextBox ID="txtMaterialGroup3" runat="server" class="form-control" placeholder="Material Group 3"></asp:TextBox>
                                            </div>
                                        </div>

                                          <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group 4</label>
                                                <asp:TextBox ID="txtMaterialGroup4" runat="server" class="form-control" placeholder="Material Group 4"></asp:TextBox>
                                            </div>
                                        </div>

                                          <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Group 5</label>
                                                <asp:TextBox ID="txtMaterialGroup5" runat="server" class="form-control" placeholder="Material Group 5"></asp:TextBox>
                                            </div>
                                        </div>

                                          <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Material Freight Group</label>
                                                <asp:TextBox ID="txtMaterialFreightGroup" runat="server" class="form-control" placeholder="Material Freight Group"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="form-group">
                                            &nbsp;
                               
                                        </div>
                                        <div class="col-sm-12">
                                            <asp:Button runat="server" ID="btnSave4" OnClick="btnSave4_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnNextStep4"  OnClick="btnNextStep4_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnBackStep4"  OnClick="btnBackStep4_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            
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
                                        <h3 class="box-title">Unit Of Measures</h3>
                                    </div>
                                 

                                    <div class="box-body">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Base UOM </label>
                                                <asp:DropDownList ID="ddlBaseUOM" runat="server" class="form-control"></asp:DropDownList>

                                            </div>
                                        </div>



                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Sales Unit</label>
                                                <asp:DropDownList ID="ddlSalesUnit" runat="server" class="form-control"></asp:DropDownList>
                                               <%-- <asp:TextBox ID="txtAltUOM1" runat="server" class="form-control" placeholder="AltUOM1"></asp:TextBox>--%>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>
                                                    Sales Unit Qty   

                                                </label>
                                               <%-- <asp:DropDownList ID="ddlSalesUnitQty" runat="server" class="form-control"></asp:DropDownList>--%>
                                                <asp:TextBox ID="txtAltUOM2" runat="server" class="form-control" placeholder=" SalesUnit"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>AltUOM3</label>
                                                <asp:TextBox ID="txtAltUOM3" runat="server" class="form-control" placeholder="AltUOM3"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>AltUOM4</label>
                                                <asp:TextBox ID="txtAltUOM4" runat="server" class="form-control" placeholder="AltUOM4"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>AltUOM5</label>
                                                <asp:TextBox ID="txtAltUOM5" runat="server" class="form-control" placeholder="AltUOM5"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>AltUOM6</label>
                                                <asp:TextBox ID="txtAltUOM6" runat="server" class="form-control" placeholder="AltUOM6"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="form-group">
                                            &nbsp;
                               
                                        </div>
                                        <div class="col-sm-12">
                                            <asp:Button runat="server" ID="btnSave5" OnClick="btnSave5_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnNextStep5"  OnClick="btnNextStep5_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            <asp:Button runat="server" ID="btnBackStep5"  OnClick="btnBackStep5_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            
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
                                        <h3 class="box-title">Weights</h3>
                                    </div>
                                    <!-- /.box-header -->

                                    <div class="box-body">
                                        <div class="col-sm-4">
                                            <div class="form-group">

                                                <label>Weight Unit</label>

                                                 <asp:TextBox ID="txtWeightUnit" runat="server" class="form-control" placeholder="Weight Unit"></asp:TextBox>
                                            </div>

                                        </div>




                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Gross Weight</label>
                                                <asp:TextBox ID="txtGrossWeight" runat="server" class="form-control" placeholder="Gross Weight"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Net Weight</label>
                                                <asp:TextBox ID="txtNetWeight" runat="server" class="form-control" placeholder="Net Weight"></asp:TextBox>

                                            </div>
                                        </div>


                                        <div class="form-group">
                                            &nbsp;
                               
                                        </div>


                                        <div class="col-sm-12">
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-success btn-lg pull-right"  />
                                           <%-- <asp:Button runat="server" ID="btnSave6" OnClick="btnSave6_Click" ValidationGroup="vgSubmit" Text="Save" CssClass="btn btn-success btn-lg pull-right" />--%>
                                            <%--<asp:Button runat="server" ID="btnNextStep6"  OnClick="btnNextStep6_Click" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />--%>
                                            <asp:Button runat="server" ID="btnBackStep6"  OnClick="btnBackStep6_Click" Text="Back" CssClass="btn btn-primary nextBtn btn-lg pull-right" />
                                            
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


    
  

</asp:Content>


