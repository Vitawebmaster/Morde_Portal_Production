<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorMonitringReport2.aspx.cs" Inherits="CEMS.WebView.DistributorMonitringReport2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />

    <script src="js/DistributorMonitringReport2.js"></script>
    <link href="CSS/MainFonts.css" rel="stylesheet" />


    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        .hideGridColumn {
            display: none;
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
    <asp:HiddenField runat="server" ID="hfMonth" />
    <asp:HiddenField runat="server" ID="hfDistributor" />
    <asp:ScriptManager runat="server" />
    <section class="content">

        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            <br />
                        </header>



                        <div class="RowFltrHld">
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Distributor</div>
                                <%--          <label>Bill To Customer</label>--%>

                                <cc1:AutoCompleteExtender ID="autoDistributorName" runat="server" ServiceMethod="GetDistributor"
                                    MinimumPrefixLength="1"
                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                    TargetControlID="txtDistributorName"
                                    OnClientItemSelected="ClientItemSelected"
                                    CompletionListCssClass="completionList"
                                    CompletionListItemCssClass="listItem"
                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                </cc1:AutoCompleteExtender>

                                <%--       </div>--%>
                                <asp:TextBox CssClass="form-control" Height="40px" PlaceHolder="Distributor Name" ID="txtDistributorName" runat="server" />
                                <%--   <div class="RowFtlrDrpHld">
                                <div class="drpCont FltrTypeHld" id="DropDistributor">
                                    <span class="drpClkToOpn FltrDocTypeDrpHld" data-name="distributor" style="width: 200px;" id="spanDistributor">Select</span>
                                    <div class="drpDownHld">
                                        <ul id="ulDistributor" class="uldrpHld uldocumentTypeID" style="width: 200px;" data-label="spanDistributor" data-hiddenfld="hfDistributor">
                                        </ul>
                                    </div>
                                </div>
                            </div>--%>
                            </div>
                        </div>

                        <div class="RowFltrHld">
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">Month</div>
                                <div class="RowFtlrDrpHld">
                                    <div class="drpCont FltrTypeHld" id="DropMonth">
                                        <span class="drpClkToOpn FltrTypeDrpHld" data-name="month" style="width: 200px;" id="spanMonth">Select</span>
                                        <div class="drpDownHld">
                                            <ul id="ulMonth" class="uldrpHld ulFilterHld" data-label="spanMonth" style="width: 200px;" data-hiddenfld="hfMonth">
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>

                        <div class="RowFltrHld">
                            <div class="RowFltrHld">
                                <div class="RowFtlrLbl">
                                    <br />
                                    <table>
                                        <tr>
                                            <td style="width:90%">
                                                <div class="btnSearch btn btn-primary pull-left" onclick="Search();">Search</div>
                                            </td>
                                            <td style="width:10%">
                                                <div class="col-lg-12 pull-right">
                                                    <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>

                        </div>

                        <br />

                        <div class="row">
                            <div class="col-lg-12">
                                <div class="col-lg-12" style="overflow: auto">
                                    <div id="GridRecord"></div>
                                </div>
                            </div>
                        </div>

                    </div>

                </div>

            </div>

            <%--------------------------------------------------------------print report----------------------------------------------------------------------------%>
        </div>
    </section>
    <script>

        function ClientItemSelected(sender, e) {
            $get("<%=hfDistributor.ClientID %>").value = e.get_value();
        }


        $(document).ready(function () {
            $("[id$=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });
        });
        function pageLoad() {


        };
    </script>
</asp:Content>


