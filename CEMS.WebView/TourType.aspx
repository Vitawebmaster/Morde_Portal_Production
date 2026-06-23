<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="TourType.aspx.cs" Inherits="CEMS.WebView.TourType" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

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
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:HiddenField ID="hfTransportId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />


        <%--<%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>--%>
        <%-- <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField runat="server" ID="hfUserID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />

    <asp:HiddenField runat="server" ID="hfPassword" />
    <asp:HiddenField runat="server" ID="ID" />

     <section class="content">
        <asp:HiddenField ID="hfTransportId" runat="server" />
        <asp:HiddenField runat="server" ID="HiddenField1" />--%>

        <%--  <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblTourType" runat="server" Text="TourType" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>

        --%>
        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Tour Type
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                                --%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>

                            </span>
                        </header>

                        <%-- <div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click"/>
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                &nbsp;
                                    
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                        </div>
                    </div>--%>
                        <%--    <div class="container_order" id="divTourType">--%>
                        <%--  <div class="box-body">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">--%>
                        <%--  <asp:UpdatePanel runat="server">
                            <ContentTemplate>--%>
                        <div class="panel-body collapse" id="collapseExample">
                            <form role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>TourType</label>
                                            <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtTourType" CssClass="form-control" />
                                            <asp:RequiredFieldValidator ID="rfvTourType" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtTourType" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>TourDescription</label>
                                            <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtTourDescription" TextMode="MultiLine" />
                                            <asp:RequiredFieldValidator ID="rfvTourDescription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtTourDescription" Text="*" ForeColor="Red">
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
                                <asp:Button ID="btnSubmit" runat="server" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            </form>
                        </div>
                        <%-- </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Tour Type List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">
                                <%--<div class="display table table-striped" align="center">--%>
                                <%--<div class="chbSelAll">
                                         <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                     </div>--%>
                                <%--   <div class="box-body table-responsive no-padding" align="center">
               
                 <div class="chbSelAll">
                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                </div>--%>

                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvCpcCust" OnRowCommand="gvCpcCust_RowCommand1" AutoGenerateColumns="false" UseAccessibleHeader="true">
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
                                        <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>


                                        <asp:TemplateField HeaderText="TourTypeID" AccessibleHeaderText="TourTypeID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Tour Type" AccessibleHeaderText="Tour Type">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"TourType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Tour Descriptionn" AccessibleHeaderText="Tour Description">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblTourDescription" Text='<%#DataBinder.Eval(Container.DataItem,"TourDescription") %>'></asp:Label>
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
                                <%--</div>--%>
                            </div>
                        </div>

                    </section>
                </div>
            </div>

        </div>
    </section>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>


    <script type="text/javascript">
        //$("#divTourType").hide();


        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divTourType").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divTourType").hide();
        //    }

        //});


        //$("#divTourType").hide();
        //$(function () {

        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divTourType").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divTourType").hide();

        //    }
        //});


        //        $("#divTourType").hide();
        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divTourType").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divTourType").hide();
        //    }

        //});

        //function selectall(chk) {
        //    $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
        //        if (this != chk) {
        //            this.checked = chk.checked;
        //        }
        //    });
        //}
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

                $("#ctl00_ContentPlaceHolder1_gvTourType").dataTable();

                $('#gvTourType').dataTable({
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



    </script>
</asp:Content>



