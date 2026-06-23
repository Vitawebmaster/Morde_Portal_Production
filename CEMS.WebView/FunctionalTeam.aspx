<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="FunctionalTeam.aspx.cs" Inherits="CEMS.WebView.FunctionalTeam" %>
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

    <div class="wrapper" style="overflow-x: scroll">
        <div class="row">
            <div class="col-md-12">
                <section class="panel">
                    <asp:ScriptManager ID="ScriptManager1" runat="server" />
                         <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
                    <header class="panel-heading">

                        <span class="tools pull-right">
                            <asp:HiddenField ID="hfFunctinalId" runat="server" />
                            <asp:HiddenField runat="server" ID="hfchkEdit" />

                            <%--<button class="btn btn-new" type="button" data-toggle="collapse" runat="server" id="btnAdd" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                             <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>

                        </span>
                        <br />
                    </header>

                    <div class="panel-body collapse" id="collapseExample">

                        <div role="form" class="forms-title">
                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Team Type</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtTeamType" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" SetFocusOnError="true" ErrorMessage="**" ControlToValidate="txtTeamType"  runat="server" ValidationGroup="vgSubmit" />
                                    </div>
                                </div>

                                <%--<div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Chef</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtChef" CssClass="form-control" />

                                    </div>
                                </div>--%>

                                <%-- <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Sales Team</label>

                                        <asp:TextBox class="TextBox" runat="server" ID="txtSalesTeam" CssClass="form-control" />

                                    </div>
                                </div>--%>

                                <%--<div class="col-sm-2">
                                    <div class="form-group">
                                        <br />
                                        <br />

                                    </div>
                                </div>--%>
                            </div>
                        </div>
                        <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                    </div>
                </section>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-md-12">
            <section class="panel">
                <header class="panel-heading">
                    Functional Team List
 <span class="tools pull-right">
     <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
     <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
 </span>
                </header>
                <div class="panel-body">
                    <div class="adv-table">
                        <div class="display table table striped">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                            </div>
                            <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvFunctionalTeam" OnRowCommand="gvFunctionalTeam_RowCommand" AutoGenerateColumns="false" UseAccessibleHeader="true">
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




                                    <asp:TemplateField HeaderText="Functional Team ID" AccessibleHeaderText="Functional Team ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblFunctionalTeamID" Text='<%#DataBinder.Eval(Container.DataItem,"FunctionalTeamID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Team Type" AccessibleHeaderText="Team Type">

                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblTeamType" Text='<%#DataBinder.Eval(Container.DataItem,"TeamType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <%-- <asp:TemplateField HeaderText="Chef" AccessibleHeaderText="Chef">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblChef" Text='<%#DataBinder.Eval(Container.DataItem,"Chef") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                    <%--<asp:TemplateField HeaderText="Sales Team" AccessibleHeaderText="Sales Team">

                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblSalesTeam" Text='<%#DataBinder.Eval(Container.DataItem,"SalesTeam") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                        <ItemTemplate>

                                            <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                        <ItemTemplate>

                                            <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" class="fa fa-edit" runat="server" />--%>

                                            <asp:LinkButton ID="imbtngvprospectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <%--</div>--%>
            </section>
        </div>
    </div>

    <%--</div>--%>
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
                // $(".stepwizard").hide(); ///use for hide the stepwizard
                $("#ctl00_ContentPlaceHolder1_gvFunctionalTeam").dataTable();
                //$("#example1").dataTable();
                $('#gvCity').dataTable({
                    "bPaginate": true,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bSort": true,
                    "bInfo": true,
                    "bAutoWidth": false
                });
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
            $('#ctl00_ContentPlaceHolder1_gvFunctionalTeam').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }
           
    

    </script>

</asp:Content>
