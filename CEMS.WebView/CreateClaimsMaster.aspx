<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateClaimsMaster.aspx.cs" Inherits="CEMS.WebView.CreateClaimsMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      
    <div class="wrapper" style="overflow-x: scroll">
        <div class="box-primary">
            <div class="col-xs-12" id="divClaimAddNewDetail">

                <div class="col-xs-12">
                    <div class="box box-primary">

                        <%--<div class="col-sm-4">
                        <div class="form-group">
                            <label>Claim No</label>

                            <asp:TextBox ID="txtClaimNo" runat="server" class="form-control"></asp:TextBox>
                        </div>
                    </div>--%>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Claim Type</label>
                                <asp:TextBox ID="txtClaimType" runat="server" class="form-control"></asp:TextBox>
                            </div>

                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Claim Date</label>
                                <div class="input-group">
                                    <div class="input-group-addon">
                                        <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox ID="txtClaimDate" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>

                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>SO Date</label>
                                <div class="input-group">
                                    <div class="input-group-addon">
                                        <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox ID="txtSoDate" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Invoice Date</label>
                                <div class="input-group">
                                    <div class="input-group-addon">
                                        <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox ID="txtInvoiceDate" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Discount</label>
                                <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Bill No</label>
                                <asp:TextBox ID="txtBillno" runat="server" class="form-control"></asp:TextBox>
                            </div>

                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>So No</label>
                                <asp:TextBox ID="txtSONo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>




                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Invoice Amount</label>
                                <asp:TextBox ID="txtInvoiceAmount" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Customer Name</label>
                                <asp:TextBox ID="txtCustName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Product Description</label>
                                <asp:TextBox ID="txtProdDesc" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Claim Amount</label>
                                <asp:TextBox ID="txtClaimAmt" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Comment</label>
                                <asp:TextBox ID="txtComment" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="form-group">
                                <label>Status</label>
                                <asp:TextBox ID="txtStatus" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-4">
                            <div class="form-group">
                                <div></div>

                            </div>

                        </div>




                    </div>

                </div>

                <div class="col-xs-12">
                    <asp:Button Text="Submit" ID="btnSubmit" CssClass="btn btn-primary pull-Left" runat="server" />
                </div>
            </div>
        </div>
    </div>
   
    <script>
        $(document).ready(function () {
         
            $("#ctl00_ContentPlaceHolder1_txtClaimDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtInvoiceDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtSoDate").datepick({ dateFormat: 'dd M yyyy' });

        });

   </script>
</asp:Content>
