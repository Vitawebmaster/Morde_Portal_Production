<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="testBasicPrice.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.testBasicPrice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:UpdatePanel ID="updateFood" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <div class="wrapper" style="overflow-x: scroll">
                <section class="content">


                    <div class="row">
                        <div class="col-md-12">
                            <div class="panel">
                                <header class="panel-heading">
                                    Basic Price
                            <span class="title-tools pull-right">
                                <asp:FileUpload ID="FileUpload" runat="server" align="center" />
                            </span>
                                    <span class="title-tools pull-right">
                                        <asp:Label ID="lblMsg" Text="" runat="server" Font-Bold="true" />
                                        <asp:Button ID="btnActivate" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                                        <asp:Button ID="btnDeActivate" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />
                                        <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                                        <%-- <asp:Button Text="Change Price" ID="btnChangePrice" CssClass="btn btn-new" OnClick="btnChangePrice_Click" runat="server" />--%>
                                        <asp:Button ID="btnExport" Text="Export To Excel" runat="server" CssClass="btn btn-primary" OnClick="btnExport_Click" />
                                        <asp:Button ID="btnUpload" runat="server" Text="Upload Basic Price" CssClass="btn btn-primary" OnClick="btnUpload_Click" />


                                    </span>
                                </header>
                            </div>
                        </div>
                    </div>
                </section>

                <div class="row">
                    <div class="col-md-12">
                        <section class="panel">
                            <header class="panel-heading">
                                Basic Price List
                         <span class="tools pull-right">

                             <%--  <asp:Button ID="Button2" Visible="false" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                             <asp:Button ID="Button3" Visible="false" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />--%>
                         </span>
                            </header>
                            <div class="panel-body">
                                <div>
                                    <%--class="adv-table"--%>
                                    <div class="display table table-striped">


                                        <asp:GridView ID="gvBasicPrice" DataKeyNames="ID" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvProduct_RowCommand" CssClass="table table-bordered table-striped" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">


                                            <Columns>

                                                <asp:TemplateField ItemStyle-Width="40px" AccessibleHeaderText="">

                                                    <HeaderTemplate>
                                                        <asp:CheckBox onclick="selectall(this);" ID="chkboxSelectAll" runat="server" />
                                                    </HeaderTemplate>

                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chboxGrid" />

                                                    </ItemTemplate>

                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Material" AccessibleHeaderText="Material">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblIDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PriceGroup" AccessibleHeaderText="PriceGroup">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPriceGroup" Text='<%#DataBinder.Eval(Container.DataItem,"PriceGroup") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRegion_StateID" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="City" AccessibleHeaderText="City">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCity" Text='<%#DataBinder.Eval(Container.DataItem,"City") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="BasicPrice" AccessibleHeaderText="BasicPrice">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBasicPrice" Text='<%#String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"BasicPrice")) %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                                <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' runat="server"></asp:Label>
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
                                                        <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="ItemNo" AccessibleHeaderText="ItemNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo").ToString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="ItemID" Visible="false" AccessibleHeaderText="ItemID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemID" Visible="false" Text='<%#DataBinder.Eval(Container.DataItem,"itemID").ToString() %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Previous Basic Price" AccessibleHeaderText="PreviousBasicPrice">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousBasicPrice" Text='<%# String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"PreviousBasicPrice")) %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="P_Start Date" AccessibleHeaderText="PreviousStartDate">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousStartDate" Text='<%#DataBinder.Eval(Container.DataItem,"PreviousStartDate","{0:dd MMM yyyy}") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="P_End Date" AccessibleHeaderText="PreviousEndDate">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPreviousEndDate" Text='<%#DataBinder.Eval(Container.DataItem,"PreviousEndDate","{0:dd MMM yyyy}") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>




                                                <asp:TemplateField HeaderText="Edit" Visible="false" AccessibleHeaderText="Edit">

                                                    <ItemTemplate>
                                                        <asp:HyperLink NavigateUrl="#" runat="server" ID="lnkEdit" Text="Edit" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>



                                            </Columns>
                                        </asp:GridView>

                                        <%--</div>--%>
                                    </div>
                                </div>
                            </div>
                        </section>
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
                $("#ctl00_ContentPlaceHolder1_gvBasicPrice").dataTable();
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

                $(".no-print").hide();
                $("#ctl00_ContentPlaceHolder1_gvBasicPrice").dataTable();


                //*      // Some time later.... 
                $('#ctl00_ContentPlaceHolder1_gvBasicPrice').dataTable({
                    //"bFilter": false,

                    "bPaginate": false,
                    "bDestroy": true
                });


            });


        });



        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvBasicPrice').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }






    </script>
</asp:Content>
