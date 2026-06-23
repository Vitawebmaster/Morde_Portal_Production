<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorTargetList.aspx.cs" Inherits="CEMS.WebView.DistributorTargetList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfUserID" runat="server" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active" onclick="gettab(1);" id="tab1">
                                    <a href="#PODownload" data-toggle="tab">Create</a>
                                </li>
                                <li class="" id="tab2">
                                    <a href="#InvoiceData" onclick="gettab(2);" data-toggle="tab">Edit</a>
                                </li>

                            </ul>
                        </header>

                        <div class="panel-body">
                            <div class="tab-content">
                                <div class="tab-pane active" id="PODownload">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="table table-responsive">
                                                    <asp:GridView ID="GridView1" class="table table-bordered table-striped" OnRowCommand="GridView1_RowCommand" runat="server" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblNationalTargetID" Text='<%#DataBinder.Eval(Container.DataItem,"NationalTargetID") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Target Name" ItemStyle-CssClass="text-left">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblTargetName" Text='<%#DataBinder.Eval(Container.DataItem,"TargetName") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>



                                                            <asp:TemplateField HeaderText="For Year" ItemStyle-CssClass="text-left">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblForYear" Text='<%#DataBinder.Eval(Container.DataItem,"For Year") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-left">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total Tonns" ItemStyle-CssClass="text-right">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblTonns" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Total Revenue" ItemStyle-CssClass="text-right">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="lblRevenue" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue","{0:n2}") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Create" ItemStyle-CssClass="text-left">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton CommandName="Create" CommandArgument='<%# Eval("NationalTargetID") %>' runat="server" CausesValidation="false" ID="btnCreate" Text="Create" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>




                                <%--Design for Edit--%>
                                <div class="tab-pane" id="InvoiceData">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <asp:GridView ID="gvDistributorTarget" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDistributorTarget_RowCommand" OnRowDataBound="gvDistributorTarget_RowDataBound">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Target Name" ItemStyle-CssClass="text-left">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTargetName" Text='<%#DataBinder.Eval(Container.DataItem,"TargetName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="ASMName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblAsmName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                                <asp:TemplateField HeaderText="Distributor" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="For Year" ItemStyle-CssClass="text-left">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblForYear" Text='<%#DataBinder.Eval(Container.DataItem,"For Year") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Status" ItemStyle-CssClass="text-left">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Total Tonns" ItemStyle-CssClass="text-right">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblTonns" Text='<%#DataBinder.Eval(Container.DataItem,"Tonns","{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Total Revenue" ItemStyle-CssClass="text-right">
                                                                    <ItemTemplate>
                                                                        <asp:Label runat="server" ID="lblRevenue" Text='<%#DataBinder.Eval(Container.DataItem,"Revenue","{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Edit" ItemStyle-CssClass="text-left">

                                                                    <ItemTemplate>
                                                                        <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("ID") %>' runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </section>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </section>

    <script>
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () { getsavetab(); });
        function getsavetab() {
            $("#tab1").removeClass("active");
            var tabitem = localStorage.getItem("tab");
            $("#PODownload").removeClass("active");
            $("#InvoiceData").removeClass("active");

            if (tabitem == "tab1") {
                $("#PODownload").addClass("active");
            }
            else if (tabitem == "tab2") {
                $("#InvoiceData").addClass("active");
            }

            $("#" + tabitem).addClass("active");

        }

        function gettab(id) {
            alert[0];
            localStorage.setItem("tab", "tab" + id)

        }

        var data = "";

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_GridView1").dataTable();

            $('#GridView1').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvDistributorTarget").dataTable();
            $('#gvDistributorTarget').dataTable({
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




