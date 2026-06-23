<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="QuickSaleDownload.aspx.cs" Inherits="CEMS.WebView.QuickSaleDownload" %>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

<%--    <style type="text/css">
          .hideGridColumn {
            display: none;
        }


              .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

          .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 500px;
            height: 200px;
        }
    </style>--%>
  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfUserID" runat="server" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <!--body wrapper start-->
        <div class="wrapper">
            <!-- Bulk upload forms start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active" onclick="gettab(1);" id="tab1">
                                    <a href="#QuickSaleDownload" data-toggle="tab">Quick Sale Download</a>
                                </li>


                                <li class="" id="tab3">
                                    <a href="#SoData" onclick="gettab(3);" data-toggle="tab">Bill Download</a>
                                </li>

                              <%--   <li class="" id="tab3">
                                    <a href="#QuickSaleUpload" onclick="gettab(3);" data-toggle="tab">Quick Sale Upload</a>
                                </li>--%>


                            </ul>
                        </header>

                        <div class="panel-body">
                            <div class="tab-content">
                                <div class="tab-pane active" id="QuickSaleDownload">


                                    <div role="form" class="forms-title">

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Start Date</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txtToDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="btnDownloadTemplate" Text="Download Excel Template" OnClick="btnDownloadTemplate_Click" class="btn btn-primary" />
                                            </div>
                                        </div>

                                    </div>


                                </div>



                                <div class="tab-pane" id="SoData">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Start Date</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txtfromdate1" class="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <div class="input-group">
                                                        <asp:TextBox runat="server" ID="txttodate1" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button runat="server" ID="btnDownload" Text="Download Excel Template" OnClick="btnDownload_Click" class="btn btn-primary" />
                                            </div>
                                        </div>
                                    </div>
                                </div>


                      <%--          <div class="tab-pane" id="QuickSaleUpload">

                                    <div role="form" class="forms-title">

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>User Name</label>
                                                    <div>
                                                        <asp:Label ID="lblUserName" runat="server" />
                                                        <asp:TextBox ID="txtNameOfInvoice" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Upload Excel</label>
                                                    <asp:FileUpload ID="FileUploadInvoice" runat="server" />
                                                </div>
                                            </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <asp:Button ID="btnSalesOrderBillingUpload" runat="server" Text="Submit" CssClass="btn btn-primary" />
                                                <asp:Button ID="btnInvoiceClear" runat="server" Text="Clear" CssClass="btn btn-primary" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-12 text-right">
                                                <div class="table table-responsive">
                                                    <asp:GridView ID="gvForInvoice" runat="server" CssClass="table table-striped table-bordered">
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>


                                    </div>


                                </div>--%>
                            </div>
                        </div>


                    </section>
                </div>
            </div>
            <!-- Bulk upload forms end -->
        </div>

        <!--body wrapper end-->





    </section>
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { getsavetab(); });
        function getsavetab() {
            $("#tab1").removeClass("active");
            var tabitem = localStorage.getItem("tab");
            $("#QuickSaleDownload").removeClass("active");
            $("#InvoiceData").removeClass("active");
            $("#SoData").removeClass("active");
            $("#QuickSaleUpload").removeClass("active");
            if (tabitem == "tab1") {
                $("#QuickSaleDownload").addClass("active");
            }
            else if (tabitem == "tab2") {
                $("#InvoiceData").addClass("active");
            }
            else if (tabitem == "tab3") {
                $("#SoData").addClass("active");
            }
            else if (tabitem == "tab4") {
                $("#QuickSaleUpload").addClass("active");
            }
            $("#" + tabitem).addClass("active");

        }

      <%--  function validate() {
            var ReportName = document.getElementById('<%=txtReportName.ClientID %>').value;
            var TourName = document.getElementById('<%=txtTourName.ClientID %>').value;
            var TourType = document.getElementById('<%=ddlTourType.ClientID %>').value;
            if (ReportName == "") {
                alert("Enter Report Name");
                document.getElementById("<%=txtReportName.ClientID%>").focus();
                return false;
            }

            if(TourName=="")
            {
                alert("Enter Tour Name");
                document.getElementById("<%=txtTourName.ClientID%>").focus();
                return false;
            }

            if (TourType == "Select") {
                alert("Please select Tour Type");
                document.getElementById("<%=ddlTourType.ClientID%>").focus();
                return false;
            }
        }--%>

        function gettab(id) {
            alert[0];
            localStorage.setItem("tab", "tab" + id)

        }

        var data = "";
        //function checkdata() {

        //    data = $("#ctl00_ContentPlaceHolder1_ddlModeofTransport").val();
        //    setTimeout(function () {
        //        $("#ctl00_ContentPlaceHolder1_ddlModeofTransport").val(data);
        //    }, 1000);
        //}


       function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });

            $("#ctl00_ContentPlaceHolder1_txtfromdate1").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txttodate1").datepick({ dateFormat: 'dd M yyyy' });


        }
    </script>
</asp:Content>
