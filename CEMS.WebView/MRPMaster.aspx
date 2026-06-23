<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MRPMaster.aspx.cs" Inherits="CEMS.WebView.MRPMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    </style>
    <%--<link href="../App_Themes/Brackets/css/jquery.datepick.css" rel="stylesheet" />--%>
    <link href="../CSS/datepicker/jquery.datepick.css" rel="stylesheet" />
    <%-- <script src="../App_Themes/Brackets/js/jquery.plugin.js"></script>--%>
    <script src="../js/plugins/datepicker/jquery.plugin.js"></script>

    <script src="../js/plugins/datepicker/jquery.datepick.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="content"  style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="wrapper">

            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                           MRP
                            <span class="title-tools pull-right">
                                <asp:Button ID="btnBACK" Text=" Back " OnClick="btnBACK_Click" CssClass="btn btn-primary" runat="server" />
                            </span>


                            <span></span>
                        </header>
                        <div class="panel-body ">
                            <%-- <form role="form" class="forms-title">--%>
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                 <label>Material</label>

                                        <asp:TextBox ID="txtItemCode" runat="server" OnTextChanged="txtSearchProd_TextChanged" AutoPostBack="true" class="form-control"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtItemCode"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                        <asp:RequiredFieldValidator ID="rfvItemCode" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtItemCode" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Description</label>

                                        <asp:TextBox ID="txtDescription" OnTextChanged="txtDiscription_TextChanged" AutoPostBack="true" runat="server" class="form-control"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtDescription"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                               <label>Base UOM</label>
                                        <asp:TextBox ID="txtUOM" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfUOM" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtUOM" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>State</label>
                                        <%--<asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Sales Organization"></asp:TextBox>--%>
                                        <asp:DropDownList runat="server" ID="ddlState" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>MRP</label>
                                        <asp:TextBox ID="txtMRP" runat="server" class="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvMRP" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtMRP" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                               <label>INR</label>
                                        <asp:TextBox ID="txtINR" runat="server" Text="INR" Enabled="false" class="form-control" placeholder="INR"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvINR" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtINR" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <%--<div class="col-md-4">
                                            <div class="form-group">
                                                <label>Currency</label>

                                                <asp:TextBox runat="server" ID="txtCurrency" style='text-align:right'  onkeyup = "javascript:this.value=Comma(this.value);" class="form-control" placeholder="Currency"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="vgSubmit" ErrorMessage="***" ControlToValidate="txtCurrency" runat="server"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>--%>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                               <label>From Date</label>
                                        <asp:TextBox ID="txtStartDate" runat="server" class="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>To Date</label>
                                        <asp:TextBox ID="txtEndDate" runat="server" AutoPostBack="true" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                            <asp:Button Text="Submit" ID="btnSubmit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" runat="server" ValidationGroup="vgSubmit" />
                            <%--  </form>--%>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Dealer replenisment form end -->

            <!-- Dealer replenisment list start -->

            <!-- Dealer replenisment list end -->
        </div>

    </section>
    <script type="text/javascript">
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };

    </script>
</asp:Content>
