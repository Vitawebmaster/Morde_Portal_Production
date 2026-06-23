<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SalesForecast.aspx.cs" Inherits="CEMS.WebView.SalesForecast" %>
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
                         <div class="col-sm-4">
                        <div class="form-group">
                            <asp:Label ID="lblSalesForecast" runat="server" Text="Sales Forecast" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                        </div>
                           </div>
                    </div>
                    <div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="Create" id="btnCreate" class="btn btn-primary createNew" />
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


                    <div class="container_order" id="divTransportType">

                        <div class="col-lg-12">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <asp:Label ID="lblDealerForecast" runat="server" Text="Dealers Forecast" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="box-body">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Dealer Name</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtDealerName" CssClass="form-control" />
                                    </div>
                                </div>

                               

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Created By</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtCreatedBy" CssClass="form-control" />
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Date</label>
                                        <asp:TextBox class="TextBox" runat="server" ID="txtDate" CssClass="form-control" />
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
        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divTransportType").show();

                $("#btnCreate").val("Cancel");
            }

            else {
                $("#divTransportType").hide();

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





        $("#divTransportType").hide();
        $(".createNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Create") {
                $(this).val("Cancel");
                $("#divTransportType").show();
            }
            else {
                $(this).val("Create");
                $("#divTransportType").hide();
            }

        });



    </script>

</asp:Content>
