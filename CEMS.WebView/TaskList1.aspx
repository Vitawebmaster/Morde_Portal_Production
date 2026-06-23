<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TaskList1.aspx.cs" Inherits="CEMS.WebView.TaskList1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

<link href="js/fullcalendar/bootstrap-fullcalendar.css" rel="stylesheet" /> 
 

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--breadcrum start -->
         
          	
              
             
         
     <section class="content">
    
        
        <!--body wrapper start-->
        <div class="wrapper">
             <header class="panel-heading">
                            Task List
                            <span class="title-tools pull-right">
                            <%--<button class="btn btn-new" ID="btnCreate" type="button" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"> Create New</button>--%>
                            <button class="btn btn-add" type="button" data-toggle="modal" href="#myModal"><i class="fa fa-plus"></i> Add New</button>
                                 </span>
                            </header>
            <!-- Modal -->
        <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myModal" class="modal fade">
            <div class="modal-dialog modal-dialog-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                        <h4 class="modal-title">Add New Task</h4>
                    </div>
                    <div class="modal-body">
                      <div class="panel-body">
                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Task Name</label>
                           
                            <asp:TextBox runat="server" ID="TextBox1" placeholder="Enter Task Name" CssClass="form-control"></asp:TextBox>
                            </div>
                                  </div>
                              </div>
                          <div class="row">
                            <div class="col-md-8">
                                <div class="form-group">
                                <label>Task Details</label>
                            
                                <asp:TextBox ID="TextBox2" placeholder="Details" runat="server"  TextMode="MultiLine" CssClass="form-control" ></asp:TextBox>
                                  </div>
                              </div>
                            </div>
                          <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                  <label>Priority</label>
                            <%--<br />--%>
                            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                                 <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                 <asp:ListItem Text="High" Value="High"></asp:ListItem>
                                 <asp:ListItem Text="Medium" Value="Medium"></asp:ListItem>
                                 <asp:ListItem Text="Low" Value="Low"></asp:ListItem>

                            </asp:DropDownList>
                                </div>
                              </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                  <label>Timebound</label>
                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlTimeBound_SelectedIndexChanged" AutoPostBack="true">
                                 <asp:ListItem Text="Select" Value="Select"></asp:ListItem>
                                 <asp:ListItem Text="Yes" Value="Yes"></asp:ListItem>
                                 <asp:ListItem Text="No" Value="No"></asp:ListItem>
                                </asp:DropDownList>
                                </div>
                              </div>
                              </div>
                          <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                   <label>Start Date</label>
                                   <asp:TextBox runat="server" ID="TextBox3" CssClass="form-control"></asp:TextBox>
                                </div>
                              </div>
                              <div class="col-md-4">
                              <div class="form-group">
                             <%--<asp:Label ID="Label1" runat="server" Text="Target Date"></asp:Label>--%>
                            <label>Target Date</label>
                            <asp:TextBox runat="server" ID="TextBox4" CssClass="form-control"></asp:TextBox>
                             <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTargetDate" ErrorMessage="**" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>--%>
                        <%--<input class="form-control form-control-inline input-medium default-date-picker"  size="16" type="text" value="" />--%>
                                        </div>
                                   </div>        
                          </div>
                          <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Audience</label>
                                <asp:CheckBoxList id="check1" runat="server">
                                <%--<asp:ListBox ID="ListBox1" runat="server" SelectionMode="Multiple" CssClass="form-control" >--%>
                                <asp:ListItem>test1</asp:ListItem>
                                <asp:ListItem>test2</asp:ListItem>
                                <asp:ListItem>test3</asp:ListItem>
                                </asp:CheckBoxList>
                                
                                </div>
                              </div>
                              <div class="col-md-4">
                                <div class="form-group">
                                 <label>Status</label>
                                 <asp:TextBox runat="server" ID="TextBox5" placeholder="Status" CssClass="form-control"></asp:TextBox>
                                
                                    
                                </div>
                              </div>
                              </div>
                            

                            

                          </div>
                      </div>
                    </div>
                    <div class="modal-footer">
                        <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                        <button class="btn btn-primary" type="button" onClick="window.location.href='PO_for_MFPL.html'">Submit</button>
                    </div>
                </div>
            </div>
        <%--</div>--%>
        <!-- modal -->
            <!-- page start-->
            <div class="row mtop20">

               
                <aside class="col-md-12">
                    <section>
                         <div id="calendar" class="has-toolbar"></div>
                    </section>
                </aside>

            </div>
             </div>
    </section>
    <script type="text/javascript">
        $(document).ready(function () {
           
           
            $("#ctl00_ContentPlaceHolder1_txtTargetDate").datepick({ dateFormat: 'mm-dd-yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'mm-dd-yyyy' });

            $("#ctl00_ContentPlaceHolder1_TextBox3").datepick({ dateFormat: 'mm-dd-yyyy' });
            $("#ctl00_ContentPlaceHolder1_TextBox4").datepick({ dateFormat: 'mm-dd-yyyy' });


        });

        //$('#ddlTimeBound').change(function () {
        //    if ($(this).val() == 'Yes') {
        //        $('#txtTargetDate').show();
        //    }
        //    else {
        //        $('#txtTargetDate').hide();
        //    }

        //});

      
         </script>
<script src="js/fullcalendar/fullcalendar.min.js"></script>
<script src="js/external-dragging-calendar.js"></script>

   
</asp:Content>
