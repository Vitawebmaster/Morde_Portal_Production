<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="LodgingLimits.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.LodgingLimits" %>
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

        <asp:HiddenField ID="hfLodgingLimitID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <div align="center">
            <header class="panel-heading">
                <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Lodging Limits
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" value="Add New" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>


                            </span>
                        </header>


                        <div class="panel-body collapse" id="collapseExample">
                            <%-- <form role="form" class="forms-title">--%>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Designation</label>
                                        <asp:DropDownList ID="ddldesignation" Class="form-control" runat="server"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddldesignation" InitialValue="Select" Text="*" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Lodging Type</label>
                                        <asp:DropDownList ID="ddlLodgingType" Class="form-control" runat="server"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvLodgingType" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlLodgingType" InitialValue="Select" Text="*" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>City Type</label>
                                        <asp:DropDownList ID="ddlcitytype" Class="form-control" runat="server"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvcitytype" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlcitytype" InitialValue="Select" Text="*" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Limits</label>
                                        <asp:TextBox ID="txtlimits" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" onkeypress="return ValDigit(this);" Class="form-control" MaxLength="100" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvLimits" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtlimits" Text="*" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>

                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" OnClick="btnSubmit_Click" CssClass="btn btn-primary pull-right" />

                            <%--   </form>--%>
                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Lodging Limits List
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
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvLodgingLimits" OnRowCommand="gvLodgingLimits_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                            <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField ItemStyle-Width="40px">

                                                <HeaderTemplate>
                                                    <asp:CheckBox onclick="selectall(this);" ID="chboxGrid" runat="server" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="LodgingLimitID" AccessibleHeaderText="LodgingLimitID">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLodgingLimitID" Text='<%#DataBinder.Eval(Container.DataItem,"LodgingLimitID") %>'></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation">

                                                <ItemTemplate>

                                                    <asp:Label runat="server" ID="lblDesignationId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"DesignationId") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="CityType" AccessibleHeaderText="CityType">

                                                <ItemTemplate>

                                                    <asp:Label runat="server" ID="lblCityTypeId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"CityTypeID") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lblCityType" Text='<%#DataBinder.Eval(Container.DataItem,"CityType") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="LodgingType" AccessibleHeaderText="LodgingType">

                                                <ItemTemplate>

                                                    <asp:Label runat="server" ID="lblLodgingTypeId" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"LodgingTypeID") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lblLodgingType" Text='<%#DataBinder.Eval(Container.DataItem,"LodgingType") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Limits" AccessibleHeaderText="Limits">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblLimits" Text='<%#DataBinder.Eval(Container.DataItem,"Limits") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>










                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="edit">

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
        <%--</div>--%>
        <%--</div>--%>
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
        //$("#divLodgingLimits").hide();

        //$(".addNew").click(function () {

        //    $(".container_order").stop().slideToggle();
        //    if ($(this).val() == "Add New") {
        //        $(this).val("Cancel");
        //        $("#divLodgingLimits").show();
        //    }
        //    else {
        //        $(this).val("Add New");
        //        $("#divLodgingLimits").hide();
        //    }

        //});


        //$("#divLodgingLimits").hide();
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

                $("#ctl00_ContentPlaceHolder1_gvLodgingLimits").dataTable();

                $('#gvLodgingLimits').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvLodgingLimits').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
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
