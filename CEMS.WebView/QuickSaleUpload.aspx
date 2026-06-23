<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="QuickSaleUpload.aspx.cs" Inherits="CEMS.WebView.QuickSaleUpload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfDealerID" runat="server" />
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">

                    <div class="col-md-3">
                        <div class="form-group">
                            <asp:Label runat="server" ID="lblWareHouse" Visible="false" Text="Warehouse" />
                            <asp:DropDownList runat="server" CssClass="form-control" Visible="false" ID="ddlWarehouse" />
                        </div>
                    </div>
                    <div class="col-md-5">
                        <br />
                        <asp:FileUpload ID="FileUpload" runat="server" />
                    </div>
                    <div class="col-md-3">
                        <br />
                        <asp:Button ID="btnUpload" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnUpload_Click" />
                    </div>

                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    <asp:TextBox ID="txtDealer" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>

                    <div style="overflow-x: scroll">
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
