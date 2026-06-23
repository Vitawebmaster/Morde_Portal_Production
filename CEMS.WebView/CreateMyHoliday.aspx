<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateMyHoliday.aspx.cs" Inherits="CEMS.WebView.CreateMyHoliday" %>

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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="wrapper">
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">

                            <div class="panel-body">
                                <div class="col-md-4">
                                    <label>State: </label>
                                    <asp:Label ID="lblState" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddlState" ValidationGroup="Mutiview1" InitialValue="Select" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="ddlState"></asp:RequiredFieldValidator>
                                </div>

                                <div class="col-md-4">
                                    <label>Date: </label>
                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvdate" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtDate"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-4">
                                    <label>My Holiday: </label>
                                    <asp:Label ID="lblMyHoliday" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMyHoliday" runat="server" CssClass="form-control"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvMyHoliday" ValidationGroup="Mutiview1" SetFocusOnError="true" runat="server" Text="*" ControlToValidate="txtMyHoliday"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-md-4">
                                    <label>Comment: </label>
                                    <asp:Label ID="lblComment" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtComment" runat="server" TextMode="MultiLine" Height="100px" CssClass="form-control"></asp:TextBox>
                                </div>

                                <div class="col-sm-10 pull-right text-right">
                                    <asp:Button Text="Submit" CssClass="btn btn-primary" ValidationGroup="Mutiview1" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" />

                                </div>
                            </div>

                            <div class="panel-body">
                                <div class="adv-table">
                                    <asp:GridView runat="server" UseAccessibleHeader="true" HeaderStyle-HorizontalAlign="Justify" CssClass="table table-striped table-bordered" ID="gvMyHolidays" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="MyHoliday" AccessibleHeaderText="MyHoliday">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMyHoliday" Text='<%#DataBinder.Eval(Container.DataItem,"MyHolidayName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Date" AccessibleHeaderText="Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Comment" AccessibleHeaderText="Comment">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblComment" Text='<%#DataBinder.Eval(Container.DataItem,"Comment") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>



                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">
        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtDate").datepick({ dateFormat: 'dd M yyyy' });

        };
    </script>
</asp:Content>


