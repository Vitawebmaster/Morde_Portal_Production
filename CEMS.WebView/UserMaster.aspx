<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="UserMaster.aspx.cs" Inherits="CEMS.WebView.UserMaster" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField runat="server" ID="hfUserID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />
    <asp:HiddenField runat="server" ID="hfRoleID" />
    <asp:HiddenField runat="server" ID="hfLocation" />
    <asp:HiddenField runat="server" ID="hfDOB" />
    <asp:HiddenField runat="server" ID="hfLabourTypeID" />
    <asp:HiddenField runat="server" ID="hfPassword" />
    <asp:HiddenField runat="server" ID="hfDesignaationID" />
    <asp:HiddenField runat="server" ID="hfFunctionalTeamID" />
    <asp:HiddenField runat="server" ID="hfDealerID" />

    <section class="content" style="overflow-x: scroll">
        <%--<div class="row" style="margin: 0; padding: 0;">--%>
        <%--<div class="box box-primary">--%>
        <%-- <div class="box-header">--%>
        <%--<div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblUserMaster" runat="server" Text="User Master" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>--%>
        <!--body wrapper start-->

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
                            Add New User
                            <span class="title-tools pull-right">
                                <%--  <button class="btn btn-new addNew" type="button"  id="btnAdd"  runat="server"  aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i> Add New</button>
                                --%>

                                <button class="btn btn-new addNew" visible="false" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>

                            </span>
                        </header>
                        <%--<div class="box-body">--%>
                        <%--<div class="col-lg-12">--%>

                        <%-- <table class="table table-bordered table-striped">--%>
                        <%-- <div class="col-sm-12">--%>

                        <%--<input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />--%>

                        <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />

                                        <asp:Button runat="server" CssClass="btn btn-primary " ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />

                                        <asp:Button runat="server" CssClass="btn btn-primary  " CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />--%>


                        <%-- </div>--%>
                        <%--</table>--%>


                        <%--<div class="container_order" id="divUser">--%>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Employee ID</label>
                                            <asp:TextBox class="form-control" ID="txtEmployeeID" runat="server" TextMode="SingleLine" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ErrorMessage="*"
                                                ValidationGroup="vgSubmit" ControlToValidate="txtEmployeeID"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Name</label>
                                            <asp:TextBox class="form-control" ID="txtName" runat="server" TextMode="SingleLine" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ErrorMessage="*"
                                                ValidationGroup="vgSubmit" ControlToValidate="txtName"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Email</label>
                                            <asp:TextBox class="form-control" ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>

                                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ErrorMessage="*"
                                                ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtEmail"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ErrorMessage="Incorrect Email."
                                                ValidationGroup="vgSubmit" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                ControlToValidate="txtEmail"></asp:RegularExpressionValidator>

                                        </div>
                                    </div>

                                    <%--<div class="col-lg-12">--%>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Phone No</label>
                                            <asp:TextBox class="form-control" onkeypress="return ValDigit(this);" ID="txtPhoneNo" runat="server" MaxLength="10" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvPhoneNo" runat="server" ErrorMessage="*"
                                                ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPhoneNo"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="revPhoneNo" runat="server" ErrorMessage="Numbers Only."
                                                ValidationGroup="vgSubmit" ValidationExpression="^[0-9]+$" ControlToValidate="txtPhoneNo"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Distributor Name</label>
                                            <asp:DropDownList ID="ddlDealer" CssClass="form-control" runat="server" AutoPostBack="false"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvDistributorName" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="ddlDealer" InitialValue="Select"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>State Name</label>
                                            <asp:DropDownList ID="ddlStateName" OnSelectedIndexChanged="ddlStateName_SelectedIndexChanged" CssClass="form-control" runat="server" AutoPostBack="true"></asp:DropDownList>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="ddlDealer" InitialValue="Select"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>

                                     <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Region Name</label>
                                            <asp:DropDownList ID="ddlRegion" CssClass="form-control" runat="server" AutoPostBack="false"></asp:DropDownList>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="ddlDealer" InitialValue="Select"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>

                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Location</label>
                                            <asp:TextBox ID="txtLocation" class="TextBox" runat="server" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvLocation" ValidationGroup="vgSubmit" ErrorMessage="*" ControlToValidate="txtLocation" runat="server"></asp:RequiredFieldValidator>
                                            <%-- <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ErrorMessage="Please fill in  location."
                                            ValidationGroup="vgSubmit" ControlToValidate="txtLocation"></asp:RequiredFieldValidator>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">

                                    <%--</div>--%>
                                    <%-- <div class="col-lg-12">--%>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Role Name</label>

                                            <asp:DropDownList class="form-control" ID="ddlRoleName" CssClass="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ErrorMessage="*" ControlToValidate="ddlRoleName" runat="server" Display="Dynamic" ValidationGroup="vgSubmit" InitialValue="Select" />

                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label>Password</label>
                                            <asp:TextBox class="form-control" ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ErrorMessage="*"
                                                ValidationGroup="vgSubmit" ControlToValidate="txtPassword"></asp:RequiredFieldValidator>
                                            <asp:Label runat="server" ID="lblPassword"></asp:Label>
                                        </div>
                                    </div>
                                    <%--<div class="col-sm-4">
                                    <div class="form-group">--%>
                                    <%-- <label>DOB</label>--%>
                                    <asp:TextBox class="form-control" ID="txtDOB" runat="server" Visible="false" CssClass="form-control"></asp:TextBox>
                                    <%--</div>
                                </div>--%>

                                    <%--</div>--%>
                                    <%--<div class="col-lg-12">--%>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Designation</label>
                                            <asp:DropDownList class="DropDown" ID="ddlDesignation" CssClass="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvDesignation" ErrorMessage="*" ControlToValidate="ddlDesignation" Display="Dynamic" runat="server" ValidationGroup="vgSubmit" InitialValue="0" />
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Functional Team</label>
                                            <asp:DropDownList class="DropDown" ID="ddlFunctionalTeam" CssClass="form-control" runat="server"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ErrorMessage="*" ControlToValidate="ddlFunctionalTeam" Display="Dynamic" runat="server" ValidationGroup="vgSubmit" InitialValue="0" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label>Gender</label>
                                            <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Text="Male" Value="1">
                                                </asp:ListItem>
                                                <asp:ListItem Text="Female" Value="0">
                                                </asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="rfvGender" ErrorMessage="*" runat="server" ValidationGroup="vgSubmit" ControlToValidate="rblGender"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <%-- <div class="col-md-3">
                                  <div class="form-group last">
                                    <label class="control-label">Upload Image</label>
                                </div>
                                </div>--%>
                                </div>
                                <div class="row">
                                    <div class="col-xs-12 text-right">
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <%--</div>--%>
            <%--</div>--%>
            <%--</div>--%>
            <%--</div> --%>
            <%--</div>--%>

            <%--</div>--%>

            <%--</div>--%>
            <%--<div class="table table-responsive no-padding" align="center">--%>
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            User List
                    <span class="tools pull-right">
                        <asp:Button runat="server" CssClass="btn btn-primary " ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />

                        <asp:Button runat="server" CssClass="btn btn-primary  " CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                        <asp:Button runat="server" CssClass="btn btn-primary  " CausesValidation="false" ID="btnResetMACAddress" Text="ResetMACAddress" OnClick="btnResetMACAddress_Click" Visible="false" />
                         <asp:Button runat="server" CssClass="btn btn-primary  " CausesValidation="false" ID="btndownloadExcel" Text="DownloadExcel" OnClick="btndownloadExcel_Click"  Visible="false" />

                    </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table" style="overflow-x: scroll">

                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>
                                <asp:GridView runat="server" UseAccessibleHeader="true" OnPreRender="gvUser_PreRender" CssClass="table table-bordered table-striped" ID="gvUser" AutoGenerateColumns="false" OnRowCommand="gvUser_RowCommand">
                                    <%--<asp:GridView OnPageIndexChanging="gvUser_PageIndexChanging" runat="server" class="mGrid" ID="gvUser" AutoGenerateColumns="false" AllowPaging="true" AllowSorting="true" PageSize="10" OnRowCommand="gvUser_RowCommand">--%>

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
                                        <asp:TemplateField HeaderText="UserID" AccessibleHeaderText="UserID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <%--<asp:HiddenField runat="server" ID="hfUserID" Value='<%#DataBinder.Eval(Container.DataItem,"UserID") %>'></asp:HiddenField>--%>
                                                <asp:Label runat="server" ID="lblUserID" Text='<%#DataBinder.Eval(Container.DataItem,"UserID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Employee ID" AccessibleHeaderText="Employee ID">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblEmployeeID" Text='<%#DataBinder.Eval(Container.DataItem,"EmployeeID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Distributor Name" AccessibleHeaderText="Dealer">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Name" AccessibleHeaderText="Name">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Gender" AccessibleHeaderText="Gender" Visible="false" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblGender" Text='<%#DataBinder.Eval(Container.DataItem,"Gender").ToString()=="True"?"Male":"Female" %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Email" AccessibleHeaderText="Email">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblEmail" Text='<%#DataBinder.Eval(Container.DataItem,"Email") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PhoneNo" AccessibleHeaderText="PhoneNo">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblPhoneNo" Text='<%#DataBinder.Eval(Container.DataItem,"PhoneNo") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Role" AccessibleHeaderText="Role">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblRole" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"RoleID") %>'></asp:Label>
                                                <asp:HiddenField runat="server" ID="hfRoleID" Value='<%#DataBinder.Eval(Container.DataItem,"RoleID") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblRoleName" Text='<%#DataBinder.Eval(Container.DataItem,"RoleName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Designations" AccessibleHeaderText="Designations">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfFunctionalTeamID" Value='<%#DataBinder.Eval(Container.DataItem,"FunctionalTeamID") %>'></asp:HiddenField>
                                                <asp:HiddenField runat="server" ID="hfDesignationID" Value='<%#DataBinder.Eval(Container.DataItem,"DesignationID") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblDesignations" Text='<%#DataBinder.Eval(Container.DataItem,"Designations") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Functional Team" AccessibleHeaderText="Functional Team" Visible="false">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblFunctionalTeam" Text='<%#DataBinder.Eval(Container.DataItem,"TeamType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Location" AccessibleHeaderText="Location">

                                            <ItemTemplate>
                                                 <asp:HiddenField runat="server" ID="hfstate" Value='<%#DataBinder.Eval(Container.DataItem,"StateId") %>'></asp:HiddenField>
                                                 <asp:HiddenField runat="server" ID="hfregion" Value='<%#DataBinder.Eval(Container.DataItem,"RegionID") %>'></asp:HiddenField>
                                                <asp:HiddenField runat="server" ID="hfLocation" Value='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:HiddenField>
                                                <asp:Label runat="server" ID="lblLocation" Text='<%#DataBinder.Eval(Container.DataItem,"Location") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hfPassword" Value='<%#DataBinder.Eval(Container.DataItem,"Password") %>'></asp:HiddenField>
                                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField AccessibleHeaderText="Edit">
                                            <HeaderTemplate>
                                                Edit
                                            </HeaderTemplate>
                                            <ItemTemplate>

                                                <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' Text="Edit" runat="server" />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </section>
                </div>
            </div>
        </div>
    </section>
    <script type="text/javascript">



        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "New") {
                    $("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1"
                    $(this).val("Cancel");
                    $("#collapseExample").show();
                }
                else {
                    $(this).val("New");
                    $("#collapseExample").hide();
                }

            });


            $(function () {
                $(".no-print").hide();

                $("#ctl00_ContentPlaceHolder1_gvUser").dataTable();

                $('#gvUser').dataTable({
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

            //function selectall(chk) {
            //    $('#ctl00_ContentPlaceHolder1_gvCityType').find("input:checkbox").each(function () {
            //        if (this != chk) {
            //            this.checked = chk.checked;
            //        }
            //    });
            //}
            //});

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
            $('#ctl00_ContentPlaceHolder1_gvUser').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

        }

    </script>


</asp:Content>

