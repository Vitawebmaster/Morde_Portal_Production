<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TaskManagement.aspx.cs" Inherits="CEMS.WebView.TaskManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="js/fullcalendar/fullcalendar.css" rel="stylesheet" />
    <link href="js/fullcalendar/bootstrap-fullcalendar.css" rel="stylesheet" />
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
        <!--body wrapper start-->
        <div class="wrapper">

            <!-- page start-->
            <div class="row mtop20">
                <aside class="col-md-3">
                    <h4 class="drg-event-title">Assign Task</h4>
                    <div id='external-events'>
                        <!-- Task input starts -->
                        <div class="form-group">
                            <label><i class="fa fa-plus"></i>Add Task</label>
                            <br />
                            <asp:TextBox ID="txtAddTask" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Assign To</label>
                            <br />
                            <asp:TextBox runat="server" ID="txtAssignTo" placehoder="Enter Assignee" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label>Task Date</label>
                            <br />
                            <input class="form-control form-control-inline input-medium default-date-picker" size="16" type="text" value="" />
                        </div>
                        <!-- Task input ends -->
                        <p class="border-top drp-rmv">
                            <button type="button" class="btn btn-new">Add Task</button>
                        </p>
                        <br />
                    </div>
                </aside>
                <aside class="col-md-9">
                    <section>
                        <div id="fullcal" class="has-toolbar"></div>
                    </section>
                </aside>

            </div>
        </div>
    </section>

    <script src="js/fullcalendar/fullcalendar.min.js"></script>
    <script src="js/external-dragging-calendar.js"></script>
 

</asp:Content>
