<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestApproval_Factory.aspx.cs" Inherits="CEMS.WebView.SampleRequestApproval_Factory" %>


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
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>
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

                                    <br />
                                </header>
                                <div class="panel-body">



                                    <div class="row">



                                        <div class="panel-body">
                                            <div class="adv-table">

                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvSRListgridSalesRep"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvSRListgridSalesRep_RowCommand">
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>

                                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Request No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Request No">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestNo" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Created On" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Created On">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCreatedOn" Text='<%#DataBinder.Eval(Container.DataItem,"Created On") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <%--<asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="id">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Request No" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Request No">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleRequestNo" Text='<%#DataBinder.Eval(Container.DataItem,"SampleRequestNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Status Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStatusName" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Sample Quantity" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Quantity">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleQty" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>




                                                        <asp:TemplateField HeaderText="Request Date" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Request Date">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblRequestDate" Text='<%#DataBinder.Eval(Container.DataItem,"RequestDate") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Comment" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Comment">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDistributoreComment" Text='<%#DataBinder.Eval(Container.DataItem,"DistributoreComment") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="No Of Samples Requested" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="No Of Samples Requested">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNoOfSamples" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="No Of Samples Approved" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="No Of Samples Approved">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNoOfSamplesApproved" Text='<%#DataBinder.Eval(Container.DataItem,"QtyApprovedByHq") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                         <asp:TemplateField HeaderText="No Of Samples" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="No Of Samples">
                                                            <ItemTemplate>
                                                                <asp:TextBox runat="server" ID="txtSampleGiven"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Assign to HQ" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="AssigntoHQ" CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkAssigntoHQ" Text="Assign to HQ" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        --%>

                                                          <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Approve">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="cmdApprove"  CommandArgument='<%# Eval("SampleRequestNo") %>' runat="server" CausesValidation="false" ID="lnkcmApprove" Text="Approve" />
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


