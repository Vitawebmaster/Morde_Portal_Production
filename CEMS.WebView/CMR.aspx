<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CMR.aspx.cs" Inherits="CEMS.WebView.CMR" %>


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

    <asp:ScriptManager ID="sccript" runat="server" EnablePageMethods="true"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscmsgbox id="uscMsgBox2" runat="server" class="panel-heading" />
            <span class="title-tools pull-right">
                <asp:Button runat="server" ID="btnNewVisit" OnClick="btnNewVisit_Click" Text="Back" CssClass="btn btn-primary pull-right" />

            </span>
            <br />
        </header>
    </div>
    <asp:HiddenField runat="server" ID="hfcustomerID" />


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">


                                <div class="col-lg-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            New CMR 
                                           
                                        </header>
                                        <div class="panel-body">
                                            <div class="row">


                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Customer Name</label>
                                                        <asp:TextBox ID="txtCutomerName" PlaceHolder="Customer Name" CssClass="form-control" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" runat="server" />
                                                        <asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                            ID="CutomerName111" ControlToValidate="txtCutomerName" ValidationGroup="1" runat="server" />

                                                        <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtCutomerName"
                                                            UseContextKey="true"
                                                            OnClientItemSelected="ClientItemSelected"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                    </div>
                                                </div>

                                                <div class="col-md-1">
                                                    <br />

                                                    <a data-toggle="modal" href="#myCustomerModel">
                                                        <asp:Button runat="server" CssClass="btn btn-add" ID="btnSubmit" Font-Bold="true" Text="+" />
                                                    </a>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Visit Date</label>
                                                        <asp:TextBox ID="txtVisitDate" placeholder="Visit Date" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                            ID="VisitDate111" ControlToValidate="txtVisitDate" ValidationGroup="1" runat="server" />
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Status</label>
                                                        <asp:DropDownList ID="ddlStatus" CssClass="form-control" runat="server">
                                                            <asp:ListItem Text="Save" Value="0" />
                                                            <asp:ListItem Text="Save And Submit" Value="1" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-md-1 pull-right">
                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                        <ProgressTemplate>

                                                            <img src="Images/ajax-loader.gif" />

                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>
                                                </div>


                                            </div>

                                            <div class="row">

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Contact Name</label>
                                                        <asp:DropDownList ID="ddlContactName" OnSelectedIndexChanged="ddlContactName_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server" />
                                                        <asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                            ID="ContactName111" ControlToValidate="ddlContactName" InitialValue="0" ValidationGroup="1" runat="server" />
                                                    </div>
                                                </div>


                                                <div class="col-md-1">
                                                    <br />

                                                    <a data-toggle="modal" href="#myContactModel">
                                                        <asp:Button runat="server" CssClass="btn btn-add" ID="Button1" Visible="false" Font-Bold="true" Text="+" />
                                                    </a>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Meeting Location</label>
                                                        <asp:TextBox ID="txtMeeting" PlaceHolder="Meeting Location" CssClass="form-control" runat="server" />
                                                        <asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                            ID="Meeting111" ControlToValidate="txtMeeting" ValidationGroup="1" runat="server" />
                                                    </div>
                                                </div>


                                            </div>
                                        </div>
                                    </section>
                                </div>

                                <div class="col-lg-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            Customer Details 
                                        </header>
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Customer Type</label>
                                                        <asp:DropDownList ID="ddlCustomerType" CssClass="form-control" runat="server">
                                                            <asp:ListItem Text="Select" Value="0" />
                                                            <asp:ListItem Text="Existing" Value="1" />
                                                            <asp:ListItem Text="New" Value="2" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Contact Name</label>
                                                        <asp:TextBox ID="txtContactDetails" placeholder="Contact Name" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="row">

                                                <div class="col-md-6">
                                                    <div class="form-group">
                                                        <label>Address</label>
                                                        <asp:TextBox ID="txtAddress" Height="100px" placeholder="Address" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Email</label>
                                                        <asp:TextBox ID="txtEmail" placeholder="Email" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Mobile</label>
                                                        <asp:TextBox ID="txtMobile" placeholder="Mobile" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>


                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Active Since</label>
                                                        <asp:TextBox ID="txtActiveSince" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Last 6 Months</label>
                                                        <asp:DropDownList ID="ddlLast6Months" CssClass="form-control" runat="server">
                                                            <asp:ListItem Text="Select" Value="-1" />
                                                            <asp:ListItem Text="No" Value="0" />
                                                            <asp:ListItem Text="Yes" Value="1" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>


                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Segment 2</label>
                                                        <asp:TextBox ID="txtSegment2" placeholder="Segment 2" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Segment 1</label>
                                                        <asp:TextBox ID="txtSegment1" placeholder="Segment 1" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>CPC</label>
                                                        <asp:TextBox ID="txtCPC" placeholder="CPC" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>


                                            </div>

                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Last Meeting</label>
                                                        <asp:TextBox ID="txtLastMeeting" placeholder="Last Meeting" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Chef Visit</label>
                                                        <asp:TextBox ID="txtChefVisit" placeholder="Chef Visit" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Visited By</label>
                                                        <asp:TextBox ID="txtVisitedBy" placeholder="Visited By" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label>Chef Name</label>
                                                        <asp:TextBox ID="txtChefName" placeholder="Chef Name" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>


                                            </div>



                                        </div>
                                    </section>
                                </div>
                                <div class="col-lg-12">
                                    <div class="col-lg-6">
                                        <section class="panel">

                                            <header class="panel-heading">
                                                Previous Visits 
                                            </header>

                                            <div class="panel-body">
                                                <asp:GridView ID="gvLastmeetings" UseAccessibleHeader="true" OnRowDataBound="gvLastmeetings_RowDataBound" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="false" runat="server">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="id" Visible="false" AccessibleHeaderText="Sales Person">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"id") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Sales Person" AccessibleHeaderText="Sales Person">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSalesPersongv" Text='<%#DataBinder.Eval(Container.DataItem,"Sales Person") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Visit Date" AccessibleHeaderText="Visit Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblVisitDategv" Text='<%#DataBinder.Eval(Container.DataItem,"Visit Date") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Details" AccessibleHeaderText="Details">
                                                            <ItemTemplate>


                                                                <asp:HyperLink NavigateUrl="#" data-toggle="modal" data-target="#MyDetails" onclick='<%# string.Format("javascript:DisplayInfo(\"{0}\")",Eval("id")) %>' runat="server" ID="lnkDetails" Text="Details" />

                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </section>
                                    </div>
                                    <div class="col-lg-6">
                                        <div class="row">
                                            <asp:Button Text="Next Meeting" runat="server" Visible="false" CssClass="btn btn-new addNew pull-right" OnClick="btnNextMeeting_Click" ID="btnNextMeeting" />
                                            <div class="row">
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label id="lblstartlable" runat="server" visible="false">Start Date</label>
                                                        <asp:TextBox ID="txtStartDate" placeholder="Start Date" Visible="false" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-md-3">
                                                    <div class="form-group">
                                                        <label id="lblEndlable" runat="server" visible="false">End Date</label>
                                                        <asp:TextBox ID="txtEndDate" placeholder="End Date" Visible="false" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                         <div class="row">
                                               <asp:GridView ID="gvtpGrid" UseAccessibleHeader="true"  CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"/>
                                             </div>
                                    </div>
                                </div>

                                <div class="col-lg-12">
                                    <section class="panel">
                                        <div class="panel-body">
                                            <div class="row">

                                                <div class="col-lg-6">
                                                    <div class="form-group">
                                                        <label>Visit Details</label>
                                                        <asp:TextBox ID="txtVisitDetails" Height="100px" placeholder="Visit Details" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="row">

                                                <div class="col-lg-6">
                                                    <div class="form-group">
                                                        <label>Other Points</label>
                                                        <asp:TextBox ID="txtOtherPoints" Height="100px" placeholder="Other Points" CssClass="form-control" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                    </section>
                                </div>

                                <div class="col-lg-12">


                                    <section class="panel">
                                        <header class="panel-heading">
                                            Purchase With MFPL 
                                    
                                        </header>
                                        <div class="panel-body">
                                            <section id="unseen">

                                                <asp:GridView ID="gvPurchase" OnRowDataBound="gvPurchase_RowDataBound" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>

                                            </section>
                                        </div>
                                    </section>



                                    <section class="panel">
                                        <header class="panel-heading">
                                            Purchase With MFPL-Products  
                                    
                                        </header>
                                        <div class="panel-body">
                                            <section id="unseen">

                                                <asp:GridView ID="gvProductspo" OnRowDataBound="gvProductspo_RowDataBound" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                            </section>
                                        </div>
                                    </section>


                                    <section class="panel">
                                        <header class="panel-heading">
                                            Historical Purchase Trends  
                                    
                                        </header>
                                        <div class="panel-body">
                                            <section id="unseen">

                                                <asp:GridView ID="gvHistoricalPOTrends" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed"
                                                    AutoGenerateColumns="true" runat="server" OnRowDataBound="gvHistoricalPOTrends_RowDataBound" />



                                            </section>
                                        </div>
                                    </section>


                                    <header class="panel-heading">
                                        Account Receivables  
                                    
                                    </header>

                                    <div class="col-md-6 pull-left">
                                        <div class="row">
                                            <div class="form-group">
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="form-group">
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group">
                                                <div class="col-lg-4">
                                                    <h4>
                                                        <label>Current Balance:</label>
                                                    </h4>
                                                </div>
                                                <div class="col-lg-2 ">
                                                    <h4>
                                                        <asp:Label Visible="true" ID="lblCurrentBalance" runat="server" />
                                                    </h4>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group">
                                                <div class="col-lg-4">
                                                    <h4>
                                                        <label>Avg Payment Days:</label>
                                                    </h4>
                                                </div>
                                                <div class="col-lg-2 ">
                                                    <h4>
                                                        <asp:Label Visible="true" ID="lblAvgPaymentDays" runat="server" />
                                                    </h4>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="col-md-6 pull-left">
                                        <section class="panel">
                                            <header class="panel-heading">
                                                Outstanding Details  
                                    
                                            </header>
                                            <div class="panel-body">
                                                <section id="unseen">

                                                    <asp:GridView ID="gvOutstandings" OnRowDataBound="gvOutstandings_RowDataBound" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                </section>
                                            </div>
                                        </section>

                                    </div>


                                    <div class="col-lg-12">
                                        <div class="col-md-6 pull-left">
                                            <section class="panel">
                                                <header class="panel-heading">
                                                    Open Concerns   
                                    <asp:Button Text="+" runat="server" Visible="false" OnClick="Button2_Click" CssClass="btn btn-new addNew pull-right" ID="Button2" />
                                                </header>
                                                <div class="panel-body">
                                                    <section id="unseen">

                                                        <asp:GridView ID="gvOpenConcerns" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                    </section>
                                                </div>
                                            </section>

                                        </div>

                                        <div class="col-md-6 pull-right">
                                            <section class="panel">
                                                <header class="panel-heading">
                                                    Monthly Consumption 
                                                      <a data-toggle="modal" href="#myMonthlyConsumption">
                                                          <asp:Button Text="+" runat="server" Visible="false" CssClass="btn btn-new addNew pull-right" ID="btnMonthlyConsumption" />
                                                      </a>
                                                </header>
                                                <div class="panel-body">
                                                    <div class="col-md-6">
                                                        <div class="row pull-left">
                                                            <div class="col-md-12 ">

                                                                <section id="unseen">

                                                                    <asp:GridView ID="gvConsumption" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>
                                                                </section>

                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="row pull-right">
                                                            <div class="col-md-12 ">

                                                                <asp:GridView ID="gvRatio" OnRowDataBound="gvRatio_RowDataBound" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </section>

                                        </div>
                                    </div>



                                </div>



                                <div class="col-lg-12">
                                    <div class="col-lg-12">

                                        <div class="row pull-right">
                                            <asp:Button Text="Submit" CausesValidation="true" ID="btnSumBitAll"
                                                OnClick="btnSumBitAll_Click" ValidationGroup="1" class="btn btn-primary" runat="server" />
                                        </div>


                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>

                </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myCustomerModel" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                    <h4 class="modal-title">Customer Details</h4>
                </div>

                <div class="modal-body">

                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Customer Name</label>
                                <asp:TextBox ID="txtCustomerName_popup" runat="server" class="form-control" Width="400px" Height="50px" placeholder="Customer Name" BorderColor="#ffcccc" Font-Size="Large" BorderStyle="None" Font-Underline="true"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="rfvCustomerName" ControlToValidate="txtCustomerName_popup"></asp:RequiredFieldValidator>
                            </div>
                        </div>


                    </div>

                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Dealer Name</label>
                                <asp:DropDownList ID="ddlDealer_Popup" runat="server" class="form-control"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidatorddlDealer_Popup" ControlToValidate="ddlDealer_Popup"></asp:RequiredFieldValidator>
                            </div>
                        </div>


                    </div>
                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Alias1</label>
                                <asp:TextBox ID="txtAlias" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Alias 2</label>
                                <asp:TextBox ID="txtAlias2" runat="server" class="form-control" placeholder="Alias"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Pin Code</label>
                                <asp:TextBox ID="txtpincode" onkeypress="return ValDigit(this);" MaxLength="6" runat="server" class="form-control" placeholder="Pin Code"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label>Address1</label>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator1" ControlToValidate="txtAddress1"></asp:RequiredFieldValidator>
                                <asp:TextBox runat="server" ID="txtAddress1" class="form-control" TextMode="MultiLine" placeholder="Address1"></asp:TextBox>
                                <%--<asp:DropDownList ID="txtAddressNew1" runat="server" class="form-control"></asp:DropDownList>--%>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label>Address2</label>
                                <asp:TextBox runat="server" ID="txtAddress2" class="form-control" TextMode="MultiLine" placeholder="Address2"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-4 ">
                            <div class="form-group">
                                <label>State</label>

                                <asp:DropDownList ID="ddlRegion" runat="server" class="form-control"></asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" InitialValue="0" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator2" ControlToValidate="ddlRegion" />
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Location</label>
                                <asp:TextBox ID="txtLocation" onkeypress="return isNumberKey(event)" runat="server" class="form-control" placeholder="Location"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator4" ControlToValidate="txtLocation"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="col-md-4 hidden">
                            <div class="form-group">
                                <label>Price List (Group)</label>
                                <asp:DropDownList ID="ddlPriceGroup" runat="server" class="form-control"></asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <div class="row">

                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Email</label>

                                <asp:RegularExpressionValidator
                                    ID="regEmail"
                                    ControlToValidate="txtEmail"
                                    Text="(Invalid email)" ValidationGroup="vgCustomer" SetFocusOnError="true"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                    runat="server" />
                                <asp:TextBox ID="txtEmail_Popup" runat="server" class="form-control" placeholder="Email"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Mobile No</label>
                                <asp:TextBox ID="txtMobile_Popup" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Mobile No"></asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" SetFocusOnError="true" ValidationGroup="vgCustomer" ErrorMessage="***" ID="RequiredFieldValidator3" ControlToValidate="txtMobile_Popup"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Phone No</label>
                                <asp:TextBox ID="txtPhone" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Phone No"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                        <asp:Button Text="Submit" CausesValidation="true" ValidationGroup="vgCustomer" ID="btnCustomersubmit" class="btn btn-primary" runat="server" OnClick="btnCustomersubmit_Click" />
                    </div>
                </div>


            </div>
        </div>
    </div>

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="MyDetails" class="modal fade">
    </div>

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myMonthlyConsumption" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                    <h4 class="modal-title">Customer Details</h4>
                </div>

                <div class="modal-body">

                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Ingredients</label>
                                <asp:DropDownList ID="ddlIngredients_mc" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Volume-kg</label>
                                <asp:TextBox ID="txtVolume" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Supplier Name</label>
                                <asp:DropDownList ID="ddlSupplier" CssClass="form-control" runat="server"></asp:DropDownList>
                            </div>
                        </div>

                    </div>
                    <div class="modal-footer">
                        <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                        <asp:Button Text="Submit" ID="btnSubmit_mc" class="btn btn-primary" runat="server" OnClick="btnSubmit_mc_Click" />
                    </div>



                </div>


            </div>
        </div>
    </div>

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myContactModel" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                    <h4 class="modal-title">Contact Details</h4>
                </div>

                <div class="modal-body">

                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Contact Name</label>
                                <asp:TextBox ID="txtPopContactName" runat="server" class="form-control" Width="400px" Height="50px" placeholder="Contact Name" BorderColor="#ffcccc" Font-Size="Large" BorderStyle="None" Font-Underline="true"></asp:TextBox>

                            </div>
                        </div>


                    </div>





                    <div class="row">

                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Email</label>

                                <asp:RegularExpressionValidator
                                    ID="RegularExpressionValidator1"
                                    ControlToValidate="txtpopEmail"
                                    Text="(Invalid email)" SetFocusOnError="true"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                    runat="server" />
                                <asp:TextBox ID="txtpopEmail" runat="server" class="form-control" placeholder="Email"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Mobile No</label>
                                <asp:TextBox ID="txtpopMobile" runat="server" class="form-control" onkeypress="return ValDigit(this);" MaxLength="10" placeholder="Mobile No"></asp:TextBox>

                            </div>
                        </div>


                    </div>

                    <div class="modal-footer">
                        <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                        <asp:Button Text="Submit" CausesValidation="true" ID="btnPopSubmitContact" class="btn btn-primary" runat="server" OnClick="btnPopSubmitContact_Click" />
                    </div>
                </div>


            </div>
        </div>
    </div>




    <script type="text/javascript">

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtVisitDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });
        };


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

        $("[id*=btnModalPopup]").live("click", function () {
            $("#modal_dialog").dialog({
                title: "jQuery Modal Dialog Popup",
                buttons: {
                    Close: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true
            });
            return false;
        });

        function openpopup() {
            
            setTimeout(function () {
                $("#popupopen").click();
            }, 1000);

        }




        function DisplayInfo(id) {
            
            //alert(index);
            // call ajax method
            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "CMR.aspx/DisplayInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#MyDetails").html(data.d);
                }
            });
        }
    </script>

</asp:Content>