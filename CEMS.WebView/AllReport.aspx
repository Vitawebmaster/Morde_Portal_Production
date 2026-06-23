<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="AllReport.aspx.cs" Inherits="CEMS.WebView.AllReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
    <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" />
                    </header>
                </div>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <div class="panel-body">
                                    <header>
                                        <span>
                                            <asp:Button ID="btnsearchbyitem" CssClass="btn btn-primary pull-right" runat="server" Text="Search By Item" OnClick="btnsearchbyitem_Click" />
                                        </span>

                                    </header>
                                    <br />
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-lg-5">
                                                <div class="form-group">
                                                    <h4>
                                                        <label visible="true" runat="server" id="lbltitle">Total Amount : </label>
                                                        <asp:Label Visible="true" ID="lbltotalpoammount" Font-Bold="true" runat="server" /></h4>

                                                </div>
                                            </div>



                                        </div>

                                        <div class="row">

                                            <div class="col-lg-3">
                                                <div class="form-group">
                                                    <label>Document Type(*)</label>
                                                    <asp:DropDownList ID="ddlDocumnetType" class="form-control" runat="server" >
                                                        <asp:ListItem Text="Select" Value="0" />
                                                        <asp:ListItem Text="Primary Purchase Orders" Value="1" />
                                                        <asp:ListItem Text="Secondary Sales Orders" Value="2" />
                                                        <asp:ListItem Text="Secondary Billing List" Value="3" />
                                                        <asp:ListItem Text="Primary Goods Receipts" Value="4" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvDocumnetType" runat="server" ValidationGroup="btnsumbmit" ControlToValidate="ddlDocumnetType" InitialValue="0" Text="Select the Document Type" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-lg-3 hidden">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtDescription" class="form-control" runat="server" AutoPostBack="true"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="SearchStudent"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDescription"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        UseContextKey="true"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox ID="txtFromDate" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox ID="txtToDate" class="form-control" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStateName_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>City</label>
                                                    <asp:DropDownList ID="ddlCity" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label id="lbl_status" runat="server">Status</label>
                                                    <asp:DropDownList ID="ddlStatus" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>Distributor Name</label>
                                                    <asp:DropDownList ID="ddlDistributor" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label>Select User</label>
                                                    <asp:DropDownList ID="ddlsearch" OnSelectedIndexChanged="ddlsearch_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control">
                                                        <asp:ListItem Text="Select" Value="0" />
                                                        <asp:ListItem Text="By Hierarchy" Value="1" />
                                                        <asp:ListItem Text="By Direct User" Value="2" />
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label id="lbl_user1" runat="server" visible="false">User Name</label>
                                                    <asp:DropDownList ID="ddl_username" Visible="false" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label id="lbl_designation" runat="server" visible="false">Designation</label>
                                                    <asp:DropDownList ID="ddlDesignation" Visible="false" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" AutoPostBack="true" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>



                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label id="lbl_EmployeeName" runat="server" visible="false">Person Name</label>
                                                    <asp:DropDownList ID="ddlEmployeeName" Visible="false" OnSelectedIndexChanged="ddlEmployeeName_SelectedIndexChanged" AutoPostBack="true" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-lg-2">
                                                <div class="form-group">
                                                    <label id="lbl_user" runat="server" visible="false">User Name</label>
                                                    <asp:DropDownList ID="ddlUserName" Visible="false" class="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>



                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnclear" CssClass="btn btn-primary " runat="server" Text="clear" OnClick="btnclear_Click" />
                                            </div>

                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnsearch" CssClass="btn btn-primary " ValidationGroup="btnsumbmit" runat="server" Text="Search" OnClick="btnsearch_Click" />
                                            </div>

                                        </div>

                                    </div>
                                </div>
                            </div>


                            <div class="row">
                                <div class="col-md-12">
                                    <section class="panel">
                                        <header class="panel-heading">
                                            List
                                                  <div class="col-md-1 pull-right">
                                                      <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                          <ProgressTemplate>

                                                              <img src="Images/ajax-loader.gif" />

                                                          </ProgressTemplate>
                                                      </asp:UpdateProgress>
                                                  </div>
                                        </header>
                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowDataBound="gvAllReport_RowDataBound" runat="server" ID="gvAllReport" AutoGenerateColumns="true" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />

                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                            </div>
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
