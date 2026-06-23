<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleApprovalNew.aspx.cs" Inherits="CEMS.WebView.SampleApprovalNew" EnableEventValidation="false" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hfAdvReqId" runat="server" />
    <asp:HiddenField ID="hfUserID" runat="server" />
    <asp:HiddenField ID="hfStatusID" runat="server" />
    <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <!-- Pending & approved inventory start -->
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading custom-tab dark-tab">
                            <ul class="nav nav-tabs">
                                <li class="active">
                                    <a href="#Pending_Request" data-toggle="tab">Sample Approval Request</a>
                                </li>
                                <li class="">
                                    <a href="#Approved_Request" data-toggle="tab">Approved Sample Request</a>
                                </li>
                            </ul>
                        </header>
                        <div class="panel-body">
                            <div class="tab-content">

                                <div class="tab-pane active" id="Pending_Request">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div id="accordion" runat="server">
                                                <section class="panel">


                                                    <div class="panel-body">
                                                        <div class="adv-table">
                                                            <div class="table table-responsive no-padding" align="center" style="overflow-x: scroll">

                                                                <div class="chbSelAll">
                                                                    <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
                                                                </div>

                                                                <asp:GridView ID="gvSample" UseAccessibleHeader="true" OnRowDataBound="gvSample_RowDataBound" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server" OnRowCommand="gvSample_RowCommand">
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Sample Request ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblSampleRequestID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Sample Request No" AccessibleHeaderText="Sample Reques tNo">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblSampleRequestNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Request Date" AccessibleHeaderText="Request Date">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="ItemID" AccessibleHeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"itemID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="ItemNo" AccessibleHeaderText="ItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Warehouse Name" AccessibleHeaderText="Warehouse Name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblWHName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="WH ID" AccessibleHeaderText="WH ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblWHID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Sample size (gm)" AccessibleHeaderText="Sample size (gm)">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblSamplesize" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Samplesize") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Base Unit" AccessibleHeaderText="Base Unit" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblBaseUnit" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUnit") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="No Of Sample" AccessibleHeaderText="No Of Sample">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblNoOfSample" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="Sample Qty (Kg)" AccessibleHeaderText="Sample Qty (Kg)">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblSampleQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField HeaderText="UOM" AccessibleHeaderText="UOM" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="UOM ID" AccessibleHeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Status Name" AccessibleHeaderText="Status Name">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblStatusName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Approve/Reject" AccessibleHeaderText="Approve/Reject">

                                                                            <ItemTemplate>
                                                                                <div class="divCreateButtonContainer">
                                                                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="EditRow" CommandArgument='<%#Eval("SampleRequestID") %>'></asp:LinkButton>
                                                                                    <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                                                </div>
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
                                </div>

                                <div class="tab-pane" id="Approved_Request">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">
                                                <div class="panel-body">
                                                    <div class="adv-table">
                                                        <div class="table table-responsive no-padding" align="center" style="overflow-x: scroll">

                                                            <div class="chbSelAll">
                                                                <asp:CheckBox runat="server" ID="CheckBox2" Visible="false" />
                                                            </div>

                                                            <asp:GridView ID="gvApproveSample" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" runat="server">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="Sample Request ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblSampleRequestID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>


                                                                    <asp:TemplateField HeaderText="Customer Name" AccessibleHeaderText="Customer Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Sample Request No" AccessibleHeaderText="Sample Request No">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblSampleRequestNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Request Date" AccessibleHeaderText="Request Date">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRequestDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDescription" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="ItemID" AccessibleHeaderText="ItemID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblItemID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"itemID") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="ItemNo" AccessibleHeaderText="ItemNo" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblItemNo" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Warehouse Name" AccessibleHeaderText="Warehouse Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblWHName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="WH ID" AccessibleHeaderText="WH ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblWHID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"WHID") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Sample size (gm)" AccessibleHeaderText="Sample size (gm)">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblSamplesize" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Samplesize") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Base Unit" AccessibleHeaderText="Base Unit" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblBaseUnit" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUnit") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="No Of Sample" AccessibleHeaderText="No Of Sample">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblNoOfSample" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="Sample Qty (Kg)" AccessibleHeaderText="Sample Qty (Kg)">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblSampleQty" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField HeaderText="UOM" AccessibleHeaderText="UOM" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblUOM" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="UOM ID" AccessibleHeaderText="UOM ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblUOMID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Status Name" AccessibleHeaderText="Status Name">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblStatusName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--              <asp:TemplateField HeaderText="Approve/Reject" AccessibleHeaderText="Edit">

                                                                        <ItemTemplate>
                                                                            <div class="divCreateButtonContainer">
                                                                                <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>"></asp:LinkButton>
                                                                               
                                                                            </div>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </div>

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
    <%--    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
        <ContentTemplate>--%>

    <script type="text/javascript">


        $(function () {
            $(".no-print").hide();
         
            $("#ctl00_ContentPlaceHolder1_gvSample").dataTable();
       
            $('#gvSample').dataTable({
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

            $("#ctl00_ContentPlaceHolder1_gvApproveSample").dataTable();

            $('#gvApproveSample').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });






      
    </script>

    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
