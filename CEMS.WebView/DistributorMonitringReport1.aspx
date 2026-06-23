<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorMonitringReport1.aspx.cs" Inherits="CEMS.WebView.DistributorMonitringReport1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />
    <script src="js/DistribotorMonitringReport.js"></script>
    <link href="CSS/MainFonts.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:HiddenField runat="server" ID="hfDistributorID" />

    <section class="content">

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <div class="panel-body">

                            <header class="panel-heading">
                                <br />
                            </header>

                            <div class="RowFltrHld">

                                <div class="RowFltrHld">
                                    <div class="RowFtlrLbl">Distributor Name</div>
                                    <div class="RowFtlrDrpHld">
                                        <div class="drpCont FltrTypeHld" id="DropDistributor">
                                            <span class="drpClkToOpn FltrTypeDrpHld" data-name="dealers" style="width: 200px;" id="spanDistributor">Select</span>
                                            <div class="drpDownHld">
                                                <ul id="ulDistributor" class="uldrpHld ulFilterHld" style="width: 200px;" data-label="spanDistributor" data-hiddenfld="hfDistributorID">
                                                </ul>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="RowFltrHld">
                                    <div class="RowFtlrLbl">From Date</div>
                                    <div class="RowFtlrDrpHld">
                                        <asp:TextBox runat="server" CssClass="form-control" ID="txtFromDate" placeholder="From Date"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="RowFltrHld">
                                    <div class="RowFtlrLbl">To Date</div>
                                    <div class="RowFtlrDrpHld">
                                        <asp:TextBox CssClass="form-control" runat="server" ID="txtToDate" placeholder="To Date"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="container">
                                    <div class="row">
                                        <div class="col-lg-12 pull-left">
                                            <table>
                                                <tr>
                                                    <td style="width: 93.8%">
                                                        <div class="btnSearch btn btn-primary" onclick="Search('Search');">Search</div>
                                                    </td>
                                                    <td style="width: 6.7%">
                                                        <%--     <div class="btnReset btn btn-primary pull-right">Clear</div>--%>
                                                        <div class="col-lg-12 pull-right">
                                                            <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>

                                    </div>
                                </div>

                            </div>
                            <div class="row">
                                <div class="col-md-12">

                                    <div id="GridRecord"></div>

                                </div>

                            </div>
                        </div>
                        <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvDistributorMonitering"
                            AutoGenerateColumns="true" UseAccessibleHeader="true">
                        </asp:GridView>
                    </div>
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
