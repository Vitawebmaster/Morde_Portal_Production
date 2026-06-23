<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ForecastCountReport.aspx.cs" Inherits="CEMS.WebView.ForecastCountReport" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />

                    <div align="center">
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <asp:UpdatePanel ID="upBL" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="panel-body">

                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="lblForecastName" runat="server" Text="Forecast Name"></asp:Label>
                                            <asp:DropDownList ID="ddlForecastName" runat="server" AutoPostBack="true" CssClass="form-control" OnTextChanged="ddlForecastName_TextChanged"></asp:DropDownList>

                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="ddlForecastName" runat="server" InitialValue="0" ValidationGroup="vgSubmit" />--%>
                                        </div>
                                    </div>

                                    <%--    <div class="col-md-2" id="asm">

                                        <div class="form-group">
                                            <asp:Label ID="lblASMName" runat="server" Text="ASM Name"></asp:Label>
                                            <asp:DropDownList ID="ddlASMName" runat="server" CssClass="form-control"></asp:DropDownList>

                                        </div>
                                    </div>--%>

                                    <div class="col-md-2" id="asm" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblASMName" runat="server" Text="ASM Name"></asp:Label>
                                            <asp:DropDownList ID="ddlASMName" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlASMName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-md-2" id="Distributor" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblDistributor" runat="server" Text="Distributor Name" ></asp:Label>
                                            <asp:DropDownList ID="ddlDistributor" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2" id="Items" runat="server">
                                        <div class="form-group">
                                            <asp:Label ID="lblItems" runat="server" Text="Item Name"></asp:Label>
                                            <asp:DropDownList ID="ddlItems" runat="server" CssClass="form-control" AutoPostBack="true"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <%--        <div class="col-md-2" id="dealer">
                                        <div class="form-group">
                                            <asp:Label ID="lblDistributor" runat="server" Text="Distributor Name"></asp:Label>
                                            <asp:DropDownList ID="ddlDistributor" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>--%>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button ID="btnSubmit" CssClass="btn btn-primary" ValidationGroup="vgSubmit" runat="server" Text="View" OnClick="btnSubmit_Click" />
                                            &nbsp;
                                              <asp:Button ID="btnClear" CssClass="btn btn-primary" runat="server" Text="Clear" OnClick="btnClear_Click" />
                                            
                                        </div>
                                        </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <br />
                                            <asp:Button ID="btnDownload" CssClass="btn btn-primary" runat="server" Text="Download To Excel" OnClick="btnDownload_Click" />
                                        </div>                                   
                                </div></div>


                                <div class="row">
                                    <div class="col-md-12">
                                        <section class="panel">
                                            <div>

                                                <header class="panel-heading" style="min-height: 10px">

                                                    <asp:Label Width="14%" ID="Label1" Text="Template Name" runat="server"></asp:Label>

                                                    <asp:Label class="text-center" ID="lblTitle" runat="server"></asp:Label><br />


                                                    <asp:Label Width="14%" ID="Label2" Text="ASM Name" runat="server"></asp:Label>

                                                    <asp:Label class="text-center" ID="lblASMTitle" runat="server"></asp:Label><br />


                                                    <asp:Label Width="14%" ID="Label3" Text="Distributor Name" runat="server"></asp:Label>

                                                    <asp:Label class="text-center" ID="lblDistributorTitle" runat="server"></asp:Label><br />

                                                    <asp:Label Width="14%" ID="Label4" Text="Item Name" runat="server"></asp:Label>

                                                    <asp:Label class="text-center" ID="lblItemsTitle" runat="server"></asp:Label>



                                                    <div class="col-md-1 pull-right">
                                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upBL" DisplayAfter="0">
                                                            <ProgressTemplate>

                                                                <img src="Images/ajax-loader.gif" />

                                                            </ProgressTemplate>
                                                        </asp:UpdateProgress>
                                                    </div>

                                                </header>
                                            </div>

                                            <div class="panel-body">
                                                <div class="adv-table">
                                                    <div style="overflow: auto">
                                                        <asp:GridView runat="server" Width="100%" EmptyDataText="There Is No Record" CssClass="table table-striped table-bordered gvv" ID="gvForecast" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                            <PagerStyle CssClass="gvPagerCss" />
                                                            <Columns>

                                                                <asp:TemplateField Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                    </ItemTemplate>

                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderID" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" Visible="false" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField Visible="false">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTemplateID" Text='<%#DataBinder.Eval(Container.DataItem,"TemplateID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderTemplateID" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" Visible="false" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>





                                                                <asp:TemplateField HeaderText="TemplateName" HeaderStyle-CssClass="text-center" SortExpression="TemplateName" AccessibleHeaderText="TemplateName">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTemplateName" Text='<%#DataBinder.Eval(Container.DataItem,"TemplateName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="DealerID" Visible="false" HeaderStyle-CssClass="text-center" SortExpression="DealerID" AccessibleHeaderText="DealerID">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Dealer Name" HeaderStyle-CssClass="text-center" SortExpression="Dealer Name" AccessibleHeaderText="Dealer Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ASM Name" HeaderStyle-CssClass="text-center" SortExpression="ASM Name" AccessibleHeaderText="ASM Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblASMName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Item Name" HeaderStyle-CssClass="text-center" SortExpression="Item Name" AccessibleHeaderText="Item Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblItemName" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" SortExpression="Status" AccessibleHeaderText="Status">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblMonthOneQty" Text='<%#DataBinder.Eval(Container.DataItem,"MonthOneQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderStartMonth" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblMonthTwoQty" Text='<%#DataBinder.Eval(Container.DataItem,"MonthTwoQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderBetweenMonth" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblMonthThreeQty" Text='<%#DataBinder.Eval(Container.DataItem,"MonthThreeQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderTemplate>
                                                                        <asp:Label ID="lblHeaderEndMonth" runat="server" Font-Bold="true" HeaderStyle-CssClass="text-center" />
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>



                                                                <asp:TemplateField HeaderText="W1" HeaderStyle-CssClass="text-center" SortExpression="WeekOneQty" AccessibleHeaderText="WeekOneQty">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblWeekOneQty" Text='<%#DataBinder.Eval(Container.DataItem,"WeekOneQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="W2" HeaderStyle-CssClass="text-center" SortExpression="WeekTwoQty" AccessibleHeaderText="WeekTwoQty">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblWeekTwoQty" Text='<%#DataBinder.Eval(Container.DataItem,"WeekTwoQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="W3" HeaderStyle-CssClass="text-center" SortExpression="WeekThreeQty" AccessibleHeaderText="WeekThreeQty">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblWeekThreeQty" Text='<%#DataBinder.Eval(Container.DataItem,"WeekThreeQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="W4" HeaderStyle-CssClass="text-center" SortExpression="WeekFourQty" AccessibleHeaderText="WeekFourQty">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblWeekFourQty" Text='<%#DataBinder.Eval(Container.DataItem,"WeekFourQty") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="W5" HeaderStyle-CssClass="text-center" SortExpression="WeekFiveQty" AccessibleHeaderText="WeekFourQty">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblWeekFiveQty" Text='<%#DataBinder.Eval(Container.DataItem,"WeekFiveQty") %>'></asp:Label>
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
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnDownload" />
                        </Triggers>
                    </asp:UpdatePanel>
                </section>
            </div>
        </div>
    </div>
</asp:Content>
