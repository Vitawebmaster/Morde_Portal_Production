<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="TestMRPList.aspx.cs" Inherits="CEMS.WebView.TestMRPList" EnableEventValidation="false" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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

        .hideGridColumn {
            display: none;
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
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div align="center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content">
        <div class="wrapper" style="overflow-x: scroll">


            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            MRP 
                        <span class="title-tools pull-right">
                            <asp:FileUpload ID="FileUpload" runat="server" align="center" />

                        </span>
                            <asp:Label ID="lblMsg" runat="server" Text="" Font-Bold="true"></asp:Label>
                            <span class="tools pull-right">
                                <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                                <asp:Button ID="btnExport" Text="Export To Excel" runat="server" CssClass="btn btn-primary" OnClick="btnExport_Click" />
                                <asp:Button ID="btnUpload" runat="server" Text="Upload MRP" CssClass="btn btn-primary" OnClick="btnUpload_Click" />
                            </span>

                        </header>
                    </div>
                </div>
            </div>


            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            MRP List
                         <span class="tools pull-right">

                             <%-- <asp:Button runat="server" Text="import file" ID="btnImport" OnClick="btnImport_Click1" />--%>




                             <%-- <asp:Button ID="Button2" Visible="false" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                             <asp:Button ID="Button3" Visible="false" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />--%>
                         </span>

                        </header>
                        <div class="panel-body">
                            <div>
                                <%--class="adv-table"--%>
                                <div class="display table table-striped" align="center">
                                    <%--  <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>--%>

                                    <asp:GridView ID="gvMRP" DataKeyNames="ID" CssClass="table table-bordered table-striped gvv" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server">

                                        <Columns>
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
                                            <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%--<FooterTemplate>
                                        <asp:Label runat="server" ID="lblID" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="State" AccessibleHeaderText="State">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblState" Text='<%#DataBinder.Eval(Container.DataItem,"State") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%--<FooterTemplate>
                                        <asp:Label ID="lblState" runat="server"></asp:Label>
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>



                                            <asp:TemplateField HeaderText="Material" AccessibleHeaderText="Material">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%-- <FooterTemplate>
                                        <asp:Label runat="server" ID="lblItemNo" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">
                                                <ItemTemplate>
                                                    <%--<asp:DropDownList ID="ddlBaseUOM" runat="server"></asp:DropDownList>--%>
                                                    <asp:Label ID="lblBUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOMName") %>' runat="server"></asp:Label>

                                                </ItemTemplate>
                                                <%-- <FooterTemplate>
                                        <asp:Label runat="server" ID="ddlBaseUOM" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="MRP" AccessibleHeaderText="MRP">
                                                <ItemTemplate>
                                                    <%--     <asp:TextBox ID="txtMRP" runat="server" />--%>
                                                    <asp:Label ID="lblMRP" Text='<%#String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"MRP")) %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%-- <FooterTemplate>
                                        <asp:TextBox runat="server" ID="txtMRP" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Currency" AccessibleHeaderText="Curruncy">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblCurrency" Text='<%#DataBinder.Eval(Container.DataItem,"Currency") %>' Font-Bold="true" />
                                                    <%--<asp:Label ID="lblCurruncy" Text='<%#DataBinder.Eval(Container.DataItem,"Currency") %>' runat="server"></asp:Label>--%>
                                                </ItemTemplate>
                                                <%-- <FooterTemplate>
                                        <asp:Label runat="server" ID="lblCurrency" Text="INR" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"StartDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%--  <FooterTemplate>
                                        <asp:TextBox runat="server" ID="lblStartDate" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"ENDDate").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <%-- <FooterTemplate>
                                        <asp:Label runat="server" ID="lblENDDate" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="IsActive" AccessibleHeaderText="IsActive">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Previous MRP" AccessibleHeaderText="PreviousMRP">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPreviousMRP" Text='<%#String.Format("{0:f2}",DataBinder.Eval(Container.DataItem,"PreviousMRP")).ToString() %>' runat="server"></asp:Label>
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




                                            <%-- <FooterTemplate>
                                        <asp:Button runat="server" ID="btnFooterSubmit" Text="Submit" Font-Bold="true" />
                                    </FooterTemplate>--%>
                                        </Columns>


                                    </asp:GridView>

                                    <%--</div>--%>
                                </div>

                                <%--Temp Gridview--%>
                                <asp:GridView ID="GridView1" runat="server" EmptyDataText="No record found!"
                                    Height="25px">
                                    <RowStyle Width="175px" />
                                    <EmptyDataRowStyle BackColor="Silver" BorderColor="#999999" BorderStyle="Solid"
                                        BorderWidth="1px" ForeColor="#003300" />
                                    <HeaderStyle BackColor="#6699FF" BorderColor="#333333" BorderStyle="Solid"
                                        BorderWidth="1px" VerticalAlign="Top" Width="200px" Wrap="True" />

                                </asp:GridView>
                            </div>
                        </div>
                        <asp:GridView ID="gvForSoUpload" runat="server" Visible="false" CssClass="table table-striped table-bordered">
                        </asp:GridView>
                    </section>
                </div>
            </div>

        </div>
    </section>
    <script type="text/javascript">


        function pageLoad() {

            $(function () {
                $("#ctl00_ContentPlaceHolder1_gvMRP").dataTable();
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
                $("#ctl00_ContentPlaceHolder1_gvMRP").dataTable();


                //*      // Some time later....
                $('#ctl00_ContentPlaceHolder1_gvMRP').dataTable({
                    //"bFilter": false,

                    "bPaginate": false,
                    "bDestroy": true
                });


            });


        });



        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvMRP').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>
</asp:Content>
