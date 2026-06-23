<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DealerContactPerson.aspx.cs" Inherits="CEMS.WebView.DealerContactPerson" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section class="content" style="overflow-x: scroll">
        <asp:HiddenField ID="hfContactId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <%--  <div class="row" style="margin: 0; padding: 0;">--%>
        <div class="wrapper">

            <div class="row">
                <div class="col-lg-12">
                    <div class="panel">
                        <header class="panel-heading">

                            <span class="title-tools pull-right">
                               <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>

                                <asp:Button runat="server" ID="btnDelete" ValidationGroup="vgSubmit" Text="Delete" CssClass="btn btn-primary" />



                            </span>
                            <br />
                        </header>




                        <%--<div class="panel-body collapse" id="collapseExample">--%>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="panel-body">
                                    <asp:UpdatePanel ID="up1" runat="server">
                                        <ContentTemplate>
                                            <div class="row">

                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Dealer Name</label>
                                                        <asp:TextBox class="form-control" runat="server" ID="txtDealerName" OnTextChanged="txtDealerName_TextChanged" CssClass="form-control" />
                                                        <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetDealerName"
                                                            MinimumPrefixLength="1"
                                                            CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                            TargetControlID="txtDealerName"
                                                            CompletionListCssClass="completionList"
                                                            CompletionListItemCssClass="listItem"
                                                            CompletionListHighlightedItemCssClass="itemHighlighted">
                                                        </cc1:AutoCompleteExtender>
                                                    </div>
                                                </div>




                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Contact Person</label>
                                                        <asp:TextBox class="form-control" runat="server" ID="txtContactPerson" CssClass="form-control" />
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Phone No</label>
                                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="10" ID="txtPhoneNo" CausesValidation="false" />
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtPhoneNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                        <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtPhoneNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Mobile No</label>
                                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="10" ID="txtMobileNo" CausesValidation="false" />
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtMobileNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                        <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtMobileNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>LandLine No</label>
                                                        <asp:TextBox CssClass="form-control" runat="server" ID="txtLandLineNo" MaxLength="10" CausesValidation="false" />
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ControlToValidate="txtLandLineNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                        <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtLandLineNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />
                                                    </div>
                                                </div>
                                                <div class="col-md-4">
                                                    <div class="form-group">
                                                        <label>Designation</label>
                                                        <asp:TextBox CssClass="form-control" runat="server" ID="txtDesignation" />
                                                    </div>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                </div>

                            </div>
                        </div>
                    </div>

                </div>
                <div class="panel-body">
                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Contact Person List
                            <span class="tools pull-right">

                                <asp:Button runat="server" ID="btnBack" Text="Dealer List" Visible="True" ValidationGroup="vgSubmit" CssClass="btn btn-primary" OnClick="btnBack_Click" />
                            </span>
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">

                                            <asp:GridView Width="100%" CssClass="table table-bordered table-striped" runat="server" ID="gvDealerCP" OnRowCommand="gvDealerCP_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                        <ItemTemplate>
                                                            <div class="GridCheckBox">
                                                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DealerID" AccessibleHeaderText="Dealer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerID" Text='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Contact Person ID" AccessibleHeaderText="Contact Person ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblContactPersonID" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPersonID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Contact Person" AccessibleHeaderText="Contact Person">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblContactPerson" Text='<%#DataBinder.Eval(Container.DataItem,"ContactPerson") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Phone No" AccessibleHeaderText="Phone No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblPhoneNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhoneNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mobile No" AccessibleHeaderText="Mobile No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblMobileNo" Text='<%#DataBinder.Eval(Container.DataItem,"MobileNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="LandLine No" AccessibleHeaderText="LandLine No">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblLandLineNo" Text='<%#DataBinder.Eval(Container.DataItem,"LandLineNo") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Designation" AccessibleHeaderText="Designation">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDesignation" Text='<%#DataBinder.Eval(Container.DataItem,"Designation") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                        <ItemTemplate>
                                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>

                                    </div>
                                </div>
                            </section>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <script type="text/javascript">
        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divTransportType").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divTransportType").hide();

            }
        });


        $("#divTransportType").hide();
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divTransportType").show();
            }
            else {
                $(this).val("Add New");
                $("#divTransportType").hide();
            }

        });



    </script>
</asp:Content>

