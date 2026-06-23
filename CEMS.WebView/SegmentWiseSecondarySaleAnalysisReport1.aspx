<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SegmentWiseSecondarySaleAnalysisReport1.aspx.cs" Inherits="CEMS.WebView.SegmentWiseSecondarySaleAnalysisReport1" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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

        .hideGridColumn {
            display: none;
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
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:HiddenField runat="server" ID="hfProductId" />
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Header Data
                            <span class="tools pull-right">
                                <%--<div class="profile-pic pull-left">
                                    <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                </div>--%>
                                <a class="fa fa-chevron-down" href="javascript:;"></a>
                            </span>
                        </header>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <asp:UpdatePanel runat="server" ID="updatepanel4">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-3" id="Region" runat="server">
                                                <div class="form-group">
                                                    <label>Region</label>
                                                    <asp:DropDownList ID="ddlRegion" OnSelectedIndexChanged="ddlRegion_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="State" runat="server">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="ASM" runat="server">
                                                <div class="form-group">
                                                    <label>ASM</label>
                                                    <asp:DropDownList ID="ddlASM" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="Executive" runat="server">
                                                <div class="form-group">
                                                    <label>Executive</label>
                                                    <asp:DropDownList ID="ddlExecutive" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-3" id="dealer" runat="server">
                                                <div class="form-group">
                                                    <label runat="server" id="lbldealer">Distributor Name</label>

                                                    <asp:DropDownList ID="ddlDistributor" runat="server" class="form-control" />
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Date</label>
                                                    <asp:TextBox ID="txtFromDate" runat="server" class="form-control" Placeholder="From Date" />
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Date</label>

                                                    <asp:TextBox ID="txtToDate" runat="server" class="form-control" Placeholder="To Date" />
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <table>
                                                        <tr>
                                                            <br />
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                                                <asp:Button runat="server" ID="btnClear" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-primary" />
                                                            </td>
                                                            <td style="width: 15%">
                                                                <asp:ImageButton ToolTip="Download To Excel" ImageUrl="~/Images/download_to_excel.png" runat="server" ID="btnDownloadToExcel" OnClick="btnDownloadToExcel_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </div>
                                            </div>
                                            <div class="col-md-1 ">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="viewdata" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnDownloadToExcel" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </section>
                    <asp:UpdatePanel runat="server" Visible="true" ID="viewdata">
                        <ContentTemplate>
                            <div class="row">
                                <%--     <div class="col-md-12">--%>
                                <section class="panel">

                                    <%--      <div class="panel-body">--%>
                                    <div class="adv-table">
                                        <asp:GridView ID="gv_SegmentWiseSecondarySaleAnalysisReport1" OnRowDataBound="gv_SegmentWiseSecondarySaleAnalysisReport1_RowDataBound" EmptyDataText="There Is No Record"
                                            ShowFooter="true" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <FooterStyle Font-Bold="true" BackColor="#e4e4e4" HorizontalAlign="Right" />
                                            <Columns>

                                                <asp:TemplateField HeaderText="Segment" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Segment">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSegment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Segment") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        Total
                                                                <asp:Label ID="lbl_Segment" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="January (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="January">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJanuary" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"January") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_January" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="February (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="February">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFebruary" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"February") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_February" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="March (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="March">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMarch" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"March") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_March" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="April (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="April">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApril" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"April") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_April" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="May (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="May">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMay" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"May") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_May" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="June (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="June">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJune" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"June") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_June" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="July (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="July">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJuly" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"July") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_July" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="August (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="August">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAugust" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"August") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_August" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="September (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="September">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSeptember" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"September") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_September" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="October (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="October">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOctober" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"October") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_October" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="November (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="November">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNovember" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"November") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_November" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="December (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="December">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDecember" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"December") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_December" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Total (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotal" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Total") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_Total" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:GridView ID="gvSegmentWiseSecondarySaleAnalysisReport1" EmptyDataText="There Is No Record" OnRowDataBound="gvSegmentWiseSecondarySaleAnalysisReport1_RowDataBound"
                                            ShowFooter="true" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <FooterStyle Font-Bold="true" BackColor="#e4e4e4" HorizontalAlign="Right" />
                                            <Columns>

                                                <asp:TemplateField HeaderText="Segment" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Segment">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSegment1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Segment") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        Total
                                                                <asp:Label ID="lbl_Segment1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="January (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="January">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJanuary1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"January") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_January1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="February (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="February">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFebruary1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"February") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_February1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="March (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="March">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMarch1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"March") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_March1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="April (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="April">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblApril1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"April") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_April1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="May (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="May">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblMay1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"May") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_May1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="June (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="June">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJune1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"June") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_June1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="July (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="July">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblJuly1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"July") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_July1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="August (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="August">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAugust1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"August") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_August1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="September (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="September">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSeptember1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"September") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_September1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="October (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="October">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOctober1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"October") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_October1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="November (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="November">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblNovember1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"November") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_November1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="December (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="December">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDecember1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"December") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_December1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total (%)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotal1" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Total") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <FooterTemplate>
                                                        <asp:Label ID="lbl_Total1" runat="server" />
                                                    </FooterTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>




                                    </div>
                                    <%--    </div>--%>
                                </section>
                                <%--  </div>--%>
                            </div>
                            <!-- grid data-->
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }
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

        function openpopup() {

            setTimeout(function () {
                $("#popupopen").click();
            }, 1000);

        }


        function DisplayInfo(id) {


            var input = {
                "id": id
            };
            console.log(input);
            $.ajax({
                type: "POST",
                url: "PrimaryDeliveryPerformanceReport.aspx/DisplayInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    console.log(data.d);
                    $("#MyDetails").html(data.d);
                }
            });
        }

        function ClientItemSelectedProduct(sender, e) {
            $get("<%=hfProductId.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>





