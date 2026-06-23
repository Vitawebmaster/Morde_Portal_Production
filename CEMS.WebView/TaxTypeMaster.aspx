<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="TaxTypeMaster" CodeBehind="TaxTypeMaster.aspx.cs" %>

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
                                <%--<div class="stepwizard">
                                        <div class="stepwizard-row setup-panel">
                                            <div class="stepwizard-step">
                                                <a href="#step-1" type="button" class="btn btn-primary btn-circle">1</a>
                                                <p>Step 1</p>
                                            </div>
                                            <div class="stepwizard-step">
                                                        <a href="#step-2" type="button" class="btn btn-default btn-circle" disabled="disabled">2</a>
                                                        <p>Step 2</p>
                                                    </div>
                                                    <div class="stepwizard-step">
                                                        <a href="#step-3" type="button" class="btn btn-default btn-circle" disabled="disabled">3</a>
                                                        <p>Step 3</p>
                                                    </div>
                                        </div>
                                    </div>--%>


                                <%--    <div class="row setup-content" id="step-1">--%>

                                <div class="col-lg-12">
                                    <!-- Bill to Start -->
                                    <div class="box-header">
                                        <h3 class="box-title">Tax Type Module</h3>
                                    </div>
                                    <form role="form">
                                        <asp:HiddenField runat="server" ID="hfTaxTypeId" />
                                        <div class="box-body">

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <label>Filter By</label>
                                                    <select id="cboSearch" runat="server" class="form-control">
                                                        <option value="select">Select</option>
                                                        <option value="TaxTypeID">TaxTypeID</option>
                                                        <option value="TaxType">TaxType</option>
                                                        <option value="Status">Status</option>
                                                    </select>
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:TextBox ID="txtSearchTerm" PlaceHolder="Filter Value" CssClass="form-control" runat="server" />
                                                </div>
                                            </div>

                                            <%--<div class="col-sm-2">
                                                <div class="form-group">
                                                    <br />
                                                    <input type="button" class="btn btn-primary" title="Add New" id="btnCreateLead" value="Add New" />
                                                </div>
                                            </div>--%>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" class="btn btn-primary" ID="btnSearch" Text="Search" OnClientClick="return CheckSelection(this.id)" OnClick="btnSearch_Click" />
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <br />
                                                    <asp:Button runat="server" class="btn btn-primary" ID="btnClear" Text="Clear" OnClientClick="return CheckSelection(this.id)" OnClick="btnClear_Click" /></td>
                                                </div>
                                            </div>

                                            <div class="col-sm-10">
                                                <div class="form-group">
                                                    
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <asp:Button runat="server" class="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                                </div>
                                            </div>

                                            <div class="col-sm-2">
                                                <div class="form-group">
                                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                                                </div>
                                            </div>

                                            <div class="col-sm-10">
                                                <div class="form-group">
                                                    <a data-toggle="collapse" data-parent="#accordion" href="#collapseTwo">
                                                        <h3>Tax Type Master</h3>
                                                        <asp:Button runat="server" class="btn btn-primary" ID="btnAdd" Text="Add New" OnClientClick="return CheckSelection(this.id)" OnClick="btnAdd_Click" />
                                                    </a>
                                                </div>
                                            </div>

                                            <div id="collapseTwo" class="panel-collapse collapse">
                                                <div class="box-body">
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Tax Type</label>
                                                            <asp:TextBox class="form-control" runat="server" MaxLength="100" ID="txtTaxType" />
                                                            <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Please fill in Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtTaxType"></asp:RequiredFieldValidator>
                                                        </div>
                                                    </div>

                                                    <%--<div class="col-sm-10">
                                                        <div class="form-group">
                                                        </div></div>--%>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <br />
                                                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
                                                            <asp:Button runat="server" ID="btnCancel" CausesValidation="false" Text="Cancel" CssClass="btn btn-primary" OnClick="btnCancel_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                </div>

                                <!-- /.box-body -->
                                </form>
                            </div>

                        </div>
                    </div>
                    <br />


                    <%--</div>--%>
                    <div class="box-body table-responsive no-padding" align="center">
                        <div class="chbSelAll">
                            <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                        </div>
                        <%--<asp:GridView ID="gvExpenseApproveReject" runat="server" BorderColor="#0073bf" HeaderStyle-Font-Size="Medium" Font-Size="Medium" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">--%>
                        <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvTaxType" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" OnRowCommand="gvTaxType_RowCommand" OnPageIndexChanging="gvTaxType_PageIndexChanging" AllowSorting="true">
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
                                        TaxType ID
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTaxTypeID" Text='<%#DataBinder.Eval(Container.DataItem,"TaxTypeID") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        TaxType
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblTaxType" Text='<%#DataBinder.Eval(Container.DataItem,"TaxType") %>'></asp:Label>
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

