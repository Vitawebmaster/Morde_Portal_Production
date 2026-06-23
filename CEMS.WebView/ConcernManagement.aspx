<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ConcernManagement.aspx.cs" Inherits="CEMS.WebView.ConcernManagement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <%--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>--%> 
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
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>

    <asp:HiddenField ID="hdnFileUp1" runat="server" />
    <asp:HiddenField ID="hdnFileUp2" runat="server" />
    <asp:HiddenField ID="hdnfield3" runat="server" />
    <asp:HiddenField ID="hdnfield4" runat="server" />
    <asp:HiddenField runat="server" ID="hfcustomerID" />
    <asp:HiddenField ID="hfId" runat="server" />
    <asp:HiddenField ID="hfComplaintId" runat="server" />
    <asp:HiddenField ID="hfQueryStringId" runat="server" />


    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">


                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <asp:Button ID="btnBACK" Text="Home" OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />
                            <a href="javascript:;" class="fa fa-chevron-down"></a>
                            <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                        </span>
                        <br />
                    </header>

                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div class="panel-body">
                                <div id="CreDate" class="col-lg-16">
                                    <h5 class="pull-right">
                                        <strong>Creation Date:
                                                <asp:Label ID="txtCreationDate" runat="server" OnLoad="txtCreationDate_Load1"> </asp:Label>
                                        </strong>
                                    </h5>


                                </div>

                                <div class="col-lg-12">

                                    <div class="col-lg-6 pull-left">
                                        <div class="row">
                                            <div class="col-md-8">
                                                <label>Distributor Name: </label>
                                                <asp:Label ID="lblDistributorName" runat="server"></asp:Label>
                                                <asp:DropDownList ID="ddlDistributorName" AutoPostBack="true" OnSelectedIndexChanged="ddlDistributorName_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvDistributorName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" InitialValue="0" ControlToValidate="ddlDistributorName"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-8">
                                                <label>Address:</label>
                                                <br />
                                                <asp:Label ID="lbldis" CssClass="form-control" Height="60px" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>



                                    <div class="col-lg-6 pull-Right">
                                        <div class="row">

                                            <div class="col-md-8">
                                                <label>Customer Name: </label>
                                                <asp:Label ID="lblCustomerName" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtCustomerName" Enabled="false" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtCustomerName_TextChanged"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100"
                                                    EnableCaching="false"
                                                    CompletionSetCount="10"
                                                    TargetControlID="txtCustomerName"
                                                    UseContextKey="true"
                                                    OnClientItemSelected="ClientItemSelected"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:RequiredFieldValidator ID="rfvCustomerName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtCustomerName"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-8">
                                                <label>Address: </label>
                                                <br />
                                                <asp:Label ID="lblAdress" CssClass="form-control" Height="60px" runat="server"></asp:Label>

                                            </div>

                                        </div>
                                    </div>
                                </div>


                                <div class="col-lg-12">
                                    <div class="col-lg-6 pull-left">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <label>CR Name: </label>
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

                                <div class="col-lg-12">
                                    <div class="col-lg-12">
                                        <div class="row">
                                            <div class="col-md-6">

                                                <label>Description Of Complaint: </label>
                                                <asp:Label ID="lblDescriptionOfComplaint" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtDescriptionOfComplaint" runat="server" CssClass="form-control" TextMode="MultiLine" Height="150px " Width="600px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvDescriptionOfComplaint" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtDescriptionOfComplaint"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <div class="panel-body">
                        <div class="col-lg-12">
                            <div class="col-lg-12">
                                <div class="row">
                                    <div class="col-md-6">                                      
                                            <label>Attachment: </label>
                                            <br />                                                                               
                                            <asp:Label ID="lblAttachment" runat="server" Font-Bold="true">Upload Image</asp:Label><br />
                                            <%--<asp:Label ID="lblimage" runat="server" Font-Bold="true">Upload Image</asp:Label>--%>
                                            <asp:FileUpload ID="FileUpload1" Visible="false" runat="server" AllowMultiple="false" />
                                           <%--<input id="PreviewImg" type="button" value="Show Image"  />--%>
                                            <div id="Img" style="display:none" >
                                                <input id="btnImageShow" type="button" value="Show Image"  />
                                            </div>
                                            <div id="ImageDiv"><img src="" /></div>
                                            <br />
                                        
                                            <%--<asp:Label ID="lblVideoName" runat="server" Font-Bold="true">Upload Video</asp:Label><br />
                                            <asp:FileUpload ID="FileUpload2" Visible="false" runat="server" AllowMultiple="false" />
                                            <div id="Vid" style="display:none" >
                                                <input id="btnVideoShow" type="button" value="Show Video"  />
                                                </div>
                                            <div id="VideoDiv"></div>   --%>                                         
                                        
                                        <br />
                                        <br />
                                        <asp:Label runat="server" ID="StatusLabel1" Visible="false" Font-Bold="true" Text="Upload status: " />
                                        <asp:Label runat="server" ID="StatusLabel2" Visible="false" Font-Bold="true" Text="Upload status: " />
                                    </div>

                                    <%--<div id="divDisImage">
                                        <asp:Image ImageUrl="" Visible="false" width="320" height="240" ID="imgshow" runat="server" />

                                        <video width="320" height="240" Visible="false" controls="controls">
                                            <source id="vidshow" src="" type="video/mp4" />
                                        </video>
                                    </div>--%>
                                </div>
                            </div>
                        </div>
                    </div>




                    <header class="panel-heading">
                        Product Details
                    </header>

                    <div class="panel-body">
                        <div class="col-lg-12">
                            <div class="col-lg-12">
                                <div class="row">


                                    <div class="col-md-6">
                                        <label>Product Name: </label>
                                        <asp:Label ID="lblProductName" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtproductName" runat="server" CssClass="form-control" OnTextChanged="txtproductName_TextChanged"></asp:TextBox>
                                        <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server"
                                            ServiceMethod="GetProduct" MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtproductName" CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem" UseContextKey="true" CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>
                                        <asp:RequiredFieldValidator ID="rfvProductName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtproductName"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <label>Lot No: </label>
                                        <asp:Label ID="lblLotNo" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtLotNo" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Shift: </label>
                                        <asp:Label ID="lblShift" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtShift" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Production Date: </label>
                                        <asp:Label ID="lblProductionDate" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtProductionDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Best Before Date: </label>
                                        <asp:Label ID="lblBestBeforeDate" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtBBDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <label>Invoice Number: </label>
                                        <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Invoice Date: </label>
                                        <asp:Label ID="lblInvoiceDate" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInvoiceDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Date of Material Receipt at: </label>
                                        <asp:Label ID="lblDateofMaterialReceiptat" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtReceiptDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Total Product Quantity: </label>
                                        <asp:Label ID="lblTotalProductQuantity" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtTotProdQty" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-3">
                                        <label>Affected Product Quantity: </label>
                                        <asp:Label ID="lblAffectedProductQuantity" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtAffProdQty" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Product Storage Area Temp: </label>
                                        <asp:Label ID="lblProductStorageAreaTemp" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtStAreaTemp" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Storage Area relative Humidity: </label>
                                        <asp:Label ID="lblStorageArearelativeHumidity" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtRelHumdity" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-3">
                                        <label>Storage Area Hygiene Condition: </label>
                                        <asp:Label ID="lblStorageAreaHygieneCondition" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtHygiene" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="panel" id="divHistory" runat="server" visible="false">
                        <header class="panel-heading">
                            Concern Update
                        </header>
                        <div class="panel-body">
                            <div class="col-md-6">
                                <label>History: </label>
                                <asp:Label ID="lblHistory" runat="server"></asp:Label>
                                <asp:TextBox ID="txtHistory" runat="server" CssClass="form-control" ReadOnly="true" TextMode="MultiLine" Height="150px " Width="500px"></asp:TextBox>

                            </div>
                        </div>
                    </div>

                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div class="panel" id="divCommnet" runat="server" visible="false">
                                <header class="panel-heading">
                                    Comment
                                </header>
                                <div class="panel-body">
                                    <div class="col-md-4">
                                        <label>Comment: </label>
                                        <asp:Label ID="lblComment" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtComment" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>

                                    </div>
                                    <div class="col-md-3">
                                        <label id="lblStatus1" runat="server">Status: </label>
                                        <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                        <asp:DropDownList ID="ddlStatus" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" runat="server" CssClass="form-control">
                                            <%-- <asp:ListItem Value="1">Select</asp:ListItem>
                            <asp:ListItem Value="1">Open</asp:ListItem>
                            <asp:ListItem Value="1">Inprocess</asp:ListItem>
                            <asp:ListItem Value="1">Completed</asp:ListItem>
                            <asp:ListItem Value="1">Resolved</asp:ListItem>
                            <asp:ListItem>Closed</asp:ListItem>--%>
                                        </asp:DropDownList>

                                    </div>
                                    <div class="col-md-3">
                                        <label id="lblAssgninedTo1" runat="server">Assgined To: </label>
                                        <asp:Label ID="lblAssginedTo" runat="server"></asp:Label>
                                        <asp:DropDownList ID="ddlAssginedTo" AutoPostBack="true" runat="server" CssClass="form-control">
                                        </asp:DropDownList>

                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div class="panel-body" id="divRootCauseOfComplaint" runat="server" visible="false">
                                <header class="panel-heading">
                                    Root Cause Of Complaint
                                </header>
                                <div class="col-md-6">
                                    <label>Root Cause Of Complaint: </label>
                                    <asp:Label ID="lblRootCauseOfComplaint" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtRootCauseOfComplaint" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                </div>

                            </div>

                            <div class="panel-body" id="divCorrectiveAction" runat="server" visible="false">
                                <header class="panel-heading">
                                    Corrective Action
                                </header>
                                <div class="col-md-6">
                                    <label>Corrective Action: </label>
                                    <asp:Label ID="lblCorrectiveAction" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtCorrectiveAction" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                </div>
                            </div>

                            <div class="panel-body" id="divPreventiveAction" runat="server" visible="false">

                                <header class="panel-heading">
                                    Preventive Action
                                </header>
                                <div class="col-md-6">
                                    <label>Preventive Action </label>
                                    <asp:Label ID="lblPreventiveAction" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtPreventiveAction" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>


                                </div>


                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <div class="col-sm-10 pull-right text-right">
                        <asp:Button Text="Submit" CssClass="btn btn-primary" ValidationGroup="Mutiview1" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" />
                        <asp:Button Text="Clear" CssClass="btn btn-primary" ID="btnClear" runat="server" OnClick="btnClear_Click" />
                    </div>


                </div>
            </div>
        </div>
    </div>



    <%--<div class="row">--%>

    <%--</div>--%>
    <script type="text/javascript">
        
        $(document).ready(function () {
            //alert("1");
           // $("#img1").attr("src", "D:/Ketan Projects/CEMS_NewUI/CEMS.WebView/ConcernImages/Koala.jpg");
            
            if ($("[id$=hfQueryStringId]").val() != "") {
                //alert("2");
                $("#CreDate").css("display", "none");
                $("#Img").css("display", "block");
               // $("#Vid").css("display", "block");
            }
            //if ($("[id$=hfId]").val() != "") {
            //    alert("3");
            //    $("#CreDate").css("display", "none");
            //    $("#Img").css("display", "block");
            //    $("#Vid").css("display", "block");
            //}
            
        });

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtProductionDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtBBDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtInvoiceDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtReceiptDate").datepick({ dateFormat: 'dd M yyyy' });
        };

        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

        

        $("#btnImageShow").click(function () {
            if ($("#btnImageShow").val() == "Show Image") {
               // alert("11111111");
                $("#btnImageShow").attr('value', 'Hide Image');                
                //var v = "ConcernImages/Koala.jpg";
                //$("#ImageDiv").html();
                debugger;
                $.ajax({                  
                    type: 'POST',
                    dataType: 'json',
                    contentType: 'application/json',
                    url: 'ConcernManagement.aspx/BindImage',
                    data: JSON.stringify({ "ComplaintID": $("[id$=hfQueryStringId]").val() }),                    
                    success: function (response) {
                        if (response.d != "") {
                            
                            //var b = "Desert.jpg";
                            var a = $('<img src="ConcernImages/' + response.d + '" width="320" height="240"/>');
                            $("#ImageDiv").append(a);
                            
                            //$("[id$=ImageDiv]").html(response.d);

                        }
                        else {
                            //$("[id$=ImageDiv]").html("No Data Found");
                            //alert("2");
                            //var a = "<img src=\"Desert.jpg\" width=\"320\" height=\"240\"/>";
                            //$("[id$=ImageDiv]").append(a);
                            $("#ImageDiv").append('<h7>No Data Found</h7>');
                        }
                    },

                    error: function () {
                       // alert("$json");
                    }
                });

            }
            else {
                //alert("222222222");
                $("#btnImageShow").attr('value', 'Show Image');
                $("#ImageDiv").html("");
            }
        });
            

            //$("#btnVideoShow").click(function () {
            //    if ($("#btnVideoShow").val() == "Show Video") {
            //        //alert("11111111");
            //        $("#btnVideoShow").attr('value', 'Hide Video');

            //        $.ajax({
            //            type: 'POST',
            //            dataType: 'json',
            //            contentType: 'application/json',
            //            url: 'ConcernManagement.aspx/BindVideo',
            //            data: JSON.stringify({ "ComplaintID": $("[id$=hfQueryStringId]").val() }),

            //            success: function (response) {
            //                if (response.d != "") {
            //                    //alert("Videoooooooooooo");                                
            //                    var a = $('<video width="320" height="240" controls="controls"> <source id="vidshow" src="ConcernVideos/'+response.d+'" type="video/mp4" /> </video>');
            //                    $("#VideoDiv").append(a);  
            //                }
            //                else {                                
            //                    $("#VideoDiv").append('<h7>No Data Found</h7>');
            //                }
            //            },

            //            error: function () {
                            
            //            }
            //        });                   
                   
            //    }
            //    else {
            //        //alert("222222222");
            //        $("#btnVideoShow").attr('value', 'Show Video');
            //        $("#VideoDiv").html("");
            //    }
            //});



            //$.ajax({
            //    type: 'POST',
            //    dataType: 'json',
            //    contentType: 'application/json',
            //    url: 'RSForecastReport.aspx/BindState',
            //    data: JSON.stringify({ "regionID": $("[id$=hfRegionID]").val() }),
            //    success: function (response) {
            //        if (response.d != "") {
            //            $("[id$=ulState]").html(response.d);
            //            ClickLifilter();
            //        }
            //        else {
            //            $("[id$=ulState]").html("<li class='NoLI'>No Data Found</li>");
            //        }
            //    },

            //    error: function () {
            //    }
        //});
            $("#PreviewImg").click(function () {
                alert("dadsadsadsad");
                if ($("#PreviewImg").val() == "Show Image") {
                    $("#PreviewImg").attr('value', 'Hide Image');
                    $("#ImageDiv img").attr("src", "ConcernImages/Koala.jpg");
                }
                else {
                    $("#PreviewImg").attr('value', 'Show Image');
                    $("#ImageDiv").html("");
                }
                    
                //$("#ImageDiv").html("");
                //var regex = /^([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.gif|.png|.bmp)$/;
                //if (regex.test($(this).val().toLowerCase())) {
                //    if ($.browser.msie && parseFloat(jQuery.browser.version) <= 9.0) {
                //        $("#ImageDiv").show();
                //        $("#ImageDiv")[0].filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = $(this).val();
                //    }
                //    else {
                //        if (typeof (FileReader) != "undefined") {
                //            $("#ImageDiv").show();
                //            $("#ImageDiv").append("<img />");
                //            var reader = new FileReader();
                //            reader.onload = function (e) {
                //$("#ImageDiv img").attr("src", "ConcernImages/Koala.jpg");
                //            }
                //            reader.readAsDataURL($(this)[0].files[0]);
                //        } else {
                //            alert("This browser does not support FileReader.");
                //        }
                //    }
                //} else {
                //    alert("Please upload a valid image file.");
                //}
            });
    </script>
    
</asp:Content>
