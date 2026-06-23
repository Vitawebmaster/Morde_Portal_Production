<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TourPlan.aspx.cs" Inherits="CEMS.WebView.TourPlan" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register TagPrefix="Ajaxified" Assembly="Ajaxified" Namespace="Ajaxified" %>--%>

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

    <asp:ScriptManager ID="sccript" runat="server"></asp:ScriptManager>
    <asp:HiddenField runat="server" ID="hfcustomerID" />


    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
        <ContentTemplate>

            <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
                </header>
            </div>
            <asp:HiddenField ID="Hdfcountgrid" runat="server" />


            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">
                                <header class="panel-heading">
                                    Tour Header
                                 <asp:Button runat="server" ID="btnNewVisit" CausesValidation="false" OnClick="btnBack_Click" Text="Back" CssClass="btn btn-primary pull-right" />
                                    <br />
                                </header>
                                <br />
                                <br />

                                <div class="col-md-12">
                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Tour Name</label>

                                                <asp:TextBox ID="txtTourName" placeholder="Tour Name" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                                <div class="col-md-12">
                                 
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Agenda</label>

                                                <asp:TextBox ID="txtAgenda" placeholder="Agenda" Height="100px" Width="400px" TextMode="MultiLine" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Start Date</label>

                                                <asp:TextBox ID="txtStartDate" placeholder="Start Date" CssClass="form-control Date" runat="server"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>End Date</label>

                                                <asp:TextBox ID="txtEndDate" placeholder="End Date" CssClass="form-control Date" runat="server"></asp:TextBox>
                                                <div class="col-md-6">
                                                    <code></code>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Location</label>

                                                <asp:TextBox ID="txtLocation" placeholder="Location" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>State</label>

                                                <asp:DropDownList ID="ddlState" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true" placeholder="Location" CssClass="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>City</label>

                                                <asp:DropDownList ID="ddlCityCode" placeholder="Location" CssClass="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                </div>

                            </div>

                        </div>
                        <div class="panel">
                            <div class="panel-body">
                                <header class="panel-heading">
                                    Daily Tour

                                    <br />
                                </header>
                                <br />
                                <div class="row">


                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Agenda</label>

                                            <asp:TextBox ID="txtgvAgenda" Height="100px" Width="400px" TextMode="MultiLine" placeholder="Agenda" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                       <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>

                                                <asp:TextBox ID="txtCutomerName" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" CssClass="form-control" runat="server"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtCutomerName"
                                                    UseContextKey="true"
                                                    OnClientItemSelected="ClientItemSelected"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                            </div>
                                        </div>
                             <%--   </div>
                                <div class="row">--%>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Date</label>

                                            <asp:TextBox ID="txtDate" placeholder="Date" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Start Time</label>

                                            <asp:TextBox ID="txtStartTime" placeholder="Start Time" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>End Time</label>

                                            <asp:TextBox ID="txtEndTime" placeholder="End Time" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                      </div>


                                <div class="row">
                                          <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Chef Demo Required ? </label>

                                            <asp:DropDownList ID="ddlChefRequired" OnSelectedIndexChanged="ddlChefRequired_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server">
                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="No"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label runat="server" visible="false" id="lblchef">Chef</label>

                                            <asp:DropDownList ID="ddlChef" Visible="false" CssClass="form-control" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>


                                <div class="row">

                              

                                </div>

                                <asp:GridView ID="gvTp" DataKeyNames="Index" CssClass="table table-bordered table-striped table-condensed" runat="server" AutoGenerateColumns="false">
                                    <Columns>

                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldetailid" Text='<%#DataBinder.Eval(Container.DataItem,"iddetail") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"Index") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"fromdate") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>




                                        <asp:TemplateField HeaderText="Agenda" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAgenda" Text='<%#DataBinder.Eval(Container.DataItem,"gvagenta") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Customer" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCustomer" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Customer") %>' runat="server"></asp:Label>
                                                 <asp:Label ID="lblcustomername" Text='<%#DataBinder.Eval(Container.DataItem,"customername") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Start Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartTime" Text='<%#DataBinder.Eval(Container.DataItem,"starttime") %>' runat="server"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEndTime" Text='<%#DataBinder.Eval(Container.DataItem,"endtime") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Chef Required" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblChefRequired" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ChefRequired") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblchefreq_show" Text='<%#DataBinder.Eval(Container.DataItem,"chefreq_show") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Chef Name" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblChefName" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ChefId") %>' runat="server"></asp:Label>
                                                <asp:Label ID="lblChefId_show" Text='<%#DataBinder.Eval(Container.DataItem,"ChefId_show") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">
                                            <ItemTemplate>
                                                <asp:LinkButton OnClick="lnkEdit_Click" runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                                <br />
                                <br />

                                <asp:Button Text="Add" OnClick="Button1_Click" ID="Button1" class="btn btn-primary pull-right" runat="server" />
                                <%-- <asp:GridView ID="gvtourplan" CssClass="table table-bordered table-striped table-condensed"   OnRowDeleting="gvtourplan_RowDeleting" runat="server" ShowFooter="true" AutoGenerateColumns="false">
                                    <Columns>

                                       

                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFromDate" CssClass="form-control" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="To Date" Visible="false" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtToDate" CssClass="form-control" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Agenda" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtgvAgenda" CssClass="form-control" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Start Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>

                                                <asp:TextBox ID="txtStartTime" CssClass="form-control" runat="server"></asp:TextBox>
                                                <%--  <cc1:TimeSelector ID="TimeSelector2" runat="server">
                                                        
                                                </cc1:TimeSelector>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEndTime" CssClass="form-control" runat="server"></asp:TextBox>
                                                <%--  <ajaxified:timepicker runat="server" targetcontrolid="txtEndTime" cssclass="timepicker"
                                                    headercssclass="header" titlecssclass="title" itemcssclass="item" selecteditemcssclass="selecteditem"
                                                    tabcssclass="tab" selectedtabcssclass="selectedtab" closeonselection="true" onclientshowing="clientShowing"
                                                    onclientshown="clientShown" onclienthiding="clientHiding" onclienthidden="clientHidden"
                                                    onclientselectionchanged="selectionChanged"></ajaxified:timepicker>
                                                <%-- <cc1:TimeSelector ID="TimeSelector1"  runat="server"
                                                    TargetControlID="txtEndTime">
                                                </cc1:TimeSelector>
                                            </ItemTemplate>
                                            <FooterStyle HorizontalAlign="Right" />
                                            <FooterTemplate>
                                                <asp:Button ID="ButtonAdd" class="btn btn-primary pull-right" OnClick="ButtonAdd_Click" runat="server" Text="Add New Row" />

                                            </FooterTemplate>
                                        </asp:TemplateField>


                                        <asp:CommandField ShowDeleteButton="true" />
                                    </Columns>
                                </asp:GridView>--%>
                            </div>


                            <%--     <div class="modal-footer">
                        <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>--%>
                            <div class="col-md-12 ">
                                <asp:Button Text="Submit" CausesValidation="true" ValidationGroup="vgCustomer" ID="btnCustomersubmit" class="btn btn-primary pull-right" runat="server" OnClick="btnsubmit_Click" />
                            </div>
                            <%-- </div>--%>
                        </div>
                    </div>


                </div>
            </div>

            <%-- </div>
                    </div>
                </div>
            </div>--%>
        </ContentTemplate>

    </asp:UpdatePanel>



    <link rel="stylesheet" type="text/css" href="Script/jquery.datetimepicker.js" />
    <script type="text/javascript">

        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });




            //$("#ctl00_ContentPlaceHolder1_txtEndTime").timepicker({ 'timeFormat': 'H:i:s' });
            //$('#ctl00_ContentPlaceHolder1_txtStartTime').timepicker({ 'timeFormat': 'h:i A' });

            // $("#id$=txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            //$("#id$=txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        };


        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(bindPicker);
            bindPicker();
        });
        function bindPicker() {
            $("input[type=text][id*=txtFromDate]").datepick({ dateFormat: 'dd M yyyy' });
            $("input[type=text][id*=txtToDate]").datepick({ dateFormat: 'dd M yyyy' });
        }


        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }



        //$(document).ready(function () {

        //    
        //    $('#ctl00_ContentPlaceHolder1_txtEndDate').bootstrapMaterialDatePicker
        //	({
        //	    date: false,
        //	    shortTime: false,
        //	    format: 'HH:mm'
        //	});


        //    $.material.init()
        //});




        //ng.ready(function () {
        //    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(bindPicker);
        //    bindPicker();
        //});
        //function bindPicker() {
        //    $("input[type=text][id*=txtStartTime]").TimePicker();
        //    $("input[type=text][id*=txtEndTime]").TimePicker();
        //}

        //ng.ready(function () {

        //    ng.ready(function () {
        //        
        //        var tmpkr1 = new ng.TimePicker({
        //            input: 'input[type=text][id*=txtStartTime]',
        //            events: {
        //                onSelect: calc_diff,
        //                onUnselect: calc_diff
        //            }
        //        });
        //        var tmpkr2 = new ng.TimePicker({
        //            input: 'input[type=text][id*=txtEndTime]',
        //            events: {
        //                onSelect: calc_diff,
        //                onUnselect: calc_diff
        //            }
        //        });

        //        function calc_diff() {
        //            // getting the selected time values
        //            // value is a timestamp of the selected date
        //            // or null
        //            var tm1 = tmpkr1.p.value;
        //            var tm2 = tmpkr2.p.value;

        //            if ((!ng.defined(tm1)) || (!ng.defined(tm2))) {
        //                ng.get('diff_output').innerHTML = '';
        //                return;
        //            }

        //            var dif = Math.abs(tm1 - tm2); // difference in milliseconds
        //            var seconds = Math.round(dif / 1000);
        //            var minutes = 0, hours = 0;
        //            if (seconds > 60) {
        //                minutes = Math.floor(seconds / 60);
        //                seconds = seconds - (minutes * 60);
        //            }
        //            if (minutes > 60) {
        //                hours = Math.floor(minutes / 60);
        //                minutes = minutes - (hours * 60);
        //            }

        //            var output = '';
        //            if (hours > 0) output = hours + ' hours, ';
        //            if ((hours > 0) || (minutes > 0)) output += minutes + ' minutes and ';
        //            output += seconds + ' seconds';

        //            ng.get('diff_output').innerHTML = output;
        //        };
        //    });
        //});
    </script>
</asp:Content>
