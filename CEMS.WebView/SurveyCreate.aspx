<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SurveyCreate.aspx.cs" Inherits="CEMS.WebView.SurveyCreate" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hfcustomerID" />
        <asp:HiddenField runat="server" ID="hfProductId" />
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
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <h4>
                                                    <label class="required"><strong>Survey Name</strong></label></h4>
                                                <asp:TextBox runat="server" class="form-control" ID="txtSurveyName" placeholder="Enter Survey Name" />

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">


                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Start Date</label>

                                                <asp:TextBox ID="txtStartDate" runat="server" class="form-control" Placeholder="To Date" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>End Date</label>

                                                <asp:TextBox ID="txtEndDate" runat="server" class="form-control" Placeholder="To Date" />
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label><strong>Details</strong></label>
                                                <asp:TextBox runat="server" TextMode="MultiLine" ID="txtDetails" Width="999px"  Height="105px" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                      <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                          
                                        <div id="dynamic-table_wrapper" class="dataTables_wrapper form-inline" role="grid">
                                            <%--table table-bordered table-striped--%>
                                            <asp:GridView ID="gvSurveyQuestions" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Id" DataField="ID" ReadOnly="true" />
                                                    <asp:BoundField HeaderText="Questions" DataField="Question" ReadOnly="true" />
                                                    <asp:BoundField HeaderText="Is Mandatory" DataField="IsMandotry" ReadOnly="true" />
                                                    <asp:BoundField HeaderText="Control Type" DataField="Control" ReadOnly="true" />
                                                    <asp:BoundField HeaderText="Created Date" DataField="CreatedAt" ReadOnly="true" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <span class="pull-right">
                                            <asp:Button runat="server" ID="btnSave" OnClick="btnSave_Click"
                                                Text="Save" class="btn btn-primary" Style="margin-right: 50px;" />
                                        </span>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </div>

            </ContentTemplate>

        </asp:UpdatePanel>
    </section>
    <script type="text/javascript">
        function pageLoad() {

            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        }

    </script>

</asp:Content>


