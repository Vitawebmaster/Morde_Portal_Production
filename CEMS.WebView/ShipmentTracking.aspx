<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ShipmentTracking.aspx.cs" Inherits="CEMS.WebView.ShipmentTracking" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/UCShipmentTracking.ascx" TagPrefix="uc1" TagName="CtrlUCPacking" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
            <div class="wrapper">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <section class="content">


                                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                                <div align="center">
                                    <header class="panel-heading">
                                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                                    </header>
                                </div>

                                <div class="wrapper">
                                    <div class="panel-body">
                                        <div role="form" class="forms-title">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Customer Name</label>
                                                        <asp:TextBox CssClass="form-control" PlaceHolder="Customer Name" ID="txtCustName" OnTextChanged="txtCustName_TextChanged" AutoPostBack="true" runat="server" />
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
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>From Date</label>
                                                        <asp:TextBox ID="txtFromDate" runat="server" AutoPostBack="true" PlaceHolder="DD-MM-YYYY" CssClass="form-control form-control-inline input-medium default-date-picker"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>To Date</label>
                                                        <asp:TextBox ID="txtToDate" runat="server" AutoPostBack="true" PlaceHolder="DD-MM-YYYY" CssClass="form-control form-control-inline input-medium default-date-picker"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <%--<div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Bill No</label>
                                                        <asp:RequiredFieldValidator ID="rfvtxtBillNo" runat="server" ControlToValidate="txtBillNo" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                        <asp:TextBox ID="txtBillNo" runat="server" class="form-control" onkeypress="return validate(event)" placeholder="Bill No"></asp:TextBox>
                                                    </div>
                                                </div>--%>



                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button runat="server" ID="BtnView" OnClientClick=" return validate()" OnClick="BtnView_Click" CssClass="btn btn-primary" Text="View" />

                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Truck Number</label>
                                                        <asp:TextBox CssClass="form-control" PlaceHolder="Truck Number" ID="txtTruckNumber" runat="server" />


                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Driver Name</label>
                                                        <asp:TextBox CssClass="form-control" PlaceHolder="Driver Name" ID="txtDriverName" runat="server" />
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Driver Phone Number</label>
                                                        <asp:TextBox CssClass="form-control" PlaceHolder="Driver Phone Number" ID="txtDriverPhoneNumber" runat="server" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">

                                                        <asp:TextBox ID="txtPackagingMaterialNumber" Visible="false" runat="server" class="form-control"></asp:TextBox>
                                                    </div>
                                                </div>


                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </section>
                            <%--<br />--%>


                            <div class="adv-table">

                                <div class="chbSelAll">
                                    <%--  <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />--%>
                                </div>
                                <asp:GridView runat="server" UseAccessibleHeader="true" CssClass="table table-bordered table-striped" ID="gvPacking" AutoGenerateColumns="false" ShowHeaderWhenEmpty="True" EmptyDataText="No Records Available For Packing">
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
                                        <asp:TemplateField HeaderText="Bill Id" AccessibleHeaderText="BillId" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfBillItemId" Value='<%#DataBinder.Eval(Container.DataItem,"BillItemId") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="CustomerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfCustomerID" Value='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="SO Number" AccessibleHeaderText="SONumber">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSONumber" Text='<%#DataBinder.Eval(Container.DataItem,"SONumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Bill Number" AccessibleHeaderText="BillNumber">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBillNumber" Text='<%#DataBinder.Eval(Container.DataItem,"BillNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Item ID" AccessibleHeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="BilledQty" AccessibleHeaderText="BilledQty">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblBilledQty" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField AccessibleHeaderText="Edit">
                        <HeaderTemplate>
                            Edit
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' Text="Edit" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <br />
                            <span>

                                <asp:Button ID="btnPack" runat="server" OnClick="btnPack_Click" Visible="false" ValidationGroup="vgPack" CssClass="btn btn-primary" Text="Pack" />
                                &nbsp;
                   
                            </span>


                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">

                                        <uc1:CtrlUCPacking runat="server" ID="CtrlUCPacking" />

                                    </div>
                                </div>

                            </div>

                            <asp:Button ID="btnUnpack" runat="server" Visible="false" OnClick="btnUnpack_Click" CssClass="btn btn-primary" Text="Unpack" />
                            <asp:Button ID="btnsubmit" runat="server" Visible="false" OnClick="btnsubmit_Click" CssClass="btn btn-primary" Text="Submit" />

                        </div>
                    </div>
                </div>
            </div>


        </ContentTemplate>
    </asp:UpdatePanel>




    <script type="text/javascript">
        //Function to allow only numbers to textbox
        function validate(key) {
            //getting key code of pressed key
            var keycode = (key.which) ? key.which : key.keyCode;
            var phn = document.getElementById('txtBillNo');
            //comparing pressed keycodes
            if (!(keycode == 8 || keycode == 46) && (keycode < 48 || keycode > 57)) {
                return false;
            }
            else {
                //Condition to check textbox contains ten numbers or not
                if (phn.value.length < 10) {
                    return true;
                }
                else {
                    return false;
                }
            }
        }

        function validate() {
            if (document.getElementById("<%=txtCustName.ClientID%>").value == "") {
                alert("Name Feild can not be blank");
                document.getElementById("<%=txtCustName.ClientID%>").focus();
                return false;
            }
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvPacking').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd-mm-yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd-mm-yyyy' });
        }
    </script>

</asp:Content>
