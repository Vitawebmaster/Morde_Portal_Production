<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestList.aspx.cs" Inherits="CEMS.WebView.SampleRequestListaspx" %>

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
    <asp:UpdatePanel ID="up1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:ScriptManager ID="ScriptManager1" runat="server" />

                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    <div class="col-md-1 pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="up1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                    <div class="col-md-1 pull-right ">
                                        <asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new addNew" runat="server" />
                                    </div>
                                    <br />
                                </header>
                                <div class="panel-body">

                                    <div class="adv-table">
                                        <div class="chbSelAll">
                                            <asp:CheckBox runat="server" ID="CheckBox2" Visible="false" />
                                        </div>
                                        <asp:GridView ID="gvSampleSD" UseAccessibleHeader="true" AllowSorting="true" class="table table-bordered table-striped" AutoGenerateColumns="false" runat="server" OnRowCommand="gvSampleSD_RowCommand1">
                                            <Columns>


                                                <asp:TemplateField HeaderText="RequestNo" HeaderStyle-CssClass="text-center" AccessibleHeaderText="RequestNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSampleRequestNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Item Description" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Item Description">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sample Qty (Kg)" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Sample Qty (Kg)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSampleQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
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

            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvSampleSD").dataTable();
            $('#gvSampleSD').dataTable({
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
