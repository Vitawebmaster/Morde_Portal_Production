<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="BasicSalesPriceForCustomers.aspx.cs" Inherits="CEMS.WebView.BasicSalesPriceForCustomers" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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


    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>





    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>




            <section class="content" style="overflow-x: scroll">


                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">

                                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" />
                                    <span class="tools col-md-0 pull-right">
                                                        <asp:ImageButton runat="server" ID="imgHelp" OnClick="imgHelp_Click" Height="30px" CausesValidation="false" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" />
                                                    </span>
                                    
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnback" Text="Back" OnClick="btnback_Click" CssClass="btn btn-primary pull-right" />

                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">

                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">

                                                <label>Customer Name</label>

                                                <asp:TextBox runat="server" AutoPostBack="true" ID="txtCustomerName" CssClass="form-control" OnTextChanged="txtCustomerName_TextChanged" placeholder="CustomerName" />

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
                                                <asp:HiddenField ID="hfCustomerId" runat="server" />

                                                <asp:RequiredFieldValidator ErrorMessage="Please Select Customer" SetFocusOnError="true" ValidationGroup="vgSubmit" ForeColor="Red" ControlToValidate="txtCustomerName" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-md-4 hidden">
                                            <div class="form-group">

                                                <label>Customer Group</label>

                                                <asp:DropDownList runat="server" ID="ddlCustomerGroup" CssClass="form-control" placeholder="CustomerName" />


                                            </div>
                                        </div>
                                        <br />
                                        <div class="col-md-1 pull-left">
                                            <asp:Button runat="server" ID="btnSearch" ValidationGroup="vgSubmit" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                        </div>
                                        <div class="col-md-1 pull-left">
                                            <asp:Button runat="server" ID="btnclear" Text="Clear" CssClass="btn btn-primary" OnClick="btnclear_Click" />
                                        </div>
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>

                                    </div>





                                    <div class="row">





                                        <div class="col-md-12 pull-right">

                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Visible="false" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                        </div>
                                        <br />

                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" HeaderStyle-CssClass="GridHeader" runat="server" ID="gvBasicSPCustomers"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvBasicSPCustomers_RowDataBound">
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



                                                        <asp:TemplateField HeaderText="Item ID" HeaderStyle-CssClass="GridHeader" Visible="false" AccessibleHeaderText="Item ID">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="GridHeader"  AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Basic Selling Price" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-right" AccessibleHeaderText="Basic Selling Price">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblXFactory" Text='<%#DataBinder.Eval(Container.DataItem,"X-Factory","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="MRP Price" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-right" AccessibleHeaderText="MRP Price">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblMRPPrice" Text='<%#DataBinder.Eval(Container.DataItem,"MRP","{0:n2}") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Basic Sales Price" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Basic Sales Price">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtBasicSalesPrice" Style='text-align: right' onkeypress="return ValDigit(this);" runat="server" CssClass="form-control"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Delete" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Delete">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkDelete" Visible="false" OnClick="lnkDelete_Click" Text="Delete" runat="server" />

                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>


                                    </div>
                                </div>




                            </div>


                        </div>
                    </div>


                </div>


            </section>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="imgHelp" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvBasicSPCustomers').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                    if (this.disabled) {
                        this.checked = false;
                    }
                }
            });
        }
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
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
