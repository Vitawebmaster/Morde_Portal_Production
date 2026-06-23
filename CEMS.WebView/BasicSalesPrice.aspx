<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="BasicSalesPrice.aspx.cs" Inherits="CEMS.WebView.BasicSalesPrice" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    <%-- <section class="content">--%>
    <asp:UpdatePanel runat="server" ID="update2">
        <ContentTemplate>
            <body onkeypress="return disableCtrlKeyCombination(event);" onkeydown="return disableCtrlKeyCombination(event);">
                <div class="wrapper" style="overflow-x: scroll">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                    <asp:HiddenField ID="hfBasicSalesId" runat="server" />
                    <asp:HiddenField runat="server" ID="hfchkEdit" />
                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Basic Sales Price
                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <%-- <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>--%>
                            </span>
                                    <span></span>
                                </header>
                                <asp:TextBox runat="server" ID="txtID" Text="0" Visible="false" />
                                <div class="panel-body">

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Material Code</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtMaterialCode" OnTextChanged="txtMaterialCode_TextChanged" AutoPostBack="true" CssClass="form-control" />
                                                <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtMaterialCode"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:RequiredFieldValidator ID="rfvDealerName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtMaterialCode" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Basic Sales Price</label>

                                                <asp:TextBox class="TextBox" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" runat="server" ID="txtBasicSalesPrice" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtBasicSalesPrice" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Price Group</label>

                                                <asp:DropDownList runat="server" ID="ddlPriceGroup" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlPriceGroup" Text="**"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:DropDownList runat="server" ID="ddlState" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlState" Text="**"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>City</label>
                                                <asp:DropDownList runat="server" ID="ddlCity" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlCity" Text="**"></asp:RequiredFieldValidator>


                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Base UOM</label>
                                                <asp:DropDownList runat="server" ID="ddlBaseUOM" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" InitialValue="0" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlBaseUOM" Text="**"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Currency</label>
                                                <asp:TextBox class="TextBox" runat="server" Enabled="false" ID="txtCurrency" Text="INR" CssClass="form-control" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCurrency" Text="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Start Date</label>

                                                <asp:TextBox runat="server" ID="txtStartDate" class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="**"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>End Date</label>

                                                <asp:TextBox runat="server" ID="txtEndDate" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="**"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>

                                    </div>



                                    <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" />


                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- Dealer replenisment form end -->

                    <!-- Dealer replenisment list start -->
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Basic Sales Price List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                                </header>
                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView Width="100%" CssClass="table table-bordered table-striped" PageSize="10" AllowPaging="true" OnPageIndexChanging="gvBasicSalesPrice_PageIndexChanging"
                                            runat="server" ID="gvBasicSalesPrice" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                            <%--OnRowCommand="gvBasicSalesPrice_RowCommand"--%>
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


                                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Material" AccessibleHeaderText="Material">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Price Group" AccessibleHeaderText="PriceGroup">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStateID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Region_StateID") %>' runat="server"></asp:Label>
                                                        <asp:Label ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Basic Sales Price" AccessibleHeaderText="Basic Sales Price">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBasicSalesPrice" Text='<%#DataBinder.Eval(Container.DataItem,"BasicSalesPrice") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOM") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Currency" AccessibleHeaderText="Currency">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCurrency" Text='<%#DataBinder.Eval(Container.DataItem,"Currency") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"StartDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ENDDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                    <ItemTemplate>

                                                        <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" Text="Edit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server"></asp:LinkButton>
                                                        <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                    <!-- Dealer replenisment list end -->
                </div>
            </body>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--</section>--%>

    <script type="text/javascript">

        $(document).ready(function () {



            $("#collapseExample").hide();

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("New");
                    $("#collapseExample").hide();

                }

            });



        });

        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });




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

        var message = "Function Disabled!";
        ///////////////////////////////////
        function clickIE4() {
            if (event.button == 2) {
                alert(message);
                return false;
            }
        }
        function clickNS4(e) {
            if (document.layers || document.getElementById && !document.all) {
                if (e.which == 2 || e.which == 3) {
                    alert(message);
                    return false;
                }
            }
        }
        if (document.layers) {
            document.captureEvents(Event.MOUSEDOWN);
            document.onmousedown = clickNS4;
        }
        else if (document.all && !document.getElementById) {
            document.onmousedown = clickIE4;
        }
        document.oncontextmenu = new Function("return false")

        function disableCtrlKeyCombination(e) {
            //list all CTRL + key combinations you want to disable
            var forbiddenKeys = new Array('a', 'c', 'x', 'v');
            var key;
            var isCtrl;
            if (window.event) {
                key = window.event.keyCode;     //IE
                if (window.event.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            else {
                key = e.which;     //firefox
                if (e.ctrlKey)
                    isCtrl = true;
                else
                    isCtrl = false;
            }
            //if ctrl is pressed check if other key is in forbidenKeys array
            if (isCtrl) {
                for (i = 0; i < forbiddenKeys.length; i++) {
                    //case-insensitive comparation
                    if (forbiddenKeys[i].toLowerCase() == String.fromCharCode(key).toLowerCase()) {
                        alert('Key combination CTRL + ' + String.fromCharCode(key) + ' has been disabled.');
                        return false;
                    }
                }
            }
            return true;
        }


 
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvBasicSalesPrice").dataTable();
            });

            //On UpdatePanel Refresh
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $('.gvv').dataTable();
                    }
                });
            };

        };
        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }


        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvBasicSalesPrice").dataTable();

            $("ctl00_ContentPlaceHolder1_gvBasicSalesPrice").dataTable({
                "bPaginate": true,
                "bLengthChange": true,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
    </script>



</asp:Content>
