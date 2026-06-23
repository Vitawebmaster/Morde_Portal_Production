<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DistributorAppointmentList.aspx.cs" Inherits="CEMS.WebView.DistributorAppointmentList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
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
    <asp:ScriptManager ID="ScriptManager1" EnablePageMethods="true" runat="server" />
    <div  style="text-align:center">
        <header class="panel-heading">
            <%--<uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />--%>
        </header>
    </div>
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="updatepanel1">
        <ContentTemplate>

            <div class="wrapper">
                <header class="panel-heading" style="font-size: 20px">
                   Distributor Appointment List
                            <span class="tools pull-right">
                                <asp:Button ID="btnAddNew" Text="Add New" runat="server" CssClass="btn btn-new" OnClick="btnAddNew_Click" />

                            </span>
                </header>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>


    

    <div class="panel-body">
        <div class="adv-table">
            <div class="chbSelAll">
                <asp:CheckBox runat="server" ID="CheckBox1" Visible="false" />
            </div>
            <asp:GridView ID="gvAppoint" runat="server" UseAccessibleHeader="true"  CssClass="table table-striped table-bordered" AutoGenerateColumns="False" >
                <Columns>
                    <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                        <ItemTemplate>
                            <asp:Label ID="lblID" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ID")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                 <%--    <asp:TemplateField HeaderText="TasksDetails" AccessibleHeaderText="TasksDetails">
                        <ItemTemplate>
                            <asp:Label ID="lblTasksDetails" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Details")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>


                    <asp:TemplateField HeaderText="Name Of Distriutor" AccessibleHeaderText="Name Of Distriutor" >
                        <ItemTemplate>
                            <asp:Label ID="lblDistributorName" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Name Of Distriutor")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                   
                    <asp:TemplateField HeaderText="Created by" AccessibleHeaderText="Created by">
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedBy" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"ApplicantName")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Created On" AccessibleHeaderText="Created On">
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedOn" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"CreatedOn")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                     <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"StatusName")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Comment" AccessibleHeaderText="Comment">
                        <ItemTemplate>
                            <asp:Label ID="lblStartDate" runat="server" Text='<%#DataBinder.Eval(Container.DataItem,"Comment")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                  
                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" Text="Edit" runat="server" CommandArgument='<%# Eval("ID") %>' CausesValidation="false" CommandName="Edit"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>
    </div>
    </asp:Content>