<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Customer_360.aspx.cs" Inherits="CEMS.WebView.Customer_360" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="sccript" runat="server"></asp:ScriptManager>
    <asp:HiddenField runat="server" ID="hfcustomerID" />


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
            <asp:HiddenField ID="Hdfcountgrid" runat="server" />


            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">


                                <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">


                                    <asp:View runat="server" ID="ViewStep1">
                                        <div class="row setup-content" id="step-1">
                                            <div class="col-md-12">
                                                <div class="col-md-12">



                                                    <div class="row">
                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <label>Customer Name</label>
                                                                <asp:TextBox ID="txtCutomerName" PlaceHolder="Customer Name" CssClass="form-control" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" runat="server" />
                                                                <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                                    MinimumPrefixLength="1"
                                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                    TargetControlID="txtCutomerName"
                                                                    UseContextKey="true"
                                                                    OnClientItemSelected="ClientItemSelected"
                                                                    CompletionListCssClass="completionList"
                                                                    CompletionListItemCssClass="listItem"
                                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                </cc1:AutoCompleteExtender>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <br />
                                                            <%--<asp:Button runat="server" CssClass="btn btn-primary" ID="btnSubmit" Text="GO" OnClick="btnSubmit_Click" />--%>
                                                        </div>

                                                        <div class="col-md-1 pull-right">
                                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                                <ProgressTemplate>

                                                                    <img src="Images/ajax-loader.gif" />

                                                                </ProgressTemplate>
                                                            </asp:UpdateProgress>
                                                        </div>


                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-xs-12  text-right">
                                                                <asp:Button runat="server" ID="btnBackStep2" OnClick="btnGo_Click" Text="Go" CssClass="btn btn-primary" />

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                    </asp:View>

                                    <asp:View runat="server" ID="ViewStep2">
                                        <div class="row setup-content" id="step-2">
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="col-xs-9  text-right">
                                                        <asp:Button runat="server" ID="btnback" OnClick="btnBackStep_Click" Text="Back" CssClass="btn btn-primary" />

                                                    </div>
                                                    <div class="col-md-1 pull-left">
                                                        <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                            <ProgressTemplate>

                                                                <img src="Images/ajax-loader.gif" />

                                                            </ProgressTemplate>
                                                        </asp:UpdateProgress>
                                                    </div>
                                                </div>

                                            </div>
                                            <div class="col-md-12">
                                                <div class="col-md-12">
                                                    <div class="row">
                                                        <div class="col-md-6">
                                                            <div class="form-group">
                                                                <h4>
                                                                    <label>Customer Name  :</label>
                                                                    <asp:Label ID="lblCustomerName" ForeColor="Black" runat="server"></asp:Label></h4>
                                                            </div>
                                                        </div>

                                                        <div class="col-md-6">
                                                            <div class="form-group">
                                                                <h4>
                                                                    <label>Dealer Name  :</label>
                                                                    <asp:Label ID="lblDealerName" ForeColor="Black" runat="server"></asp:Label></h4>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="form-group">
                                                                <h4>
                                                                    <label>Customer Address  :</label>
                                                                    <asp:Label ID="lblAddress" ForeColor="Black" runat="server"></asp:Label></h4>
                                                            </div>
                                                        </div>


                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-12">
                                                <div class="col-md-12">
                                                    <section class="panel">
                                                        <header class="panel-heading">
                                                            Purchase With MFPL 
                                    
                                                        </header>
                                                        <div class="panel-body">
                                                            <section id="unseen">

                                                                <asp:GridView ID="gvPurchase" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" OnRowDataBound="gvPurchase_RowDataBound" AutoGenerateColumns="true" runat="server"></asp:GridView>

                                                            </section>
                                                        </div>
                                                    </section>

                                                </div>
                                            </div>

                                            <div class="col-md-12">
                                                <div class="col-md-12">
                                                    <section class="panel">
                                                        <header class="panel-heading">
                                                            Purchase With MFPL-Products  
                                    
                                                        </header>
                                                        <div class="panel-body">
                                                            <section id="unseen">

                                                                <asp:GridView ID="gvProductspo" UseAccessibleHeader="true" OnRowDataBound="gvProductspo_RowDataBound" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                            </section>
                                                        </div>
                                                    </section>

                                                </div>
                                            </div>

                                            <div class="col-md-12">
                                                <div class="col-md-12">
                                                    <section class="panel">
                                                        <header class="panel-heading">
                                                            Historical Purchase Trends  
                                    
                                                        </header>
                                                        <div class="panel-body">
                                                            <section id="unseen">

                                                                <asp:GridView ID="gvHistoricalPOTrends" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed"
                                                                    AutoGenerateColumns="true" runat="server" OnRowDataBound="gvHistoricalPOTrends_RowDataBound" />





                                                            </section>
                                                        </div>
                                                    </section>

                                                </div>

                                            </div>

                                            <div class="col-md-12">
                                                <div class="col-md-12">
                                                    <header class="panel-heading">
                                                        Account Receivables  
                                    
                                                    </header>
                                                    <div class="col-md-6 pull-left">
                                                        <div class="row">
                                                            <div class="form-group">
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group">
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="form-group">
                                                                <div class="col-lg-4">
                                                                    <h4>
                                                                        <label>Current Balance:</label>
                                                                    </h4>
                                                                </div>
                                                                <div class="col-lg-2 ">
                                                                    <h4>
                                                                        <asp:Label Visible="true" ID="lblCurrentBalance" runat="server" />
                                                                    </h4>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="form-group">
                                                                <div class="col-lg-4">
                                                                    <h4>
                                                                        <label>Avg Payment Days:</label>
                                                                    </h4>
                                                                </div>
                                                                <div class="col-lg-2 ">
                                                                    <h4>
                                                                        <asp:Label Visible="true" ID="lblAvgPaymentDays" runat="server" />
                                                                    </h4>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>


                                                    <div class="col-md-6 pull-left">
                                                        <section class="panel">
                                                            <header class="panel-heading">
                                                                Outstanding Details  
                                    
                                                            </header>
                                                            <div class="panel-body">
                                                                <section id="unseen">

                                                                    <asp:GridView ID="gvOutstandings" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" OnRowDataBound="gvOutstandings_RowDataBound" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                                </section>
                                                            </div>
                                                        </section>

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-md-12">
                                                <div class="col-md-6 pull-left">
                                                    <section class="panel">
                                                        <header class="panel-heading">
                                                            Open Concerns   
                                    
                                                        </header>
                                                        <div class="panel-body">
                                                            <section id="unseen">

                                                                <asp:GridView ID="gvOpenConcerns" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                            </section>
                                                        </div>
                                                    </section>

                                                </div>

                                                <div class="col-md-6 pull-right">
                                                    <section class="panel">
                                                        <header class="panel-heading">
                                                            Monthly Consumption 
                                    
                                                        </header>
                                                        <div class="panel-body">
                                                            <div class="row">
                                                                <div class="col-md-12">
                                                                    <div class="col-md-6">
                                                                        <asp:GridView ID="gvConsumption" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                                    </div>

                                                                    <div class="col-md-6 ">
                                                                        <asp:GridView ID="gvRatio" UseAccessibleHeader="true" OnRowDataBound="gvRatio_RowDataBound" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                                    </div>
                                                                </div>

                                                            </div>

                                                        </div>
                                                    </section>

                                                </div>
                                            </div>


                                        </div>
                                    </asp:View>



                                </asp:MultiView>


                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

        $(document).ready(function () {

            $(".no-print").hide();
            $("ctl00_ContentPlaceHolder1_gvSOPayment").dataTable();
            $('#gvSOPayment').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });



        $(".no-print").hide();
        $("#ctl00_ContentPlaceHolder1_gvSelectedSO").dataTable();
        $('#gvCalculateLeave').dataTable({
            "bPaginate": true,
            "bLengthChange": false,
            "bFilter": false,
            "bSort": true,
            "bInfo": true,
            "bAutoWidth": false
        });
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSOPayment').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>


