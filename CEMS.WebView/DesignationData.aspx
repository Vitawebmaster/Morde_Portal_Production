<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="DesignationData.aspx.cs" Inherits="CEMS.WebView.DesignationData" EnableEventValidation="false" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="wrapper" style="overflow-x: scroll">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
         <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
        <asp:HiddenField ID="hfDesignationID" runat="server" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />

        <!-- Dealer replenisment form start -->
        <div class="row">
            <div class="col-md-12">
                <div class="panel">
                    <header class="panel-heading">
                        Designation Data
                            <span class="title-tools pull-right">
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                        <span></span>
                    </header>
                    <div class="panel-body collapse" id="collapseExample">
                        <form role="form" class="forms-title">
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Description Data</label>
                                        <asp:Label ID="lblDescriptiondata" runat="server" Font-Bold="true" Font-Names="Calibri"></asp:Label>
                                        <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtDesignations" />
                                        <asp:RequiredFieldValidator ID="rfvDescriptiondata" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDesignations" Text="Enter the Designations Data" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Description</label>
                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtDescription" />
                                        <asp:RequiredFieldValidator ID="rfvDescription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDescription" Text="Enter the Description" ForeColor="Red">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>

                            </div>

                            <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                        </form>
                    </div>
                </div>
            </div>
        </div>
        <!-- Dealer replenisment form end -->

        <!-- Dealer replenisment list start -->
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <header class="panel-heading">
                        Reason Master List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">

                            <asp:GridView Width="100%" CssClass="table table-bordered table-striped" runat="server" ID="gvDesignationData" OnRowCommand="gvDesignationData_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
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



                                    <asp:TemplateField HeaderText="DesignationID" AccessibleHeaderText="DesignationID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                        <ItemTemplate>

                                            <asp:Label runat="server" ID="lblDesignationID" Text='<%#DataBinder.Eval(Container.DataItem,"DesignationID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Designations" AccessibleHeaderText="Designations">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDesignations" Text='<%#DataBinder.Eval(Container.DataItem,"Designations") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Description" AccessibleHeaderText=" Description">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblDescripiton" Text='<%#DataBinder.Eval(Container.DataItem,"Descripiton") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                        <ItemTemplate>

                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="edit">

                                        <ItemTemplate>

                                            <asp:LinkButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" Text="Edit" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>


                        </div>
                    </div>
                </section>
            </div>
        </div>
        <!-- Dealer replenisment list end -->
    </div>

    <%-- <script type="text/javascript">


        $("#divDesignationData").hide();

        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divDesignationData").show();
            }
            else {
                $(this).val("Add New");
                $("#divDesignationData").hide();
            }

        });


        $("#divDesignationData").hide();
        $(function () {





            if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divDesignationData").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divDesignationData").hide();

            }
        });
        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDesignationData').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
    </script>--%>

    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDesignationData').find("input:checkbox").each(function () {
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




    </script>




</asp:Content>
