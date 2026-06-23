<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="Leave_Approval" CodeBehind="Leave_Approval.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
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


    <section class="content" style="overflow-x: scroll">
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="wrapper">
                    <!-- Tour Limit  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Leave Application
                                    <asp:Button ID="btnBack" runat="server" CssClass="btn btn-primary pull-right" Text="Back" OnClick="btnBack_Click"/>
                            <span class="title-tools pull-right"></span>
                                </header>


                                <div class="panel-body">

                                    <div class="row">


                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>User ID</label>
                                                <asp:TextBox ID="txtUID" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtAppliedDate" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                <cc1:CalendarExtender ID="calInvDate" TargetControlID="txtAppliedDate" Format="dd/MM/yyyy" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList ID="ddlStatus"  Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <%-- </div>
                                </div>
                                   </div>--%>
                                        <%--  <div class="col-md-3">
                                    <div class="form-group">--%>
                                        <%--    <label>Status</label>--%>
                                        <%--<asp:DropDownList ID="ddlStatus"  Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                        <%-- <div class="col-md-3">
                                    <div class="form-group">--%>
                                        <%--  <label>Name</label>--%>
                                        <asp:TextBox ID="txtName" Visible="false" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                        <%-- </div>
                                </div>--%>

                                        <%--  </div>
                                </div>--%>
                                    </div>

                                    <%--<div class="col-lg-12">--%>
                                    <div class="row">
                                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                                            <ContentTemplate>
                                                <div class="col-md-2">
                                                    <div class="form-group">
                                                        <label>Leave From</label>
                                                        <asp:TextBox ID="txtLeaveFrom" runat="server" Enabled="false" PlaceHolder="YYYY-MM-DD" CssClass="form-control form-control-inline input-medium default-date-picker"></asp:TextBox>
                                                        <%--<cc1:CalendarExtender ID="CalendarExtender2" TargetControlID="txtLeaveFrom" Format="dd/MM/yyyy" Enabled="true" runat="server" />--%>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Leave To</label>
                                                <asp:TextBox ID="txtLeaveTo" runat="server" Enabled="false" PlaceHolder="YYYY-MM-DD" CssClass="form-control"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender3" TargetControlID="txtLeaveTo" Format="dd/MM/yyyy" Enabled="true" runat="server" />--%>
                                            </div>

                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>No Of Days</label>
                                                <asp:TextBox ID="txtNoOfDays" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <%--<label>Leave Types</label>--%>
                                                <asp:Label ID="lblLeaveTypes" Font-Bold="false" runat="server" Text="Leave Types"></asp:Label>
                                                <asp:DropDownList ID="ddlLeaveTypes" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Day Type</label>
                                                <asp:DropDownList ID="ddlDayType" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <asp:Label ID="lblFirstorSecondhalf" Font-Bold="false" runat="server" Text="Day Format"></asp:Label>
                                                <asp:DropDownList ID="ddlHalfType" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Reason For Leave</label>
                                                <asp:TextBox ID="txtComment" runat="server" Enabled="false" CssClass="form-control" Height="60px" TextMode="MultiLine" Width="325px"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveFromDate" Font-Bold="true" runat="server" Visible="false" Text="Short Leave From Date"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveFromDate" runat="server" PlaceHolder="YYYY-MM-DD" Enabled="false" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtShortLeaveFromDate" Format="dd/MM/yyyy" runat="server" />--%>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender1" TargetControlID="txtShortLeaveFromDate" Format="yyyy-MM-dd hh:mm:ss tt" runat="server" />--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveFromTime" Font-Bold="true" runat="server" Visible="false" Text="Short Leave From Time"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveFromTime" runat="server" PlaceHolder="HH:MM" Enabled="false" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <asp:DropDownList ID="ddlShortLeaveFromTime" Visible="false" runat="server">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveToDate" Font-Bold="true" runat="server" Visible="false" Text="Short Leave To Date"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveToDate" runat="server" PlaceHolder="YYYY-MM-DD" Enabled="false" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <%--<cc1:CalendarExtender ID="CalendarExtender4" TargetControlID="txtShortLeaveToDate" Format="dd/MM/yyyy" runat="server" />--%>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <asp:Label ID="lblShortLeaveToTime" Font-Bold="true" runat="server" Visible="false" Text="Short Leave To Time"></asp:Label>
                                                <asp:TextBox ID="txtShortLeaveToTime" runat="server" PlaceHolder="HH:MM" Enabled="false" Visible="false" CssClass="form-control"></asp:TextBox>
                                                <asp:DropDownList ID="ddlShortLeaveToTime" Visible="false" runat="server">
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>


                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Manager Approval
                                </header>
                                <div class="panel-body">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <asp:Label ID="lblMngrStatus" Font-Bold="true" Text="Manager Status" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlMngrStatus" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <asp:Label ID="lblManagerComment" Font-Bold="true" Text="Manager Comment" runat="server"></asp:Label>
                                            <asp:TextBox ID="TxtManagerComment" runat="server" CssClass="form-control" Height="45px" TextMode="MultiLine" Width="335px"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group"><br />
                                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary pull-right" Text="Submit" OnClick="btnSubmit_Click"/>
                                        </div>
                                    </div>

                                </div>
                            </section>
                        </div>
                    </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>



    <script type="text/javascript">

        $(function () {

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvCalculateLeave").dataTable();
            $('#gvCalculateLeave').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });



        $("#divUser").hide();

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
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtLeaveFrom").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtLeaveTo").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtShortLeaveFromDate").datepick({ dateFormat: 'yyyy-mm-dd' });
            $("#ctl00_ContentPlaceHolder1_txtShortLeaveToDate").datepick({ dateFormat: 'yyyy-mm-dd' });
        }


    </script>
    <script type="text/javascript" src="js/bootstrap-datepicker/js/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="js/bootstrap-daterangepicker/moment.min.js"></script>
</asp:Content>

