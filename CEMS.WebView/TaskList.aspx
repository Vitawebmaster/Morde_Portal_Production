<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="TaskList.aspx.cs" Inherits="CEMS.WebView.TaskList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<asp:ScriptManager runat="server" EnablePageMethods="true" />
<section class="content" style="overflow-x: scroll">
    
    <div class="wrapper">
			
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Task List Details
                            <span class="title-tools pull-right">
                            <button class="btn btn-new" ID="btnCreate" type="button" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"> Create</button>
                            </span>
                            </header>
            
                        <div class="panel-body collapse" id="collapseExample">
                          <div role="form" class="forms-title">
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                    <label>Created By</label> 
                                    <asp:TextBox runat="server" ID="txtCreatedBy" class="form-control" placeholder="CreatedBy"></asp:TextBox>   
                                    </div>
                                    </div>
                              <div class="col-md-4">
                                    <div class="form-group">
                                     <label>Date</label>
                              <div class="input-group">
                                    <div class="input-group-addon">
                                       <i class="fa fa-calendar"></i>
                                    </div>
                                    <asp:TextBox runat="server" ID="txtDate" class="form-control" placeholder="Date"></asp:TextBox>
                                    </div>
                                     </div>
                                </div>
                                 
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>TL Name</label>
                                        <asp:TextBox runat="server" ID="txtName" class="form-control" placeholder="TL Name"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                              <div class="row">
                                  <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Status</label>
                                        <asp:TextBox runat="server" ID="txtStatus" class="form-control" placeholder="Status"></asp:TextBox>
                                        </div>
                                      </div>
                                 
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Owner</label>
                                        <asp:TextBox runat="server" ID="txtOwner" class="form-control" placeholder="Owner"></asp:TextBox>
                                        </div>
                                    </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Type</label>
                                        <asp:TextBox runat="server" ID="txtType" class="form-control" placeholder="Type"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                              <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Task Details</label>
                                         <asp:TextBox runat="server" ID="txtTaskDetails"  class="form-control" placeholder="Task Details"></asp:TextBox>
                                        </div>
                                    </div>
                                  <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Priority</label>
                                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                      </div>
                                  <div class="col-md-4">
                                    <div class="form-group">
                                           
                                            
                                        <label>Time Bound?</label>
                                        <br />
                                        <asp:CheckBox Text="Yes" ID="chkYes" Checked="false" runat="server" />
                                        <asp:CheckBox Text="No" ID="chkNo" Checked="false" runat="server" />
                                        
                                               
                                        </div>
                                      </div>
                                  </div>
                               
                                  <asp:Button runat="server" ID="btnCancel" ValidationGroup="vgCancel" Text="Cancel" CssClass="btn btn-primary pull-right" />
                                  <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" />
                                  
                                  </div>
                            </div>
                   
                        
                        
                    
                </div>
                </div>
                </div>
            <div class="row">
            	<div class="col-md-12">
                <section class="panel">
                  <header class="panel-heading">
                    Task Details
                      </header> 
                    <div class="panel-body">
                    <div class="adv-table">
                    </div>
                    </div>
                    </section>
                    </div>  
                   </div> 
    
        </div>
</section>
    <script type="text/javascript">
        function pageLoad() {
           
           
            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtToDate").datepick({ dateFormat: 'dd M yyyy' });


        }
        </script>
</asp:Content>
