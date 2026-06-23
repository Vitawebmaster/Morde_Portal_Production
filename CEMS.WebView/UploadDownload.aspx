<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="UploadDownload.aspx.cs" Inherits="CEMS.WebView.UploadDownload" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x:scroll">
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
                                    <a href="#PODownload" data-toggle="tab">PO Download</a>
                                </li>

                                <li class="" id="tab3">
                                    <a href="#SoData" onclick="gettab(3);" data-toggle="tab">SO Upload</a>
                                </li>

                                <li class="" id="tab2">
                                    <a href="#InvoiceData" onclick="gettab(2);" data-toggle="tab">Invoice Upload</a>
                                </li>

                                <li class="" id="tab4">
                                    <a href="#AccountStatementData" onclick="gettab(4);" data-toggle="tab">Account Statement Upload</a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">
                                <div class="tab-pane active" id="PODownload">


                                    <div role="form" class="forms-title">
                                        <asp:UpdatePanel ID="upPoDownload" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Start Date</label>
                                                            <div class="input-group">
                                                                <%--     <div class="input-group-addon">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>--%>
                                                                <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>End Date</label>
                                                            <div class="input-group">
                                                                <%--  <div class="input-group-addon">
                                                            <i class="fa fa-calendar"></i>
                                                        </div>--%>
                                                                <asp:TextBox runat="server" ID="txtToDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12 text-right">
                                                        <asp:Button runat="server" ID="btnDownloadTemplate" Text="Download Excel Template" class="btn btn-primary" OnClick="btnDownloadTemplate_Click" />
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnDownloadTemplate" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>


                                </div>



                                <%--Design for SoUpload--%>

                                <div class="tab-pane" id="SoData">
                                    <asp:UpdatePanel runat="server" ID="upSoUpload" UpdateMode="Conditional">
                                        <ContentTemplate>

                                            <div role="form" class="forms-title">
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>User Name</label>
                                                            <div>
                                                                <asp:Label ID="Label1" runat="server" />
                                                                <asp:TextBox ID="txtNameOfSO" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>


                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Upload Excel</label>
                                                            <asp:FileUpload ID="FileUploadSO" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12 text-right">
                                                        <asp:Button ID="btnSoSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSoSubmit_Click" />
                                                        <asp:Button ID="btnSoClear" runat="server" Text="Clear" CssClass="btn btn-primary" OnClick="btnSoClear_Click" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12 text-right">
                                                        <div class="table table-responsive">
                                                            <asp:GridView ID="gvForSoUpload" runat="server" CssClass="table table-striped table-bordered">
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="btnSoSubmit" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>

                                <%--Design for Invoice Upload--%>
                                <div class="tab-pane" id="InvoiceData">


                                    <div role="form" class="forms-title">
                                        <asp:UpdatePanel ID="upInvoiceUpload" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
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
                                                        <asp:Button ID="btnInvoiceSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnInvoiceSubmit_Click1" />
                                                        <asp:Button ID="btnInvoiceClear" runat="server" Text="Clear" CssClass="btn btn-primary" OnClick="btnInvoiceClear_Click" />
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

                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnInvoiceSubmit" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>


                                </div>



                                <%--Design for AccountStatement--%>

                                <div class="tab-pane" id="AccountStatementData">
                                    <asp:UpdatePanel runat="server" ID="upASUpload" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div role="form" class="forms-title">
                                                <div class="row">

                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>User Name</label>
                                                            <div>
                                                                <asp:Label ID="Label2" runat="server" />
                                                                <asp:TextBox ID="txtNameOfAccount" runat="server" CssClass="form-control" Enabled="false"> </asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Status</label>
                                                            <asp:DropDownList ID="ddlAS" runat="server" CssClass="form-control">
                                                                <asp:ListItem Value="1">Select</asp:ListItem>
                                                                <asp:ListItem Value="2">CLOSE</asp:ListItem>
                                                                <asp:ListItem Value="3">OPEN</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>


                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Upload Excel</label>
                                                            <asp:FileUpload ID="FileUploadAccountStatement" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12 text-right">
                                                        <asp:Button ID="btnASSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnASSubmit_Click" />
                                                        <asp:Button ID="btnASClear" runat="server" Text="Clear" CssClass="btn btn-primary" OnClick="btnASClear_Click" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-md-12 text-right">
                                                        <div class="table table-responsive">
                                                            <asp:GridView ID="gvAS" runat="server" CssClass="table table-striped table-bordered">
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </div>

                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="btnASSubmit" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
            <!-- Bulk upload forms end -->
        </div>


             <asp:Panel ID="pnlParts" runat="server" CssClass="modalPopup" align="center" Style="display: block">
                                            <div style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                                                <table style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                                                    <tr>
                                                        <td>
                                                            <div class="modal-body">
                                                                <h3>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelSuccess">
                                                                        <%--   <a href="#" class="close" data-dismiss="alert">&times;</a>--%>
                                                                        <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                                    </asp:Panel>
                                                                    <asp:Panel runat="server" Visible="false" ID="panelFailiure">
                                                                        <%--  <a href="#" class="close" data-dismiss="alert">&times;</a>--%>
                                                                        <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                                                    </asp:Panel>

                                                                </h3>
                                                                <div class="modal-footer">
                                                                    <asp:Button runat="server" class="btn btn-primary" Text="OK" ID="btnok" data-dismiss="modal" OnClick="btnok_Click" />
                                                                </div>
                                                            </div>

                                                        </td>
                                                    </tr>

                                                </table>
                                            </div>
                                        </asp:Panel>

          <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />

                                        <!-- ModalPopupExtender -->
                                        <cc1:ModalPopupExtender ID="Mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                                            BackgroundCssClass="modalBackground">
                                        </cc1:ModalPopupExtender>
        <!--body wrapper end-->
    </section>
    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { getsavetab(); });
        function getsavetab() {
            $("#tab1").removeClass("active");
            var tabitem = localStorage.getItem("tab");
            $("#PODownload").removeClass("active");
            $("#InvoiceData").removeClass("active");
            $("#SoData").removeClass("active");
            $("#AccountStatementData").removeClass("active");
            if (tabitem == "tab1") {
                $("#PODownload").addClass("active");
            }
            else if (tabitem == "tab2") {
                $("#InvoiceData").addClass("active");
            }
            else if (tabitem == "tab3") {
                $("#SoData").addClass("active");
            }
            else if (tabitem == "tab4") {
                $("#AccountStatementData").addClass("active");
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


        $(document).ready(function () {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        });
    </script>
</asp:Content>


