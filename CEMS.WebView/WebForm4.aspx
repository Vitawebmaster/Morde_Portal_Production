<%@ Page Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="WebForm4.aspx.cs" Inherits="CEMS.WebView.WebForm4" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfDealerID" runat="server" />
       <section class="content" style="overflow-x: scroll">

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                
                                <header class="panel-heading">
                                   
                                 
                                </header>
                     <div class="panel-body">
                    <div class="col-md-12">
                        <div class="col-md-12">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label runat="server" ID="lblDealer" Visible="true" >Dealer</label>
                                        <asp:DropDownList runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDistributor_SelectedIndexChanged" CssClass="form-control" ID="ddlDistributor">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label runat="server" ID="lblWareHouse" Visible="false" >Warehouse</label>
                                        <asp:DropDownList runat="server" CssClass="form-control" Visible="false" ID="ddlWarehouse" />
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
                            </div>

                            <%--   <div class="col-md-3 hidden">
                                    <div class="form-group">
                                        <asp:TextBox ID="txtDealer" runat="server" CssClass="form-control"> </asp:TextBox>
                                    </div>
                                </div>--%>


                            <%--   <asp:Label ID="lblMessage" runat="server"></asp:Label>--%>

                            <%--  <div class="panel-body" style="overflow-x: scroll">--%>
                            <%--  <div class="adv-table">--%>
                            <asp:GridView ID="gvstockUpload" Width="100%" CssClass="table table-striped table-bordered" runat="server" />

                            <%-- </div>--%>
                            <%--   </div>--%>
                        </div>
                    </div>
                         </div>
                          
                </div>
            </div>
        </div>
    </div>
           </section>
</asp:Content>

