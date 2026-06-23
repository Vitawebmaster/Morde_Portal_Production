<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="MonthlyEntitlements.aspx.cs" Inherits="CEMS.WebView.MonthlyEntitlements" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField ID="hfMonthlyId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Monthly Entitlements
                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                                --%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="Button1"><i class="fa fa-plus"></i>Add New</button>


                            </span>
                        </header>


                        <%-- <asp:UpdatePanel runat="server">
                            <ContentTemplate>--%>
                        <div class="panel-body collapse" id="collapseExample">
                            <form role="form" class="forms-title">

                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Type</label>

                                            <asp:TextBox class="TextBox" runat="server" MaxLength="100" ID="txtType" CssClass="form-control" />
                                            <asp:RequiredFieldValidator ID="rfvtxtType" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtType" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Description</label>

                                            <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />
                                            <asp:RequiredFieldValidator ID="rfvDescription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDescription" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <%--<div class="col-sm-2">
                                            <div class="form-group">
                                                <br />
                                                <br />

                                            </div>
                                        </div>--%>
                                </div>
                                <asp:Button runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" />
                            </form>

                        </div>
                        <%--  </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>

                </div>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Monthly Entitlements List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView CssClass="table table-striped table-bordered" runat="server" ID="gvMonthlyEntitlements" OnRowCommand="gvMonthlyEntitlements_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">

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
                                            <%--                                            <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>


                                            <asp:TemplateField HeaderText="Monthly Entitlements ID" AccessibleHeaderText="Monthly Entitlements ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMonthlyEntitlementsID" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlementsID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Monthly Entitlements Type" AccessibleHeaderText="Monthly Entitlements Type">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMonthlyEntitlementsType" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlementsType") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMonthlyEntitlementsDes" Text='<%#DataBinder.Eval(Container.DataItem,"MonthlyEntitlementsDes") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                <ItemTemplate>

                                                    <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                 <asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" Text="Edit" runat="server" />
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
    </section>

    <script type="text/javascript">


        //$(function () {
        //    //

        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divMonthlyEntitlements").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divMonthlyEntitlements").hide();

        //    }
        //});



        //$(function () {
        //    $(".no-print").hide();

        //    $("#ctl00_ContentPlaceHolder1_gvMonthlyEntitlements").dataTable();

        //    $('#gvMonthlyEntitlements').dataTable({
        //        "bPaginate": true,
        //        "bLengthChange": false,
        //        "bFilter": false,
        //        "bSort": true,
        //        "bInfo": true,
        //        "bAutoWidth": false
        //    });
        //});


        $("#collapseExample").hide();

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


            $(function () {
                $(".no-print").hide();

                $("#ctl00_ContentPlaceHolder1_gvMonthlyEntitlements").dataTable();

                $('#gvCityType').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvMonthlyEntitlements').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        //$("#divMonthlyEntitlements").hide();
        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divMonthlyEntitlements").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divMonthlyEntitlements").hide();
        //    }

        //});


        //function selectall(chk) {
        //    $('#ctl00_ContentPlaceHolder1_gvMonthlyEntitlements').find("input:checkbox").each(function () {
        //        if (this != chk) {
        //            this.checked = chk.checked;
        //        }
        //    });
        //}

    </script>
</asp:Content>

