<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MFPLAllClaims.aspx.cs" Inherits="CEMS.WebView.MFPLAllClaims" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">


                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <!--body wrapper start-->
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    All Claims
                            <%--<span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>


                            </span>--%>
                                </header>


                                <div class="panel-body">
                                    <form role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status</label>
                                                    <asp:DropDownList runat="server" ID="DDLStatus" class="form-control">
                                                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="Created" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="InProgress" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Settled" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="ALL" Value="4"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Product Description</label>
                                                    <asp:TextBox runat="server" ID="ddlProductName" AutoPostBack="true" OnTextChanged="txtDiscription_TextChanged" class="form-control">
                                                    </asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="ddlProductName"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Bill No</label>

                                                    <asp:TextBox ID="txtBillNO" runat="server" class="form-control" Placeholder="bill No" />
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Customer Name</label>
                                                    <asp:TextBox ID="txtCustomerName" runat="server" class="form-control" Placeholder="Customer Name" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">


                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Dealer Name</label>
                                                    <asp:TextBox ID="txtDealerName" runat="server" class="form-control" Placeholder="Customer Name" />
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>From Date</label>

                                                    <asp:TextBox ID="txtFromDate" runat="server" class="form-control" Placeholder="From Date" />
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>To Date</label>

                                                    <asp:TextBox ID="txtToDate" runat="server" class="form-control" Placeholder="To Date" />
                                                </div>
                                            </div>
                                        </div>

                                        <%-- <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                                        <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary pull-right" />
                                    </form>
                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    All Claims List
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                                    <span class="tools pull-right">

                                        <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                <ProgressTemplate>

                                                    <img src="Images/ajax-loader.gif" />

                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                    </span>
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center" style="overflow-x: scroll">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvMFPLALLClaims" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>



                                                    <asp:TemplateField HeaderText="Claims ID" Visible="false" AccessibleHeaderText="Claims ID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimsID" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimsID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Dealer ID" AccessibleHeaderText="Dealer ID" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SettlementNO" AccessibleHeaderText="SettlementNO" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSettlementNO" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimSettlementID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SAP Claim No" AccessibleHeaderText="SAPClaimNo" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSAPClaimNo" Text='<%#DataBinder.Eval(Container.DataItem,"SAPClaimNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>




                                                    <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim No" AccessibleHeaderText="Claim No" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimNo" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Type" AccessibleHeaderText="Claim Type" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:HiddenField runat="server" ID="hfClaimType" Value='<%#DataBinder.Eval(Container.DataItem,"ClaimTypeName") %>'></asp:HiddenField>
                                                            <asp:Label runat="server" ID="lblClaimType" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimTypeName") %>'></asp:Label>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Dt" AccessibleHeaderText="Claim Dt" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimDt" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ClaimDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>


                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Discount ID" AccessibleHeaderText="Discount ID" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Bill No" AccessibleHeaderText="Bill No" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBillNo" Text='<%#DataBinder.Eval(Container.DataItem,"BillNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO No" AccessibleHeaderText="SO No" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSONo" Text='<%#DataBinder.Eval(Container.DataItem,"SONo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Invoice Dt" AccessibleHeaderText="Invoice Dt" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceDt" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO Date" AccessibleHeaderText="SO Date" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSODate" Text='<%#DataBinder.Eval(Container.DataItem,"SODate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Invoice Amt" AccessibleHeaderText="Invoice Amt" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceAmt" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmt","{0:n2}") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Discount" AccessibleHeaderText="Discount" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDiscount" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Product No" AccessibleHeaderText="Product No" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblProductNo" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Amount" AccessibleHeaderText="Claim Amount" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimAmount" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimAmount","{0:n2}") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Comments" AccessibleHeaderText="Comments" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblComments" Text='<%#DataBinder.Eval(Container.DataItem,"Comments") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">


        $(document).ready(function () {
            $("#divSAP").hide();
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Update SAP Claim No") {
                    $(this).val("Cancel");
                    $("#divSAP").show();
                }
                else {
                    $(this).val("Update SAP Claim No");
                    $("#divSAP").hide();
                }

            });
            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divSAP").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divSAP").hide();

            }

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvALLClaims").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });








    </script>
</asp:Content>
