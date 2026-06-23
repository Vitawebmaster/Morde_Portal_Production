<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CaseManagementList.aspx.cs" Inherits="CEMS.WebView.CaseManagementList" %>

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
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField runat="server" ID="hfDiscountID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfItemID" />
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">

                        <header class="panel-heading">

                            <span class="title-tools pull-right">
                                <asp:Button Text="Create" ID="btnAddNew" OnClick="btnAddNew_Click" CssClass="btn btn-new addNew" runat="server" />

                            </span>
                            <br />
                        </header>

                        <div class="row">
                            <%--  <div class="col-md-12">--%>

                            <header class="panel-heading">
                                <%-- MFPL Discount Matrix List--%>
                                <span class="tools pull-right"></span>
                            </header>
                            <br />
                            <%--   </div>--%>
                            <div class="panel-body">
                                <div class="adv-table" style="overflow-x: scroll">
                                    <%--<asp:Panel ID="DiscountP" runat="server" ScrollBars="Both" Width="200" Height="100"></asp:Panel>--%>
                                    <div class="display table table-striped" align="center">
                                        <%--  <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>--%>

                                        <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvCaseManagement" OnRowDataBound="gvCaseManagement_RowDataBound" OnRowCommand="gvCaseManagement_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                            <PagerStyle CssClass="gvPagerCss" />
                                            <Columns>
                                                <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                                                <%--<asp:TemplateField ItemStyle-Width="40px">

                                                <HeaderTemplate>
                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>--%>


                                                <asp:TemplateField HeaderText="Case ID" AccessibleHeaderText=" ID">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"Case ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"Customer Name") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <%--<asp:TemplateField HeaderText="Case Type Id" AccessibleHeaderText="Case Type Id">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCaseTypeId" Text='<%#DataBinder.Eval(Container.DataItem,"CaseTypeId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>

                                                <asp:TemplateField HeaderText="Case Type" AccessibleHeaderText="Case Type">
                                                    <ItemTemplate>

                                                        <asp:Label runat="server" ID="lblCaseType" Text='<%#DataBinder.Eval(Container.DataItem,"Case Type") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Created By" AccessibleHeaderText="Created By">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCreatedBy" Text='<%#DataBinder.Eval(Container.DataItem,"Created By") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assigned To" AccessibleHeaderText="Assigned To" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAssignedTo" Text='<%#DataBinder.Eval(Container.DataItem,"Assigned To") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Assigned To" AccessibleHeaderText="Assigned To">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblAssignedToName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Case status ID" AccessibleHeaderText="Case status ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" >
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCasestatusID" Text='<%#DataBinder.Eval(Container.DataItem,"Case status ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Case Status" AccessibleHeaderText="Case Status"  >
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCaseStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Case Status") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Creation Date" AccessibleHeaderText="Creation Date">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblCreationDate" Text='<%#DataBinder.Eval(Container.DataItem,"Creation Date") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                    <ItemTemplate>
                                                        <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("Case ID") %>' runat="server" ID="lnkEdit" Text="Edit" />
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
            </div>
        </div>
    </section>
    <script type="text/javascript">
        $("#collapseExample").hide();

        $(document).ready(function () {



            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("New");
                    $("#collapseExample").hide();
                }

            });





            $(function () {

                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvCaseManagement").dataTable();
                //$("#example1").dataTable();
                $('#gvDiscount').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });


            $(function () {

                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#collapseExample").show();

                    $("#btnAdd").val("Cancel");
                }

                else {
                    $("#collapseExample").hide();

                }
            });
        });
        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDiscount').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>
</asp:Content>
