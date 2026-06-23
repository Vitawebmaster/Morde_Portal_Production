<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="CEMS.WebView.CreateDelivery" CodeBehind="CreateDelivery.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>--%>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />

    <asp:HiddenField runat="server" ID="hfDeliveryType" />

    <!-- Left side column. contains the logo and sidebar -->

    <section class="content" style="overflow-x: scroll">

        <div class="box">
            <!-- left column -->

            <div class="box-primary">

                <div class="col-xs-12">


                    <div class="col-xs-12">
                        <h3>Create Delivery</h3>

                        <!-- /.box-header -->
                        <!-- form start -->
                        <%--   <form role="form">--%>
                        <div class="box-body">
                            <div class="col-sm-3">
                                <div class="form-group pull-right">

                                    <label>Sales Order Number</label>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <asp:TextBox ID="txtItemNo" CssClass="form-control pull-left" PlaceHolder="Sales Order Number" runat="server" ToolTip="Sales Order Number"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">

                                    <asp:Button runat="server" class="btn btn-primary  center-block pull-right" ID="btnCreateLead" Text="Search" OnClick="btnSearch_Click" />
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <a data-toggle="collapse" data-parent="#accordion" href="#collapsethree">
                                        <asp:Button runat="server" class="btn btn-info pull-left" ID="Button1" Text="SO Details" />
                                    </a>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
                <%----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
                <div id="collapsethree" class="panel-collapse collapse">
                    <div class="col-xs-12">
                        <div class="box box-primary">
                            <div class="box-body">

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Sales Order Date </label>
                                        <asp:TextBox ID="txtDate" CssClass="TextBox" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="form-group">
                                    &nbsp;
                                </div>

                            </div>


                            <div class="box col-xs-12">
                                <div class="box-header">
                                    <h3 class="box-title">Bill To</h3>
                                </div>
                                <div class="col-sm-3">

                                    <div class="form-group">
                                        <label>Name</label>
                                        <asp:TextBox CssClass="TextBox" runat="server" ID="txtbtName" TextMode="MultiLine" Enabled="false" />


                                    </div>

                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Address </label>
                                        <asp:TextBox ID="txtbtaddress" CssClass="TextBox" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>District </label>
                                        <asp:TextBox ID="txtbtState" runat="server" CssClass="TextBox" MaxLength="100" ReadOnly="true"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>PIN </label>
                                        <asp:TextBox ID="txtbtPin" runat="server" CssClass="TextBox" MaxLength="100" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="box col-xs-12">
                                <div class="box-header">
                                    <h3 class="box-title">Ship To</h3>
                                </div>

                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Name</label>
                                        <asp:TextBox CssClass="TextBox" runat="server" MaxLength="100" ID="txtstName" ReadOnly="true" />
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Address </label>
                                        <asp:TextBox ID="txtstAddress" CssClass="TextBox" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>District </label>
                                        <asp:TextBox ID="txtstState" runat="server" CssClass="TextBox" MaxLength="100" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>PIN </label>
                                        <asp:TextBox ID="txtstPin" runat="server" CssClass="TextBox" MaxLength="100" ReadOnly="true"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>



                <%-- <div class="col-xs-12">--%>
                <div class="box-body table-responsive">
                    <div class="chbSelAll">
                        <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" Visible="false" />
                    </div>
                    <asp:GridView class="table table-bordered table-striped" UseAccessibleHeader="true" runat="server" ID="gvCreateDelivery" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" OnRowCommand="gvCreateDelivery_RowCommand" OnRowDataBound="gvCreateDelivery_RowDataBound">
                        <PagerStyle CssClass="gvPagerCss" />
                        <Columns>
                            <asp:TemplateField AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox ID="chboxGrid" runat="server" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="Sales Order Item ID">
                                <HeaderTemplate>
                                    Sales Order Item ID
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSalesOrderItemID" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderItemID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText=" Item id">
                                <HeaderTemplate>
                                    Item id
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemId") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField AccessibleHeaderText="Item No">
                                <HeaderTemplate>
                                    Item No
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField AccessibleHeaderText="Description">
                                <HeaderTemplate>
                                    Description
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField AccessibleHeaderText="SO Quantity">
                                <HeaderTemplate>
                                    SO Quantity
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField AccessibleHeaderText="stock">
                                <HeaderTemplate>
                                    stock
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStackQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"stock") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField AccessibleHeaderText="Delivery Quantity">
                                <HeaderTemplate>
                                    Delivery Quantity
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDeliveryQuantity" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField AccessibleHeaderText="Issued Qty">
                                <HeaderTemplate>
                                    Issued Qty
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDelQty" Text='<%#DataBinder.Eval(Container.DataItem,"Issue Qty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>



                            <asp:TemplateField AccessibleHeaderText="Balance Qty">
                                <HeaderTemplate>
                                    Balance Qty
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblOpenQty" Text='<%#DataBinder.Eval(Container.DataItem,"Balance Qty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                    </asp:GridView>
                </div>

                <%-- </div>--%>

                <div class="col-xs-12">
                    <div class="col-sm-12">
                        <div class="form-group">
                            <asp:Button runat="server" ID="btnSubmit" Text="Submit" CssClass="btn btn-success btn-lg pull-right" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>


            </div>
            <!-- /.row -->
        </div>
   
        <%-- </div>--%>
    </section>
    <!-- /.content -->

    <!-- /.right-side -->

    <!-- ./wrapper -->
    <%----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
    <script type="text/javascript">

        $(function () {

            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvCreateDelivery").dataTable();
            $('#gvCreateDelivery').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        $(document).ready(function () {
            var navListItems = $('div.setup-panel div a'),
                    allWells = $('.setup-content'),
                    allNextBtn = $('.nextBtn');

            allWells.hide();

            navListItems.click(function (e) {
                e.preventDefault();
                var $target = $($(this).attr('href')),
                        $item = $(this);

                if (!$item.hasClass('disabled')) {
                    navListItems.removeClass('btn-primary').addClass('btn-default');
                    $item.addClass('btn-primary');
                    allWells.hide();
                    $target.show();
                    $target.find('input:eq(0)').focus();
                }
            });

            allNextBtn.click(function () {
                var curStep = $(this).closest(".setup-content"),
                    curStepBtn = curStep.attr("id"),
                    nextStepWizard = $('div.setup-panel div a[href="#' + curStepBtn + '"]').parent().Back().children("a"),
                    curInputs = curStep.find("input[type='text'],input[type='url']"),
                    isValid = true;

                $(".form-group").removeClass("has-error");
                for (var i = 0; i < curInputs.length; i++) {
                    if (!curInputs[i].validity.valid) {
                        isValid = false;
                        $(curInputs[i]).closest(".form-group").addClass("has-error");
                    }
                }

                if (isValid)
                    nextStepWizard.removeAttr('disabled').trigger('click');
            });

            $('div.setup-panel div a.btn-primary').trigger('click');
        });

    </script>
</asp:Content>

