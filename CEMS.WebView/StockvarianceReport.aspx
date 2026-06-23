<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="StockvarianceReport.aspx.cs" Inherits="CEMS.WebView.StockvarianceReport" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        <%-- <div class="box-primary">
                <div class="col-xs-12">
                </div>

                <div class="col-lg-12">


                    <div class="box box-primary">
                        <div class="box-header">
                            <h3>Stock Variance</h3>
                        </div>
                    </div>
        --%>
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:UpdatePanel ID="upTourLimit" UpdateMode="Conditional" runat="server">
            <ContentTemplate>
                <div class="wrapper">
                    <!-- Stock Variance  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <%--  <header class="panel-heading">
                                Stock Variance
                                 </header>--%>
                                <%--<span class="title-tools pull-right">
                                <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                            </span>--%>
                                <%--<div class="col-sm-12">
                                        <div class="col-sm-4">
                                            <label>Search With</label>
                                            <asp:DropDownList ID="ddlwarehouse" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlwarehouse_SelectedIndexChanged1">
                                                <asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>
                                                <asp:ListItem Text="WareHouse Name" Value="WareHouseName">WareHouse Name</asp:ListItem>
                                                <asp:ListItem Text="Product" Value="Product">Product</asp:ListItem>
                                                <asp:ListItem Text="WHPD" Value="WHPD">WHPD</asp:ListItem>
                                                <asp:ListItem Text="By Date" Value="ByDate">By Date</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-4">
                                        </div>
                                        <div class="col-sm-4">
                                        </div>
                                    </div>--%>
                                <%-- </div>
                    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upnorange">
                        <ContentTemplate>
                            <div class="col-sm-12">
                                <div class="col-sm-4">--%>
                                <%--<div class="form-group">
                                                <label>WareHouse No</label>
                                                <asp:TextBox ID="txtWareHouseNo" runat="server" class="form-control" placeholder="DistributorName"></asp:TextBox>
                                            </div>--%>
                                <div class="panel-body">

                                    <%--  <div class="panel-body collapse" id="collapseExample">--%>
                                    <div role="form" class="forms-title">
                                        <%-- <div class="form-group">--%>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                   <div class="form-group">  WareHouse Name
                                                        <asp:RequiredFieldValidator ControlToValidate="ddlWareHouseName" ID="rfvddlWareHouseName"
                                                            ValidationGroup="vgSubmit" CssClass="errormesg" ErrorMessage="*"
                                                            InitialValue="0" runat="server" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>
                                                    </div>
                                                    <asp:DropDownList ID="ddlWareHouseName" runat="server" CssClass="form-control" AutoPostBack="true" Visible="true">
                                                        <%--<asp:ListItem Text="Select" Value=0>Select</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <%--<asp:TextBox ID="txtWareHouseNo" runat="server" class="form-control" TabIndex="1" AutoPostBack="true"></asp:TextBox>--%>
                                                    <%--<cc1:AutoCompleteExtender ID="AutoCompleteWHName" runat="server" ServiceMethod="GetWareHouseName"
                                            MinimumPrefixLength="1"
                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                            TargetControlID="txtWareHouseNo"
                                            CompletionListCssClass="completionList"
                                            CompletionListItemCssClass="listItem"
                                            CompletionListHighlightedItemCssClass="itemHighlighted"
                                            UseContextKey="true">
                                        </cc1:AutoCompleteExtender>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtProduct" runat="server" class="form-control" TabIndex="2" AutoPostBack="true" OnTextChanged="txtProduct_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtenderDescription" runat="server" ServiceMethod="GetItemDescription"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtProduct"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted"
                                                        UseContextKey="true">
                                                    </cc1:AutoCompleteExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox runat="server" ID="txtFromDate" class="form-control"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ControlToValidate="txtFromDate" ID="RequiredFieldValidator2"
                                                            ValidationGroup="vgSubmit" CssClass="errormesg" ErrorMessage="*" runat="server" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>To Date</label>
                                                    <asp:TextBox runat="server" ID="txtToDate" class="form-control" TabIndex="4"></asp:TextBox>
                                                      <asp:RequiredFieldValidator ControlToValidate="txtToDate" ID="RequiredFieldValidator1"
                                                            ValidationGroup="vgSubmit" CssClass="errormesg" ErrorMessage="*" runat="server" Display="Dynamic">
                                                        </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-md-1 pull-right">

                                                <asp:Button runat="server" ID="Button1" CssClass="btn btn-primary pull-right" OnClick="Button1_Click" Text="Clear" />
                                            </div>

                                            <div class="col-md-1 pull-right">

                                                <asp:Button runat="server" ID="btnSearch" CssClass="btn btn-primary pull-right" ValidationGroup="vgSubmit" OnClick="btnSearch_Click" Text="Search" />
                                            </div>
                                        </div>



                                    </div>

                                </div>

                                <%--                                    <div class="row">


                                        <div class="col-md-1 pull-right">
                                        </div>
                                    </div>--%>

                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <asp:DropDownList ID="ddlGraphList" runat="server" CssClass="form-control" AutoPostBack="true" Visible="false">
                                                <%--<asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <%--  <a data-toggle="collapse" data-parent="#accordion" href="#collapseTwo">--%>
                                            <asp:Button ID="btGraph" runat="server" CssClass="btn btn-primary" OnClick="btGraph_Click" Text="Show Graph" Visible="false" />
                                            <%--  </a>--%>
                                        </div>
                                    </div>
                                </div>
                                <%--<div class="col-sm-2">
                            <asp:DropDownList ID="ddlSortdirection" runat="server" CssClass="form-control" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlSortdirection_SelectedIndexChanged">
                                <asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>
                                <asp:ListItem Text="Ascending" Value="Ascending">Ascending</asp:ListItem>
                                <asp:ListItem Text="Decending" Value="Decending">Decending</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-2">
                            <asp:DropDownList ID="ddlSortby" runat="server" CssClass="form-control" AutoPostBack="true" Visible="false" OnSelectedIndexChanged="ddlSortby_SelectedIndexChanged">
                                <asp:ListItem Text="Select" Value="Select">Select</asp:ListItem>
                                
                            </asp:DropDownList>
                        </div>--%>
                                <%-- <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
                        <ContentTemplate>
                        </ContentTemplate> 

                    </asp:UpdatePanel>--%>
                            </div>
                        </div>


                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    List
                                     <div class="col-sm-1 pull-right text-right">
                                         <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upTourLimit" DisplayAfter="0">
                                             <ProgressTemplate>

                                                 <img src="Images/ajax-loader.gif" />

                                             </ProgressTemplate>
                                         </asp:UpdateProgress>
                                     </div>
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="chbSelAll">
                                            <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" onclick="javascript:HeaderClick(this);" />
                                        </div>

                                        <asp:GridView runat="server" Width="100%" EmptyDataText="There Is No Record" class="table table-bordered table-striped" ID="gvStockVariance" AutoGenerateColumns="false" PageSize="10" CurrentSortField="PI NO" CurrentSortDirection="ASC" UseAccessibleHeader="true">

                                            <Columns>

                                                <%-- <asp:TemplateField HeaderText="ProductNo">
                        <HeaderTemplate>Product No</HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblProductNo" Text='<%#DataBinder.Eval(Container.DataItem,"Product No") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="PINO" HeaderStyle-CssClass="text-center" Visible="false" AccessibleHeaderText="PINO">
                                                    <HeaderTemplate>PI NO</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" Visible="false" ID="lblPINO" Text='<%#DataBinder.Eval(Container.DataItem,"PI NO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Description">
                                                    <HeaderTemplate>Description</HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="CountDate" HeaderStyle-CssClass="text-center" AccessibleHeaderText="CountDate">
                                                    <HeaderTemplate>Count Date</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCountDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Count Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="SystemStock" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="SystemStock">
                                                    <HeaderTemplate>System Stock</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSystemStock" Text='<%#DataBinder.Eval(Container.DataItem,"System Stock","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="CountStock" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="CountStock">
                                                    <HeaderTemplate>Count Stock</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCountStock" Text='<%#DataBinder.Eval(Container.DataItem,"Count Stock","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Variance" ItemStyle-CssClass="text-right" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Variance">
                                                    <HeaderTemplate>Variance</HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblVariance" Text='<%#DataBinder.Eval(Container.DataItem,"Variance","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>



                </div>

                <asp:Chart ID="Chart1" runat="server" Width="1000px" Visible="false">
                    <%--                    <Titles><asp:Title Text="Stock Variance">Stock Variance</asp:Title></Titles>--%>
                    <Series>
                        <asp:Series Name="series1" XValueMember="Product No" YValueMembers="System Stock"
                            LegendText="SystemStock" IsValueShownAsLabel="false" ChartArea="ChartArea1"
                            MarkerBorderColor="#DBDBDB">
                        </asp:Series>
                        <asp:Series Name="series2" XValueMember="Product No" YValueMembers="Count Stock"
                            LegendText="CountStock" IsValueShownAsLabel="false" ChartArea="ChartArea1"
                            MarkerBorderColor="#DBDBDB">
                        </asp:Series>
                        <asp:Series Name="series3" XValueMember="Product No" YValueMembers="Variance"
                            LegendText="Variance" IsValueShownAsLabel="false" ChartArea="ChartArea1"
                            MarkerBorderColor="#DBDBDB">
                        </asp:Series>

                    </Series>

                    <ChartAreas>
                        <asp:ChartArea Name="ChartArea1">
                            <AxisX Title="Product No"></AxisX>
                            <AxisY Title="Stock and Variance"></AxisY>
                        </asp:ChartArea>
                    </ChartAreas>

                </asp:Chart>



                </div>

                </span>

            </ContentTemplate>
        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd/mm/yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd/mm/yyyy' });

        }


        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvStockVariance").dataTable();

            $('#gvStockVariance').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvStockVariance').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>
</asp:Content>
