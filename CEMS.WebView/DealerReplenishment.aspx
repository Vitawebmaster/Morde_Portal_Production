<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="DealerReplenishment.aspx.cs" Inherits="CEMS.WebView.DealerReplenishment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnUomid" runat="server" />
    <asp:HiddenField ID="hdnItemid" runat="server" />
    <asp:HiddenField ID="hdnDealerRelishmentid" runat="server" />
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfDealerReplID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager ID="scriptcredit" runat="server"></asp:ScriptManager>



        <%-- <div class="row" style="margin: 0; padding: 0;">--%>
        <%-- <div class="box box-primary">--%>
        <%--<div class="box-header">--%>


        <%--<div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblDealerReplenishment" runat="server" Text="Dealer Replenishment" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>--%>



        <%--<div class="col-sm-12">--%>
        <%--<div class="box box-primary">--%>

        <%--<div class="box-footer col-sm-2">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>--%>
        <!--body wrapper start-->
        <div class="wrapper">
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                       
                            <span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>

                            <br />
                        </header>

                        <%--<div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                            </div>--%>
                        <%--<div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                            </div>--%>
                        <%--<div class="box-footer col-sm-2">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </div>--%>
                        <%--<div class="box-footer col-sm-2">
                                &nbsp;
                            </div>--%>
                        <%--<div class="form-group">
                                &nbsp;
                            </div>--%>
                        <%--<div class="form-group">
                                &nbsp;
                            </div>--%>
                        <%--</div>--%>
                        <%--</div>--%>

                        <div class="panel-body collapse" id="collapseExample">
                        <%--<div class="container_order" id="divDealerReplenishment">--%>
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                
                                    <div role="form" class="forms-title">

                                        <%--<div class="box-body">--%>
                                        <%--<div class="col-lg-12">--%>
                                        <%--       <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Dealer ID</label>

                                                <asp:TextBox class="TextBox" runat="server" ID="txtDealerID" Enabled="false" CssClass="form-control" />

                                            </div>
                                        </div>--%>

                                        <%--                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Dealer Name</label>

                                                <asp:TextBox class="TextBox" runat="server" ID="txtDealerName" Enabled="false" CssClass="form-control" />

                                            </div>
                                        </div>--%>

                                        <%--        <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Item Code</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtItemCode" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged" />
                                        <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetName"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtItemCode"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                        </cc1:AutoCompleteExtender>

                                    </div>
                                </div>--%>


                                        <%--<div class="col-sm-2">
                                            <div class="form-group">--%>
                                        <%-- <br />
                                        <br />--%>
                                        <%--</div>
                                        </div>--%>
                                        <%--</div>--%>

                                        <%--<div class="col-lg-12">

                                        <div class="col-sm-4">
                                            <div class="form-group">--%>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Warehouse Name</label>
                                                    <asp:DropDownList runat="server" ID="ddlWarehouseName" class="form-control"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvWHName" runat="server" InitialValue="Select" ControlToValidate="ddlWarehouseName" Text="*" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox class="TextBox" runat="server" ID="txtDescription" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtDescription_TextChanged" />
                                                    <cc1:AutoCompleteExtender ID="autofillDesc" runat="server" ServiceMethod="Getdescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtDescription"
                                                        UseContextKey="true"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                    <%--<asp:DropDownList runat="server" ID="ddlState" class="form-control"></asp:DropDownList>--%>
                                                </div>
                                            </div>


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                                    <label>Base UOM</label>
                                                    <asp:TextBox class="TextBox" runat="server" ID="txtBaseUOM" Enabled="false" CssClass="form-control" />
                                                </div>
                                            </div>
                                        </div>


                                        <%--<div class="col-sm-2">
                                            <div class="form-group">--%>
                                        <%--<br />
                                        <br /--%>
                                        <%--</div>
                                        </div>
                                    </div>--%>

                                        <%--<div class="col-lg-12">


                                        <div class="col-sm-4">
                                            <div class="form-group">--%>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Min Stock</label>

                                                    <asp:TextBox class="TextBox" runat="server" ID="txtMinStock" CssClass="form-control" />

                                                </div>
                                            </div>

                                            <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Max Stock</label>
                                                    <asp:TextBox class="TextBox" runat="server" ID="txtMaxStock" CssClass="form-control" />
                                                </div>
                                            </div>

                                            <%--<div class="col-sm-4">
                                            <div class="form-group">--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>ReOrder Point</label>
                                                    <asp:TextBox class="TextBox" runat="server" ID="txtReOrderPoint" CssClass="form-control" />
                                                </div>
                                            </div>
                                        </div>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                        <%-- <div class="col-sm-2">
                                            <div class="form-group">--%>
                                        <%-- <br />
                                        <br />--%>
                                        <%--</div>
                                        </div>
                                    </div>--%>

                                        <%--</div>--%>
                                    </div>
                               
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <%--</div>--%>
                     </div>
                        </div>
                </div>
            </div>
            <%--</div>--%>
            <%--</div>--%>
            <!-- Dealer replenisment form end -->

            <!-- Dealer replenisment list start -->
            <!-- Dealer replenisment list start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                           
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                            <br />
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <%--<div class="display table table-striped" align="center">--%>
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered " runat="server" ID="gvDealerReplenishment" OnRowCommand="gvDealerReplenishment_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    
                                                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Dealer Replenishment ID" AccessibleHeaderText="Dealer ReplenishmentID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealerReplenishmentID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerReplenishmentID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Dealer ID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Dealer Name" AccessibleHeaderText="Dealer Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Item Code" AccessibleHeaderText="Item Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemCode" Text='<%#DataBinder.Eval(Container.DataItem,"ItemCode") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Warehouse Name" AccessibleHeaderText="Warehouse Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWarehouseName" Text='<%#DataBinder.Eval(Container.DataItem,"WarehouseName") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="WarehouseID" AccessibleHeaderText="WarehouseID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWHID" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOM") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Min Stock" AccessibleHeaderText="Min Stock">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMinStock" Text='<%#DataBinder.Eval(Container.DataItem,"MinStock") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Max Stock" AccessibleHeaderText="Max Stock">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMaxStock" Text='<%#DataBinder.Eval(Container.DataItem,"MaxStock") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ReOrder Point" AccessibleHeaderText="ReOrder Point">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblReOrderPoint" Text='<%#DataBinder.Eval(Container.DataItem,"ReOrderPoint") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                <ItemTemplate>

                                                    <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" class="fa fa-edit" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                <%--</div>--%>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
        <%--</div>--%>
        <%--</div>--%>
    </section>

    <script type="text/javascript">
        //$(function () {
        //    //

        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#divDealerReplenishment").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#divDealerReplenishment").hide();

        //    }
        //});



        //$(function () {
        //    $(".no-print").hide();

        //    $("#ctl00_ContentPlaceHolder1_gvDealerReplenishment").dataTable();

        //    $('#gvDealerReplenishment').dataTable({
        //        "bPaginate": true,
        //        "bLengthChange": false,
        //        "bFilter": false,
        //        "bSort": true,
        //        "bInfo": true,
        //        "bAutoWidth": false
        //    });
        //});





        $("#divDealerReplenishment").hide();
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divDealerReplenishment").show();
            }
            else {
                $(this).val("Add New");
                $("#divDealerReplenishment").hide();
            }

        });



    </script>
    <!-- Placed js at the end of the document so the pages load faster -->


</asp:Content>
