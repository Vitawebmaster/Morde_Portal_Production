<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="StockMovementMaster.aspx.cs" Inherits="CEMS.WebView.StockMovementMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="content" style="overflow-x: scroll">

        <asp:ScriptManager runat="server" />
        <asp:HiddenField ID="hfStockUOMID" runat="server" />
        <asp:HiddenField ID="hfItemID" runat="server" />
        <asp:HiddenField ID="hfWHID" runat="server" />

        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>

                <div class="wrapper">
                    <!-- Dealer replenisment form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Stock Movement
                                      
                                    <asp:Button Text="Home" runat="server" CssClass="btn btn-new addNew pull-right" ID="btnBack" OnClick="btnBack_Click" />
                                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" />
                                </header>


                                <div class="panel-body">

                                    <div role="form" class="forms-title">

                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">

                                                    <label>From Warehouse Name </label>
                                                    <asp:DropDownList ID="ddlFromWH" runat="server" OnSelectedIndexChanged="ddlFromWH_SelectedIndexChanged" InitialValue="Select" ValidationGroup="vgSubmit" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                                    <%--<asp:RequiredFieldValidator ID="rfvFromWH" runat="server" ControlToValidate="ddlFromWH" Text="*" ValidationGroup="btnSubmit"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>To Warehouse Name </label>
                                                    <asp:DropDownList ID="ddlToWHName" runat="server" CssClass="form-control" ValidationGroup="vgSubmit"></asp:DropDownList>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldddlToWHName" runat="server" ControlToValidate="ddlToWHName" Text="*" ValidationGroup="btnSubmit"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-md-1 pull-right">
                                          <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                              <ProgressTemplate>

                                                  <img src="Images/ajax-loader.gif" />

                                              </ProgressTemplate>
                                          </asp:UpdateProgress>
                                      </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-md-5">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <%-- <asp:DropDownList ID="ddlDesc" runat="server" OnSelectedIndexChanged="ddlDesc_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>--%>
                                                    <asp:TextBox AutoPostBack="true" runat="server" ID="txtDesc" PlaceHolder="Description"
                                                         OnTextChanged="txtDesc_TextChanged" ValidationGroup="vgSubmit" CssClass="form-control" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoDescription" runat="server" ServiceMethod="GetDescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDesc"
                                                        UseContextKey="true"
                                                        OnClientItemSelected="ClientItemSelected"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                                    <asp:HiddenField ID="hfAutoItemId" runat="server" />

                                                    <asp:RequiredFieldValidator ID="RequiredFieldtxtDesc" runat="server" ControlToValidate="txtDesc" Text="*" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <%--     <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Material Code</label>
                                            <asp:TextBox ID="txtItemNo" Enabled="false" runat="server" PlaceHolder="Material Code" class="form-control" onkeydown="return (event.keyCode!=13);" ValidationGroup="btnSubmit"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldtxtItemNo" runat="server" ControlToValidate="txtItemNo" Text="*" ValidationGroup="btnSubmit"></asp:RequiredFieldValidator>
                                          
                                        </div>
                                    </div>--%>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Stock (Kg)</label>
                                                    <asp:TextBox ID="txtStock" runat="server" PlaceHolder="Stock" class="form-control" Enabled="false" onkeydown="return (event.keyCode!=13);" ValidationGroup="btnSubmit"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldtxtStock" runat="server" ControlToValidate="txtStock" Text="*" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                            <%--        <div class="col-md-4">
                                        <div class="form-group">
                                            <label>UOM</label>
                                            <asp:TextBox ID="txtUOM" runat="server" class="form-control" PlaceHolder="UOM" Enabled="false" onkeydown="return (event.keyCode!=13);" ValidationGroup="btnSubmit"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldtxtUOM" runat="server" ControlToValidate="txtUOM" Text="*"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>--%>
                                        </div>
                                        <%-- </td>

                                                </tr>
                                                <tr>
                                                    <td>--%>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Qty to move (Kg)</label>
                                                    <asp:TextBox ID="txtQty" runat="server" PlaceHolder="Qty" class="form-control" onkeydown="return (event.keyCode!=13);" ValidationGroup="vgSubmit" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldtxtQty" runat="server" ControlToValidate="txtQty" Text="*" ValidationGroup="vgSubmit" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                                    <%--<asp:CompareValidator runat="server" ID="cmpNumbers" SetFocusOnError="true" ControlToValidate="txtQty" ValidationGroup="vgSubmit" ControlToCompare="txtStock" Operator="LessThanEqual" Type="Integer" ErrorMessage="Sorry Quantity is Greter than Stock!" />--%>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                            </div>
                                            <%-- </td>
                                                    <td>--%>
                                            <div class="col-md-4">
                                            </div>
                                        </div>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                        <%--</td>
                                                    <td></td>
                                                </tr>
                                            </table>
                                            </div>
                                           </div>--%>
                                    </div>

                                    <%--   </ContentTemplate>
                                    </asp:UpdatePanel>
                                    --%>
                                    <%--</div>--%>

                                    <%-- <br />
                                <hr />--%>
                                    <%--</div>--%>

                                    <%--</div>--%>
                                    <%--</div>--%>

                                    <%--</div>--%>

                                    <%--</div>--%>
                                    <%-- </div>--%>

                                    <%--</div>--%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
    <script>

      <%--  function ClientItemSelected(sender, e) {
            $get("<%=hfAutoItemId.ClientID %>").value = e.get_value();
          }--%>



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
