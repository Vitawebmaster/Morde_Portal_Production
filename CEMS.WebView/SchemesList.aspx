<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SchemesList.aspx.cs" Inherits="CEMS.WebView.SchemesList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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

        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField runat="server" ID="hfDiscountID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfItemID" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">

                            <span class="title-tools pull-right">
                                <asp:Button ID="btnScheme" Text="Show Schemes" runat="server" class="btn btn-primary" OnClick="btnScheme_Click" />
                                <asp:Button ID="btnDiscount" Text="Show Discount" class="btn btn-primary" Visible="false" runat="server" OnClick="btnDiscount_Click" />
                                <asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new addNew" runat="server" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                            <br />
                        </header>

                        <div class="row">
                            <%--  <div class="col-md-12">--%>

                            <header class="panel-heading">
                                <%-- MFPL Discount Matrix List--%>
                                <span class="tools pull-right"></span>
                            </header>
                            <br />
                            <%--   </div>--%>

                            <div class="panel-body">

                                <div class="adv-table" style="overflow-x: scroll">
                                    <%--<asp:Panel ID="DiscountP" runat="server" ScrollBars="Both" Width="200" Height="100"></asp:Panel>--%>
                                    <div class="display table table-striped" align="center">
                                        <%--  <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>--%>

                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvDiscount" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvDiscount_RowCommand">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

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


                                                <asp:TemplateField HeaderText="Discount ID" AccessibleHeaderText="Discount ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Discount By" AccessibleHeaderText="Discount By">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountBy" Value='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountBy" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountBy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Category" AccessibleHeaderText="Discount Category">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountCategory" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountCategoryID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountCategory" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountCategory") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Code" AccessibleHeaderText="Product Code">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Discription" AccessibleHeaderText="Product Discription">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblProductDiscription" Text='<%#DataBinder.Eval(Container.DataItem,"ProductDescription") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Discount Name" AccessibleHeaderText="Discount Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Type" AccessibleHeaderText="Discount Type">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountType" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountTypeID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Value" AccessibleHeaderText="Discount Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assign To" AccessibleHeaderText="Assign To">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfAssignTo" Value='<%#DataBinder.Eval(Container.DataItem,"AssignToID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblAssignTo" Text='<%#DataBinder.Eval(Container.DataItem,"AssignTo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assignment Value" AccessibleHeaderText="Assignment Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAssignmentValue" Text='<%#DataBinder.Eval(Container.DataItem,"AssignmentValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Claim Generation" AccessibleHeaderText="Claim Generation">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblClaimGeneration" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimGeneration") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStartdate" Text='<%#DataBinder.Eval(Container.DataItem,"Startdate","{0:d}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate","{0:d}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" Text="Edit" CommandArgument='<%# Eval("DiscountID") %>' ImageUrl="~/Images/icon-edit.png" runat="server"></asp:LinkButton>
                                                        <%--<asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server" />--%>
                                                    </ItemTemplate>
                                                    <ItemStyle />

                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="imbtngvProspectusView" CommandName="View" CausesValidation="false" Text="View" CommandArgument='<%# Eval("DiscountID") %>' ImageUrl="~/Images/icon-edit.png" runat="server"></asp:LinkButton>
                                                       
                                                    </ItemTemplate>
                                                    <ItemStyle />
                                                </asp:TemplateField>


                                              
                                                       

                                            </Columns>
                                        </asp:GridView>




                                        <%--new gridview for scheme--%>
                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="GridView1" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvDiscount_RowCommand">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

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


                                                <asp:TemplateField HeaderText="Discount ID" AccessibleHeaderText="Discount ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountID" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Discount By" AccessibleHeaderText="Discount By">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountBy" Value='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountBy" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountBy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Category" AccessibleHeaderText="Discount Category">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountCategory" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountCategoryID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountCategory" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountCategory") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Code" AccessibleHeaderText="Product Code">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfItemID" Value='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblProductCode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Product Discription" AccessibleHeaderText="Product Discription">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblProductDiscription" Text='<%#DataBinder.Eval(Container.DataItem,"ProductDescription") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Discount Name" AccessibleHeaderText="Discount Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Type" AccessibleHeaderText="Discount Type">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfDiscountType" Value='<%#DataBinder.Eval(Container.DataItem,"DiscountTypeID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Discount Value" AccessibleHeaderText="Discount Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assign To" AccessibleHeaderText="Assign To">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hfAssignTo" Value='<%#DataBinder.Eval(Container.DataItem,"AssignToID") %>'></asp:HiddenField>
                                                        <asp:Label runat="server" ID="lblAssignTo" Text='<%#DataBinder.Eval(Container.DataItem,"AssignTo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assignment Value" AccessibleHeaderText="Assignment Value">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAssignmentValue" Text='<%#DataBinder.Eval(Container.DataItem,"AssignmentValue") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Claim Generation" AccessibleHeaderText="Claim Generation">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblClaimGeneration" Text='<%#DataBinder.Eval(Container.DataItem,"ClaimGeneration") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblStartdate" Text='<%#DataBinder.Eval(Container.DataItem,"Startdate","{0:d}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate","{0:d}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="product type" AccessibleHeaderText="product type">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblproducttype" Text=' <%#DataBinder.Eval(Container.DataItem,"producttype") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblRegionStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField Visible="false" HeaderText="Edit" AccessibleHeaderText="Edit">
                                                    <ItemTemplate>
                                                        <asp:LinkButton Visible="false" ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" Text="Edit" CommandArgument='<%# Eval("DiscountID") %>' ImageUrl="~/Images/icon-edit.png" runat="server"></asp:LinkButton>
                                                        <%--<asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server" />--%>
                                                    </ItemTemplate>
                                                    <ItemStyle />
                                                </asp:TemplateField>


                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">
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
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvDiscount").dataTable();
                //$("#example1").dataTable();
                $('#gvDiscount').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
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
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
