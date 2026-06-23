<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorAppointmentNewList.aspx.cs" Inherits="CEMS.WebView.DistributorAppointmentNewList" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <style type="text/css">
         .hideGridColumn {
             display: none;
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
     <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:ScriptManager ID="scriptmanager1" runat="server"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                 <section class="panel">
                     <header class="panel-heading">
                        <span class="tools pull-right">
                            <asp:Button ID="btnBACK" Text="Create DistributorAppointment" OnClick="btnBACK_Click1" CssClass="btn btn-primary  pull-left" runat="server" />
                        </span>
                        <br />
                    </header>

                     <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server" UseAccessibleHeader="true"  OnRowCommand="gvDistributorAppointment_RowCommand" OnRowDataBound="gvDistributorAppointment_RowDataBound" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvDistributorAppointment" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>

                                     <asp:TemplateField HeaderText="DistributionID" AccessibleHeaderText="DistributionID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDistributionID" Text='<%#DataBinder.Eval(Container.DataItem,"DistributionID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                              <asp:TemplateField HeaderText="Name Of Applicant Name" AccessibleHeaderText="Name Of Applicant Name" >
                        <ItemTemplate>
                            <asp:Label ID="lblNameOfApplicantName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ApplicantName")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                   
                    <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by">
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedBy" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Name")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Created On" AccessibleHeaderText="Created On">
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedOn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Appointment Created")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Manager Status")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Comment" AccessibleHeaderText="Comment">
                        <ItemTemplate>
                            <asp:Label ID="lblComment" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"History")%>'></asp:Label>                            
                        </ItemTemplate>
                    </asp:TemplateField>

                  
                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                        <ItemTemplate>
                                            <asp:LinkButton CommandName="Edit" CommandArgument='<%# Eval("DistributionID") %>' runat="server" ID="lnkEdit" Text="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                   
                                </Columns>

                            </asp:GridView>
                            </div>
                         </div>
                     </section>
                <//div>
            </div>
        </div>
     
</asp:Content>
