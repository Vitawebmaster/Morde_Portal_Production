<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ARPayments.aspx.cs" Inherits="CEMS.WebView.ARPayments" %>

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

    <asp:ScriptManager ID="sccript" runat="server"></asp:ScriptManager>
    <asp:HiddenField runat="server" ID="hfcustomerID" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="Hdfcountgrid" runat="server" />

            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">

                            <div class="panel-body">


                                <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                                    <asp:View runat="server" ID="ViewStep1">

                                        <div class="row setup-content" id="step-1">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <h4>
                                                                <label>Total Outstanding Amount : </label>
                                                                <asp:Label runat="server" Font-Bold="true" ID="lblBalanceAmt1" /></h4>


                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-md-1 pull-right">
                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                        <ProgressTemplate>

                                                            <img src="Images/ajax-loader.gif" />

                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Cutomer Name</label>
                                                            <asp:TextBox ID="txtSearchTerm" PlaceHolder="Cutomer Name" CssClass="form-control" OnTextChanged="txtSearchTerm_TextChanged" AutoPostBack="true" runat="server" />
                                                            <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                                MinimumPrefixLength="1"
                                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                TargetControlID="txtSearchTerm"
                                                                UseContextKey="true"
                                                                OnClientItemSelected="ClientItemSelected"
                                                                CompletionListCssClass="completionList"
                                                                CompletionListItemCssClass="listItem"
                                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                                            </cc1:AutoCompleteExtender>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <br />
                                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnCreateLead" OnClick="btnCreateLead_Click" Text="Display Outstandings" OnClientClick="return CheckSelection(this.id)" />
                                                    </div>
                                                    <div class="col-md-4">
                                                        <br />
                                                        <asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" Visible="false" Text="Settle Bill" CssClass="btn btn-primary pull-right" />
                                                    </div>

                                                </div>
                                            </div>

                                            <div class="adv-table">
                                                <div class="panel-body">



                                                    <asp:GridView ID="gvSOPayment" runat="server" EmptyDataText="There Is No Record" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">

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
                                                            <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">

                                                                <ItemTemplate>

                                                                    <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>




                                                            <asp:TemplateField HeaderText="Bill No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bill No">

                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblBill_Id" Text='<%#DataBinder.Eval(Container.DataItem,"BillNumber") %>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lblBillId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:TemplateField HeaderText="Total  Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Total  Amount">

                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblTotalAmt" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>






                                                            <asp:TemplateField HeaderText="Receipt Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Receipt Amount">

                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblReceiveAmount" Text='<%#DataBinder.Eval(Container.DataItem,"RecievedAmount","{0:n2}") %>'></asp:Label>

                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Balance Amount" ItemStyle-HorizontalAlign="Right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Balance Amount">

                                                                <ItemTemplate>

                                                                    <asp:Label runat="server" ID="lblBalanceAmt" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                    <%--</div>--%>
                                                </div>
                                            </div>
                                            <%--</div>--%>

                                            <%--<asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" Visible="false" Text="Next" CssClass="btn btn-primary nextBtn btn-lg pull-right" />--%>
                                        </div>
                                    </asp:View>

                                    <asp:View runat="server" ID="ViewStep2">
                                        <div class="row setup-content" id="step-2">
                                            <div class="row">
                                                <div class="col-lg-12">
                                                    <%--<div class="box box-primary">--%>

                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Payment Mode</label>

                                                            <asp:DropDownList runat="server" ID="ddlPaymentMode" OnSelectedIndexChanged="ddlPaymentMode_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Instrument No</label>
                                                            <asp:TextBox ID="txtInstrumentNo" runat="server" class="form-control" placeholder="Instrument No"></asp:TextBox>

                                                        </div>
                                                    </div>





                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="col-xs-12  text-right">
                                                        <asp:Button runat="server" ID="btnBackStep2" OnClick="btnBackStep2_Click" Text="Back" CssClass="btn btn-primary" />
                                                        <asp:Button runat="server" ID="Button1" OnClick="btnNextStep2_Click" ValidationGroup="vgSubmit" Text="Continue" CssClass="btn btn-primary" />

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:View>


                                    <asp:View runat="server" ID="ViewStep3">

                                        <div class="row setup-content" id="step-3">

                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Bank Name</label>
                                                            <asp:TextBox ID="txtBankName" runat="server" class="form-control" placeholder="Bank Name"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Branch Name</label>
                                                            <asp:TextBox ID="txtBranchName" runat="server" class="form-control" placeholder="Branch Name"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Instrument Amount</label>
                                                            <asp:TextBox ID="txtInstrumentAmount" onkeypress="return ValDigit(this);" runat="server" OnTextChanged="txtInstrument_Amount_TextChanged" AutoPostBack="true" class="form-control" placeholder="Instrument Amount"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Instrument Balance Amount</label>
                                                            <br />
                                                            <asp:Label ID="lblInstrumentBalanceAmount" runat="server" class="form-control" />


                                                        </div>
                                                    </div>

                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">

                                                    <asp:GridView ID="gvSelectedSO" DataKeyNames="BillId" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">

                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Bill No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bill No">

                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblBill_Id" Text='<%#DataBinder.Eval(Container.DataItem,"BillNumber") %>'></asp:Label>
                                                                    <asp:Label runat="server" ID="lblBillId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total  Amount" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Total  Amount">

                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblTotalAmt" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:TemplateField HeaderText="Balance Amount" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Balance Amount">

                                                                <ItemTemplate>

                                                                    <asp:Label runat="server" ID="lblBalanceAmt" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>



                                                            <asp:TemplateField HeaderText="Settlement Amount" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Settlement Amount">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtSettlementAmount" Style='text-align: right' runat="server" class="form-control"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Select">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkSettle" OnClick="lnkSettle_Click" Text="Settle" runat="server" />
                                                                    <asp:LinkButton ID="lnkCancel" Visible="false" OnClick="lnkCancel_Click" Text="Cancel" runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>

                                            </div>




                                            <div class="col-xs-12  text-right">
                                                <asp:Button runat="server" ID="btnSubmit" Text="Submit" Visible="false" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                                                <asp:Button runat="server" ID="Button2" OnClick="btnBackStep3_Click" Text="Back" CssClass="btn btn-primary" />
                                            </div>
                                        </div>
                                    </asp:View>
                                </asp:MultiView>


                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

        $(document).ready(function () {

            $(".no-print").hide();
            $("ctl00_ContentPlaceHolder1_gvSOPayment").dataTable();
            $('#gvSOPayment').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });



        $(".no-print").hide();
        $("#ctl00_ContentPlaceHolder1_gvSelectedSO").dataTable();
        $('#gvCalculateLeave').dataTable({
            "bPaginate": true,
            "bLengthChange": false,
            "bFilter": false,
            "bSort": true,
            "bInfo": true,
            "bAutoWidth": false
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSOPayment').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
         }
    </script>
</asp:Content>

