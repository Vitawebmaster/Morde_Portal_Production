<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerProfileMaster.aspx.cs" Inherits="CEMS.WebView.CustomerProfileMaster" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfTransportId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager ID="scriptCustomerProfile" runat="server"></asp:ScriptManager>



        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblCustomerProfile" runat="server" Text="Customer Profile" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>
                    <%--<div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" />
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
                    </div>--%>


                    <div class="container_order" id="divTransportType">

                        <div class="box-body">
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Customer Name</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtCustomerName" CssClass="form-control" />
                                        <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetName"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtCustomerName"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Dealer Name</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtDealerName" CssClass="form-control" />

                                    </div>
                                </div>
                                <%--<div class="col-sm-4">
                                    <div class="form-group">

                                        <label>Type</label>

                                        <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtType" CssClass="form-control" />

                                    </div>
                                </div>--%>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Address</label>

                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtAddress" TextMode="MultiLine" />

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Contact Name</label>

                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtContactName" TextMode="MultiLine" />

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Open Order $</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtOpenOrder" CssClass="form-control" />

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>AR Balance $</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtARBalance" CssClass="form-control" />

                                    </div>
                                </div>

                                <%--<div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Average Payment Day</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtAveragePaymentDay" CssClass="form-control" />

                                    </div>
                                </div>--%>

                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <%--  <br />
                                        <br />--%>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Average Payment Day</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtAveragePaymentDay" CssClass="form-control" />

                                    </div>
                                </div>
                                <%--<div class="col-sm-4">
                                    <div class="form-group">

                                        <label>Type</label>

                                        <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtType" CssClass="form-control" />

                                    </div>
                                </div>--%>

                                <%-- <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Description</label>

                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />

                                    </div>
                                </div>--%>

                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <br />
                                        <br />

                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-12">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblCustomerDetails" runat="server" Text="Customer Details" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="container-order">
                                <div class="box-body">
                                    <div class="col-lg-12">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Customer Industry</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtCustomerIndustry" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Segment</label>

                                                <asp:TextBox class="TextBox" runat="server" ID="txtSegment" CssClass="form-control" />

                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Customer Type</label>
                                                <asp:TextBox class="TextBox" runat="server" ID="txtCustomerType" CssClass="form-control" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Profile</label>
                                                <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtProfile" TextMode="MultiLine" />
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>

                           <%-- <div class="box-footer col-sm-2">
                                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
                                            </div>--%>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" />
                            </div>










                           

                        </div>
                    </div>
                </div>

               <%-- <div class="box-body table-responsive no-padding" align="center">
                    <div class="chbSelAll">
                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                    </div>
                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvTransportType" AutoGenerateColumns="false" UseAccessibleHeader="true">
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

            </div>
    </section>

    <%--<script type="text/javascript">
        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divTransportType").show();

                $("#btnAdd").val("Cancel");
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
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divTransportType").show();
            }
            else {
                $(this).val("Add New");
                $("#divTransportType").hide();
            }

        });



    </script>--%>
</asp:Content>
