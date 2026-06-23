<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="POPayment" CodeBehind="POPayment.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <section class="content" style="overflow-x: scroll">
                <div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="container_order">
                                <div class="stepwizard">
                                    <div class="stepwizard-row setup-panel">
                                        <%--<div class="stepwizard-step">
                                                <a href="#step-1" type="button" class="btn btn-primary btn-circle">1</a>
                                                <p>Step 1</p>
                                            </div>--%>
                                        <%--<div class="stepwizard-step">
                                                        <a href="#step-2" type="button" class="btn btn-default btn-circle" disabled="disabled">2</a>
                                                        <p>Step 2</p>
                                                    </div>
                                                    <div class="stepwizard-step">
                                                        <a href="#step-3" type="button" class="btn btn-default btn-circle" disabled="disabled">3</a>
                                                        <p>Step 3</p>
                                                    </div>--%>
                                    </div>
                                </div>

                                <asp:form role="form" action="" method="post">
                                    <%--<div class="row setup-content" id="step-1">--%>

                                    <div class="col-lg-12">
                                        <!-- Bill to Start -->
                                        <div class="box-header">
                                            <h3 class="box-title" id="TitleUserLeaveApplication">PO Payment</h3>
                                        </div>
                                        <form role="form">
                                            <div class="box-body">

                                                <div class="col-sm-1">
                                                    <div class="form-group">
                                                        <%--<asp:Label ID="lblExpenseDetails" Font-Bold="true" Text="Expense Details" runat="server"></asp:Label>--%>
                                                        <asp:Button runat="server" CssClass="btn btn-primary pull-left" ID="btnCreateLead" OnClick="btnCreateLead_Click" Text="Payment" OnClientClick="return CheckSelection(this.id)" />
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <asp:TextBox ID="txtPONo" runat="server" PlaceHolder="PO Number" CssClass="form-control" Visible="false" OnTextChanged="txtPONo_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    <%--<cc1:AutoCompleteExtender ID="autoVendorName" runat="server" ServiceMethod="GetVendors"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtPONo"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>--%>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <%--<asp:Button ID="btnAdd" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-left" OnClick="btnAdd_Click" Text="Add"></asp:Button>--%>
                                                        <%--<asp:Button runat="server" CssClass="btn btn-primary pull-left" ID="btnMakePayment" Text="Submit" OnClientClick="return CheckSelection(this.id)" OnClick="btnMakePayment_Click" />--%>
                                                        <%--<asp:Button ID="btnPayment" Text="Show Payment History" runat="server" CssClass="btn btn-primary pull-left" OnClick="btnPayment_Click" CausesValidation="true" />--%>
                                                        <asp:Button runat="server" ID="btnsubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-left" OnClick="btnsubmit_Click" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-lg-12">
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        &nbsp;
                                                    </div>
                                                </div>
                                            </div>

                                            <!-- /.box-body -->
                                        </form>
                                    </div>




                                    <%--</div>--%>

                                    <div class="box-body" align="left">
                                        <div class="col-lg-12">
                                            <div class="table  table-responsive">

                                                <%--<asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" OnRowDataBound="gvSOPayment_RowDataBound">--%>
                                                <asp:GridView ID="gvVendorDetails" runat="server" AutoGenerateColumns="false" PageSize="20" CssClass="table table-striped table-bordered" OnRowCommand="gvVendorDetails_RowCommand" OnRowDataBound="gvVendorDetails_RowDataBound">
                                                    <Columns>
                                                        <%-- <asp:TemplateField HeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="Select">
                                                            <ItemTemplate>
                                                                <div class="GridCheckBox">
                                                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="VendorID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblVendorID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"vendorID") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Vendor Name">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lblVendorName" runat="server" CommandName="SelectRow" CommandArgument='<%# Eval("POID") %>' Text='<%#DataBinder.Eval(Container.DataItem,"VendorName") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="PO ID">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPOID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="PO Status">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPOStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="PO Item Price">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblItemPrice" Text='<%#DataBinder.Eval(Container.DataItem,"ItemPrice") %>' runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="POBalance">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblBalance" Text='<%#DataBinder.Eval(Container.DataItem,"POBalance") %>' runat="server" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="PO No">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lblPONo" runat="server" CommandName="SelectRow" CommandArgument='<%# Eval("PO No") %>' Text='<%#DataBinder.Eval(Container.DataItem,"PO No") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>



                                                        <asp:TemplateField HeaderText="PO Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Total Price">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalPrice" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--<asp:TemplateField HeaderText="">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lbl" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="Paid Amount">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtPaidAmount" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Payment Mode">
                                                            <ItemTemplate>
                                                                <asp:DropDownList runat="server" ID="ddlPaymentmode1" CssClass="form-control"></asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Instrument No">
                                                            <ItemTemplate>
                                                                <asp:TextBox runat="server" ID="txtInstrumentNO" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox runat="server" ID="txtDate" CssClass="form-control"></asp:TextBox>
                                                                <cc1:CalendarExtender ID="calDate" TargetControlID="txtDate" Enabled="true" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Amount">
                                                            <ItemTemplate>
                                                                <asp:TextBox runat="server" ID="txtInvoiceAmount" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>




                                                    </Columns>
                                                </asp:GridView>

                                            </div>
                                            <%--<asp:Button ID="btnSubmit" Text="Submit" runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" OnClick="btnSubmit_Click" />--%>
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                &nbsp;
                                            </div>
                                        </div>
                                    </div>

                                    <div class="box-body" align="left">
                                        <div class="col-lg-12">
                                            <div class="table  table-responsive">
                                                <asp:GridView ID="gvPayment" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" OnRowDataBound="gvPayment_RowDataBound">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="VendorID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVendorID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"vendorID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Vendor Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVendorName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"VendorName") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="PO ID">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="PO Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice ID">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Invoice Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice Balance">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceBal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceBalance") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Paid Amount">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtPaidAmt" runat="server" CssClass="TextBox Auto" AutoPostBack="true"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Payment Mode">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="DropDown Auto"></asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Instrument No">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtInstrument" runat="server" CssClass="TextBox Auto"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Date">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtDate" runat="server" CssClass="TextBox Auto"></asp:TextBox>
                                                                <cc1:CalendarExtender ID="caldate" TargetControlID="txtDate" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-lg-12">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                &nbsp; <%--<asp:Button runat="server" ID="btnsubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-left" OnClick="btnsubmit_Click" />--%>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="col-lg-12">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <asp:DropDownList ID="ddlSearchTearm" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Select"></asp:ListItem>
                                                    <asp:ListItem Value="POID" Text="PO ID"></asp:ListItem>
                                                    <asp:ListItem Value="InvoiceID" Text="Invoice ID"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <asp:TextBox runat="server" ID="txtSearch" CssClass="form-control"></asp:TextBox>
                                                <%--<asp:Button Text="Update" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnUpdate" CommandName="Update" runat="server" OnClick="btnUpdate_Click" />
                                                                <asp:Button Text="Delete" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnDelete" CommandName="Delete" runat="server" OnClick="btnDelete_Click" />
                                                                <asp:Button Text="Cancel" CssClass="btn btn-primary" Visible="false" Font-Bold="true" CausesValidation="false" ID="btnCancel" CommandName="Cancel" runat="server" OnClick="btnCancel_Click" />--%>
                                            </div>
                                        </div>

                                        <div class="col-sm-1">
                                            <div class="form-group">
                                                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-primary pull-left" />
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <asp:Button align="center" ID="btnclr" runat="server" Text="Clear" OnClick="btnclr_Click" CssClass="btn btn-primary pull-left" />
                                            </div>
                                        </div>

                                    </div>

                                    <div class="col-lg-12">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                &nbsp;
                                            </div>
                                        </div>
                                    </div>


                                    <div class="box-body" align="left">
                                        <%--CssClass="table table-striped table-bordered"--%>
                                        <div class="col-lg-12">
                                            <asp:GridView ID="gvPOHistory" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="true">
                                                <Columns>
                                                    <%--<asp:TemplateField HeaderText="PO No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPONo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PO No") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Vendor Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" Visible="false" >
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblVendorName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Vendor Name") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="PO Status" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn"  Visible="false" >
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPOStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Invoice Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceDate") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Total Price">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotalPrice" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                    <%--<asp:TemplateField HeaderText="Payment Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="ddlPaymentMode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                            </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">
        $(function () {

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvExpMgmntAdmin").dataTable();
            $('#gvCreateDelivery').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
        $(document).ready(function () {
            var navListItems = $('div.setup-panel div a'),
                    allWells = $('.setup-content'),
                    allNextBtn = $('.nextBtn');

            allWells.hide();

            navListItems.click(function (e) {
                e.preventDefault();
                var $target = $($(this).attr('href')),
                        $item = $(this);

                if (!$item.hasClass('disabled')) {
                    navListItems.removeClass('btn-primary').addClass('btn-default');
                    $item.addClass('btn-primary');
                    allWells.hide();
                    $target.show();
                    $target.find('input:eq(0)').focus();
                }
            });

            allNextBtn.click(function () {
                var curStep = $(this).closest(".setup-content"),
                    curStepBtn = curStep.attr("id"),
                    nextStepWizard = $('div.setup-panel div a[href="#' + curStepBtn + '"]').parent().next().children("a"),
                    curInputs = curStep.find("input[type='text'],input[type='url']"),
                    isValid = true;

                $(".form-group").removeClass("has-error");
                for (var i = 0; i < curInputs.length; i++) {
                    if (!curInputs[i].validity.valid) {
                        isValid = false;
                        $(curInputs[i]).closest(".form-group").addClass("has-error");
                    }
                }

                if (isValid)
                    nextStepWizard.removeAttr('disabled').trigger('click');
            });

            $('div.setup-panel div a.btn-primary').trigger('click');
        });

    
    </script>

</asp:Content>

