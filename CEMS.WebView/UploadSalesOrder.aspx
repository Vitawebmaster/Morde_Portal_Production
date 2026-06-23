<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="UploadSalesOrder.aspx.cs" Inherits="CEMS.WebView.UploadSalesOrder" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" />     >
    <asp:HiddenField ID="hfDealerID" runat="server" />

        <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <div class="col-md-3">
                        <div class="form-group">
                            <label>Dealer</label>
                            <asp:DropDownList runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistributor_SelectedIndexChanged" CssClass="form-control" ID="ddlDistributor">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label runat="server" ID="lblWareHouse" Visible="false" Text="Warehouse" />
                            <asp:DropDownList runat="server" CssClass="form-control" Visible="false"  ID="ddlWarehouse" />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <br />
                        <asp:FileUpload ID="FileUpload" runat="server" />
                    </div>
                    <div class="col-md-3">
                        <br />
                        <asp:Button ID="btnUpload" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnUpload_Click" />
                    </div>

                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    <asp:TextBox ID="txtDealer" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>

                      <div  style="overflow-x: scroll">
                          <asp:Label Text="InValid Customers Found" Visible="false" ForeColor="Red" runat="server" />
                        <div class="adv-table">
                            <asp:GridView ID="gvInvalidCust" runat="server" CssClass="table table-striped table-bordered">
                            </asp:GridView>
                        </div>
                    </div>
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
</asp:Content>
