<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="CustomerList.aspx.cs" Inherits="CEMS.WebView.CustomerList" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
    <%--<section>--%>
    <!--body wrapper start-->
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <%-- <asp:UpdatePanel ID="upLoader" runat="server">
        <ContentTemplate>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                <ProgressTemplate>

                    <img src="Images/ajax-loader.gif" />

                </ProgressTemplate>
            </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>--%>
    <div class="wrapper" style="overflow-x: scroll">
        <!-- Customer list start -->
        <div class="row">
            <div class="col-md-12">
                <section class="panel">

                    <%--<div class="row">
            <div class="col-lg-12" style="margin: 20px 0;">
                <div class="col-lg-2">--%>


                    <header class="panel-heading">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <span class="tools pull-left">
                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                        <ProgressTemplate>
                                            <img src="Images/ajax-loader.gif" />
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </span>
                                <span class="tools pull-right">

                                    <asp:Button Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                                    <%--  </div>--%>
                                    <%-- <div class="col-lg-2">--%>
                                    <asp:Button Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                                    <%-- </div>--%>
                                    <%--  <div class="col-lg-2">--%>
                                    <asp:Button Text="DeActivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />
                                    <asp:Button Text="Set Lat Long" ID="btnSetLatLong" OnClick="btnSetLatLong_Click" runat="server" CssClass="btn btn-primary" />
                                    <asp:Button Text="Download Excel" ID="btnDownloadExcel" Visible="false" OnClick="btnDownloadExcel_Click" runat="server" CssClass="btn btn-primary" />
                                    <%-- </div>
            </div>
        </div>--%>
                                    
                                </span>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnDownloadExcel" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                    </header>
                    <%--<div class="row">--%>

                    <%--<div class="col-xs-12">--%>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>

                            <asp:GridView runat="server" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvCustomer_RowCommand" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvCustomer" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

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




                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                        <ItemTemplate>
                                            <%#DataBinder.Eval(Container.DataItem,"CustomerStatus") %>
                                            <asp:HiddenField runat="server" ID="hdnCustomerID" Value='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%-- 
                                       <asp:TemplateField HeaderText="Dealer ID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="CustomerID" AccessibleHeaderText="DealerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="CustomerName" AccessibleHeaderText="CustomerName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Segment2" AccessibleHeaderText="Segment2">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lbl_segment2" Visible="true" Text='<%#DataBinder.Eval(Container.DataItem,"Segment") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblSegment2" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"CustSegment2") %>'></asp:Label>

                                        </ItemTemplate>

                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Location" AccessibleHeaderText="Location">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblIndustryType1" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Alias" AccessibleHeaderText="Alias">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblAlias" Text='<%#DataBinder.Eval(Container.DataItem,"Alias") %>'></asp:Label>

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="segment1" AccessibleHeaderText="segment1">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblsegment1" Text='<%#DataBinder.Eval(Container.DataItem,"segment1") %>'></asp:Label>

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                      

                                        <asp:TemplateField HeaderText="AccountGroup" AccessibleHeaderText="AccountGroup">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblAccountGroup" Text='<%#DataBinder.Eval(Container.DataItem,"AccountGroup") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CPCDetails" AccessibleHeaderText="CPCDetails">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCPCDetails" Text='<%#DataBinder.Eval(Container.DataItem,"CPCDetails") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CustomerType" AccessibleHeaderText="CustomerType">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerType" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IndustryType 1" AccessibleHeaderText="IndustryType 1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblIndustryType1" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IndustryType 2" AccessibleHeaderText="IndustryType 2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblIndustryType2" Text='<%#DataBinder.Eval(Container.DataItem,"IndustryType2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IndustryType 3" AccessibleHeaderText="IndustryType 3">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblIndustryType3" Text='<%#DataBinder.Eval(Container.DataItem,"IndustryType3") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="IndustryType 4" AccessibleHeaderText="IndustryType 4">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblIndustryType4" Text='<%#DataBinder.Eval(Container.DataItem,"IndustryType4") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IndustryType 5" AccessibleHeaderText="IndustryType 5">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblIndustryType5" Text='<%#DataBinder.Eval(Container.DataItem,"IndustryType5") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="PriceCondition" AccessibleHeaderText="PriceCondition">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPriceCondition" Text='<%#DataBinder.Eval(Container.DataItem,"PriceCondition") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Address1" AccessibleHeaderText="Address1">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblAddress1" Text='<%#DataBinder.Eval(Container.DataItem,"Address1") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <%-- <asp:TemplateField HeaderText="Address2" AccessibleHeaderText="Address2">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblAddress2" Text='<%#DataBinder.Eval(Container.DataItem,"Address2") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>


                                    <%-- <asp:TemplateField HeaderText="Location" AccessibleHeaderText="Location">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblLocation" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                    <%-- <asp:TemplateField HeaderText="Region" AccessibleHeaderText="Region">
                                    <ItemTemplate>
                                        <asp:HiddenField runat="server" ID="hfRegionID" Value='<%#DataBinder.Eval(Container.DataItem,"RegionID") %>'></asp:HiddenField>
                                        <asp:Label runat="server" ID="lblRegion" Text='<%#DataBinder.Eval(Container.DataItem,"Region") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <%--  <asp:TemplateField HeaderText="Distributor" AccessibleHeaderText="Distributor">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDistributor" Text='<%#DataBinder.Eval(Container.DataItem,"Distributor") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="SalesEmployee" AccessibleHeaderText="SalesEmployee">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSalesEmployee" Text='<%#DataBinder.Eval(Container.DataItem,"SalesEmployee") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="ContactPerson" AccessibleHeaderText="ContactPerson">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblContactPerson" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPerson") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Email" AccessibleHeaderText="Email">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblEmail" Text='<%#DataBinder.Eval(Container.DataItem,"Email") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="PhoneNo" AccessibleHeaderText="PhoneNo">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPhoneNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhoneNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Mobile No" AccessibleHeaderText="Mobile No">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblMobileNo" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%--  <asp:TemplateField HeaderText="Land Line No" AccessibleHeaderText="Land Line No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblLandLineNo" Text='<%#DataBinder.Eval(Container.DataItem,"LandLineNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Key Decision Influence Level " AccessibleHeaderText="Key Decision Influence Level ">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblKeyDecisionInfluenceLevel" Text='<%#DataBinder.Eval(Container.DataItem,"KeyDecisionInfluenceLevel") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="MobileNo 2" AccessibleHeaderText="MobileNo 2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblMobileNo2" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNo2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="LandLineNo 2" AccessibleHeaderText="LandLineNo 2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblLandLineNo2" Text='<%#DataBinder.Eval(Container.DataItem,"LandLineNo2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Key Decision Influence level2" AccessibleHeaderText="Key Decision Influence level2">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblKeyDecisionInflulevel" Text='<%#DataBinder.Eval(Container.DataItem,"KeyDecisionInflulevel") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="EccNo" AccessibleHeaderText="EccNo">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblEccNo" Text='<%#DataBinder.Eval(Container.DataItem,"EccNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ExciseRegNo" AccessibleHeaderText="ExciseRegNo">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciseRegNo" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseRegNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Excise range" AccessibleHeaderText="Excise range">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciserange" Text='<%#DataBinder.Eval(Container.DataItem,"Exciserange") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Excise Division" AccessibleHeaderText="Excise Division">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciseDivision" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseDivision") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Excise Commissionrate" AccessibleHeaderText="Excise Commissionrate">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciseCommissionrate" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseCommissionrate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Excise Indicator" AccessibleHeaderText="Excise Indicator">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblExciseIndicator" Text='<%#DataBinder.Eval(Container.DataItem,"ExciseIndicator") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CST Number" AccessibleHeaderText="CST Number">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCSTNumber" Text='<%#DataBinder.Eval(Container.DataItem,"CSTNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="VAT Number orLST" AccessibleHeaderText="VAT Number orLST">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblVATNumberorLST" Text='<%#DataBinder.Eval(Container.DataItem,"VATNumberorLST") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Permanent Acc No" AccessibleHeaderText="Permanent Acc No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPermanentAccNo" Text='<%#DataBinder.Eval(Container.DataItem,"PermanentAccNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="PAN Reference No" AccessibleHeaderText="PAN Reference No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPANReferenceNo" Text='<%#DataBinder.Eval(Container.DataItem,"PANReferenceNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Country" AccessibleHeaderText="Country">
                                            <ItemTemplate>


                                                <asp:HiddenField runat="server" ID="hfCountryID" Value='<%#DataBinder.Eval(Container.DataItem,"CountryID") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblCountry" Text='<%#DataBinder.Eval(Container.DataItem,"Country") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bank Key" AccessibleHeaderText="Bank Key">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBankKey" Text='<%#DataBinder.Eval(Container.DataItem,"BankKey") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bank Acc No" AccessibleHeaderText="Bank Acc No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBankAccNo" Text='<%#DataBinder.Eval(Container.DataItem,"BankAccNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Street Name" AccessibleHeaderText="Street Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStreetName" Text='<%#DataBinder.Eval(Container.DataItem,"StreetName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bank Branch" AccessibleHeaderText="Bank Branch">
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

                                        <asp:TemplateField HeaderText="Batch And Expiry Print" AccessibleHeaderText="Batch And Expiry Print">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBatchAndExpiryPrint" Text='<%#DataBinder.Eval(Container.DataItem,"BatchAndExpiryPrint") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Receiving Point" AccessibleHeaderText="Receiving Point">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblReceivingPoint" Text='<%#DataBinder.Eval(Container.DataItem,"ReceivingPoint") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Unloading Point" AccessibleHeaderText="Unloading Point">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblUnloadingPoint" Text='<%#DataBinder.Eval(Container.DataItem,"UnloadingPoint") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Department No" AccessibleHeaderText="Department No">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDepartmentNo" Text='<%#DataBinder.Eval(Container.DataItem,"DepartmentNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="FSSAI License" AccessibleHeaderText="FSSAI License">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblFSSAILicense" Text='<%#DataBinder.Eval(Container.DataItem,"FSSAILicense") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Valid From" AccessibleHeaderText="Valid From">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblValidFrom" Text='<%#DataBinder.Eval(Container.DataItem,"ValidFrom") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Valid To" AccessibleHeaderText="Valid To">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblValidTo" Text='<%#DataBinder.Eval(Container.DataItem,"ValidTo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                    <%--  <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                    <ItemTemplate>
                                        <asp:HyperLink NavigateUrl="#" runat="server" ID="lnkEdit" Text="Edit" />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("CustomerID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">

                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("CustomerID") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Create Contact" AccessibleHeaderText="Create Contact">

                                        <ItemTemplate>
                                            <%--<asp:LinkButton runat="server" ID="lnkButton" Text="Add Contact" OnClick="lnkButton_Click"></asp:LinkButton>--%>
                                            <asp:LinkButton CommandName="AddContact" CommandArgument='<%# Eval("CustomerID") %>' runat="server" CausesValidation="false" ID="lnkAddContact" Text="Add Contact" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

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
    <%--</section>--%>




    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvCustomer").dataTable();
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
            $('#ctl00_ContentPlaceHolder1_gvCustomer').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>


</asp:Content>
