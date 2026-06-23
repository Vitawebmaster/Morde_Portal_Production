<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ManualClaimsList.aspx.cs" Inherits="CEMS.WebView.ManualClaimsList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content"  style="overflow-x: scroll">

        <asp:HiddenField ID="hfClaimsId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <!--body wrapper start-->
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Claims List
                            <span class="tools pull-right">
                                <asp:Button runat="server" ID="btnAllClaims" Text="Create" OnClick="btnAllClaims_Click" CssClass="btn btn-primary" />

                            </span>
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center" style="overflow-x: scroll">
                                            <%--<div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>--%>
                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered"  runat="server" ID="gvClaims" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>

                                                   <%-- OnRowCommand="gvClaims_RowCommand"--%>
                                                    <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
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
                                                    <asp:TemplateField HeaderText="Claims ID" Visible="false" AccessibleHeaderText="Claims ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimsID" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimsID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Dealer ID" Visible="false" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="Dealer Name" Visible="false" AccessibleHeaderText="Dealer Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim No" AccessibleHeaderText="Claim No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimNo" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Type" AccessibleHeaderText="Claim Type" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:HiddenField runat="server" ID="hfClaimType" Value='<%#DataBinder.Eval(Container.DataItem,"ClaimType") %>'></asp:HiddenField>
                                                            <asp:Label runat="server" ID="lblClaimType" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimTypeName") %>'></asp:Label>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Dt" AccessibleHeaderText="Claim Dt">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimDt" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ClaimDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>


                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Discount ID" Visible="false" AccessibleHeaderText="Discount ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Bill No" AccessibleHeaderText="Bill No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBillNo" Text='<%#DataBinder.Eval(Container.DataItem,"BillNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO No" AccessibleHeaderText="SO No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSONo" Text='<%#DataBinder.Eval(Container.DataItem,"SONo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Invoice Dt" AccessibleHeaderText="Invoice Dt" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceDt" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"InvoiceDate").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO Date" Visible="false" AccessibleHeaderText="SO Date" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSODate" Text='<%#DataBinder.Eval(Container.DataItem,"SODate") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Invoice Amt" AccessibleHeaderText="Invoice Amt" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblInvoiceAmt" Text='<%#DataBinder.Eval(Container.DataItem,"InvoiceAmt") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Discount" AccessibleHeaderText="Discount" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDiscount" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Product " AccessibleHeaderText="Product No">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblProductNo" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Product Quantity" AccessibleHeaderText="Product Quantity" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblProductQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"ProductQuantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Claim Amount" AccessibleHeaderText="Claim Amount">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblClaimAmount" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Comments" AccessibleHeaderText="Comments" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblComments" Text='<%#DataBinder.Eval(Container.DataItem,"Comments") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>




                                                    <asp:TemplateField HeaderText="Display" AccessibleHeaderText="Display">

                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="imbtngvprospectus" Text="Display" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />

                                                            <%--<asp:ImageButton ID="imbtngvprospectus" AlternateText="Display" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>"  runat="server" />--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>

                            </section>
                        </div>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
        <%--</div>--%>
        <%--</div>--%>
    </section>

     <script type="text/javascript">
      $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvClaims").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvClaims').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
   </script>
</asp:Content>
