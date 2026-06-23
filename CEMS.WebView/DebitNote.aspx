<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="DebitNote" CodeBehind="DebitNote.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfUserID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

        <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>

        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblDebitNote" runat="server" Text="Debit Note" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>



                   
                            <table class="table table-bordered table-striped">
                                <tr>
                                    <div class="col-sm-12">
                                        <td>
                                            <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />

                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnMakeDebit_Click" CssClass="btn btn-primary" />

                                            <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" />

                                            <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" />
                                        </td>
                                    </div>
                                </tr>
                            </table>
                            <%--  <div class="box-footer col-sm-2">
                                &nbsp;
                            </div>
                            <div class="form-group"> 
                                &nbsp;
                            </div>
                            <div class="form-group">
                                &nbsp;
                            </div>--%>
                        <%--</div>
                    </div>--%>
                    <div class="container_order" id="divDebitData">

                        <div class="box-body">
                            <div class="col-lg-12">
                                <asp:UpdatePanel ID="upVendor" runat="server">
                                    <ContentTemplate>
                                        <table class="table table-bordered table-striped">
                                            <tr>
                                                <div class="col-sm-12">
                                                <td>
                                                    <label>Vendor Name</label>
                                                    <asp:TextBox ID="txtVendorName" runat="server" CssClass="form-control" OnTextChanged="txtVendorName_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="autoVendorName" runat="server" ServiceMethod="GetVendors"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtVendorName"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                     <asp:RequiredFieldValidator ID="rfvVendorName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtVendorName" Text="**"></asp:RequiredFieldValidator>
                                                </td>
                                                <td>
                                                    <label>User</label>
                                                    <asp:TextBox ID="txtUser" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <label>Date</label>
                                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control"></asp:TextBox>
                                                   <%-- <cc1:CalendarExtender ID="txtDate1" TargetControlID="txtDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />--%>
                                                </td>
                                            </tr>
                                            <tr>

                                                <td>
                                                    <label>Invoice No</label>
                                                    <%--<asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control" AutoPostBack="true"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="ddlInvoiceNo" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>

                                                </td>
                                                <td>
                                                    <label>Purchase Order</label>
                                                    <asp:TextBox ID="txtPurchaseOrder" CssClass="form-control" runat="server"></asp:TextBox>
                                                     <asp:RequiredFieldValidator ID="rfvPurchaseOrder" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtPurchaseOrder" Text= "*"></asp:RequiredFieldValidator>
                                                </td>
                                                <td>
                                                    <label>Debit Amount</label><br />
                                                    <asp:TextBox ID="txtDebitAmt" CssClass="form-Control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDebitAmt" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtDebitAmt" Text= "*"></asp:RequiredFieldValidator>
                                                    <label>INR</label>
                                                </td>
                                            </tr>
                                        </table>
                                        <%--<div class="col-sm-2">
                                            <div class="form-group">
                                                <br />
                                                <br />

                                            </div>
                                        </div>--%>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>

                        </div>

                    </div>

                </div>
            </div>

<%--            <div class="box-body table-responsive no-padding" align="center">--%>
                <div class="chbSelAll">
                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                </div>
                <asp:GridView Width="100%" CssClass="table table-bordered table-striped" runat="server" ID="gvDebitNote" AutoGenerateColumns="false" UseAccessibleHeader="true">
                    <PagerStyle CssClass="gvPagerCss" />
                    <Columns>
                        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="User ID" AccessibleHeaderText="User ID">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Vendor Name" AccessibleHeaderText="Vendor Name">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblVendorname" Text='<%#DataBinder.Eval(Container.DataItem,"Vendorname") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="User Name" AccessibleHeaderText="User Name">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblUserName" Text='<%#DataBinder.Eval(Container.DataItem,"UserName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDebitDate" Text='<%#DataBinder.Eval(Container.DataItem,"DebitDate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Invoice No" AccessibleHeaderText="Invoice No">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblInvoiceNo" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Purchase Order" AccessibleHeaderText="Purchase Order">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPurchaseOrder" Text='<%#DataBinder.Eval(Container.DataItem,"PurchaseOrder") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Debit Amount" AccessibleHeaderText="Debit Amount">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblDebitAmount" Text='<%#DataBinder.Eval(Container.DataItem,"DebitAmount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="edit">

                            <ItemTemplate>

                                <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </section>

    <script type="text/javascript">
        $("#divDebitData").hide();

        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divDebitData").show();
            }
            else {
                $(this).val("Add New");
                $("#divDebitData").hide();
            }

        });


        $("#divDebitData").hide();
        $(function () {





            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divDebitData").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divDebitData").hide();

            }
        });


          
        $(function () {


            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });
             

        });

    </script>
</asp:Content>

