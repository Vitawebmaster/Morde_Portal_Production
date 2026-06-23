<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="LodgingType.aspx.cs" Inherits="CEMS.WebView.LodgingType" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
        <asp:ScriptManager ID="script1" runat="server"></asp:ScriptManager>
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:HiddenField ID="hfLodgingTypeId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />


        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Lodging Type
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                                --%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>

                            </span>
                        </header>


                        <div class="panel-body collapse" id="collapseExample">
                            <%--<form role="form" class="forms-title">--%>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Lodging Type</label>

                                        <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtLodgingType" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="rfvLodgingType" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtLodgingType" Text="*" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>


                            </div>

                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                            <%-- </form>--%>
                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Lodging List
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
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvLodingType" OnRowCommand="gvLodingType_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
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

                                            <asp:TemplateField HeaderText="LodgingTypeID " AccessibleHeaderText="LodgingTypeID">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLodgingTypeID" Text='<%#DataBinder.Eval(Container.DataItem,"LodgingTypeID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="LodgingType" AccessibleHeaderText="LodgingType">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"LodgingType") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="edit">

                                                <ItemTemplate>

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
        <%--</div>--%>
        <%--</div>--%>
    </section>

    <script type="text/javascript">
        //$("#divLodingType").hide();

        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divLodingType").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divLodingType").hide();
        //    }

        //});


        //$("#divLodingType").hide();
        //$(function () {





        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divLodingType").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divLodingType").hide();

        //    }
        //});








        //$("#divLodingType").hide();

        //$(".submit").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Submit") {
        //        $(this).val("Update");
        //        $("#divLodingType").show();
        //    }
        //    else {
        //        $(this).val("Submit");
        //        $("#divLodingType").hide();
        //    }

        //});


        //$("#divLodingType").hide();
        //$(function () {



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

                $("#ctl00_ContentPlaceHolder1_gvLodingType").dataTable();

                $('#gvLodingType').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });



            function selectall(chk) {
                $('#ctl00_ContentPlaceHolder1_gvTLodingType').find("input:checkbox").each(function () {
                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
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


        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvLodingType').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divLodingType").show();

        //        $("#btnSubmit").val("Submit");
        //    }

        //    else {
        //        $("#divLodingType").hide();

        //    }
        //});

    </script>
</asp:Content>
