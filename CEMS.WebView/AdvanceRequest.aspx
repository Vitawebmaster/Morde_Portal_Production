<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="AdvanceRequest" EnableEventValidation="false" CodeBehind="AdvanceRequest.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">
                <!-- Customer list start -->
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <div role="form" class="forms-title">
                                <!-- Advance request application form start -->
                                <header class="panel-heading">
                                    Advance Request Application
                                    <span class="tools pull-right">
                                        <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click"/>
                                    <div class="col-md-1 ">
                                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1" DisplayAfter="0">
                                            <ProgressTemplate>

                                                <img src="Images/ajax-loader.gif" />

                                            </ProgressTemplate>
                                        </asp:UpdateProgress>

                                    </div>
                                        <asp:Button ID="btnBACK" Text=" Home " OnClick="btnBACK_Click" CssClass="btn btn-primary  pull-left" runat="server" />
                                </span>
                                </header>
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Name</label>
                                                <asp:TextBox ID="txtName" AutoPostBack="true" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Date</label>
                                                <asp:TextBox ID="txtDate" runat="server" Enabled="false" Class="form-control"></asp:TextBox>
                                                <cc1:CalendarExtender ID="calInvDate" TargetControlID="txtDate" Enabled="true" Format="dd/MM/yyyy" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList ID="ddlStatus" Enabled="false" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Advance Ammount </label>
                                                <asp:TextBox ID="txtAdvanceAmmountRequest" onkeypress="return ValDigit(this);" Style='text-align: right' onkeyup="javascript:this.value=Comma(this.value);" runat="server" Class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvAdvanceAmmountRequest" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtAdvanceAmmountRequest" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label>Tour Name</label>
                                                <asp:TextBox ID="txtTourName" runat="server" Class="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvTourName" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtTourName" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                        <div class="col-md-9">
                                            <div class="form-group">
                                                <label>Reason For Advance</label><br />
                                                <asp:TextBox ID="txtReasonforAdvanced" runat="server" Class="form-control" TextMode="MultiLine"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvReasonforAdvanced" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtReasonforAdvanced" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="row">
                                        <div class="col-md-12">
                                            <%--<button type="submit" class="btn btn-primary pull-right" onclick="window.location.href='expence_management.html'">Submit</button>--%>
                                            <asp:Button ID="btnSubmit" Text="Submit" runat="server" ValidationGroup="vgSubmit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />
                                        </div>
                                    </div>
                                </div>
                                <!-- Advance request application form end -->
                            </div>
                        </section>
                    </div>
                </div>
                <!-- Customer list end -->
                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Advance Request List
                           
                            </header>
                            <div class="panel-body">
                                <div class="adv-table">

                                    <asp:GridView Width="100%" CssClass="table table-striped table-bordered" runat="server" ID="gvAdvanceRequest" AutoGenerateColumns="false" UseAccessibleHeader="true">

                                        <Columns>

                                            <asp:TemplateField HeaderText="ID" Visible="false" AccessibleHeaderText="ID">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblAdvReqId" Text='<%#DataBinder.Eval(Container.DataItem,"Adv_Req_Id") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Name" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Name">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblName" Text='<%#DataBinder.Eval(Container.DataItem,"Name") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Date">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblDate" Text='<%#DataBinder.Eval(Container.DataItem,"Date") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-right" AccessibleHeaderText="AdvanceAmmountRequest">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblAdvanceAmmountRequest" Text='<%#DataBinder.Eval(Container.DataItem,"AdvAmmountRequest") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Status" HeaderStyle-CssClass="text-center" AccessibleHeaderText="Status">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblStatus" Text='<%#DataBinder.Eval(Container.DataItem,"Expense_Status") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="ReasonforAdvanced" HeaderStyle-CssClass="text-center" AccessibleHeaderText="ReasonforAdvanced">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblReasonforAdvanced" Text='<%#DataBinder.Eval(Container.DataItem,"ReasonforAdvanced") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="TourName" HeaderStyle-CssClass="text-center" AccessibleHeaderText="TourName">

                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblTourName" Text='<%#DataBinder.Eval(Container.DataItem,"TourName") %>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>



                                        </Columns>


                                    </asp:GridView>

                                </div>
                            </div>
                        </section>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
                <asp:PostBackTrigger  ControlID="imgHelp"/>
            </Triggers>
    </asp:UpdatePanel>

    <!--body wrapper end-->


    <script type="text/javascript">

        function Comma(Num) { //function to add commas to textboxes
            Num += '';
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            Num = Num.replace(',', ''); Num = Num.replace(',', ''); Num = Num.replace(',', '');
            x = Num.split('.');
            x1 = x[0];
            x2 = x.length > 1 ? '.' + x[1] : '';
            var rgx = /(\d+)(\d{3})/;
            while (rgx.test(x1))
                x1 = x1.replace(rgx, '$1' + ',' + '$2');
            return x1 + x2;
        }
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



    </script>

</asp:Content>

