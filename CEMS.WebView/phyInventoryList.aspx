<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="phyInventoryList.aspx.cs" Inherits="CEMS.WebView.phyInventoryList" %>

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

                                <div class="panel-body">

                            <div class="panel-body" id="collapseExample">
                                <br />
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                    <ContentTemplate>
                                        <%--<div role="form" class="forms-title">--%>
                                        <div class="row">
                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>PI No</label>
                                                    <asp:TextBox ID="txtPINo" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>WareHouse Name</label>
                                                    <%--<asp:TextBox ID="txtWarehouseName" class="form-control" runat="server"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="ddlWarehouseName" AutoPostBack="true" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>Production Description</label>
                                                    <asp:TextBox ID="txtProductionDescription" class="form-control" OnTextChanged="txtProductionDescription_TextChanged" runat="server"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteWHName" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProductionDescription"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted"
                                                        UseContextKey="true">
                                                    </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>From Date</label>


                                                    <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>To Date</label>


                                                    <asp:TextBox runat="server" ID="txtToDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>


                                                </div>
                                            </div>

                                            <div class="col-lg-4">
                                                <div class="form-group">
                                                    <label>Status</label>
                                                    <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlStatus" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <%-- <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Button ID="btnsearch" CssClass="btn btn-primary " runat="server" Text="Search" />
                                        </div>
                                    </div>--%>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" ValidationGroup="vgSubmit" OnClick="btnSearch_Click" Text="Search" />


                            </div>

                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            List
                                        </header>
                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvPhyInventory" AutoGenerateColumns="true" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />

                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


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
