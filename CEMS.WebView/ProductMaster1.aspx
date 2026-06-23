<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="ProductMaster1.aspx.cs" Inherits="CEMS.WebView.ProductMaster1" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <asp:HiddenField runat="server" ID="hfProductId" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div role="form" class="forms-title">

                        <header class="panel-heading">
                            Basic Data
                            <span class="tools pull-right">
                                <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />
                                <%-- </div>--%>
                            </span>
                        </header>

                        <asp:TextBox runat="server" ID="txtProductId" Text="0" Visible="false" />

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material code</label>
                                        <asp:TextBox ID="txtMaterialcode" runat="server" class="form-control" placeholder="Material code"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RqfldMaterialCode" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtMaterialcode" runat="server" ValidationGroup="vgSubmit" />

                                    </div>
                                </div>


                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Description</label>
                                        <asp:TextBox ID="txtMaterialDescription" runat="server" class="form-control" placeholder="Material Description"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RqfldMatrerialDesc" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtMaterialDescription" runat="server" ValidationGroup="vgSubmit" />
                                    </div>

                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>For Printing on Invoice</label>

                                        <asp:TextBox runat="server" ID="txtForPrintingonInvoice" class="form-control" placeholder="For Printing on Invoice"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rqfldPrintInvoice" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtForPrintingonInvoice" runat="server" ValidationGroup="vgSubmit" />
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Actual Product Code</label>

                                        <asp:TextBox runat="server" ID="txtActualProductCode" class="form-control" placeholder="Actual Product Code"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Original Nomenclature of the Product</label>

                                        <asp:TextBox runat="server" ID="txtOriginalNomenclatureoftheProduct" class="form-control" placeholder="Original Nomenclature of the Product"></asp:TextBox>
                                    </div>
                                </div>


                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Division </label>

                                        <asp:DropDownList ID="ddlDivision" runat="server" class="form-control"></asp:DropDownList>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="ddlDivision" InitialValue="0" runat="server" ValidationGroup="vgSubmit" />


                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Sales Org</label>

                                        <asp:DropDownList ID="ddlSalesOrg" runat="server" class="form-control"></asp:DropDownList>


                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Dist Channel</label>
                                        <asp:DropDownList ID="ddlDistChannel" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                            </div>
                            <%--    <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>State Assignment</label>
                                        <asp:DropDownList ID="ddlStateID" runat="server" class="form-control"></asp:DropDownList>
                                       
                                    </div>
                                </div>
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                </div>
                            </div>--%>
                        </div>

                        <header class="panel-heading">
                            Tax Data
                        </header>

                        <div class="panel-body">
                            <div class="row">
                                <%--<div class="col-md-3">
                                    <div class="form-group">
                                        <label>Tax Data/VAT %</label>
                                        <asp:TextBox ID="txtTaxDataVAT" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="Tax Data/VAT %"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>MRP Abatement %</label>
                                        <asp:TextBox ID="txtMRPAbatement" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="MRP Abatement %"></asp:TextBox>
                                    </div>
                                </div>

                                <div--% class="col-md-3">
                                    <div class="form-group">
                                        <label>ED %</label>
                                        <asp:TextBox ID="txtED" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="ED %"></asp:TextBox>
                                    </div>
                                </div--%>
                                  <div class="col-md-3">
                                    <div class="form-group">
                                        <label>GST Type</label>
                                      <asp:DropDownList ID="ddlGSTType" runat="server" class="form-control">
                                          <asp:ListItem Value="0">Select</asp:ListItem>
                                          <asp:ListItem Value="1">Taxable</asp:ListItem>
                                          <asp:ListItem Value="2">Exempted</asp:ListItem>
                                          <asp:ListItem Value="3">Zero Rated GST</asp:ListItem>
                                      </asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Tarriff Classification</label>
                                        <asp:TextBox ID="txtMaterialTarriffClassification" runat="server" class="form-control" placeholder="Material Tarriff Classification"></asp:TextBox>
                                    </div>
                                </div>
                          
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Brand</label>
                                        <asp:TextBox ID="txtBrand" runat="server" class="form-control" placeholder="Brand"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">

                                        <label>MRP / Non-MRP</label>

                                        <asp:DropDownList ID="ddlCommissionGroup" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                </div>
                            </div>
                        </div>

                        <header class="panel-heading">
                            Material Groups
                        </header>

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group</label>

                                        <asp:DropDownList ID="ddlMaterialGroup" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group 1</label>
                                        <asp:DropDownList ID="ddlMaterialGroup1" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group 2</label>
                                        <asp:DropDownList ID="ddlMaterialGroup2" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group 3</label>
                                        <asp:DropDownList ID="ddlMaterialGroup3" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group 4</label>
                                        <asp:DropDownList ID="ddlMaterialGroup4" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Group 5</label>
                                        <asp:DropDownList ID="ddlMaterialGroup5" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>



                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Material Freight Group</label>
                                        <asp:DropDownList ID="ddlMaterialFreightGroup" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>
                                <div class="col-md-3">
                                </div>
                            </div>
                        </div>

                        <header class="panel-heading">
                            Unit Of Measures
                        </header>

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Base UOM </label>
                                        <asp:DropDownList ID="ddlBaseUOM" runat="server" class="form-control"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="refldbaseuom" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="ddlBaseUOM" InitialValue="0" runat="server" ValidationGroup="vgSubmit" />
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Sales Unit</label>
                                        <asp:DropDownList ID="ddlSalesUnit" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>
                                            Sales Unit Qty ( Kg ) / Sales Unit

                                        </label>

                                        <asp:TextBox ID="txtAltUOM2" runat="server" onkeypress="return ValDigit(this);" class="form-control" placeholder=" SalesUnit"></asp:TextBox>
                                    </div>
                                </div>
                            </div>


                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>SalesUnit 2</label>
                                        <asp:DropDownList ID="ddlSalesUnittwo" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Sales Unit 2 Qty ( Kg )/SalesUnit 2</label>
                                        <asp:TextBox ID="txtAltUOM4" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="Sales Unit 2 Qty "></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                        </div>
                        <div>
                        </div>

                        <header class="panel-heading">
                            Weights
                        </header>

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">

                                        <label>Weight Unit</label>

                                        <asp:DropDownList ID="ddlWeightUnit" runat="server" class="form-control"></asp:DropDownList>


                                    </div>

                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">

                                        <label>Gross Weight</label>
                                        <asp:TextBox ID="txtGrossWeight" runat="server" class="form-control" onkeypress="return ValDigit(this);" placeholder="Gross Weight"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label>Net Weight</label>
                                        <asp:TextBox ID="txtNetWeight" runat="server" class="form-control" onkeypress="return ValDigit(this);" placeholder="Net Weight"></asp:TextBox>

                                    </div>
                                </div>



                                <div class="col-md-3">
                                </div>
                            </div>
                            <span class="tools pull-right">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                            </span>



                        </div>

                    </div>

                </section>
            </div>
        </div>
    </div>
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
    </script>
</asp:Content>
