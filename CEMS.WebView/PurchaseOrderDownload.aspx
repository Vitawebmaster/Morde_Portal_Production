<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PurchaseOrderDownload.aspx.cs" Inherits="CEMS.WebView.PurchaseOrderDownload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

        <div class="wrapper" style="overflow-x: scroll">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Purchase Order Download
                        </header>
                        <div class="col-sm-4">
                            <label>From Date</label>
                            <div class="input-group">
                                <div class="input-group-addon">
                                    <i class="fa fa-calendar"></i>
                                </div>
                                <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <label>To Date</label>
                            <div class="input-group">
                                <div class="input-group-addon">
                                    <i class="fa fa-calendar"></i>
                                </div>
                                <asp:TextBox runat="server" ID="txtToDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <asp:Button runat="server" ID="btnDownloadTemplate" Text="Download Excel Template" CssClass="btn btn-Primary btn-lg pull-left " OnClick="btnDownloadTemplate_Click" />
                        </div>
                    </div>

                </div>
            </div>
        </div>
        <script>
          function pageLoad() {


                $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
                $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


            }

        </script>
</asp:Content>
