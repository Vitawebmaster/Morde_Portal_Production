<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="StockDistributionArrroval_BackOffice.aspx.cs" Inherits="CEMS.WebView.StockDistributionArrroval_BackOffice" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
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
    <asp:HiddenField ID="hfStockUOMID" runat="server" />
    <asp:HiddenField ID="hfItemID" runat="server" />
    <asp:HiddenField ID="hfWHID" runat="server" />
    <asp:HiddenField ID="hfUOMDisposition" runat="server" />
    <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <!-- Employee information panel start -->

            <!-- Pending & approved inventory start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active">
                                    <a href="#Pending_Request" data-toggle="tab">Stock Disposition Request</a>
                                </li>
                                <li class="">
                                    <a href="#Approved_Request" data-toggle="tab">Approved Stock Disposition</a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">

                                <div class="panel-body">
                                    <div class="tab-content">

                                        <div class="tab-pane active" id="Pending_Request">
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <section class="panel">
                                                        <div id="collapseTwo" runat="server">
                                                            <div role="form" class="forms-title">
                                                                <header class="panel-heading">
                                                                    Approve Stock Disposition Request
                                                                </header>
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">WareHouse Name</label>
                                                                            <%--  <asp:DropDownList ID="ddlWHName" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>--%>
                                                                            <asp:TextBox ID="ddlWHName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">

                                                                            <label>Item No</label>
                                                                            <asp:TextBox ID="txtItemNo" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Description</label>
                                                                            <asp:TextBox ID="txtdesc" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Qty to Dispose</label>
                                                                            <asp:TextBox ID="txtQtyDespose" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">UOM</label>
                                                                            <%--  <asp:DropDownList ID="ddlUOM1" runat="server" CssClass="form-control"></asp:DropDownList>--%>
                                                                            <asp:TextBox ID="txtUOM1" runat="server" Enabled="false" CssClass="form-control"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">UOM</label>
                                                                            <label class="control-label">Reason Code</label>
                                                                            <asp:DropDownList ID="ddlReason" runat="server" Class="form-control" Enabled="false"></asp:DropDownList>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Request Date</label>
                                                                            <asp:TextBox ID="txtRequestDate" runat="server" Class="form-control" ReadOnly="true"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">Status</label>
                                                                            <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control">
                                                                            </asp:DropDownList>
                                                                            <asp:RequiredFieldValidator ID="rfvStatus" onkeydown="return (event.keyCode!=13);" ErrorMessage="*" runat="server" ForeColor="Red" ControlToValidate="ddlstatus"></asp:RequiredFieldValidator>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col-md-4">
                                                                        <div class="form-group">
                                                                            <label class="control-label">UOM</label>
                                                                            <label class="control-label">Approve Comment</label>
                                                                            <asp:TextBox ID="txtApprove" onkeydown="return (event.keyCode!=13);" runat="server" Class="form-control" TextMode="MultiLine"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="col-md-12 text-right">
                                                                        <asp:Button runat="server" ID="btnUpdate" ValidationGroup="vgSubmit" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />

                                                                    </div>
                                                                </div>
                                                            </div>
                                                         
                                                        </div>
                                                        <div class="panel-body">
                                                            <div class="adv-table">
                                                                <div class="table table-responsive no-padding" align="center">

                                                                    <asp:GridView ID="gvStockDesposeList" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvStockDesposeList_RowCommand">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText="Document ID" AccessibleHeaderText="Document ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStockSDisposeID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDisposeID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Item ID" AccessibleHeaderText="Document ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                                  <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by" >
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCreatedby" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="WareHouse ID" AccessibleHeaderText="Document ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblWareHouseID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WareHouseID") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Stock Disposition No">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStockSDisposeNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDispositionNo") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="WH Name" AccessibleHeaderText="WH Name">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblWareHouseName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                      
                                                                            <asp:TemplateField HeaderText="Dispose Qty" AccessibleHeaderText="Dispose Qty">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDisposeQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"QtyDispose") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Dispose UOM" AccessibleHeaderText="Dispose UOM">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDisposeUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DisposeUOM") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Reason" AccessibleHeaderText="Reason">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblReasonCode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Request Date" AccessibleHeaderText="Request Date">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Approval" AccessibleHeaderText="Approval">

                                                                                <ItemTemplate>
                                                                                    <div class="divCreateButtonContainer">
                                                                                        <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                                                        <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument='<%#Eval("StockDisposeID") %>' ImageUrl="~/Images/ApprovedImage.jpg" Height="40px" Width="40px" runat="server" />--%>
                                                                                        <asp:LinkButton ID="imbtngvprospectus" runat="server" CommandName="cmdEdit" CommandArgument='<%#Eval("StockDisposeID") %>' Text="Approval"></asp:LinkButton>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>

                                                            </div>
                                                        </div>
                                                    </section>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="tab-pane" id="Approved_Request">
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <section class="panel">
                                                        <div class="panel-body">
                                                            <div class="adv-table">

                                                                <%-- //grid--%>

                                                                <asp:GridView ID="gvApprovalStockDisposition" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvStockDesposeList_RowCommand">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Document ID" AccessibleHeaderText="Document ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStockSDisposeID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDisposeID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Item ID" AccessibleHeaderText="Item ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="WareHouse ID" AccessibleHeaderText="WareHouse ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblWareHouseID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WareHouseID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Stock Disposition No" AccessibleHeaderText="Stock Disposition No">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStockSDisposeNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StockDispositionNo") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="WH Name" AccessibleHeaderText="WH Name">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblWareHouseName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Item No" AccessibleHeaderText="Item No" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Dispose Qty" AccessibleHeaderText="Dispose Qty">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDisposeQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"QtyDispose") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Dispose UOM" AccessibleHeaderText="Dispose UOM">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDisposeUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DisposeUOM") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Reason" AccessibleHeaderText="Reason">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblReasonCode" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Request Date" AccessibleHeaderText="Request Date">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>


                                                                    </Columns>
                                                                </asp:GridView>

                                                            </div>
                                                        </div>
                                                    </section>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvStockDesposeList").dataTable();
            $('#gvStockDesposeList').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvApprovalStockDisposition").dataTable();
            $('#gvApprovalStockDisposition').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });



        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_btnCreateLead").val() == "1") {
                $("#collapseTwo").show();

                //$("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseTwo").hide();

            }
        });


        $(function () {
            $(':text').bind('keydown', function (e) {
                //on keydown for all textboxes
                if (e.target.className != "searchtextbox")
                    //excludes specific textbox like SearchTextBox
                {
                    if (e.keyCode == 13) { //if this is enter key
                        e.preventDefault();
                        return false;
                    }
                    else
                        return true;
                }
                else
                    return true;
            });
        });

    </script>
</asp:Content>

