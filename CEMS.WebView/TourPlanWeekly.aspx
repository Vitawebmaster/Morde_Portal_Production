<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TourPlanWeekly.aspx.cs" Inherits="CEMS.WebView.TourPlanWeekly" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfTransportId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />



        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <%-- <div class="col-sm-4">--%>
                        <div class="form-group">
                            <asp:Label ID="lblTourPlanWeekly" runat="server" Text="Tour Plan-Weekly" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                        </div>
                        <%--</div>--%>
                    </div>
                    <div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="New Plan" id="btnNewPlan" class="btn btn-primary newPlan" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnDisplay" ValidationGroup="vgDisplay" Text="Display" CssClass="btn btn-primary" />
                            </div>


                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnEdit" ValidationGroup="vgEdit" Text="Edit" CssClass="btn btn-primary" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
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
                    </div>


                    <div class="container_order" id="divWeeklyTourPlan">

                        <div class="col-lg-12">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <asp:Label ID="lblAddNewPlan" runat="server" Text="Add New Plan" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="box-body">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Monthly Tour Plan</label>
                                        <div class="input-group">
                                            <div class="input-group-addon">
                                                <i class="fa fa-calendar"></i>
                                            </div>

                                            <asp:TextBox runat="server" ID="txtMonthlyTourPlan" class="form-control" placeholder="MonthlyTourPlan"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>




                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Weekly Tour Name</label>
                                        <div class="input-group">
                                            <div class="input-group-addon">
                                                <i class="fa fa-calendar"></i>
                                            </div>

                                            <asp:TextBox runat="server" ID="txtWeeklyTourName" class="form-control" placeholder="WeeklyTourName"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Tour Name</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtTourName" CssClass="form-control" placeholder="Tour Name" />
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Button runat="server" ID="btnGo" ValidationGroup="vgSubmit" Text="Go" CssClass="btn btn-primary" />
                                    </div>
                                </div>



                            </div>

                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblWeeklyPlanDetails" runat="server" Text="Weekly Plan Details" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <label>From Date</label>
                                    <div class="input-group">
                                        <div class="input-group-addon">
                                            <i class="fa fa-calendar"></i>
                                        </div>
                                        <asp:TextBox runat="server" ID="txtFromDate" class="form-control" placeholder="From"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <label>To Date</label>
                                    <div class="input-group">
                                        <div class="input-group-addon">
                                            <i class="fa fa-calendar"></i>
                                        </div>
                                        <asp:TextBox runat="server" ID="txtToDate" class="form-control" placeholder="To" data-inputmask="'alias': 'dd/mm/yyyy'" data-mask></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Purpose</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtPurpose" CssClass="form-control" placeholder="Purpose" />
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Customer Name</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtCustomerName" CssClass="form-control" placeholder="CustomerName" />
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Location</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtLocation" CssClass="form-control" placeholder="Location" />
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Button runat="server" ID="btnAdd" ValidationGroup="vgSubmit" Text="Add" CssClass="btn btn-primary" />
                                    </div>
                                </div>




                            </div>
                        </div>



                    </div>
                </div>
            </div>




        </div>

        <%--            <div class="box-body table-responsive no-padding" align="center">
                <div class="chbSelAll">
                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                </div>
                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvTransportType" OnRowCommand="gvTransportType_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                    <PagerStyle CssClass="gvPagerCss" />
                    <Columns>
                        <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Transport Type ID" AccessibleHeaderText="Transport Type ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTransportTypeID" Text='<%#DataBinder.Eval(Container.DataItem,"TransportTypeID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Transport Type" AccessibleHeaderText="Transport Type">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTransportType" Text='<%#DataBinder.Eval(Container.DataItem,"TransportType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTransportDes" Text='<%#DataBinder.Eval(Container.DataItem,"TransportDes") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                            <ItemTemplate>

                                <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
            </div>--%>
    </section>

    <script type="text/javascript">
        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        }
        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divWeeklyTourPlan").show();

                $("#btnNewPlan").val("Cancel");
            }

            else {
                $("#divWeeklyTourPlan").hide();

            }
        });



        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvTransportType").dataTable();

            $('#gvTransportType').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });





        $("#divWeeklyTourPlan").hide();
        $(".newPlan").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "New Plan") {
                $(this).val("Cancel");
                $("#divWeeklyTourPlan").show();
            }
            else {
                $(this).val("New Plan");
                $("#divWeeklyTourPlan").hide();
            }

        });



    </script>

</asp:Content>
