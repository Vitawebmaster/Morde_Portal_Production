<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="CPCCustomerGroup.aspx.cs" Inherits="CEMS.WebView.CPCCustomerGroup" %>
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






<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <%--<asp:ScriptManager ID="ScriptManager1" runat="server" />--%>
    <asp:HiddenField runat="server" ID="hfUserID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />

    <asp:HiddenField runat="server" ID="hfPassword" />
    <asp:HiddenField runat="server" ID="ID" />
    <asp:HiddenField ID="hfSapId" runat="server" />
    <asp:HiddenField runat="server" ID="HiddenField1" />
    <section class="content"  style="overflow-x: scroll">

        <%--  <asp:HiddenField ID="hfModeofTransportID" runat="server" />
        <asp:HiddenField runat="server" ID="HiddenField2" />--%>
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
                            CPC Customer Group
                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" id="btnAdd" value="Add New" data-toggle="collapse" runat="server" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>


                            </span>
                        </header>


                        <div class="panel-body collapse" id="collapseExample">
                            <div role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Group Name</label>
                                            <asp:TextBox ID="txtgroupname" PlaceHolder="group name" CssClass="form-control" runat="server" />
                                            <asp:RequiredFieldValidator ID="rfvgroupname" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtgroupname" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Description</label>
                                            <asp:TextBox ID="txtDiscription" PlaceHolder="Description" CssClass="form-control" runat="server" />
                                            <asp:RequiredFieldValidator ID="rfvDiscription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDiscription" Text="*" ForeColor="Red">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                </div>

                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                            </div>
                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            CPC Customer Group List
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
                                    <%--<asp:GridView runat="server" CssClass="table table-striped table-bordered" ID="GridView1" AutoGenerateColumns="false" AllowPaging="true" OnPageIndexChanging="gvUser_PageIndexChanging" OnRowCommand="gvUser_RowCommand">--%>
                                    <asp:GridView Width="100%" CssClass="table table-bordered table-striped" OnRowCommand="gvCpcCust_RowCommand" runat="server" ID="gvCpcCust" AutoGenerateColumns="false">
                                        <PagerStyle CssClass="gvPagerCss" />
                                        <Columns>
                                            <%-- <asp:TemplateField HeaderText="Select">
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

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    ID
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Group Name
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblGroupName" Text='<%#DataBinder.Eval(Container.DataItem,"GroupName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Description
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>



                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Status
                                                </HeaderTemplate>
                                                <ItemTemplate>

                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    Edit
                                                </HeaderTemplate>
                                                <ItemTemplate>

                                                    <%-- <asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server" />--%>
                                                    <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" Text="Edit" runat="server"></asp:LinkButton>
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
        <%--</div>--%>
        <%--</div>--%>
    </section>


    <script type="text/javascript">

        //$(function () {

        //    if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
        //        $("#collapseExample").show();

        //        $("#btnAdd").val("Cancel");
        //    }

        //    else {
        //        $("#collapseExample").hide();

        //    }
        //});

        $("#collapseExample").hide();



        //$(document).ready(function () {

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

            //});


          


            //function selectall(chk) {
            //    $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
            //        if (this != chk) {
            //            this.checked = chk.checked;
            //        }
            //    });
            //}

           

        });


        if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
            $("#collapseExample").show();

            $("#btnAdd").val("Cancel");
        }

        else {
            $("#collapseExample").hide();

        }

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>
</asp:Content>








