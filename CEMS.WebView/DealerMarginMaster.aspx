<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="DealerMarginMaster.aspx.cs" MasterPageFile="~/CEMS.master"
    Inherits="CEMS.WebView.DealerMarginMaster" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }

        .hideGridColumn {
            display: none;
        }
    </style>




</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <asp:HiddenField runat="server" ID="hfRoleID" />
            <asp:HiddenField runat="server" ID="hfchkEdit" />


            <div class="wrapper" style="overflow-x: scroll">

                <!-- Dealer replenisment form start -->
                <div class="row">
                    <div class="col-md-12">
                        <div class="panel">
                            <header class="panel-heading">
                                  <div align="center">
                                    <header class="panel-heading">
                                        <uc1:uscmsgbox id="uscMsgBox1" runat="server" class="panel-heading" />
                                    </header>
                                </div>

                                <span class="title-tools pull-right">
                                    <button class="btn btn-new" type="button" value="Add New" id="btnAdd" data-toggle="collapse" href="#collapseExample" aria-expanded="false" aria-controls="collapseExample"><i class="fa fa-plus"></i>Add New</button>
                                </span>
                                <br />
                                <span></span>
                            </header>
                            <div class="panel-body">
                                <div role="form" class="forms-title">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Select Dealer</label>
                                                <asp:DropDownList ID="ddlDealer" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDealer_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvddlDealer" runat="server" ControlToValidate="ddlDealer" InitialValue="0" Display="Dynamic" ErrorMessage="**" ValidationGroup="vgSubmit" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Select Material</label>
                                                <asp:DropDownList ID="ddlMaterial" runat="server" CssClass="form-control"></asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredValidator12" runat="server" ControlToValidate="ddlMaterial" InitialValue="0" ErrorMessage="**" ValidationGroup="vgSubmit" />

                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Margine In Per (%)</label>
                                                <asp:TextBox ID="txtMargineInPercentage" runat="server" CssClass="form-control" onkeypress="return ValDigit(this);"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvMargineInPercentage" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtMargineInPercentage" ErrorMessage="**"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Start Date</label>
                                                <asp:TextBox ID="txtStartDate" AutoPostBack="true" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvStartDate" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtStartDate" ErrorMessage="**"></asp:RequiredFieldValidator>



                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>End Date</label>
                                                <asp:TextBox ID="txtEndDate" runat="server" AutoPostBack="true" OnTextChanged="txtEndDate_TextChanged" CssClass="form-control"></asp:TextBox>

                                                <asp:RequiredFieldValidator ID="rfvEndDate" ValidationGroup="vgSubmit" runat="server" ControlToValidate="txtEndDate" ErrorMessage="**"></asp:RequiredFieldValidator>
                                                <%-- <asp:CompareValidator ID="CompareValidator1" ValidationGroup="vgSubmit" ForeColor="Red" runat="server" ControlToValidate="txtStartDate" ControlToCompare="txtEndDate" Display="Static" Operator="GreaterThanEqual" Type="Date"></asp:CompareValidator>--%>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="col-md-1 pull-right">

                                        <%--<button type="submit" class="btn btn-primary pull-right">Submit</button>--%>
                                        <asp:Button runat="server" CssClass="btn btn-primary" ID="btnSubmit" Text="Submit" OnClick="btnSubmit_Click" ValidationGroup="vgSubmit" />
                                    </div>
                                </div>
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
                              
                                <span class="tools pull-left">

                                    <div class="col-md-1 ">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upRM" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>
                                    </div>
                                </span>
                                <span class="tools pull-right">
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnActivate" Text="Activate" OnClick="btnActivate_Click" OnClientClick="return CheckSelection(this.id)" />
                                    <%--<button class="btn btn-primary" type="button">Deactive</button>--%>
                                    <asp:Button runat="server" CssClass="btn btn-primary" ID="btnDeactivate" Text="Deactivate" OnClick="btnDeactivate_Click"
                                        OnClientClick="return CheckSelection(this.id)" />
                                </span>
                                <br />
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">

                                    <asp:GridView runat="server" CssClass="table table-striped table-bordered" UseAccessibleHeader="true" ID="gvDealerMarginMaster" AutoGenerateColumns="false">


                                        <Columns>


                                            <asp:TemplateField ItemStyle-Width="40px" AccessibleHeaderText="">

                                                <HeaderTemplate>
                                                    <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="ID" HeaderStyle-CssClass="text-center" AccessibleHeaderText="ID" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerMarginMasterID" Text='<%#DataBinder.Eval(Container.DataItem,"Dealer_Margin_Master_ID") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Dealer Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Dealer Name">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDealerName" Text='<%#DataBinder.Eval(Container.DataItem,"DealerName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Material" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Material">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Margin" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="Margin">
                                                <ItemTemplate>
                                                    <%--<asp:HiddenField runat="server" ID="hfDealerID" Value='<%#DataBinder.Eval(Container.DataItem,"DealerID") %>'></asp:HiddenField>--%>
                                                    <asp:Label runat="server" ID="lblMargin" Text='<%#DataBinder.Eval(Container.DataItem,"Margin","{0:n2}") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Start Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Start Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"Start_Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="End Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="End Date">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblEndDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"End_Date").ToString()).ToString("dd MMM yyyy") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStatus" Text=' <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>'></asp:Label>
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
        </ContentTemplate>
    </asp:UpdatePanel>


    <script type="text/javascript">

        function pageLoad() {
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

        };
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

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvDealerMarginMaster').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

    </script>



</asp:Content>
