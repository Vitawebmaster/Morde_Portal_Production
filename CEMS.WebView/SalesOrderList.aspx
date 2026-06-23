<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SalesOrderList.aspx.cs" Inherits="CEMS.WebView.SalesOrderList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
    <%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }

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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <%--<header class="panel-heading">
                        Sales Order List
                    </header>--%>
                        <div class="panel-body">
                            <br />
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upnorange">
                                <ContentTemplate>
                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Value : </label>

                                                    <asp:Label ID="lblTotalValue" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>
                                        <%--     </div>
                                    <div class="row">--%>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Total Quantity in Kg: </label>

                                                    <asp:Label ID="lblTotalQuantity" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>
                                        <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnorange" DisplayAfter="0">
                                                <ProgressTemplate>
                                                    <img src="Images/ajax-loader.gif" />
                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>

                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>From Date</label>
                                                <asp:TextBox runat="server" ID="txtFromDate" class="form-control" TabIndex="3"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>To Date</label>
                                                <asp:TextBox runat="server" ID="txtToDate" class="form-control" TabIndex="4"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Object type</label>
                                                <asp:DropDownList ID="ddlObjectType" class="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Sales Order No.</label>
                                                <asp:TextBox ID="txtSalesOrderNo" runat="server" class="form-control" TabIndex="1" AutoPostBack="true"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server" ServiceMethod="GetSalesOrderNo"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtSalesOrderNo"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                            </div>
                                        </div>


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>
                                                <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtCustomerName" AutoPostBack="true" CssClass="form-control" />
                                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetCustomerName"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtCustomerName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList runat="server" ID="DDLStatus" class="form-control">
                                                    <asp:ListItem Text="Select" Value="select">Select</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-4 hidden">
                                            <div class="form-group">
                                                <asp:Button ID="btGraph" runat="server" CssClass="btn btn-primary" OnClick="btGraph_Click" Text="Show Graph" Visible="false" />
                                            </div>

                                        </div>
                                        <div class="col-md-4 hidden">
                                            <asp:DropDownList ID="ddlGraphList" runat="server" CssClass="form-control" AutoPostBack="true" Visible="false">
                                                <%--<asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-1 pull-right">
                                            <div class="form-group">
                                                <asp:Button runat="server" ID="Button1" CssClass="btn btn-primary" ValidationGroup="vgSubmit" OnClick="Button1_Click" Text="Clear" />
                                            </div>
                                        </div>
                                        <div class="col-md-1 pull-right">
                                            <div class="form-group">
                                                <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary" ValidationGroup="vgSubmit" OnClick="btnSearch_Click" Text="Search" />
                                            </div>
                                        </div>





                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <div class="row">

                                <div class="col-sm-12">
                                    <asp:Label ID="lblSelectGraph" runat="server" Text="Select Graph Type" Font-Bold="true" Visible="false"></asp:Label>
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" AutoPostBack="true" Visible="false">
                                        <%--<asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>--%>
                                    </asp:DropDownList>
                                </div>

                            </div>

                        </div>
                    </div>

                    <div class="panel">
                        <div class="panel-body">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">

                                <ContentTemplate>

                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">
                                            <asp:GridView runat="server" Width="100%" class="table table-bordered table-striped" ID="gvSalesOrderList" OnRowCommand="gvSalesOrderList_RowCommand" AutoGenerateColumns="false" OnRowDataBound="gvSalesOrderList_RowDataBound" AllowSorting="true" OnSorting="gvSalesOrderList_Sorting">
                                                <Columns>

                                                    <%-- <asp:TemplateField ItemStyle-Width="40px">

                                                        <HeaderTemplate>
                                                            <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <div class="GridCheckBox">
                                                                <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                            </div>
                                                        </ItemTemplate>

                                                    </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderText="CustomerName" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="CustomerName">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Location" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="Location">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblLocation" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SONo" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="SalesOrderNO">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lbl_SONo" Text='<%#DataBinder.Eval(Container.DataItem,"SalesOrderNO") %>'></asp:Label>
                                                            <asp:Label Visible="false" runat="server" ID="lblSONo" Text='<%#DataBinder.Eval(Container.DataItem,"SONo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Object Type" HeaderStyle-ForeColor="Gray" SortExpression="ObjectType" HeaderStyle-CssClass="text-center" AccessibleHeaderText="ObjectType">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblObjectType" Text='<%#DataBinder.Eval(Container.DataItem,"ObjectType") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="SO Date" HeaderStyle-ForeColor="Gray" SortExpression="SO Date">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSODate" Text='<%#DataBinder.Eval(Container.DataItem,"SODate").ToString() %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="SO Total" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" SortExpression="SOTotal">

                                                        <ItemTemplate>
                                                            <%--<asp:Label runat="server" ID="lblSOTotal" Text='<%#DataBinder.Eval(Container.DataItem,"SO Total") %>'></asp:Label>--%>
                                                            <asp:Label runat="server" ID="lblSOTotal" Text='<%#DataBinder.Eval(Container.DataItem, "SOTotal","{0:n2}") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Quantity" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" SortExpression="Quantity">

                                                        <ItemTemplate>

                                                            <asp:Label runat="server" ID="lblQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Dealer Name" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="DealerName">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Status" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center" SortExpression="Status">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblStatus" HeaderStyle-ForeColor="Gray" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Change" HeaderStyle-CssClass="text-center" HeaderStyle-ForeColor="Gray">

                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="imbtngvprospectus" HeaderStyle-ForeColor="Gray" Text="Change" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Bill" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center ">

                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkBills" Text="Bill" CommandName="cmdBill" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false" HeaderText="Close" HeaderStyle-ForeColor="Gray" HeaderStyle-CssClass="text-center">

                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkClose" Text="Close" CommandName="cmdClose" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="View" AccessibleHeaderText="View" HeaderStyle-CssClass="text-center">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnView" Text="View" CommandName="cmdView" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                    <div class="panel">
                        <div class="panel-body">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                <ContentTemplate>
                                    <%--  <asp:Panel ID="Panel3" runat="server" ScrollBars="Horizontal">
                                        <asp:Chart ID="Chart1" runat="server" Width="1000px">

                                            <series>
                                <asp:Series Name="series1" XValueMember="SO No" YValueMembers="SO Total"
                                    LegendText="SOTotal" IsValueShownAsLabel="true" ChartArea="ChartArea1"
                                    MarkerBorderColor="#DBDBDB" XValueType="DateTime">
                                </asp:Series>

                            </series>

                                            <chartareas>
                                <asp:ChartArea Name="ChartArea1">
                                    <AxisX Title="Date"></AxisX>
                                    <AxisY Title="Sales Order Total "></AxisY>
                                </asp:ChartArea>
                            </chartareas>

                                        </asp:Chart>

                                    </asp:Panel>--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <script>
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSalesOrderList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>

</asp:Content>
