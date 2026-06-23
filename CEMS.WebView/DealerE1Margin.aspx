<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="DealerE1Margin.aspx.cs" Inherits="CEMS.WebView.DealerE1Margin" %>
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
    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>
    <%--    <asp:UpdatePanel ID="upTourLimit" runat="server">
        <ContentTemplate>--%>
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>



        <%--   <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblDealerE1Margin" runat="server" Text="Dealer E1 Margin" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>--%>

        <div class="wrapper">
            <!-- Dealer E1 Margin form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Dealer E1 Margin
                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                        </header>


                        <%-- <div class="Header">
                        <table class="table table-bordered table-striped">
                            <tr>
                                <div class="col-sm-12">
                                    <td>
                                        <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />

                                    </td>
                                </div>
                            </tr>

                        </table>
                    </div>--%>


                        <div class="panel-body collapse" id="collapseExample">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Dealer Name</label>
                                            <asp:TextBox class="TextBox" runat="server" ID="txtDealerName" AutoPostBack="true" CssClass="form-control" OnTextChanged="txtDealerName_TextChanged" />
                                            <cc1:AutoCompleteExtender ID="autoDealerName" runat="server" ServiceMethod="GetName"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtDealerName"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted"
                                                UseContextKey="true">
                                            </cc1:AutoCompleteExtender>
                                            <asp:RequiredFieldValidator ID="rfvDealerName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtDealerName" Text="**"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Customer Name</label>

                                            <asp:TextBox class="form-control" runat="server" ID="txtCustomerName" OnTextChanged="txtCustomerName_TextChanged" CssClass="form-control" />
                                            <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustomerName"
                                                UseContextKey="true"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtCustomerName" Text="**"></asp:RequiredFieldValidator>
                                            <%--<asp:DropDownList runat="server" ID="ddlCustomerName" OnTextChanged="ddlCustomerName_TextChanged" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfCustomerName" ValidationGroup="vgSubmit" runat="server" ControlToValidate="ddlCustomerName" Text="**"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>E1 Margin %</label>
                                            <asp:TextBox class="TextBox" runat="server" ID="txtE1MarginPercentage" CssClass="form-control" />
                                            <asp:RequiredFieldValidator ID="rfMarginPercentage" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtE1MarginPercentage" Text="**"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">

                                            <label>Start Date</label>
                                            <asp:TextBox ID="txtStartDate" AutoPostBack="true" runat="server" CssClass="form-control" placeholder="StartDate"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="**"></asp:RequiredFieldValidator>
                                            <%--   <cc1:CalendarExtender ID="calInvDate" TargetControlID="txtStartDate" Format="dd/MM/yyyy" runat="server" />--%>
                                        </div>

                                    </div>

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>End Date</label>
                                            <asp:TextBox ID="txtEndDate" runat="server" AutoPostBack="true" CssClass="form-control" placeholder="EndDate"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="**"></asp:RequiredFieldValidator>
                                            <%-- <cc1:CalendarExtender ID="Calendarextender1" TargetControlID="txtEndDate" Format="dd/MM/yyyy" runat="server" />--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12 text-right">
                                        <div class="form-group">
                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                        </div>
                                    </div>
                                </div>
                                <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />--%>
                            </div>
                        </div>


                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Dealer E1 Margin List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <%--<div class="box-body table-responsive no-padding" align="center">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                            </div>--%>

                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvDealerE1Margin" OnRowCommand="gvDealerE1Margin_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                    <PagerStyle CssClass="gvPagerCss" />
                                    <Columns>
                                        <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                        <ItemTemplate>
                                            <div class="GridCheckBox">
                                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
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

                                        <asp:TemplateField HeaderText="Id" AccessibleHeaderText="Id" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblId" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name">
                                            <ItemTemplate>
                                                <%--<asp:HiddenField runat="server" ID="DealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'/>--%>
                                                <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="E1 Margin" AccessibleHeaderText="E1 Margin">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblE1Margin" Text='<%#DataBinder.Eval(Container.DataItem,"E1Margin") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Start date" AccessibleHeaderText="Start date">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStartdate" Text='<%#DataBinder.Eval(Container.DataItem,"Startdate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate") %>'></asp:Label>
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
                                                <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </section>
    <%--        </ContentTemplate>
    </asp:UpdatePanel>--%>


    <%--    <script type="text/javascript">
 
        $(document).ready(function () {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });



        //function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerE1Margin').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        //}

       
        //$(function () {
       

            //if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
            //    $("#divDealerE1Margin").show();

            //    $("#btnAdd").val("Cancel");
            //}

            //else {
            //    $("#divDealerE1Margin").hide();

            //}
        //});



        //$(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvDealerE1Margin").dataTable();

            $('#gvDealerE1Margin').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });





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

        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });


  </script>--%>


    <script type="text/javascript">



        $(document).ready(function () {

            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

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




            $(function () {
                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvDealerE1Margin").dataTable();
                $('#gvBasicSalesPrice').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerE1Margin').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>


</asp:Content>
