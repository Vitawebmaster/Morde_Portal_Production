<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="SurveySubmit.aspx.cs" Inherits="CEMS.WebView.SubmitSurvey" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" />
    <asp:UpdatePanel runat="server" ID="upSurveySubmit">
        <ContentTemplate>
            <section class="panel">

                <header class="panel-heading" style="font-size: 20px">
                    Select AssignTo
                </header>
                <div class="panel-body">
                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label><strong>Assign To</strong></label>
                                <div class="form-group">
                                    <asp:DropDownList runat="server" ID="ddlAssignTo" AutoPostBack="true" OnSelectedIndexChanged="ddlAssignTo_SelectedIndexChanged" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label><strong>State</strong></label>
                                <div class="form-group">
                                    <asp:DropDownList runat="server" ID="ddlState" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label><strong>City</strong></label>
                                <div class="form-group">
                                    <asp:DropDownList runat="server" ID="ddlcity" CssClass="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:Button Text="Get Assginment Details" class="btn btn-primary" ID="btnGetAssginment" OnClick="btnGetAssginment_Click" runat="server" />



                    <asp:GridView ID="gvAssinmentDetails" UseAccessibleHeader="true" CssClass="table table-bordered table-striped gvv" AutoGenerateColumns="false" runat="server">
                        <Columns>
                           <%-- <asp:BoundField HeaderText="AssignToId" Visible="false" DataField="AssignedtoId" ReadOnly="true" />--%>
                            <asp:TemplateField HeaderText="AssignToId">
                                <ItemTemplate>
                                    <asp:Label ID="lblUserId" Text='<%#DataBinder.Eval(Container.DataItem,"Id") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--      <asp:BoundField HeaderText="StateCode" Visible="false" DataField="State" ReadOnly="true" />
                    <asp:BoundField HeaderText="CityCode" Visible="false" DataField="City" ReadOnly="true" />--%>
                            <asp:BoundField HeaderText="AssignTo" DataField="Name" AccessibleHeaderText="AssignTo" ReadOnly="true" />
                            <asp:BoundField HeaderText="Email" DataField="Email" AccessibleHeaderText="Email" ReadOnly="true" />
                            <asp:BoundField HeaderText="Type" DataField="Type" AccessibleHeaderText="Type" ReadOnly="true" />
                             <asp:TemplateField HeaderText="Submit">
                                <ItemTemplate>
                                    <asp:LinkButton Text="Submit" ID="lnkbtnSubmit" OnClick="lnkbtnSubmit_Click" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:BoundField HeaderText="State" DataField="State" ReadOnly="true" />
                    <asp:BoundField HeaderText="City" DataField="City" ReadOnly="true" />--%>
                        </Columns>
                    </asp:GridView>

                    <%--  <asp:GridView ID="GridView1" CssClass="table table-bordered table-striped" AutoGenerateColumns="true" runat="server">
                <Columns>
                

                </Columns>
            </asp:GridView>--%>
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">


        function pageLoad() {

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvAssinmentDetails").dataTable();
            });

            //On UpdatePanel Refresh
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $("#ctl00_ContentPlaceHolder1_gvAssinmentDetails").dataTable();
                    }
                });
            };

        };
        $(document).ready(function () {



            $(function () {

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvAssinmentDetails").dataTable();


                //*      // Some time later....
                $('#ctl00_ContentPlaceHolder1_gvAssinmentDetails').dataTable({
                    //"bFilter": false,

                    "bPaginate": true,
                    "bDestroy": true
                });


            });


        });






    </script>
</asp:Content>
