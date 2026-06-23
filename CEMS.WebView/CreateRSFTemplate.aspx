<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="CreateRSFTemplate.aspx.cs" Inherits="CEMS.WebView.CreateRSFTemplate" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        ww .modalPopup {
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
    <div style="align-content: center">
        <header class="panel-heading">
            <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
            <uc1:uscMsgBox ID="uscMsgBox2" runat="server" class="panel-heading" />
        </header>
    </div>
    <section class="content" style="overflow-x: scroll">
        <div class="wrapper">
            <div class="row">
                <div class="col-md-12">
                    <div class="panel">
                        <header class="panel-heading">
                            <%--Header Data--%>
                            <span class="tools pull-right">
                                <div class="profile-pic pull-left">
                                    <asp:ImageButton runat="server" ID="imgHelp" Height="30px" Width="30px" ToolTip="Help" ImageUrl="~/Images/symbol_help.png" OnClick="imgHelp_Click" />
                                </div>
                                <a class="fa fa-chevron-down" href="javascript:;"></a>
                            </span>
                        </header>
                        <div class="panel-body">
                            <div role="form" class="forms-title">
                                <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="UpdatePanel4">
                                    <ContentTemplate>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <asp:TextBox runat="server" ID="txtId" Text="0" Visible="false" />
                                                    <asp:Label ID="lblTemplateName" runat="server" Text="RSF Template Name"></asp:Label>
                                                    <asp:TextBox ID="txtTemplateName" runat="server" CssClass="form-control error" Style="font-size: 15pt"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Month</label>
                                                    <asp:DropDownList ID="ddlFromMonth" OnSelectedIndexChanged="ddlFromMonth_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>From Year</label>
                                                    <asp:DropDownList ID="ddlFromYear" OnSelectedIndexChanged="ddlFromYear_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Month</label>
                                                    <asp:DropDownList ID="ddlToMonth" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <label>To Year</label>
                                                    <asp:DropDownList ID="ddlToYear" runat="server" CssClass="form-control" Enabled="false"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="form-group">
                                                    <%--<label>Status</label>--%>
                                                    <asp:Label ID="lblStatus" runat="server" Visible="false" Text="Status"></asp:Label>
                                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <br />
                                        </div>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <header class="panel-heading" style="font-size: 20px">Week Wise Split </header>
            <div>
                <asp:UpdatePanel runat="server" UpdateMode="Conditional"  ID="UpdatePanel2">
                    <ContentTemplate>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>Month</label>
                                        <asp:TextBox ID="txtMonth" Enabled="false" runat="server" CssClass="form-control"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-2">
                                    <div class="form-group">

                                        <label>Select Week</label>
                                        <asp:DropDownList ID="ddlWeek1" runat="server" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>From Date</label>
                                        <asp:TextBox ID="txtFromDate1" runat="server" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-2">
                                    <div class="form-group">
                                        <label>To Date</label>
                                        <asp:TextBox ID="txtToDate1" runat="server" class="form-control" data-inputmask="'alias': 'dd/mm/yyyy'"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-2">
                                    <div class="form-group">
                                        <br />
                                        <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" class="btn btn-primary" />
                                    </div>
                                </div>

                                <div class="panel-body">
                                    <asp:GridView ID="gvTp" DataKeyNames="Index" CssClass="table table-bordered table-striped table-condensed" runat="server" AutoGenerateColumns="false">
                                        <Columns>

                                            <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldetailid" Text='<%#DataBinder.Eval(Container.DataItem,"iddetail") %>' runat="server"></asp:Label>
                                                    <asp:Label ID="lblid" Text='<%#DataBinder.Eval(Container.DataItem,"Index") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="WeekNumber" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWeekNumber" Text='<%#DataBinder.Eval(Container.DataItem,"WeekNo") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="WeekNumberID" Visible="false" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblWeeknoid" Text='<%#DataBinder.Eval(Container.DataItem,"weeknoid") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="FromDate" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFromDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"fromDate").ToString()).ToString("dd/MMM/yyyy") %>' runat="server"></asp:Label>
                                                    <%--<asp:Label ID="lblFromDate" Text='<%#DataBinder.Eval(Container.DataItem,"fromDate") %>' runat="server"></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ToDate" HeaderStyle-CssClass="center">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblToDate" Text='<%#Convert.ToDateTime(DataBinder.Eval(Container.DataItem,"toDate").ToString()).ToString("dd/MMM/yyyy") %>' runat="server"></asp:Label>
                                                    <%--<asp:Label ID="lblToDate" Text='<%#DataBinder.Eval(Container.DataItem,"toDate") %>' runat="server"></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="center" AccessibleHeaderText="Edit">
                                                <ItemTemplate>
                                                    <asp:LinkButton OnClick="lnkEdit_Click" runat="server" CausesValidation="false" ID="lnkEdit" Text="Edit " />
                                                    <%--<asp:LinkButton OnClick="lnkRemove_Click" runat="server" CausesValidation="false" ID="lnkRemove" Text="Remove" />--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>


                            <span class="pull-right">
                                <%--<button type="submit" class="btn btn-primary " onclick="window.location.href='RFS_Template_List.html'">Submit</button>--%>
                                <asp:Button ID="btnSubmit" Text="Submit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" />
                                <%--<button type="submit" class="btn btn-primary " onclick="window.location.href='RFS_Template_List.html'">Cancel</button>--%>
                            </span>

                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            </div>
    </section>
   <%-- </div>
        </div>
    </div>--%>
    <script type="text/javascript">
        //$(document).ready(function () {
        //    $("[id$=txtFromDate1]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtToDate1]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtFromDate2]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtToDate2]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtFromDate3]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtToDate3]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtFromDate4]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtToDate4]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtFromDate5]").datepick({ dateFormat: 'dd M yyyy' });
        //    $("[id$=txtToDate5]").datepick({ dateFormat: 'dd M yyyy' });

        //});

        $(document).ready(function () {


            $(".addNew").click(function () {

                $(".container_order").stop().slideToggle();
                if ($(this).val() == "More Details") {
                    $(this).val("Hide");
                    $("#collapsethree").show();
                }
                else {
                    $(this).val("More Details");
                    $("#collapsethree").hide();
                }

            });

            $("[id*=btnModalPopup]").live("click", function () {
                $("#modal_dialog").dialog({
                    title: "jQuery Modal Dialog Popup",
                    buttons: {
                        Close: function () {
                            $(this).dialog('close');
                        }
                    },
                    modal: true
                });
                return false;
            });

            pageLoad();
        });
        function pageLoad() {
            $("[id$=txtFromDate1]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate1]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtFromDate2]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate2]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtFromDate3]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate3]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtFromDate4]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate4]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtFromDate5]").datepick({ dateFormat: 'dd M yyyy' });
            $("[id$=txtToDate5]").datepick({ dateFormat: 'dd M yyyy' });
            $("#ctl00_ContentPlaceHolder1_txtPODelvDate").datepick({ dateFormat: 'dd M yyyy' });
        }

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
        function DisplayItemPriceInfo(index) {
            //alert(index);
            // call ajax method
            var input = {
                "id": index
            };

            $.ajax({
                type: "POST",
                url: "POForMFPL.aspx/DisplayItemPriceInformation",
                data: JSON.stringify(input),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    // Do something interesting here.
                    //alert(data.d);
                    console.log(data.d);
                    $("#compose-modal").html(data.d);
                }
            });
        }
        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>
</asp:Content>
