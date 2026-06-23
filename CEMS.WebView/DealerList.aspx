<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerList.aspx.cs" Inherits="CEMS.WebView.DealerList" %>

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
    <div class="wrapper" style="overflow-x: scroll">
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <%-- <section>--%>
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />

                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />



                        </header>
                    </div>
                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <%--<div class="row">
            <div class="col-lg-12" style="margin: 20px 0;">
                <div class="col-lg-2">--%>
                            <asp:Button Text="Add New" runat="server" OnClick="btnAddNew_Click" CssClass="btn btn-new" />
                            <%--  </div>--%>
                            <%-- <div class="col-lg-2">--%>
                            <asp:Button Text="Activate" ID="btnActivate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                            <%--</div>--%>
                            <%--   <div class="col-lg-2">--%>
                            <asp:Button Text="DeActivate" ID="btnDeactivate" OnClick="btnDeactivate_Click" runat="server" CssClass="btn btn-primary" />
                            <asp:Button Text="DownloadExcel" ID="btnDownloadExcel" OnClick="btnDownloadExcel_Click" Visible="false" runat="server" CssClass="btn btn-primary" />
                            <%--</div>
            </div>
        </div>--%>
                        </span>
                        <br />
                    </header>
                    <%--<div class="row">--%>

                    <%-- <div class="col-xs-12">--%>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>

                            <asp:GridView runat="server" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvDealer_RowCommand" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" ID="gvDealer" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                                <Columns>
                                    <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">

                                    <ItemTemplate>
                                        <div class="GridCheckBox">
                                            <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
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






                                    <asp:TemplateField HeaderText="DealerID" AccessibleHeaderText="DealerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="DealerCity" AccessibleHeaderText="DealerCity">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDealerCity" Text='<%#DataBinder.Eval(Container.DataItem,"DealerCity") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                        <ItemTemplate>
                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                            <asp:HiddenField runat="server" ID="hdnDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:HyperLink NavigateUrl="#" runat="server" ID="lnkEdit" Text="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("DealerID") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Create Contact" AccessibleHeaderText="Create Contact">

                                        <ItemTemplate>
                                            <%--<asp:LinkButton runat="server" ID="lnkButton" Text="Add Contact" OnClick="lnkButton_Click"></asp:LinkButton>--%>
                                            <asp:LinkButton CommandName="AddContact" CommandArgument='<%# Eval("DealerID") %>' runat="server" CausesValidation="false" ID="lnkAddContact" Text="Add Contact" />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%--  <asp:TemplateField HeaderText="DealerID" AccessibleHeaderText="DealerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>




                                    <%-- <asp:TemplateField HeaderText="SalesOrganization" AccessibleHeaderText="SalesOrganization">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSalesOrganization" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrganization") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="DistributorChannel" AccessibleHeaderText="DistributorChannel">

                                    <ItemTemplate>

                                        <asp:Label runat="server" ID="lblDistributorChannel" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorChannel") %>'></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Division" AccessibleHeaderText="Division">

                                    <ItemTemplate>

                                        <asp:Label runat="server" ID="lblDivision" Text='<%#DataBinder.Eval(Container.DataItem,"Division") %>'></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="AccountGroup" AccessibleHeaderText="AccountGroup">

                                    <ItemTemplate>

                                        <asp:Label runat="server" ID="lblAccountGroup" Text='<%#DataBinder.Eval(Container.DataItem,"AccountGroup") %>'></asp:Label>

                                    </ItemTemplate>

                                </asp:TemplateField>


                               <%-- <asp:TemplateField HeaderText="SearchTerm" AccessibleHeaderText="SearchTerm">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSearchTerm" Text='<%#DataBinder.Eval(Container.DataItem,"SearchTerm") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Street2" AccessibleHeaderText="Street2">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStreet2" Text='<%#DataBinder.Eval(Container.DataItem,"Street2") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Street3" AccessibleHeaderText="Street3">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStreet3" Text='<%#DataBinder.Eval(Container.DataItem,"Street3") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Street4" AccessibleHeaderText="Street4">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStreet4" Text='<%#DataBinder.Eval(Container.DataItem,"Street4") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Street5" AccessibleHeaderText="Street5">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStreet5" Text='<%#DataBinder.Eval(Container.DataItem,"Street5") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>




                                <asp:TemplateField HeaderText="PostalCode" AccessibleHeaderText="PostalCode5">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPostalCode" Text='<%#DataBinder.Eval(Container.DataItem,"PostalCode") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                    --%>



                                    <%-- <asp:TemplateField HeaderText="Country" AccessibleHeaderText="Country">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCountry1" Text='<%#DataBinder.Eval(Container.DataItem,"Country") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>



                                    <%-- <asp:TemplateField HeaderText="RegionStateCode" AccessibleHeaderText="RegionStateCode">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblRegionStateCode" Text='<%#DataBinder.Eval(Container.DataItem,"RegionStateCode") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>




                                    <%--    <asp:TemplateField HeaderText="TermOfPayment" AccessibleHeaderText="TermOfPayment">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTermOfPayment" Text='<%#DataBinder.Eval(Container.DataItem,"TermOfPayment") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="SalesOffice" AccessibleHeaderText="SalesOffice">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSalesOffice" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOffice") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ABCclass" AccessibleHeaderText="ABCclass">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblABCclass" Text='<%#DataBinder.Eval(Container.DataItem,"ABCclass") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Currency" AccessibleHeaderText="Currency">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCurrency" Text='<%#DataBinder.Eval(Container.DataItem,"Currency") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="PriceGroup" AccessibleHeaderText="PriceGroup">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="CuPrProc" AccessibleHeaderText="CuPrProc">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCuPrProc" Text='<%#DataBinder.Eval(Container.DataItem,"CuPrProc") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PriceList" AccessibleHeaderText="PriceList">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPriceList" Text='<%#DataBinder.Eval(Container.DataItem,"PriceList") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="MaxNoOfParDelivery" AccessibleHeaderText="MaxNoOfParDelivery">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMaxNoOfParDelivery" Text='<%#DataBinder.Eval(Container.DataItem,"MaxNoOfParDelivery") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="IncoTerm1 " AccessibleHeaderText="IncoTerm1">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblIncoTerm1" Text='<%#DataBinder.Eval(Container.DataItem,"IncoTerm") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="IncoTerm2" AccessibleHeaderText="IncoTerm2">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblIncoTerm2" Text='<%#DataBinder.Eval(Container.DataItem,"IncoTerm") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="AcAssgnGrp" AccessibleHeaderText="AcAssgnGrp2">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAcAssgnGrp" Text='<%#DataBinder.Eval(Container.DataItem,"AcAssgnGrp") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="TaxClass" AccessibleHeaderText="TaxClass">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTaxClass" Text='<%#DataBinder.Eval(Container.DataItem,"TaxClass") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <%-- <asp:TemplateField HeaderText="SE_OR_SSE" AccessibleHeaderText="SE_OR_SSE">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblSE_OR_SSE" Text='<%#DataBinder.Eval(Container.DataItem,"SE_OR_SSE") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ASM" AccessibleHeaderText="ASM">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblASM" Text='<%#DataBinder.Eval(Container.DataItem,"ASM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="RSM" AccessibleHeaderText="RSM">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblRSM" Text='<%#DataBinder.Eval(Container.DataItem,"RSM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ZSM" AccessibleHeaderText="ZSM">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblZSM" Text='<%#DataBinder.Eval(Container.DataItem,"ZSM") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <%-- <asp:TemplateField HeaderText="ConsigneeCategory" AccessibleHeaderText="ConsigneeCategory">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblConsigneeCategory" Text='<%#DataBinder.Eval(Container.DataItem,"ConsigneeCategory") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <%-- <asp:TemplateField HeaderText="ECC_No" AccessibleHeaderText="ECC_No">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblECC_No" Text='<%#DataBinder.Eval(Container.DataItem,"ECC_No") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ExciseRegNo" AccessibleHeaderText="ExciseRegNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblExciseRegNo" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseRegNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ExciseRange" AccessibleHeaderText="ExciseRange">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblExciseRange" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseRange") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ExciseDivision" AccessibleHeaderText="ExciseDivision">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblExciseDivision" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseDivision") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ExciseCommissionerate" AccessibleHeaderText="ExciseCommissionerate">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblExciseCommissionerate" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseCommissionerate") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ExciseIndicator" AccessibleHeaderText="ExciseIndicator">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblExciseIndicator" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseIndicator") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CSTNumber" AccessibleHeaderText="CSTNumber">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCSTNumber" Text='<%#DataBinder.Eval(Container.DataItem,"CSTNumber") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="VATNumberORLST" AccessibleHeaderText="VATNumberORLST">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblVATNumberORLST" Text='<%#DataBinder.Eval(Container.DataItem,"VATNumberORLST") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PermanentAccntNo" AccessibleHeaderText="PermanentAccntNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPermanentAccntNo" Text='<%#DataBinder.Eval(Container.DataItem,"PermanentAccntNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PANReferenceNo" AccessibleHeaderText="PANReferenceNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPANReferenceNo" Text='<%#DataBinder.Eval(Container.DataItem,"PANReferenceNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Country" AccessibleHeaderText="Country">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblCountry" Text='<%#DataBinder.Eval(Container.DataItem,"Country") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BankKey" AccessibleHeaderText="BankKey">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBankKey" Text='<%#DataBinder.Eval(Container.DataItem,"BankKey") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BankAcNo" AccessibleHeaderText="BankAcNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBankAcNo" Text='<%#DataBinder.Eval(Container.DataItem,"BankAcNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="StreetName" AccessibleHeaderText="StreetName">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStreetName" Text='<%#DataBinder.Eval(Container.DataItem,"StreetName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BankCity" AccessibleHeaderText="BankCity">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBankCity" Text='<%#DataBinder.Eval(Container.DataItem,"BankCity") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="BankBranch" AccessibleHeaderText="BankBranch">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBankBranch" Text='<%#DataBinder.Eval(Container.DataItem,"BankBranch") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="MICR" AccessibleHeaderText="MICR">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblMICR" Text='<%#DataBinder.Eval(Container.DataItem,"MICR") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="IFSC" AccessibleHeaderText="IFSC">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblIFSC" Text='<%#DataBinder.Eval(Container.DataItem,"IFSC") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="BatchAndExpiryPrint" AccessibleHeaderText="BatchAndExpiryPrint">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBatchANDExpiryPrint" Text='<%#DataBinder.Eval(Container.DataItem,"BatchANDExpiryPrint") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="PermanentAcNo" AccessibleHeaderText="PermanentAcNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblPermanentAcNo" Text='<%#DataBinder.Eval(Container.DataItem,"PermanentAcNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>





                                <asp:TemplateField HeaderText="BankPANReferencesNo" AccessibleHeaderText="BankPANReferencesNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblBankPANReferencesNo" Text='<%#DataBinder.Eval(Container.DataItem,"BankPANReferencesNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="FSSAILicense" AccessibleHeaderText="FSSAILicense">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblFSSAILicense" Text='<%#DataBinder.Eval(Container.DataItem,"FSSAILicense") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ValidFrom" AccessibleHeaderText="ValidFrom">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblValidFrom" Text='<%#DataBinder.Eval(Container.DataItem,"ValidFrom") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ValidTo" AccessibleHeaderText="ValidTo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblValidTo" Text='<%#DataBinder.Eval(Container.DataItem,"ValidTo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ServiceTaxRegNo" AccessibleHeaderText="ServiceTaxRegNo">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblServiceTaxRegNo" Text='<%#DataBinder.Eval(Container.DataItem,"ServiceTaxRegNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ContactDataName" AccessibleHeaderText="ContactDataName">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblContactDataName" Text='<%#DataBinder.Eval(Container.DataItem,"ContactDataName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="ContactNumber_Landline" AccessibleHeaderText="ContactNumber_Landline">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblContactNumber_Landline" Text='<%#DataBinder.Eval(Container.DataItem,"ContactNumber_Landline") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ContactNumber_Mobile" AccessibleHeaderText="ContactNumber_Mobile">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblContactNumber_Mobile" Text='<%#DataBinder.Eval(Container.DataItem,"ContactNumber_Mobile") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                                </Columns>
                            </asp:GridView>

                        </div>
                    </div>
                    <%--</div>--%>
                    <%--</div>--%>
                </section>
            </div>
        </div>
    </div>


    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvDealer").dataTable();
            //$("#example1").dataTable();
            $('#gvCustomer').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealer').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>
</asp:Content>
