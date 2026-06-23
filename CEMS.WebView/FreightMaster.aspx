<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="FreightMaster.aspx.cs" Inherits="CEMS.WebView.FreightMaster" %>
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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div align="center">
            <header class="panel-heading">
                <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
            <asp:UpdatePanel runat="server" ID="upBasicPrice">
                <ContentTemplate>
                    <!-- Dealer replenisment form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Freight Master
                            <span class="title-tools pull-right">
                                <asp:Button ID="btnBACK" Text=" Back " OnClick="btnBack_Click" CssClass="btn btn-primary" runat="server" />
                            </span>


                                    <span></span>
                                </header>
                                <div class="panel-body ">
                                    <form role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Material Code</label>
                                                    <asp:TextBox ID="txtMaterialCode" OnTextChanged="txtMaterialCode_TextChanged" AutoPostBack="true" runat="server" class="form-control" placeholder="Material Code"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetItems"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtMaterialCode"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Dealer</label>
                                                    <%--  <asp:TextBox ID="txtDealer" runat="server" class="form-control" placeholder="Dealer"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="ddlDealerName" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvDealerName" ValidationGroup="vgSubmit" InitialValue="Select" runat="server" ControlToValidate="ddlDealerName" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Price Group</label>
                                                    <%--<asp:TextBox runat="server" ID="txtPriceGroup" class="form-control" placeholder="PriceGroup"></asp:TextBox>--%>
                                                    <asp:DropDownList ID="ddlPriceGroup" runat="server" class="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvPriceGroup" ValidationGroup="vgSubmit" InitialValue="0" runat="server" ControlToValidate="ddlPriceGroup" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <%--<asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Sales Organization"></asp:TextBox>--%>
                                                    <asp:DropDownList runat="server" ID="ddlState" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" InitialValue="Select" runat="server" ControlToValidate="ddlState" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>City</label>
                                                    <%--<asp:TextBox runat="server" ID="txtCity" class="form-control" placeholder="City"></asp:TextBox>--%>
                                                    <asp:DropDownList runat="server" ID="ddlCity" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" InitialValue="0" runat="server" ControlToValidate="ddlCity" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Freight</label>

                                                    <asp:TextBox runat="server" ID="txtFreight" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" class="form-control" placeholder="Freight"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvFreight" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtFreight" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>BaseUOM</label>
                                                    <%--<asp:TextBox ID="TextBox1" runat="server" class="form-control" placeholder="Sales Organization"></asp:TextBox>--%>
                                                    <asp:DropDownList runat="server" ID="ddlBaseUOM" class="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvBaseUOM1" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlBaseUOM" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Currency</label>
                                                    <asp:TextBox runat="server" Text="INR" Enabled="false" ID="txtCurrency" class="form-control" placeholder="Currency"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCurrency" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCurrency" Text="*"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Start Date</label>
                                                    <asp:TextBox runat="server" ID="txtStartDate" class="form-control" placeholder="StartDate"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <asp:TextBox runat="server" ID="txtEndDate" class="form-control" placeholder="EndDate"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>

                                        <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-primary pull-right" />
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>

    </section>
    <script type="text/javascript">

        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvMRP").dataTable();
            $('#gvTempSOGrid').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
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

    </script>
</asp:Content>

