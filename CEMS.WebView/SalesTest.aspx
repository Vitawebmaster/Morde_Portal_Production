<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SalesTest.aspx.cs" Inherits="CEMS.WebView.SalesTest" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <asp:ScriptManager runat="server" />
    <asp:HiddenField ID="hfChkCollaps" runat="server" />
    <asp:HiddenField ID="hfdealerStateId" runat="server" />
    <asp:HiddenField ID="hdnSalesOrderId" runat="server" />


    <section class="content" style="overflow-x: scroll">

        <div class="wrapper">

            <div role="form" class="forms-title">
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">

                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />

                            <header class="panel-heading">
                                Header Data
                                      <span class="tools pull-right">
                                          <a class="fa fa-chevron-down" href="javascript:;"></a>
                                          <label>&nbsp;</label>
                                          <asp:ImageButton runat="server" ID="imgHelp" Height="30px" OnClick="imgHelp_Click" CausesValidation="false" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" />
                                      </span>
                                <label>&nbsp;</label>
                                <span class="title-tools pull-right"></span>
                            </header>
                            <div class="panel-body">

                                <div class="col-md-12">

                                    <div class="row">
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                            <ContentTemplate>
                                                <%------------------------------------------------------------------------------------------------------------------------------------------------------------%>

                                                <div class="col-md-9">
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-6">
                                                                <div class="form-group">
                                                                    <label>Bill To Customer</label>
                                                                    <asp:Label Text="*" ForeColor="Red" runat="server" />
                                                                    <a data-toggle="modal" href="#myCustomerModel">
                                                                        <linkbutton id="lnkcustomerNew" causesvalidation="false" style="padding-left: 10px">New Customer</linkbutton>
                                                                    </a>
                                                                    <div class="Validator">

                                                                        <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                                            MinimumPrefixLength="1"
                                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                            TargetControlID="txtCustName"
                                                                            UseContextKey="true"
                                                                            OnClientItemSelected="ClientItemSelected"
                                                                            CompletionListCssClass="completionList"
                                                                            CompletionListItemCssClass="listItem"
                                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                        </cc1:AutoCompleteExtender>
                                                                        <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                                    </div>
                                                                    <asp:TextBox CssClass="form-control" Height="40px" PlaceHolder="Customer Name" AutoPostBack="true" ID="txtCustName" OnTextChanged="txtCustName_TextChanged" runat="server" />
                                                                    <asp:RequiredFieldValidator ErrorMessage="Please Select Customer" SetFocusOnError="true" ForeColor="Red" ControlToValidate="txtCustName" runat="server" />

                                                                </div>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <div class="form-group">
                                                                    <label>Ship To Customer</label>

                                                                    <cc1:AutoCompleteExtender ID="autoCompleteShipToCust" runat="server" ServiceMethod="GetCustomers"
                                                                        MinimumPrefixLength="1"
                                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                        TargetControlID="txtShipToCustomer"
                                                                        UseContextKey="true"
                                                                        OnClientItemSelected="ItemSelected"
                                                                        CompletionListCssClass="completionList"
                                                                        CompletionListItemCssClass="listItem"
                                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                    </cc1:AutoCompleteExtender>
                                                                    <asp:HiddenField ID="hdnShipToCust" runat="server" />

                                                                    <asp:TextBox CssClass="form-control" Height="40px" PlaceHolder="Customer Name" AutoPostBack="true" ID="txtShipToCustomer" OnTextChanged="txtShipToCustomer_TextChanged" runat="server" />


                                                                </div>
                                                            </div>


                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-6 ">
                                                                <div class="form-group">

                                                                    <%--  <label>Bill To Address</label>
                                                                    <asp:TextBox ID="txtAddress" Height="65px" PlaceHolder="Address" CssClass="form-control" runat="server"></asp:TextBox>--%>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-6">
                                                                <div class="form-group">
                                                                    <label>Ship to Address</label>
                                                                    &nbsp;&nbsp;<%--<asp:LinkButton ID="lnkShipToDetails" CausesValidation="false"  OnClientClick="openpopup();" OnClick="lnkShipToDetails_Click" Text="View Details" runat="server" />--%><a data-toggle="modal" href="#myShiptoModal"><linkbutton id="lnkNew" causesvalidation="false" style="padding-left: 10px">New Ship To</linkbutton>
                                                                    </a>
                                                                    <asp:DropDownList CssClass="form-control" ID="ddlShipTo" OnSelectedIndexChanged="ddlShipTo_SelectedIndexChanged" AutoPostBack="true" runat="server" />
                                                                    <%--<asp:TextBox CssClass="form-control" PlaceHolder="Ship To Name" Height="40px" ID="txtShipTo" AutoPostBack="true" runat="server" />--%>
                                                                </div>

                                                                <div id="myModal" class="modal fade" role="dialog" style="width: 70%; margin-left: 15%;">
                                                                    <div class="modal-dialog" style="width: 100%">
                                                                        <asp:Label ID="lblMsg" runat="server"></asp:Label>
                                                                    </div>
                                                                </div>

                                                            </div>



                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-6 ">
                                                                <div class="form-group">

                                                                    <label>Bill To Address</label>
                                                                    <asp:TextBox ID="txtAddress" Height="65px" PlaceHolder="Address" CssClass="form-control" runat="server"></asp:TextBox>


                                                                </div>
                                                            </div>
                                                            <div class="col-md-6">
                                                                <div class="form-group">

                                                                    <label>Ship To Address Details</label>
                                                                    <asp:TextBox ID="txtShipAddress" Height="65px" PlaceHolder="Address" CssClass="form-control" Rows="3" runat="server"></asp:TextBox>

                                                                </div>
                                                            </div>

                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>SO Type</label>

                                                                    <asp:DropDownList CssClass="form-control" AutoPostBack="true" ID="ddlSOType" OnSelectedIndexChanged="ddlSOType_SelectedIndexChanged" runat="server">
                                                                    </asp:DropDownList>

                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>Delivery Date</label>
                                                                    <asp:TextBox runat="server" ID="txtDeliveryDate" CssClass="form-control" />

                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>PO NO</label>
                                                                    <asp:TextBox ID="txtBillNo" PlaceHolder="Purchase Order /Bill Number" CssClass="form-control" runat="server" />

                                                                </div>
                                                            </div>
                                                            <div class="col-md-3 ">
                                                                <div class="form-group">

                                                                    <label>PO Date</label>

                                                                    <asp:TextBox ID="txtBillDate" runat="server" class="form-control" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>Due Date</label>
                                                                    <asp:TextBox runat="server" ID="txtDueDate" Enabled="false" CssClass="form-control" />


                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>Tax Type</label><asp:Label Text="*" ForeColor="Red" runat="server" />
                                                                    <asp:DropDownList ID="ddlTaxType" AutoPostBack="true" OnSelectedIndexChanged="ddlTaxType_SelectedIndexChanged" CssClass="form-control" runat="server">
                                                                    </asp:DropDownList>
                                                                    <asp:RequiredFieldValidator ErrorMessage="Select Tax Type" InitialValue="0" ControlToValidate="ddlTaxType" SetFocusOnError="true" runat="server" />

                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">

                                                                    <label>Tax (%)</label>
                                                                    <asp:TextBox runat="server" ID="txtTaxValue" Enabled="false" onkeypress="return ValDigit(this);" CssClass="form-control" />
                                                                    <asp:RequiredFieldValidator ErrorMessage="Enter Tax Value" SetFocusOnError="true" ControlToValidate="txtTaxValue" runat="server" />
                                                                </div>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <div class="form-group">
                                                                    <label>Payment Terms(Days)</label>
                                                                    <%--<asp:DropDownList ID="ddlPaymentTerms" AutoPostBack="true" OnSelectedIndexChanged="ddlPaymentTerms_SelectedIndexChanged" CssClass="form-control" runat="server">
                                                                </asp:DropDownList>--%>
                                                                    <asp:TextBox ID="txtPaymentTermsDays" runat="server" onkeypress="return onlyNumbers(this);" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtPaymentTermsDays_TextChanged"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                        </div>
                                                    </div>

                                                </div>
                                                <%--   -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
                                                <div class="col-md-3">
                                                    <div class="row">
                                                        <br />
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-6 ">
                                                            <div class="form-group">
                                                                <label>SO Date</label>:
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 pull-right">
                                                            <div class="form-group">
                                                                <asp:Label runat="server" ID="txtSODate" />
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-md-6 ">
                                                            <div class="form-group">
                                                                <label>A R Balance</label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 ">
                                                            <div class="form-group pull-right">
                                                                <strong><i class="fa fa-rupee">
                                                                    <asp:Label runat="server" ID="lblBalance" ForeColor="Red" Font-Bold="true" Font-Size="Medium" />
                                                                </i></strong>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--------------------------%>

                                                    <div class="row">
                                                        <div class="col-md-6 ">
                                                            <div class="form-group">
                                                                <label>Total SO Quantity</label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 ">
                                                            <div class="form-group pull-right">
                                                                <strong>
                                                                    <asp:Label runat="server" ID="lblTotSOQty" />
                                                                </strong>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--------------------------------------------------------%>

                                                    <div class="row ">
                                                        <div class="col-md-6 ">
                                                            <div class="form-group">
                                                                <label>Total Net Amount</label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 ">
                                                            <div class="form-group pull-right">
                                                                <strong><i class="fa fa-rupee">
                                                                    <asp:Label runat="server" ID="txtTotNetAmt" />
                                                                </i></strong>

                                                            </div>
                                                        </div>
                                                    </div>


                                                    <div class="row">
                                                        <div class="col-md-6 ">
                                                            <div class="form-group">
                                                                <label>Tax Amount</label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 ">
                                                            <div class="form-group pull-right">
                                                                <strong><i class="fa fa-rupee">
                                                                    <asp:Label runat="server" ID="txtTaxAmt" />
                                                                </i></strong>
                                                            </div>
                                                        </div>
                                                    </div>


                                                    <div class="row">
                                                        <div class="col-md-6">
                                                            <div class="form-group">
                                                                <label>SO Amount</label>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6 ">
                                                            <div class="form-group pull-right">
                                                                <strong><i class="fa fa-rupee">
                                                                    <asp:Label runat="server" ID="txtTotalPrice" />
                                                                </i></strong>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <br />

                                                </div>


                                                <%--------------------------------------------------------------------------------------------------------------------------------------------------%>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>

                                    <div class="panel-body hidden " id="collapseExample">
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                                            <ContentTemplate>


                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Incoterms</label>
                                                            <asp:DropDownList ID="ddlIncoterms" CssClass="form-control" runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>



                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Mobile Number</label>

                                                            <div class="Validator">

                                                                <cc1:FilteredTextBoxExtender runat="server" ID="FilteredTextBoxExtender5" TargetControlID="txtMobileNo" ValidChars="0123456789" />
                                                            </div>
                                                            <asp:TextBox ID="txtMobileNo" PlaceHolder="Contact Number" MaxLength="11" CssClass="form-control" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Email ID</label>
                                                            <asp:TextBox ID="txtCustEmailID" PlaceHolder="Customer Email Id" CssClass="form-control" runat="server"></asp:TextBox>
                                                            <%--<asp:RegularExpressionValidator ErrorMessage="*" ControlToValidate="txtCustEmailID" ValidationExpression="/^([\w-]+(?:\.[\w-]+)*)@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$/i" runat="server" />--%>
                                                        </div>
                                                    </div>



                                                </div>

                                                <header class="panel-heading">
                                                    Ship To Details
                                <span class="title-tools pull-right  icheck">
                                    <div>
                                        <label>Same As Bill To</label>
                                    </div>
                                    <asp:CheckBox ID="chkSameAbove" OnCheckedChanged="chkSameAbove_CheckedChanged" AutoPostBack="true" runat="server" />
                                </span>
                                                </header>

                                                <div class="row">


                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Mobile Number</label>
                                                            <asp:TextBox ID="txtContactNumber" PlaceHolder="Contact Number" MaxLength="10" CssClass="form-control" runat="server" />

                                                            <cc1:FilteredTextBoxExtender runat="server" ID="FilteredTextBoxExtender6" TargetControlID="txtContactNumber" ValidChars="0123456789" />
                                                        </div>
                                                    </div>

                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Email ID</label>
                                                            <asp:TextBox ID="txtShiptoEmailId" PlaceHolder="Ship To Email Id" CssClass="form-control" runat="server"></asp:TextBox>
                                                            <asp:RegularExpressionValidator ErrorMessage="*" ControlToValidate="txtShiptoEmailId" ValidationExpression="[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?" runat="server" />
                                                        </div>
                                                    </div>


                                                </div>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>


                </div>





            </div>

            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upSOItems">
                <ContentTemplate>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <!-- Item details start -->
                                <header class="panel-heading">
                                    Item Details
                      <span class="tools pull-right">
                          <div class="col-md-1 ">
                              <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="upSOItems" DisplayAfter="0">
                                  <ProgressTemplate>

                                      <img src="Images/ajax-loader.gif" />

                                  </ProgressTemplate>
                              </asp:UpdateProgress>
                          </div>

                      </span>
                                </header>
                                <div class="panel-body" runat="server" id="divHide">
                                    <div class="col-md-9">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>Description</label>
                                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtDiscription"
                                                            UseContextKey="true"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>

                                                        <asp:TextBox ID="txtDiscription" Height="40px" PlaceHolder="Description" AutoPostBack="true" OnTextChanged="txtDiscription_TextChanged" CssClass="form-control" runat="server" />
                                                        <asp:HiddenField runat="server" Value="-1" ID="hdnItemId" />

                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-3" runat="server" id="DivPriceType">
                                                        <div class="form-group">
                                                            <label>Price Type</label>
                                                            <asp:DropDownList ID="ddlPriceTYpe" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPriceTYpe_SelectedIndexChanged" runat="server">
                                                                <asp:ListItem Text="New" Value="1" />
                                                                <asp:ListItem Text="Old" Value="2" />
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-3" runat="server" id="divlnkScheme" visible="false">
                                                        <div>
                                                            <br />
                                                            <%--  <a data-toggle="modal" href="#Schemes">--%>
                                                            <asp:ImageButton ImageUrl="~/Images/65_ribbon_offer_tag_batch_parcel_logistic_discount_delivery-128.png" OnClick="lnkscheme_Click" ID="lnkscheme" Width="50px" Height="50px" runat="server" />
                                                            <%--<linkbutton id="lnkScheme" causesvalidation="false" style="padding-left: 10px">View available Schemes</linkbutton>--%>
                                                            <%--</a>--%>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>UOM</label>
                                                        <asp:DropDownList ID="ddlSUOM" OnSelectedIndexChanged="ddlSUOM_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server">
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Quantity</label>
                                                        <asp:TextBox ID="txtSUOMQty" AutoPostBack="true" MaxLength="10" OnTextChanged="txtSUOMQty_TextChanged" onkeypress="return onlyNumbers(this);" CssClass="form-control" runat="server"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Quantity In KG </label>
                                                        <asp:TextBox ID="txtQty" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="col-md-2 hidden">
                                                    <div class="form-group">
                                                        <label>Base UOM</label>
                                                        <asp:DropDownList ID="ddlUOM" Enabled="false" AutoPostBack="true" OnTextChanged="txtQty_TextChanged" CssClass="form-control" runat="server">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>



                                                <div class="col-md-3" style="color: cornflowerblue">
                                                    <div class="form-group">
                                                        <label>Disc Type</label>
                                                        <asp:DropDownList runat="server" BackColor="#99ccff" Enabled="false" CssClass="form-control" ID="ddlMFPLDiscType"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-3" style="color: cornflowerblue">
                                                    <div class="form-group">
                                                        <label>MFPL Discount</label>
                                                        <asp:TextBox ID="txtMFPLDiscount" BackColor="#99ccff" ForeColor="Black" PlaceHolder="MFPL Discount" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Disc Type</label>
                                                        <asp:DropDownList runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDealerDiscType_SelectedIndexChanged" CssClass="form-control" ID="ddlDealerDiscType"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Dealers Discount</label>
                                                        <asp:TextBox ID="txtDealersDiscount" PlaceHolder="Item Price" onkeypress="return ValDigit(this);" AutoPostBack="true" CssClass="form-control" runat="server" OnTextChanged="txtDealersDiscount_TextChanged"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-12 ">
                                                <div class="col-sm-3" style="color: orangered">
                                                    <asp:Label Text="Close" Visible="false" runat="server" />
                                                    <asp:DropDownList runat="server" ID="ddlItemClose" Visible="false" BackColor="orangered" ForeColor="White" CssClass="form-control">
                                                        <asp:ListItem Text="Select" />
                                                        <asp:ListItem Text="Yes" />
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-sm-9 pull-right text-right">
                                                    <br />
                                                    <asp:Button Text="Clear" CssClass="btn btn-primary " OnClick="btnClear_Click" CausesValidation="false" ID="btnClear" runat="server" />
                                                    <asp:Button Text="Add" CssClass="btn btn-primary " OnClick="btnAdd_Click" CausesValidation="false" ID="btnAdd" runat="server" />
                                                </div>

                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-md-3">

                                        <div class="row">
                                            <div class="col-md-6 ">
                                                <div class="form-group">
                                                    <label>MRP</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6 ">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label Text="0" AutoPostBack="true" ID="txtMRP" runat="server" />
                                                    </i></strong>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row ">
                                            <div class="col-md-6 ">
                                                <div class="form-group ">
                                                    <label>Sales Price</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6 ">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label Text="0" AutoPostBack="true" ID="txtSalesPrice" runat="server" />
                                                    </i></strong>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6 ">
                                                <div class="form-group">
                                                    <label>Total Discount/KG</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6 pull-right">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label ID="txtDiscount" PlaceHolder="Item Price" onkeypress="return ValDigit(this);" runat="server"></asp:Label>
                                                    </i></strong>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Net Price</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6 ">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label ID="txtDSalesPrice" runat="server"></asp:Label>
                                                    </i></strong>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6 ">
                                                <div class="form-group">
                                                    <label>Net Amount</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label ID="txtSPWV" runat="server"></asp:Label>
                                                    </i></strong>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-md-6 ">
                                                <div class="form-group">
                                                    <label>Tax</label>
                                                </div>
                                            </div>
                                            <div class="col-md-6 ">
                                                <div class="form-group pull-right">
                                                    <strong><i class="fa fa-rupee">
                                                        <asp:Label ID="lblItemTax" runat="server"></asp:Label>
                                                    </i></strong>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-md-3 hidden">
                                        <div class="form-group pull-right">
                                            <label>Net Amount</label>


                                            <asp:TextBox ID="txtItemPrice" PlaceHolder="ItemTotal" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>

                                        </div>

                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtSearchProd"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>

                                        <asp:TextBox CssClass="form-control" Visible="false" PlaceHolder="Item Code" Enabled="false" ID="txtSearchProd" AutoPostBack="true" OnTextChanged="txtSearchProd_TextChanged" runat="server" />

                                    </div>



                                </div>
                                <div class="row">
                                    <div>
                                        <div class="panel-body">
                                            <div class="adv-table">
                                                <asp:Repeater runat="server" OnItemCommand="rptMyCart_ItemCommand" OnItemDataBound="rptMyCart_ItemDataBound" ID="rptMyCart">
                                                    <HeaderTemplate>
                                                        <table class="table table-bordered table-striped">
                                                            <thead>
                                                                <tr>
                                                                    <th class="text-left">Item Description</th>
                                                                    <th class="text-center">Unit Cost</th>
                                                                    <th class="text-center">Quantity</th>
                                                                    <%--<th class="text-center">UOM</th>--%>
                                                                    <th class="text-center">Net Amount</th>
                                                                    <th class="text-center">Total</th>
                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-md-8">

                                                                        <h4>
                                                                            <%# DataBinder.Eval(Container.DataItem, "Description") %>
                                                
                                                                        </h4>


                                                                        <asp:Label ID="lblModelNo" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemCode") %>' />
                                                                        <asp:Label ID="lblIndexNo" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                                                        <asp:Label ID="IsActive" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive") %>' runat="server" />
                                                                        <asp:Label ID="lblSchemeID" Visible="false"  Text='<%#DataBinder.Eval(Container.DataItem,"SchemeId") %>' runat="server" />

                                                                        <h5>UOM:<%# DataBinder.Eval(Container.DataItem,"UOM" ) %></h5>



                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <%--<a href="#" title="Edit" ><i class="fa fa-edit"></i> Edit</a>--%>
                                                                        <%--<asp:Label ID="lblItemIndex" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"index") %>' Visible="false" />--%>
                                                                        <asp:LinkButton ID="lnkEdit" CommandName="Edit" CommandArgument='<%# Eval("ItemNo") %>' Text="Edit" runat="server"></asp:LinkButton>
                                                                        |
                                                  <asp:LinkButton ID="lnkDelete" OnClick="lnkDelete_Click" CommandName="Delete" CommandArgument='<%# Eval("ItemNo") +","+ Eval("SchemeId")%>' Text="Delete" runat="server"></asp:LinkButton>


                                                                        <%--<a href="#" title="Remove"><i class="fa fa-close"></i> Remove</a>--%>
                                                                    </div>
                                                                </td>
                                                                <td class="text-center"><strong><i class="fa fa-rupee"></i><%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Basicprice" )).ToString("#,##0.##") %></td>
                                                                <td class="text-center"><strong><%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Quantity" )).ToString("#,##0.##") %></strong></td>
                                                                <%-- <td class="text-center"><strong><%# DataBinder.Eval(Container.DataItem,"UOM" ) %></strong></td>--%>
                                                                <td class="text-right"><strong><i class="fa fa-rupee"></i>
                                                                    <asp:Label ID="lblNetAmount" Style='text-align: right' runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BPAD") %>' /></strong></td>
                                                                <td class="text-right"><strong><i class="fa fa-rupee"></i>
                                                                    <asp:Label ID="lblItemPrice" runat="server" Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"ItemPrice" )),2).ToString("#,##0.##") %>' /></strong></td>
                                                            </tr>
                                                        </tbody>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        </table>
                                                    </FooterTemplate>
                                                </asp:Repeater>


                                                <div class="row">
                                                    <br />
                                                    <div class="col-md-12">
                                                        <span class="title-tools pull-right">
                                                            <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
                                                        </span>
                                                    </div>
                                                </div>


                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>


                        </div>
                    </div>

                    <div class="row" id="divScheme" runat="server" visible="false">

                        <div class="col-md-12">
                            <div class="panel">
                                <!-- Item details start -->
                                <header class="panel-heading">
                                    Scheme Details
                      <span class="tools pull-right">
                          <div class="col-md-1 ">
                          </div>

                      </span>
                                </header>
                                <div class="panel-body">
                                    <asp:Repeater ID="rptSchemes" runat="server" OnItemCommand="rptSchemes_ItemCommand">
                                        <HeaderTemplate>
                                            <table class="table table-bordered table-striped ">
                                                <thead>
                                                    <tr>

                                                        <th class="text-center">Available Scheme</th>
                                                        <th></th>
                                                    </tr>
                                                </thead>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tbody>
                                                <tr>

                                                    <td>
                                                        <asp:Label ID="lblid" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>' />
                                                        <asp:Label ID="lblSchemeDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"schemeDescription") %>' />

                                                    </td>
                                                    <td>
                                                        <asp:Button Text="Get Scheme" CommandName="getScheme" CommandArgument='<%# Eval("DiscountID") %>' runat="server" />
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </table>

                                        </FooterTemplate>
                                    </asp:Repeater>

                                </div>
                                <div class="panel-body">

                                    <asp:GridView runat="server" ID="gvSchemeDetails" CssClass="table table-bordered" OnRowDataBound="gvSchemeDetails_RowDataBound" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="DiscountId"  Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiscountId" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>' runat="server" />
                                                    <asp:Label ID="lblItemId" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--   <asp:TemplateField HeaderText=" ">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblproducttype" Text='<%#DataBinder.Eval(Container.DataItem,"producttype") %>' runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Product">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblproduct" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Discount Value ">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Discount Type ">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Scheme Type">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSchemeType" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeType") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Scheme Value">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSchemeQty" Text='<%#DataBinder.Eval(Container.DataItem,"SchemeValue") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Quantity KG">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtGetQty" AutoPostBack="true" OnTextChanged="txtGetQty_TextChanged" Width="175px" Text="" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Value">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblValue" Text="" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <div>
                                        <asp:Button Text="Adopt" ID="btnAdopt" OnClick="btnAdopt_Click" runat="server" />
                                    </div>
                                </div>
                            </div>


                        </div>

                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnClear" />
                </Triggers>
            </asp:UpdatePanel>


            <%-- Ship To --%>
            <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myShiptoModal" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                            <h4 class="modal-title">Ship To Detail</h4>
                        </div>

                        <div class="modal-body">
                            <%--     <asp:UpdatePanel runat="server" ID="upShipto">
                                <ContentTemplate>--%>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Ship To Name</label>
                                        <asp:TextBox ID="txtShipttoName" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Ship To Name"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Address1</label>
                                        <asp:TextBox ID="ShipToAddress1" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Address1"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Address2</label>
                                        <asp:TextBox ID="ShipToAddress2" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Address2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Location</label>
                                        <asp:TextBox ID="ShipToLocation" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Location"></asp:TextBox>
                                    </div>
                                </div>

                                <%-- <label>State</label>--%>

                                <asp:DropDownList ID="ddlShipToState" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlShipToState_SelectedIndexChanged" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="State"></asp:DropDownList>
                                <%--     <label>District</label>--%>

                                <asp:DropDownList ID="ddlshipToDstrict" runat="server" Visible="false" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="District"></asp:DropDownList>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Mobile No</label>

                                        <asp:TextBox ID="txtToMobilNo" onkeypress="return onlyNumbers(this);" runat="server" MaxLength="10" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Mobil No"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Phone No</label>
                                        <asp:TextBox ID="txtShipPhoneNo" onkeypress="return onlyNumbers(this);" runat="server" MaxLength="10" class="form-control" onkeydown="return (event.keyCode!=13);" placeholder="Mobil No"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                                <asp:Button Text="Submit" CausesValidation="false" ID="btnShiptoSumbit" class="btn btn-primary" runat="server" OnClick="btnShiptoSumbit_Click" />
                            </div>
                            <%--     </ContentTemplate>
                            </asp:UpdatePanel>--%>
                        </div>


                    </div>
                </div>
            </div>



            <%-- Customer Details PopUp --%>
            <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myCustomerModel" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                            <h4 class="modal-title">Customer Details</h4>
                        </div>

                        <div class="modal-body">

                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Customer Name</label>
                                        <asp:TextBox ID="txtCustomerName" runat="server" class="form-control" Width="400px" Height="50px" placeholder="Customer Name" BorderColor="#ffcccc" Font-Size="Large" BorderStyle="None" Font-Underline="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="rfvCustomerName" ControlToValidate="txtCustomerName"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Alias1</label>
                                        <asp:TextBox ID="txtAlias" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Alias 2</label>
                                        <asp:TextBox ID="txtAlias2" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Pin Code</label>
                                        <asp:TextBox ID="txtpincode" onkeypress="return onlyNumbers(this);" MaxLength="6" runat="server" class="form-control" placeholder="Pin Code"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Address1</label>
                                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator1" ControlToValidate="txtAddress1"></asp:RequiredFieldValidator>
                                        <asp:TextBox runat="server" ID="txtAddress1" class="form-control" TextMode="MultiLine" placeholder="Address1"></asp:TextBox>
                                        <%--<asp:DropDownList ID="txtAddressNew1" runat="server" class="form-control"></asp:DropDownList>--%>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Address2</label>
                                        <asp:TextBox runat="server" ID="txtAddress2" class="form-control" TextMode="MultiLine" placeholder="Address2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-4 ">
                                    <div class="form-group">
                                        <label>State</label>

                                        <asp:DropDownList ID="ddlRegion" runat="server" class="form-control"></asp:DropDownList>
                                        <asp:RequiredFieldValidator runat="server" InitialValue="0" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator2" ControlToValidate="ddlRegion" />
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Location</label>
                                        <asp:TextBox ID="txtLocation" onkeypress="return isNumberKey(event)" runat="server" class="form-control" placeholder="Location"></asp:TextBox>
                                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator4" ControlToValidate="txtLocation"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4 hidden">
                                    <div class="form-group">
                                        <label>Price List (Group)</label>
                                        <asp:DropDownList ID="ddlPriceGroup" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="row">

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Email</label>

                                        <asp:RegularExpressionValidator
                                            ID="regEmail"
                                            ControlToValidate="txtEmail"
                                            Text="(Invalid email)" ValidationGroup="vgCustomer" SetFocusOnError="true"
                                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                            runat="server" />
                                        <asp:TextBox ID="txtEmail" runat="server" class="form-control" placeholder="Email"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Mobile No</label>
                                        <asp:TextBox ID="txtMobile" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Mobile No"></asp:TextBox>
                                        <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator3" ControlToValidate="txtMobile"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Phone No</label>
                                        <asp:TextBox ID="txtPhone" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Phone No"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="modal-footer">
                                <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                                <asp:Button Text="Submit" CausesValidation="true" ValidationGroup="vgCustomer" ID="btnCustomersubmit" class="btn btn-primary" runat="server" OnClick="btnCustomersubmit_Click" />
                            </div>
                        </div>


                    </div>
                </div>
            </div>


        </div>
    </section>

    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtBillDate").datepick({ dateFormat: 'dd M yyyy' });//txtBillDate

            $("#ctl00_ContentPlaceHolder1_txtDeliveryDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtDueDate").datepick({ dateFormat: 'dd M yyyy' });

        }

        function Seacrh() {

            
            alert($("[id$=lblOpenSONo]").val())//lblOpenPO
        }
        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }

        function ItemSelected(sender, e) {
            $get("<%=hdnShipToCust.ClientID %>").value = e.get_value();
        }

        $(document).ready(function () {


            $("#collapsethree").hide();

            if ($("#ctl00_ContentPlaceHolder1_hfChkCollaps").val() == "1") {
                $("#collapsethree").show();

                $("#btnMoreDetails").val("Cancel");
            }

            else {
                $("#collapsethree").hide();

            }

            $(function () {
                $(".no-print").hide();
                $("#gvTempSOGrid").dataTable();
                $('#gvTempSOGrid').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "More Details") {
                    $(this).val("Cancel");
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

            function DisplayItemPriceInfo(index) {
                //alert(index);
                // call ajax method
                var input = {
                    "id": index
                };

                $.ajax({
                    type: "POST",
                    url: "CreateSalesOrder.aspx/DisplayItemPriceInformation",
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



            function openpopup() {
                
                setTimeout(function () {
                    $("#popupopen").click();
                }, 1000);

            }

        });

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

        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }




    </script>
    <!-- page script -->
</asp:Content>


