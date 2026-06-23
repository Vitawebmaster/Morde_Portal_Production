<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerAccountStatement.aspx.cs" Inherits="CEMS.WebView.DealerAccountStatement" %>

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        	   <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                             
                      
                    </header>
                </div>

                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">

                                <div class="panel-body">
                                    <div class="row">

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Debit Total : </label>

                                                    <asp:Label ID="lblDebit" Font-Bold="true" runat="server"></asp:Label></h4>


                                            </div>
                                        </div>
                                    <%--    </div>
                                         <div class="row">--%>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Credit Total : </label>

                                                    <asp:Label ID="lblCredit" Font-Bold="true" runat="server"></asp:Label></h4>

                                            </div>
                                        </div>
                                   <%--          </div>
                                         <div class="row">--%>

                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <h4>
                                                    <label>Net Amount : </label>
                                                    <asp:Label ID="lblNetAmount" Font-Bold="true" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                  

                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Customer Name</label>

                                                <asp:TextBox ID="txtCustomerName" runat="server" class="form-control" Placeholder="Customer Name" OnTextChanged="txtSearchTerm_TextChanged" AutoPostBack="true" />
                                               	    <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetCustomers"
                                                MinimumPrefixLength="1"
                                                CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                TargetControlID="txtCustomerName"
                                                UseContextKey="true"
                                                OnClientItemSelected="ClientItemSelected"
                                                CompletionListCssClass="completionList"
                                                CompletionListItemCssClass="listItem"
                                                CompletionListHighlightedItemCssClass="itemHighlighted">
                                            </cc1:AutoCompleteExtender>

                                            </div>
                                        </div>


                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>From Date</label>

                                                <asp:TextBox ID="txtFromDate" runat="server" class="form-control" Placeholder="From Date" />
                                            </div>
                                        </div>
                                        <div class="col-md-2">
                                            <div class="form-group">
                                                <label>To Date</label>

                                                <asp:TextBox ID="txtToDate" runat="server" class="form-control" Placeholder="To Date" />
                                            </div>
                                        </div>




                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <br />
                                                <asp:Button runat="server" ID="btnSaerch" OnClick="btnSaerch_Click"
                                                    Text="Search" CssClass="btn btn-primary" />

                                            

                                                <asp:Button runat="server" ID="btnClear" OnClick="btnClear_Click" Text="Clear" CssClass="btn btn-primary" />
                                                     <asp:Button runat="server" ID="btnPdf" OnClick="btnPdf_Click"
                                                    Text="Pdf" CssClass="btn btn-primary" />
                                            </div>
                                        </div>
                                         <div class="col-md-1 ">
                                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                                <ProgressTemplate>

                                                    <img src="Images/ajax-loader.gif" />

                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <section class="panel">

                                                <div class="panel-body">
                                                    <div class="adv-table">

                                                        <asp:GridView ID="gvDealerAccountStatement" EmptyDataText="There Is No Record" UseAccessibleHeader="true" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                                                            <Columns>

                                                                 <asp:TemplateField HeaderText="Customer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Customer Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCustomerName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                 <asp:TemplateField HeaderText="Document No" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Document No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDocumentno" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"docNO") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                               

                                                                <asp:TemplateField HeaderText="Document Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Document Date">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDocumentDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"date") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                               

                                                                <asp:TemplateField HeaderText="Document Type" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Document Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDocumenttype" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Documenttype") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <%--<asp:TemplateField HeaderText="Particulars" AccessibleHeaderText="Particulars">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblParticulars" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Text") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>--%>

                                                                <asp:TemplateField HeaderText="Debit Rs" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Debit Rs">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblDebitRs" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Debit Rs"	,"{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Credit Rs" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Credit Rs">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblCreditRs" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Cedit Rs","{0:n2}") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>


                                                            </Columns>
                                                        </asp:GridView>



                                                    </div>
                                                </div>
                                            </section>
                                        </div>
                                    </div>
                            </section>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
             <Triggers>
                                   
                                        <asp:PostBackTrigger ControlID="btnPdf" />
                                    </Triggers>
        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">

        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtFromDate").datepick({ dateFormat: 'dd M yyyy' });

        }
        $(document).ready(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvDealerAccountStatement").dataTable();
            $('#gvUser').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });


        });
        function ClientItemSelected(sender, e) {
            $get("<%=hfcustomerID.ClientID %>").value = e.get_value();
        }
    </script>
</asp:Content>

