<%@ Page Title="Landing Page" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="LandingPage" CodeBehind="LandingPage.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--<script type="text/javascript" >

        $(document).ready(function () {
            getCookie();            
        });

        function getCookie() {
            var splitResult = $.cookie("UserLoginCookie").split('&');
            console.log(splitResult);

            for (var i = 0; i < splitResult.length; i++) {

                var splitValue = splitResult[i].split('=');
                //Name
                if (splitValue[0] == 'Name') {
                    console.log(splitValue[1]);
                    $('#userNameHeader').html(splitValue[1]);
                    $('#userNameBody').html(splitValue[1]);                  
                }
                //Role
                if (splitValue[0] == 'RoleName') {
                    console.log(splitValue[1]);                    
                    $('#roleName').html(splitValue[1]);
                }

            }
         }
    </script>--%>
    <!--body wrapper start-->
    <div class="wrapper">
        <div class="col-md-12">
            <div class="row">
                <section class="panel">

                    <div class="col-md-12">

                        <div class="col-md-8">
                            <div class="row states-info">
                                <div class="col-md-6">
                                    <div class="panel red-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Purchase This Month</h4>
                                                    <span>
                                                        <asp:Label ID="lblPurchaseThisMonth" runat="server"></asp:Label></span>
                                                    <%--<asp:Label ID="" runat="server"></asp:Label>--%>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="panel blue-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Sales This Month</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblSalesThisMonth" runat="server"></asp:Label></span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="row states-info">

                                <div class="col-md-6">
                                    <div class="panel green-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>AR Balance</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblARBalance" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="panel yellow-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>AP Balance</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblAPBalance" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row states-info">

                                <div class="col-md-6">
                                    <div class="panel blue-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Month Collection</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblMonthCollection" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="panel red-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Open PO</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblOpenPORupees" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <%--      <div class="row">--%>
                            <div class="row states-info">
                                <%--     <div class="row">--%>
                                <div class="col-md-6">
                                    <div class="panel green-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Open SO</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblOpenSO" runat="server"></asp:Label></span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <%--       </div>--%>

                                <%--                        <div class="row">--%>
                                <div class="col-md-6">
                                    <div class="panel blue-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-8">
                                                    <h4>Stock Value</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblStockValue" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <%--        </div>--%>
                            </div>
                            <div class="row states-info">
                                <%--     <div class="row">--%>
                                <div class="col-md-6">
                                    <div class="panel yellow-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Open SO No.</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblOpenSONo" runat="server"></asp:Label></span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <%--                        </div>

                        <div class="row">--%>
                                <div class="col-md-6">
                                    <div class="panel green-bg">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-xs-12">
                                                    <h4>Open PO No.</h4>
                                                    <span class="state-title">
                                                        <asp:Label ID="lblOpenPO" runat="server"></asp:Label>
                                                    </span>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="panel-body">
                                <section id="unseen">

                                    <asp:Repeater runat="server" ID="childRepeater"  OnItemDataBound="childRepeater_ItemDataBound">
                                        <HeaderTemplate>
                                            <table class="table">
                                                <thead>
                                                    <tr>
                                                        <th class="text-center">My Favourite</th>
                                                    </tr>
                                                </thead>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tbody>
                                                <tr>
                                                    
                                                    <td>
                                                         <asp:Label Visible="false" ID="lblid" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>' />
                                                        <asp:HyperLink ID="hyperlink1" Font-Size="Larger" Font-Bold="true" runat="server" NavigateUrl='<%#"~/"+ DataBinder.Eval (Container.DataItem, "PageUrl")%>' Text='<%# DataBinder.Eval(Container.DataItem, "Title")%>'>
                                                        </asp:HyperLink>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </table>

                                        </FooterTemplate>
                                    </asp:Repeater>

                                </section>
                            </div>
                        </div>

                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Trends
                                    <span class="tools pull-right">
                                        <a href="javascript:;" class="fa fa-chevron-down"></a>
                                        <%--   <a href="javascript:;" class="fa fa-times"></a>--%>
                                    </span>
                                </header>
                                <div class="panel-body">
                                    <section id="unseen">
                                        <table class="table table-bordered table-striped table-condensed">
                                            <asp:GridView ID="gvMFPLTrends" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Month">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblMonth" Text='<%#DataBinder.Eval(Container.DataItem,"Month") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sales">
                                                        <ItemTemplate>

                                                            <asp:Label ID="lblSales" Text='<%#parseValueIntoCurrency(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Sales")))%>' runat="server"></asp:Label>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Purchase">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPurchase" Text='<%#parseValueIntoCurrency(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Purchase"))) %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Inventory (Kg)">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInventory" Text='<%#parseValueIntoCurrency(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Inventory"))) %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="AP Balance">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAPBalance" Text='<%#parseValueIntoCurrency(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"AP Balance"))) %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="AR Balance">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblARBalance" Text='<%#parseValueIntoCurrency(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"AR Balance"))) %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                            </asp:GridView>
                                            <%--<thead>
                                    <tr>
                                        <th>Month</th>
                                        <th>Sales</th>
                                        <th class="numeric">Purchase</th>
                                        <th class="numeric">Inventory</th>
                                        <th class="numeric">AP Balance</th>
                                        <th class="numeric">AR Balance</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>Nov</td>
                                        <td>4056784</td>
                                        <td class="numeric">5678654</td>
                                        <td class="numeric">5678111</td>
                                        <td class="numeric">1834562</td>
                                        <td class="numeric">1834562</td>
                                    </tr>
                                    <tr>
                                        <td>Dec</td>
                                        <td>5679497.6</td>
                                        <td class="numeric">3789429</td>
                                        <td class="numeric">4967432</td>
                                        <td class="numeric">9675423</td>
                                        <td class="numeric">9675423</td>
                                    </tr>
                                    <tr>
                                        <td>JAN</td>
                                        <td>3651105.6</td>
                                        <td class="numeric">2389711</td>
                                        <td class="numeric">4188991</td>
                                        <td class="numeric">897678</td>
                                        <td class="numeric">897678</td>
                                    </tr>
                                </tbody>--%>
                                        </table>
                                    </section>
                                </div>
                            </section>
                        </div>
                    </div>

                    <div class="row">


                        <div class="col-md-12">
                            <%--<section class="panel">
                            <header class="panel-heading">
                                Sales Chart
                        <span class="tools pull-right">
                            <a href="javascript:;" class="fa fa-chevron-down"></a>

                        </span>
                            </header>
                            <div class="panel-body">
                                <div id="visitors-chart">
                                    <div id="visitors-container" style="width: 100%; height: 358px; text-align: center; margin: 0 auto;">
                                    </div>
                                </div>
                            </div>
                        </section>--%>

                            <section class="panel">
                                <header class="panel-heading">
                                    Sales Chart
                        <span class="tools pull-right">
                            <a href="javascript:;" class="fa fa-chevron-down"></a>

                        </span>
                                </header>
                                <div class="panel-body">
                                    <div id="visitors-chart">
                                        <asp:Chart ID="Chart1" runat="server" Width="1000px">
                                            <%--                    <Titles><asp:Title Text="Stock Variance">Stock Variance</asp:Title></Titles>--%>
                                            <Series>
                                                <asp:Series Name="series1" XValueMember="Month" ChartType="Line" YValueMembers="Monthwise So Price"
                                                    LegendText="SystemStock" IsValueShownAsLabel="true" ChartArea="ChartArea1"
                                                    MarkerBorderColor="#DBDBDB">
                                                </asp:Series>
                                                <%--<asp:Series Name="series2" XValueMember="Month" YValueMembers="Count Stock"
                                    LegendText="CountStock" IsValueShownAsLabel="false" ChartArea="ChartArea1"
                                    MarkerBorderColor="#DBDBDB">
                                </asp:Series>
                                <asp:Series Name="series3" XValueMember="Description" YValueMembers="Variance"
                                    LegendText="Variance" IsValueShownAsLabel="false" ChartArea="ChartArea1"
                                    MarkerBorderColor="#DBDBDB">
                                </asp:Series>--%>
                                            </Series>

                                            <ChartAreas>
                                                <asp:ChartArea Name="ChartArea1">
                                                    <AxisX TitleForeColor="#0000ff" TitleFont="Calibri" Title="Months" IntervalOffsetType="Auto">
                                                        <MajorGrid Enabled="false" />
                                                    </AxisX>
                                                    <AxisY TitleForeColor="#0000ff" TitleFont="Calibri" Title="Monthwise Turn Over">
                                                        <MajorGrid Enabled="false" />
                                                    </AxisY>
                                                </asp:ChartArea>
                                            </ChartAreas>

                                        </asp:Chart>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>

                    <div class="row">
                        <div>
                            <div class="col-md-6">
                                <section class="panel">
                                    <header class="panel-heading">
                                        Top 5 Sales
                                    <span class="tools pull-right">
                                        <a href="javascript:;" class="fa fa-chevron-down"></a>
                                        <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                                    </span>
                                    </header>
                                    <div class="panel-body">
                                        <section id="unseen">

                                            <asp:GridView ID="gvSales" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>

                                        </section>
                                    </div>
                                </section>
                            </div>

                            <div class="col-md-6">
                                <section class="panel">
                                    <header class="panel-heading">
                                        TOP 5 Purchase
                                    <span class="tools pull-right">
                                        <a href="javascript:;" class="fa fa-chevron-down"></a>
                                        <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                                    </span>
                                    </header>
                                    <div class="panel-body">
                                        <section id="unseen">

                                            <asp:GridView ID="gvPurchase" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="true" runat="server"></asp:GridView>

                                        </section>
                                    </div>
                                </section>

                            </div>
                        </div>



                    </div>

                </section>
            </div>
        </div>
    </div>


    <!--body wrapper end-->

    <!-- jQuery Flot Chart-->
    <%-- <script src="js/flot-chart/jquery.flot.js"></script>
    <script src="js/flot-chart/jquery.flot.tooltip.js"></script>
    <script src="js/flot-chart/jquery.flot.resize.js"></script>
    <script src="js/flot-chart/jquery.flot.pie.resize.js"></script>
    <script src="js/flot-chart/jquery.flot.selection.js"></script>
    <script src="js/flot-chart/jquery.flot.stack.js"></script>
    <script src="js/flot-chart/jquery.flot.time.js"></script>
    <script src="js/main-chart.js"></script>--%>
</asp:Content>


