<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ClaimSettlement.aspx.cs" Inherits="CEMS.WebView.ClaimSettlement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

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
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content">

                <asp:HiddenField ID="hfClaimsId" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>

                <div class="wrapper" style="overflow-x: scroll">


                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    <span class="tools pull-left">
                                        <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                <ProgressTemplate>

                                                    <img src="Images/ajax-loader.gif" />

                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>

                                    </span>
                                    <span class="tools pull-right">
                                        <asp:Button runat="server" ID="btnEdit" OnClick="btnEdit_Click" Text="Settle" CssClass="btn btn-primary" />
                                    </span>
                                    <br />
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center" style="overflow-x: scroll">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" EmptyDataText="There is No Record" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvClaimsSettlement" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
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
                                                    <asp:TemplateField HeaderText="Claims ID" AccessibleHeaderText="Claims ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimsID" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimsID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Dealer ID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim No" AccessibleHeaderText="Claim No" HeaderStyle-CssClass="text-center" >

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimNo" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Type" AccessibleHeaderText="Claim Type" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:HiddenField runat="server" ID="hfClaimType" Value='<%#DataBinder.Eval(Container.DataItem,"ClaimType") %>'></asp:HiddenField>
                                                            <asp:Label runat="server" ID="lblClaimType" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimTypeName") %>'></asp:Label>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Dt" AccessibleHeaderText="Claim Dt" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimDt" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ClaimDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>


                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Discount ID" AccessibleHeaderText="Discount ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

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



                                                    <asp:TemplateField HeaderText="Invoice Amt" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Amt">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceAmt" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmt","{0:n2}") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="Discount" Visible="false" AccessibleHeaderText="Discount" HeaderStyle-CssClass="text-center">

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

                                                    <asp:TemplateField HeaderText="Product Quantity" Visible="false" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Product Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblProductQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"ProductQuantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Amount" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Claim Amount">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimAmount" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimAmount","{0:n2}") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Comments" Visible="false" AccessibleHeaderText="Comments" HeaderStyle-CssClass="text-center">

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
                </body>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">


        $(document).ready(function () {


            $("#ctl00_ContentPlaceHolder1_txtClaimDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtInvoiceDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtSoDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtSettlementDate").datepick({ dateFormat: 'dd M yyyy' });




            $("#divClaimAddNewDetail").hide();
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divClaimAddNewDetail").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divClaimAddNewDetail").hide();
                }

            });
            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divClaimAddNewDetail").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divClaimAddNewDetail").hide();

            }


        });

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvClaimsSettlement").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvClaimsSettlement').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>

</asp:Content>
