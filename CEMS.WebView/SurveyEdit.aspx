<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SurveyEdit.aspx.cs" Inherits="CEMS.WebView.SurveyEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading" style="font-size: 20px">
                            Header Data
                    <span class="tools pull-right">
                        <!-- <button class="btn btn-primary" type="button" onClick="window.location.href='Assign.html'" >Assign To</button> -->
                        <!--<button class="btn btn-primary" type="button" onClick="window.location.href='CustomerFeedback.html'" >Create</button>-->
                        <br />
                    </span>
                        </header>
                        <div class="form">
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
                                            <asp:TextBox runat="server" TextMode="MultiLine" ID="txtSurveyDetails" Width="999px" Height="105px" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-md-10">
                                    </div>
                                        <div class="col-md-1">
                                <span class="pull-right">
                                    <a class="btn btn-primary" ng-click="vm.deleteSurveyHeader(surveyHeader.ID)">Delete</a>
                                </span>
                            </div>
                            <div class="col-md-1">
                                <span class="pull-right">
                                    <a class="btn btn-primary" ng-click="vm.updateHeader()" style="margin-right: 18px;">Save</a>
                                </span>
                            </div>
                                </div>
                            </div>
                        </div>
                    </div>

                     <div class="panel">
                    <header class="panel-heading" style="font-size:20px">
                        Build Questionnaire
                        <span class="tools pull-right">
                            <br />
                            <br />
                        </span>
                    </header>
                    <div  class="form" >
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label class="required"><strong>Control Type</strong></label>
                                        <asp:DropDownList runat="server" OnSelectedIndexChanged="ddlControlType_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" ID="ddlControlType" >
                                            
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="form-group">
                                        <label class="required"><strong>Mandatory</strong></label>
                                         <asp:DropDownList runat="server" CssClass="form-control" ID="ddlIsMandatory" >
                                             <asp:ListItem Value="1" Text="Yes" />
                                             <asp:ListItem Value="0" Text="No" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label class="required"><strong>Question</strong></label>
                                        <asp:TextBox runat="server" ID="txtDetails" CssClass="form-control" />
                                        <span class="error" ng-show="Form.Question.$touched && Form.Question.$invalid">The Question is required.</span>
                                    </div>
                                </div>
                            </div>
                            <div id="IsMultiLineTextBox">
                              
                                <div id="divMultiLineTextBox" runat="server" visible="false">
                                    <asp:GridView ID="gvMultilineTextbox" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText=" Multiline TextBox Control">
                                                <ItemTemplate>
                                                    <textarea></textarea>
                                                    <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"QuestionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText=" Question">
                                                <ItemTemplate>
                                                    <asp:Label Id="lbltxtAreaQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Question") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                 
                                </div>
                            </div>
                            <%---------------------------------%>
                            <div id="IsTextBox" runat="server" visible="false" >
                               
                                <div id="divTextBox" >
                                      <asp:GridView ID="gvTextBox" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText=" TextBox Control">
                                                <ItemTemplate>
                                                      <input type="text" />
                                                    <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"QuestionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText=" Question">
                                                <ItemTemplate>
                                                    <asp:Label Id="lbltxtAreaQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Question") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                
                                  
                                </div>
                            </div>
                            <div id="IsCheckBox" runat="server" visible="false">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <h4><label><strong>Enter title for CheckBox</strong></label></h4>
                                          <asp:TextBox ID="txtCheckBoxTitle" CssClass="form-control" runat="server" />
                                        </div>
                                    </div>
                                </div>
                              
                                <div id="divCheckBox" >
                                     <asp:GridView ID="gvCheckBoxControl" runat="server" class="table table-bordered table-striped" AutoGenerateColumns="false">
                                        <Columns>
                                             <asp:TemplateField HeaderText=" Check Box Control">
                                                <ItemTemplate>
                                                      <input type="checkbox" />
                                                    <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"OptionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText=" Question">
                                                <ItemTemplate>
                                                    <asp:Label Id="lbltxtAreaQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Tilte") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                 
                                </div>
                            </div>
                            
                            <div id="IsRadioButton" runat="server" visible="false">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <h4><label><strong>Enter title for Radio button</strong></label></h4>
                                            <asp:TextBox ID="txtRadioBtnTitle" CssClass="form-control" runat="server" />
                                        </div>
                                    </div>
                                </div>
                               
                                <div id="divRadioButton" >
                                 <asp:GridView ID="gvRadioButtonControl" class="table table-bordered table-striped" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText=" Radio Button Control">
                                                <ItemTemplate>
                                                      <input type="radio" />
                                                    <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"OptionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText=" Question">
                                                <ItemTemplate>
                                                    <asp:Label Id="lbltxtAreaQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Tilte") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            
                            <div id="IsDropDown" runat="server" visible="false">
                                <div class="row">

                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <h4><label><strong>Enter dropdown option value</strong></label></h4>
                                             <asp:TextBox ID="txtDropDwonTitle" CssClass="form-control" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <h4><label><strong>Enter Sequence number for value</strong></label></h4>
                                            <asp:TextBox ID="txtDropDownSequence" CssClass="form-control" runat="server" />
                                        </div>
                                    </div>
                                </div>
                               
                                <div id="divDropDown" >
                                 <asp:GridView ID="gvDropDownControl" runat="server" class="table table-bordered table-striped" AutoGenerateColumns="false">
                                        <Columns>
                                             <asp:TemplateField HeaderText=" Check Box Control">
                                                <ItemTemplate>
                                                      <select class="form-control" >
                                                    <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"OptionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText=" Name">
                                                <ItemTemplate>
                                                    <asp:Label Id="lbltxtAreaQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Tilte") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText=" Sequenc">
                                                <ItemTemplate>
                                                    <asp:Label Id="lblOptionNumber" Text='<%#DataBinder.Eval(Container.DataItem,"OptionNumber") %>' runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <%------------------------------------------------%>
                            <div class="row">
                                  <asp:Button ID="btnMultilineTextBox" runat="server"  OnClick="btnMultilineTextBox_Click" Text="Add" class="btn btn-primary" />
                            </div>
                            <div class="row" style="margin-top: 20px;margin-left: -13px;">
                                <div class="col-md-6" style="margin-right: 52px;"></div>
                         
                                <div class="col-md-2">
                                    <!--<button class="btn btn-primary pull-right" type="button" onClick="window.location.href=' .html'" >Save</button>-->
                                    <span class="pull-right">
                                        <asp:Button runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" ID="btnSubmit" Text="Save & End" />
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                    <div ng-if="vm.checkNull(surveyHeader.SurveyQuestion)">
                    <section class="panel">
                        <header class="panel-heading" style="font-size:20px">
                            Survey Questions List
                            <span class="tools pull-right">
                                <br />
                                <br />
                            </span>
                        </header>
                        <div class="panel-body">

                            <div id="dynamic-table_wrapper" class="dataTables_wrapper form-inline" role="grid">
                      
                                <asp:GridView runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped" ID="gvSurveyQuestionList">
                                    <Columns>
                                        <asp:TemplateField HeaderText="ID" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuestionID" Text='<%#DataBinder.Eval(Container.DataItem,"QuestionId") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Question">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuestion" Text='<%#DataBinder.Eval(Container.DataItem,"Question") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                           <asp:TemplateField HeaderText="Mandatory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsMandatory" Text='<%#DataBinder.Eval(Container.DataItem,"IsMandotry") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Control Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEnumName" Text='<%#DataBinder.Eval(Container.DataItem,"EnumName") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                           
                            </div>

                        </div>
                    </section>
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
