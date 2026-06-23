<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="testSummary.aspx.cs" Inherits="CEMS.WebView.testSummary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />
    <script src="js/Dashboard.js"></script>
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
    <section class="content" style="overflow-x: scroll">

        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            <br />
                        </header>
                        <div class="RowFltrHld">
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Document Type (*)</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropdocumentType">
                                        <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="productdivision" id="spandocumentType">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="uldocumentType" class="uldrpHld uldocumentTypeID" data-label="spandocumentType" data-hiddenfld="hfProductDivision">
                                                <li style="padding: 7px 9px 8px 15px;" data-id="1">Primary Purchase Orders</li>
                                                <li style="padding: 7px 9px 8px 15px;" data-id="2">Secondary Sales Orders</li>
                                                <li style="padding: 7px 9px 8px 15px;" data-id="3">Secondary Billing List</li>
                                                <li style="padding: 7px 9px 8px 15px;" data-id="4">Primary Goods Receipts</li>
                                                <li style="padding: 7px 9px 8px 15px;" data-id="5">Primary Invoice</li>
                                            </ul>

                                        </div>
                                    </div>
                                </div>
                            </div>
                            
                        <div class="RowFltrHld">
                            <div class="RowFtlrLbl">From Date</div>
                            <div class="RowFtlrDrpHld">
                                <asp:TextBox runat="server" CssClass="form-control"  ID="txtFromDate" placeholder="From Date"></asp:TextBox>
                            </div>
                        </div>
                        <div class="RowFltrHld">
                            <div class="RowFtlrLbl">To Date</div>
                            <div class="RowFtlrDrpHld">
                                <asp:TextBox  CssClass="form-control" runat="server" ID="txtToDate" placeholder="To Date"></asp:TextBox>
                            </div>
                        </div>
                        </div>

                        <div class="RowFltrHld">
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Product Division</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropProductDivision">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="productdivision" id="spanProductDivision">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulProductDivison" class="uldrpHld ulFilterHld" data-label="spanProductDivision" data-hiddenfld="hfProductDivision">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Product Description</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropProductDescription">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="productdescription" id="spanProductDescription">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulProductDescription" class="uldrpHld ulFilterHld" data-label="spanProductDescription" data-hiddenfld="hfProductDescriptionID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Region</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropRegion">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="region" id="spanRegion">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulRegion" class="uldrpHld ulFilterHld" data-label="spanRegion" data-hiddenfld="hfRegionID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">State</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropState">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="State" id="spanState">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulState" class="uldrpHld ulFilterHld" data-label="spanState" data-hiddenfld="hfStateID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Location</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropLocation">
                                        <span class="drpClkToOpn FltrTypeDrpHld disableClk" data-name="location" id="spanLocation">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulLocation" class="uldrpHld ulFilterHld" data-label="spanLocation" data-hiddenfld="hfLocationID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Distributor Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropDistributor">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="dealers" id="spanDistributor">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulDistributor" class="uldrpHld ulFilterHld" data-label="spanDistributor" data-hiddenfld="hfDistributorID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Designation</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropDesignation">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="designation" id="spanDesignation" runat="server">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulDesignation" class="uldrpHld ulFilterHld" data-label="spanDesignation" data-hiddenfld="hfDesignationID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Employee Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropEmployee">
                                        <span class="drpClkToOpn FltrTypeDrpHld disableClk" data-name="employee" id="spanEmployee" runat="server">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulEmployee" class="uldrpHld ulFilterHld" data-label="spanEmployee" data-hiddenfld="hfEmployeeID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">User Name</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropUser">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="username" id="spanUser">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulUser" class="uldrpHld ulFilterHld" data-label="spanUser" data-hiddenfld="hfUserID">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="container">
                            <div class="row">
                                <div class="col-xs-12 ">

                                    <div class="btnSearch btn btn-primary pull-right" onclick="Seacrh();">Search</div>
                                    <div class="btnReset btn btn-primary pull-right" onclick="Clear();">Clear</div>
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


                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group" onclick="BindGrid('productdivision');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lblProductDivision">
                                                                productDivision
                                                        <%--<asp:Button runat="server" ID="btnShowRegionDetails"Text="+" BackColor="LightBlue" CssClass="btn btn-circle pull-left" OnClick="btnShowRegionDetails_Click"></asp:Button>--%>
                                                                <%--<asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lblregion" class="form-control" runat="server"></asp:Label>--%>
                                                            </div>

                                                        </div>

                                                        <div class="col-lg-3">
                                                            <div class="form-group" onclick="BindGrid('dealer');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lblDealers">
                                                                dealer
                                                        <%--<asp:Button runat="server" ID="btnShowDetails_Dealers" OnClick="btnShowDetails_Dealers_Click" BackColor="LightBlue" Text="+"CssClass="btn btn-circle pull-left" />--%>
                                                                <%--<asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lblDealer" class="form-control" runat="server"></asp:Label>--%>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-3">

                                                            <div class="form-group" onclick="BindGrid('state');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lblState">
                                                                State
                                                                <%--<asp:Button runat="server" ID="btn_showDetails_State" OnClick="btn_showDetails_State_Click" BackColor="LightBlue" Text="+"CssClass="btn btn-circle pull-left" />--%>
                                                                <%-- <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lblState" class="form-control" runat="server"></asp:Label>--%>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group" onclick="BindGrid('location');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lbllocation">
                                                                location
                                                                <%--<asp:Button runat="server" ID="btn_showDetails_Location"Text="+" BackColor="LightBlue" CssClass="btn btn-circle pull-left" OnClick="btn_showDetails_Location_Click" />--%>
                                                                <%--<asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lbllocation" runat="server"></asp:Label>--%>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-3">
                                                            <div class="form-group" onclick="BindGrid('region');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lblRegion">
                                                                region
                                                                <%--<asp:Button runat="server" ID="btndetails_division" BackColor="LightBlue" Text="+"CssClass="btn btn-circle pull-left" OnClick="btndetails_division_Click" />--%>
                                                                <%--<asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lblProductDivision" runat="server"></asp:Label>--%>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-3">
                                                            <div class="form-group" onclick="BindGrid('productdescription');" style="height: 80px; width: 100%; background-color: lightcoral; margin-bottom: 15px" id="lblProductDescription">
                                                                productdescription
                                                                <%--<asp:Button runat="server" ID="btnShowProductDescription"Text="+" BackColor="LightBlue" CssClass="btn btn-primary pull-left" OnClick="btnShowProductDescription_Click" />--%>
                                                                <%--<asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="lblProductDescription" runat="server"></asp:Label>--%>
                                                            </div>
                                                        </div>
                                                    </div>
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
