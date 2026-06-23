<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ProductList.aspx.cs" Inherits="CEMS.WebView.ProductList" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
     <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
 
            <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
    <%--<section>--%>
     <div class="wrapper" style="overflow-x: scroll">
    <div class="row">
            	<div class="col-md-12">
                	<section class="panel">
                        <header class="panel-heading">
         
             <span class="tools pull-right">
       <%-- <div class="row">--%>
           <%-- <div class="col-lg-12" style="margin: 20px 0;">--%>
                    <%--<div class="col-lg-2">--%>
                        <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                   <%-- </div>--%>
                    <%--<div class="col-lg-2">--%>
                        <asp:Button ID="Button2" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                    <%--</div>--%>
                    <%--<div class="col-lg-2">--%>
                        <asp:Button ID="Button3" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />
                   <asp:Button ID="btnDownloadExcel" Text="Download Excel" OnClick="btnDownloadExcel_Click" runat="server" CssClass="btn btn-primary" Visible="false" />
                    <%--</div>--%>            
            <%--</div>--%>
		<%--</div>--%>
                 </span>
                            <br />
               </header>
        <%--<div class="row">--%>

            <%--<div class="col-xs-12">--%>
                <div class="panel-body">
                    <div class="adv-table">
                        <div class="checkbox">

                        </div>
                        <asp:GridView runat="server"  OnRowDataBound="gv_RowDataBound" OnRowCommand="gvProduct_RowCommand"  UseAccessibleHeader="true" CssClass="table table-striped table-bordered" ID="gvProduct" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                            <Columns>
                                <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">

                                    <ItemTemplate>
                                        <div class="GridCheckBox">
                                            <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                <asp:TemplateField ItemStyle-Width="40px">
                                                
                                                <HeaderTemplate>
                                                    <asp:CheckBox  onclick="selectall(this);" ID="chkboxSelectAll"  runat="server" />
                                                </HeaderTemplate> 
                                                                                                
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>


                               
                                 

                                        <asp:TemplateField HeaderText="Material code" AccessibleHeaderText="Material code" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="Materialcode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                <asp:TemplateField HeaderText="Material Description" AccessibleHeaderText="CustomerName">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMaterialDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--<asp:TemplateField HeaderText="For Printing on Invoice DE" AccessibleHeaderText="For Printing on Invoice DE">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblFor Printing on Invoice DE" Text='<%#DataBinder.Eval(Container.DataItem,"ForPrintingonInvoiceDE") %>'></asp:Label>

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actual Product Code" AccessibleHeaderText="Actual Product Code">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblActualProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ActualProductCode") %>'></asp:Label>

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Original Nomenclature of the Product" AccessibleHeaderText="Original Nomenclature of the Product">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblOriginalNomenclatureoftheProduct" Text='<%#DataBinder.Eval(Container.DataItem,"OriginalNomenclatureoftheProduct") %>'></asp:Label>

                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Division " AccessibleHeaderText="Division ">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDivision " Text='<%#DataBinder.Eval(Container.DataItem,"Division") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Slaes Org" AccessibleHeaderText="Slaes Org">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSlaesOrg" Text='<%#DataBinder.Eval(Container.DataItem,"SlaesOrg") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Distr Channel" AccessibleHeaderText="CustomerType">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDistrChannel" Text='<%#DataBinder.Eval(Container.DataItem,"DistrChannel") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Sales Unit" AccessibleHeaderText="Sales Unit">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSalesUnit" Text='<%#DataBinder.Eval(Container.DataItem,"SalesUnit") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Production Lead Time" AccessibleHeaderText="Production Lead Time">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblProductionLeadTime" Text='<%#DataBinder.Eval(Container.DataItem,"ProductionLeadTime") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Batch Management" AccessibleHeaderText="Batch Management">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBatchManagement" Text='<%#DataBinder.Eval(Container.DataItem,"BatchManagement") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="GR processing time" AccessibleHeaderText="GR processing time">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGRprocessingtime" Text='<%#DataBinder.Eval(Container.DataItem,"GRprocessingtime") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Safety Stock Required" AccessibleHeaderText="Safety Stock Required">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSafetyStockRequired" Text='<%#DataBinder.Eval(Container.DataItem,"SafetyStockRequired") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="PriceCondition" AccessibleHeaderText="PriceCondition">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPriceCondition" Text='<%#DataBinder.Eval(Container.DataItem,"PriceCondition") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                <asp:TemplateField HeaderText="Minimum Shelf Life" AccessibleHeaderText="Minimum Shelf Life">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMinimumShelfLife" Text='<%#DataBinder.Eval(Container.DataItem,"MinimumShelfLife") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>



                                <asp:TemplateField HeaderText="Total Shelf Life in Number of Days" AccessibleHeaderText="Total Shelf Life in Number of Days">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTotalShelfLifeinNumberofDays" Text='<%#DataBinder.Eval(Container.DataItem,"TotalShelf") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <%-- <asp:TemplateField HeaderText="Valuation Class" AccessibleHeaderText="Valuation Class">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblValuationClass" Text='<%#DataBinder.Eval(Container.DataItem,"ValuationClass") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                               <%-- <asp:TemplateField HeaderText="Storage condition" AccessibleHeaderText="Storage condition">
                                    <ItemTemplate>
                                       
                                        <asp:Label runat="server" ID="lblStorage condition" Text='<%#DataBinder.Eval(Container.DataItem,"Storagecondition") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                <%--  <asp:TemplateField HeaderText="Tax Data/VAT" AccessibleHeaderText="Tax Data/VAT">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTaxDataVAT" Text='<%#DataBinder.Eval(Container.DataItem,"TaxDataVAT") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="MRP Abatement" AccessibleHeaderText="MRP Abatement">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMRPAbatement" Text='<%#DataBinder.Eval(Container.DataItem,"MRPAbatement") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    


                                        <asp:TemplateField HeaderText="Material Tarriff Classification" AccessibleHeaderText="Material Tarriff Classification">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialTarriffClassification" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialTarriff") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Division" Visible="false" AccessibleHeaderText="Division">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Visible="false" ID="lblDivision" Text='<%#DataBinder.Eval(Container.DataItem,"Division") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                               
                                 <asp:TemplateField HeaderText="Brand" AccessibleHeaderText="Brand">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBrand" Text='<%#DataBinder.Eval(Container.DataItem,"Brand") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                  <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM ">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                             <%--   <asp:TemplateField HeaderText="Commission Group" AccessibleHeaderText="Commission Group">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCommissionGroup" Text='<%#DataBinder.Eval(Container.DataItem,"CommissionGroup") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Material Group" AccessibleHeaderText="Material Group">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMaterialGroup" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>


                                <%--  <asp:TemplateField HeaderText="Material Group 1" AccessibleHeaderText="Material Group 1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialGroup1" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Material Group 2" AccessibleHeaderText="Material Group 2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialGroup2" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Material Group 3" AccessibleHeaderText="Material Group 3">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialGroup3" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup3") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Material Group 4" AccessibleHeaderText="Material Group 4">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialGroup4" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Material Group 5" AccessibleHeaderText="Material Group 5">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialGroup5" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialGroup5") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Material Freight Group" AccessibleHeaderText="Material Freight Group">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMaterialFreightGroup" Text='<%#DataBinder.Eval(Container.DataItem,"MaterialFreightGroup") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ExciseRegNo" AccessibleHeaderText="ExciseRegNo">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciseRegNo" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseRegNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM ">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOM") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM1" AccessibleHeaderText="AltUOM1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM1" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM2" AccessibleHeaderText="AltUOM2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM2" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM3" AccessibleHeaderText="AltUOM3">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM3" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM3") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM4" AccessibleHeaderText="AltUOM4">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM4" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM5" AccessibleHeaderText="AltUOM5">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM5" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM5") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="AltUOM6" AccessibleHeaderText="AltUOM6">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAltUOM6" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM6") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Weight Unit" AccessibleHeaderText="Weight Unit">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblWeightUnit" Text='<%#DataBinder.Eval(Container.DataItem,"WeightUnit") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Gross Weight" AccessibleHeaderText="Gross Weight">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGrossWeight" Text='<%#DataBinder.Eval(Container.DataItem,"GrossWeight") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Net Weight" AccessibleHeaderText="Net Weight">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblNetWeight" Text='<%#DataBinder.Eval(Container.DataItem,"NetWeight") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Valid To" AccessibleHeaderText="Valid To">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblValidTo" Text='<%#DataBinder.Eval(Container.DataItem,"ValidTo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                              <%--  <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                    <ItemTemplate>
                                      <%--  <asp:HyperLink NavigateUrl="#" runat="server"  ID="lnkEdit" Text="Edit" /> -
                                          <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ItemID") %>' runat="server" CausesValidation="false"  ID="lnkEdit" Text="Edit" /> 
                                    </ItemTemplate>
                                </asp:TemplateField>


                                 <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">

                                    <ItemTemplate>
                                        <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("ItemID") %>' runat="server" CausesValidation="false"  ID="lnkView" Text="View" /> 
                                        <%--<asp:HyperLink NavigateUrl="#" runat="server" ID="lnkView" Text="View" /> 
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                    <ItemTemplate>
                                      
                                          <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                       <%-- <asp:Label runat="server" ID="hdnProductID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>--%>
                                         <asp:Label runat="server" ID="lblProductID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>




                                 <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                    <ItemTemplate>
                                        <asp:HyperLink NavigateUrl="#" runat="server"  ID="lnkEdit" Text="Edit" /> 
                                    </ItemTemplate>
                                </asp:TemplateField>


                                 <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">

                                    <ItemTemplate>
                                        <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("ItemID") %>' runat="server" CausesValidation="false"  ID="lnkView" Text="View" /> 
                                    </ItemTemplate>
                                </asp:TemplateField>


                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            <%--</div>--%>
        <%--</div>--%>
    </section>
</div>
        </div>
         </div>



    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvProduct").dataTable();
            //$("#example1").dataTable();
            $('#gvCustomer').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvProduct').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




    </script>
  

</asp:Content>
