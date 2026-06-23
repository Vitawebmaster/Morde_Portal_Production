<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestListForSalesEmployee.aspx.cs" Inherits="CEMS.WebView.SampleRequestListForSalesEmployee" %>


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

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="scriptdebit" runat="server"></asp:ScriptManager>

    <asp:UpdatePanel ID="dpe1" runat="server">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    <span class="title-tools pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="dpe1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </span>
                                     <asp:Button runat="server" ID="btnBack" OnClick="btnBack_Click" Visible="false" Text="Back" CssClass="btn btn-primary pull-left" />
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnNewVisit" OnClick="btnNewVisit_Click" Text="New" CssClass="btn btn-primary pull-right" />
                                           
                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">
                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowCommand="gvSampleRequestHeader_RowCommand" runat="server" ID="gvSampleRequestHeader"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="SampleRequestNo" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="SampleRequestNo">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestNo" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="WhenEntered" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="WhenEntered">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblWhenEntered" Text='<%#DataBinder.Eval(Container.DataItem,"WhenEntered") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Details" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Details">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Details" CommandArgument='<%# Eval("SampleRequestNo") %>' runat="server" CausesValidation="false" ID="lnkDetails" Text="Details" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>


                                    </div>


                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvSRListSalesRep"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvSRListSalesRep_RowCommand" OnRowDataBound="gvSRListSalesRep_RowDataBound">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sample Request id" Visible="false" SortExpression="Sample Request id" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Request id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestid" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Request No" SortExpression="Sample Request No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Request No">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestNo" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Customer Name" SortExpression="Customer Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" SortExpression="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status Name" SortExpression="Status Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Status Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStatusName" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Quantity" SortExpression="Sample Quantity" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Sample Quantity">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleQty" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Number of Samples" SortExpression="Number of Samples" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Number of Samples">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNumberofSamples" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Remaining Samples" SortExpression="Remaining Samples" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Remaining Samples">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRemainingSamples" Text='<%#DataBinder.Eval(Container.DataItem,"balanceQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Request Date" SortExpression="Request Date" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Request Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRequestDate" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Comment" SortExpression="Comment" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Comment">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDistributoreComment" Text='<%#DataBinder.Eval(Container.DataItem,"DistributoreComment") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Distribute Samples" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Distribute Samples">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="SampledUsed" Visible="false" CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkSampledUsed" Text="Distribute Samples" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <%--    <asp:TemplateField HeaderText="View" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="View">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="View" CommandArgument='<%# Eval("id") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">



    </script>

</asp:Content>

