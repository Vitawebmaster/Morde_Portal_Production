<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SampleRequestForSalesEmployeeApprovalList.aspx.cs" Inherits="CEMS.WebView.SampleRequestForSalesEmployeeApprovalList" %>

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
                                     <asp:Button ID="btnDistribution" runat="server" OnClick="btnDistribution_Click"  Text="View The Distribution" CssClass="btn btn-primary pull-left" />
                                    <span class="title-tools pull-right">
                                        <asp:Button ID="btnback" runat="server" Visible="false" OnClick="btnback_Click" Text="Back" CssClass="btn btn-primary" />
                                        <asp:Button ID="btnAssignBackToSalesTeam" runat="server" Visible="false" OnClick="btnAssignBackToSalesTeam_Click" Text="AssignBackToSalesTeam" CssClass="btn btn-primary" />
                                    </span>
                                    <br />
                                </header>
                                <div class="panel-body">
                                    
                                    <div class="row">
                                     <div class="panel-body">
                                            <div class="adv-table" >
                                                <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvview"
                                                    AutoGenerateColumns="false" UseAccessibleHeader="true" >
                                                    <PagerStyle CssClass="gvPagerCss" />
                                                    <Columns>
                                                              <asp:TemplateField HeaderText="Select">
                                                            <HeaderTemplate>
                                                                <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkbox" runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="id">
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

                                                        <asp:TemplateField HeaderText="No Of samples" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="No Of samples">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNoOfsamples" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                          <asp:TemplateField HeaderText="QtyApprovedByHq" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="QtyApprovedByHq">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblQtyApprovedByHq" Text='<%#DataBinder.Eval(Container.DataItem,"QtyApprovedByHq") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                          <asp:TemplateField HeaderText="QtyApprovedByFactory" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="QtyApprovedByFactory">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblQtyApprovedByFactory" Text='<%#DataBinder.Eval(Container.DataItem,"QtyApprovedByFactory") %>'></asp:Label>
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


                                     <%--                   <asp:TemplateField HeaderText="Assign Back To Sales Team" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Assign Back To Sales Team">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="AssignBackToSalesTeam"  CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkAssignBackToSalesTeam1" Text="Assign Back To Sales Team" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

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



                                                        <%--     <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Customer Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                        <%--     <asp:TemplateField HeaderText="Description" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                        <%--    <asp:TemplateField HeaderText="Status Name" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Status Name">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblStatusName" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                        <%--       <asp:TemplateField HeaderText="Sample Quantity" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="Sample Quantity">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblSampleQty" Text='<%#DataBinder.Eval(Container.DataItem,"SampleQty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="No Of samples" HeaderStyle-CssClass="GridHeader" AccessibleHeaderText="No Of samples">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblNoOfsamples" Text='<%#DataBinder.Eval(Container.DataItem,"NoOfSample") %>'></asp:Label>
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

                                                        <asp:TemplateField HeaderText="Reject" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Edit">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Reject" CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkReject" Text="Reject" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Assign to factory" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="View">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="Assigntofactory" CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkAssigntofactory" Text="Assign to factory" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                        <asp:TemplateField HeaderText="Assign Back To Sales Team" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Assign Back To Sales Team">

                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="AssignBackToSalesTeam" Visible="false" CommandArgument='<%# Eval("SampleRequestID") %>' runat="server" CausesValidation="false" ID="lnkAssignBackToSalesTeam" Text="Assign Back To Sales Team" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>

                                                        <asp:TemplateField HeaderText="Approve" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Approve">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="cmdApprove" Visible="false" CommandArgument='<%# Eval("SampleRequestNo") %>' runat="server" CausesValidation="false" ID="lnkcmApprove" Text="Approve" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Assign Back to Sales Team" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="Assign Back to Sales Team">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="AssignBacktoSalesTeam" Visible="false" CommandArgument='<%# Eval("SampleRequestNo") %>' runat="server" CausesValidation="false" ID="lnkAssignBacktoSalesTeam" Text="Assign Back to Sales Team" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                      <%--  <asp:TemplateField HeaderText="View Distribution" HeaderStyle-CssClass="GridHeader" ItemStyle-CssClass="text-center" AccessibleHeaderText="View">
                                                            <ItemTemplate>
                                                                <asp:LinkButton CommandName="view" CommandArgument='<%# Eval("SampleRequestNo") %>' runat="server" CausesValidation="false" ID="lnkview" Text="View" />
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

    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="MyDetails" class="modal fade">
    </div>
    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvview').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                    if (this.disabled) {
                        this.checked = false;
                    }
                }
            });
        }

    </script>

</asp:Content>


