<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ExpenseApproval_BackOffice.aspx.cs" Inherits="CEMS.WebView.ExpenseApproval_BackOffice" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">

                <asp:ScriptManager ID="ScriptManager1" runat="server" />
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" />
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <div class="panel-body">



                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lbl3" visible="false" runat="server">Expense Report Id</label>
                                                <asp:Label runat="server" Visible="false" ID="txtExpenseReportId" class="form-control">
                                                </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lbl2" visible="false" runat="server">Requested Amount</label>
                                                <asp:Label runat="server" Visible="false" ID="lblRequestedAmount" class="form-control">
                                                </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lbl1" visible="false" runat="server">Approved Amount</label>
                                                <asp:TextBox runat="server" Visible="false" AutoPostBack="true" ID="txtApprovedAmount" class="form-control">
                                                </asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                    ID="CutomerName111" ControlToValidate="txtAmountPaid" ValidationGroup="1" runat="server" />--%>
                                            </div>
                                        </div>


                                    </div>
                                    <div class="col-md-12">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="Label1" visible="false" runat="server">Comment</label>
                                                <asp:TextBox runat="server" Visible="false" AutoPostBack="true" ID="txtComment" Height="60px" TextMode="MultiLine" class="form-control">
                                                </asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-3 ">
                                            <div class="form-group">
                                                <br />

                                                <asp:Button runat="server" ID="btnApprove" Visible="false" OnClick="btnApprove_Click" ValidationGroup="1" CssClass="btn btn-primary" Text="Approve" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>


                    <div class="row">
                        <div class="col-md-12">

                            <div class="panel">
                                <header class="panel-heading">
                                    <br />
                                </header>
                                <div class="panel-body">

                                    <div class="adv-table">
                                        <asp:Panel ID="Panel1" runat="server">
                                            <asp:GridView ID="gvexpensesBO" runat="server" ShowHeader="true" UseAccessibleHeader="true" HeaderStyle-Font-Size="Medium" Font-Size="Medium"
                                                CssClass="table table-striped table-bordered" AutoGenerateColumns="false" OnRowCommand="gvexpensesBO_RowCommand">
                                                <Columns>
                                                    <asp:TemplateField AccessibleHeaderText="ExpReportID" HeaderText="ExpReportID">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblExpReportID" Text='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField AccessibleHeaderText="Creation Date" HeaderText="Creation Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblCreationDate" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Date") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Expense Date" HeaderText="Expense Date">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblExpenseDate" Text='<%#DataBinder.Eval(Container.DataItem,"Report_Name") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Employee" HeaderText="Employee">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblEmployee" Text='<%#DataBinder.Eval(Container.DataItem,"UserName") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Tour Name" HeaderText="Tour Name">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"Tour_Name") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField AccessibleHeaderText="Tour Type" HeaderText="Tour Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTourType" Text='<%#DataBinder.Eval(Container.DataItem,"TourDescription") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Amount Spend" HeaderText="Amount Spend">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAmountSpend" Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"Amount Spent")),2).ToString("#,##0.##") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField AccessibleHeaderText="Status " HeaderText="Status ">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManagerStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Manager Comment" HeaderText="Manager Comment">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManager_Comment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Paid Status" HeaderText="Paid Status">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPaidStatus" Text='<%#DataBinder.Eval(Container.DataItem,"PaidStatus") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Paid Amount" HeaderText="Paid Amount">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPaidAmount" Text='<%#Decimal.Round(Convert.ToDecimal(DataBinder.Eval(Container.DataItem,"AmountPaid")),2).ToString("#,##0.##") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Reject" HeaderText="Reject">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkReject" CommandName="Reject" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' CausesValidation="false" Text="Reject" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Approve" HeaderText="Approve">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkApprove" CommandName="Approve" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' CausesValidation="false" Text="Approve" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Details " HeaderText="Details ">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkDetails" CommandName="view" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"Exp_Report_ID") %>' CausesValidation="false" Text="Details" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>

                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

