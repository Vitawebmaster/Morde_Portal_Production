<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PurchaseReturnList.aspx.cs" Inherits="CEMS.WebView.PurchaseReturnList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="content">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <div class="panel-body" id="collapseExample">
                            <br />
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-lg-3">
                                        <div class="form-group">
                                            <label>PO No</label>
                                            <asp:TextBox ID="txtPONo" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group">
                                            <label>Invoice No</label>
                                            <asp:TextBox ID="txtInvoiceNo" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group">
                                            <label>Production Description</label>
                                            <asp:TextBox ID="txtProductionDescription" class="form-control" runat="server" AutoPostBack="true"></asp:TextBox>
                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="SearchStudent"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProductionDescription"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        UseContextKey="true"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                            
                                        </div>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-lg-3">
                                        <div class="form-group">
                                            <label>From Date</label>
                                            <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-lg-3">
                                        <div class="form-group">
                                            <label>To Date</label>
                                            <asp:TextBox ID="txtToDate" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-lg-12">
                                        <asp:Button ID="btnsearch" OnClick="btnsearch_Click" CssClass="btn btn-primary " runat="server" Text="Search" />
                                    </div>
                                </div>
                            </div>



                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        List
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                                <ContentTemplate>
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvpurchaseReceipt" AutoGenerateColumns="true" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />

                                    </asp:GridView>
                                    </div>
                        </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </section>
            </div>
        </div>

    </section>
    <script>


        $(document).ready(function () {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'yyyy-mm-dd' });
        });
    </script>
</asp:Content>
