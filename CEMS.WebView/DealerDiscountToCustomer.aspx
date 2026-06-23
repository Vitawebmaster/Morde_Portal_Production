<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerDiscountToCustomer.aspx.cs" Inherits="CEMS.WebView.DealerDiscountToCustomer" %>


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
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:HiddenField runat="server" ID="hfDiscountID" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <asp:HiddenField runat="server" ID="hfItemID" />
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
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
                                    Dealer Discount Matrix
                            <span class="title-tools pull-right">
                                <div class="col-md-1 ">
                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                        <ProgressTemplate>

                                            <img src="Images/ajax-loader.gif" />

                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </div>
                             


                            </span>
                                </header>

                                <asp:TextBox runat="server" ID="txtDiscountId" Text="0" Visible="false" />
                                <div class="panel-body">
                                    <div role="form" class="forms-title">
                                 
                                                   <div class="row">
                                                    <div class="col-md-2 hidden">
                                                        <div class="form-group">
                                                            <label>Assign To</label>
                                                            <asp:DropDownList runat="server" ID="ddlAssignTo" AutoPostBack="true"  class="form-control"></asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="rfvAssignTo" ErrorMessage="*" ControlToValidate="ddlAssignTo" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>





                                                    <div class="col-md-3 hidden">
                                                        <div class="form-group">
                                                            <label>Segment1</label>
                                                            <asp:DropDownList runat="server" ID="ddlSegment1" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>

                                                    <div class="col-md-2 hidden">
                                                        <div class="form-group">
                                                            <label>Segment2</label>
                                                            <asp:DropDownList runat="server" ID="ddlSegment2" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 hidden">
                                                        <div class="form-group">
                                                            <label>CPC Group</label>
                                                            <asp:DropDownList runat="server" ID="ddlCPCGroup" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Customer Name</label>
                                                            <div class="Validator">
                                                                <cc1:AutoCompleteExtender ID="autoCustomerName"  runat="server" ServiceMethod="GetCustomers"
                                                                    MinimumPrefixLength="1"
                                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                                    TargetControlID="txtCustName"
                                                                    UseContextKey="true"
                                                                    OnClientItemSelected="ClientItemSelected"
                                                                    CompletionListCssClass="completionList"
                                                                    CompletionListItemCssClass="listItem"
                                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                                </cc1:AutoCompleteExtender>
                                                                <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                            </div>
                                                            <asp:TextBox CssClass="form-control" Height="40px" PlaceHolder="Customer Name" OnTextChanged="txtCustName_TextChanged" AutoPostBack="true" ID="txtCustName"  runat="server" />
                                                            <asp:RequiredFieldValidator ErrorMessage="Please Select Customer" SetFocusOnError="true" ForeColor="Red" ControlToValidate="txtCustName" runat="server" />

                                                        </div>
                                                    </div>
                                                </div>


                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <div class="form-group">
                                                            <label>Discount Name</label>
                                                            <asp:TextBox ID="txtDiscountName" runat="server" class="form-control" placeholder="Discount Name"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfvDiscountName" ErrorMessage="*" ControlToValidate="txtDiscountName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                </div>

                                                <br />
                                                <div class="row">
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Discount Type</label>
                                                            <asp:DropDownList runat="server" ID="ddlDiscountType" class="form-control"></asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="rfvDiscountType" ErrorMessage="*" ControlToValidate="ddlDiscountType" runat="server" ValidationGroup="vgSubmit" InitialValue="0"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>




                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Discount Value</label>
                                                            <asp:TextBox ID="txtDiscountValue" runat="server" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" class="form-control" placeholder="Discount Value"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfvDiscountValue" ErrorMessage="*" ControlToValidate="txtDiscountValue" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-1"></div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>Start Date</label>

                                                            <asp:TextBox ID="txtStartdate" runat="server" class="form-control"></asp:TextBox>
                                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ErrorMessage="*" ControlToValidate="txtStartdate" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>

                                                        </div>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="form-group">
                                                            <label>End Date</label>

                                                            <asp:TextBox ID="txtEndDate" runat="server" class="form-control"></asp:TextBox>
                                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="*" ControlToValidate="txtEndDate" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>

                                                        </div>
                                                    </div>
                                                </div>
                                             
                                       



                                        <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right"  />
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

        };
        $("#collapseExample").hide();

        function ClientItemSelected(sender, e) {
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
        }
        $(document).ready(function () {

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





            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDealerDiscount").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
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
