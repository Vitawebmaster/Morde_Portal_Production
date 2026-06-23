<%@ Page Title="Role Master" Language="C#" MasterPageFile="~/CEMS.master" EnableEventValidation="false" AutoEventWireup="true" Inherits="RoleMaster" CodeBehind="RoleMaster.aspx.cs" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>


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
    <asp:HiddenField runat="server" ID="hfRoleID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />

         <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
    <section class="content" style="overflow-x: scroll">

        <%--<div class="row" style="margin: 0; padding: 0;">--%>


        <%--<div class="box box-primary">
                <div class="box-header">
                    <div class="col-sm-12">

                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">
                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />&nbsp;
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" CssClass="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                &nbsp;
                                    
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                        </div>


                    </div>--%>
        <div class="wrapper">
            <!-- Tour Limit  form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Role Master
                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                                 </span>
                        </header>

                        <%--<div class="col-lg-12">
                         Bill to Start
                        <div class="box-header">
                            <h3 class="box-title">Role Master</h3>
                        </div>--%>

                      <%--  <asp:UpdatePanel ID="upTourLimit" runat="server">
                            <ContentTemplate>--%>
                                <div class="panel-body collapse" id="collapseExample">
                                    <form role="form" class="forms-title">
                                        <%-- <div class="container_order" id="divRole">
                            <div class="box-body">
                                <div class="col-lg-12">
                                    <div class="col-sm-4">
                                        <div class="form-group">--%>
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Role Name</label>
                                                    <asp:TextBox runat="server" CssClass="form-control" ID="txtRoleName" MaxLength="100"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="*" ControlToValidate="txtRoleName" runat="server" ValidationGroup="vgSubmit"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <%-- <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Dealer Name</label>
                                                    <asp:DropDownList ID="ddlDealerID" CssClass="form-control" runat="server" AutoPostBack="false"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ErrorMessage="Please Select Dealer Name " ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="ddlDealerID" InitialValue="Select"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>--%>
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>
                                                    <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvDescription" ErrorMessage="*" ControlToValidate="txtDescription" runat="server" ValidationGroup="vgSubmit" />
                                                </div>
                                            </div>

                                        </div>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                    </form>
                                </div>
                           <%-- </ContentTemplate>
                        </asp:UpdatePanel>--%>

                    </div>
                </div>

            </div>




            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Role Master List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>

                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">--%>
                                    <asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="gvRole" AutoGenerateColumns="false" OnRowEditing="gvRole_RowEditing" OnRowCommand="gvRole_RowCommand" UseAccessibleHeader="true">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                             <asp:TemplateField ItemStyle-Width="40px">
                                                
                                                <HeaderTemplate>
                                                    <asp:CheckBox  onclick="selectall(this);" ID="chkboxSelectAll"  runat="server" />
                                                </HeaderTemplate> 
                                                                                                
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                           <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="RoleID" AccessibleHeaderText="RoleID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblRoleID" Text='<%#DataBinder.Eval(Container.DataItem,"RoleID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="RoleName" SortExpression="RoleName" AccessibleHeaderText="RoleName">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblRoleName" Text='<%#DataBinder.Eval(Container.DataItem,"RoleName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%-- <asp:TemplateField HeaderText="DealerName" AccessibleHeaderText="DealerName" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                            <ItemTemplate>
                                <asp:HiddenField runat="server" ID="hfDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>
                                <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                            <asp:TemplateField HeaderText="Description" AccessibleHeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' Text="Edit" runat="server" />
                                                </ItemTemplate>
                                                <ItemStyle />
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
    </section>


    <script type="text/javascript">
        $("#collapseExample").hide();
        $(function () {




            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {

                $("#collapseExample").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#collapseExample").hide();

            }
        });
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#collapseExample").show();
            }
            else {
                $(this).val("Add New");
                $("#collapseExample").hide();
            }

        });
        $(document).ready(function () {

            $('div.setup-panel div a.btn-primary').trigger('click');
        });


        $(function () {
            $(".no-print").hide();
            $("#ctl00_ContentPlaceHolder1_gvRole").dataTable();
            $('#gvRole').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvTransportType').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvRole').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>

     
</asp:Content>

