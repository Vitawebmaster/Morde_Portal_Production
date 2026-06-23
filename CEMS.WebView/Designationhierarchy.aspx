<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="Designationhierarchy.aspx.cs" Inherits="CEMS.WebView.Designationhierarchy" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <asp:ScriptManager runat="server" ID="ScriptManager1"></asp:ScriptManager>
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <div class="wrapper">
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                      Designation hierarchy
                          <span class="tools pull-right">
                              
                              <a href="javascript:;" class="fa fa-chevron-down"></a>
                              <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                          </span>
                    </header>

                    <div class="panel-body">
                                <div class="col-md-4">
                                    <label>Parent Designation: </label>
                                    <asp:Label ID="lblParentDesignation" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlParentDesignation" runat="server" CssClass="form-control"></asp:DropDownList>
                                    
                                </div>


                          <div class="col-md-4">
                                    <label>Child Designation: </label>
                                    <asp:Label ID="lblChildDesignationID" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlChildDesignationID" runat="server" CssClass="form-control"></asp:DropDownList>
                                    
                                </div>


                    </div>
                     <div class="col-sm-10 pull-right text-right">
            <asp:Button Text="Submit" CssClass="btn btn-primary" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click"  />
            <%--<asp:Button Text="Clear" CssClass="btn btn-primary" ID="btnClear" runat="server" />--%>
        </div>


                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server"  UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvDesignationhirarenchy" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>
                                    

                                    <%--<asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>



                                    <asp:TemplateField HeaderText="ParentDesignation" AccessibleHeaderText="ParentDesignation">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblParentDesignationID" Text='<%#DataBinder.Eval(Container.DataItem,"Designations") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="ChildDesignation" AccessibleHeaderText="ChildDesignation">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblChildDesignationID" Text='<%#DataBinder.Eval(Container.DataItem,"ChildDesignation") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    
                                   
                                   
                                </Columns>

                            </asp:GridView>

                </div>
            </div>
    </div>

</asp:Content>
