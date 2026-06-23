<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="UOMMaster.aspx.cs" Inherits="UOMMaster" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <style type="text/css">
        .auto-style1 {
            height: 39px;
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
    <section class="content" style="overflow-x:scroll">
        <div class="wrapper">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <div align="center">

            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>

            <asp:HiddenField runat="server" ID="hfUserID" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />
            <asp:HiddenField runat="server" ID="hfRoleID" />
            <asp:HiddenField runat="server" ID="hfUOMId" />
            <asp:HiddenField runat="server" ID="hfLabourTypeID" />
            <asp:HiddenField runat="server" ID="hfPassword" />
            <asp:HiddenField runat="server" ID="HiddenField2" />
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">

                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                            <br />
                            <span></span>
                        </header>
                        <div class="panel-body collapse" id="collapseExample">
                            <%--<form role="form" class="forms-title">--%>
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>UOM Name</label>
                                        <%--<asp:TextBox class="TextBox" ID="txtEmployeeID" runat="server" TextMode="SingleLine" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ErrorMessage="Please fill the Employee ID."
                                                ValidationGroup="vgSubmit" ControlToValidate="txtEmployeeID"></asp:RequiredFieldValidator>--%>
                                        <asp:TextBox class="TextBox" runat="server" MaxLength="100" ID="txtUOMName" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtUOMName"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="form-group">
                                        <label>Description</label>
                                        <%--<asp:TextBox class="TextBox" ID="txtName" runat="server" TextMode="SingleLine" CssClass="form-control"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please fill the Employee ID."
                                                ValidationGroup="vgSubmit" ControlToValidate="txtEmployeeID"></asp:RequiredFieldValidator>--%>

                                        <asp:TextBox CssClass="form-control" runat="server" MaxLength="100" ID="txtUOMDescription" TextMode="MultiLine" />
                                        <div class="divError">
                                            <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtUOMDescription"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                </div>
                            </div>
                            <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            <%--<asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit"  CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click"  />--%>
                            <%-- </form>--%>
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
                            UOM Master List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table striped">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvUOM" AutoGenerateColumns="false" UseAccessibleHeader="true" OnRowCommand="gvUOM_RowCommand">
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
                                            <asp:TemplateField HeaderText="UOM ID" AccessibleHeaderText="UOM ID">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblUOMID" Text='<%#DataBinder.Eval(Container.DataItem,"UOMID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="UOM Name" AccessibleHeaderText="UOM Name">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblUOMName" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="UOM Description" AccessibleHeaderText="UOM Description">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblUOMDescription" Text='<%#DataBinder.Eval(Container.DataItem,"UOMDescription") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                <ItemTemplate>
                                                    <asp:LinkButton ID="imbtngvProspectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server"  ></asp:LinkButton>
                                                    <%--<asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server" />--%>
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

                $("#ctl00_ContentPlaceHolder1_gvUOM").dataTable();

                $('#gvUOM').dataTable({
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
            $('#ctl00_ContentPlaceHolder1_gvUOM').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>

</asp:Content>

