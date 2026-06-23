<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" EnableEventValidation="false"  CodeBehind="TestFreightMasterList.aspx.cs" Inherits="CEMS.WebView.TestFreightMasterList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">



    <div class="wrapper" style="overflow-x: scroll">
        <section class="content">
            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <div class="row">
                <div class="col-md-12">
                    <div class="panel"> 
                        <header class="panel-heading">
                            Freight Master
                             <span class="title-tools pull-right">
                              <asp:FileUpload ID="FileUpload" runat="server"  align="center" />                           
                        </span>
                             <asp:Label ID="lblMsg" Text="" runat="server" Font-Bold="true"/>
                        <span class="title-tools pull-right">
                            <asp:Button ID="Button1" Text="Add New" OnClick="btnAddNew_Click" runat="server" CssClass="btn btn-new" />
                            <asp:Button ID="btnExport" Text="Export To Excel" runat="server" CssClass="btn btn-primary" OnClick="btnExport_Click" />                            
                             <asp:Button ID="btnUpload" runat="server" Text="Upload Freight List" CssClass="btn btn-primary" OnClick="btnUpload_Click"  />
                            <%--<asp:Button ID="Button2" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                        <asp:Button ID="Button3" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary"/>--%>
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
                        Freight Master List
                         <span class="tools pull-right">
                             
                            
                              
                             <asp:Button ID="Button2" Visible="false" Text="Activate" OnClick="btnActivate_Click" runat="server" CssClass="btn btn-primary" />
                             <asp:Button ID="Button3" Visible="false" Text="Deactivate" OnClick="btnDeActivate_Click" runat="server" CssClass="btn btn-primary" />
                         </span>
                    </header>
                    <div class="panel-body">
                        <div class="adv-table">
                            <div class="display table table-striped" align="center">
                              <%--  <div class="chbSelAll">
                                    <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                </div>--%>

                                <asp:GridView ID="gvFreight" DataKeyNames="ID" OnRowDataBound="gv_RowDataBound" OnRowCommand="gvProduct_RowCommand" OnPageIndexChanging="gvFreight_PageIndexChanging" CssClass="table table-bordered table-striped" UseAccessibleHeader="true" AutoGenerateColumns="false" runat="server" AllowPaging="True" AllowSorting="True">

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


                                 <%--       <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                            <ItemTemplate>
                                                <div class="GridCheckBox">
                                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:ChildClick(this);" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" Visible="false" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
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

                                        <asp:TemplateField HeaderText="Freight" AccessibleHeaderText="Freight">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFreight" Text='<%#DataBinder.Eval(Container.DataItem,"Freight") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Start Date" AccessibleHeaderText="Start Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStartDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"start_date").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="End Date" AccessibleHeaderText="End Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblENDDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"end_date").ToString()).ToString("dd MMM yyyy") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="IsActive" AccessibleHeaderText="IsActive">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <%--<asp:TemplateField HeaderText="ItemNo"  AccessibleHeaderText="ItemNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemNo"  Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo").ToString() %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>

                                          <asp:TemplateField HeaderText="Previous Freight"  AccessibleHeaderText="PreviousFreight">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPreviousFreight"  Text='<%#DataBinder.Eval(Container.DataItem,"PreviousFreight").ToString() %>' runat="server"></asp:Label>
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
                                                <asp:HyperLink NavigateUrl="#" Visible="false" runat="server" ID="lnkEdit" Text="Edit" />
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="View" Visible="false" AccessibleHeaderText="View">

                                            <ItemTemplate>
                                                <asp:LinkButton CommandName="View" Visible="false" CommandArgument='<%# Eval("ID") %>' runat="server" CausesValidation="false" ID="lnkView" Text="View" />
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
                BorderWidth="1px" VerticalAlign="Top" Width="200px"  Wrap="True" />
              
        </asp:GridView>
    </div>





    <script type="text/javascript">

        $(function () {
            $(".no-print").hide();
            $("ctl00_ContentPlaceHolder1_gvFreight").dataTable();
            $('#gvFreight').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });
      

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvFreight').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }

       
    </script>
</asp:Content>

