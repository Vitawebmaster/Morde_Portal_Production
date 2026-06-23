<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PhysicalInventoryList.aspx.cs" Inherits="CEMS.WebView.PhysicalInventoryList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <div class="panel-body" style="overflow-x: scroll">
                        <div class="adv-table">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                            </div>
                            <asp:GridView ID="gvPIList" runat="server" DataKeyNames="PINo" EmptyDataText="No Stock is available" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" Font-Size="Larger" PageSize="5" OnRowCommand="gvPIList_RowCommand">

                                <Columns>
                                     <asp:TemplateField HeaderText="PI ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="PI ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPIID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PI NO" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" AccessibleHeaderText="PI NO">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPINO" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PINo") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Created By" AccessibleHeaderText="Created By">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCreatedBy" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PI Date" AccessibleHeaderText="PI Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPIDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIDate") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhyStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PhyStatus") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="PDF" AccessibleHeaderText="PDF">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkGeneratePDF" OnClick="lnkGeneratePDF_Click" Text="Pdf" runat="server"></asp:LinkButton>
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
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvPIList").dataTable();
            //$("#example1").dataTable();
            $('#gvPIList').dataTable({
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
