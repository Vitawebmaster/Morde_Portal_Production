<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="GoodsReceipt" CodeBehind="GoodsReceipt.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        .auto-style3 {
            width: 455px;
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

    <asp:ScriptManager runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content fix-box" style="overflow-x: scroll">
        <asp:UpdatePanel runat="server" ID="up1">
            <ContentTemplate>
                <asp:HiddenField ID="hfEdit" runat="server" />

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">

                                    <span class="tools pull-right">
                                        <div class="profile-pic pull-left">
                                            <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                        </div>

                                    </span>
                                    <br />
                                </header>

                                <div class="panel-body collapse" id="collapseExample">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <label>Purchase Order</label>
                                                    <asp:TextBox ID="txtPurchaseOrderNo" runat="server" CssClass="form-control" ReadOnly="true" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>PO Created Date</label>
                                                    <asp:TextBox ID="txtCurrDate" runat="server" class="form-control" ReadOnly="true" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Status</label>

                                                    <asp:TextBox ID="txtPOStatus" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Vendor Name</label>
                                                    <asp:TextBox ID="txtVendorName" runat="server" CssClass="form-control" ToolTip="Vendor Name" ReadOnly="true" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Vendor Contact</label>
                                                    <asp:TextBox ID="txtVendorContact" runat="server" class="form-control" ReadOnly="true" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Address</label>
                                                    <asp:TextBox ID="txtAddress" runat="server" class="form-control" ReadOnly="true" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlVendorState" runat="server" Enabled="false" CssClass="form-control" onkeydown="return (event.keyCode!=13);">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>District</label>
                                                    <asp:DropDownList ID="ddlVendorDistrict" runat="server" CssClass="form-control" Enabled="false" onkeydown="return (event.keyCode!=13);">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Pincode</label>
                                                    <asp:TextBox ID="txtVendorPinCode" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">



                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Invoice No</label>
                                                    <asp:TextBox ID="txtInvoiceNo" onkeypress="return onlyNumbers(this);" runat="server" class="form-control"></asp:TextBox>

                                                    <asp:RequiredFieldValidator ID="rfvinvoiceNum" runat="server" ControlToValidate="txtInvoiceNo" ValidationGroup="vgSubmit" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>WareHouse Name</label>
                                                    <asp:DropDownList ID="ddlWareHouseName" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvWHName" runat="server" InitialValue="0" ControlToValidate="ddlWareHouseName" Text="*" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <br />

                                                <asp:Button ID="btnSearch" Text="Search" OnClick="btnSearch_Click" ValidationGroup="vgSubmit" CssClass="btn btn-primary" runat="server" />

                                                <%--                                            </div>

                                             <div class="col-md-3">
                                                <br />--%>

                                                <asp:Button ID="Button1" Visible="false" Text="Show Open Invoices" OnClick="Button1_Click" CssClass="btn btn-primary" runat="server" />

                                            </div>
                                            <div class="col-md-1 ">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="chbSelAll">
                                            <asp:CheckBox runat="server" Visible="false" ID="chboxGrid" onclick="javascript:HeaderClick(this);" />
                                        </div>


                                        <asp:GridView runat="server" Width="100%" class="table table-bordered table-striped" ID="gvGoodReceipt"
                                            AutoGenerateColumns="False" AllowPaging="true" PageSize="40" OnRowDataBound="gvGoodReceipt_RowDataBound" onkeydown="return (event.keyCode!=13);">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>

                                                <asp:TemplateField HeaderText="Select">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkbox" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="POPortal ID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPOPortalID" Text='<%#DataBinder.Eval(Container.DataItem,"POPortalID") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice ID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceID" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice Detail ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceDetailID" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDetailID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="SAPItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSAPItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"SAPItemNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                        <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Portal PO ItemID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPortalPOItemID" Text='<%#DataBinder.Eval(Container.DataItem,"PortalPOItemNo") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ItemDesc" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblItemDesc" Text='<%#DataBinder.Eval(Container.DataItem,"ItemDesc") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Batch">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBatch" Text='<%#DataBinder.Eval(Container.DataItem,"Batch") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Manufacturer Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblManufacturerDate" Text='<%#DataBinder.Eval(Container.DataItem,"ManufacturerDate") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="UOMID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblUOMID" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="UOMName" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Po Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblQty" Text='<%#DataBinder.Eval(Container.DataItem,"Qty") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Recieved Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:TextBox runat="server" ID="txtReceivedQty"></asp:TextBox>
                                                        <asp:Label runat="server" ID="lblReceiptQty"></asp:Label>
                                                        <asp:RequiredFieldValidator ID="rfv" runat="server" ControlToValidate="txtReceivedQty" SetFocusOnError="true"></asp:RequiredFieldValidator>

                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Damaged Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:TextBox runat="server" ID="txtDamagedQty"></asp:TextBox>
                                                        <asp:Label runat="server" ID="lblDamageQty"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Short Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtShortQty" runat="server"></asp:TextBox>
                                                        <asp:Label runat="server" ID="lblShortQty"></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblIsReceived" Text="False"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                        <asp:GridView runat="server" Width="100%" class="table table-bordered table-striped" ID="gvGRView"
                                            AutoGenerateColumns="False" AllowPaging="true" PageSize="40" onkeydown="return (event.keyCode!=13);">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Invoice No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Description">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="UOMName" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="InvoiceQty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceQtyy" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Recieved Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblReceiptQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceiptQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Damaged Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                       <asp:Label runat="server" ID="lblDamagedQty" Text='<%#DataBinder.Eval(Container.DataItem,"DamagedQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Short Qty" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                      <asp:Label runat="server" ID="lblShortQty" Text='<%#DataBinder.Eval(Container.DataItem,"ShortQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                        <asp:GridView runat="server" Width="100%"
                                            CssClass="table table-striped table-bordered" ID="gvGRInvoiceList" OnRowDataBound="gvGRInvoiceList_RowDataBound" OnRowCommand="gvGRInvoiceList_RowCommand"
                                            AutoGenerateColumns="false" UseAccessibleHeader="true">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Invoice No" SortExpression="InvoiceNo" AccessibleHeaderText="Invoice No">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice Type" Visible="false" SortExpression="Invoice Type" AccessibleHeaderText="Invoice Type">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceType" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Invoice Date" SortExpression="InvoiceDate" AccessibleHeaderText="InvoiceDate">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInvoiceDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate")).ToString("dd/MMM/yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Invoice Qty" ItemStyle-CssClass="text-right" SortExpression="InvoiceQty" AccessibleHeaderText="InvoiceQty">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblInvoiceQty" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="NetValRs" SortExpression="NetValRs" ItemStyle-CssClass="text-right" AccessibleHeaderText="NetValRs">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblNetValRs" Text='<%#Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"NetValRs")).ToString("#,##0.##") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>




                                                <asp:TemplateField HeaderText="SAPSalesOrder" SortExpression="SAPSalesOrder" AccessibleHeaderText="SAPSalesOrder">

                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblSAPSalesOrder" Text='<%#DataBinder.Eval(Container.DataItem,"SAPSalesOrder") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Good Receipt" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center ">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkGr" Text="Receipt" CommandName="cmdReceipt" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                    </div>
                                </div>


                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel3">
                                    <ContentTemplate>

                                        <%-- Show Messages --%>
                                        <%--     <asp:Panel ID="pnlParts" runat="server" CssClass="modalPopup" align="center" Style="display: block">
                                            <div style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                                                <table style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                                                    <tr>
                                                        <td>
                                                            <div class="modal-body">
                                                                <h3>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelSuccess">

                                                                        <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                                    </asp:Panel>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelFailiure">

                                                                        <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                                                    </asp:Panel>

                                                                </h3>
                                                                <div class="modal-footer">
                                                                    <asp:Button runat="server" class="btn btn-primary" Text="OK" ID="btnok" data-dismiss="modal" />
                                                                </div>
                                                            </div>

                                                        </td>
                                                    </tr>

                                                </table>
                                            </div>
                                        </asp:Panel>--%>
                                        <%--    <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />--%>

                                        <!-- ModalPopupExtender -->
                                        <%--   <cc1:ModalPopupExtender ID="Mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                                            BackgroundCssClass="modalBackground">
                                        </cc1:ModalPopupExtender>--%>

                                        <%-- End Message --%>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </section>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="imgHelp" />
            </Triggers>
        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">
        $("#collapsethree").hide();
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "PO Detail") {
                $(this).val("Close");
                $("#collapsethree").show();
            }
            else {
                $(this).val("PO Detail");
                $("#collapsethree").hide();
            }

        });


        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
        });


        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvGoodReceipt').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                    if (this.disabled) {
                        this.checked = false;
                    }
                }
            });
        }
    </script>
</asp:Content>

