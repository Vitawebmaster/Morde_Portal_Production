<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ShipToMaster.aspx.cs" Inherits="CEMS.WebView.ShipToMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/tempStyleSheet.css" rel="stylesheet">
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

        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .listItem {
            color: #191919;
        }

        .itemHighlighted {
            background-color: #ADD6FF;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 550px;
            height: 250px;
        }

        .completionList {
            border: solid 1px Gray;
            margin: 0px;
            padding: 3px;
            height: 200px;
            overflow: auto;
            background-color: #FFFFFF;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll !important;">

        <asp:HiddenField ID="hfModeofTransportID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Ship To Master
                            <span class="title-tools pull-right">
                                <%--<asp:Button runat="server" ID="btnDelete" ValidationGroup="vgSubmit" Text="Delete" CssClass="btn btn-primary" OnClick="btnDelete_Click" />--%>
                                <asp:Button runat="server" ID="btnBack" Text="Customer Master" CssClass="btn btn-primary" OnClick="btnBack_Click" />

                            </span>
                        </header>

                        <%--<div class="panel-body collapse" id="collapseExample">--%>
                        <div role="form" class="forms-title">
                            <div class="panel-body">
                                <asp:UpdatePanel ID="upShipTo" runat="server">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtShiptoID" runat="server" Visible="false" Text="0"></asp:TextBox>
                                                    <label>Customer Name</label><br />
                                                    <b>
                                                        <asp:Label ID="lblCustomerName" runat="server" Visible="false" Font-Size="1.6em"></asp:Label></b>
                                                    <asp:TextBox ID="txtCustomerName" Visible="false" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" placeholder="Customer Name"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="CustomerNameautofill" runat="server" ServiceMethod="GetCustomerName"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtCustomerName"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        UseContextKey="true"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <asp:RequiredFieldValidator ID="rfvcustomername" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtCustomerName" SetFocusOnError="true" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>


                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Ship To Customer</label>
                                                    <asp:TextBox ID="txtShipttoName" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="Ship To Name"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Address1</label>
                                                    <asp:TextBox ID="txtAddress1" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="Address1"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Address2</label>
                                                    <asp:TextBox ID="txtAddress2" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="Address2"></asp:TextBox>
                                                </div>

                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Location</label>
                                                    <asp:TextBox ID="txtLocation" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="Location"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="rfvtxtLocation" runat="server" ControlToValidate="txtLocation"
                                                        ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Please Enter character Only" ValidationGroup="vgSubmit" Display="Dynamic" SetFocusOnError="true" />
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" onkeydown="return (event.keyCode!=13);" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" runat="server" class="form-control" placeholder="State"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>District</label>
                                                    <asp:DropDownList ID="ddlDstrict" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="District"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Mobil No</label>
                                                    <asp:TextBox ID="txtMobilNo" onkeydown="return (event.keyCode!=13);" MaxLength="10" onkeypress="return onlyNumbers(this);" runat="server" class="form-control" placeholder="Mobil No"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlParts" runat="server"
                                            CssClass="modalPopup" align="center" Style="display: block">
                                            <div
                                                style="margin-left: auto; margin-right: 10px; margin-bottom: 10px; text-align: left">
                                                <table
                                                    style="border: thin 1px black; width: 100%; height: 100%; margin: 0 auto;">

                                                    <tr>

                                                        <td>

                                                            <div class="modal-body">

                                                                <h3>

                                                                    <p>Ship To Record Successfully done</p>

                                                                </h3>

                                                            </div>

                                                            <div class="modal-footer">

                                                                <asp:Button runat="server" class="btn btn-primary"
                                                                    Text="OK" ID="btnok" data-dismiss="modal"
                                                                    OnClick="btnok_Click" />

                                                            </div>

                                                        </td>

                                                    </tr>

                                                </table>
                                            </div>
                                        </asp:Panel>
                                        <asp:Button ID="btnShow" runat="server" Text="Show Modal Popup" CssClass="hideGridColumn" />

                                        <!-- ModalPopupExtender -->
                                        <cc1:ModalPopupExtender ID="mp1" runat="server" PopupControlID="pnlParts" TargetControlID="btnShow"
                                            BackgroundCssClass="modalBackground">
                                        </cc1:ModalPopupExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="row">

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Phone No</label>
                                            <asp:TextBox ID="txtPhoneNo" onkeypress="return onlyNumbers(this);" MaxLength="8" onkeydown="return (event.keyCode!=13);" runat="server" class="form-control" placeholder="Phone No"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <div class="col-md-3">
                                    </div>
                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                </div>
                            </div>

                        </div>
                        <%--</div>--%>
                    </div>
                </div>
            </div>
        </div>



        <%-- </div>--%>
        <%--</div>--%>
        <%--</div>--%>
    </section>

    <script type="text/javascript">


        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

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


        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvShiptTo").dataTable();
            //$("#example1").dataTable();
            $('#gvShiptTo').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            $(document).mousedown(function () {
                return false;
            });
        }
        else {
            //Disable the OnMouseUp event handler.
            $(document).mouseup(function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            });
        }

    </script>
</asp:Content>
