<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ChequeReceiptARPayment.aspx.cs" Inherits="CEMS.WebView.ChequeReceiptARPayment" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
            <section class="content">
                <asp:ScriptManager ID="ScriptManager1" runat="server" />
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <div class="panel-body">
                                    <header>
                                        <br />
                                    </header>
                                    <br />
                                    <div role="form" class="forms-title">




                                        <div class="row">
                                            <div class="col-lg-3">
                                                <div class="form-group">
                                                    <label>Instrument No</label>
                                                    <asp:TextBox ID="txtInstrumentNo" class="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="**" SetFocusOnError="true" ValidationGroup="vgSubmit" ForeColor="Red" ControlToValidate="txtInstrumentNo" runat="server" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-lg-3">
                                                <div class="form-group">
                                                    <label>Bank Name</label>
                                                    <asp:TextBox ID="txtBankName" class="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="**" SetFocusOnError="true" ValidationGroup="vgSubmit" ForeColor="Red" ControlToValidate="txtBankName" runat="server" />
                                                </div>
                                            </div>

                                            <div class="col-lg-3">
                                                <div class="form-group">
                                                    <label>Branch Name</label>
                                                    <asp:TextBox ID="txtBranchName" class="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="**" SetFocusOnError="true" ValidationGroup="vgSubmit" ForeColor="Red" ControlToValidate="txtBranchName" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-lg-3">
                                                <div class="form-group">
                                                    <label>Instrument Amount</label>
                                                    <asp:TextBox ID="txtInstrumentAmount" Style='text-align: right' onkeypress="return onlyNumbers(this);" class="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="**" SetFocusOnError="true" ValidationGroup="vgSubmit" ForeColor="Red" ControlToValidate="txtInstrumentAmount" runat="server" />
                                                </div>
                                            </div>
                                        </div>



                                        <div class="row">

                                            <div class="col-md-1 pull-left ">
                                                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2" DisplayAfter="0">
                                                    <ProgressTemplate>

                                                        <img src="Images/ajax-loader.gif" />

                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </div>
                                            <div class="col-lg-1 pull-right">
                                                <br />
                                                <asp:Button ID="btnsearch" CssClass="btn btn-primary " ValidationGroup="vgSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                                            </div>

                                        </div>






                                    </div>
                                </div>
                            </div>





                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">

                                <div class="panel-body">
                                    <div class="adv-table">

                                        <asp:GridView runat="server" Width="100%" EmptyDataText="There is No Record" class="table table-bordered table-striped" ID="gvsoinstrument" AutoGenerateColumns="False" UseAccessibleHeader="true">

                                            <Columns>




                                                <asp:TemplateField HeaderText="Bank Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Bank Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBankName" Text='<%#DataBinder.Eval(Container.DataItem,"BankName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Branch Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Branch Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblBranchName" Text='<%#DataBinder.Eval(Container.DataItem,"BranchName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Cheque Number" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Instrument No">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInstrumentNo" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Instrument Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Instrument Amount">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInstrumentAmount" HeaderStyle-CssClass="text-center" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentAmount","{0:n2}") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Instrument Balance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Instrument Balance">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblInstrumentBalance" Text='<%#DataBinder.Eval(Container.DataItem,"InstrumentBalance","{0:n2}") %>'></asp:Label>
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
                </body>


                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">


        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }



    </script>
</asp:Content>


