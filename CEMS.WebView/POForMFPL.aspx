<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" Inherits="POForMFPL" CodeBehind="POForMFPL.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
    <asp:ScriptManager runat="server" EnablePageMethods="true" />

    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content" style="overflow-x: scroll">

        <div class="wrapper">
            <!-- Vendor details start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Header Data
                            <span class="tools pull-right">
                                <div class="profile-pic pull-left">
                                    <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                </div>
                                <a class="fa fa-chevron-down" href="javascript:;"></a>
                            </span>
                        </header>
                        <%--<div class="panel-body">--%>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel4">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <div class="form-group">
                                                        <h4><strong>Morde Food Pvt. Ltd.</strong></h4>
                                                        <h5>Door No. 55/ 1, Victoria Building</h5>
                                                        <h5>Dr. Ambedkar Road, Byculla East</h5>
                                                        <h5>Mumbai - 400027</h5>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-8">
                                                <h5 class="pull-right">
                                                    <strong>Date:
                                                <asp:Label ID="txtPOCreation" runat="server" OnLoad="txtPOCreation_Load"></asp:Label></strong> </h5>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="form-group">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <%--<asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true" ID="rfDeliveryDate" ControlToValidate="txtPODelvDate" ValidationGroup="vgItems" runat="server" />--%>
                                                        <label>Dispatch Date</label>
                                                        <asp:TextBox ID="txtPODelvDate" OnTextChanged="txtPODelvDate_TextChanged" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>


                                                    </div>
                                                </div>
                                                <div class="col-md-3 hidden">
                                                    <div class="form-group">
                                                        <label>Payment Term</label>
                                                        <asp:TextBox runat="server" ID="txtPaymentterms" CssClass="form-control" />
                                                        <%--<asp:DropDownList ID="ddlPaymentTerm" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>PO Type</label>
                                                        <asp:DropDownList ID="ddlPOtype1" CssClass="form-control" OnSelectedIndexChanged="ddlPOtype1_SelectedIndexChanged" AutoPostBack="true" runat="server"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Customer</label>
                                                        <asp:DropDownList ID="ddlPriceCustList" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-3" id="divPriceType" runat="server">
                                                    <div class="form-group">
                                                        <label>Price Type</label>
                                                        <asp:DropDownList ID="ddlPriceTYpe" CssClass="form-control" runat="server">
                                                            <asp:ListItem Text="New" Value="1" />
                                                            <asp:ListItem Text="Old" Value="2" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">

                                         <%--   <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>C-Form</label>
                                                    <asp:DropDownList ID="ddlIsForm" runat="server" CssClass="form-control">
                                                        <asp:ListItem Text="Select" />
                                                        <asp:ListItem Text="Yes" Value="1" />
                                                        <asp:ListItem Text="No" Value="2" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>--%>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Inco Term</label>
                                                    <asp:DropDownList ID="ddlincoterm" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Shipping From</label>
                                                    <asp:DropDownList ID="ddlFactory" CssClass="form-control" runat="server">
                                                        <asp:ListItem Value="0" Text="Select" />
                                                        <asp:ListItem Value="13" Text="Manchar" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3" style="color: cornflowerblue">
                                                <div class="form-group">
                                                    <label>Raise PO</label>
                                                    <asp:DropDownList ID="ddlSendToSAP" BackColor="#99ccff" runat="server" CssClass="form-control">
                                                        <asp:ListItem Text="Select" />
                                                        <asp:ListItem Text="Yes" Value="1" />
                                                        <asp:ListItem Text="No" Value="2" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row" style="display: none;">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Vendor Name</label>
                                                    <asp:TextBox ID="txtven" ReadOnly="true" runat="server" AutoPostBack="true" ToolTip="Vendor Name" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Mobile Number</label>
                                                    <asp:TextBox ID="txtvencon" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Address</label>
                                                    <asp:TextBox runat="server" ReadOnly="true" ID="txtvenadd" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row" style="display: none;">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Address2</label>
                                                    <asp:TextBox runat="server" ReadOnly="true" ID="txtvenadd2" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:TextBox ID="ddlVenState" ReadOnly="true" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>District</label>
                                                    <asp:TextBox ID="ddlVenDistrict" ReadOnly="true" CssClass="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row" style="display: none;">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Pincode</label>
                                                    <asp:TextBox ID="txtvenpincode" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Payment Term</label>

                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>IncoTerm</label>

                                                </div>
                                            </div>
                                        </div>

                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                    <ContentTemplate>
                                        <div class="row" style="display: none;">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="control-label">Purchase Order No</label>
                                                    <asp:TextBox ID="txtPOMFPL" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="control-label">PO Type</label>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Shipping From</label>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status</label>
                                                    <asp:DropDownList ID="ddlPOStatus1" CssClass="form-control" Enabled="false" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>


                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                                    <ContentTemplate>
                                        <div class="row" style="display: none;">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="control-label">Revision No</label>
                                                    <asp:TextBox ID="txtrevNumber" Visible="false" CssClass="form-control" Enabled="false" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <%--  <asp:Panel runat="server" Visible="false" CssClass="alert alert-success" ID="panelSuccess">
                                                <a href="#" class="close" data-dismiss="alert">&times;</a>
                                                <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                            </asp:Panel>
                                            <asp:Panel runat="server" Visible="false" CssClass="alert alert-danger" ID="panelFailiure">
                                                <a href="#" class="close" data-dismiss="alert">&times;</a>
                                                <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                            </asp:Panel>--%>
                                        </div>



                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </div>

                    </div>
                </div>
            </div>


            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel3">
                <ContentTemplate>

                    <div role="form" class="forms-title">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="panel">
                                    <!-- Item details start -->
                                    <header class="panel-heading">
                                        Item Data
                      <span class="tools pull-right">
                          <a class="fa fa-chevron-down" href="javascript:;"></a>
                      </span>
                                    </header>
                                    <div class="panel-body">
                                        <div id="ForHideView" runat="server">
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>Item Description</label>
                                                        <asp:TextBox ID="txtDiscription" PlaceHolder="Description" Height="50px" Font-Size="X-Large" AutoPostBack="true" OnTextChanged="txtDiscription_TextChanged" CssClass="form-control" runat="server" />
                                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtDiscription"
                                                            UseContextKey="true"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                        <asp:HiddenField runat="server" Value="-1" ID="hdnItemId" />

                                                    </div>
                                                </div>

                                                <div class="col-md-1 ">
                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel3" DisplayAfter="0">
                                                        <ProgressTemplate>

                                                            <img src="Images/ajax-loader.gif" />

                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Quantity</label>
                                                        <asp:DropDownList ID="ddlUOM" CssClass="form-control" Enabled="false" Visible="false" runat="server"></asp:DropDownList>
                                                        <asp:TextBox CssClass="form-control text-right" PlaceHolder="Quantity" MaxLength="10" ID="txtQty" runat="server" onkeypress="return onlyNumbers(this);" OnTextChanged="txtQty1_TextChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>
                                                <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtSearchProd"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:TextBox CssClass="form-control" Visible="false" PlaceHolder="Item Code" ID="txtSearchProd" Enabled="false" AutoPostBack="true" OnTextChanged="txtSearchProd_TextChanged" runat="server" />

                                                <div class="col-md-1">
                                                    <div class="form-group">
                                                        <label>UOM</label>
                                                        <asp:DropDownList CssClass="form-control " PlaceHolder="Alt UOM" ID="ddlAltUOM" runat="server"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-2 pull-left">
                                                    <div class="form-group">
                                                        <label>Quantity in KG</label>
                                                        <asp:TextBox CssClass="form-control" PlaceHolder="Quantity" Enabled="false" MaxLength="10" ID="txtQuantityKG" runat="server" onkeypress="return onlyNumbers(this);" />
                                                    </div>
                                                </div>
                                                <div class="col-md-2 pull-left">
                                                    <div class="form-group">
                                                        <label>DLP</label>
                                                        <asp:TextBox ID="txtDLP" PlaceHolder="Dealer Landed Price" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="form-group col-md-2 hidden">

                                                    <label>FOC</label>
                                                    <asp:DropDownList runat="server" Width="75px" ID="ddlFreeofCharge" AutoPostBack="true" OnSelectedIndexChanged="ddlFreeofCharge_SelectedIndexChanged" CssClass="form-control">
                                                        <asp:ListItem Text="No" Value="0" />
                                                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                                <div class="form-group col-md-3 ">
                                                    <br />
                                                    <asp:Button Text="Clear" CssClass="btn btn-primary" OnClick="btnClear_Click" CausesValidation="false" ID="btnClear" runat="server" />
                                                    <asp:Button ID="btnAdd" Text="Add" ValidationGroup="vgItems" CssClass="btn btn-primary" runat="server" OnClick="btnAdd_Click"></asp:Button>
                                                </div>
                                            </div>
                                            <div class="row" style="display: none">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Quantity</label>

                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Dealer Landed Price</label>
                                                        <%-- <asp:TextBox ID="txtDLP" PlaceHolder="Dealer Landed Price" CssClass="form-control" runat="server"></asp:TextBox>--%>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-4" style="display: none;">
                                                    <div class="form-group">
                                                        <label>Item Price</label>
                                                        <asp:TextBox ID="txtItemPrice" PlaceHolder="Item Price" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <%-- <div class="form-group col-md-3">

                                                <label>Free Of Charge</label>
                                                <asp:DropDownList runat="server" ID="ddlFreeofCharge" AutoPostBack="true" OnSelectedIndexChanged="ddlFreeofCharge_SelectedIndexChanged" CssClass="form-control">
                                                    <asp:ListItem Text="No" Value="0" />
                                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                </asp:DropDownList>

                                            </div>--%>
                                                <div class="form-group col-md-3" id="divReason" runat="server" visible="false">
                                                    <label>Reason For Rejection</label>
                                                    <asp:DropDownList runat="server" AutoPostBack="true" CssClass="form-control" OnSelectedIndexChanged="ddlReasonRejection_SelectedIndexChanged" ID="ddlReasonRejection"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <%--<div class="col-md-12 text-right">
                                                <asp:Button Text="Clear" CssClass="btn btn-primary" OnClick="btnClear_Click" CausesValidation="false" ID="btnClear" runat="server" />
                                                <asp:Button ID="btnAdd" Text="Add" CssClass="btn btn-primary" runat="server" OnClick="btnAdd_Click"></asp:Button>
                                            </div>--%>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div>
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <asp:Repeater runat="server" OnItemCommand="rpChild_ItemCommand" OnItemDataBound="rptMyCart_ItemDataBound" ID="rptMyCart">
                                                            <HeaderTemplate>
                                                                <table class="table table-bordered table-striped">
                                                                    <thead>
                                                                        <tr>
                                                                            <th class="text-left">Item No</th>
                                                                            <th class="text-left">Item Description</th>
                                                                            <th class="text-center">Payable To MFPL/Unit</th>
                                                                            <th class="text-center">Quantity</th>
                                                                            <%--<th class="text-center">Base UOM</th>--%>

                                                                            <th class="text-center">Item Value</th>

                                                                        </tr>
                                                                    </thead>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblSAPItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SAPItemNo") %>' />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label Visible="false" ID="lblModelNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemCode") %>' />
                                                                            <asp:Label ID="lblItemIndex" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"index") %>' />
                                                                            <asp:Label ID="Label1" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POItemPriceID") %>' />
                                                                            <asp:Label ID="Label2" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POItemID") %>' />
                                                                            <asp:Label ID="Label3" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ModelID") %>' />
                                                                            <asp:Label ID="lblPOItemStatusId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"POItemStatusId") %>' runat="server" />
                                                                            <asp:Label ID="IsActive" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive") %>' runat="server" />
                                                                            <div class="row">
                                                                                <div class="col-md-8">

                                                                                    <strong>
                                                                                        <%# DataBinder.Eval(Container.DataItem, "Description") %>
                                                                                        <asp:Label ID="lblItemCode" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ModelID") %>' />

                                                                                    </strong>
                                                                                    <%--<p>Service Four Description Lorem ipsum dolor sit amet.</p>--%>
                                                                                    <%--<h4>Dealer: 1 | MFPL</h4>--%>
                                                                                    <br />
                                                                                    BUOM: 
                                            <asp:Label ID="lblBUOMName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"altUOM") %>' />
                                                                                    ,
                                                                   
                                                                    MRP:
                                            <i class="fa fa-rupee"></i>
                                                                                    <asp:Label ID="lblMRPValue" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"MRP") %>' />

                                                                                </div>

                                                                                <div class="col-md-4">

                                                                                    <asp:LinkButton ID="lnkEdit" CommandName="Edit" CommandArgument='<%# Eval("SAPItemNo") %>' Text="Edit" runat="server"></asp:LinkButton>
                                                                                    |
                                                                                    <asp:LinkButton ID="lnkDelete" CommandName="Delete" CommandArgument='<%# Eval("SAPItemNo") %>' Text="Delete" runat="server"></asp:LinkButton>
                                                                                    |
                                                                                    <asp:HyperLink NavigateUrl="#" data-toggle="modal" data-target="#compose-modal" onclick='<%# string.Format("javascript:DisplayItemPriceInfo(\"{0}\")",Eval("index")) %>' runat="server" ID="lnk2" Text="View" />

                                                                                </div>
                                                                            </div>

                                                                        </td>
                                                                        <td class="text-center"><i class="fa fa-rupee"></i>
                                                                            <asp:Label ID="lbllblDLP" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Subtotal") %>' /></strong></td>
                                                                        <td class="text-center">
                                                                            <asp:Label ID="lblBQTY" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOMKG") %>' /></strong></td>


                                                                        <td class="text-center"><i class="fa fa-rupee"></i>
                                                                            <asp:Label ID="lblItemPrice" runat="server" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"DLPQty")).ToString("#,##0.##") %>' /></strong></td>

                                                                    </tr>

                                                                </tbody>

                                                            </ItemTemplate>

                                                            <FooterTemplate>
                                                                <tr>
                                                                    <td></td>
                                                                    <td></td>
                                                                    <td><strong>Grand Total</strong></td>
                                                                    <td class="text-center">
                                                                        <asp:Label ID="lblTotQty" runat="server"></asp:Label></td>
                                                                    <td class="text-center"><strong><i class="fa fa-rupee"></i>
                                                                        <asp:Label ID="txtSumItems" runat="server"></asp:Label></td>
                                                                </tr>
                                                                </table>
                                                            </FooterTemplate>

                                                        </asp:Repeater>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--   <asp:Panel ID="pnlParts" runat="server" CssClass="modalPopup" align="center" Style="display: block">
                                            <div style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                                                <table style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                                                    <tr>
                                                        <td>
                                                            <div class="modal-body">
                                                                <h3>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelSuccess">
                                                                        <%--   <a href="#" class="close" data-dismiss="alert">&times;</a>--%>
                                                                        <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                                    </asp:Panel>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelFailiure">
                                                                        <%--  <a href="#" class="close" data-dismiss="alert">&times;</a>--%>
                                                                        <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                                                    </asp:Panel>

                                                                </h3>
                                                                <div class="modal-footer">
                                                                    <asp:Button runat="server" class="btn btn-primary" Text="OK" ID="btnok" data-dismiss="modal" OnClick="btnok_Click" />
                                                                </div>
                                                            </div>

                                                        </td>
                                                    </tr>

                                                </table>
                                            </div>
                                        </asp:Panel>-->
                                        <!--    <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />

                                        <!-- ModalPopupExtender -->
                                        <!--   <cc1:ModalPopupExtender ID="Mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                                            BackgroundCssClass="modalBackground">
                                        </cc1:ModalPopupExtender>-->
                                        <div class="row">
                                            <asp:HiddenField runat="server" Value="0" ID="hdnPurchaseOrderId" />
                                            <asp:HiddenField runat="server" Value="0" ID="hdnModelId" />
                                            <div class="col-md-12">
                                                <span class="title-tools pull-right">
                                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                                </span>
                                            </div>
                                        </div>
                                    </div>

                                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                                    <div class='modal fade' id='compose-modal' style='z-index: 1400' tabindex='-1' role='dialog' aria-hidden='true'>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </section>
    <script type="text/javascript">


        $(document).ready(function () {


            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "More Details") {
                    $(this).val("Hide");
                    $("#collapsethree").show();
                }
                else {
                    $(this).val("More Details");
                    $("#collapsethree").hide();
                }

            });

            $("[id*=btnModalPopup]").live("click", function () {
                $("#modal_dialog").dialog({
                    title: "jQuery Modal Dialog Popup",
                    buttons: {
                        Close: function () {
                            $(this).dialog('close');
                        }
                    },
                    modal: true
                });
                return false;
            });

            pageLoad();
        });
        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtPODelvDate").datepick({ dateFormat: 'dd M yyyy' });
        }







        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }







        function DisplayItemPriceInfo(index) {
            //alert(index);
            // call ajax method
            var input = {
                "id": index
            };

            $.ajax({
                type: "POST",
                url: "POForMFPL.aspx/DisplayItemPriceInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#compose-modal").html(data.d);
                }
            });
        }

        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }


    </script>
</asp:Content>
