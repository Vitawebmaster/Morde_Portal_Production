<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CFormTracking.aspx.cs" Inherits="CEMS.WebView.CFormTracking" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="sccript" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <%--<div class="row" style="margin: 0; padding: 0;">
        <div class="box box-primary">
            <div class="box-header">
                <div class="box-body">--%>
    <%-- <div class="row" style="margin: 0; padding: 0;">
                                <div class="box box-primary">
                                    <div class="box-header">
                                        <div class="col-lg-12">
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCFormTracking" runat="server" Font-Bold="true" Text="C Form Tracking" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                                </div>
                                            </div>

                                        </div>
                                    </div>
                                </div>
                            </div>--%>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div class="wrapper" style="overflow-x: scroll">
                <!-- Vendor details start -->
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <header class="panel-heading">
                                <div class="col-md-1 ">
                                    <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                        <ProgressTemplate>

                                            <img src="Images/ajax-loader.gif" />

                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </div>
                                <br />
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">
                                    <div class="panel-body">

                                        <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                                            <asp:View runat="server" ID="ViewStep1">
                                                <div class="row setup-content" id="step-1">

                                                    <div class="box-body table-responsive no-padding" align="center">
                                                        <div class="chbSelAll">
                                                            <asp:CheckBox runat="server" Visible="false" ID="chboxGrid" onclick="javascript:HeaderClick(this);" />
                                                        </div>
                                                        <asp:GridView ID="gvCformTracking" runat="server" EmptyDataText="There Is No Record" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">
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
                                                                <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="PO No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblPONo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="Invoice Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Invoice Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Invoice Amount">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount","{0:n2}") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>



                                                        </asp:GridView>

                                                    </div>
                                                    <asp:Button runat="server" ID="btnNextStep1" OnClick="btnNextStep1_Click" Text="Next" CssClass="btn btn-primary pull-right" />

                                                </div>
                                            </asp:View>

                                            <asp:View runat="server" ID="ViewStep2">
                                                <div class="row setup-content" id="step-2">
                                                    <div class="row">
                                                        <div class="col-md-12">
                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>C Form No</label>
                                                                    <asp:TextBox ID="txtCFormNo" runat="server" class="form-control" placeholder="C Form No"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>C Form Amount</label>
                                                                    <asp:TextBox ID="txtCFormAmount" onkeypress="return ValDigit(this);" runat="server" class="form-control" placeholder="C Form Amount"></asp:TextBox>
                                                                </div>
                                                            </div>


                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1 pull-right">

                                                            <asp:Button runat="server" ID="Button2" OnClick="btnNextStep2_Click" Text="Next" CssClass="btn btn-primary pull-right" />
                                                        </div>
                                                        <div class="col-md-1 pull-right">
                                                            <asp:Button runat="server" ID="btnBackStep2" OnClick="btnBackStep2_Click" Text="Back" CssClass="btn btn-primary pull-right" />
                                                        </div>
                                                    </div>
                                                </div>

                                            </asp:View>
                                            <asp:View runat="server" ID="View1">
                                                <div class="row setup-content" id="step-3">

                                                    <%-- <div class="col-lg-12">
                                                                <div class="box box-primary">--%>
                                                    <div class="row">
                                                        <div class="col-md-12">

                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>C Form No</label>
                                                                    <br />
                                                                    <asp:Label ID="lblCFormNo" Font-Bold="true" class="form-control" runat="server" />
                                                                </div>
                                                            </div>


                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>C Form Amount</label>

                                                                    <br />
                                                                    <asp:Label ID="lblCFormAmount" Font-Bold="true" class="form-control" runat="server" />
                                                                </div>
                                                            </div>


                                                            <div class="col-md-4">
                                                                <div class="form-group">
                                                                    <label>C Form Date</label>
                                                                    <asp:TextBox ID="txtCFormDate" runat="server" class="form-control"></asp:TextBox>
                                                                </div>
                                                            </div>

                                                        </div>
                                                    </div>
                                                    <div class="row">

                                                        <div class="col-md-12">
                                                            <br />
                                                            <br />
                                                            <br />
                                                            <br />
                                                            <br />
                                                            <div class="panel">
                                                                <header class="panel-heading">
                                                                    Selected C-Forms
                                                                <div class="col-md-1 ">
                                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                                        <ProgressTemplate>

                                                                            <img src="Images/ajax-loader.gif" />

                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                </div>
                                                                </header>
                                                            </div>
                                                            <div class="chbSelAll">
                                                                <asp:CheckBox runat="server" Visible="false" ID="CheckBox1" onclick="javascript:HeaderClick(this);" />
                                                            </div>
                                                            <asp:GridView ID="gvSelectedCform" DataKeyNames="InvoiceNo" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered">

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
                                                                    <asp:TemplateField HeaderText="Invoice No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice No">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="PO No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="PO No">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPONo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>



                                                                    <asp:TemplateField HeaderText="Invoice Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Invoice Date">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Invoice Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Invoice Amount">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount","{0:n2}") %>' />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>

                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-1 pull-right">
                                                            <asp:Button runat="server" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />
                                                        </div>
                                                        <div class="col-md-1 pull-right">
                                                            <asp:Button runat="server" ID="Button1" OnClick="btnBackStep3_Click" Text="Back" CssClass="btn btn-primary pull-right" />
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
            </body> 
        </ContentTemplate>
    </asp:UpdatePanel>



    <script>
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtCFormDate").datepick({ dateFormat: 'dd M yyyy' });
        };
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCformTracking').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });

            $('#ctl00_ContentPlaceHolder1_gvSelectedCform').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

      
           
        
        $(document).ready(function () {





            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDealerPoPayment").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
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


    </script>
</asp:Content>
