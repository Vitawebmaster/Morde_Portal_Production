<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="CSTMaster.aspx.cs" Inherits="CEMS.WebView.CSTMaster" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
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


    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="wrapper">
            <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            CST
                              <span class="title-tools pull-right">
                                  <asp:Button ID="btnBACK" Text=" Back " OnClick="btnBACK_Click" CssClass="btn btn-primary" runat="server" />
                              </span>

                        </header>
                        <div class="panel-body ">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>State</label>
                                            <asp:DropDownList runat="server" ID="ddlState" class="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvState" ValidationGroup="vgSubmit" InitialValue="Select" runat="server" ControlToValidate="ddlState" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>CST(%)</label>
                                            <asp:TextBox ID="txtCST" onkeypress="return ValDigit(this);" runat="server" class="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvCST" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCST" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>CST(%) With CForm</label>
                                            <asp:TextBox ID="txtCSTWithCForm" onkeypress="return ValDigit(this);" runat="server" class="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCSTWithCForm" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Start Date</label>
                                            <asp:TextBox runat="server" ID="txtStartDate" class="form-control" placeholder="StartDate"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>End Date</label>
                                            <asp:TextBox runat="server" ID="txtEndDate" class="form-control" placeholder="EndDate"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-primary pull-right" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </div>
    </section>

    <script type="text/javascript">


        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        }

        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }

    </script>
</asp:Content>
