<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="summarydealerstestpage.aspx.cs" Inherits="CEMS.WebView.summarydealerstestpage" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />
   
    <link href="CSS/MainFonts.css" rel="stylesheet" />
    <script src="js/summaryreportfordealers.js"></script>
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
    <asp:HiddenField runat="server" ID="hfdealerid" />
    <section class="content" style="overflow-x: scroll">

        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">
                        </header>

                        <div class="RowFltrHld">

                            <div class="row">
                                <div class="col-lg-12">
                                    <div class="RowFltrHld">
                                        <div class="RowFtlrLbl">Document Type (*)</div>
                                        <div class="RowFtlrDrpHld">
                                            <div class="drpCont FltrTypeHld" style="width: 200px;" id="DropdocumentType">
                                                <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="productdivision" id="spandocumentType">Select</span>
                                                <div class="drpDownHld">
                                                    <ul id="uldocumentType" class="uldrpHld uldocumentTypeID" data-label="spandocumentType" data-hiddenfld="hfProductDivision">
                                                        <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="1">Primary Purchase Orders</li>
                                                        <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="2">Secondary Sales Orders</li>
                                                        <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="3">Secondary Billing List</li>
                                                        <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="4">Primary Goods Receipts</li>
                                                        <li style="padding: 7px 9px 8px 15px; width: 200px;" data-id="5">Primary Invoice</li>
                                                    </ul>

                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="row">
                            <div class="col-lg-2">
                                <div class="form-group">
                                    <label>From Date</label>

                                    <asp:TextBox runat="server" CssClass="form-control" ID="txtFromDate" placeholder="From Date"></asp:TextBox>

                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="form-group">
                                    <label>To Date</label>

                                    <asp:TextBox CssClass="form-control" runat="server" ID="txtToDate" placeholder="To Date"></asp:TextBox>

                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-lg-12 ">
                                <div class="col-lg-12 ">
                                    <div class="col-lg-12 ">
                                        <h2>
                                            <asp:Label Style="text-align: left" Font-Size="X-Large" BorderColor="white" Font-Underline="true" BackColor="white" CssClass="form-control" Visible="true" ID="lblSelectionCriteria" Text="Selection Criteria :" runat="server" />
                                        </h2>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="RowFltrHld">

                            <div class="row">
                                <div class="col-lg-12">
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



                                </div>
                            </div>

                        </div>

                        <div class="container">
                            <div class="row">
                                <div class="col-lg-1 pull-right">
                                    <div class="btnReset btn btn-primary pull-right" onclick="Clear();">Clear</div>

                                </div>

                                <div class="col-lg-1 pull-right">
                                    <div class="btnSearch btn btn-primary pull-right" onclick="Seacrh();">Search</div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <%--------------------------------------------------------------print report----------------------------------------------------------------------------%>
            <div class="row hidden" id="divPrint">
                <div class="col-md-12">
                    <section class="panel">
                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="col-md-12 ">
                                    <div>
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <div class="row">
                                                        <div class="form-group ">
                                                            <div class="col-lg-12 ">
                                                                <h2>
                                                                    <asp:Label Style="text-align: center" Font-Size="Larger" BorderColor="white" BackColor="white" CssClass="form-control" Visible="true" ID="lbldoctype" runat="server" />
                                                                </h2>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group ">

                                                            <div class="col-lg-12 pull-right">
                                                                <h3>
                                                                    <asp:Label Style="text-align: center" Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="true" ID="lblFromDate" Font-Bold="true" runat="server" />
                                                                </h3>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <h4>
                                                                    <label id="lblval" runat="server">Total Value : </label>
                                                                    <asp:Label runat="server" Font-Bold="true" ID="lbltotalValue" /></h4>


                                                            </div>
                                                        </div>

                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <h4>
                                                                    <label id="lblqty" runat="server">Total Quantity : </label>
                                                                    <asp:Label runat="server" Font-Bold="true" ID="lblQuantity" /></h4>

                                                            </div>
                                                        </div>

                                                    </div>
                                                    <header class="panel-heading" id="panel">
                                                        Drilled Down By :
                                                    </header>
                                                    <br />

                                                    <div class="col-sm-12 form-group">

                                                        <input type="button" value=" Product Division" class="btn btn-primary hidden" onclick="BindGrid('productdivision');" style="font: larger; width: 150px;" id="lblProductDivision" />


                                                        <input type="button" value="dealer" class="btn btn-primary hidden" onclick="BindGrid('dealer');" style="font: larger; width: 150px;" id="lblDealers" />


                                                        <input type="button" value="State" class=" btn btn-primary hidden" onclick="BindGrid('state');" style="font: larger; width: 150px;" id="lblState" />


                                                        <input type="button" value="location" class="btn btn-primary hidden" onclick="BindGrid('location');" style="font: larger; width: 150px;" id="lbllocation" />


                                                        <input type="button" value="region" class="btn btn-primary hidden" onclick="BindGrid('region');" style="font: larger; width: 150px;" id="lblRegion" />


                                                        <input type="button" value="productdescription" class="btn btn-primary hidden" onclick="BindGrid('productdescription');" style="font: larger; width: 150px;" id="lblProductDescription" />


                                                    </div>
                                                    <%--      <div class="col-lg-2 hidden" id="hiddealer">
                                                        </div>

                                                        <div class="col-lg-2 hidden" id="hidstate">
                                                        </div>

                                                        <div class="col-lg-2 hidden" id="hidLocation">
                                                        </div>

                                                        <div class="col-lg-2 hidden" id="hidRegion">
                                                        </div>

                                                        <div class="col-lg-2 hidden" id="hidProdDescription">
                                                        </div>--%>
                                                </div>
                                                <br />
                                                <div class="row">
                                                    <div class="col-md-12">

                                                        <div id="GridRecord"></div>

                                                    </div>

                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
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
        </div>
    </section>
    <script>
        $(document).ready(function () {
            $("[id$=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });
        });
        function pageLoad() {


        };
    </script>
</asp:Content>


