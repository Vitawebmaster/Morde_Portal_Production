<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" Inherits="GoodsIssue" Codebehind="GoodsIssue.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server" />



   
        <!-- Left side column. contains the logo and sidebar -->

            <section class="content" style="overflow-x: scroll">
                <div class="row">
                    <!-- left column -->

                    <div class="box-primary">

                        <div class="col-xs-12">


                            <div class="col-xs-12">
                                <h3>Goods Issue</h3>

                                <!-- /.box-header -->
                                <!-- form start -->
                                <%--   <form role="form">--%>
                                <div class="box-body">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <asp:Label ID="lblItemNo1" Text="Enter Sales Order Number: " runat="server"></asp:Label>
                                            <asp:TextBox ID="txtItemNo" CssClass="form-control" runat="server" ToolTip="Sales Order Number" AutoPostBack="true" OnTextChanged="txtItemNo_TextChanged"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">

                                            <asp:Label ID="lbldelNo" Text=" Delivery No: " runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlDeliveryNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDeliveryNo_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <asp:Button runat="server" class="btn btn-primary nextBtn btn-lg pull-right" ID="btnsearch" Text="Search" OnClick="btnsearch_Click" />

                                        </div>
                                    </div>
                                </div>

                                <div class="col-xs-12">

                                    <div class="box box-primary">

                                        <div class="box">
                                            <div class="box-header">
                                                <h3 class="box-title">Item Details</h3>
                                            </div>
                                            <!-- /.box-header -->
                                            <div class="box-body table-responsive">
                                                <div class="chbSelAll">
                                                    <asp:CheckBox runat="server" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" Visible="false" />
                                                </div>
                                                <asp:GridView CssClass="table table-bordered table-striped" runat="server" ID="gvGoodsIssue" AutoGenerateColumns="false" AllowPaging="true" PageSize="10">

                                                    <Columns>
                                                        <%--<asp:TemplateField>
                                                            <ItemTemplate>
                                                                <div class="GridCheckBox">
                                                                    <asp:CheckBox ID="chboxGrid" runat="server" />
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                        <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <HeaderTemplate>
                                                                Delv Item iD
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lbldelvItemID" Text='<%#DataBinder.Eval(Container.DataItem,"DeliveryItemID") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <HeaderTemplate>
                                                                Item ID
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblItemNo" Text='<%#DataBinder.Eval(Container.DataItem,"ItemNo") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Description
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblDescription" Text='<%#DataBinder.Eval(Container.DataItem,"Description") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                Issue Quantity
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblIssueQuantity" Text='<%#DataBinder.Eval(Container.DataItem,"Quantity") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn">
                                                            <HeaderTemplate>
                                                                PartNumber
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblPartNumber" Text='<%#DataBinder.Eval(Container.DataItem,"PartNumber") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField>
                                                            <HeaderTemplate>
                                                                UOM
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" ID="lblUOM" Text='<%#DataBinder.Eval(Container.DataItem,"UOM") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>


                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                            <!-- /.box-body -->

                                        </div>

                                    </div>
                                </div>
                            </div>


                        </div>

                        <%----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------%>
                      <div class="col-xs-12">
                                <div class="col-sm-12">
                                    <div class="form-group">
                            <asp:Button runat="server" ID="btnSubmit" Text="Issue" CssClass="btn btn-success btn-lg pull-right" style="margin-bottom: 20px; margin-right: 35px;" OnClick="btnSubmit_Click" />
                            <%--<asp:Button runat="server" ID="btnAddData" Text="Add" CssClass="Button" OnClick="btnAddData_Click" />--%>
                        </div>
                                </div>
                            </div>


                        </div>
                        <!-- /.row -->
                    </div>
               
            </section>
            <!-- /.content -->
    
        <!-- /.right-side -->
    


                    <script type="text/javascript">

                        //$(".addNew").click(function () {

                        //    $(".table").stop().slideToggle();
                        //    if ($(this).val() == "Cancel") {
                        //        $(this).val("Add New");
                        //    }
                        //    else {
                        //        $(this).val("Cancel");
                        //    }

                        //});

                        var TotalChkBx;
                        var Counter;

                        window.onload = function () {
                            //Get total no. of CheckBoxes in side the GridView.
                            TotalChkBx = parseInt('<%= this.gvGoodsIssue.Rows.Count %>');

                            //Get total no. of checked CheckBoxes in side the GridView.
                            Counter = 0;

                            //alert(TotalChkBx);
                        }

                        function CheckSelection(Button) {
                            if (Button == "ctl00_ContentPlaceHolder1_btnChange") {

                                if (Counter <= 0 || Counter > 1) {
                                    alert("Please select any one record");
                                    return false;
                                }
                                else {
                                    //var result = ConfirmDelete();
                                    return result;
                                }
                            }
                            else if (Button == "ctl00_ContentPlaceHolder1_btnActivate" || Button == "ctl00_ContentPlaceHolder1_btnDeactivate") {
                                if (Counter <= 0) {
                                    alert("Please select any record");
                                    return false;
                                }
                                else {
                                    return result;
                                }
                            }

                        }

                        function ConfirmDelete() {
                            var result = confirm("Are you sure you want to remove this product from the cart?");
                            return result;
                        }

                        function HeaderClick(CheckBox) {
                            //alert(TotalChkBx);
                            if (TotalChkBx > 0) {
                                //Get target base & child control.
                                // alert(CheckBox);
                                //alert("Hello");
                                var TargetBaseControl = document.getElementById('<%= this.gvGoodsIssue.ClientID %>');
                var TargetChildControl = "chboxGrid";

                //Get all the control of the type INPUT in the base control.
                var Inputs = TargetBaseControl.getElementsByTagName("input");

                //Checked/Unchecked all the checkBoxes in side the GridView.
                for (var n = 0; n < Inputs.length; ++n)
                    if (Inputs[n].type == 'checkbox' &&
                Inputs[n].id.indexOf(TargetChildControl, 0) >= 0)
                        Inputs[n].checked = CheckBox.checked;

                //Reset Counter
                Counter = CheckBox.checked ? TotalChkBx : 0;
            }
            else {
                CheckBox.checked = false;
                //alert("No Pending Assignment founds...");
            }
        }

        function ChildClick(CheckBox) {
            //get target control.
            //alert("Hi how ru..?");
            var HeaderCheckBox = document.getElementById('<%=chkboxSelectAll.ClientID%>');


            //Modifiy Counter; 
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

                    </script>
</asp:Content>

