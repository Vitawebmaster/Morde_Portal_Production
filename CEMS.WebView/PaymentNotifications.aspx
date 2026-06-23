<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PaymentNotifications.aspx.cs" Inherits="CEMS.WebView.PaymentNotifications" %>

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

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <asp:ScriptManager runat="server" ID="ScriptManager1" />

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
                            <header class="panel-heading">
                     
                                <span class="tools pull-right">
                                    <div class="profile-pic pull-left">
                                        <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                    </div>

                                </span>
                                <br />
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">
                                    <div class="panel-body">
                                        <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                                            <asp:View runat="server" ID="ViewStep1">

                                                <div class="row setup-content" id="step-1">
                                                    <div class="row">
                                                        <div class="col-md-1 pull-left">
                                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                                <ProgressTemplate>

                                                                    <img src="Images/ajax-loader.gif" />

                                                                </ProgressTemplate>
                                                            </asp:UpdateProgress>
                                                        </div>
                                                        <div class="col-md-1 pull-right">
                                                            <asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" Text="Next" CssClass="btn btn-primary pull-right" />
                                                        </div>
                                                    </div>
                                                    <br />
                                                    <div class="box-body table-responsive no-padding" align="center">

                                                        <asp:GridView ID="gvDealerPoPayment" runat="server" EmptyDataText="There Is No Record" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">

                                                            <Columns>
                                                                <asp:TemplateField ItemStyle-Width="40px" HeaderText="" AccessibleHeaderText="">

                                                                    <HeaderTemplate>
                                                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                                    </HeaderTemplate>

                                                                    <ItemTemplate>
                                                                        <div class="GridCheckBox">
                                                                            <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                                        </div>
                                                                    </ItemTemplate>

                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="PO No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="PO No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPONo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Invoice No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Invoice Date" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Invoice Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Invoice Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Invoice Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceAmount" runat="server" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount","{0:n2}") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Paid Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Paid Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblPaidAmount" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"SettlementAmount","{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Balance Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Balance Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblBalanceAmount" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount","{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="PO Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="PO Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPOAmount" runat="server" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice","{0:n2}") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>


                                                </div>

                                            </asp:View>

                                            <asp:View runat="server" ID="ViewStep2">

                                                <div class="row setup-content" id="step-2">

                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>Payment Mode</label>

                                                                    <asp:DropDownList runat="server" ID="ddlPaymentMode" OnSelectedIndexChanged="ddlPaymentMode_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>

                                                                </div>
                                                            </div>
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>Instrument No</label>
                                                                    <asp:TextBox ID="txtInstrumentNo" runat="server" class="form-control" placeholder="Instrument No"></asp:TextBox>

                                                                </div>
                                                            </div>

                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="form-group">
                                                                <asp:Button runat="server" ID="Button1" OnClick="btnNextStep2_Click" ValidationGroup="vgSubmit" Text="Next" CssClass="btn btn-primary pull-right" />
                                                                <asp:Button runat="server" ID="btnBackStep2" OnClick="btnBackStep2_Click" Text="Back" CssClass="btn btn-primary pull-right" />

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                            </asp:View>


                                            <asp:View runat="server" ID="ViewStep3">

                                                <div class="row setup-content" id="step-3">
                                                    <asp:UpdatePanel runat="server" ID="update1" UpdateMode="Conditional">
                                                        <ContentTemplate>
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
                                                                            <asp:TextBox ID="txtInstrumentAmount" runat="server" OnTextChanged="txtInstrument_Amount_TextChanged" AutoPostBack="true" class="form-control" placeholder="Instrument Amount"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <div class="col-md-4">
                                                                        <div class="form-group">

                                                                            <label>Instrument Balance Amount</label>

                                                                            <asp:Label ID="lblInstrumentBalanceAmount" runat="server" class="form-control" />


                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                      
                                                    </asp:UpdatePanel>

                                                    <div class="row">

                                                        <asp:GridView ID="gvSelectedInvoices" DataKeyNames="InvoiceNo" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">

                                                            <Columns>
                                                                <%--           <asp:TemplateField ItemStyle-Width="40px">

                                                                <HeaderTemplate>
                                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                                </HeaderTemplate>

                                                                <ItemTemplate>
                                                                    <div class="GridCheckBox">
                                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                                    </div>
                                                                </ItemTemplate>

                                                            </asp:TemplateField>--%>

                                                                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Invoice No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Invoice Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Invoice Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceAmount" runat="server" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount","{0:n2}") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Balance Amount" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Balance Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblBalanceAmount" runat="server" ItemStyle-HorizontalAlign="Right" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount","{0:n2}") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Settlement Amount" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Settlement Amount">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtSettlementAmount" Style='text-align: right' runat="server" class="form-control"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Select" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Select">
                                                                    <ItemTemplate>

                                                                        <asp:LinkButton ID="lnkSettle" OnClick="lnkSettle_Click" ValidationGroup="vgSubmitt" Text="Settle" runat="server" />
                                                                        <%--CssClass="pagerlink"--%>
                                                                        <asp:LinkButton ID="lnkCancel" OnClick="lnkCancel_Click" Text="Cancel" Visible="false" runat="server" />
                                                                        <%--Style="display: none"--%>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                        </asp:GridView>

                                                    </div>

                                                    <div class="row">

                                                        <div class="col-md-12">
                                                            <div class="form-group">
                                                                <asp:Button runat="server" ID="btnSubmit" Visible="false" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                                                                <asp:Button runat="server" ID="Button2" OnClick="btnBackStep3_Click" OnClientClick="" Text="Back" CssClass="btn btn-primary pull-right" />

                                                            </div>
                                                        </div>
                                                    </div>

                                                </div>
                                            </asp:View>
                                        </asp:MultiView>
                                    </div>
                                </div>

                            </div>


                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="imgHelp" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">

        $(document).ready(function () {



            //$(function () {

            //    $(".no-print").hide();
            //    $("#ctl00_ContentPlaceHolder1_gvDealerPoPayment").dataTable();
            //    $('#gvDealerPoPayment').dataTable({
            //        "bPaginate": true,
            //        "bLengthChange": false,
            //        "bFilter": false,
            //        "bSort": true,
            //        "bInfo": true,
            //        "bAutoWidth": false
            //    });
            //});

            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices").dataTable();
                $('#gvCalculateLeave').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });

        });


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerPoPayment').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        //function setinstrument() {
        //    $("#ctl00_ContentPlaceHolder1_lblInstrumentBalanceAmount").text($
        //            ("#ctl00_ContentPlaceHolder1_txtInstrumentAmount").val());
        //}

        //var countclicks = "0";
        //var total = "";
        //$('.pagelink1').click(function () {
        //    var id = $(this).attr('id');
        //    var arra = id.split('_');
        //    $(this).hide();
        //    countclicks = parseInt(countclicks) - 1;
        //    //if (parseInt(countclicks) < 1)
        //    //{
        //    //     $("#ctl00_ContentPlaceHolder1_btnSubmit").css({ "display": "none" });
        //    //}

        //    $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_lnkSettle").css({ "display": "block" });

        //    if (total == "") {
        //        total = parseInt($("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").val());
        //    }
        //    else
        //        total = parseInt(total) - parseInt($("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").val());
        //    $("#ctl00_ContentPlaceHolder1_lblInstrumentBalanceAmount").text(
        //    (parseInt($("#ctl00_ContentPlaceHolder1_txtInstrumentAmount").val()) - (parseInt(total))));
        //    $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").removeAttr("name");

        //    $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").val('0')
        //    //  _txtSettlementAmount = "";
        //    return false;
        //});
        //$('.pagerlink').click(function () {
        //    var id = $(this).attr('id');
        //    var arra = id.split('_');
        //    countclicks = parseInt(countclicks) + 1;
        //    //  alert(countclicks);

        //    $("#ctl00_ContentPlaceHolder1_btnSubmit").css({ "display": "block" });
        //    $(this).hide();
        //    $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_lnkCancel").css({ "display": "block" });
        //    if (total == "") {
        //        total = parseInt($("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").val());





        //    }
        //    else
        //        total = parseInt(total) + parseInt($("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").val());
        //    $("#ctl00_ContentPlaceHolder1_lblInstrumentBalanceAmount").text(
        //        (parseInt($("#ctl00_ContentPlaceHolder1_txtInstrumentAmount").val()) - (parseInt(total))));
        //    $("#ctl00_ContentPlaceHolder1_gvSelectedInvoices_" + arra[3] + "_txtSettlementAmount").attr("name", "settleamt-" + arra[3]);
        //    alert(arra[3]);





        //    return false;
        //});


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




    </script>



</asp:Content>
