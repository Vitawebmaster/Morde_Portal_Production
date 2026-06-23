<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ForecastAdmin.aspx.cs" Inherits="CEMS.WebView.ForecastAdmin" %>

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
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />

                    <div>
                        <header class="panel-heading">
                            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                        </header>
                    </div>
                    <div class="col-md-1 pull-right">
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upBL" DisplayAfter="0">
                            <ProgressTemplate>

                                <img src="Images/ajax-loader.gif" />

                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                    <asp:UpdatePanel ID="upBL" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="panel-body">

                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <asp:Label ID="lblForecastName" runat="server" Text="Forecast Name"></asp:Label>
                                            <asp:DropDownList ID="ddlForecastName" runat="server" CssClass="form-control" OnTextChanged="ddlForecastName_TextChanged" AutoPostBack="true"></asp:DropDownList>

                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ErrorMessage="**" ControlToValidate="ddlForecastName" runat="server" InitialValue="0" ValidationGroup="vgSubmit" />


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
                                            <asp:Label ID="lblDistributor" runat="server" Text="Distributor Name"></asp:Label>
                                            <asp:DropDownList ID="ddlDistributor" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>


                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <br />
                                            <span>
                                                <asp:Button ID="btnSubmit" CssClass="btn btn-primary" ValidationGroup="vgSubmit" runat="server" Text="View" OnClick="btnSubmit_Click" /></span>
                                            <span>
                                                <asp:Button ID="btnClear" CssClass="btn btn-primary" runat="server" Text="Clear" OnClick="btnClear_Click" /></span>
                                        </div>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-md-12">
                                        <section class="panel">
                                            <div>
                                                <table style="margin-top: 5px; margin-left: 18px; width: 100%">
                                                    <tr>
                                                        <%--<td style="padding-top:5px">--%>
                                                        <%--<header class="panel-heading">--%>
                                                        <td style="width: 15%">
                                                        <b><asp:Label class="text-center" ID="Label1" Text="Template Name:-" runat="server"></asp:Label></b>
                                                        </td>
                                                        <td style="width: 15%"><b>
                                                            <asp:Label class="text-center" ID="lblTitle" runat="server"></asp:Label></b> </td>
                                                        <td colspan="3" style="width: 25%"></td>
                                                        <td colspan="3" style="width: 45%"></td>
                                                    </tr>
                                                     <tr>
                                                        <td>
                                                            <b><asp:Label class="text-center" ID="Label2" Text="ASM Name:-" runat="server"></asp:Label></b>
                                                        </td>
                                                        <td>
                                                            <b><asp:Label class="text-center" ID="lblASMTitle" runat="server"></asp:Label><br /></b>
                                                        </td>
                                                        </tr>
                                                        <tr>
                                                        <td>
                                                            <b><asp:Label class="text-center" ID="Label3" Text="Distributor Name:-" runat="server"></asp:Label></b>
                                                        </td>
                                                        <td><b><asp:Label class="text-center" ID="lblDistributorTitle" runat="server"></asp:Label></b>
                                                        </td>                                                       
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-3" id="Div2" runat="server">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblStatus" Visible="false" runat="server" Text="Status"></asp:Label>
                                                        <asp:DropDownList ID="ddlStatus" runat="server" Visible="false" CssClass="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-md-6" id="Div1" runat="server">
                                                    <div class="form-group">
                                                        <asp:Label ID="lblComments" Visible="false" runat="server" Text="Comments"></asp:Label>
                                                        <asp:TextBox Visible="false" ID="txtComments" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>


                                            <%-- </header>--%>
                                            <div class="row">
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <div style="overflow: auto">
                                                            <asp:GridView runat="server" Width="100%" OnRowCommand="gvForecast_RowCommand" EmptyDataText="There Is No Record" CssClass="table table-striped table-bordered gvv" ID="gvForecast" AutoGenerateColumns="false" UseAccessibleHeader="true">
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

                                                                    <asp:TemplateField HeaderText=" " AccessibleHeaderText="Edit">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' Text="Edit" runat="server" />
                                                                        </ItemTemplate>
                                                                        <ItemStyle />
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>

                                                </div>
                                            </div>
                                        </section>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </section>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $("#collapseExample").hide();
        $(function () {
            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {

                $("#collapseExample").show();
                $("#row").hide();

                $("#btnAdd").val("Cancel");
            }
            else {
                $("#collapseExample").hide();

            }
        });
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#collapseExample").show();
            }
            else {
                $(this).val("Add New");
                $("#collapseExample").hide();
            }

        });
        $(document).ready(function () {

            $('div.setup-panel div a.btn-primary').trigger('click');
        });


        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvRole").dataTable();
            $('#gvRole').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvTransportType').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvRole').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>



</asp:Content>
