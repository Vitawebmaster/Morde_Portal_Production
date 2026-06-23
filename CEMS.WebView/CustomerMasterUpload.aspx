<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerMasterUpload.aspx.cs" Inherits="CEMS.WebView.CustomerMasterUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" />
    <asp:HiddenField ID="hfDealerID" runat="server" />
    <asp:UpdatePanel runat="server" ID="upCustomer" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="wrapper">
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <table>
                                <tr style="width:100%">
                                    <td style="width:25%">
                                        <%--<div class="col-md-3">
                                            <div class="form-group">--%>
                                                <label>Dealer</label>
                                                <asp:DropDownList runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistributor_SelectedIndexChanged" CssClass="form-control" ID="ddlDistributor">
                                                </asp:DropDownList>
                                          <%--  </div>
                                        </div>--%>
                                    </td>
                                    <%--<div class="col-md-3">
                                <div class="form-group hidden">
                                    <asp:Label runat="server" ID="lblWareHouse" Visible="false" Text="Warehouse" />
                                    <asp:DropDownList runat="server" CssClass="form-control" Visible="false" ID="ddlWarehouse" />
                                </div>
                            </div>--%>
                                    <td style="width:25%">
                                        <div class="col-md-2">
                                            <br />
                                            <asp:FileUpload ID="FileUpload" runat="server" />
                                        </div>
                                    </td>
                                    <td style="width:50%">
                                        <div class="col-md-3">
                                            <br />
                                            <asp:Button ID="btnUpload" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnUpload_Click" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            <asp:TextBox ID="txtDealer" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>
                            <div class="panel-body" style="overflow-x: scroll">
                                <div class="adv-table">
                                    <asp:GridView ID="gvQuickSaleUpload" runat="server" CssClass="table table-striped table-bordered">
                                    </asp:GridView>
                                </div>
                            </div>

                        </section>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
        </Triggers>
    </asp:UpdatePanel>

</asp:Content>
