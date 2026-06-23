<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="StockDispositionForm_BackOffice.aspx.cs" Inherits="CEMS.WebView.StockDispositionForm_BackOffice" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <section class="content">
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">

            <%--<div class="row">--%>
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Stock Disposition Request Approval
                    </header>

                    
                        <div class="col-md-12 text-right">
                            <asp:Button runat="server" ID="btnBack" ValidationGroup="vgSubmit" Text="Back" CssClass="btn btn-primary" OnClick="btnBack_Click" />
                        </div>
                    

                    <div class="panel-body">

                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">WareHouse Name</label>
                                    <%--  <asp:DropDownList ID="ddlWHName" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>--%>
                                    <asp:TextBox ID="txtWHName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Item No</label>
                                    <asp:TextBox ID="txtItemNo" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">Description</label>
                                    <asp:TextBox ID="txtdesc" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">Qty to Dispose</label>
                                    <asp:TextBox ID="txtQtyDespose" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">UOM</label>
                                    <%--  <asp:DropDownList ID="ddlUOM1" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                    <asp:TextBox ID="txtUOM1" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                <%--    <label class="control-label">UOM</label>--%>
                                    <label class="control-label">Reason Code</label>
                                    <asp:DropDownList ID="ddlReason" runat="server" Class="form-control" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">Request Date</label>
                                    <asp:TextBox ID="txtRequestDate" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label class="control-label">Status</label>
                                    <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvStatus" onkeydown="return (event.keyCode!=13);" ErrorMessage="*" runat="server" ForeColor="Red" ControlToValidate="ddlstatus"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                             
                                    <label class="control-label">Comment</label>
                                    <asp:TextBox ID="txtApprove" onkeydown="return (event.keyCode!=13);" runat="server" Class="form-control" TextMode="MultiLine"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-12 text-right">
                                <asp:Button runat="server" ID="btnUpdate" ValidationGroup="vgSubmit" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <%--</div>--%>
            </div>
        </div>

        <div class="row  hidden">
            <div class="col-md-12">
                <div class="form-group">
                    <asp:Button runat="server" CssClass="btn btn-primary pull-right" ID="btnSearch" Text="Search" />
                </div>
            </div>
        </div>


    </section>
    <script>

        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
        });
    </script>
</asp:Content>
