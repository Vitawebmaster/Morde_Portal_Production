<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ContactPerson.aspx.cs" Inherits="CEMS.WebView.ContactPerson" EnableEventValidation="false" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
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


    <section class="content" style="overflow-x: scroll">

        <asp:HiddenField ID="hfContactId" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
       
        <!--body wrapper start-->
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                          <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
                        <header class="panel-heading">

                            <span class="tools pull-right">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </span>
                            <br />
                        </header>
                        <div class="panel-body collapse" id="collapseExample">
                            <div role="form" class="forms-title">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel1">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Customer Name</label>

                                                    <asp:TextBox class="form-control" runat="server" ID="txtCustomerName" OnTextChanged="txtCustomerName_TextChanged" AutoPostBack="true" CssClass="form-control" />
                                                    <asp:RequiredFieldValidator ID="rfvCustomerName" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtCustomerName" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                    <cc1:AutoCompleteExtender ID="PasrtsAutoFill" runat="server" ServiceMethod="GetCustomerName"
                                                        MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="txtCustomerName"
                                                        CompletionListCssClass="completionList"
                                                        CompletionListItemCssClass="listItem"
                                                        UseContextKey="true"
                                                        CompletionListHighlightedItemCssClass="itemHighlighted">
                                                    </cc1:AutoCompleteExtender>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Contact Person</label>

                                                    <asp:TextBox class="form-control" runat="server" ID="txtContactPerson" CssClass="form-control" />
                                                    <asp:RequiredFieldValidator ID="rfvContactPerson" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtContactPerson" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Email</label>
                                                    <asp:TextBox CssClass="form-control" runat="server" ID="txtEmail" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtEmail" Display="Dynamic" ValidationGroup="vgSubmit" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator CssClass="ErrorText" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                        ErrorMessage="Please enter valid email address"></asp:RegularExpressionValidator>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <%--<label>Phone No</label>--%>
                                                    <label>Mobile No.</label>
                                                    <asp:TextBox CssClass="form-control" runat="server" MaxLength="10" ID="txtPhoneNo" onkeypress="return NumberOnly()" CausesValidation="false" />
                                                    <asp:RequiredFieldValidator ID="rfvPhoneNo" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtPhoneNo" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtPhoneNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                    <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtPhoneNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />

                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Mobile No. 1</label>
                                                    <asp:TextBox CssClass="form-control" runat="server" MaxLength="10" ID="txtMobileNo" onkeypress="return NumberOnly()" CausesValidation="false" />
                                                    <%--<asp:RequiredFieldValidator ID="rfvMobileNo" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtMobileNo" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>--%>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtMobileNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                    <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtMobileNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />
                                                </div>
                                            </div>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>LandLine No</label>
                                                    <asp:TextBox CssClass="form-control" runat="server" ID="txtLandLineNo" MaxLength="16" onkeypress="return NumberOnly()" CausesValidation="false" />
                                                    <%--        <asp:RequiredFieldValidator ID="rfvLandLineNo" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtLandLineNo" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>--%>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" ControlToValidate="txtLandLineNo" runat="server" ErrorMessage="Only Numbers allowed" ValidationExpression="\d+"></asp:RegularExpressionValidator>
                                                    <asp:RegularExpressionValidator CssClass="ErrorText" ErrorMessage="*" ControlToValidate="txtLandLineNo" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Designation</label>
                                                    <asp:TextBox CssClass="form-control" runat="server" ID="txtDesignation" />
                                                    <asp:RequiredFieldValidator ID="rfvDesignation" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDesignation" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                            </div>
                        </div>
                    </section>
                </div>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Contact Person List
                            <span class="tools pull-right">

                                <asp:Button runat="server" ID="btnDelete" Text="Delete" CssClass="btn btn-primary" OnClick="btnDelete_Click" />
                                <%--ValidationGroup="vgSubmit"--%>
                                <asp:Button runat="server" ID="btnBack" Text="Customer Master" CssClass="btn btn-primary" OnClick="btnBack_Click" />
                            </span>
                        </header>


                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvContactPerson" OnRowCommand="gvTransportType_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                            <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField ItemStyle-Width="40px">

                                                <HeaderTemplate>
                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Customer ID" AccessibleHeaderText="Customer ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCustomerID" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="CustomerName" AccessibleHeaderText="CustomerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCustomerName" Text='<%#DataBinder.Eval(Container.DataItem,"CustomerName") %>'></asp:Label>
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


                                            <asp:TemplateField HeaderText="Email" AccessibleHeaderText="Email">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblEmail" Text='<%#DataBinder.Eval(Container.DataItem,"Email") %>'></asp:Label>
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
                                                    <%--<asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                    <asp:LinkButton ID="imbtngvprospectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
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
</body>
    </section>


    <script type="text/javascript">

        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("Add New");
                    $("#collapseExample").hide();
                }

            });


            $(function () {
                $(".no-print").hide();

                $("#ctl00_ContentPlaceHolder1_gvContactPerson").dataTable();

                $('#gvContactPerson').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });






            $(function () {

                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#collapseExample").show();

                    $("#btnAdd").val("Cancel");
                }

                else {
                    $("#collapseExample").hide();

                }
            });
        });

        $(function () {

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvContactPerson').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
        function NumberOnly() {
            var AsciiValue = event.keyCode
            if ((AsciiValue >= 48 && AsciiValue <= 57) || (AsciiValue == 8 || AsciiValue == 127))
                event.returnValue = true;
            else
                event.returnValue = false;
        }

        
    </script>
</asp:Content>
