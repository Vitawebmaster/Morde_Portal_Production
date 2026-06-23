<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="SOPayment" CodeBehind="SOPayment.aspx.cs" %>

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
        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">

                    <div class="col-lg-12">

                        <div class="box-header">
                            <h3 class="box-title" id="TitleUserLeaveApplication">SO Payment</h3>
                        </div>
                    </div>


                    <div class="box-body">
                               <div class="col-sm-12">
                        <div class="col-sm-4">
                            <label>Cutomer Name</label>
                            <asp:TextBox ID="txtSearchTerm" PlaceHolder="Cutomer Name" CssClass="form-control" OnTextChanged="txtSearchTerm_TextChanged" AutoPostBack="true" runat="server" />
                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetDetails"
                                MinimumPrefixLength="1"
                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                TargetControlID="txtSearchTerm"
                                CompletionListCssClass="completionList"
                                CompletionListItemCssClass="listItem"
                                CompletionListHighlightedItemCssClass="itemHighlighted">
                            </cc1:AutoCompleteExtender>
                        </div>

                        
                            <div class="box-footer col-sm-2">
                               <br />
                                <asp:Button runat="server" CssClass="btn btn-primary" ID="btnCreateLead" OnClick="btnCreateLead_Click" Text="Payment History" OnClientClick="return CheckSelection(this.id)" />
                                 </div>
                                 
                                 <div class="box-footer col-sm-2">
                                <br />
                                  <input type="button" value="Add New" id="btnAdd" visible="false" runat="server" class="btn btn-primary addNew" />
                            </div>

                                     <div class="box-footer col-sm-2">
                                         <br />
                                <asp:Button runat="server" ID="btnInstrumentBalance" OnClick="btnInstrumentBalance_Click" Text="Remaining Instrument Balance" CssClass="btn btn-primary" />
                            </div>
                                  

                    </div>
                        </div>


                   



                    <div class="Box-Body">


                        <div class="container_order" id="divSoPayment">
                            <div class="box-body">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                    <ContentTemplate>

                                        <div class="box-body">
                                            <div class="box-header">

                                                <div class="col-lg-12">

                                                    <div class="box-header">
                                                        <h3 class="box-title" id="H1">Instrument Details</h3>
                                                    </div>
                                                </div>

                                                <div class="col-lg-12">
                                                    <div class="box box-primary">
                                                        <div class="col-sm-4">
                                                            <div class="form-group">
                                                                <label>Bank Name</label>
                                                                <asp:TextBox ID="txtBankName" runat="server" class="form-control" placeholder="Bank Name"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-sm-4">
                                                            <div class="form-group">
                                                                <label>Branch Name</label>
                                                                <asp:TextBox ID="txtBranchName" runat="server" class="form-control" placeholder="Branch Name"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                     
                                                    </div>


                                                </div>



                                                <div class="col-lg-12">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Payment Mode</label>

                                                            <asp:DropDownList runat="server" ID="ddlPaymentMode" OnTextChanged="ddlPaymentMode_TextChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                            <asp:Label runat="server" ID="lblValPaymentMode" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlPaymentMode" runat="server" ValidationGroup="vgSubmit" />--%>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Instrument No</label>
                                                            <asp:TextBox ID="txtInstrumentNo" runat="server" OnTextChanged="txtInstrumentNo_TextChanged" AutoPostBack="true" class="form-control" placeholder="Instrument No"></asp:TextBox>
                                                            <asp:Label runat="server" ID="lblValInstrumentNo" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="txtInstrumentNo" runat="server" ValidationGroup="vgSubmit" />--%>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Instrument Amount</label>
                                                            <asp:TextBox ID="txtInstrumentAmount"  runat="server" OnTextChanged="txtInstrumentAmount_TextChanged1" AutoPostBack="true" class="form-control" placeholder="Instrument Amount"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                </div>

                                            </div>
                                        </div>

                                        <div class="box-body">
                                            <div class="box-header">

                                                <div class="col-lg-12">
                                                    <div class="box-header">
                                                        <h3 class="box-title" id="H3">SO Details</h3>
                                                    </div>
                                                </div>



                                                <div class="col-lg-12">
                                                    <div class="box box-primary">
                                                        <div class="col-sm-4">
                                                            <div class="form-group">
                                                                <label>Bill NO</label>
                                                                <asp:TextBox ID="txtBillNO" runat="server" class="form-control" placeholder="Bill NO"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-sm-4">
                                                            <div class="form-group">
                                                                <label>Total Amount</label>
                                                                <asp:TextBox ID="txtTotalAmount" runat="server" class="form-control" placeholder="Total Amount"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-sm-4">
                                                            <div class="form-group">
                                                                <label>Receive Amount</label>
                                                                <asp:TextBox ID="txtReceiveAmount" runat="server" class="form-control" placeholder="Receive Amount"></asp:TextBox>
                                                                <asp:Label runat="server" ID="lblValReceiveAmount" ForeColor="Red" Visible="false" Text="**"></asp:Label>
                                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" ErrorMessage="**" ControlToValidate="txtReceiveAmount" runat="server" ValidationGroup="vgSubmit" />--%>
                                                            </div>
                                                        </div>

                                                    </div>



                                                </div>







                                                <div class="col-lg-12">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Balance Amount</label>
                                                            <asp:TextBox ID="txtBalanceAmount" runat="server" onkeypress="return onlyNumbers(this);" class="form-control" placeholder="Balance Amount"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Total Assigned Amount</label>
                                                            <asp:TextBox ID="txtTotalAssignedAmount" runat="server" class="form-control" placeholder="Total Assigned Amount"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Instrument Balance Amount</label>
                                                            <asp:TextBox ID="txtInstrumentBalanceAmount" runat="server" class="form-control" placeholder="Instrument Balance Amount"></asp:TextBox>
                                                        </div>
                                                    </div>


                                                </div>
                                            </div>
                                        </div>



                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="box-body">
                                    <div class="col-lg-12">

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Date</label>

                                                <asp:TextBox ID="txtDate" runat="server" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                <asp:Label runat="server" ID="lblValDate" ForeColor="Red" Visible="false" Text="**"></asp:Label>

                                            </div>
                                        </div>

                                        <div class="box-footer col-sm-2">
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" ID="btnAddGD" Text="Add" OnClick="btnAdd_Click" Visible="false" />
                                        </div>

                                        <div class="box-footer col-sm-2">
                                            <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" OnClick="Button1_Click" ID="Button1" Text="Make Payment" OnClientClick="return CheckSelection(this.id)" />
                                        </div>

                                        <div class="box-footer col-sm-2">
                                               <br />
                                            <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSubmit" Text="Submit" OnClientClick="return CheckSelection(this.id)" OnClick="btnSubmit_Click" />
                                        </div>


                                    </div>
                                </div>
                            </div>
                        </div>



                    </div>


                </div>


            </div>

            <div class="box-body table-responsive">
                <asp:GridView ID="gvTempSOPayment" DataKeyNames="ID" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                    <Columns>

                        <%--<asp:TemplateField HeaderText="Sr No">
                            <ItemTemplate>
                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' />
                            <asp:Label ID="lblItemIndex" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"index") %>' ItemStyle-CssClass="hideGridColumn" />--
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:BoundField DataField="ID" HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                        <asp:BoundField DataField="BillNO" HeaderText="Bill NO" />
                        <asp:BoundField DataField="InstrumentNo" HeaderText="InstrumentNo" />
                        <asp:BoundField DataField="BankName" HeaderText="Bank Name" />
                        <asp:BoundField DataField="BranchName" HeaderText="Branch Name" />
                        <asp:BoundField DataField="PaymentMode" HeaderText="Payment Mode" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                        <asp:BoundField DataField="InstrumentAmount" HeaderText="Instrument Amount" />
                        <asp:BoundField DataField="ReceiveAmount" HeaderText="Receive Amount" />
                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" />
                        <asp:BoundField DataField="InstrumentBalance" HeaderText="Instrument Balance" />
                        <asp:BoundField DataField="Date" HeaderText="Date" />
                    </Columns>
                </asp:GridView>
            </div>



            <div class="box-body table-responsive no-padding" align="center">
                <div class="chbSelAll">
                    <asp:CheckBox runat="server" Visible="false" ID="chboxGrid" onclick="javascript:HeaderClick(this);" />
                </div>


                <asp:GridView ID="gvSOPayment" runat="server" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvSOPayment_RowDataBound" OnRowCommand="gvSOPayment_RowCommand" CssClass="table table-striped table-bordered">

                    <Columns>
                        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">

                            <ItemTemplate>
                                <%-- <asp:HiddenField runat="server" ID="hfCustomerID" Value='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:HiddenField>--%>
                                <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <%--      <asp:TemplateField HeaderText="SO Number" AccessibleHeaderText="SO Number">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblSONumber" Text='<%#DataBinder.Eval(Container.DataItem,"SONumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>



                        <asp:TemplateField HeaderText="Bill No" AccessibleHeaderText="Bill No">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblBillId" Text='<%#DataBinder.Eval(Container.DataItem,"BillId") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Total  Amount" AccessibleHeaderText="Total  Amount">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTotalAmt" Text='<%#DataBinder.Eval(Container.DataItem,"TotalInvoiceAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Balance Amount" AccessibleHeaderText="Balance Amount">

                            <ItemTemplate>

                                <asp:Label runat="server" ID="lblBalanceAmt" Text='<%#DataBinder.Eval(Container.DataItem,"BalanceAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--           <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hfStatus" Value='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:HiddenField>
                                <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                <%-- <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>--
                            </ItemTemplate>
                        </asp:TemplateField>--%>


                        <asp:TemplateField HeaderText="Receive Amount" AccessibleHeaderText="Receive Amount">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblReceiveAmount" Text='<%#DataBinder.Eval(Container.DataItem,"RecievedAmount") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>


                        <%--   <asp:TemplateField HeaderText="Payment Mode" AccessibleHeaderText="Payment Mode">

                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hfPaymentMode" Value='<%#DataBinder.Eval(Container.DataItem,"PaymentModeID") %>'></asp:HiddenField>
                                <asp:Label runat="server" ID="lblPaymentMode" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--       <asp:TemplateField HeaderText="Instrument No" AccessibleHeaderText="Instrument No">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInstrumentNo" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--                        <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%--           <asp:TemplateField HeaderText="Enabled" AccessibleHeaderText="Enabled" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblEnabled" Text=' <%#DataBinder.Eval(Container.DataItem,"IsEnabled").ToString()=="True"?"Enable":"Disable" %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <%-- <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" Text="Delete" runat="server" CommandArgument='<%# Eval("Id") %>' CommandName="Deleterow" CausesValidation="false"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                        <%--  <asp:TemplateField HeaderText="Make payment" AccessibleHeaderText="Make payment">
                                <ItemTemplate>
                                    <%--<asp:LinkButton CommandName="Make paymen" CommandArgument='<%# Eval("ID") %>' runat="server" CausesValidation="false"  ID="lnkView" Text="View" /> --
                                    <asp:LinkButton ID="lblMakepayment" CommandName="cmdEdit" Text="Make Payment" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' runat="server" />
                                </ItemTemplate>
                                <ItemStyle />
                            </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>

            </div>





        </div>

    </section>

    <script type="text/javascript">




        $(document).ready(function () {

            $("#divSoPayment").hide();
            function onlyNumbers(evt) {
                var e = event || evt; // for trans-browser compatibility
                var charCode = e.which || e.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57))
                    return false;
                return true;
            }
            $(function () {


                $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });



                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#divSoPayment").show();

                    $("#btnAdd").val("Cancel");
                }

                else {
                    $("#divSoPayment").hide();

                }
            });

            $(function () {


                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvSOPayment").dataTable();
                $('#gvSOPayment').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });


            });


            $(function () {


                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#divSoPayment").show();

                    $("#btnAdd").val("Cancel");
                }

                else {
                    $("#divSoPayment").hide();

                }
            });
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divSoPayment").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divSoPayment").hide();
                }

            });

        });

    </script>
</asp:Content>

