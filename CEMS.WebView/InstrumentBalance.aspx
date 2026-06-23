<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="InstrumentBalance.aspx.cs" Inherits="CEMS.WebView.InstrumentBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">

        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">
                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblInstrumentBalance" runat="server" Text="Instrument Balance" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                        <div class="box-footer col-sm-2">
                            <asp:Button runat="server" ID="btnPaymentNotification" OnClick="btnPaymentNotification_Click" Text="Payment Notification" CssClass="btn btn-primary" />
                        </div>

                    </div>
                </div>
            </div>
        </div>








        <div class="box-body table-responsive no-padding" align="center">
            <div class="chbSelAll">
                <asp:CheckBox runat="server" Visible="false" EmptyDataText="There is No Record" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
            </div>
            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvPaymentNotification" AutoGenerateColumns="false" UseAccessibleHeader="true">
                <PagerStyle CssClass="gvPagerCss" />
                <Columns>
                    <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                        <ItemTemplate>
                            <div class="GridCheckBox">
                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Bank Name" AccessibleHeaderText="Bank Name">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblInstrumentType" Text='<%#DataBinder.Eval(Container.DataItem,"BankName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Branch Name" AccessibleHeaderText="Branch Name">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblBranchName" Text='<%#DataBinder.Eval(Container.DataItem,"BranchName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                       <asp:TemplateField HeaderText="Payment Mode" AccessibleHeaderText="Payment Mode">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblPaymentMode" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentMode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>



                    <asp:TemplateField HeaderText="Instrument Number" AccessibleHeaderText="Instrument Number">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblInstrumentNumber" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Instrument Amount" AccessibleHeaderText="Instrument Amount">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblInstrumentAmount" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentAmount") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Instrument Balance" AccessibleHeaderText="Instrument Balance">

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblInstrumentBalance" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentBalanceAmount") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>
    </section>
    <script type="text/javascript">


        $(document).ready(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvPaymentNotification").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });






    </script>
</asp:Content>
