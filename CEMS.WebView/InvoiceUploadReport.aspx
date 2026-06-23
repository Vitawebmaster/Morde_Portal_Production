<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="InvoiceUploadReport.aspx.cs" Inherits="CEMS.WebView.InvoiceUploadReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }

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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">

                    <div class="panel">
                        <%--      <header class="panel-heading">
                    Invoice Upload Report
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                        <span>
                        </span>
                    </header>--%>
                        <div class="panel-body">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>User Name</label>
                                                <asp:TextBox ID="txtUserName" runat="server" class="form-control" OnTextChanged="txtUserName_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteWHName" runat="server" ServiceMethod="GetUserName"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtUserName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted"
                                                    UseContextKey="true">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Invoice Number</label>
                                                <asp:TextBox ID="txtInvoiceNumber" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group" aria-required="true">
                                                <label>From Date</label>
                                                <div class="input-group">
                                                    <div class="input-group-addon">
                                                        <i class="fa fa-calendar"></i>
                                                    </div>
                                                    <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <div class="input-group">
                                                    <div class="input-group-addon">
                                                        <i class="fa fa-calendar"></i>
                                                    </div>
                                                    <asp:TextBox runat="server" ID="txtToDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>

                                                </div>
                                            </div>


                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" ValidationGroup="vgSubmit" OnClick="btnSearch_Click" Text="Search" />
                            <asp:Button runat="server" ID="btnClear" class="btn btn-primary" OnClick="btnClear_Click" Text="Clear" />
                        </div>
                    </div>
                </div>
            </div>
            <!-- Dealer replenisment form end -->

            <!-- Dealer replenisment list start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Invoice Upload Report List
                            
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">

                                <asp:GridView runat="server" UseAccessibleHeader="true" EmptyDataText="No Record Found" Width="100%" class="table table-bordered table-striped" ID="gvInvoiceUploadReport" AutoGenerateColumns="false">

                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="40px">

                                            <HeaderTemplate>
                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                            </HeaderTemplate>

                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                </div>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UserName" AccessibleHeaderText="UserName">
                                            
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="InvoiceNo" AccessibleHeaderText="InvoiceNo">
                                            
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblInvoiceNumber" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="InvoiceCreationDate" AccessibleHeaderText="InvoiceCreationDate">
                                            
                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblInvoiceCreationDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceCreationDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--<asp:TemplateField HeaderText="InvoiceQty">
                        <HeaderTemplate>Invoice Qty</HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="DownloadDate" AccessibleHeaderText="DownloadDate">
                                            
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDownloadDate" Text='<%#DataBinder.Eval(Container.DataItem,"DownloadDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField HeaderText="Variance">
                        <HeaderTemplate>Variance</HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblVariance" Text='<%#DataBinder.Eval(Container.DataItem,"Variance") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                    </section>
                </div>
            </div>
            <!-- Dealer replenisment list end -->
        </div>
    </section>
    <script type="text/javascript">
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });

        }

        $(document).ready(function () {
            function selectall(chk) {
                $('#ctl00_ContentPlaceHolder1_gvPODownload').find("input:checkbox").each(function () {
                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }
        });
    </script>


</asp:Content>
