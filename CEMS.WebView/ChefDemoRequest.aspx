<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ChefDemoRequest.aspx.cs" Inherits="CEMS.WebView.ChefDemoRequest" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register TagPrefix="Ajaxified" Assembly="Ajaxified" Namespace="Ajaxified" %>--%>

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

    <asp:ScriptManager ID="sccript" runat="server"></asp:ScriptManager>
    <asp:HiddenField runat="server" ID="hfcustomerID" />
    <asp:HiddenField runat="server" ID="hfProductId" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
        <ContentTemplate>

            <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
                </header>
            </div>
            <asp:HiddenField ID="Hdfcountgrid" runat="server" />


            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">
                                <header class="panel-heading">

                                    <asp:Button runat="server" ID="btnNewVisit" CausesValidation="false" Text="Back" CssClass="btn btn-primary pull-right" />
                                    <br />
                                </header>
                                <br />
                                <br />

                                <div class="col-md-12">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Tour Name</label>

                                                <asp:Label ID="lbltourname" CssClass="form-control" runat="server">
                                             
                                                </asp:Label>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Chef Name</label>

                                                <asp:Label ID="lblchefname" CssClass="form-control" runat="server">
                                            
                                                </asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Demo Type</label>

                                                <asp:DropDownList ID="ddlDemoType" CssClass="form-control" runat="server">
                                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Group Demo" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Individual Customer Demo" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                </div>



                            </div>

                        </div>

                    </div>


                </div>

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">
                                <div class="col-md-12">

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>

                                                <asp:TextBox ID="txtCutomerName" placeholder="Customer Name" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" CssClass="form-control" runat="server"></asp:TextBox>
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

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Date</label>

                                                <asp:TextBox ID="txtStartDate" placeholder="Start Date" CssClass="form-control Date" runat="server"></asp:TextBox>

                                            </div>
                                        </div>



                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Product Discription</label>

                                                <asp:TextBox ID="txtProductDescription" runat="server" class="form-control" OnTextChanged="txtProductDescription_TextChanged" Placeholder="Product Discription" AutoPostBack="true" />
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="Getdescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtProductDescription"
                                                    UseContextKey="true"
                                                    OnClientItemSelected="ClientItemSelectedProduct"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Scheduled Attendees</label>

                                                <asp:DropDownList ID="ddlScheduledAttendees" CssClass="form-control" runat="server">
                                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Executive" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="ASM" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="RSM" Value="3"></asp:ListItem>
                                                    <asp:ListItem Text="ZSM" Value="4"></asp:ListItem>
                                                    <asp:ListItem Text="CH" Value="5"></asp:ListItem>
                                                    <asp:ListItem Text="Other Chef" Value="6"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">

                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Applications </label>

                                                <asp:TextBox ID="txtApplications" Height="100px" Width="400px" placeholder="Applications" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Technical Query by the Customer</label>

                                                <asp:TextBox ID="txtTechnicalQuery" Height="100px" Width="400px" placeholder="Technical Query by the Customer" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">

                                                <asp:Button ID="btnsubmit" CssClass="btn btn-primary pull-right" Text="Submit" OnClick="btnsubmit_Click" runat="server"></asp:Button>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">

                                                <asp:Button ID="btnAdd" OnClick="btnAdd_Click" CssClass="btn btn-primary pull-right" Text="Add" runat="server"></asp:Button>
                                            </div>
                                        </div>
                                    </div>

                                </div>

                                <asp:GridView ID="gvTp" DataKeyNames="Index" CssClass="table table-bordered table-striped table-condensed" runat="server" AutoGenerateColumns="false">
                                    <Columns>

                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldetailid" Text='<%#DataBinder.Eval(Container.DataItem,"iddetail") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"Index") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="CustomerName" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCustomerName" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>' runat="server"></asp:Label>
                                                  <asp:Label ID="lblcustomer" Text='<%#DataBinder.Eval(Container.DataItem,"customer") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>




                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Product" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProduct" Text='<%#DataBinder.Eval(Container.DataItem,"Product") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Attendees" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAttendees" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Attendees") %>' runat="server"></asp:Label>
                                                 <asp:Label ID="lblattndiesshow" Text='<%#DataBinder.Eval(Container.DataItem,"Attendeesshow") %>' runat="server"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Applications" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblApplications" Text='<%#DataBinder.Eval(Container.DataItem,"Applications") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Queries" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQueries"  Text='<%#DataBinder.Eval(Container.DataItem,"Queries") %>' runat="server"></asp:Label>
                                            
                                            </ItemTemplate>
                                        </asp:TemplateField>

<%--                                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton OnClick="lnkEdit_Click" runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>


        </ContentTemplate>

    </asp:UpdatePanel>



    <link rel="stylesheet" type="text/css" href="Script/jquery.datetimepicker.js" />
    <script type="text/javascript">

        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });

        };


        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(bindPicker);
            bindPicker();
        });
        function bindPicker() {
            $("input[type=text][id*=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("input[type=text][id*=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });
        }


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }

        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>


