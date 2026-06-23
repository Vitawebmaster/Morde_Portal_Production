<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SurveyList.aspx.cs" Inherits="CEMS.WebView.SurveyList" %>


<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <asp:UpdatePanel ID="upSurveyList" runat="server">
        <ContentTemplate>

            <section class="content" style="overflow-x: scroll">

                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">

                                <header class="panel-heading">
                                    Survey List
                         <span class="tools pull-right">

                             <asp:Button Text="New Survey" ID="btnAddSurvey" OnClick="btnAddSurvey_Click" CssClass="btn btn-primary" runat="server" />
                         </span>

                                </header>

                                <div class="panel-body" style="overflow-x: scroll;">
                                    <div class="row" style="margin-left: 69px;">
                                        <div class="col-md-7 btn-group pull-right">
                                            <a runat="server" id="btnStatusAll" onserverclick="btnStatusAll_Click" class="btn btn-default" >All</a>
                                            <a runat="server" id="btnStatusCreated" onserverclick="btnStatusCreated_Click" class="btn btn-default" >Created</a>
                                            <a runat="server" id="btnStatusReadyToAssign" onserverclick="btnStatusReadyToAssign_Click" class="btn btn-default" >ReadyToAssign</a>
                                            <a runat="server" id="btnStatusAssigned" onserverclick="btnStatusAssigned_Click" class="btn btn-default" >Assigned</a>
                                            <a runat="server" id="btnStatusSurveySent" onserverclick="btnStatusSurveySent_Click" class="btn btn-default" >Survey Sent</a>
                                            <a runat="server" id="btnStatusCompleted" onserverclick="btnStatusCompleted_Click" class="btn btn-default" >Complete</a>
                                        </div>
                                        <div class="col-md-5 info pull-right">
                                            <span class="pull-right">Filter by Status</span>
                                        </div>
                                    </div>
                                    <asp:GridView ID="gvSurveyList" DataKeyNames="ID" CssClass="table table-bordered table-striped gvv" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Survey Name" AccessibleHeaderText="Survey Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSurveyName" Text='<%#DataBinder.Eval(Container.DataItem,"SurveyName") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Created Date" AccessibleHeaderText="Created Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCreatedDate" Text='<%#(DataBinder.Eval(Container.DataItem,"WhenEntered").ToString()) %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStartDate" Text='<%#DataBinder.Eval(Container.DataItem,"StartDate") %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                <ItemTemplate>

                                                    <asp:Label ID="lblEndtDate" Text='<%#DataBinder.Eval(Container.DataItem,"EndDate") %>' runat="server"></asp:Label>

                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" Visible="false" ID="lblStatusID" Text='<%#DataBinder.Eval(Container.DataItem,"Status") %>' Font-Bold="true" />
                                                    <asp:Label ID="lblStatus" Text='<%#(DataBinder.Eval(Container.DataItem,"Title").ToString()) %>' runat="server"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Assign" AccessibleHeaderText="Assign">
                                                <ItemTemplate>
                                                    <%-- <a href="" style="color: #808080; text-decoration: none"><i class="fa fa-users"></i></a>--%>
                                                    <asp:Button Text="Assign" OnClick="btnAssign_Click" ID="btnAssign" CssClass="fa fa-users" runat="server" />
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="IbtnEdit" OnClick="IbtnEdit_Click" ImageUrl="~/Images/edit-pen-write-icon2.png" Height="20px" Width="20px" runat="server" />
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="View" AccessibleHeaderText="View">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="IbtnView" OnClick="IbtnView_Click" ImageUrl="~/Images/View-icon.png" Height="20px" Width="20px" runat="server" />
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Preview" AccessibleHeaderText="Preview">
                                                <ItemTemplate>
                                                    <asp:ImageButton OnClick="ibtnPriview_Click" ID="ibtnPriview" ImageUrl="~/Images/View-icon.png" Height="20px" Width="20px" runat="server" />
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Submit Survey" AccessibleHeaderText="Submit Survey">
                                                <ItemTemplate>
                                                    <asp:ImageButton OnClick="ibtnSubmit_Click" ID="ibtnSubmit" ImageUrl="~/Images/View-icon.png" Height="20px" Width="20px" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Close" AccessibleHeaderText="Close">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="ibtnClose" OnClick="ibtnClose_Click" ImageUrl="~/Images/images.png" Height="20px" Width="20px" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>


                                    </asp:GridView>

                                </div>
                            </div>
                        </div>

                    </div>


                </div>

            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">


        function pageLoad() {

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvSurveyList").dataTable();
            });

            //On UpdatePanel Refresh
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {

                prm.add_endRequest(function (sender, e) {

                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $("#ctl00_ContentPlaceHolder1_gvSurveyList").dataTable();
                    }
                });
            };

        };
        $(document).ready(function () {



            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvSurveyList").dataTable();


                //*      // Some time later....
                $('#ctl00_ContentPlaceHolder1_gvSurveyList').dataTable({
                    //"bFilter": false,

                    "bPaginate": true,
                    "bDestroy": true
                });


            });


        });



        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvSurveyList').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>
</asp:Content>
