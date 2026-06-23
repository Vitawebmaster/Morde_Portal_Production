<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerReturnMaster.aspx.cs" Inherits="CEMS.WebView.CustomerReturnMaster" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
    <%--  <asp:ScriptManager runat="server" />--%>


    <section class="content" style="overflow-x: scroll">
        <asp:UpdatePanel ID="upBL" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <asp:HiddenField ID="hfModeofTransportID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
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


                                <div class="panel-body">

                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-2 pull-left">
                                                <div class="form-group">
                                                    <label>Bill No</label>
                                                    <asp:TextBox ID="txtBillNo" runat="server" class="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ErrorMessage="**" ControlToValidate="txtBillNo" runat="server" ValidationGroup="vgSubmit" />

                                                </div>
                                            </div>
                                            <div class="col-md-1">
                                                <div class="form-group">
                                                    <asp:Button runat="server" class="btn btn-post mtop25 " ID="btnsearch" Text="View" OnClick="btnsearch_Click" />
                                                </div>
                                            </div>
                                            <div class="col-md-2  pull-right">
                                                <div class="form-group">
                                                    <label>Customer Return Date</label>
                                                    <br />
                                                    <asp:Label ID="txtCustDate" runat="server" OnLoad="txtCustDate_Load"></asp:Label>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="txtCustDate" runat="server" ValidationGroup="vgSubmit" />--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <h4>
                                                        <label class="control-label" id="lblcustomerName" runat="server" visible="false">Customer Name</label></h4>

                                                    <h4>
                                                        <asp:Label ID="txtCustomerName" runat="server"></asp:Label><h4>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <div class="row">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label id="lblSONumber" runat="server" visible="false">SO Number</label>
                                                    <br />
                                                    <asp:Label ID="txtSonum" runat="server"></asp:Label>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="txtSonum" runat="server" ValidationGroup="vgSubmit" />--%>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label class="control-label" id="lblSODate" runat="server" visible="false">Sales Order Date</label>
                                                    <br />
                                                    <asp:Label ID="txtSODate" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label id="lblBillDate" runat="server" visible="false">Bill Date</label>
                                                    <br />
                                                    <asp:Label ID="txtBillDate" runat="server"></asp:Label>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" ErrorMessage="**" ControlToValidate="txtBillDate" runat="server" ValidationGroup="vgSubmit" />--%>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label id="lblbill_No" runat="server" visible="false">Bill No</label>
                                                    <br />
                                                    <asp:Label ID="lblbillNo" runat="server"></asp:Label>

                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label id="lblWareHouseName" runat="server" visible="false">Recieved Into</label>
                                                    <asp:DropDownList ID="ddlWareHouseName" Visible="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ErrorMessage="**" ControlToValidate="ddlWareHouseName" InitialValue="Select" runat="server" ValidationGroup="vgSubmit" />
                                                </div>
                                            </div>
                                        </div>



                                    </div>


                                </div>
                                <%--         <header class="panel-heading">
                            Sales Order Details
                            <%--<span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>


                            </span>--%
                        </header>
                        <div class="panel-body">

                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">Sales Order</label>
                                            <asp:TextBox ID="txtSONumber" runat="server" CssClass="form-control" class="TextBox" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Status</label>
                                            <%--  <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" Enabled="false">
                                        </asp:DropDownList>--%

                                            <asp:TextBox ID="ddlStatus" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>






                            </div>


                        </div>--%>
                                <%-- <header class="panel-heading">
                            Customer Details
                            <%--<span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>


                            </span>--%
                        </header>

                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">Cusomer Contact</label>
                                            <asp:TextBox ID="txtCustContact" runat="server" class="TextBox" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">Address</label>
                                            <asp:TextBox ID="txtAddress" runat="server" class="TextBox" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>

                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">State</label>
                                            <%--  <asp:DropDownList ID="txtCustState" runat="server" Enabled="false" CssClass="form-control" AutoPostBack="true" class="DropDown">
                                    </asp:DropDownList>--%
                                            <asp:TextBox ID="txtCustState" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">District</label>
                                            <%--  <asp:DropDownList ID="ddlVendorDistrict" runat="server" CssClass="form-control" Enabled="false">
                                    </asp:DropDownList>--%
                                            <asp:TextBox ID="txtCustDistrict" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label class="control-label">Pincode</label>
                                            <asp:TextBox ID="txtCustPincode" runat="server" CssClass="form-control" ReadOnly="true" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>


                                </div>
                               
                            </div>


                        </div>--%>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Item Details
                            <%--<span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>--%>
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <asp:GridView runat="server" Width="100%" class="table table-bordered table-striped" ID="gvBillDetails" AutoGenerateColumns="False" AllowPaging="true" PageSize="40" OnRowDataBound="gvGoodReceipt_RowDataBound" >
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>
                                                    <%--<asp:TemplateField HeaderText="Select">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkbox" runat="server" />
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

                                                    <asp:TemplateField HeaderText="Bill Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Item Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"itemId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="BillItem Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBillItemID" Text='<%#DataBinder.Eval(Container.DataItem,"BillItemId") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="Description">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO Quantity">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Deliverd Qty">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDeliveredQty" Text='<%#DataBinder.Eval(Container.DataItem,"DeliverdQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Return Qty">
                                                        <ItemTemplate>
                                                            <asp:TextBox runat="server" ValidationGroup="vgSubmit" AutoPostBack="true" OnTextChanged="txtReturnQty_TextChanged" ID="txtReturnQty" ></asp:TextBox>
                                                         <%--  <asp:CompareValidator id="CompareFieldValidator1" runat="server"  ControlToValidate="txtReturnQty"  ValueToCompare="lblDeliveredQty" Type="Integer"
                                                                                    Operator="LessThanEqual"  ErrorMessage="Invalid quantity"> </asp:CompareValidator >
                                                           --%> <%--<asp:Label runat="server" ID="lblReceivedQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReceivedQty") %>'></asp:Label>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Damaged Qty">
                                                        <ItemTemplate>
                                                            <asp:TextBox runat="server" OnTextChanged="txtDamagedQty_TextChanged" AutoPostBack="true" ID="txtDamagedQty"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Reason Code">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="ddlReasonCode" runat="server"></asp:DropDownList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <%--<asp:TemplateField HeaderText="Balance Qty">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblBalanceQty"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblUOMID" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>

                                            <asp:GridView runat="server" ID="gvViewGrid" class="table table-bordered table-striped" AutoGenerateColumns="False" AllowPaging="true" PageSize="40">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="Description">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO Quantity">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Deliverd Qty">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDeliveredQty" Text='<%#DataBinder.Eval(Container.DataItem,"DeliverdQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Return Qty">
                                                        <ItemTemplate>
                                                           <asp:Label runat="server" ID="lblReturnQty" Text='<%#DataBinder.Eval(Container.DataItem,"ReturnQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Damaged Qty">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDamageQty" Text='<%#DataBinder.Eval(Container.DataItem,"DamagedQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Reason Name">
                                                        <ItemTemplate>
                                                           <asp:Label runat="server" ID="lblReasonName" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                       
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                            </section>
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                        </div>

                    </div>
                </div>
                <%--</div>--%>
                <%--</div>--%>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </section>


    <script type="text/javascript">


        $("#divhide").hide();
        $("#divGrid").hide();
        $(document).ready(function () {


            //   $("#ctl00_ContentPlaceHolder1_txtBillDate").datepick({ dateFormat: 'dd M yyyy' });
            //$.noConflict();

            //

            if ($("#txtPoNumber").val() == "1") {
                $("#divhide").show();
                $("#divGrid").show();
                $("#btnSubmit").val("Cancel");
            }

            else {
                $("#divhide").hide();
            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvBillDetails').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



    </script>
</asp:Content>
