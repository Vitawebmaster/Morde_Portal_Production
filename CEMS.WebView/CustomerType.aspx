<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CustomerType.aspx.cs" Inherits="CEMS.WebView.CustomerType" EnableEventValidation="false" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <section class="content" style="overflow-x: scroll">
                <asp:HiddenField ID="hfSapId" runat="server" />
                <asp:HiddenField runat="server" ID="hfchkEdit" />
                <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

                <div align="center">
                    <header class="panel-heading">
                        <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    </header>
                </div>
                <!--body wrapper start-->
                <div class="wrapper">

                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <div class="col-md-1 pull-left">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>

                                    <div class="col-md-1 pull-right">
                                        <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>

                                    </div>
                                    <br />
                                </header>


                                <div class="panel-body">
                                    <form role="form" class="forms-title">
                                        <div class="row">
                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Sap Key</label>

                                                    <asp:TextBox class="txtSapKey" runat="server" MaxLength="100" ID="txtSapKey" CssClass="form-control" />
                                                    <asp:RequiredFieldValidator ID="rfvSapKey" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtSapKey" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>


                                            <div class="col-md-4">
                                                <div class="form-group">
                                                    <label>Description</label>

                                                    <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />
                                                    <asp:RequiredFieldValidator ID="rfvDescription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDescription" Text="*" ForeColor="Red">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                        </div>

                                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                                    </form>
                                </div>


                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12">
                            <section class="panel">
                                <header class="panel-heading">

                                    <span class="tools pull-right">
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                        <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                    </span>
                                    <br />
                                </header>


                                <div class="panel-body">
                                    <div class="adv-table">
                                        <div class="display table table-striped" align="center">
                                            <div class="chbSelAll">
                                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                            </div>
                                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvCustomerType" OnRowCommand="gvCustomerType_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
                                                <PagerStyle CssClass="gvPagerCss" />
                                                <Columns>
                                                    <%--<asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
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

                                                    <asp:TemplateField HeaderText="Sap Key ID" AccessibleHeaderText="Sap Key ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSapKeyID" Text='<%#DataBinder.Eval(Container.DataItem,"SapKeyID") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Sap Key" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Sap Key">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblSapKey" Text='<%#DataBinder.Eval(Container.DataItem,"SapKey") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Description"	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Description">

                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Status"	HeaderStyle-CssClass="text-center" AccessibleHeaderText="Status">

                                                        <ItemTemplate>

                                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Edit">

                                                        <ItemTemplate>

                                                            <asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" Text="Edit" runat="server" />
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
                <%--</div>--%>
                <%--</div>--%>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <%--   <script type="text/javascript">

        $(function () {
            //

            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divCustomerType").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divCustomerType").hide();

            }
        });



        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvCustomerType").dataTable();

            $('#gvCustomerType').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });





        $("#divCustomerType").hide();
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divCustomerType").show();
            }
            else {
                $(this).val("Add New");
                $("#divCustomerType").hide();
            }

        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCustomerType').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>--%>


    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCustomerType').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".panel-body collapse").stop().slideToggle();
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

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvCustomerType").dataTable();

            $('#gvCustomerType').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


    </script>





</asp:Content>
