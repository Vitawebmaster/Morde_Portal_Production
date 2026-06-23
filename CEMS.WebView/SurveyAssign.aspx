<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SurveyAssign.aspx.cs" Inherits="CEMS.WebView.SurveyAssign" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" />
    <asp:UpdatePanel runat="server" ID="upAssignSurvey">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">
                <div class="wrapper">
                    <!-- Customer Feedback  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading" style="font-size: 20px">
                                    Survey Name:-<asp:Label ID="lblSurveyName" runat="server" />
                                    <asp:Label ID="lblSurveyId" Visible="false" runat="server" />
                                    <span class="tools pull-right">
                                        <!-- <button class="btn btn-primary" type="button" onClick="window.location.href='Assign.html'" >Assign To</button> -->
                                        <!--<button class="btn btn-primary" type="button" onClick="window.location.href='CustomerFeedback.html'" >Create</button>-->
                                        <br />
                                    </span>
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label><strong>Start Date:-</strong></label>
                                                <asp:Label ID="lblStartDate" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label><strong>End Date:-</strong></label>
                                                <asp:Label ID="lblEndDate" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label><strong>Details</strong></label>
                                                <asp:Label ID="lblDetails" runat="server" />
                                            </div>
                                        </div>
                                    </div>

                                </div>
                            </section>
                            <div ng-if="vm.checkNull(SurveyData.SurveyQuestion)">
                                <section class="panel">
                                    <header class="panel-heading" style="font-size: 20px">
                                        Survey Questions List
                        <span class="tools pull-right">
                            <br />
                            <br />
                        </span>
                                    </header>
                                    <div class="panel-body">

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
                                </section>
                            </div>
                            <section class="panel">
                                <header class="panel-heading" style="font-size: 20px">
                                    Assign Survey
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label><strong>Assign To</strong></label>
                                                <div class="form-group">
                                                    <asp:DropDownList runat="server" ID="ddlAssignTo" CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label><strong>State</strong></label>
                                                <div class="form-group">
                                                    <asp:DropDownList runat="server" ID="ddlState" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label><strong>City</strong></label>
                                                <div class="form-group">
                                                    <asp:DropDownList runat="server" ID="ddlcity" CssClass="form-control">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                     <asp:Button Text="Add" class="btn btn-primary" ID="btnAdd" OnClick="btnAdd_Click" runat="server" />
                                    <div class="row">
                                        <div class="col-md-12">
                                            <label><strong>Emails</strong></label>
                                            <asp:TextBox runat="server" CssClass="form-control" TextMode="MultiLine" ID="txtEmails" />
                                        </div>
                                    </div>
                                 

                                    <%--table table-bordered table-striped--%>
                                    <asp:GridView ID="gvAssinmentDetails" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                        <Columns>
                                            <%--<asp:BoundField HeaderText="Id" DataField="ID" ReadOnly="true" />--%>
                                            <asp:BoundField HeaderText="AssignToId" Visible="false" DataField="AssignTo" ReadOnly="true" />
                                            <asp:BoundField HeaderText="StateCode" Visible="false" DataField="State" ReadOnly="true" />
                                            <asp:BoundField HeaderText="CityCode" Visible="false" DataField="City" ReadOnly="true" />
                                            <asp:BoundField HeaderText="AssignTo" DataField="AssignTo" ReadOnly="true" />
                                            <asp:BoundField HeaderText="State" DataField="State" ReadOnly="true" />
                                            <asp:BoundField HeaderText="City" DataField="City" ReadOnly="true" />

                                        </Columns>
                                    </asp:GridView>

                                    <div class="row">
                                        <span class="pull-right">
                                            <%--<button class="btn btn-primary" type="button" ng-click="vm.save()" style="margin-right: 20px">Submit</button>--%>
                                            <asp:Button Text="Submit" CssClass="btn btn-primary" ID="btnSubmit" OnClick="btnSubmit_Click" runat="server" />
                                        </span>
                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                    <!-- Leave applied list end -->
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
