<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="WareHouseMaster" CodeBehind="WareHouseMaster.aspx.cs" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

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


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
         <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
    <div class="wrapper" style="overflow-x:scroll">
        
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <%-- <section class="content">--%>

                            <%-- <div class="row" style="margin: 0; padding: 0;">--%>
                            <%--<div class="box box-primary">
                <div class="box-header">
                    <div class="col-sm-12">--%>
                            <header class="panel-heading">

                                <span class="tools pull-right">
                                    <%--<div class="box box-primary">--%>
                                    <%-- <div class="box-footer col-sm-2">--%>
                                    <%--<input type="button" value="Add New" id="btnAdd" class="btn btn-new" />--%>
                                    <%--<input type="button" value="Add New" id="btnAdd" class="btn btn-new fa fa-plus addNew" />--%>
                                    <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                                    <asp:Button Text="Download Excel" runat="server" ID="btnDownloadExcel" Visible="false" OnClick="btnDownloadExcel_Click" CssClass="btn btn-primary" />
                                    <%-- </div>--%>

                                    <%--<div class="box-footer col-sm-2">--%>

                                    <%--</div>--%>
                                    <%--<div class="box-footer col-sm-2">--%>

                                    <%--</div>
                        <div class="box-footer col-sm-2">--%>

                                    <%--</div>
                        <div class="box-footer col-sm-2">--%>

                                    <%-- </div>--%>
                                    <%--<div class="box-footer col-sm-2">
                            &nbsp;
                                    
                        </div>--%>
                                    <%--<div class="form-group">
                            &nbsp;
                                       
                        </div>--%>
                                    <%--<div class="form-group">
                            &nbsp;
                                       
                        </div>--%>
                                    <%--</div>--%>
                                    <%--<div class="box-header">
                            <h3 class="box-title">WareHouse Master</h3>
                        </div>--%>
                                </span>
                                <br />
                            </header>

                            <%--</div></div></div>--%>

                            <div class="panel-body " id="divUser">
                                <%--<div class="container_order" id="divWarehouse">--%>


                                <div class="col-lg-12">
                                    <!-- Bill to Start -->


                                    <asp:HiddenField ID="hfWarehouseNo" runat="server" />
                                    <asp:HiddenField ID="hfDealerID" runat="server" />
                                    <asp:HiddenField ID="hfStateID" runat="server" />
                                    <asp:HiddenField ID="hfDistrictID" runat="server" />
                                    <asp:HiddenField runat="server" ID="hfchkEdit" />

                                </div>
                                <%--<div class="box-body">--%>

                                <div role="form" class="forms-title">
                                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                        <ContentTemplate>
                                    <div class="row">
                                        <%--<div class="col-lg-12">--%>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Dealer Name</label>
                                                <asp:DropDownList ID="ddlDealerName" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlDealerName"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Warehouse Name</label>
                                                <asp:TextBox ID="txtwarehouseName" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtwarehouseName"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Warehouse Address</label>
                                                <asp:TextBox ID="txtWarehouseAddress" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtWarehouseAddress"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>
                                        <%--</div>--%>
                                    </div>
                                    <%--<div class="col-lg-12">--%>
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:DropDownList runat="server" ID="ddlState" CssClass="form-control" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" SetFocusOnError="true" InitialValue="0" ErrorMessage="**" ControlToValidate="ddlState"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>District</label>
                                                <asp:DropDownList runat="server" ID="ddlDistrict"  CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="ddlDistrict"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Warehouse Pincode</label>
                                                <asp:TextBox ID="txtWPincode" onkeypress="return onlyNumbers(this);" MaxLength="6" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtWPincode"  runat="server" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                  </ContentTemplate>
                                </asp:UpdatePanel>
                                <%--</div>--%>

                                <%--</div>--%>
                                <%--</div>--%>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                <asp:Button runat="server" ID="btnClear" ValidationGroup="vgSubmit" Text="Clear" CssClass="btn btn-primary pull-right" OnClick="btnClear_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <%-- </div>--%>

                <%--<div class="box-body">--%>
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <header class="panel-heading">

                                <span class="tools pull-right">
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                </span>
                                <br />
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
                                    </div>
                                    <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">--%>
                                    <asp:GridView ID="gvwarehouse" runat="server" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" OnRowCommand="gvwarehouse_RowCommand" OnRowEditing="gvwarehouse_RowEditing">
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

                                            <asp:TemplateField Visible="false" AccessibleHeaderText="Dealer ID">
                                                <ItemTemplate>

                                                    <asp:Label ID="lblDealerID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Warehouse No" AccessibleHeaderText="Warehouse No">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWareHouseWHNO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Warehouse Name" AccessibleHeaderText="Warehouse Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblwarehouseName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Warehouse Address" AccessibleHeaderText="Warehouse Address">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWareHouseAddress" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHAddress")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField Visible="false" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStateID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StateID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Warehouse State" AccessibleHeaderText="Warehouse State">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblState" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"State")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField Visible="false" AccessibleHeaderText="District ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDistrictID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistrictID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Warehouse District" AccessibleHeaderText="Warehouse District">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDistrict" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DistrictName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Warehouse Pincode" AccessibleHeaderText="Warehouse Pincode">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPincode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Pincode")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"isActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" Text="Edit" runat="server" CommandName="Edit"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <%--</div>--%>
                        </div>
                    </div>
                </div>
          
    </div>
</div>

    <%--<script type="text/javascript">
        

        //$(function () {

        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divUser").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divUser").hide();

        //    }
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
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divUser").show();
            }
            else {
                $(this).val("Add New");
                $("#divUser").hide();
            }

        });

        $(function () {


            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvwarehouse").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
     });
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvwarehouse').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

    </script>--%>

    <script type="text/javascript">

        $("#divUser").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#divUser").show();
                }
                else {
                    $(this).val("New");
                    $("#divUser").hide();
                }

            });

            



            $(function () {

                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvwarehouse").dataTable();
                //$("#example1").dataTable();
                $('#gvwarehouse').dataTable({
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
                $("#divUser").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divUser").hide();

            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvwarehouse').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
           
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

    </script>

</asp:Content>
