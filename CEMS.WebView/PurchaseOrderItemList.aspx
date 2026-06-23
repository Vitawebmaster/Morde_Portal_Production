<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PurchaseOrderItemList.aspx.cs" Inherits="CEMS.WebView.PurchaseOrderItemList" EnableEventValidation="false" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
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

        .auto-style1 {
            width: 436px;
        }

        .auto-style2 {
            width: 432px;
        }

        .auto-style3 {
            width: 440px;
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:HiddenField ID="hfModeofTransportID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <asp:HiddenField runat="server" ID="hfitemid" />
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                 <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Purchase Order Item List
                         
                                </header>


                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Purchase Order No:</label>
                                                    <asp:TextBox ID="txtPoNo" class="form-control" runat="server"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPoNo"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status:</label>
                                                    <asp:DropDownList ID="ddlPOStatus1" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Distributor Name</label>
                                                    <asp:DropDownList ID="ddlDistributorName" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtdesc" runat="server" onkeydown="return (event.keyCode!=13);" PlaceHolder="Description" class="form-control" OnTextChanged="txtdesc_TextChanged" AutoPostBack="true"></asp:TextBox>

                                                    <div class="Validator">
                                                        <cc1:AutoCompleteExtender ID="autofillDesc" runat="server" ServiceMethod="Getdescription"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtdesc"
                                                            UseContextKey="true"
                                                            OnClientItemSelected="ClientItemSelected"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                       
                                                    </div>


                                                </div>
                                            </div>
                                             <div class="col-md-3">
                                                <div class="form-group">
                                                     <label>Reason For Rejection</label> <asp:RequiredFieldValidator ErrorMessage="*" ValidationGroup="vgSubmit" ControlToValidate="ddlReasonRejection" InitialValue="0" runat="server" />
                                                <asp:DropDownList runat="server" AutoPostBack="true" CssClass="form-control"  ID="ddlReasonRejection"></asp:DropDownList>
                                                  
                                                </div>
                                                  
                                            </div>
                                        </div>

                                        <asp:Button runat="server" ID="btnSubmit" Text="Search" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                    </div>


                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Purchase Order Item List
                                    <span class="title-tools">  
                                        <asp:Button runat="server" ID="btnPreClose"  ValidationGroup="vgSubmit" OnClick="btnPreClose_Click" CausesValidation="true" CssClass="btn btn-primary pull-right" Text="PreClose" />
                                    </span>
                      
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">

                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvPOItemList" AutoGenerateColumns="false" UseAccessibleHeader="true">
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

                                                    <asp:TemplateField HeaderText="POItemID" AccessibleHeaderText="POItemID" Visible="false">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPOItemID" Text='<%#DataBinder.Eval(Container.DataItem,"POItemID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="PONumber" AccessibleHeaderText="PONumber">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPONumber" Text='<%#DataBinder.Eval(Container.DataItem,"PONumber") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="PO Quantity" AccessibleHeaderText="PO Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblQty" Text='<%#DataBinder.Eval(Container.DataItem,"Qty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                         <asp:TemplateField HeaderText="Invoice Quantity" AccessibleHeaderText="PO Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"invoiceqty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                         <asp:TemplateField HeaderText="Balance Quantity" AccessibleHeaderText="PO Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBalanceQty" Text='<%#DataBinder.Eval(Container.DataItem,"Balabceqty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="POStatus" AccessibleHeaderText="POStatus">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPOStatus" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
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

            </section>
        </ContentTemplate>
  
    </asp:UpdatePanel>

    <script>


        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };

        function ClientItemSelected(sender, e) {
            $get("<%=hfitemid.ClientID %>").value = e.get_value();
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPOItemList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
