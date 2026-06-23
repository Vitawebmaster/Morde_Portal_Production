<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SummaryReport2.aspx.cs" Inherits="CEMS.WebView.SummaryReport2" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/Dashboard.css" rel="stylesheet" />
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .stepwizard-step p {
            margin-top: 10px;
        }

        .stepwizard-row {
            display: table-row;
        }

        .stepwizard {
            display: table;
            width: 100%;
            position: relative;
        }

        .stepwizard-step button[disabled] {
            opacity: 1 !important;
            filter: alpha(opacity=100) !important;
        }

        .stepwizard-row:before {
            top: 14px;
            bottom: 0;
            position: absolute;
            content: " ";
            width: 100%;
            height: 1px;
            background-color: #ccc;
            z-order: 0;
        }

        .stepwizard-step {
            display: table-cell;
            text-align: center;
            position: relative;
        }

        .btn-circle {
            width: 30px;
            height: 30px;
            text-align: center;
            padding: 6px 0;
            font-size: 12px;
            line-height: 1.428571429;
            border-radius: 15px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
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

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <asp:HiddenField runat="server" ID="hfStateID" />
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <%--        <asp:MultiView runat="server" ID="MulitView1" ActiveViewIndex="0">
                                <asp:View runat="server" ID="ViewStep1">
                                    <div class="row setup-content" id="step-1">--%>

                            <div class="panel">
                                <%--     <header class="panel-heading">
                                           <span class="tools pull-right">
                                          <a class="fa fa-chevron-down" href="javascript:;"></a>
                                               </span>
                                     <br />
                                    </header>--%>

                                <div class="panel-body">




                                    <div role="form" class="forms-title">

                                        <div class="row">
                                            <div class="col-lg-9">
                                                <div class="col-lg-12">
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>Document Type(*)</label>
                                                                <asp:DropDownList ID="ddlDocumnetType" class="form-control" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlDocumnetType_SelectedIndexChanged">
                                                                    <asp:ListItem Text="Select" Value="0" />
                                                                    <asp:ListItem Text="Primary Purchase Orders" Value="1" />
                                                                    <asp:ListItem Text="Secondary Sales Orders" Value="2" />
                                                                    <asp:ListItem Text="Secondary Billing List" Value="3" />
                                                                    <asp:ListItem Text="Primary Goods Receipts" Value="4" />
                                                                    <asp:ListItem Text="Primary Invoice" Value="5" />
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvDocumnetType" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="ddlDocumnetType" InitialValue="0" Text="Select the Document Type" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>From Date</label>
                                                                <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator111" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="txtFromDate" Text="**" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="col-lg-3">
                                                            <div class="form-group">
                                                                <label>To Date</label>
                                                                <asp:TextBox ID="txtToDate" class="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator211" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="txtToDate" Text="**" ForeColor="Red">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>



                                                    </div>
                                                    <div class="row">
                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Product Division</label>

                                                                <asp:DropDownList ID="ddlProductDivision" OnSelectedIndexChanged="ddlProductDivision_SelectedIndexChanged" AutoPostBack="true" class="form-control" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Product Description</label>

                                                                <asp:DropDownList ID="ddlProductDescription" class="form-control" runat="server"></asp:DropDownList>


                                                            </div>
                                                        </div>




                                                    </div>

                                                    <div class="row">

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Region</label>

                                                                <asp:DropDownList runat="server" ID="ddlRegion" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" AutoPostBack="true" Class="form-control" />

                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>State</label>

                                                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlstate_SelectedIndexChanged" AutoPostBack="true" ID="ddlstate" Class="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Location</label>

                                                                <asp:DropDownList runat="server" ID="ddlLocation" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged" AutoPostBack="true" Class="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                    </div>

                                                    <div class="row">

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Distributor Name</label>

                                                                <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlDealer_SelectedIndexChanged" AutoPostBack="true" ID="ddlDealer" Class="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Designation</label>

                                                                <asp:DropDownList runat="server" ID="ddlDesignation" CssClass="form-control" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" AutoPostBack="true">
                                                                </asp:DropDownList>

                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>Employee Name</label>

                                                                <asp:DropDownList runat="server" Enabled="false" OnSelectedIndexChanged="ddlAsm_SelectedIndexChanged" AutoPostBack="true" ID="ddlAsm" Class="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="col-lg-2">
                                                            <div class="form-group">
                                                                <label>User Name</label>

                                                                <asp:DropDownList runat="server" ID="ddlSSE" Class="form-control">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnclear" CssClass="btn btn-primary" OnClick="btnclear_Click" runat="server" Text="clear" />
                                            </div>
                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnsearch" CssClass="btn btn-primary" ValidationGroup="btnsumbmit" OnClick="btnsearch_Click" runat="server" Text="Search" />
                                            </div>


                                        </div>


                                    </div>
                                </div>

                            </div>
                            <%--        </div>
                                </asp:View>--%>

                            <%--      <asp:View runat="server" ID="View2">
                                    <div class="row setup-content" id="step-2">--%>

                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">

                                        <div class="panel-body">
                                            <header class="panel-heading">

                                                <div class="col-md-1 pull-left">
                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                        <ProgressTemplate>

                                                            <img src="Images/ajax-loader.gif" />

                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                </div>
                                                <asp:Button ID="btnBack" Text="back" CssClass="btn btn-primary pull-right" Visible="false" runat="server" OnClick="btnBack_Click" />
                                                <br />
                                            </header>
                                            <div class="adv-table">
                                                <div class="col-md-12 ">
                                                    <div>
                                                        <div class="panel-body">
                                                            <div class="row">
                                                                <div class="col-xs-12">
                                                                    <div class="row">
                                                                        <div class="form-group ">

                                                                            <div class="col-lg-12 ">
                                                                                <h2>
                                                                                    <asp:Label Style="text-align: center" Font-Size="Larger" BorderColor="white" BackColor="white" CssClass="form-control" Visible="true" ID="lbldoctype" runat="server" />


                                                                                </h2>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="form-group ">

                                                                            <div class="col-lg-12 pull-right">
                                                                                <h3>
                                                                                    <asp:Label Style="text-align: center" Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="true" ID="lblFromDate" Font-Bold="true" runat="server" />
                                                                                </h3>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <h4>
                                                                                    <label id="lblval" runat="server" visible="false">Total Value : </label>
                                                                                    <asp:Label runat="server" Font-Bold="true" Visible="false" ID="lbltotalValue" /></h4>


                                                                            </div>
                                                                        </div>

                                                                        <div class="col-md-4">
                                                                            <div class="form-group">
                                                                                <h4>
                                                                                    <label id="lblqty" runat="server" visible="false">Total Quantity : </label>
                                                                                    <asp:Label runat="server" Font-Bold="true" Visible="false" ID="lblQuantity" /></h4>


                                                                            </div>
                                                                        </div>


                                                                    </div>

                                                                    <%--             <div class="row">
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>
                                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" ID="Label1" class="form-control" runat="server"></asp:Label>
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>
                                                                                                <asp:Label Font-Size="Large" Text="Value" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblsubvalue" class="form-control" runat="server"></asp:Label>
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>
                                                                                                <asp:Label Font-Size="Large" Text="Quantity" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblsubquantity" class="form-control" runat="server"></asp:Label>
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                                <div class="row">
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>

                                                                                                <asp:Label Font-Size="Large" Text="Total" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lobltotal" class="form-control" runat="server"></asp:Label>
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>
                                                                                                <asp:Label Visible="true"  ID="lbltotalValue" Font-Bold="true" runat="server" />
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                    <div class="form-group">
                                                                                        <div class="col-lg-3">
                                                                                            <h4>
                                                                                                <asp:Label Visible="true"  ID="lblQuantity" Font-Bold="true" runat="server" />
                                                                                            </h4>

                                                                                        </div>
                                                                                    </div>
                                                                                </div>--%>
                                                                    <div class="row">
                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btnShowRegionDetails" Visible="false" Text="+" BackColor="LightBlue" CssClass="btn btn-circle pull-left" OnClick="btnShowRegionDetails_Click"></asp:Button>
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblregion" class="form-control" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>

                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btnShowDetails_Dealers" OnClick="btnShowDetails_Dealers_Click" BackColor="LightBlue" Text="+" Visible="false" CssClass="btn btn-circle pull-left" />
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblDealer" class="form-control" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>

                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btn_showDetails_State" OnClick="btn_showDetails_State_Click" BackColor="LightBlue" Text="+" Visible="false" CssClass="btn btn-circle pull-left" />
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblState" class="form-control" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btn_showDetails_Location" Visible="false" Text="+" BackColor="LightBlue" CssClass="btn btn-circle pull-left" OnClick="btn_showDetails_Location_Click" />
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lbllocation" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>

                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btndetails_division" BackColor="LightBlue" Text="+" Visible="false" CssClass="btn btn-circle pull-left" OnClick="btndetails_division_Click" />
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblProductDivision" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>

                                                                        <div class="col-lg-3">
                                                                            <div class="form-group">
                                                                                <asp:Button runat="server" ID="btnShowProductDescription" Visible="false" Text="+" BackColor="LightBlue" CssClass="btn btn-primary pull-left" OnClick="btnShowProductDescription_Click" />
                                                                                <asp:Label Font-Size="Large" BorderColor="white" BackColor="white" CssClass="form-control" Visible="false" ID="lblProductDescription" runat="server"></asp:Label>
                                                                            </div>
                                                                        </div>
                                                                    </div>


                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvsummarydetails"
                                                    AutoGenerateColumns="true" UseAccessibleHeader="true">
                                                </asp:GridView>
                                                <table>
                                                    
                                                </table>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>

                            <%--     </div>
                                </asp:View>


                            </asp:MultiView>--%>
                        </div>
                    </div>
                </div>



                </div>
            </section>

        </ContentTemplate>
    </asp:UpdatePanel>
    <script>
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };
    </script>

</asp:Content>


