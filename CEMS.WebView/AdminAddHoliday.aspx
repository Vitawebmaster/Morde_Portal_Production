<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="AdminAddHoliday" CodeBehind="AdminAddHoliday.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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

        <div class="wrapper">

            <div class="row">

                <div class="col-md-12">
                    
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <header class="panel-heading">

                        <span class="tools pull-right">

                            <asp:HiddenField ID="hfLodgingLimitID" runat="server" />
                            <asp:HiddenField runat="server" ID="hfchkEdit" />
                            <button class="btn addNew" type="button" id="btnAdd" value="Add New" >Add New</button>
                            <asp:Button Text="Delete" CssClass="btn btn-primary" Font-Bold="true" OnClick="btnDelete_Click" CausesValidation="false" ID="btnDelete" CommandName="Delete" runat="server" />
                            <asp:Button Text="Clear" CssClass="btn btn-primary" Font-Bold="true" OnClick="btnCancel_Click" CausesValidation="false" ID="btnCancel" CommandName="Delete" runat="server" />
                            <asp:Button Text="Update" CssClass="btn btn-primary" Visible="false" CausesValidation="false" ID="btnUpdate" CommandName="Update" OnClick="btnUpdate_Click" runat="server" />

                        </span>
                        <br />
                    </header>

                    <div class="panel-body" id="collapseExample">
                        <div role="form" class="forms-title">

                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Holiday Name</label>
                                        <asp:TextBox ID="txtHName" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%--</td>
                                        <td>--%>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">

                                        <label>From Date</label>
                                        <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%--<cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtFromDate" Format="dd/MM/yyyy" runat="server" />--%>
                                        <%--                                                    </td>
                                        <td>--%>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>To Date</label>
                                        <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%-- <cc1:CalendarExtender ID="CalendarExtender3" TargetControlID="txtToDate" Format="dd/MM/yyyy" runat="server" />--%>
                                    </div>
                                </div>
                                <%--  </td><td>--%>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>State</label>
                                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList>
                                        <%--  </td>--%>
                                        <asp:TextBox ID="txtHdate" runat="server" Visible="false" CssClass="form-control"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender2" TargetControlID="txtHdate" Format="dd/MM/yyyy" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label hidden="hidden">Holiday ID</label>
                                        <asp:TextBox ID="txtHolidayID" ReadOnly="true" Visible="false" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <%-- <td>--%>
                            <asp:Button ID="btnAddHoliday" runat="server" CssClass="btn btn-primary pull-right" Text="Submit" OnClick="btnAddHoliday_Click"></asp:Button>

                        </div>
                    </div>

                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Holiday Master List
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

                                <asp:GridView ID="gvHolydayCalender" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvHolydayCalender_RowCommand">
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
                                        <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Holiday ID" AccessibleHeaderText="Holiday ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHoliday_ID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Holiday_ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Holiday Name" AccessibleHeaderText="Holiday Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHolidayName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Holiday_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Date" Visible="false" AccessibleHeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHolidayDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="State">
                                            <ItemTemplate>
                                                <asp:Label ID="lblState" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="From Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"FromDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="To Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ToDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                            <ItemTemplate>
                                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="edit">
                                            <ItemTemplate>
                                                <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                <asp:LinkButton ID="imbtngvprospectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server"></asp:LinkButton>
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
    </section>



    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvRegion').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $("#collapseExample").stop().slideToggle();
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


            $(document).ready(function () {


                $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'yyyy-mm-dd' });
                $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'yyyy-mm-dd' });


            });

            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvHolydayCalender").dataTable();
                $('#gvCalculateLeave').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvHolydayCalender').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }




    </script>

</asp:Content>

