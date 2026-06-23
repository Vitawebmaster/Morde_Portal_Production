<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DiscountRequestList.aspx.cs" Inherits="CEMS.WebView.DiscountRequestList" %>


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
                                    <span class="title-tools pull-right">
                                        <asp:Button runat="server" ID="btnNew" OnClick="btnNew_Click" Text="New" CssClass="btn btn-primary pull-right" />

                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">



                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvDiscountRequestList"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" >
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Id" Visible="false" SortExpression="Id" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblId" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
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

                                                        <asp:TemplateField HeaderText="Discount Name" SortExpression="Discount Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Discount Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountName" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Type" SortExpression="Discount Type" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Discount Type">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountType" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountType") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Discount Value" SortExpression="Discount Value" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="Discount Value">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDiscountValue" Text='<%#DataBinder.Eval(Container.DataItem,"DiscountValue") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="From Date" SortExpression="From Date" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="From Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"FromDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="To Date" SortExpression="To Date" HeaderStyle-CssClass="GridHeader" ItemStyle-HorizontalAlign="Right" AccessibleHeaderText="To Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblToDate" Text='<%#DataBinder.Eval(Container.DataItem,"ToDate") %>'></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">



    </script>

</asp:Content>


