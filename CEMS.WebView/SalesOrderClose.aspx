<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SalesOrderClose.aspx.cs" Inherits="CEMS.WebView.SalesOrderClose" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>


    <div class="wrapper" style="overflow-x: scroll">
        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
            <ContentTemplate>
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div role="form" class="forms-title">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3 pull-left">
                                            <div class="form-group">
                                                <label>Sales Order Number</label>
                                                <asp:TextBox ID="txtSearchSalesOrderNo" Height="40px" CssClass="form-control" onkeypress="return onlyNumbers(this);" PlaceHolder="Sales Order Number" runat="server" />

                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div class="form-group">
                                                <asp:Button runat="server" class="btn btn-post mtop25 " ID="btnsearch" OnClick="btnsearch_Click" Text="View"  />
                                            </div>
                                        </div>

                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>


                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Sales Order Details
                            </header>

                            <div class="panel-body">
                                <div class="adv-table">

                                    <asp:GridView ID="gvSOItemsGrid" UseAccessibleHeader="true" runat="server" CssClass="table table-bordered table-striped"  AutoGenerateColumns="false">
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
                                            <asp:TemplateField HeaderText="ItemId" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>' />
                                                    <asp:Label ID="lblSOItemId" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SOItemId") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ItemCode" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="SO Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSOQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SOQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Billed Qty">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBilledQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Amount" ItemStyle-CssClass="text-right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetAmount" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NetAmount") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>

                                </div>
                                <div class="row">
                                    <div class="col-md-12 ">
                                        <br />
                                        <span class="title-tools pull-right">
                                            <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
                                        </span>
                                    </div>
                                </div>

                            </div>

                        </section>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <script type="text/javascript">
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSOItemsGrid').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
