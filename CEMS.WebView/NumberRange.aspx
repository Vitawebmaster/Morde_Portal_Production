<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="NumberRange.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.NumberRange" %>
<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x: scroll">
          <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div align="center">
            <header class="panel-heading">
                <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            </header>
        </div>
        <div class="wrapper">
         
            <!-- Dealer replenisment form start -->
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            Number Range
                            <span class="title-tools pull-right">
                                <%--<button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>--%>
                                <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>




                            </span>
                            <span></span>
                        </header>
                        <div class="panel-body collapse" id="collapseExample">
                            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upBasicPrice">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Distributor Name </label>
                                                <asp:TextBox ID="txtDistributorName" runat="server" class="form-control" AutoPostBack="true" OnTextChanged="txtDistributorName_TextChanged" placeholder="DistributorName"></asp:TextBox>
                                                <cc1:AutoCompleteExtender ID="autoCustomerName" runat="server" ServiceMethod="GetName"
                                                    MinimumPrefixLength="1"
                                                    CompletionInterval="100" EnableCaching="false" CompletionSetCount="10"
                                                    TargetControlID="txtDistributorName"
                                                    CompletionListCssClass="completionList"
                                                    CompletionListItemCssClass="listItem"
                                                    CompletionListHighlightedItemCssClass="itemHighlighted">
                                                </cc1:AutoCompleteExtender>
                                                <asp:RequiredFieldValidator ID="rfvType" runat="server" ErrorMessage="Enter the Distributor Name" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtDistributorName"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Distributor No</label>
                                                <asp:TextBox ID="txtDistributorNo" Enabled="false" runat="server" class="form-control" placeholder="DistributorNo"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group" aria-required="true">
                                                <label>Object Type </label>
                                                <asp:DropDownList runat="server" ID="ddlDocument" AutoPostBack="true" OnTextChanged="ddldocument_textchanged" class="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Select the Object Type" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="ddlDocument" InitialValue="0"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Start No</label>
                                                <asp:TextBox runat="server" ID="txtStartNo" class="form-control" placeholder="StartNo" onkeypress="return ValDigit(this);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter the Start No" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtStartNo"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>End Number</label>

                                                <asp:TextBox runat="server" ID="txtEndNumber" class="form-control" placeholder="EndNumber" onkeypress="return ValDigit(this);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter the End No" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtEndNumber"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Prefix</label>

                                                <asp:TextBox runat="server" ID="txtPrefix" class="form-control" placeholder="Prefix"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter the Prefix" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtPrefix"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Suffix</label>

                                                <asp:TextBox runat="server" ID="txtSuffix" class="form-control" placeholder="Suffix"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter the Suffix" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtSuffix"></asp:RequiredFieldValidator>


                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Current Number</label>

                                                <asp:TextBox runat="server" ID="txtCurrentNumber" class="form-control" placeholder="CurrentNumber" onkeypress="return ValDigit(this);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter the Current Number" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtCurrentNumber"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                        <div class="col-md-4">
                                            <div class="form-group">
                                                <label>Key</label>

                                                <asp:TextBox runat="server" ID="txtKey" class="form-control" placeholder="Key"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Enter the Key" ValidationGroup="vgSubmit" Display="Dynamic" ControlToValidate="txtKey"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                          
                            <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                        </div>
                    </div>
                </div>
            </div>
         
            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            Number Range List
                            <span class="tools pull-right">
                                <asp:Button runat="server" class="btn btn-primary" Visible="false" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" />
                            
                                <asp:Button runat="server" class="btn btn-primary" ID="btnDeactivate" Visible="false" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" />
                            </span>
                        </header>
                        <div class="panel-body">
                            <div class="adv-table">

                                <asp:GridView runat="server" Width="100%" class="table table-bordered table-striped" ID="gvnorange" AutoGenerateColumns="false">

                                    <Columns>

                                        <asp:TemplateField HeaderText="No Range ID" AccessibleHeaderText="No Range ID" Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblNoRangeID" Text='<%#DataBinder.Eval(Container.DataItem,"NoRangeID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Distributor Name" AccessibleHeaderText="Distributor Name">

                                            <ItemTemplate>

                                                <asp:Label runat="server" ID="lblDistributorName" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Distributor No" AccessibleHeaderText="Distributor No">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDistributorNo" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorSAPNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--  <asp:TemplateField HeaderText="Distributor ID" AccessibleHeaderText="Distributor ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">

                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblDistributorID" Text='<%#DataBinder.Eval(Container.DataItem,"DistributorID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Object Type" AccessibleHeaderText="Object Type">


                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDocument" Text='<%#DataBinder.Eval(Container.DataItem,"ObjectType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="StartNo" AccessibleHeaderText="StartNo">


                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblStartNo" Text='<%#DataBinder.Eval(Container.DataItem,"StartNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="End Number" AccessibleHeaderText="End Number">


                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblEndNumber" Text='<%#DataBinder.Eval(Container.DataItem,"EndNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Current Number" AccessibleHeaderText="Current Number">


                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblCurrentNumber" Text='<%#DataBinder.Eval(Container.DataItem,"CurrentNumber") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--<asp:TemplateField>
                        <HeaderTemplate>Prefix</HeaderTemplate>

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblPrefix" Text='<%#DataBinder.Eval(Container.DataItem,"lblPrefix") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Prefix" AccessibleHeaderText="Prefix" Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblPrefix" Text='<%#DataBinder.Eval(Container.DataItem,"Prefix") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%-- <asp:TemplateField>
                        <HeaderTemplate>Suffix</HeaderTemplate>

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblSuffix" Text='<%#DataBinder.Eval(Container.DataItem,"Suffix") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Suffix" AccessibleHeaderText="Suffix" Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblSuffix" Text='<%#DataBinder.Eval(Container.DataItem,"Suffix") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <%--<asp:TemplateField>
                        <HeaderTemplate>Display No</HeaderTemplate>

                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblDisplayNo" Text='<%#DataBinder.Eval(Container.DataItem,"DisplayNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Display No" AccessibleHeaderText="Display No" Visible="false">

                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lblDisplayNo" Text='<%#DataBinder.Eval(Container.DataItem,"DisplayNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <%--                <asp:templatefield>


                    <headertemplate>status</headertemplate>
                    <itemtemplate>

                        <%#databinder.eval(container.dataitem,"isactive").tostring()=="true"?"active":"deactive" %>
                        <%--<asp:button cssclass="gridbutton" runat="server" id="btnedit" text="edit" commandname="cmdedit" commandargument="<%#((gridviewrow)container).rowindex %>" />
                        <asp:button cssclass="gridbutton" id="btnisactive" runat="server" commandname="cmdisactive" commandargument='<%#((gridviewrow)container).rowindex%>' text='<%#databinder.eval(container.dataitem,"isactive").tostring()=="true"?"deactivate":"activate" %>' />
                    </itemtemplate>
                </asp:templatefield>
    <asp:templatefield headertext="edit">
                        <itemtemplate>
                        <asp:linkbutton id="lnkedit" runat="server" causesvalidation="false" class="fa fa-edit" commandname="edit"></asp:linkbutton>
                        </itemtemplate>
                        <itemstyle  />
                 </asp:templatefield>--%>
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

        function ValDigit(val) {

            var keyCodeEntered = (event.which) ? event.which : (window.event.keyCode) ? window.event.keyCode : -1;

            if ((keyCodeEntered >= 48) && (keyCodeEntered <= 57)) {

                return true;

            }

            else if (keyCodeEntered == 46) {

                if ((val.value) && (val.value.indexOf('.') >= 0))

                    return false;

                else

                    return true;

            }



            return false;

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
            $('#ctl00_ContentPlaceHolder1_gvnorange').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>

</asp:Content>


