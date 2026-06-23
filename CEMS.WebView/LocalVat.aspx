<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" EnableEventValidation="false" CodeBehind="LocalVat.aspx.cs" Inherits="CEMS.WebView.LocalVat" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:HiddenField runat="server" ID="hfRoleID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <section class="content" style="overflow-x: scroll">

        <div align="center">
            <header class="panel-heading">
                <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">



                        <div role="form" class="panel-body">
                            <div class="row">

                                <asp:UpdatePanel ID="upLocalVat" runat="server">
                                    <ContentTemplate>
                                        <div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Select State</label>
                                                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="vgSubmit" runat="server" InitialValue="0" ControlToValidate="ddlState" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Local Vat</label>
                                                    <asp:TextBox ID="txtLocalVat" onkeypress="return ValDigit(this);" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvLocalVat" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtLocalVat" Text="**"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Start Date</label>
                                                    <asp:TextBox ID="txtStartDate" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" Text="**"></asp:RequiredFieldValidator>
                                                    <%--<cc1:CalendarExtender ID="calInvDate" TargetControlID="txtStartDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                </div>
                                            </div>


                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>End Date</label>
                                                    <asp:TextBox ID="txtEndDate" runat="server" OnTextChanged="txtEndDate_TextChanged" AutoPostBack="true" CssClass="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" Text="**"></asp:RequiredFieldValidator>
                                                    <%--<cc1:CalendarExtender ID="Calendarextender1" TargetControlID="txtEndDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                </div>
                                            </div>
                                        </div>
                                        <asp:Button runat="server" CssClass="btn btn-primary pull-right" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>


                    </div>
                </div>
            </div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Local Vat List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" Visible="false" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" Visible="false" />
                            </span>
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" UseAccessibleHeader="true" ID="gvLocalVat" AutoGenerateColumns="false">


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

                                                <asp:TemplateField HeaderText="ID" Visible="false" AccessibleHeaderText="ID" SortExpression="ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="State" AccessibleHeaderText="State" SortExpression="State">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Local Vat" AccessibleHeaderText="Local Vat" SortExpression="local_vat">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbllocal_vat" Text='<%#DataBinder.Eval(Container.DataItem,"local_vat") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Local Vat" SortExpression="Start_Date">
                                                    <ItemTemplate>
                                                        <%--<asp:HiddenField runat="server" ID="hfDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>--%>
                                                        <asp:Label runat="server" ID="lblStart_Date" Text='<%#DataBinder.Eval(Container.DataItem,"Start_Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date" SortExpression="End_Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEnd_Date" Text='<%#DataBinder.Eval(Container.DataItem,"End_Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <%-- <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit"  runat="server"  CausesValidation="false" Text="Edit" CommandName="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <ItemStyle  />
                     </asp:TemplateField>--%>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>
            </asp:UpdatePanel>

        </div>

    </section>




    <script type="text/javascript">

        $("#collapseExample").hide();
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        }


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


            function selectall(chk) {
                $('#ctl00_ContentPlaceHolder1_gvLocalVat').find("input:checkbox").each(function () {
                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }



            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvLocalVat").dataTable();
                $('#gvLocalVat').dataTable({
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

    </script>
</asp:Content>
