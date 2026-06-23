<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" Inherits="CEMS.WebView.StockDispositionRequest" CodeFile="StockDispositionRequest.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script>
        function Difference() {
            var Stock = new SStock(document.getElementById("txtCurrStock").value)
            var QuantityToDispose = new SQuantityToDispose(document.getElementById("txtQtyDespose").value)
            if ("#txtCurrStock" > "#txtQtyDespose") {
                alert('sdfaPPPPP');
            }
            else {
                alert('sdfa');
            }
        }
    </script>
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
    <%-- <link href="css/tempStyleSheet.css" rel="stylesheet">--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content  fix-box" style="overflow-x: scroll!important">
        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>
                <asp:HiddenField ID="hfStockUOMID" runat="server" />
                <asp:HiddenField ID="hfItemID" runat="server" />
                <asp:HiddenField ID="hfWHID" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <div class="col-md-1 pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                    <div class="col-md-0 pull-right">
                                        <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" OnClick="imgHelp_Click" CausesValidation="false" ImageUrl="~/Images/symbol_help.png" />
                                    </div>

                                    <div class="col-md-1 pull-right">
                                        <asp:Button ID="btnBack" runat="server" Text="Home" OnClick="btnBack_Click" CssClass="btn btn-primary addNew" />

                                    </div>
                                    <br />

                                </header>
                            </div>
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <div class="panel-body">
                                    <div class="row">
                                        <asp:Panel runat="server" Visible="false" CssClass="alert alert-danger" ID="panelFailiure">
                                            <a href="#" class="close" data-dismiss="alert">&times;</a>
                                            <asp:Label ID="lblFailureMessage" runat="server" CssClass=""></asp:Label>
                                        </asp:Panel>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Warehouse Name</label>
                                                <asp:DropDownList ID="ddlWHName" runat="server" CssClass="form-control" ValidationGroup="vgadd" AutoPostBack="true" InitialValue="Select" OnSelectedIndexChanged="ddlWHName_SelectedIndexChanged"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvWHName" ValidationGroup="vgadd" runat="server" ControlToValidate="ddlWHName" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-md-2  pull-right">
                                            <div class="form-group">
                                                <label>Date:</label>

                                                <asp:Label ID="txtRequestDate" runat="server" OnLoad="txtRequestDate_Load"></asp:Label>
                                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="**" ControlToValidate="txtCustDate" runat="server" ValidationGroup="vgSubmit" />--%>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">

                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Description</label>
                                                <%--   <label id="lblDescription" runat="server"> Description</label>
                                                    <br />
                                                    <asp:Label ID="txtDesc" runat="server" OnTextChanged="txtDesc_TextChanged" AutoPostBack="true" PlaceHolder="Description"></asp:Label>--%>

                                                <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" OnTextChanged="txtDesc_TextChanged" PlaceHolder="Description" Height="50px" Font-Size="X-Large" AutoPostBack="true"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="AutoDescription" runat="server" ServiceMethod="GetDescription"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtDesc"
                                                    OnClientItemSelected="ClientItemSelected"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:HiddenField ID="hfAutoItemId" runat="server" />
                                                <asp:RequiredFieldValidator ID="rfvDescription" ValidationGroup="vgadd" runat="server" ControlToValidate="txtDesc" Text="*"></asp:RequiredFieldValidator>


                                                <asp:TextBox ID="txtItemNo" runat="server" CssClass="form-control" Visible="false" PlaceHolder="Material Code" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                            </div>
                                        </div>


                                    </div>

                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Stock (Kg)</label>
                                                <asp:TextBox ID="txtCurrStock" runat="server" CssClass="form-control" ReadOnly="true" PlaceHolder="Current Stock" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                            </div>
                                        </div>


                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Qty to Dispose (Kg)</label>
                                                <asp:TextBox ID="txtQtyDespose" runat="server" onkeypress="return ValDigit(this);" CssClass="form-control" MaxLength="10" PlaceHolder="Dispose Qty" onkeydown="return (event.keyCode!=13);" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvQtyDispose" ValidationGroup="vgadd" runat="server" ControlToValidate="txtQtyDespose" Text="*"></asp:RequiredFieldValidator>

                                                <asp:CompareValidator runat="server" ID="cmpNumbers" ControlToValidate="txtQtyDespose" ControlToCompare="txtCurrStock" Operator="LessThanEqual" Type="Integer" ErrorMessage="Sorry Quantity is Greter than Stock!" />
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label class="control-label">Reason Code</label>
                                                <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control" onkeydown="return (event.keyCode!=13);" InitialValue="Select"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label class="control-label">Distributor Comment</label>
                                                <asp:DropDownList ID="ddlstatus" runat="server" Visible="false" CssClass="form-control" ReadOnly="true"></asp:DropDownList>
                                                <asp:TextBox ID="txtDistributoreComment" runat="server" CssClass="form-control" TextMode="MultiLine" PlaceHolder="Distributore Comment" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvDistributoreComment" ValidationGroup="vgadd" runat="server" ControlToValidate="txtDistributoreComment" Text="*"></asp:RequiredFieldValidator>
                                            </div>

                                        </div>



                                        <div class="form-group col-md-4 ">
                                            <br />
                                            <br />
                                            <asp:Button ID="btnCreateRequest" runat="server" ValidationGroup="vgadd" CssClass="btn btn-primary" OnClick="btnCreateRequest_Click" Text="+Add Item" />
                                        </div>
                                        <div class="col-md-4">
                                        </div>
                                    </div>

                                    <div class="row">


                                        <div class="col-md-4">
                                            <div class="form-group">

                                                <asp:TextBox ID="txtUOM" runat="server" Visible="false" CssClass="form-control" PlaceHolder="UOM" ReadOnly="true"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvUOM" ValidationGroup="vgadd" runat="server" ControlToValidate="txtUOM" Text="*"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>


                                    </div>

                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">

                                                <asp:DropDownList ID="ddlUOM1" Enabled="false" Visible="false" runat="server" CssClass="form-control" onkeydown="return (event.keyCode!=13);"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>


                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row" runat="server" id="divHideView">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Disposition Details
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" class="btn btn-primary" Visible="false" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" />
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <asp:Repeater runat="server" OnItemCommand="rptMyCart_ItemCommand" ID="rptMyCart">
                                            <HeaderTemplate>
                                                <table class="table table-bordered table-striped">
                                                    <thead>
                                                        <tr>
                                                            <th class="text-left">Warehouse Name</th>
                                                            <th class="text-left">Description</th>
                                                            <th class="text-center">Stock (Kg)</th>
                                                            <th class="text-center">Dispose Qty (Kg)</th>

                                                            <th class="text-center">Reason Code</th>
                                                            <th class="text-center">Comment</th>

                                                        </tr>
                                                    </thead>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblWhID" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>'></asp:Label>
                                                            <asp:Label ID="lblWarehouseName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WareHouseName") %>'></asp:Label>
                                                        </td>

                                                        <td>
                                                            <%-- <div class="col-md-8" style="text-align:left">--%>
                                                            <div class="row">
                                                                <div class="col-md-8">

                                                                    <strong>
                                                                        <%# DataBinder.Eval(Container.DataItem, "Description") %>
                                                                        <%--<asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>--%>
                                                                    </strong>

                                                                    <br />

                                                                </div>

                                                                <div class="col-md-4">

                                                                    <asp:LinkButton ID="lnkEdit" CausesValidation="false" CommandName="Edit" CommandArgument='<%# Eval("ID") %>' Text="Edit" runat="server"></asp:LinkButton>
                                                                    |
                                                                            <asp:Label ID="Label1" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                    <asp:LinkButton ID="lnkDelete" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' Text="Delete" runat="server"></asp:LinkButton>
                                                                </div>




                                                            </div>
                                                            <%--</div>--%>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblCurrentStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentStock") %>'></asp:Label>
                                                            <asp:Label ID="lblStockUOM" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"StockUOM") %>'></asp:Label>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblDisposeQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DisposeQty") %>'></asp:Label>
                                                            <asp:Label ID="lblDisposeUOM" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"DisposeUOM") %>'></asp:Label>
                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblReasonCode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonCode") %>'></asp:Label>

                                                        </td>

                                                        <td>
                                                            <asp:Label ID="lblComment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistributoreComment") %>'></asp:Label>
                                                        </td>

                                                        <%--                                                       <td class="text-center"></td>

                                                                <td class="text-center"></td>
                                                                <td></td>
                                                                <td></td>--%>
                                                    </tr>

                                                </tbody>

                                            </ItemTemplate>

                                            <%--  <FooterTemplate>
                                                        <tr>
                                                            <td></td>
                                                            <td></td>
                                                            <td></td>
                                                            <td></td>
                                                            <td class="text-center"></td>
                                                            
                                                           
                                                        </tr>
                                                        </table>
                                                    </FooterTemplate>--%>
                                        </asp:Repeater>


                                    </div>




                                </div>

                            </section>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12 ">
                            <br />
                            <span class="title-tools pull-right"></span>
                        </div>
                    </div>
                </div>

            </ContentTemplate>

            <Triggers>
                <asp:PostBackTrigger  ControlID="imgHelp"/>
            </Triggers>
        </asp:UpdatePanel>




    </section>

    <script type="text/javascript">


        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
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

        function ClientItemSelected(sender, e) {
            $get("<%=hfAutoItemId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>

