<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="TourLimits.aspx.cs" Inherits="CEMS.WebView.TourLimits" %>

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
    <%--  <meta http-equiv="refresh" content="30">---%>

    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:HiddenField ID="hfId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <%-- <asp:HiddenField runat="server" ID="hfUserID" />--%>
        <%-- <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">
                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblTourLimit" runat="server" Text="Tour Limit" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>--%>
        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Tour Limit
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                                --%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>



                            </span>
                        </header>
                        <%-- <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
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
                        <%--   <div class="container_order" id="divTransportType">--%>
                        <%--<asp:UpdatePanel ID="upTourLimit" runat="server">
                            <ContentTemplate>--%>
                        <div class="panel-body collapse" id="collapseExample">
                            <form role="form" class="forms-title">
                                <%-- <div class="box-body">
                                    <div class="col-lg-12">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Designation</label>
                                                <asp:DropDownList ID="ddlDesignation" Class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvDesignation" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlDesignation"  InitialValue="Select" Text="Select the Designation" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                            </div>
                                        </div>--%>
                                <div class="row">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Designation</label>
                                                    <asp:DropDownList ID="ddlDesignation" Class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlDesignation" InitialValue="Select" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtDescription" Class="form-control" Enabled="false" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDescription" InitialValue="Select" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <%-- <div class="col-sm-4">
                                            <div class="form-group">--%>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>TourType</label>
                                            <asp:DropDownList ID="ddlTourType" Class="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvTourType" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlTourType" InitialValue="Select" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                            <%-- <asp:RequiredFieldValidator ID="rfvTourType" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlTourType" InitialValue="Select" Text="Select the Tour Type" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>TransportType</label>
                                            <asp:DropDownList ID="ddlTransportType" Class="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvTransportType" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlTransportType" InitialValue="Select" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Mode Of Transport</label>
                                            <asp:DropDownList ID="ddlModeOfTransport" Class="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvModeOfTransport" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlModeOfTransport" InitialValue="Select" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>


                                    <%--  <div class="col-sm-4">
                                            <div class="form-group">--%>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>DailyLimit</label>
                                            <asp:TextBox ID="txtDailyLimit" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" Class="form-control" MaxLength="100" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvDailyLimit" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDailyLimit" Text="*" ForeColor="Red">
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
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            </form>
                        </div>
                        <%--</ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Tour Limit List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">
                                <%--  <div class="display table table-striped" align="center">--%>
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>
                                <asp:GridView CssClass="table table-striped table-bordered" OnRowCommand="gvTourLimits_RowCommand" runat="server" ID="gvTourLimits" AutoGenerateColumns="false">
                                    <Columns>
                                        <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                 <itemtemplate>
                                                     <div class="icheck">
                                                         <div class="minimal-blue">
                                                             <div class="checkbox ">
                                                                 <asp:checkbox runat="server" id="chboxgrid" onclick="javascript:childclick(this);" />
                                                             </div>
                                                         </div>
                                                     </div>

                                                 </itemtemplate>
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



                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="DesignationID" AccessibleHeaderText="DesignationID">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="DesignationID" Text='<%#DataBinder.Eval(Container.DataItem,"DesignationID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfDesignationID" Value='<%#DataBinder.Eval(Container.DataItem,"Designations") %>'></asp:HiddenField>

                                                <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designations") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Tour Type" AccessibleHeaderText="Tour Type">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfID" Value='<%#DataBinder.Eval(Container.DataItem,"tourTypeID") %>'></asp:HiddenField>

                                                <asp:Label runat="server" ID="lblTourDescription" Text='<%#DataBinder.Eval(Container.DataItem,"TourDescription") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Transport Type" AccessibleHeaderText="Transport Type">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfTransportTypeID" Value='<%#DataBinder.Eval(Container.DataItem,"TransportTypeID") %>'></asp:HiddenField>

                                                <asp:Label runat="server" ID="lblTransportDes" Text='<%#DataBinder.Eval(Container.DataItem,"TransportDes") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Mode Of Transport" AccessibleHeaderText="Mode Of Transport">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfModeOfTransport" Value='<%#DataBinder.Eval(Container.DataItem,"ModeofTransportID") %>'></asp:HiddenField>

                                                <asp:Label runat="server" ID="lblModeOfTransport" Text='<%#DataBinder.Eval(Container.DataItem,"ModeOfTransport") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Daily Limit" AccessibleHeaderText="Daily Limit">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDailyLimit" Text='<%#DataBinder.Eval(Container.DataItem,"DailyLimit") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                            <ItemTemplate>

                                                <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                            <ItemTemplate>
                                               <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" AlternateText="Edit" runat="server" ImageUrl="~/images/icon-edit.png" />--%>
                                                 <asp:LinkButton ID="lnkEdit" CommandName="cmdEdit" Text="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' runat="server"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>




                                    </Columns>
                                </asp:GridView>
                                <%-- </div>--%>
                            </div>
                        </div>

                    </section>

                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">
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

        //$("#divTransportType").hide();
        //$(function () {

        //    
        //    $("#ctl00_ContentPlaceHolder1_txtDOB").datepick({ dateFormat: 'dd M yyyy' });


        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divTransportType").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divTransportType").hide();

        //    }
        //});
        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divTransportType").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divTransportType").hide();
        //    }

        //});

        //$(function () {


        //    $(".no-print").hide();
        //    $("#ctl00_ContentPlaceHolder1_gvTourLimits").dataTable();
        //    $('#gvUser').dataTable({
        //        "bPaginate": true,
        //        "bLengthChange": false,
        //        "bFilter": false,
        //        "bSort": true,
        //        "bInfo": true,
        //        "bAutoWidth": false
        //    });
        //});
        //$(document).ready(function () {

        //$("#collapseExample").hide();

        //$(document).ready(function () {

        //    $(".addNew").click(function () {

        //        $(".container_order").stop().slideToggle();
        //        if ($(this).val() == "New") {
        //            $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
        //            $(this).val("Cancel");
        //            $("#collapseExample").show();
        //        }
        //        else {
        //            $(this).val("New");
        //            $("#collapseExample").hide();
        //        }

        //    });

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

                $("#ctl00_ContentPlaceHolder1_gvTourLimits").dataTable();

                $('#gvTourLimits').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvTourLimits').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        //$(function () {
        //    $(".no-print").hide();

        //    $("#ctl00_ContentPlaceHolder1_gvTourLimits").dataTable();

        //    $('#gvTourLimits').dataTable({
        //        "bPaginate": true,
        //        "bLengthChange": false,
        //        "bFilter": false,
        //        "bSort": true,
        //        "bInfo": true,
        //        "bAutoWidth": false
        //    });
        //});

        //});


        //function selectall(chk) {
        //    $('#ctl00_ContentPlaceHolder1_gvTourLimits').find("input:checkbox").each(function () {
        //        if (this != chk) {
        //            this.checked = chk.checked;
        //        }
        //    });
        //}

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


