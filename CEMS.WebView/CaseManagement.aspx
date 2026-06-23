<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CaseManagement.aspx.cs" Inherits="CEMS.WebView.CaseManagement" %>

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
    <section class="content">
        <asp:HiddenField runat="server" ID="hfDiscountID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfItemID" />
        <asp:HiddenField ID="hdnfield1" runat="server" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:HiddenField ID="hfQueryStringId" runat="server" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">


                        <%-- <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                            <ContentTemplate>--%>
                        <div class="panel-body">

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <div class="form-group">
                                                    <h5><strong>CreatedBy:
                                            <asp:Label ID="txtCreatedBy" runat="server"></asp:Label></strong></h5>
                                                </div>
                                            </div>
                                        </div>

                                        <asp:TextBox runat="server" ID="txtcaseid" Text="0" Visible="false" />
                                        <div id="CreDate" class="col-md-8">
                                            <h5 class="pull-right">
                                                <strong>Date:
                                                <asp:Label ID="txtDate" runat="server" OnLoad="txtDate_Load"></asp:Label></strong> </h5>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <div class="form-group">
                                                        <label>Distributor Name</label>
                                                        <asp:DropDownList ID="ddlDistributorName" runat="server" OnSelectedIndexChanged="ddlDistributorName_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>

                                                        <asp:RequiredFieldValidator ID="rfvDistributorName" ValidationGroup="vgSubmit" SetFocusOnError="true" runat="server" Text="*" InitialValue="0" ControlToValidate="ddlDistributorName"></asp:RequiredFieldValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <div class="form-group">
                                                        <label runat="server" visible="true">Address</label>

                                                        <asp:Label ID="lblDistributorAdress" class="form-control" runat="server"></asp:Label>

                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>

                                <div class="col-md-6">
                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <div class="form-group">
                                                        <label>Customer Name</label>
                                                        <asp:TextBox ID="txtCustomerName" Enabled="false" runat="server" class="form-control" placeholder="Customer Name" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                        <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtCustomerName"
                                                            UseContextKey="true"
                                                            OnClientItemSelected="ClientItemSelected"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                        <asp:RequiredFieldValidator ID="rfvCustomerName" ValidationGroup="vgSubmit" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtCustomerName"></asp:RequiredFieldValidator>

                                                    </div>
                                                </div>
                                                <div class="form-group">
                                                    <div class="col-md-8">
                                                        <label runat="server" visible="true">Address</label>

                                                        <asp:Label ID="lblCustomerAddress" CssClass="form-control" runat="server"></asp:Label>

                                                    </div>
                                                </div>


                                            </div>
                                            <%--        </div>--%>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel3">
                                <ContentTemplate>
                                    <div class="col-lg-12">
                                        <div class="col-lg-6 pull-left">
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <label>Sales Person</label>
                                                    <asp:Label ID="lblCRName" runat="server"></asp:Label>
                                                    <asp:DropDownList ID="ddlCRName" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <%-- <asp:RequiredFieldValidator ID="rfvCRName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlCRName"></asp:RequiredFieldValidator>--%>
                                                </div>

                                                <div class="col-md-4">
                                                    <label>Contact Number: </label>
                                                    <asp:Label ID="lblContactNo" runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtContactNo" runat="server" Enabled="false" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <label>Email: </label>
                                                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                                    <asp:TextBox ID="txtEmail" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-lg-6 pull-right">
                                            <div class="row">
                                                <div class="col-md-4">
                                                    <label>Contact Name</label>

                                                    <asp:DropDownList ID="ddlContactName" OnSelectedIndexChanged="ddlContactName_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <%-- <asp:RequiredFieldValidator ID="rfvCRName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlCRName"></asp:RequiredFieldValidator>--%>
                                                </div>

                                                <div class="col-md-4">
                                                    <label>Contact Number </label>

                                                    <asp:TextBox ID="txtContactMobNumber" runat="server" Enabled="false" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-8">
                                                    <label>Email: </label>

                                                    <asp:TextBox ID="txtContactEmail" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Case Type</label>
                                                <asp:DropDownList runat="server" ID="ddlCaseType" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" SetFocusOnError="true" runat="server" Text="*" InitialValue="0" ControlToValidate="ddlCaseType"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Details</label>
                                                <asp:TextBox runat="server" ID="txtDetails" MaxLength="100" Height="250" TextMode="MultiLine" class="form-control" placeholder="Details "></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblUploadImage" runat="server" Text="Attachement" Font-Bold="true"></asp:Label>
                                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server"></asp:UpdateProgress> <%-- <asp:RequiredFieldValidator ID="rfvFileUpload1" runat="server" ControlToValidate="FileUpload1" Text="*" ValidationGroup="Mutiview1">  </asp:RequiredFieldValidator>--%>
                                                <div id="Img" style="display: none">
                                                    <input id="btnImageShow" type="button" value="Show Image" />
                                                </div>
                                                <div id="ImageDiv">
                                                    <img src="" /></div>
                                                <br />
                                                <br />
                                                <asp:Button ID="btnCaseManagementUpload" runat="server" Visible="false" Text="Upload" CssClass="btn btn-primary" OnClick="btnCaseManagementUpload_Click" />

                                                <br />
                                                <br />
                                                <asp:Label runat="server" ID="StatusLabel" Visible="false" Font-Bold="true" Text="Upload status: " />

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <asp:UpdatePanel ID="ddlStatus1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label id="lblstatus" runat="server" visible="false">Status</label>
                                                        <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlStatus" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" Visible="false" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lblassignto" runat="server" visible="false">Assign To</label>
                                                <asp:DropDownList runat="server" ID="ddlAssignTo" Visible="false" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label id="lblhistory" runat="server">History</label>
                                                <asp:TextBox runat="server" ID="txtHistory" Enabled="false" MaxLength="100" Height="250" TextMode="MultiLine" class="form-control" placeholder="History "></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label id="lblcomment" runat="server" visible="false">Comment</label>
                                                <asp:TextBox runat="server" ID="txtComment" Visible="false" MaxLength="100" Height="250" TextMode="MultiLine" class="form-control" placeholder="Comment "></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-lg-12">
                                    <asp:UpdatePanel ID="upAt" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label id="lblactiontaken" runat="server" visible="false">Action Taken</label>
                                                        <asp:TextBox runat="server" ID="txtActionTaken" Visible="false" MaxLength="100" Height="250" TextMode="MultiLine" class="form-control" placeholder="ActionTaken "></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>


                                    <%--             </ContentTemplate>
                        </asp:UpdatePanel>--%>
                                    <div class="row">
                                        <div class="col-sm-10 pull-right text-right">
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary " OnClick="btnSubmit_Click" />
                                            <asp:Button Text="Back" CssClass="btn btn-primary" ID="btnClear" OnClick="btnClear_Click" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </section>
                </div>

            </div>



        </div>



    </section>



    <%--</div>
      
    </section>--%>

    <script type="text/javascript">
        $(document).ready(function () {
            if ($("[id$=hfQueryStringId]").val() != "") {

                $("#CreDate").css("display", "none");
                $("#Img").css("display", "block");
            }
        });


        $("#btnImageShow").click(function () {
            if ($("#btnImageShow").val() == "Show Image") {
                $("#btnImageShow").attr('value', 'Hide Image');
                debugger;
                $.ajax({
                    type: 'POST',
                    dataType: 'json',
                    contentType: 'application/json',
                    url: 'CaseManagement.aspx/BindCaseImage',
                    data: JSON.stringify({ "ID": $("[id$=hfQueryStringId]").val() }),
                    success: function (response) {
                        if (response.d != "") {
                            var a = $('<img src="CaseImage/' + response.d + '" width="320" height="240"/>');
                            $("#ImageDiv").append(a);
                        }
                        else {
                            $("#ImageDiv").append('<h7>No Data Found</h7>');
                        }
                    },
                    error: function () {
                    }
                });

            }
            else {
                $("#btnImageShow").attr('value', 'Show Image');
                $("#ImageDiv").html("");
            }
        });


        $("#PreviewImg").click(function () {
            alert("dadsadsadsad");
            if ($("#PreviewImg").val() == "Show Image") {
                $("#PreviewImg").attr('value', 'Hide Image');
                $("#ImageDiv img").attr("src", "CaseImage/Koala.jpg");
            }
            else {
                $("#PreviewImg").attr('value', 'Show Image');
                $("#ImageDiv").html("");
            }
        });



        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>
