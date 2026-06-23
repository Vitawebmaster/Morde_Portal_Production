<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/CEMS.master" CodeBehind="SEGMENT2.aspx.cs" EnableEventValidation="false" Inherits="CEMS.WebView.SEGMENT2" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
   

    <style type="text/css">
        .auto-style1 {
            height: 39px;
        }
    </style>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="upRM">
        <ContentTemplate>--%>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server" />--%>
    <asp:HiddenField runat="server" ID="hfUserID" />
    <asp:HiddenField runat="server" ID="hfchkEdit" />

    <asp:HiddenField runat="server" ID="hfPassword" />
    <asp:HiddenField runat="server" ID="ID" />
     
     
    <section class="content" style="overflow-x: scroll">

       <%-- <asp:HiddenField ID="hfModeofTransportID" runat="server" />
        <asp:HiddenField runat="server" ID="HiddenField1" />--%>
        <asp:ScriptManager runat="server" ID="script1"></asp:ScriptManager>
        <div align="center">
                <header class="panel-heading">
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                </header>
            </div>
        <!--body wrapper start-->
        <div class="wrapper">

            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                           
                            <span class="title-tools pull-right">
                             <button class="btn btn-new addNew" type="button" runat="server" id="btnAdd"><i class="fa fa-plus"></i>Add New</button>


                            </span>
                            <br />
                        </header>


                        <div class="panel-body collapse" id="collapseExample">
                            <form role="form" class="forms-title">
                                <div class="row">
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Segment</label>

                                              <asp:TextBox ID="txtSegment" PlaceHolder="Segment" CssClass="form-control" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfvSegment" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtSegment" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label>Description</label>

                                             <asp:TextBox ID="txtDiscription" PlaceHolder="Description" CssClass="form-control" runat="server" />
                                             <asp:RequiredFieldValidator ID="rfvDiscription" SetFocusOnError="true" runat="server" ValidationGroup="vgSubmit" ControlToValidate="txtDiscription" Text="*" ForeColor="Red">
                                                </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <asp:Button runat="server" ID="btnSubmit" ValidationGroup="vgSubmit" Text="Submit" CssClass="btn btn-primary pull-right" OnClick="btnSubmit_Click" />

                            </form>
                        </div>


                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <section class="panel">
                        <header class="panel-heading">
                            SEGMENT2 List
                            <span class="tools pull-right">
                                <asp:Button runat="server" CssClass="btn btn-primary" ID="btnActivate" Text="Activate" OnClientClick="return CheckSelection(this.id)" OnClick="btnActivate_Click" />
                                <asp:Button runat="server" CssClass="btn btn-primary" CausesValidation="false" ID="btnDeactivate" Text="Deactivate" OnClientClick="return CheckSelection(this.id)" OnClick="btnDeactivate_Click" />
                            
                            </span>
                        </header>


                        <div class="panel-body">
                            <div class="adv-table">
                                <div class="display table table-striped" align="center">
                                    <div class="chbSelAll">
                                        <asp:CheckBox runat="server" Visible="false" ID="chkboxSelectAll" onclick="javascript:HeaderClick(this);" />
                                    </div>
                                 <asp:GridView Width="100%" CssClass="table table-striped table-bordered" OnRowCommand="gvCpcCust_RowCommand" runat="server" ID="gvCpcCust" AutoGenerateColumns="false" AllowPaging="true" PageSize="10" AllowSorting="true">
                    <PagerStyle CssClass="gvPagerCss" />
                    <Columns>

                        <%--<asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <div class="GridCheckBox">
                                    <asp:CheckBox runat="server" ID="chboxGrid" onclick="javascript:ChildClick(this);" />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                                                <asp:TemplateField ItemStyle-Width="40px">
                                                
                                                <HeaderTemplate>
                                                    <asp:CheckBox  onclick="selectall(this);" ID="chkboxSelectAll"  runat="server" />
                                                </HeaderTemplate> 
                                                                                                
                                                <ItemTemplate>
                                                    <div class="GridCheckBox">
                                                        <asp:CheckBox CssClass="allcustomers" runat="server" ID="chboxGrid" />
                                                    </div>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                        <asp:TemplateField>



                            <HeaderTemplate>
                                ID
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblID" Text='<%#DataBinder.Eval(Container.DataItem,"ID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>

                            <HeaderTemplate>
                                Segment
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblSegment" Text='<%#DataBinder.Eval(Container.DataItem,"Segment") %>'></asp:Label>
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
                                Status
                            </HeaderTemplate>
                            <ItemTemplate>

                                <%#DataBinder.Eval(Container.DataItem,"IsActive").ToString()=="True"?"Active":"Deactive" %>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:TemplateField>
                            <HeaderTemplate>
                                Edit
                            </HeaderTemplate>
                            <ItemTemplate>

                                <asp:LinkButton ID="imbtngvProspectus" CommandName="cmdEdit" CommandArgument="<%#((GridViewRow)Container).RowIndex %>" Text="Edit" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
                                </div>
                            </div>
                        </div>

                    </section>
                </div>
            </div>
        </div>
        <%--</div>--%>
        <%--</div>--%>
    </section>
    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>


   <%-- <script type="text/javascript">



        $(document).ready(function () {
            var navListItems = $('div.setup-panel div a'),
                    allWells = $('.setup-content'),
                    allNextBtn = $('.nextBtn');

            allWells.hide();

            navListItems.click(function (e) {
                e.preventDefault();
                var $target = $($(this).attr('href')),
                        $item = $(this);

                if (!$item.hasClass('disabled')) {
                    navListItems.removeClass('btn-primary').addClass('btn-default');
                    $item.addClass('btn-primary');
                    allWells.hide();
                    $target.show();
                    $target.find('input:eq(0)').focus();
                }
            });


            $("#divCustomerType").hide();
            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "Add New") {
                    $(this).val("Cancel");
                    $("#divCustomerType").show();
                }
                else {
                    $(this).val("Add New");
                    $("#divCustomerType").hide();
                }

            });



            $(function () {
               
                if ($("#ctl00_ContentPlaceHolder1_hfchkEdit").val() == "1") {
                    $("#divCustomerType").show();

                    $("#btnAdd").val("Cancel");
                }

                else {
                    $("#divCustomerType").hide();

                }
            });

            allNextBtn.click(function () {
                var curStep = $(this).closest(".setup-content"),
                    curStepBtn = curStep.attr("id"),
                    nextStepWizard = $('div.setup-panel div a[href="#' + curStepBtn + '"]').parent().next().children("a"),
                    curInputs = curStep.find("input[type='text'],input[type='url']"),
                    isValid = true;

                $(".form-group").removeClass("has-error");
                for (var i = 0; i < curInputs.length; i++) {
                    if (!curInputs[i].validity.valid) {
                        isValid = false;
                        $(curInputs[i]).closest(".form-group").addClass("has-error");
                    }
                }

                if (isValid)
                    nextStepWizard.removeAttr('disabled').trigger('click');
            });

            $('div.setup-panel div a.btn-primary').trigger('click');
        });

        $(function () {
            $(".no-print").hide();

            $("#ctl00_ContentPlaceHolder1_gvCpcCust").dataTable();

            $('#gvCpcCust').dataTable({
                "bPaginate": true,
                "bLengthChange": false,
                "bFilter": false,
                "bSort": true,
                "bInfo": true,
                "bAutoWidth": false
            });
        });


        $(function () {
            $(".no-print").hide();
            //Datemask dd/mm/yyyy
            $("#datemask").inputmask("dd/mm/yyyy", { "placeholder": "dd/mm/yyyy" });
            //Datemask2 mm/dd/yyyy
            $("#datemask2").inputmask("mm/dd/yyyy", { "placeholder": "mm/dd/yyyy" });
            //Money Euro
            $("[data-mask]").inputmask();

            //Date range picker
            $('#reservation').daterangepicker();
            //Date range picker with time picker
            $('#reservationtime').daterangepicker({ timePicker: true, timePickerIncrement: 30, format: 'MM/DD/YYYY h:mm A' });
            //Date range as a button



        });

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


    </script>--%>

    <script type="text/javascript">

        function selectall(chk) {
            $('#ctl00_ContentPlaceHolder1_gvCpcCust').find("input:checkbox").each(function () {
                if (this != chk) {
                    this.checked = chk.checked;
                }
            });
        }


        $("#collapseExample").hide();

        $(document).ready(function () {

            $(".addNew").click(function () {

                $(".panel-body collapse").stop().slideToggle();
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




    </script>
</asp:Content>




