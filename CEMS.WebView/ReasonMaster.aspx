<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="ReasonMaster.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.ReasonMaster" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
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
          <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
          
            <asp:HiddenField runat="server" ID="hfReasonID" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">

                            <span class="title-tools pull-right">
                                <%-- <button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>
                            </span>
                            <br />
                        </header>
                        <div class="panel-body collapse" id="collapseExample">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                <ContentTemplate>
                                    <%-- <form role="form" class="forms-title">--%>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Reason Code</label>
                                                <asp:TextBox ID="txtReasonCode" runat="server" class="form-control" placeholder="ReasonCode"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtReasonCode"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Reason Name</label>
                                                <asp:TextBox ID="txtReasonName" runat="server" class="form-control" placeholder="ReasonName"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvReasonName" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtReasonName"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                            <%--     </form>--%>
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
                                <asp:Button runat="server" CssClass="btn btn-primary " ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                                <asp:Button runat="server" CssClass="btn btn-primary  " CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeActivate_Click" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">
                              <%--  <table class="table table-striped table-bordered" id="dynamic-table">
                                    <thead>
                                        <tr>--%>
                                <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="False" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>
                                            <asp:GridView ID="gvReasonMaster" OnRowCommand="gvReasonMaster_RowCommand" CssClass="table table-striped table-bordered" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">
                                                <Columns>

                                                    <%-- <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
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

                                                    <asp:TemplateField HeaderText="ReasonID" AccessibleHeaderText="ReasonID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReasonID" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonID") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="ReasonCode" AccessibleHeaderText="ReasonCode">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReasonCode" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonCode") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="ReasonName" AccessibleHeaderText="ReasonName">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblReasonName" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonName") %>' runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                        <ItemTemplate>
                                                            <asp:Label runat="server" ID="lblStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="imbtngvprospectus" Text="Edit" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server"></asp:LinkButton>
                                                            <%-- <asp:ImageButton ID="imbtngvprospectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/images/icon-edit.png" runat="server" />--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <%-- <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">
                            <ItemTemplate>
                               
                                <asp:ImageButton ID="lnkEdit" CommandName="Edit" CausesValidation="false" CommandArgument='<%#((GridViewRow)Container).RowIndex %>' ImageUrl="~/Images/icon-edit.png" runat="server" />
                            </ItemTemplate>
                            <ItemStyle />
                        </asp:TemplateField>--%>
                                                </Columns>


                                            </asp:GridView>
                                        
                            </div>
                        </div>
                    </section>
                </div>
            </div>
            <!-- Dealer replenisment list end -->
        </div>
    </section>
    <script type="text/javascript">
 

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvReasonMaster').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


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
                $("#ctl00_ContentPlaceHolder1_gvReasonMaster").dataTable();
                $('#gvTempSOGrid').dataTable({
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

        
    </script>
</asp:Content>
