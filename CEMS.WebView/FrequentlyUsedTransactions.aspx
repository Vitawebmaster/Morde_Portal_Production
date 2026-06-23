<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="FrequentlyUsedTransactions.aspx.cs" Inherits="CEMS.WebView.FrequentlyUsedTransactions" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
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

        body {
            margin: 0;
            padding: 0;
            font-family: Arial;
        }



        .center {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }

            .center img {
                height: 128px;
                width: 128px;
            }

        .GridHeader {
            text-align: center !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel2">
        <ContentTemplate>

            <section class="content">
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
                <asp:HiddenField runat="server" ID="hfPassword" />
                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <div class="wrapper">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <div class="panel-body">
                                    <header class="panel-heading">
                                        Change Password
                                        <%--  <asp:RegularExpressionValidator ID="Regex5" runat="server" ControlToValidate="txtpassword" ValidationGroup="vgChangePassword" Font-Size="Smaller"
                                              ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}" ErrorMessage=""
                                              ForeColor="Red" Display="Dynamic" />--%>

                                        <asp:Button ID="btnChangePassword" ValidationGroup="vgChangePassword" runat="server" Text="ChangePassword" OnClick="btnChangePassword_Click" CssClass="btn btn-primary pull-right" />
                                    </header>
                                    <div class="row">
                                        <br />
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>EmployeeID</label>
                                                    <asp:Label runat="server" Enabled="false" ID="lblEmployeeId" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Name</label>
                                                    <asp:Label runat="server" Enabled="false" ID="lblname" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Email</label>
                                                    <asp:Label runat="server" Enabled="false" ID="lblemail" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Phone Number</label>
                                                    <asp:Label runat="server" Enabled="false" ID="lblPhoneNumber" CssClass="form-control"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="col-md-3">
                                                <div class="form-group">
                                                    <label>Password</label>
                                                    <asp:TextBox runat="server" ID="txtpassword" CssClass="form-control"></asp:TextBox>
                                                    <asp:Label runat="server" ID="lblpassword"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblhelp1" runat="server" />
                                                    <asp:Label ID="lblhelp" ForeColor="Red" runat="server" />
                                                    <ajax:PasswordStrength ID="PasswordStrength1" TargetControlID="txtpassword" StrengthIndicatorType="BarIndicator" PrefixText="Strength:" HelpStatusLabelID="lblhelp" PreferredPasswordLength="8"
                                                        MinimumUpperCaseCharacters="1" MinimumNumericCharacters="1" MinimumSymbolCharacters="1" BarBorderCssClass="BarBorder" TextStrengthDescriptionStyles="VeryPoorStrength;WeakStrength;AverageStrength;GoodStrength;ExcellentStrength" runat="server" />
                                                    <asp:RegularExpressionValidator ID="Regex4" runat="server" ControlToValidate="txtpassword"
                                                        ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}"
                                                        ErrorMessage="Password must contain: Minimum 8 characters atleast 1 UpperCase Alphabet, 1 LowerCase Alphabet, 1 Number and 1 Special Character" ForeColor="Red" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="panel-body">
                                    <header class="panel-heading">
                                        Add To favorite
                                            <asp:Button runat="server" ID="btnSubmit" CausesValidation="false" OnClick="btnSubmit_Click" Text="Submit" CssClass="btn btn-primary pull-right" />
                                    </header>
                                    <br />
                                    <asp:GridView ID="gvFav" UseAccessibleHeader="true" CssClass="table table-bordered table-striped table-condensed" AutoGenerateColumns="false" runat="server" OnRowDataBound="gvFav_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="id" Visible="false" AccessibleHeaderText="id">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="AccessModuleID" Visible="false" AccessibleHeaderText="AccessModuleID">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblAccessModuleID" Text='<%#DataBinder.Eval(Container.DataItem,"AccessModuleID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Title" AccessibleHeaderText="Title">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTitle" Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Add To Fav" AccessibleHeaderText="Add To Fav">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="ckbox" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Choose Color" AccessibleHeaderText="Choose Color">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlColorcode" CssClass="form-control" runat="server">
                                                        <%--  <asp:ListItem Text="Select" Value="0"></asp:ListItem>--%>
                                                        <asp:ListItem Text="Blue" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="green" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="black" Value="2"></asp:ListItem>
                                                    </asp:DropDownList>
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
        
      
    </script>
</asp:Content>

