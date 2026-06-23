<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="PaymentTerms" CodeBehind="PaymentTerms.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <%-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script>--%>

    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
            <asp:ScriptManager ID="ScriptManager1" runat="server" />


            <section class="content" style="overflow-x: scroll">
                <div class="row" style="margin: 0; padding: 0;">
                    <div class="box box-primary">
                        <div class="box-header">
                            <div class="container_order">


                                <div class="col-lg-12">
                                    <!-- Bill to Start -->
                                    <div class="box-header">
                                        <h3 class="box-title">Payment Term</h3>
                                    </div>
                                    <form role="form">
                                        <asp:HiddenField ID="hfPTId" runat="server" />
                                        <div class="box-body">
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Filter By</label>
                                                    <select id="cboSearch" runat="server" class="form-control">
                                                        <option value="select">Select</option>
                                                        <option value="PTID">PT ID</option>
                                                        <option value="PTType">PT Type</option>
                                                        <option value="PaymentTerm">Payment Term</option>
                                                        <option value="Description">Description</option>
                                                        <option value="Status">Status</option>

                                                    </select>
                                                </div>
                                            </div>
                                            <div class="col-sm-3">
                                                <div class="form-group">
                                                    <label>Search Item</label>
                                                    <asp:TextBox ID="txtSearchTerm" PlaceHolder="Filter Value" CssClass="form-control" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" ID="btnSearch" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />
                                                    <asp:Button runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" ID="btnClear" Text="Clear" OnClientClick="return CheckSelection(this.id)" OnClick="btnClear_Click" />


                                                    <asp:Label runat="server" ID="lblMessage" CssClass="divMessageBox"></asp:Label>

                                                </div>
                                            </div>

                                            <div class="col-sm-10">
                                                <div class="form-group">
                                                </div>
                                            </div>

                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPTtype1" Visible="false" Text="Payment Type" Font-Bold="true" runat="server"></asp:Label>
                                                    <asp:TextBox CssClass="form-control" Visible="false" runat="server" MaxLength="100" ID="txtPTtype" />
                                                    <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPTtype"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>

                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPIType1" runat="server" Text="Payment Type" Font-Bold="true" Visible="false"></asp:Label>
                                                    <asp:TextBox CssClass="form-control" Visible="false" runat="server" MaxLength="100" ID="txtPaymentterm" TextMode="MultiLine" />
                                                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPaymentterm"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>


                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <asp:Label ID="lblDescription1" runat="server" Text="Description" Font-Bold="true" Visible="false"></asp:Label>
                                                    <asp:TextBox CssClass="form-control" Visible="false" runat="server" MaxLength="100" ID="txtDescription" TextMode="MultiLine" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtDescription"></asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-sm-10">
                                                <div class="form-group">
                                                </div>
                                            </div>


                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <asp:Button runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <asp:Button runat="server" CssClass="btn btn-primary nextBtn btn-lg pull-right" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary nextBtn btn-lg pull-right" OnClick="btnSubmit_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <!-- /.box-body -->
                                    </form>
                                </div>

                            </div>
                        </div>
                        <br />
                        <hr />

                        <%--</div>--%>
                        <div class="box-body table-responsive no-padding" align="center">
                            <div class="chbSelAll">
                                <asp:CheckBox runat="server" ID="chkboxSelectAll" Visible="false" />
                            </div>
                            <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="mGrid" AutoGenerateColumns="false">--%>
                            <asp:GridView Width="100%" Style="text-align: center;" CssClass="table table-striped table-bordered" runat="server" ID="gvPT" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" OnRowCommand="gvPT_RowCommand" OnPageIndexChanging="gvPT_PageIndexChanging" AllowSorting="true">
                                <PagerStyle CssClass="gvPagerCss" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Select">
                                        <ItemTemplate>
                                            <div class="GridCheckBox">
                                                <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            PT ID
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPTID" Text='<%#DataBinder.Eval(Container.DataItem,"PTID") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            PTType
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPTType" Text='<%#DataBinder.Eval(Container.DataItem,"PTType") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            Payment Terms
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label runat="server" ID="lblPaymentTerm" Text='<%#DataBinder.Eval(Container.DataItem,"PaymentTerm") %>'></asp:Label>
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

                                            <asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>

                        </div>
                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">

    
    </script>



</asp:Content>

