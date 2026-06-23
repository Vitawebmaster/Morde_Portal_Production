<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="RSForecastReport.aspx.cs" Inherits="CEMS.WebView.RSForecastReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />

    <script src="js/RSForecastReport1.js"></script>

    <link href="CSS/MainFonts.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField runat="server" ID="hfProductDivision" />
    <asp:HiddenField runat="server" ID="hfProductDescriptionID" />
    <asp:HiddenField runat="server" ID="hfRegionID" />
    <asp:HiddenField runat="server" ID="hfStateID" />
    <asp:HiddenField runat="server" ID="hfLocationID" />
    <asp:HiddenField runat="server" ID="hfDistributorID" />
    <asp:HiddenField runat="server" ID="hfDesignationID" />
    <asp:HiddenField runat="server" ID="hfEmployeeID" />
    <asp:HiddenField runat="server" ID="hfUserID" />
    <asp:HiddenField runat="server" ID="hfCookieDesignationID" />
    <asp:HiddenField runat="server" ID="hfCookieUserName" />
    <asp:HiddenField runat="server" ID="hfCookieUserID" />
    <asp:HiddenField runat="server" ID="hfDocumentType" />
    <asp:HiddenField runat="server" ID="hfFromDate" />
    <asp:HiddenField runat="server" ID="hfTodate" />

    <asp:HiddenField runat="server" ID="hfFromYearId" />
    <asp:HiddenField runat="server" ID="hfToYearId" />

    <asp:HiddenField runat="server" ID="hfchkboxRegion" />
    <asp:HiddenField runat="server" ID="hfchkboxASM" />
    <asp:HiddenField runat="server" ID="hfchkboxSe_SSE" />
    <asp:HiddenField runat="server" ID="hfchkboxState" />
    <asp:HiddenField runat="server" ID="hfchkboxLocation" />
    <asp:HiddenField runat="server" ID="hfchkboxDistributorName" />
    <asp:HiddenField runat="server" ID="hfchkboxProductDivision" />
    <asp:HiddenField runat="server" ID="hfchkboxDescription" />
    <asp:HiddenField runat="server" ID="hfFromMonthId" />
    <asp:HiddenField runat="server" ID="hfToMonthId" />
    <asp:HiddenField runat="server" ID="hfForecastID" />

    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">                        
                        <header class="panel-heading">
                            RSForecast Header Section 
                            <span class="tools pull-right">
                                <a class="fa fa-chevron-down" href="javascript:;"></a>
                            </span>
                            <br />
                        </header>
                        <div class="panel-body">
                            <%--    <div class="RowFltrHld">--%>

                            <%--     <div class="RowFltrHld">
                            <div class="RowFtlrLbl">Target Name (*)</div>
                            <div class="RowFtlrDrpHld">
                                <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropdocumentType">
                                    <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="productdivision" id="spandocumentType">Select</span>
                                    <div class="drpDownHld">
                                        <ul id="uldocumentType" class="uldrpHld uldocumentTypeID" data-label="spandocumentType" data-hiddenfld="hfProductDivision">
                                            <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="1">National Target</li>
                                            <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="2">ASM Target</li>
                                            <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="3">Distributor Target</li>
                                            <%-- <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="4">Primary Goods Receipts</li>
                                            <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="5">Primary Invoice</li>--%>
                            <%--  </ul>

                                    </div>
                                </div>
                            </div>

                        </div>--%>

                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Forecast Name (*)</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropTargetName">
                                        <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="Target" id="spanForecastName">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulForecastName" class="uldrpHld uldocumentTypeID3" data-label="spanForecastName" data-hiddenfld="hfForecastID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Product Division</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropProductDivision">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="productdivision" id="spanProductDivision">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulProductDivison" class="uldrpHld ulFilterHld" data-label="spanProductDivision" data-hiddenfld="hfProductDivision">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <%--       </div>--%>

                            <%--  </div>--%>
                            <%--    <div class="RowFltrHld">--%>

                            <div class="RowFltrHld">

                                <div class="RowFtlrLbl">Product Description</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropProductDescription">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="productdescription" id="spanProductDescription">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulProductDescription" class="uldrpHld ulFilterHld" data-label="spanProductDescription" data-hiddenfld="hfProductDescriptionID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="RowFltrHld">

                                <div class="RowFtlrLbl" id="divdesignation">Designation</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropDesignation">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="designation" id="spanDesignation" runat="server">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulDesignation" class="uldrpHld ulFilterHld" data-label="spanDesignation" data-hiddenfld="hfDesignationID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>


                            </div>


                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Region</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropRegion">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="region" id="spanRegion">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulRegion" class="uldrpHld ulFilterHld" data-label="spanRegion" data-hiddenfld="hfRegionID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">

                                <div class="RowFtlrLbl">Employee Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropEmployee">
                                        <span class="drpClkToOpn FltrTypeDrpHld disableClk" data-name="employee" id="spanEmployee" runat="server">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulEmployee" class="uldrpHld ulFilterHld" data-label="spanEmployee" data-hiddenfld="hfEmployeeID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>



                            </div>



                            <div class="RowFltrHld">


                                <div class="RowFtlrLbl">State</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropState">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="State" id="spanState">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulState" class="uldrpHld ulFilterHld" data-label="spanState" data-hiddenfld="hfStateID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">

                                <div class="RowFtlrLbl">User Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropUser">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="username" id="spanUser">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulUser" class="uldrpHld ulFilterHld" data-label="spanUser" data-hiddenfld="hfUserID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>



                            </div>




                            <div class="RowFltrHld">

                                <div class="RowFtlrLbl">Location</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropLocation">
                                        <span class="drpClkToOpn FltrTypeDrpHld disableClk" data-name="location" id="spanLocation">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulLocation" class="uldrpHld ulFilterHld" data-label="spanLocation" data-hiddenfld="hfLocationID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Distributor Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropDistributor">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="dealers" id="spanDistributor">Select</span>
                                        <div class="drpDownHld" style="width: 200px;">
                                            <ul id="ulDistributor" class="uldrpHld ulFilterHld" data-label="spanDistributor" data-hiddenfld="hfDistributorID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>


                            </div>







                            <div class="row">
                                <div class="col-lg-12">


                                    <div class="RowFltrHld">
                                        <div class="RowFtlrLbl">From Month</div>
                                        <div class="RowFtlrDrpHld">
                                            <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropFromMonth">
                                                <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="month" id="spanFromMonth">Select</span>
                                                <div class="drpDownHld" style="width: 200px;">
                                                    <ul id="ulFromMonth" class="uldrpHld uldocumentTypeID1" data-label="spanFromMonth" data-hiddenfld="hfFromMonthId">
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="RowFltrHld">
                                        <div class="RowFtlrLbl">From Year</div>
                                        <div class="RowFtlrDrpHld">
                                            <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropFromYear">
                                                <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="Year" id="spanFromYear">Select</span>
                                                <div class="drpDownHld" style="width: 200px;">
                                                    <ul id="ulFromYear" class="uldrpHld uldocumentTypeYear1" data-label="spanFromYear" data-hiddenfld="hfFromYearId">
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="RowFltrHld">
                                        <div class="RowFtlrLbl">To Month</div>
                                        <div class="RowFtlrDrpHld">
                                            <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropToMonth">
                                                <span class="drpClkToOpn FltrDocTypeDrpHld disableClk" data-name="month" id="spanToMonth">Select</span>
                                                <%--<div class="drpDownHld" style="width: 200px;">
                                                <ul id="ulToMonth" class="uldrpHld uldocumentTypeID2" data-label="spanToMonth" data-hiddenfld="hfToMonthId">
                                                </ul>
                                            </div>--%>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="RowFltrHld">
                                        <div class="RowFtlrLbl">To Year</div>
                                        <div class="RowFtlrDrpHld">
                                            <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropToYear">
                                                <span class="drpClkToOpn FltrDocTypeDrpHld disableClk" data-name="Year" id="spanToYear">Select</span>
                                                <div class="drpDownHld" style="width: 200px;">
                                                    <ul id="ulToYear" class="uldrpHld uldocumentTypeYear2" data-label="spanToYear" data-hiddenfld="hfToYearId">
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <%--  <div class="col-lg-1 pull-left">
                                    <br />
                                    <div class="btnSearch btn btn-primary pull-right" onclick="Seacrh();">Search</div>
                                </div>--%>
                                </div>

                            </div>
                            <%--------------------------------------------------------------print report----------------------------------------------------------------------------%>
                            <div class="col-lg-12">
                                <div class="row">


                                    <div class="col-lg-2">

                                        <input type="checkbox" id="chkregion" value="Region" name="Region" />Region
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkASM" value="ASM" name="ASM" />ASM
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkSe_SSE" value="SE_SSE" name="SE_SSE" />SE_SSE
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkState" value="State" name="State" />State
                                    </div>
                                </div>

                                <br />

                                <div class="row">
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkLocation" value="Location" name="Location" />Location
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkDistributorName" value="DistributorName" name="DistributorName" />Distributor Name
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkProductDivision" value="ProductDivision" name="ProductDivision" />Product Division
                                    </div>
                                    <div class="col-lg-2">
                                        <input type="checkbox" id="chkDescription" value="Product Description" name="Product Description" />Product Description
                                    </div>
                                    <div class="col-lg-2">
                                        <div class="btnSearch btn btn-primary" onclick="View();">View</div>
                                    <%--</div>
                                    <div class="col-lg-1">--%>
                                        <div class="btnSearch btn btn-primary pull-right"  onclick="Clear();">Clear</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <header class="panel-heading" id="panel">
                            Drilled Down By :
                        </header>
                       
                        <div class="row">
                            <div class="col-md-12">

                                <div id="GridRecord" style="overflow-x: scroll;"></div>

                            </div>

                        </div>

                    </div>
                </div>
            </div>
        </div>
        <%--------------------------------------------------------------print report----------------------------------------------------------------------------%>


        <%--------------------------------------------------------------print report----------------------------------------------------------------------------%>
        <div class="row" id="divPrint">
            <div class="col-md-12">
                <section class="panel">
                    <div class="panel-body">
                        <div class="adv-table">

                            <div>

                                <%--  <div class="col-lg-12">
                                 
                                    <div class="form-group ">

                                        <h3>
                                            <asp:Label Style="text-align: center" Font-Size="Larger" BorderColor="white" BackColor="white" CssClass="form-control" Visible="true" ID="lbldoctype" runat="server" />
                                        </h3>
                                    </div>
                                  
                                </div>--%>
                                <%--                                <br />
                                <br />
                                <div class="col-lg-12">
                                    <div class="col-lg-3">
                                        <div class="form-group ">



                                            <asp:Label CssClass="form-control" Visible="true" ID="lblFromDate" runat="server" />

                                        </div>

                                    </div>
                                    <div class="col-lg-3 ">
                                        <div class="form-group ">



                                            <asp:Label CssClass="form-control" Visible="true" ID="lblP2FromDate" runat="server" />

                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lblqty" runat="server">Period 1 Total Quantity : </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lblQuantity" />
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lblqtyp2" runat="server">Period 2 Total Quantity : </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lblQuantityP2" />
                                        </div>
                                    </div>


                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lbl_QuantityGrowth" runat="server">Quantity Growth in (%): </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lblQuantityGrowth" />

                                        </div>
                                    </div>



                                </div>

                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lblval" runat="server">Period 1 Total Value : </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lbltotalValue" />

                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lblvalp2" runat="server">Period 2 Total Value : </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lbltotalValuep2" />

                                        </div>
                                    </div>

                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label id="lbl_ValueGrowth" runat="server">Value Growth in (%) : </label>
                                            <asp:Label runat="server" Font-Bold="true" ID="lblValueGrowth" />

                                        </div>
                                    </div>

                                </div>--%>


                                <%--    </div>--%>
                            </div>
                            <%--    </div>--%>
                        </div>

                        <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvsummarydetails"
                            AutoGenerateColumns="true" UseAccessibleHeader="true">
                        </asp:GridView>
                        <table>
                        </table>
                    </div>

                </section>
            </div>
        </div>

    </section>
    <script>
        $(document).ready(function () {
            $("[id$=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });

            $("[id$=txtperiod2FromText]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtPeriod2toDate]").datepick({ dateFormat: 'dd M yyyy' });




        });

    </script>
</asp:Content>

