<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="testbasicSalesPrice.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.test1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">
                <%--<asp:HiddenField runat="server" ID="hfchkEdit" />
         <asp:HiddenField ID="hfBasicSalesId" runat="server" />--%>
                <%-- <section>--%>
                <section class="Content">


                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    <span class="title-tools pull-right">
                                        <asp:FileUpload ID="FileUpload" runat="server" align="center" />

                                    </span>


                                    <span class="tools pull-right">
                                        <asp:Label ID="lblMsg" Text="" runat="server" Font-Bold="true" />
                                        <asp:Label ID="Label1" Text="" runat="server" Font-Bold="true" />

                                        <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />

                                        <asp:Button ID="btnExport" Text="Export To Excel" runat="server" CssClass="btn btn-primary" OnClick="btnExport_Click" />
                                        <asp:Button ID="btnUpload" runat="server" Text="Upload Basic Price" CssClass="btn btn-primary" OnClick="btnUpload_Click" />

                                    </span>
                                    <br />
                                </header>
                            </div>
                        </div>
                    </div>
                </section>

                <%--<div class="row">--%>

                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Basic Price List
                         <span class="tools pull-right">
                             <asp:Button ID="Button2" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                             <asp:Button ID="Button3" Text="Deactivate" OnClick="btnDeactivate_Click" runat="server" CssClass="btn btn-primary" />
                         </span>
                            </header>
                            <div class="panel-body">
                                <div>
                                    <%--class="adv-table"--%>
                                    <div class="display table table-striped">


                                        <asp:GridView runat="server" ID="gvBasicSalesPrice" DataKeyNames="ID" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvBasicSalesPrice_RowCommand" UseAccessibleHeader="true" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">

                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="40px">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chboxGrid" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Material" AccessibleHeaderText="Material">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemID" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Price Group" AccessibleHeaderText="PriceGroup">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStateID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"Region_StateID") %>' runat="server"></asp:Label>
                                                        <asp:Label ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Basic Sales Price" AccessibleHeaderText="Basic Sales Price">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBasicSalesPrice" Text='<%#String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"BasicSalesPrice")) %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOM") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Currency" AccessibleHeaderText="Currency">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCurrency" Text='<%#DataBinder.Eval(Container.DataItem,"Currency") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"StartDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ENDDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">

                                                    <ItemTemplate>

                                                        <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ItemNo" Visible="false" AccessibleHeaderText="ItemNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemNo" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo").ToString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Previous Basic Sale Price" AccessibleHeaderText="PreviousBasicSalesPrice">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousBasicSalePrice" Text='<%#String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"PreviousBasicSalesPrice")) %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="P_Start Date" AccessibleHeaderText="PreviousStartDate">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousStartDate" Text='<%#DataBinder.Eval(Container.DataItem,"PreviousStartDate","{0:dd MMMM yyyy}") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="P_End Date" AccessibleHeaderText="PreviousEndDate">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"PreviousEndDate","{0:dd MMMM yyyy}")%>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Edit" Visible="false" AccessibleHeaderText="Edit">

                                                    <ItemTemplate>
                                                        <asp:HyperLink NavigateUrl="#" runat="server" ID="lnkEdit" Text="Edit" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                    </div>
                                </div>
                            </div>
                        </section>
                        <%--</div>--%>
                    </div>
                </div>


                <asp:GridView ID="GridView1" Visible="false" runat="server" EmptyDataText="No record found!"
                    Height="25px">
                    <RowStyle Width="175px" />
                    <EmptyDataRowStyle BackColor="Silver" BorderColor="#999999" BorderStyle="Solid"
                        BorderWidth="1px" ForeColor="#003300" />
                    <HeaderStyle BackColor="#6699FF" BorderColor="#333333" BorderStyle="Solid"
                        BorderWidth="1px" VerticalAlign="Top" Width="200px" Wrap="True" />

                </asp:GridView>

            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
          
        </Triggers>
    </asp:UpdatePanel>



    <script type="text/javascript">


        function pageLoad() {

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvBasicSalesPrice").dataTable();
            });

            //On UpdatePanel Refresh
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            if (prm != null) {
                prm.add_endRequest(function (sender, e) {
                    if (sender._postBackSettings.panelsToUpdate != null) {
                        $('.gvv').dataTable();
                    }
                });
            };

        };
        $(document).ready(function () {

            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtEndDate").datepick({ dateFormat: 'dd M yyyy' });

            $(function () {

                //$(".no-print").hide();
                //$("#ctl00_ContentPlaceHolder1_gvBasicSalesPrice").dataTable();


                //*      // Some time later....
                $('#ctl00_ContentPlaceHolder1_gvBasicSalesPrice').dataTable({
                    //"bFilter": false,

                    "bPaginate": false,
                    "bDestroy": true
                });


            });


        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvBasicSalesPrice').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }



    </script>
</asp:Content>
