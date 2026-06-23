<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DiscountRequest.aspx.cs" Inherits="CEMS.WebView.DiscountRequest" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
        <ContentTemplate>

            <section class="content">
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                <asp:HiddenField runat="server" ID="hfcustomerID" />
                <asp:HiddenField runat="server" ID="hfModelID" />
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <span class="title-tools pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnNew" OnClick="btnNew_Click" Text="Back" CssClass="btn btn-primary pull-right" />

                                    </span>
                                    <br />
                                </header>


                                <header class="panel-heading">
                                    Discount Data
                                           
                                </header>
                                <div class="panel-body">

                                    <div class="row">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Discount Name</label>
                                                    <asp:TextBox runat="server" ID="txtDiscountName" CssClass="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Customer Name</label>
                                                    <asp:TextBox runat="server" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" ID="txtCustomerName" CssClass="form-control"></asp:TextBox>
                                                    <ajax:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtCustomerName"
                                                        UseContextKey="true"
                                                        OnClientItemSelected="ClientItemSelected"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </ajax:AutoCompleteExtender>
                                                </div>


                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Product</label>
                                                    <asp:TextBox runat="server" ID="txtProduct" OnTextChanged="txtProduct_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                                    <ajax:AutoCompleteExtender ID="autocompleteProduct" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProduct"
                                                        UseContextKey="true"
                                                        OnClientItemSelected="ItemSelected"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </ajax:AutoCompleteExtender>
                                                    <asp:HiddenField runat="server" ID="hdnItemId" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <%--<header class="panel-heading">
                                        Discount Data
                                           
                                    </header>--%>
                                    <br />
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox runat="server" ID="txtStartdate" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox runat="server" ID="txtEndDate" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Discount Type</label>
                                                    <asp:DropDownList runat="server" ID="ddlDiscountType" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Discount Value</label>
                                                    <asp:TextBox runat="server" ID="txtDiscountvalue" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label>Comment</label>
                                                    <asp:TextBox runat="server" Height="100px" ID="txtComment" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                        </div>
                                    </div>

                                    <header class="panel-heading">
                                        Pass Consumption
                                           
                                    </header>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox runat="server" ID="TextBox1" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox runat="server" ID="TextBox2" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-1">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button ID="btnView" OnClick="btnView_Click" runat="server" Text="View" CssClass="btn btn-primary" />
                                                </div>
                                            </div>





                                        </div>
                                    </div>


                                    <div class="panel-body">
                                        <div class="adv-table">
                                            <asp:Panel ID="Panel2" runat="server" ScrollBars="Both">
                                                <asp:GridView runat="server" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvViewGrid" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                                                    <Columns>
                                                        <asp:TemplateField HeaderText="CustomerID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="CustomerID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="CustomerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="CustomerName">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="ModelID" AccessibleHeaderText="ModelID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblQuotationNo" Text='<%#DataBinder.Eval(Container.DataItem,"ModelID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Quantity" AccessibleHeaderText="Quantity">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>



                                                        <asp:TemplateField HeaderText="NetAmountPerUnit" AccessibleHeaderText="NetAmountPerUnit">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNetAmountPerUnit" Text=' <%# DataBinder.Eval(Container.DataItem,"NetAmountPerUnit") %>'></asp:Label>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>



                                                        <asp:TemplateField HeaderText="average consumption" AccessibleHeaderText="average consumption">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblaverageconsumption" Text=' <%# DataBinder.Eval(Container.DataItem,"average consumption") %>'></asp:Label>

                                                            </ItemTemplate>
                                                        </asp:TemplateField>




                                                    </Columns>
                                                </asp:GridView>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                                <header class="panel-heading">
                                    Competetors Data      
                                </header>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Dealer Name</label>
                                                <asp:TextBox runat="server" ID="txtDealerName" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Price</label>
                                                <asp:TextBox runat="server" ID="txtPrice" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Volume per(Kg)</label>
                                                <asp:TextBox runat="server" ID="txtVolume" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>


                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>VAT</label>
                                                <asp:TextBox runat="server" ID="txtVat" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Estimate Quantity</label>
                                                <asp:TextBox runat="server" ID="txtEstimateQuantity" CssClass="form-control"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" Visible="false" ID="Addcompetetors" OnClick="Addcompetetors_Click" Text="Add" CssClass="btn btn-primary" />
                                            </div>
                                        </div>
                                        <br />
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <br />
                                                <br />
                                                <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-primary" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div>
                                    <asp:Panel ID="Panel1" Visible="false" runat="server" ScrollBars="Both">
                                        <asp:GridView runat="server" Visible="false" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvComsumtion" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">

                                            <Columns>


                                                <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDealerName" Text='<%# DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="Customer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCustomerID" Text=' <%# DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Price" AccessibleHeaderText="Price">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblPrice" Text=' <%# DataBinder.Eval(Container.DataItem,"Price") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Vat" AccessibleHeaderText="Vat">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblVat" Text=' <%# DataBinder.Eval(Container.DataItem,"VAT") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Volume" AccessibleHeaderText="Volume">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblVolume" Text=' <%# DataBinder.Eval(Container.DataItem,"Volume") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Product Name" AccessibleHeaderText="Product Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblProductName" Text=' <%# DataBinder.Eval(Container.DataItem,"ProductName") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
                </div>
                </div>
            </section>

        </ContentTemplate>
    </asp:UpdatePanel>



    <script type="text/javascript">
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartdate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_TextBox1").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_TextBox2").datepick({ dateFormat: 'dd M yyyy' });

        };
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();

        }
        function ItemSelected(sender, e) {
            $get("<%=hdnItemId.ClientID %>").value = e.get_value();
        }

    </script>
</asp:Content>


