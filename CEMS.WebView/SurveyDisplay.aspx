<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind=" .aspx.cs" Inherits="CEMS.WebView.SurveyDisplay" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <%--<link href="Content/Site.css" rel="stylesheet" />--%>
    <div ng-app="CemsApp" >
   <%-- <ul>   
    <li class="menu-list hidden">
                        <a href="#"><i class="fa fa-calendar"></i> <span>Survey Management</span></a>
                        <ul class="sub-menu-list">
                            <li><a ui-sref="surveyHeader">Survey List</a></li>
                        </ul>
                    </li>
      </ul>--%>
       <div ui-view></div>
      </div>
    <script src="../script/angular.js"></script>
    <!--<script src="../script/angular-animate.min.js"></script>-->
    <script src="../script/angular-ui/ui-bootstrap-tpls.min.js"></script>
    <script src="../script/dirPagination.js"></script>
    <!--<script src="../script/angular-resource.js"></script>-->
    <script src="../App_TakeSurvey/Constants.js"></script>
    <script src="../App_TakeSurvey/CemsApp.Route.js"></script>
    <script src="../App_TakeSurvey/CemsApp.js"></script>
    <script src="../App_TakeSurvey/Constants.js"></script>
    <script src="../App_TakeSurvey/Contracts/HttpFactoryContracts.js"></script>
    <script src="../App_TakeSurvey/Contracts/CommonContracts.js"></script>
    <script src="../App_TakeSurvey/Contracts/Survey/SurveyContracts.js"></script>
    <script src="../App_TakeSurvey/Model/Survey/SurveyModels.js"></script>
    <script src="../App_TakeSurvey/CemsApp.Route.js"></script>
    <script src="../App_TakeSurvey/CemsApp.js"></script>
    <script src="../App_TakeSurvey/Controllers/Survey/SurveyControllers.js"></script>
    <script src="../App_TakeSurvey/Services/AsyncHttpFactory.js"></script>
    <script src="../App_TakeSurvey/Services/CommonServices.js"></script>
    <script src="../App_TakeSurvey/Services/Survey/SurveyService.js"></script>
    <script src="../script/angular-route.js"></script>
    <script src="../script/angular-ui-router.js"></script>
</asp:Content>
