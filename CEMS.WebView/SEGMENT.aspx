<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" MasterPageFile="~/CEMS.master" CodeBehind="SEGMENT.aspx.cs" Inherits="CEMS.WebView.SEGMENT" %>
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
    <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>

    <%-- <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>--%>

     <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>

    <section class="content" style="overflow-x: scroll">




        <!--body wrapper start-->
        <div class="wrapper">
            <asp:HiddenField runat="server" ID="hfUserID" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />

            <asp:HiddenField runat="server" ID="hfPassword" />
            <asp:HiddenField runat="server" ID="ID" />
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">


                            <span class="tools pull-right">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </span>
                            <br />
                        </header>
                        <div class="panel-body collapse" id="collapseExample">
                            <div class="row">
                                <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                                    <ContentTemplate>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Segment 2</label>
                                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlSegment2" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvSegment2" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="ddlSegment2" InitialValue="0" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Segment</label>
                                                <asp:TextBox ID="txtSegment" PlaceHolder="Segment" CssClass="form-control" runat="server" />
                                                <asp:RequiredFieldValidator ID="rfvSegment" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtSegment" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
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
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            SEGMENT 1  List
                            <span class="tools pull-right">
                                <asp:Button runat="server" CssClass="btn btn-primary " ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" CssClass="btn btn-primary " CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                    <asp:GridView Width="100%" UseAccessibleHeader="true"  AllowPaging="true" PageSize="10" AllowSorting="true" OnPageIndexChanging="gvUOM_PageIndexChanging" CssClass="table table-bordered table-striped" OnRowCommand="gvCpcCust_RowCommand1" runat="server" ID="gvCpcCust" AutoGenerateColumns="false">
                                        <%--AllowPaging="true" PageSize="10" AllowSorting="true"--%>
                                        <Columns>
                                            <asp:TemplateField AccessibleHeaderText="" ItemStyle-Width="40px">

                                                <HeaderTemplate>
                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="ID">
                                                <HeaderTemplate>
                                                    ID
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Segment 2">
                                                <HeaderTemplate>
                                                    Segment 2
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblSegment2" Text='<%#DataBinder.Eval(Container.DataItem,"Segment 2") %>'></asp:Label>
                                                    <asp:HiddenField ID="SegmentID2" runat="server" Value='<%#Eval("SegmentID2") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Segment">
                                                <HeaderTemplate>
                                                    Segment
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblSegment" Text='<%#DataBinder.Eval(Container.DataItem,"Segment") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField AccessibleHeaderText="Description">
                                                <HeaderTemplate>
                                                    Description
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="Status">
                                                <HeaderTemplate>
                                                    Status
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField AccessibleHeaderText="Edit">
                                                <HeaderTemplate>
                                                    Edit
                                                </HeaderTemplate>
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="imbtngvProspectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" runat="server" />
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




