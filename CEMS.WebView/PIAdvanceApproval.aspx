<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PIAdvanceApproval.aspx.cs" Inherits="CEMS.WebView.PIAdvanceApproval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfUserID" runat="server" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:UpdatePanel runat="server" ID="TestID">
            <ContentTemplate>


                <div class="wrapper">
                    <div class="col-md-12">
                        <div class="panel pull-right">
                            <%--<header class="panel-heading">--%>
                            <span>
                                <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" OnClick="imgHelp_Click" ImageUrl="~/Images/symbol_help.png" /></span>
                            <%--</header>--%>
                        </div>
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger  ControlID="imgHelp"/>
            </Triggers>
        </asp:UpdatePanel>

        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading custom-tab dark-tab">
                        <ul class="nav nav-tabs">
                            <li class="active" onclick="gettab(1);" id="tab1">
                                <a href="#PODownload" data-toggle="tab">Pending Inventory</a>
                            </li>
                            <li class="" id="tab2">
                                <a href="#InvoiceData" onclick="gettab(2);" data-toggle="tab">Approved Inventory</a>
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

                                                <asp:GridView ID="gvPIPending" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" OnRowDataBound="gvPIPending_RowDataBound" OnRowCommand="gvPIPending_RowCommand" AutoGenerateColumns="false" runat="server">
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="PI DocumentNo" AccessibleHeaderText="PI DocumentNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPINo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PINo") %>' />
                                                                <asp:Label ID="lblPIDetailID" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Dealer" AccessibleHeaderText="Dealer">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="WareHouse" AccessibleHeaderText="WareHouse">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblWareHouse" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPIStatusId" runat="server" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' />
                                                                <asp:Label ID="lblPIStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PhyStatus") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                            <ItemTemplate>
                                                                <div class="divCreateButtonContainer">
                                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%#Eval("PIID") %>' CommandName="EditRow" CausesValidation="false"></asp:LinkButton>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>






                            <%--Design for Invoice Upload--%>
                            <div class="tab-pane" id="InvoiceData">
                                <div class="row">
                                    <div class="col-md-12">
                                        <section class="panel">
                                            <div class="panel-body">
                                                <div class="adv-table">
                                                    <asp:GridView ID="gvApporvedPI" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="PI DocumentNo" AccessibleHeaderText="PI DocumentNo">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPINo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PINo") %>' />
                                                                    <asp:Label ID="lblPIDetailID" Visible="false" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PIID") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:TemplateField HeaderText="Dealer" AccessibleHeaderText="Dealer">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblDealerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>


                                                            <asp:TemplateField HeaderText="WareHouse" AccessibleHeaderText="WareHouse">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblWareHouse" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPIStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"PhyStatus") %>' />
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
            $("#SoData").removeClass("active");
            $("#AccountStatementData").removeClass("active");
            if (tabitem == "tab1") {
                $("#PODownload").addClass("active");
            }
            else if (tabitem == "tab2") {
                $("#InvoiceData").addClass("active");
            }
            else if (tabitem == "tab3") {
                $("#SoData").addClass("active");
            }
            else if (tabitem == "tab4") {
                $("#AccountStatementData").addClass("active");
            }
            $("#" + tabitem).addClass("active");

        }



        function gettab(id) {
            alert[0];
            localStorage.setItem("tab", "tab" + id)

        }

        var data = "";


        function pageLoad() {


            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        }


        $(function () {
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvPIPending").dataTable();
            //$("#example1").dataTable();
            $('#gvPIPending').dataTable({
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
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvApporvedPI").dataTable();
            //$("#example1").dataTable();
            $('#gvApporvedPI').dataTable({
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

