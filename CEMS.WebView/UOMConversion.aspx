<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="UOMConversion.aspx.cs" Inherits="CEMS.WebView.UOMConversion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content" style="overflow-x:scroll">

        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <asp:HiddenField runat="server" ID="hfUserID" />
        <asp:HiddenField runat="server" ID="hfchkEdit" />
        <asp:HiddenField runat="server" ID="hfRoleID" />
        <asp:HiddenField runat="server" ID="hfUOMId" />
        <asp:HiddenField runat="server" ID="hfLabourTypeID" />
        <asp:HiddenField runat="server" ID="hfPassword" />
        <asp:HiddenField runat="server" ID="HiddenField2" />


        <div class="row" style="margin: 0; padding: 0;">
            <div class="box box-primary">
                <div class="box-header">


                    <div class="col-lg-12">
                        <div class="col-sm-4">
                            <div class="form-group">
                                <asp:Label ID="lblUOMConversion" runat="server" Text="UOM Conversion" Font-Bold="true" Font-Names="Calibri" Font-Size="XX-Large"></asp:Label>
                            </div>
                        </div>

                    </div>

                    <div class="col-sm-12">
                        <div class="box box-primary">

                            <div class="box-footer col-sm-2">

                                <input type="button" value="Add New" id="btnAdd" class="btn btn-primary addNew" />
                            </div>

                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" CssClass="btn btn-primary nextBtn " ID="btnSubmit" Text="Submit" OnClientClick="return CheckSelection(this.id)" OnClick="btnSubmit_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" CssClass="btn btn-primary nextBtn " ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                <asp:Button runat="server" CssClass="btn btn-primary nextBtn " CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            </div>
                            <div class="box-footer col-sm-2">
                                &nbsp;
                                    
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                            <div class="form-group">
                                &nbsp;
                                       
                            </div>
                        </div>
                    </div>

                    <div class="container_order" id="divUOMConversion">

                        <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
                            <ContentTemplate>
                                <div class="col-lg-12">


                                    <div class="box-body">


                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>B UOM</label>

                                                <asp:DropDownList ID="ddlBuom" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>B UOM Qty</label>

                                                <asp:TextBox ID="txtBUOMQty" PlaceHolder="B UOM Qty" CssClass="form-control" runat="server" />
                                            </div>
                                        </div>



                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>A UOM</label>

                                                <asp:DropDownList ID="ddlAUOM" runat="server" CssClass="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>A UOM Qty</label>

                                                <asp:TextBox ID="txtAUOMQty" PlaceHolder="A UOM Qty" CssClass="form-control" runat="server" />
                                            </div>
                                        </div>


                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                </div>

            </div>


            <div class="col-lg-12">
                <div class="box-body table-responsive no-padding" align="center">
                    <div class="chbSelAll">
                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                    </div>

                    <asp:GridView CssClass="table table-striped table-bordered" runat="server" ID="gvUOMConversion" AutoGenerateColumns="false" UseAccessibleHeader="true">

                        <Columns>
                            <asp:TemplateField HeaderText="Select" AccessibleHeaderText="Select">
                                <ItemTemplate>
                                    <div class="GridCheckBox">
                                        <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID" AccessibleHeaderText="ID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                <ItemTemplate>
                                    <asp:Label ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Base UOM qty" AccessibleHeaderText="Base UOM qty">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBaseUOMqty" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOMqty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Base UOM" AccessibleHeaderText="Base UOM">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblBaseUOM" Text='<%#DataBinder.Eval(Container.DataItem,"BaseUOM") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Alt UOM qty" AccessibleHeaderText="Alt UOM qty">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAltUOMqty" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOMqty") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Alt UOM" AccessibleHeaderText="Alt UOM">

                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblAltUOM" Text='<%#DataBinder.Eval(Container.DataItem,"AltUOM") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                                  <asp:TemplateField HeaderText="Status" AccessibleHeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblIsActive" Text='<%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>' runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Edit" AccessibleHeaderText="Edit">

                                <ItemTemplate>

                                    <asp:ImageButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" ImageUrl="~/Images/icon-edit.png" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </section>
   


    <script type="text/javascript">
        $(function () {
           
            $(".no-print").hide();
            // $(".stepwizard").hide(); ///use for hide the stepwizard
            $("#ctl00_ContentPlaceHolder1_gvUOMConversion").dataTable();
            //$("#example1").dataTable();
            $('#gvUOM').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });

        $("#divUOMConversion").hide();
        $(function () {
           
               if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                $("#divUOMConversion").show();

                $("#btnAdd").val("Cancel");
            }

            else {
                $("#divUOMConversion").hide();

            }
        });
        $(".addNew").click(function () {

            $(".container_order").stop().slideToggle();
            if ($(this).val() == "Add New") {
                $(this).val("Cancel");
                $("#divUOMConversion").show();
            }
            else {
                $(this).val("Add New");
                $("#divUOMConversion").hide();
            }

        });

     
     
    </script>
</asp:Content>
