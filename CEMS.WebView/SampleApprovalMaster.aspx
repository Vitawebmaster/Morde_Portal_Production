<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleApprovalMaster.aspx.cs" Inherits="CEMS.WebView.SampleApprovalMaster" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

        .container_order {
            width: 100%;
            margin-top: 50px;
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

        .auto-style2 {
            width: 224px;
        }

        .auto-style3 {
            width: 231px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
      <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
    <asp:HiddenField ID="hfSampleRequestID" runat="server" />
    <asp:HiddenField ID="hfStockUOMID" runat="server" />
    <asp:HiddenField ID="hfItemID" runat="server" />
    <asp:HiddenField ID="hfWHID" runat="server" />

    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <asp:UpdatePanel runat="server" ID="up1">
                <ContentTemplate>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Sample Request Approve

                            <asp:Button ID="btnBack" runat="server" OnClick="btnBack_Click" Text="Back" ValidationGroup="false" CssClass="btn btn-primary pull-right" />
                                </header>

                                <div class="panel-body">

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Request Date</label>
                                                <asp:TextBox ID="txtRequestDate" Enabled="false" runat="server" Class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label class="control-label">Customer Name</label>
                                                <asp:TextBox ID="txtCustomername" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>



                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Description </label>
                                                <asp:TextBox ID="txtdesc" Enabled="false" runat="server" class="form-control"></asp:TextBox>
                                                <asp:TextBox ID="txtItemNo" runat="server" class="form-control" Visible="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>UOM</label>
                                                <asp:TextBox runat="server" ID="txtUOM" CssClass="form-control" Enabled="false" PlaceHolder="UOM" onkeydown="return (event.keyCode!=13);"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label class="control-label">Sample Size</label>
                                                <asp:TextBox ID="txtSamplesize" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Base Unit</label>
                                                <asp:TextBox ID="txtBaseUOM" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>




                                    </div>





                                    <div class="row">

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>No of Samples</label>
                                                <asp:TextBox ID="txtQty" runat="server" class="form-control" OnTextChanged="txtQty_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvQty" runat="server" ControlToValidate="txtQty"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Sample Qty</label>
                                                <asp:TextBox ID="txtSampleQty" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label class="control-label">Approve Comment</label>
                                                <asp:TextBox ID="txtApRejStatus" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>

                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <%--<label>WareHouse Name </label>--%>
                                                <asp:TextBox ID="txtWHName" runat="server" Visible="false" Enabled="false" class="form-control" onkeydown="return (event.keyCode!=13);" AutoPostBack="true" OnSelectedIndexChanged="ddlWHName_SelectedIndexChanged"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label visible="false">Status</label>
                                                <asp:TextBox ID="txtstatus" Visible="false" runat="server" class="form-control" Enabled="false"></asp:TextBox>

                                                <label class="control-label">Status</label>
                                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row ">
                                        <div class="col-md-12">
                                            <div class="form-group">

                                                <asp:Button runat="server" ID="btnUpdate" ValidationGroup="btnUpdate" Visible="true" Text="Update" OnClick="btnUpdate_Click" CssClass="btn btn-primary nextBtn btn-lg pull-center" />
                                                <%--<asp:Button runat="server" CssClass="btn btn-primary pull-right" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" />--%>
                                            </div>
                                        </div>
                                    </div>


                                </div>

                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>



        <%-- </div>--%>

        <%--<div class="table table-responsive no-padding" align="center">

                        <div class="chbSelAll">
                            <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                        </div>

                        <asp:GridView ID="gvSample" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvSample_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Sample Request ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSampleRequestID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                               <asp:TemplateField HeaderText="SampleRequestNo">
                                <ItemTemplate>
                                    <asp:Label ID="lblSampleRequestNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                <asp:TemplateField HeaderText="Request Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"itemID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Warehouse Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWHName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="WH ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWHID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sample size">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSamplesize" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Samplesize") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Base Unit">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBaseUnit" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUnit") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="No Of Sample">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoOfSample" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Sample Qty">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSampleQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="UOM">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatusName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Approve/Reject" AccessibleHeaderText="Edit">

                                    <ItemTemplate>
                                        <div class="divCreateButtonContainer">
                                            <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>--%>
    </section>
    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvSample").dataTable();
            $('#example2').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
    </script>
</asp:Content>
