<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="StateRegionMapping.aspx.cs" Inherits="CEMS.WebView.StateRegionMapping" %>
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
                        State Region Mapping
                          <span class="tools pull-right">
                              
                              <a href="javascript:;" class="fa fa-chevron-down"></a>
                              <%-- <a href="javascript:;" class="fa fa-times"></a>--%>
                          </span>
                    </header>


                     <div class="panel-body">
                                <div class="col-md-4">
                                    <label>State: </label>
                                    <asp:Label ID="lblState" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddlState" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlState"></asp:RequiredFieldValidator>
                                </div>


                          <div class="col-md-4">
                                    <label>Region Name: </label>
                                    <asp:Label ID="lblRegionName" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlRegionName" runat="server" CssClass="form-control"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvRegionName" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" InitialValue="Select" ControlToValidate="ddlRegionName"></asp:RequiredFieldValidator>
                                </div>


                    </div>
                     <div class="col-sm-10 pull-right text-right">
            <asp:Button Text="Submit" CssClass="btn btn-primary" ValidationGroup="Mutiview1" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click"  />
            <%--<asp:Button Text="Clear" CssClass="btn btn-primary" ID="btnClear" runat="server" />--%>
        </div>


                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="checkbox">
                            </div>
                            <asp:GridView runat="server"  UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvstateRegionMapping" AutoGenerateColumns="false" AllowSorting="true" PageSize="5">
                                <Columns>
                                    

                                    <%--<asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>



                                    <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>



                                    <asp:TemplateField HeaderText="RegionName" AccessibleHeaderText="RegionName">
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblRegionName" Text='<%#DataBinder.Eval(Container.DataItem,"RegionName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    
                                   
                                   
                                </Columns>

                            </asp:GridView>

                </div>
            </div>
    </div>

</asp:Content>
