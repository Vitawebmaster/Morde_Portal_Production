<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleUsed_SampleReqForSE.aspx.cs" Inherits="CEMS.WebView.SampleUsed_SampleReqForSE" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="script" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:HiddenField runat="server" ID="hfchkEdit" />

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">


                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <div class="col-md-1 pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                    <div class="col-md-1 pull-right">


                                        <%--                                        <asp:Button Text="Home" ID="btnHome" CssClass="btn btn-primary" ValidationGroup="false" runat="server" />--%>
                                    </div>
                                    <br />


                                </header>


                                <div class="panel-body">
                                    <div role="form" class="forms-title">


                                        <div class="row">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Total Remaining Samples </label>
                                                    <asp:Label ID="lblNoofSamples" runat="server" class="form-control"></asp:Label>

                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label class="control-label">Sample Size (gm)</label>
                                                    <asp:Label ID="txtSamplesize" runat="server" CssClass="form-control"></asp:Label>


                                                </div>
                                            </div>




                                        </div>

                                        <div class="row">


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label class="control-label">Customer Name/Market Name</label>
                                                    <asp:TextBox ID="txtCustomername" runat="server" AutoPostBack="true" OnTextChanged="txtCustomername_TextChanged" CssClass="form-control" onkeydown="return (event.keyCode!=13);"></asp:TextBox>

                                                    <cc1:AutoCompleteExtender ID="autoCustomerName"  runat="server" ServiceMethod="GetCustomers"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtCustomername"
                                                        UseContextKey="true"
                                                        OnClientItemSelected="ClientItemSelected"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <asp:HiddenField ID="hfCustomerId" runat="server" />
                                                    <asp:RequiredFieldValidator ID="rfvcustomerName" runat="server" ControlToValidate="txtCustomername" Text="*"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>No of Samples</label>
                                                    <asp:TextBox ID="txtQty" AutoPostBack="true" Style='text-align: right' onkeypress="return ValDigit(this);" runat="server" class="form-control" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvQty" runat="server" ControlToValidate="txtQty" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>


                                            <div class="col-md-2">
                                                <br />
                                                <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" CssClass="btn btn-primary pull-right" onkeydown="return (event.keyCode!=13);" Text="+ Add" />

                                            </div>
                                        </div>





                                        <div class="row">

                                            <br />


                                        </div>

                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>


                    <section class="panel">
                        <header class="panel-heading">


                            <span class="title-tools pull-right">



                                <asp:Button runat="server" ID="btnSubmit" Visible="true" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />


                            </span>
                            <br />
                        </header>


                        <div class="row">
                            <div class="col-md-12">
                                <div class="panel-body">


                                    <div class="panel-body">
                                        <div class="adv-table">
                                            <div class="box-body table-responsive no-padding" align="left">
                                                <div class="chbSelAll">
                                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                </div>


                                                <asp:Repeater runat="server" ID="rptMyCart">
                                                    <HeaderTemplate>
                                                        <table class="table table-bordered table-striped">
                                                            <thead>
                                                                <tr>


                                                                    <th class="text-center">Customer Name</th>

                                                                    <th class="text-center">No of Samples</th>

                                                                    <th class="text-center">Delete</th>





                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tbody>
                                                            <tr>



                                                                <td>
                                                                    <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                    <div class="col-md-5">
                                                                        <br />

                                                                        <asp:Label ID="Label1" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>

                                                                    </div>
                                                                </td>



                                                                <td>
                                                                    <asp:Label ID="lblQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample","{0:n2}") %>'></asp:Label>

                                                                </td>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkDelete" CausesValidation="false" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' Text="Delete" runat="server"></asp:LinkButton>

                                                                </td>
                                                            </tr>

                                                        </tbody>

                                                    </ItemTemplate>


                                                </asp:Repeater>

                                            </div>

                                        </div>
                                    </div>






                                </div>
                            </div>
                        </div>
                    </section>




                </div>




            </section>

        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">

        $("#collapseExample").hide();


        $(document).ready(function () {


            $(".addNew").click(function () {

                $(".collapse").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("Add New");
                    $("#collapseExample").hide();
                }

            });



            $(function () {
                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvSampleSD").dataTable();
                $('#example2').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });
            $(function () {
                $(':text').bind('keydown', function (e) {

                    if (e.target.className != "searchtextbox") {
                        if (e.keyCode == 13) {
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
            $get("<%=hfCustomerId.ClientID %>").value = e.get_value();
          }



    </script>

</asp:Content>





