<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerReturnReport.aspx.cs" Inherits="CEMS.WebView.CustomerReturnReport" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .stepwizard-step p {
            margin-top: 10px;
        }

        .stepwizard-row {
            display: table-row;
        }

        .stepwizard {
            display: table;
            width: 100%;
            position: relative;
        }

        .stepwizard-step button[disabled] {
            opacity: 1 !important;
            filter: alpha(opacity=100) !important;
        }

        .stepwizard-row:before {
            top: 14px;
            bottom: 0;
            position: absolute;
            content: " ";
            width: 100%;
            height: 1px;
            background-color: #ccc;
            z-order: 0;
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


        .stepwizard-step {
            display: table-cell;
            text-align: center;
            position: relative;
        }

        .btn-circle {
            width: 30px;
            height: 30px;
            text-align: center;
            padding: 6px 0;
            font-size: 12px;
            line-height: 1.428571429;
            border-radius: 15px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content">

        <asp:HiddenField ID="hfModeofTransportID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Customer Return Report
                            <%--<span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>


                            </span>--%>
                        </header>


                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Bill No:</label>
                                            <asp:TextBox ID="txtBillNo" class="form-control" runat="server"></asp:TextBox>
                                            <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Customer Name:</label>
                                            <asp:TextBox ID="txtCustomerName" class="form-control" runat="server"></asp:TextBox>
                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetDetails"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustomerName"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>From Date:</label>
                                            <asp:TextBox ID="txtFromDate" runat="server" Class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>To Date:</label>
                                            <asp:TextBox ID="txtToDate" runat="server" Class="form-control"></asp:TextBox>
                                        </div>
                                    </div>


                                </div>

                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" /><%--OnClick="btnSubmit_Click"--%>
                            </div>


                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Customer Return List
                           <%-- <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                        </header>


                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <%-- <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>--%>
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvCustomerReturnList" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvCustomerReturnList_RowCommand">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>


                                            <asp:TemplateField HeaderText="Return ID" AccessibleHeaderText="Return ID" Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblReturnID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerReturnID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Bill Number" AccessibleHeaderText="BillNumber">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblBillNumber" Text='<%#DataBinder.Eval(Container.DataItem,"BillID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                            <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"CustReturnDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Product" AccessibleHeaderText="Product">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblProduct" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Return Qty." AccessibleHeaderText="Return Qty">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblReturnQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReturnQty") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Reason Name" AccessibleHeaderText="Reason Name">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblReasonCode" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                </div>
                            </div>
                        </div>

                    </section>
                </div>
            </div>
        </div>
        <%--</div>--%>
        <%--</div>--%>
    </section>
    <script>


        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };
    </script>

</asp:Content>
