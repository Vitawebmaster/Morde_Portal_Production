<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TourPlanApproval.aspx.cs" Inherits="CEMS.WebView.TourPlanApproval" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>--%>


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


    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <div align="center">
                <header class="panel-heading">
                    <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
            <asp:HiddenField ID="Hdfcountgrid" runat="server" />


            <div class="wrapper" style="overflow-x: scroll">

                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <div class="panel-body">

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
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>

                                                <asp:TextBox ID="txtCutomerName" CssClass="form-control" runat="server"></asp:TextBox>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Agenda</label>

                                                <asp:TextBox ID="txtAgenda" placeholder="Agenda" Height="100px" Width="400px" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="row">

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>Start Date</label>

                                                <asp:TextBox ID="txtStartDate" placeholder="Start Date" CssClass="form-control" runat="server"></asp:TextBox>

                                            </div>
                                        </div>

                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>End Date</label>

                                                <asp:TextBox ID="txtEndDate" placeholder="End Date" CssClass="form-control" runat="server"></asp:TextBox>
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

                                    </div>
                                </div>



                                <asp:GridView ID="gvtourplan" CssClass="table table-bordered table-striped table-condensed" runat="server" AutoGenerateColumns="false">
                                    <Columns>



                                        <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"FromDate") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="To Date" Visible="false" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToDate" Text='<%#DataBinder.Eval(Container.DataItem,"Todate") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Agenda" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAgenda" Text='<%#DataBinder.Eval(Container.DataItem,"gvAgends") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Start Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartTime" Text='<%#DataBinder.Eval(Container.DataItem,"StartTime") %>' runat="server"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Time" HeaderStyle-CssClass="center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEndTime" Text='<%#DataBinder.Eval(Container.DataItem,"EndTime") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                    </Columns>
                                </asp:GridView>
                                <br />
                                <header class="panel-heading">
                                   Approval
                                </header>
                                  <br />
                                <div class="row">

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Status</label>

                                            <asp:DropDownList ID="ddlStatus" CssClass="form-control" runat="server">
                                                <asp:ListItem Text="Created"  Value="0"/>
                                                <asp:ListItem Text="Rejected" Value="1"/>
                                                <asp:ListItem Text="Approved" Value="2"/>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Comment</label>

                                            <asp:TextBox ID="txtComment" Height="60px" placeholder="Tour Name" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                     <div class="col-md-4">
                                         <br />
                                         <br />
                                         <asp:Button runat="server" id="btnApprove" OnClick="btnApprove_Click" Text="Submit" CssClass="btn btn-primary"/>
                                         </div>
                                </div>

                            </div>


                        </div>
                    </div>
                </div>

            </div>

        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript" src="js/bootstrap-material-datetimepicker.js"></script>

    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });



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



    </script>
</asp:Content>

