<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestForSalesEmployee.aspx.cs" Inherits="CEMS.WebView.SampleRequestForSalesEmployee" %>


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
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>
    <asp:HiddenField runat="server" ID="hfchkEdit" />
     <asp:HiddenField runat="server" ID="hfitemid" />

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


                                        <asp:Button Text="Home" ID="btnHome" CssClass="btn btn-primary" OnClick="btnBack_Click" ValidationGroup="false" runat="server" />
                                    </div>
                                    <br />


                                </header>


                                <div class="panel-body">
                                    <div role="form" class="forms-title">



                                        <div class="row">


                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <%--    <label>WareHouse Name </label>--%>
                                                    <asp:DropDownList ID="ddlWHName" runat="server" class="form-control" Visible="false" onkeydown="return (event.keyCode!=13);" AutoPostBack="true" OnSelectedIndexChanged="ddlWHName_SelectedIndexChanged"></asp:DropDownList>
                                                    <asp:DropDownList ID="ddlstatus" runat="server" onkeydown="return (event.keyCode!=13);" class="form-control" Visible="false"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-md-5">
                                                <div class="form-group">
                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">

                                                    <h5 class="pull-right">Date:
                                                   <asp:Label ID="txtRequestDate" OnLoad="txtRequestDate_Load" runat="server" onkeydown="return (event.keyCode!=13);"></asp:Label><%--</strong><--%></h5>

                                                </div>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-4 hidden">
                                                <div class="form-group">
                                                    <label>Dealer Name</label>
                                                    <asp:DropDownList ID="ddlDealerName" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtdesc" runat="server" onkeydown="return (event.keyCode!=13);" PlaceHolder="Description" class="form-control" OnTextChanged="txtdesc_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    <%--<asp:DropDownList ID="ddlDesc" CssClass="form-control" runat="server" OnTextChanged="ddlDesc_TextChanged" AutoPostBack="true"></asp:DropDownList>--%>
                                                    <div class="Validator">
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
                                                        <asp:RequiredFieldValidator ID="rfvDesc" runat="server" ControlToValidate="txtdesc"></asp:RequiredFieldValidator>
                                                    </div>


                                                </div>
                                            </div>

                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label class="control-label">Customer Name/Market Name</label>
                                                    <asp:TextBox ID="txtCustomername" runat="server" CssClass="form-control" PlaceHolder="Customer Name/Market Name" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvcustomerName" runat="server" ControlToValidate="txtCustomername" Text="*"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label class="control-label">Sample Size(gm)</label>
                                                    <asp:TextBox ID="txtSamplesize" runat="server" Style='text-align: right' onkeypress="return ValDigit(this);" AutoPostBack="true" OnTextChanged="txtSamplesize_TextChanged" CssClass="form-control" PlaceHolder="Sample Size" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvSamplesize" runat="server" ControlToValidate="txtSamplesize" Text="*"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>No of Samples</label>
                                                    <asp:TextBox ID="txtQty" OnTextChanged="txtNoofSamples_TextChanged" AutoPostBack="true" Style='text-align: right' onkeypress="return ValDigit(this);" runat="server" class="form-control" PlaceHolder="Quantity" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvQty" runat="server" ControlToValidate="txtQty" Text="*"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>Sample Qty (Kg)</label>
                                                    <asp:TextBox ID="txtSampleQty" runat="server" CssClass="form-control" Enabled="false" onkeypress="return ValDigit(this);" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <asp:TextBox ID="txtItemNo" runat="server" class="form-control" Visible="false" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label class="control-label">Comment</label>
                                                    <asp:TextBox ID="txtDistributoreComment" runat="server" CssClass="form-control" PlaceHolder="Comment" onkeydown="return (event.keyCode!=13);" TextMode="MultiLine"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvComment" runat="server" ControlToValidate="txtDistributoreComment" Text="*"></asp:RequiredFieldValidator>

                                                </div>
                                            </div>
                                            <br />
                                            <div class="col-md-2">

                                                <asp:Button ID="btnCreateRequest" runat="server" CssClass="btn btn-primary pull-right " onkeydown="return (event.keyCode!=13);" OnClick="btnCreateRequest_Click" Text="+ Add Item" />

                                            </div>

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
                                            <div class="box-body table-responsive no-padding" align="center">
                                                <div class="chbSelAll">
                                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                </div>


                                                <asp:Repeater runat="server" ID="rptMyCart" OnItemCommand="rptMyCart_ItemCommand">
                                                    <HeaderTemplate>
                                                        <table class="table table-bordered table-striped">
                                                            <thead>
                                                                <tr>

                                                                    <th class="text-left">Description</th>
                                                                    <th class="text-center">Customer Name</th>
                                                                    <th class="text-center">Sample Size</th>
                                                                    <th class="text-center">No of Samples</th>
                                                                    <th class="text-center">Sample Qty</th>
                                                                    <th class="text-center">Request Date</th>
                                                                    <th class="text-center">Comment</th>
                                                                    <th class="text-center">Status</th>

                                                                </tr>
                                                            </thead>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <tbody>
                                                            <tr>


                                                                <td>
                                                                    <%-- <div class="col-md-8" style="text-align:left">--%>
                                                                    <div class="row">
                                                                        <div class="col-md-10">

                                                                            <strong>
                                                                                <%# DataBinder.Eval(Container.DataItem, "Description") %>
                                                                                <%--<asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>--%>
                                                                                    
                                                                            </strong>

                                                                            <br />

                                                                        </div>

                                                                        <div class="col-md-5">
                                                                            <br />
                                                                            <%--  <asp:LinkButton ID="lnkEdit" CommandName="Edit" Text="Edit" runat="server"></asp:LinkButton>--%>



                                                                            <asp:Label ID="Label1" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                            <asp:LinkButton ID="lnkDelete" CausesValidation="false" CommandName="Delete" CommandArgument='<%# Eval("ID") %>' Text="Delete" runat="server"></asp:LinkButton>
                                                                        </div>




                                                                    </div>

                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblBaseUnit" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUnit") %>'></asp:Label>
                                                                    <asp:Label ID="lblSampleSize" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleSize" ,"{0:n2}") %>'></asp:Label>
                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample","{0:n2}") %>'></asp:Label>

                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblUOM" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOM") %>'></asp:Label>
                                                                    <asp:Label ID="lblSampleQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty" ,"{0:n2}") %>'></asp:Label>
                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblDistributoreComment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistributoreComment") %>'></asp:Label>
                                                                </td>

                                                                <td>
                                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                </td>


                                                            </tr>

                                                        </tbody>

                                                    </ItemTemplate>


                                                </asp:Repeater>
                                                <%--<asp:Button runat="server" ID="btnSubmit" Visible="true" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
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

         function ClientItemSelected(sender, e) {
            $get("<%=hfitemid.ClientID %>").value = e.get_value();
        }
        $("#collapseExample").hide();

        

        $(document).ready(function () {


            //$(".addNew").click(function () {

            //    $(".container_order").stop().slideToggle();
            //    if ($(this).val() == "New") {
            //        //$("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
            //        $(this).val("Cancel");
            //        $("#collapseExample").show();
            //    }
            //    else {
            //        $(this).val("New");
            //        $("#collapseExample").hide();
            //    }

            //});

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




    </script>

</asp:Content>




