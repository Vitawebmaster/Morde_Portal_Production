<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SalesOrderItemsList.aspx.cs" Inherits="CEMS.WebView.SalesOrderItemsList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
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

        .auto-style1 {
            width: 436px;
        }

        .auto-style2 {
            width: 432px;
        }

        .auto-style3 {
            width: 440px;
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:HiddenField ID="hfModeofTransportID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
              
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
   <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                <!--body wrapper start-->
                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Sales Order Item List

                                </header>


                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Sales Order No:</label>
                                                    <asp:TextBox ID="txtPoNo" class="form-control" runat="server"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Status:</label>
                                                    <asp:DropDownList ID="ddlSOStatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                     <label>Customer Name:</label>
                                                  <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                                            MinimumPrefixLength="1"
                                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                            TargetControlID="txtCustName"
                                                                            UseContextKey="true"
                                                                            OnClientItemSelected="ItemSelected"
                                                                            CompletionListCssClass="completionList"
                                                                            CompletionListItemCssClass="listItem"
                                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                        </cc1:AutoCompleteExtender>
                                                                        <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                                    
                                                                    <asp:TextBox CssClass="form-control"  PlaceHolder="Customer Name" AutoPostBack="true" ID="txtCustName" OnTextChanged="txtCustName_TextChanged" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtdesc" runat="server" onkeydown="return (event.keyCode!=13);" PlaceHolder="Description" class="form-control" OnTextChanged="txtdesc_TextChanged" AutoPostBack="true"></asp:TextBox>

                                                    
                                                        <cc1:AutoCompleteExtender ID="autofillDesc" runat="server" ServiceMethod="Getdescription"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtdesc"
                                                            UseContextKey="true"
                                                            OnClientItemSelected="ClientItemSelected"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                      <asp:HiddenField runat="server" ID="hfitemid" />
                                                    


                                                </div>
                                            </div>

                                        </div>

                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                    </div>


                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Sales Order Item List
                            <span class="title-tools">  
                                        <asp:Button runat="server" ID="btnPreClose" OnClick="btnPreClose_Click" CausesValidation="false" CssClass="btn btn-primary pull-right" Text="PreClose" />
                                    </span>
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">

                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvSOItemList" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-Width="40px">

                                                        <HeaderTemplate>
                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <div class="GridCheckBox">
                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SOItemID" AccessibleHeaderText="SOItemID" Visible="false">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSOItemID" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderItemID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SO Number" AccessibleHeaderText="SO Number">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSONumber" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="CustomerName" AccessibleHeaderText="CustomerName">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>



                                                    <asp:TemplateField HeaderText="Quantity" AccessibleHeaderText="Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                      <asp:TemplateField HeaderText="Billed Quantity" AccessibleHeaderText="Billed Quantity">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblBilledQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"BilledQty") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SOStatus" AccessibleHeaderText="SOStatus">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSOStatus" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderItemStatus") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>

                                        </div>
                                    </div>
                                </div>

                            </section>
                        </div>
                    </div>
                </div>
                <%--</div>--%>
                <%--</div>--%>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script>


        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };

        function ItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }

        function ClientItemSelected(sender, e) {
            $get("<%=hfitemid.ClientID %>").value = e.get_value();
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSOItemList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
