<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerPOPayment.aspx.cs" Inherits="CEMS.WebView.DealerPOPayment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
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
    </style>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:HiddenField runat="server" ID="hfSOPaymentID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:HiddenField runat="server" ID="hfCustomerID" />
    <asp:HiddenField runat="server" ID="hfPaymentMode" />
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <section class="content" style="overflow-x: scroll">
        <%--<div class="row" style="margin: 0; padding: 0;">--%>
            <%--<div class="box box-primary">--%>
                <%--<div class="box-header">--%>
                    <%--<div class="col-lg-12">--%>
                        <%--<div class="box-header">
                            <h3 class="box-title" id="TitleUserLeaveApplication">PO Payment</h3>
                        </div>--%>
        <div class="wrapper">
			<!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            PO Payment
                          <span class="title-tools pull-right">
                                <asp:Button runat="server" ID="btnInstrumentBalance" OnClick="btnInstrumentBalance_Click" Text="Remaining Instrument Balance" CssClass="btn btn-primary" />
                          <button class="btn btn-new" type="button" data-toggle="collapse" id="btnAdd" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i> Add New</button>  
                          </span>
                   <%-- </div>--%>
                      </header>
                    <%--<div class="col-sm-12">--%>
                        <%--<div class="box box-primary">
                            <div class="box-footer col-sm-2">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>

                          

                            <div class="form-group">
                                &nbsp;
                            </div>
                            <div class="form-group">
                                &nbsp;                                       
                            </div>
                        </div>--%>
                    <%--</div>--%>


                    <%--<div class="Box-Body">--%>
                        <%--<div class="container_order" id="divDealerPOPayment">--%>

                            <%--<div class="box-body">--%>
                        <div class="panel-body collapse" id="collapseExample">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                    <ContentTemplate>
                                        <%--<div class="box-body">--%>
                                            <%--<div class="box-header">--%>
                                                <%--<div class="col-lg-12">
                                                    <div class="box-header">
                                                        <h3 class="box-title" id="H1">Instrument Details</h3>
                                                    </div>
                                                </div>--%>
                                        <header class="panel-heading">
                                            Instrument Details
                                         </header>
                                                <%--<div class="col-lg-12">--%>
                                                    <%--<div class="box box-primary">--%>

                                                <div class="row">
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
                                                    <%--</div>--%>
                                                <%--</div>--%>


                                                <%--<div class="col-lg-12">--%>


                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Payment Mode</label>

                                                            <asp:DropDownList runat="server" ID="ddlPaymentMode" OnTextChanged="ddlPaymentMode_TextChanged" class="form-control"></asp:DropDownList>
                                                            <asp:Label runat="server" ID="lblPaymentMode" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlPaymentMode" runat="server" ValidationGroup="vgSubmit" />--%>
                                                        </div>
                                                    </div>
                                                    </div>
                                                  <div class="row">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Instrument No</label>
                                                            <asp:TextBox ID="txtInstrumentNo" runat="server" OnTextChanged="txtInstrumentNo_TextChanged" AutoPostBack="true" class="form-control" placeholder="Instrument No"></asp:TextBox>
                                                            <asp:Label runat="server" ID="lblInstrumentNo" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" ErrorMessage="**" ControlToValidate="txtInstrumentNo" runat="server" ValidationGroup="vgSubmit" />--%>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Instrument Amount</label>
                                                            <asp:TextBox ID="txtInstrumentAmount" OnTextChanged="txtInstrumentAmount_TextChanged" AutoPostBack="true" runat="server" class="form-control" placeholder="Instrument Amount"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                   </div>



                                                <%--</div>--%>
                                            <%--</div>--%>
                                        <%--</div>--%>



                                        <%--<div class="box-body">--%>
                                            <%--<div class="box-header">--%>
                                                <%--<div class="col-lg-12">
                                                    <div class="box-header">
                                                        <h3 class="box-title" id="H3">Invoice Details</h3>
                                                    </div>
                                                </div>--%>
                                        <header class="panel-heading">
                                            Invoice Details
                                        </header>
                                                <%--<div class="col-lg-12">--%>
                                                    <%--<div class="box box-primary">--%>
                                                      <div class="row">
                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <label>Invoice No</label>
                                                                <asp:TextBox ID="txtInvoiceNo" runat="server" class="form-control" placeholder="Invoice No"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <label>Invoice Amount</label>
                                                                <asp:TextBox ID="txtInvoiceAmount" runat="server" class="form-control" placeholder="Invoice Amount"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-md-4">
                                                            <div class="form-group">
                                                                <label>Assigned Amount</label>
                                                                <asp:TextBox ID="txtAssignedAmount" runat="server" OnTextChanged="txtAssignedAmount_TextChanged" AutoPostBack="true" class="form-control" placeholder="Assigned Amount"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        </div>


                                                        <%--   <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>PO No</label>
                                                <asp:TextBox ID="txtPONo" runat="server" class="form-control" placeholder="PO No"></asp:TextBox>
                                            </div>
                                        </div>--%>
                                                        <%--    <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>PO Date</label>
                                                <asp:TextBox ID="txtPODate" runat="server" class="form-control" placeholder="PO Date"></asp:TextBox>
                                            </div>
                                        </div>--%>
                                                    <%--</div>--%>

                                                <%--</div>--%>
                                            <%--</div>--%>

                                            <div class="row">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>To Be Paid</label>
                                                        <asp:TextBox ID="txtBalanceAmount" runat="server" class="form-control" placeholder="Balance Amount"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Total Assigned Amount</label>
                                                        <asp:TextBox ID="txtTotalAssignedAmount" runat="server"  class="form-control" placeholder="Total Assigned Amount"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Instrument Balance Amount</label>
                                                        <asp:TextBox ID="txtInstrumentBalanceAmount" runat="server" class="form-control" placeholder="Instrument Balance Amount"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <%--     <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Invoice Date</label>
                                                    <asp:TextBox ID="txtInvoiceDate" runat="server" class="form-control" placeholder="Invoice Date"></asp:TextBox>
                                                </div>
                                            </div>--%>




                                                <%--     <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>PO Amount</label>
                                                <asp:TextBox ID="txtPOAmount" runat="server" class="form-control" placeholder="PO Amount"></asp:TextBox>
                                            </div>
                                        </div>--%>

                                                <%--                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList runat="server" ID="ddlStatus" class="form-control"></asp:DropDownList>
                                                <asp:Label runat="server" ID="lblstatus" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                               <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator3" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlStatus" runat="server" ValidationGroup="vgSubmit" />-
                                            </div>
                                        </div>--%>


                                                <%--                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Paid Amount</label>
                                                <asp:TextBox ID="txtPaidAmount" runat="server" class="form-control" placeholder="Paid Amount"></asp:TextBox>
                                                <asp:Label runat="server" ID="lblValPaidAmount" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="txtPaidAmount" runat="server" ValidationGroup="vgSubmit" />--

                                            </div>
                                        </div>--%>





                                                <%-- <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Settlement Amount</label>
                                                <asp:TextBox ID="txtSettlementAmount" runat="server" class="form-control" placeholder="Settlement Amount"></asp:TextBox>
                                            </div>
                                        </div>--%>
                                            </div>

                                         
                                        <%--</div>--%>





                                    </ContentTemplate>


                                </asp:UpdatePanel>


                                <%--<div class="box-body">--%>
                                    <div class="row">
                                    
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Date</label>
                                                     
                                                        <asp:TextBox ID="txtDate" runat="server" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                        <asp:Label runat="server" ID="lblDate" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                      
                                                    </div>
                                                </div>
                                           
                                 
                                        <div class="box-footer col-sm-2">

                                          
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" ID="btnPayment" Text="Payment" OnClick="btnPayment_Click" />

                                        </div>

                                        <div class="box-footer col-sm-2">
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" ID="Button1" Text="Add" OnClick="btnadd_Click" Visible="false" />
                                        </div>

                                        <div class="box-footer col-sm-2">
                                            <asp:Button runat="server" CssClass="btn btn-primary" CausesValidation="false" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" />
                                        </div>


                                    </div>






                                </div>

                            <%--</div>--%>
                        <%--</div>--%>

                    <%--</div>--%>
                <%--</div>--%>

            <%--</div>--%>
            <%--<div class="box-body table-responsive">--%>
                        <div class="panel-body">
                    <div class="adv-table">
                <asp:GridView ID="gvTempPOPayment" DataKeyNames="ID" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                    <Columns>

                        <asp:TemplateField HeaderText="Sr. NO">
                            <ItemTemplate>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' />
                                <%-- <asp:Label ID="lblItemIndex" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"index") %>' ItemStyle-CssClass="hideGridColumn" />--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ID" HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />


                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No" />

                        <asp:BoundField DataField="InstrumentNo" HeaderText="InstrumentNo" />

                        <asp:BoundField DataField="BankName" HeaderText="Bank Name" />
                        <asp:BoundField DataField="BranchName" HeaderText="Branch Name" />
                        <asp:BoundField DataField="InstrumentAmount" HeaderText="Instrument Amount" />
                        <asp:BoundField DataField="AssignedAmount" HeaderText="Assigned Amount" />

                        <asp:BoundField DataField="InstrumentBalanceAmount" HeaderText="Instrument Balance Amount" />
                        <asp:BoundField DataField="InvoiceAmount" HeaderText="Invoice Amount" />
                        <asp:BoundField DataField="Date" HeaderText="Date" />

                        <%--         <asp:TemplateField HeaderText="Assigned Amount">
                            <ItemTemplate>
                                <asp:Label ID="lblAssignedAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"AssignedAmount") %>' />

                            </ItemTemplate>
                        </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>
            <%--</div>--%>
             </div>
             </div>
            <%--<div class="box-body table-responsive no-padding" align="center">--%>
               <div class="panel-body">
                    <div class="adv-table">
                   <div class="chbSelAll">
                    <asp:CheckBox runat="server" Visible="false" ID="chboxGrid" onclick="javascript:HeaderClick(this);" />
                </div>
                <asp:GridView ID="gvDealerPoPayment" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvDealerPoPayment_RowDataBound" CssClass="table table-striped table-bordered">
                    <%--OnRowDataBound="gvDealerPoPayment_RowDataBound"--%>
                    <Columns>
                        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PO No" AccessibleHeaderText="PO No">
                            <ItemTemplate>
                                <asp:Label ID="lblPONo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PONO") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>


                        <%--  <asp:TemplateField HeaderText="PO Date" AccessibleHeaderText="PO Date">
                            <ItemTemplate>
                                <asp:Label ID="lblPODate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryDate") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>--%>



                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="Invoice No">
                            <ItemTemplate>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Invoice Date" AccessibleHeaderText="Invoice Date">
                            <ItemTemplate>
                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Invoice Amount" AccessibleHeaderText="Invoice Amount">
                            <ItemTemplate>
                                <asp:Label ID="lblInvoiceAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmount") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Paid Amount" AccessibleHeaderText="Paid Amount">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPaidAmount" Text='<%#DataBinder.Eval(Container.DataItem,"SettlementAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Balance Amount" AccessibleHeaderText="Balance Amount">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblBalanceAmount" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="PO Amount" AccessibleHeaderText="PO Amount">
                            <ItemTemplate>
                                <asp:Label ID="lblPOAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"TotalPrice") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:TemplateField HeaderText="Instrument Amount" AccessibleHeaderText="Instrument Ammount">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInstrumentAmount" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>


                        <%--                        <asp:TemplateField HeaderText="Payment Mode" AccessibleHeaderText="Payment Mode">

                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hfPaymentMode" Value='<%#DataBinder.Eval(Container.DataItem,"PaymentModeID") %>'></asp:HiddenField>
                                <asp:Label runat="server" ID="lblPaymentMode" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--<asp:TemplateField HeaderText="Instrument No" AccessibleHeaderText="Instrument No">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInstrumentNo" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>





                        <%--            <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentDate") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hfStatus" Value='<%#DataBinder.Eval(Container.DataItem,"PaymentStatus") %>'></asp:HiddenField>
                                <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"POStatus") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--                <asp:TemplateField HeaderText="Enabled" AccessibleHeaderText="Enabled" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblEnabled" Text=' <%#DataBinder.Eval(Container.DataItem,"IsEnabled").ToString()=="True"?"Enable":"Disable" %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>

              </div>
            </div>


            <%--</div>--%>

        <%--</div>--%>

</div>
</div>
</div>
 </div>
    </section>

    <script type="text/javascript">

        $(document).ready(function () {
            $("#divDealerPOPayment").hide();

            $(function () {

                $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });


                
                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#divDealerPOPayment").show();

                    // $("#ctl00_ContentPlaceHolder1_btnPayment").val("Cancel");
                }

                else {
                    $("#divDealerPOPayment").hide();

                }
            });

            $(function () {


                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvDealerPoPayment").dataTable();
                $('#gvDealerPoPayment').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });


            });


            $(function () {


                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvTempPOPayment").dataTable();
                $('#gvDealerPoPayment').dataTable({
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
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divDealerPOPayment").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divDealerPOPayment").hide();
                }

            });

        });

    </script>

</asp:Content>
