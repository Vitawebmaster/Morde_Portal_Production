<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Schemes.aspx.cs" Inherits="CEMS.WebView.Schemes" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/CtrlSchemeGrid.ascx" TagPrefix="uc1" TagName="CtrlSchemeGrid" %>
<%@ Register Src="~/UserControls/CtrlStateSchemeGrid.ascx" TagPrefix="uc1" TagName="CtrlStateSchemeGrid" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content">
        <asp:HiddenField runat="server" ID="hfDiscountID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfItemID" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:Panel ID="pnlYogesh" runat="server" />

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Discounted Header
                           
                        </header>
                        <asp:TextBox runat="server" ID="txtDiscountId" Text="0" Visible="false" />
                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                            <ContentTemplate>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Discount Name</label>
                                                <asp:TextBox ID="txtDiscountName" runat="server" class="form-control" placeholder="Discount Name"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvDiscountName" ErrorMessage="*" ControlToValidate="txtDiscountName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Discount Category</label>
                                                <asp:DropDownList runat="server" ID="ddlDiscountCategory" OnSelectedIndexChanged="ddlDiscountCategory_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="*" ControlToValidate="ddlDiscountCategory" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Start Date</label>
                                                <asp:TextBox ID="txtStartdate" runat="server" ValidationGroup="vgSubmit" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>End Date</label>
                                                <asp:TextBox runat="server" ID="txtEndDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                            </div>
                                        </div>
                                        <%--<asp:DropDownList runat="server" ID="ddlDiscountBy" AutoPostBack="true" class="form-control" Visible="false"></asp:DropDownList>--%>
                                        <asp:DropDownList runat="server" ID="ddlDiscountBy" OnSelectedIndexChanged="ddlDiscountBy_SelectedIndexChanged" AutoPostBack="true" class="form-control" Visible="false"></asp:DropDownList>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Schemes</label>
                                                <asp:DropDownList runat="server" ID="ddlSchemestype" OnSelectedIndexChanged="ddlSchemestype_SelectedIndexChanged" AutoPostBack="true" class="form-control">
                                                    <asp:ListItem Text="Select" />
                                                    <asp:ListItem Text="Yes" />
                                                    <asp:ListItem Text="No" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row" id="divSchemeDiscription" visible="false" runat="server">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Scheme Discription</label>
                                                <asp:TextBox ID="txtSchemeDiscription" runat="server" class="form-control" TextMode="MultiLine" placeholder="Scheme Discription"></asp:TextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rfvDiscountName" ErrorMessage="*" ControlToValidate="txtDiscountName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <header class="panel-heading">
                                    Discount Details
                                </header>

                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Product Code</label>
                                                    <asp:TextBox ID="txtProductCode" runat="server" class="form-control" OnTextChanged="txtProductCode_TextChanged" AutoPostBack="true" placeholder="Product Code" Font-Size="X-Large" Height="50px"></asp:TextBox></h4>
                                                <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductCode"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Product Description</label>
                                                    <asp:TextBox ID="txtProductDescription" Enabled="false" runat="server" class="form-control" OnTextChanged="txtProductDescription_TextChanged" AutoPostBack="true" placeholder="Product Description" Font-Size="X-Large" Height="50px"></asp:TextBox></h4>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductDescription"
                                                    UseContextKey="true"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <%-- <asp:RequiredFieldValidator ID="rfvDescription" ErrorMessage="*" ControlToValidate="txtProductDescription" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                                            </div>

                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <h4>
                                                    <%--     <label >Add</label></h4>--%>
                                                    <%-- <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>--%>
                                                    <div>
                                                        <h4>
                                                            <asp:ImageButton ID="imgAddproduct" Visible="false" ImageUrl="~/Images/plus-brown.png" runat="server" OnClick="imgAddproduct_Click" Height="1em" /></h4>
                                                    </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Discount Type</label>
                                                <asp:DropDownList runat="server" ID="ddlDiscountType" class="form-control"></asp:DropDownList>
                                                <%-- <asp:RequiredFieldValidator ID="rfvDiscountType" ErrorMessage="*" ControlToValidate="ddlDiscountType" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Discount Value</label>
                                                <asp:TextBox ID="txtDiscountValue" onkeypress="return ValDigit(this);" runat="server" class="form-control"></asp:TextBox>


                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div>
                                                <br />
                                                <asp:CheckBox Text="Scheme on same product" ID="chkSchemeProduct" OnCheckedChanged="chkSchemeProduct_CheckedChanged" AutoPostBack="true" Checked="false" runat="server" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row" runat="server" id="divScheme" visible="false">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Scheme Discount Type</label>
                                                <asp:DropDownList runat="server" ID="ddlSchemeType2" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div id="1" class="col-md-3">
                                            <div id="2" class="form-group">
                                                <label>Scheme Discount Value</label>
                                                <asp:TextBox ID="txtSchemevalue2" runat="server" onkeypress="return ValDigit(this);" class="form-control" placeholder="Discount Value"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <asp:Button ID="btnAddproduct" Visible="false" Text="Add" runat="server" CssClass="btn btn-primary pull-right " OnClick="btnAddproduct_Click" />
                                    <asp:Button ID="btnAddScheme" Visible="false" Text="Add Scheme" CssClass="btn btn-primary pull-right " runat="server" OnClick="btnAddScheme_Click" />
                                </div>
                                <div class="panel-body">
                                    <br />
                                    <asp:GridView ID="grvproduct" runat="server" OnRowDeleting="grvproduct_RowDeleting" OnRowDataBound="grvproduct_RowDataBound" OnSelectedIndexChanged="grvproduct_SelectedIndexChanged" CssClass="table table-striped table-bordered" BorderColor="#0073bf" RowStyle-Width="100px" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:CommandField ShowDeleteButton="True" ButtonType="Button" />
                                            <asp:TemplateField HeaderText="Item No" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' Visible="false" runat="server"></asp:Label>
                                                    <asp:Label ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ProductCode") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProductDescription" Text='<%#DataBinder.Eval(Container.DataItem,"ProductDescription") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Discount Type" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Value" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Discount Type" HeaderStyle-CssClass="center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSchemeType" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeDiscountType") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Value" HeaderStyle-CssClass="center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSchemevalue" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeDiscountValue") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Is Scheme" HeaderStyle-CssClass="center" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIsScheme" Text='<%#DataBinder.Eval(Container.DataItem,"IsSchemeproducrS") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>







                                <div class="panel-body" id="Example" runat="server" visible="false">
                                    <div class="row">
                                        <header class="panel-heading">
                                            Scheme Product
                                        </header>
                                    </div>
                                    <br />
                                    <br />
                                    <%--  <div class="panel-body">--%>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Discount Product</label>
                                                    <asp:TextBox ID="txtSchemeproductcode" OnTextChanged="txtSchemeproductcode_TextChanged" AutoPostBack="true" runat="server" class="form-control" placeholder="Product Code" Font-Size="X-Large" Height="50px"></asp:TextBox></h4>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtSchemeproductcode"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Product Description</label>
                                                    <asp:TextBox ID="txtSchemeProductDescription" runat="server" Enabled="false" class="form-control" OnTextChanged="txtSchemeProductDescription_TextChanged" AutoPostBack="true" placeholder="Product Description" Font-Size="X-Large" Height="50px"></asp:TextBox></h4>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtSchemeProductDescription"
                                                    UseContextKey="true"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Discount Type</label>
                                                <asp:DropDownList runat="server" ID="ddlSchemeDiscountType" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div id="1" class="col-md-3">
                                            <div id="2" class="form-group">
                                                <label>Discount Value</label>
                                                <asp:TextBox ID="txtSchemeDiscountValue" runat="server" onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" class="form-control" placeholder="Discount Value"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <asp:Button ID="btnAddschemeproduct" Text="Add" runat="server" CssClass="btn btn-primary pull-right " OnClick="btnAddschemeproduct_Click" />

                                </div>
                                <asp:GridView ID="grvschemeproduct" runat="server" OnRowDeleting="grvschemeproduct_RowDeleting" OnRowDataBound="grvschemeproduct_RowDataBound" CssClass="table table-striped table-bordered" BorderColor="#0073bf" RowStyle-Width="100px" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:CommandField ShowDeleteButton="True" ButtonType="Button" />
                                        <asp:TemplateField HeaderText="Item No" HeaderStyle-CssClass="center">
                                            <ItemTemplate>

                                                <asp:Label ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' Visible="false" runat="server"></asp:Label>
                                                <asp:Label ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeProductCode") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProductDescription" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeProductDescription") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Scheme Type" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeDiscountType") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Scheme Value" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeDiscountValue") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Discount Type" HeaderStyle-CssClass="center" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBaseDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Value" HeaderStyle-CssClass="center" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBaseDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                                <header class="panel-heading">
                                    Assignment 
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Assign To</label>
                                                <asp:DropDownList runat="server" ID="ddlAssignTo" OnSelectedIndexChanged="ddlAssignTo_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                <%--<asp:RequiredFieldValidator ID="rfvAssignTo" ErrorMessage="*" ControlToValidate="ddlAssignTo" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Segment2</label>
                                                <asp:DropDownList runat="server" ID="ddlSegment2" OnSelectedIndexChanged="ddlSegment2_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Segment1</label>
                                                <asp:DropDownList runat="server" ID="ddlSegment1" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>CPC Group</label>
                                                <asp:DropDownList runat="server" ID="ddlCPCGroup" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Dealer Name</label>
                                                <asp:DropDownList runat="server" ID="ddlCustomerName" OnSelectedIndexChanged="ddlCustomerName_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Dealer's Customer</label>
                                                <%--<div class="validator">
                                                        <cc1:autocompleteextender id="autocustomername" runat="server" servicemethod="getcustomers"
                                                            minimumprefixlength="1"
                                                            completioninterval="100" enablecaching="false" completionsetcount="10"
                                                            targetcontrolid="txtcustname"
                                                            usecontextkey="true"
                                                            onclientitemselected="clientitemselected"
                                                            completionlistcssclass="completionlist"
                                                            completionlistitemcssclass="listitem"
                                                            completionlisthighlighteditemcssclass="itemhighlighted">
                                                        </cc1:autocompleteextender>
                                                        <asp:hiddenfield id="hfcustomerid" runat="server" />
                                                    </div>
                                                    <asp:textbox cssclass="form-control"  placeholder="customer name" autopostback="true" id="txtCustName" ontextchanged="txtcustname_textchanged" runat="server" />--%>
                                                <%--  <asp:TextBox ID="txtDealersCustomer" runat="server" class="form-control" placeholder="Product Code" AutoPostBack="true"></asp:TextBox>--%>
                                                <asp:DropDownList runat="server" ID="ddlDealersCustomer" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                         <div class="col-md-3">
                                            <div class="form-group">
                                                <label>State Name</label>
                                               
                                                <asp:DropDownList runat="server" ID="ddlStateName" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:Button ID="btnAddDetails" runat="server" Text="+ Add" OnClick="btnAddDetails_Click"  CssClass="btn btn-primary pull-right" />
                                            </div>
                                        </div>
                                    </div>

                                    <%--<div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <asp:Button ID="btnAddDetails1" runat="server" Text="+ + Add" OnClick="btnAddDetails1_Click" CssClass="btn btn-primary pull-right" />
                                            </div>
                                        </div>
                                    </div>--%>

                                     <div class="row">
                                                <div class="col-md-12">
                                                    <div class="form-group">

                                                         <uc1:CtrlSchemeGrid runat="server" ID="CtrlSchemeGrid" />
                                                          

                                                    </div>
                                                     <div class="form-group">

                                                         <uc1:CtrlStateSchemeGrid runat="server" ID="CtrlStateSchemeGrid" />
                                                          

                                                    </div>
                                                </div>
                                            </div>
                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right " OnClick="btnSubmit_Click" />
                                </div>
                                <asp:TextBox ID="txtClaimGeneration" runat="server" class="form-control" placeholder="Claim Generation" Visible="false"></asp:TextBox>
                                <br />
                            </ContentTemplate>
                        </asp:UpdatePanel>



                    </section>

                </div>



            </div>

            <div class="row">
                <asp:UpdatePanel runat="server" ID="gvUpdatePanel">
                    <ContentTemplate>
                        <div class="col-md-12">
                            <section class="panel">



                                <div class="panel-body">
                                    <div class="adv-table">

                                        <div class="display table table-striped" align="center">

                                            <asp:Panel ID="panel1" runat="server" ScrollBars="Horizontal">
                                                <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvDiscount" AutoGenerateColumns="false" UseAccessibleHeader="true" Visible="false">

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


                                                        <asp:TemplateField HeaderText="Discount ID" AccessibleHeaderText="Discount ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>



                                                        <asp:TemplateField HeaderText="Discount By" AccessibleHeaderText="Discount By">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                <asp:HiddenField runat="server" ID="hfDiscountBy" Value='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:HiddenField>
                                                                <asp:Label runat="server" Visible="false" ID="lblDiscountBy" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountBy") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Category" AccessibleHeaderText="Discount Category">
                                                            <ItemTemplate>
                                                                <asp:HiddenField runat="server" ID="hfDiscountCategory" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountCategoryID") %>'></asp:HiddenField>
                                                                <asp:Label runat="server" ID="lblDiscountCategory" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountCategory") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Product Code" AccessibleHeaderText="Product Code">
                                                            <ItemTemplate>
                                                                <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:HiddenField>
                                                                <asp:Label runat="server" ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Product Discription" AccessibleHeaderText="Product Discription">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblProductDiscription" Text='<%#DataBinder.Eval(Container.DataItem,"ProductDescription") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Discount Name" AccessibleHeaderText="Discount Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Type" AccessibleHeaderText="Discount Type">
                                                            <ItemTemplate>
                                                                <asp:HiddenField runat="server" ID="hfDiscountType" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountTypeID") %>'></asp:HiddenField>
                                                                <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Value" AccessibleHeaderText="Discount Value">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Assign To" AccessibleHeaderText="Assign To">
                                                            <ItemTemplate>
                                                                <asp:HiddenField runat="server" ID="hfAssignTo" Value='<%#DataBinder.Eval(Container.DataItem,"AssignToID") %>'></asp:HiddenField>
                                                                <asp:Label runat="server" ID="lblAssignTo" Text='<%#DataBinder.Eval(Container.DataItem,"AssignTo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Assignment Value" AccessibleHeaderText="Assignment Value">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblAssignmentValue" Text='<%#DataBinder.Eval(Container.DataItem,"AssignmentValue") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Claim Generation" AccessibleHeaderText="Claim Generation">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblClaimGeneration" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimGeneration") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStartdate" Text='<%#DataBinder.Eval(Container.DataItem,"Startdate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" Text="Edit" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server"></asp:LinkButton>

                                                            </ItemTemplate>
                                                            <ItemStyle />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>

                            </section>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>

        </div>
    </section>
    <script type="text/javascript">
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartdate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();

            $('#gvTransportType').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("New");
                    $("#collapseExample").hide();
                }

            });





            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });


        });


        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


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

        //function Comma(Num) { //function to add commas to textboxes
        //    Num += '';
        //    Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
        //    Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
        //    x = Num.split('.');
        //    x1 = x[0];
        //    x2 = x.length > 1 ? '.' + x[1] : '';
        //    var rgx = /(\d+)(\d{3})/;
        //    while (rgx.test(x1))
        //        x1 = x1.replace(rgx, '$1' + ',' + '$2');
        //    return x1 + x2;
        //}

    </script>
</asp:Content>
