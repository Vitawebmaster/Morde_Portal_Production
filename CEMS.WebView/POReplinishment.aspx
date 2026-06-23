<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="POReplinishment.aspx.cs" Inherits="CEMS.WebView.POReplinishment" %>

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
        <div class="row" style="margin: 0; padding: 0;">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />


            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upMRP">
                <ContentTemplate>
                    <div class="box-body">
                        <asp:HiddenField runat="server" Value="-1" ID="hdnItemId" />
                        <asp:HiddenField runat="server" Value="0" ID="hdnModelId" />
                        <div class="box-group" id="accordion">
                            <!-- we are adding the .panel class so bootstrap.js collapse plugin detects it -->
                            <div class="panel box box-primary">
                                <div class="box-header">
                                    <h4 class="box-title">
                                        <a data-toggle="collapse" data-parent="#accordion" href="#collapseOne">Purchase Order Details
                                        </a>
                                    </h4>
                                </div>
                                <div id="collapseOne" class="panel-collapse collapse in">
                                    <div class="box-body">

                                        <div class="col-sm-12">
                                            <div class="form-group col-sm-4">
                                                <label class="control-label">Purchase Order No</label>
                                                <asp:TextBox ID="txtPOMFPL" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label class="control-label">PO Type</label>
                                                <asp:DropDownList ID="ddlPOtype1" CssClass="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label>Status</label>
                                                <asp:DropDownList ID="ddlPOStatus1" CssClass="form-control" Enabled="false" runat="server"></asp:DropDownList>
                                            </div>

                                        </div>

                                        <div class="col-sm-12">
                                            <div class="form-group col-sm-4">
                                                <label class="control-label">Revision No</label>
                                                <asp:TextBox ID="txtrevNumber" CssClass="form-control" Enabled="false" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-sm-4">
                                                <label class="control-label">PO Creation Date</label>
                                                <asp:TextBox ID="txtPOCreation" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <%--<div class="form-group col-sm-4">
                                                <label class="control-label">Customer Name</label>
                                                <asp:DropDownList ID="ddlPriceCustList" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>--%>
                                        </div>
                                        <div class="form-group col-sm-3">
                                            <label>Purchase From</label>
                                            <asp:DropDownList ID="ddlFactory" CssClass="form-control" runat="server">
                                                <asp:ListItem Value="0" Text="Select" />
                                                <asp:ListItem Value="13" Text="Manchar" />
                                            </asp:DropDownList>
                                        </div>
                                         <div class="form-group col-sm-3">
                                                <label class="control-label">C-Form</label>
                                                <asp:DropDownList ID="ddlIsForm" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Select" />
                                                    <asp:ListItem Text="Yes" Value="1" />
                                                    <asp:ListItem Text="No" Value="2" />
                                                </asp:DropDownList>

                                            </div>

                                    </div>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <div class="panel box box-primary">
                                <div class="box-header">
                                    <h4 class="box-title">
                                        <a data-toggle="collapse" data-parent="#accordion" href="#collapseTwo">Vendor Details
                                        </a>
                                    </h4>
                                </div>
                                <div id="collapseTwo" class="panel-collapse collapse">

                                    <div class="box-body">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Vendor Name</label>
                                                <asp:TextBox ID="txtven" ReadOnly="true" runat="server" AutoPostBack="true" ToolTip="Vendor Name" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Mobile Number</label>
                                                <asp:TextBox ID="txtvencon" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Address</label>
                                                <asp:TextBox runat="server" ReadOnly="true" ID="txtvenadd" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Address2</label>
                                                <asp:TextBox runat="server" ReadOnly="true" ID="txtvenadd2" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>State</label>
                                                <asp:TextBox ID="ddlVenState" ReadOnly="true" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>District</label>
                                                <asp:TextBox ID="ddlVenDistrict" ReadOnly="true" CssClass="form-control" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Pincode</label>
                                                <asp:TextBox ID="txtvenpincode" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Payment Term</label>
                                                <asp:DropDownList ID="ddlPaymentTerm" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>IncoTerm</label>
                                                <asp:DropDownList ID="ddlincoterm" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label class="control-label">PO Org</label>
                                                <asp:DropDownList ID="ddlpoOrg1" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="form-group">
                                        </div>
                                        <asp:Label ID="lblMsg" runat="server"></asp:Label>
                                        <div class='modal fade' id='compose-modal' style='z-index: 1400' tabindex='-1'  role='dialog' aria-hidden='true'>
                                        </div>

                                    </div>
                                    <!-- /.box-body -->

                                </div>
                            </div>

                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-success btn-lg pull-right" />
            <%--    <button class="btn btn-primary nextBtn btn-lg pull-right" type="button" style="margin-bottom: 20px; margin-right: 20px;">Next</button>--%>
        </div>
        <%--  </div>--%>

        <div class="box-body table-responsive">
            <asp:GridView ID="gvItems" runat="server" DataKeyNames="index" UseAccessibleHeader="true" OnRowDataBound="gvItems_RowDataBound" AutoGenerateColumns="false" class="table table-bordered table-striped">
                <Columns>

                    <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                        <ItemTemplate>
                            <asp:CheckBox ID="chboxGrid" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Code" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                        <ItemTemplate>
                            <%-- <asp:Label ID="lblModelNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemCode") %>'  />
                            --%>
                            <asp:Label ID="lblItemIndex" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"index") %>' ItemStyle-CssClass="hideGridColumn" />
                            <%--<asp:Label ID="Label1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POItemPriceID") %>' ItemStyle-CssClass="hideGridColumn" />
                                            <asp:Label ID="Label2" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"POItemID") %>' ItemStyle-CssClass="hideGridColumn" />
                                            <asp:Label ID="Label3" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ModelID") %>' ItemStyle-CssClass="hideGridColumn" />--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ItemID" AccessibleHeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                        <ItemTemplate>
                            <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ItemNo" AccessibleHeaderText="ItemNo">
                        <ItemTemplate>
                            <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemCode") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                        <ItemTemplate>
                            <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOMID" AccessibleHeaderText="UOMID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                        <ItemTemplate>
                            <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOMName" AccessibleHeaderText="UOMName">
                        <ItemTemplate>
                            <asp:Label ID="lblUOMName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stock" AccessibleHeaderText="Stock">
                        <ItemTemplate>
                            <asp:Label ID="lblStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Stock") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="OpenPOQty" AccessibleHeaderText="OpenPOQty">
                        <ItemTemplate>
                            <asp:Label ID="lblOpenPOQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"OpenPOQty") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="OpenOrderQty" AccessibleHeaderText="OpenOrderQty">
                        <ItemTemplate>
                            <asp:Label ID="lblOpenOrderQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"OpenSOQty") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="NetReq" AccessibleHeaderText="NetReq">
                        <ItemTemplate>
                            <asp:Label ID="lblNetReq" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NetReq") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PO Qty" AccessibleHeaderText="PO Qty">
                        <ItemTemplate>
                            <asp:TextBox ID="txtPOQty" OnTextChanged="txtPOQty_TextChanged" runat="server" AutoPostBack="true" CssClass="TextBox Auto" Text='<%#DataBinder.Eval(Container.DataItem,"NetReq") %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="View Taxes">
                        <ItemTemplate>
                            <asp:HyperLink NavigateUrl="#" data-toggle="modal" data-target="#compose-modal" onclick='<%# string.Format("javascript:DisplayItemPriceInfo(\"{0}\")",Eval("index")) %>' runat="server" ID="lnk2" Text="View" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LeadTimeInWrk" AccessibleHeaderText="LeadTimeInWrk">
                        <ItemTemplate>
                            <asp:Label ID="lblLeadTimeInWrk" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"LeadTimeInWrk") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ReOrderPoint" AccessibleHeaderText="ReOrderPoint">
                        <ItemTemplate>
                            <asp:Label ID="lblReOrderPoint" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReOrderPoint") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="MinStock" AccessibleHeaderText="MinStock">
                        <ItemTemplate>
                            <asp:Label ID="lblMinStock" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"MinStock") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>


                    <%-- <asp:TemplateField HeaderText="Details">
                        <ItemTemplate>
                            <asp:Button ID="btnDetails" runat="server" CssClass="Button" Text="Details" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                </Columns>
            </asp:GridView>
        </div>
    </section>
    <%--//ctl00_ContentPlaceHolder1_gvItems--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#ctl00_ContentPlaceHolder1_txtPOCreation").datepick({ dateFormat: 'dd M yyyy' });
            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvItems").dataTable();
                $('#gvCreateDelivery').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });


            $("[id*=btnModalPopup]").live("click", function () {
                $("#modal_dialog").dialog({
                    title: "jQuery Modal Dialog Popup",
                    buttons: {
                        Close: function () {
                            $(this).dialog('close');
                        }
                    },
                    modal: true
                });
                return false;
            });
        });
        



        function DisplayItemPriceInfo(index) {
            //alert(index);
            // call ajax method
            var input = {
                "id": index
            };

            $.ajax({
                type: "POST",
                url: "POReplinishment.aspx/DisplayItemPriceInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#compose-modal").html(data.d);
                }
            });
        }
    </script>
</asp:Content>
