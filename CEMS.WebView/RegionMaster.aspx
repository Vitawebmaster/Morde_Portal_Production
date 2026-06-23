<%@ Page Language="C#" AutoEventWireup="true" Inherits="RegionMaster" MasterPageFile="~/CEMS.master" Title="Region Master" CodeBehind="RegionMaster.aspx.cs" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>

    <style type="text/css">
        .auto-style1 {
            height: 39px;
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
    <%--<link href="../css/datatables/dataTables.bootstrap.css" rel="stylesheet" type="text/css" />
    <script src="../js/plugins/datatables/jquery.dataTables.js" type="text/javascript"></script>
    <script src="../js/plugins/datatables/dataTables.bootstrap.js" type="text/javascript"></script>--%>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<section class="content">--%>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">

                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <asp:HiddenField runat="server" ID="hfRegionID" />
                            <asp:HiddenField runat="server" ID="hfchkEdit" />
                            <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                        </span>
                        <br />
                    </header>




                    <%-- <div class="container_order" id="divRegion">--%>
                    <div class="panel-body collapse" id="collapseExample">
                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                            <ContentTemplate>
                                <%-- <div class="box-body">--%>
                                <div role="form" class="forms-title">
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Region</label>
                                                <asp:TextBox ID="txtRegionName" class="form-control" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtRegionName"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                    </div>


                </div>
            </div>
        </div>




        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                            <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                        </span>
                        <br />
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                            </div>

                            <asp:GridView runat="server" Width="100%" CssClass="table table-striped table-bordered" ID="gvRegion" AutoGenerateColumns="false" OnRowCommand="gvRegion_RowCommand" OnRowEditing="gvRegion_RowEditing" UseAccessibleHeader="true" OnSorting="gvRegion_Sorting">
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



                                    <asp:TemplateField HeaderText="Region ID" SortExpression="RegionID" AccessibleHeaderText="Region ID">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblRegionID" Text='<%#DataBinder.Eval(Container.DataItem,"RegionID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Region" SortExpression="RegionName" AccessibleHeaderText="Region">

                                        <ItemTemplate>

                                            <asp:Label runat="server" ID="lblRegionName" Text='<%#DataBinder.Eval(Container.DataItem,"RegionName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Status" SortExpression="IsActive" AccessibleHeaderText="Status">

                                        <ItemTemplate>

                                            <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                        <ItemTemplate>
                                            <%--<asp:ImageButton ID="lnkEdit" CommandName="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' class="fa fa-edit" runat="server" />--%>
                                            <asp:LinkButton ID="lnkEdit" CommandName="Edit" Text="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' runat="server"></asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>


                    <br />



                </div>
            </div>
        </div>
    </div>

    <%-- <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvRegion').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        $("#collapseExample").hide();

        $(document).ready(function () {

            $("#ctl00_ContentPlaceHolder1_gvRegion").dataTable();
            //$("#example1").dataTable();
            $('#gvCustomer').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });

            $(".addNew").click(function () {

                $(".panel-body collapse").stop().slideToggle();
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
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvCity").dataTable();
                //$("#example1").dataTable();
                $('#gvCity').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvRegion').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>

</asp:Content>

