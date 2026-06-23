<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="MeetingPlan.aspx.cs" Inherits="CEMS.WebView.MeetingPlan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<link href="js/fullcalendar/bootstrap-fullcalendar.css" rel="stylesheet" />   
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<section class="content">
    <!--body wrapper start-->
        <div class="wrapper">

            <!-- page start-->
            <div class="row mtop20">
            
                <aside class="col-md-3">
                   <h3 class="drg-event-title">  <strong>TOUR PLAN</strong></h3>
                    <div id='external-events'>
                        
                    	<div class="form-group">
                        <label>Tour Name</label>
                            <asp:RequiredFieldValidator ID="RequiredFiedValidator4" runat="server" ControlToValidate="txtTourName" ErrorMessage="**" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtTourName" runat="server"  CssClass="form-control"></asp:TextBox>
                            
                            </div>
                        <div class="form-group">
                        <label>Agenda</label>
                            
                            <asp:TextBox runat="server" ID="txtAgenda" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                            </div>
                       
                        <div class="form-group">
                           
                        <label>Start Date</label>
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtStrtDate" ErrorMessage="**" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>         
                       <asp:TextBox runat="server" ID="txtStrtDate" CssClass="form-control"></asp:TextBox>
                      
                     </div>
                             
                        
                           
                         <div class="form-group">
                             <label>End Date</label>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEndDate" ErrorMessage="**" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                         <asp:TextBox runat="server" ID="txtEndDate" CssClass="form-control"></asp:TextBox>
                        
                        </div>
                              
                        <div class="form-group">
                        <label>Location</label>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtLocation" ErrorMessage="**" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>      
                        <asp:TextBox runat="server" ID="txtLocation" CssClass="form-control"></asp:TextBox>
                       
                        </div>
                        <div class="form-group">
                        <label>Customer Name</label>
                           
                        <asp:TextBox runat="server" ID="txtCustName" CssClass="form-control"></asp:TextBox>
                            </div>
                      
                        <p class="border-top drp-rmv">
                        <asp:Button ID="addPlan" runat="server" class="btn btn-new" ValidationGroup="vgSubmit" Text="Add Plan" />
                            
                        </p>
                        <br/>
                    </div>
                </aside>
                <aside class="col-md-9">
                    <section>
                        <div id="calendar" class="has-toolbar"></div>
                    </section>
                </aside>

            </div>
             </div>
</section>
     <script type="text/javascript">
        $(document).ready(function () {
           
           
            $("#ctl00_ContentPlaceHolder1_txtStrtDate").datepick({ dateFormat: 'mm-dd-yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'mm-dd-yyyy' });


        });
         </script>
<script src="js/fullcalendar/fullcalendar.min.js"></script>
<script src="js/external-dragging-calendar.js"></script>
</asp:Content>
