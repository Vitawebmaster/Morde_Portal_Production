<%@ Page Title="Access Module Master Management" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeFile="AccessModuleMaster.aspx.cs" Inherits="AccessModuleMaster" %>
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />

    <section class="content" style="overflow-x: scroll"">
        <%--<div>--%>

     <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <asp:UpdatePanel ID="upTourLimit" UpdateMode="Conditional" runat="server">
            <ContentTemplate>
                <asp:HiddenField runat="server" ID="hfAccessModuleID" />
                <asp:HiddenField runat="server" ID="hfRoleID" />
                <asp:HiddenField runat="server" ID="hfUserID" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
           
                <div class="wrapper">
                    <!-- Tour Limit  form start -->
                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Access Module Master
                           <%-- <span class="title-tools pull-right">
                                <button class="btn btn-new addNew" type="button" id="btnAdd" value="Add New" runat="server"><i class="fa fa-plus"></i>Add New</button>
                            </span>--%>
                                </header>


                                <div class="panel-body" id="collapseExample">
                                    <div role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Role </label>
                                                    <asp:DropDownList runat="server" ID="ddlRole" class="form-control" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="*" ControlToValidate="ddlRole" runat="server" ValidationGroup="vgSubmit" CssClass="ErrorText" InitialValue="Select Role" />

                                                </div>
                                            </div>

                                        </div>
                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" class="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                    </div>
                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">
                                    Access Module Master List
                       
                                </header>

                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <asp:GridView runat="server" ID="gvAccessModule" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowDataBound="gvAccessModule_RowDataBound">

                                                <Columns>

                                                    <asp:TemplateField HeaderText="Sr.No" AccessibleHeaderText="Sr.No">
                                                        <ItemTemplate>
                                                            <%#((GridViewRow)Container).RowIndex+1 %>
                                                            <asp:HiddenField runat="server" ID="hfgvAccessModuleID" Value='<%#DataBinder.Eval(Container.DataItem,"AccessModuleID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Module" AccessibleHeaderText="Module">
                                                        <ItemTemplate>
                                                            <asp:Label Text='<%#DataBinder.Eval(Container.DataItem,"Title") %>' runat="server" ID="lblTitle" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Web"  AccessibleHeaderText="Web">
                                                        
                                                        <ItemTemplate>
                                                            <asp:CheckBox runat="server" ID="cbWeb" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Mobile" AccessibleHeaderText="Mobile">
                                                        <ItemTemplate>
                                                            <asp:CheckBox runat="server" ID="cbMobile" Enabled='<%#Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"IsWeb").ToString()=="True"?"False":"True") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="IsModule" AccessibleHeaderText="IsModule" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblIsModule" Text='<%#DataBinder.Eval(Container.DataItem,"IsModule") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="ParentID" AccessibleHeaderText="ParentID" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblParentID" Text='<%#DataBinder.Eval(Container.DataItem,"ParentID") %>'></asp:Label>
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
              
            </ContentTemplate>
        </asp:UpdatePanel>
    </section>

    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvAccessModule').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

        $(document).ready(function () {




            $(function () {
                $(".no-print").hide();
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvUser").dataTable();
                //$("#example1").dataTable();
                $('#gvUser').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
            });




            //$(".addNew").click(function () {

            //    $(".collapse").stop().slideToggle();
            //    if ($(this).val() == "Add New") {
            //        $(this).val("Cancel");
            //        $("#collapseExample").show();
            //    }
            //    else {
            //        $(this).val("Add New");
            //        $("#collapseExample").hide();
            //    }

            //});

            function selectall(chk) {
                $('#ctl00_ContentPlaceHolder1_gvUser').find("input:checkbox").each(function () {
                    if (this != chk) {
                        this.checked = chk.checked;
                    }
                });
            }

        });

</script>
</asp:Content>

