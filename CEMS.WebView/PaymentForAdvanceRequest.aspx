<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="PaymentForAdvanceRequest.aspx.cs" Inherits="CEMS.WebView.PaymentForAdvanceRequest" %>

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
                                                <label id="lbl3" runat="server" visible="false">Expense Report Id</label>
                                                <asp:Label runat="server" Visible="false" ID="lblReportId" class="form-control">
                                                </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lbl2" runat="server" visible="false">Amount</label>
                                                <asp:Label runat="server" Visible="false" ID="lblReportAmount" class="form-control">
                                                </asp:Label>
                                            </div>
                                        </div>

                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label id="lbl1" runat="server" visible="false">Paid Amount</label>
                                                <asp:TextBox runat="server" Visible="false" AutoPostBack="true" ID="txtAmountPaid" class="form-control">
                                                </asp:TextBox>
                                                <asp:RequiredFieldValidator ErrorMessage="***" SetFocusOnError="true"
                                                    ID="CutomerName111" ControlToValidate="txtAmountPaid" ValidationGroup="1" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-md-3 ">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnMakePayment" Visible="false" OnClick="btnMakePayment_Click" ValidationGroup="1" CssClass="btn btn-primary" Text="Make Payment" />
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
                                <div class="panel-body">
                                    <div class="adv-table">
                                        <asp:Panel ID="Panel1" runat="server">
                                            <asp:GridView ID="gvPaymentForAdvanceRequest" runat="server" ShowHeader="true" 
                                                UseAccessibleHeader="true" HeaderStyle-Font-Size="Medium" Font-Size="Medium" 
                                                CssClass="table table-striped table-bordered" AutoGenerateColumns="false"
                                                OnRowCommand="gvPaymentForAdvanceRequest_RowCommand" OnRowDataBound="gvPaymentForAdvanceRequest_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField AccessibleHeaderText="Adv_Req_Id" HeaderText="Adv_Req_Id">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAdv_Req_Id" Text='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField AccessibleHeaderText="Requested On" HeaderText="Requested On">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRequestedOn" Text='<%#DataBinder.Eval(Container.DataItem,"Requested On") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="AdvAmmountRequest" HeaderText="AdvAmmountRequest">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAdvAmmountRequest" Text='<%#DataBinder.Eval(Container.DataItem,"AdvAmmountRequest") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Manager_Status" HeaderText="Manager_Status">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManager_Status" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Status") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="Manager_Comment" HeaderText="Manager_Comment">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblManager_Comment" Text='<%#DataBinder.Eval(Container.DataItem,"Manager_Comment") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                        <asp:TemplateField AccessibleHeaderText="Paid Status" HeaderText="Paid Status">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPaidStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Financial_Status") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    
                                                    <asp:TemplateField AccessibleHeaderText="Amount Paid" HeaderText="Amount Paid">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblAmountPaid" Text='<%#DataBinder.Eval(Container.DataItem,"Financial_Amount") %>' runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField AccessibleHeaderText="pay " HeaderText="pay ">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkpay" CommandName="pay" CommandArgument='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>' CausesValidation="false" Text="Pay" runat="server" />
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
