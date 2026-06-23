<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CtrlNotification.ascx.cs" Inherits="CEMS.WebView.UserControls.CtrlNotification" %>

<a href="#" class="btn btn-default dropdown-toggle info-number" data-toggle="dropdown">
    <i class="fa fa-bell-o"></i>
    <span class="badge">
        <asp:Label ID="txtNotificationCount" Visible="false" runat="server" />
    </span>
</a>


<div class="dropdown-menu dropdown-menu-head pull-right">

    <h5 class="title">Notifications</h5>

    <asp:Repeater runat="server" ID="rptNotification">
        <ItemTemplate>
            <ul class="dropdown-list normal-list">
                <li class="new">
                    <a href="#">
                        <div id='<%#"DivNoti"+Container.ItemIndex %>' style="height: 40px; width: 300px" data-type='<%#DataBinder.Eval(Container.DataItem, "Type") %>' onmouseover="openHTML('<%# Container.ItemIndex %>');" onmouseout="closeHTML('<%# Container.ItemIndex %>');" onclick="AlertTest('<%# Container.ItemIndex %>');" class="SubNoti" data-id=' <%# DataBinder.Eval(Container.DataItem, "Type")%>'>

                            <span class="label label-danger"><i class="fa fa-bolt"></i></span>
                            <span class="name"><%# DataBinder.Eval(Container.DataItem, "Count")%>
                                <%# DataBinder.Eval(Container.DataItem, "Message")%>
                            </span>
                            <em class="small"></em>
                        </div>
                    </a>
                </li>
            </ul>

        </ItemTemplate>


    </asp:Repeater>
    <div align="center">
        <asp:LinkButton NavigateUrl="#" runat="server" ID="lnkNavigate">
            <span class="name">
                <h5 class="title">
                    <asp:LinkButton ID="lnkSeeAll" runat="server" Text="See All" align="center" OnClick="lnkNavigate_Click" ForeColor="White" /></h5>
            </span>
            <em class="small"></em>
        </asp:LinkButton>

    </div>
    <div style="height: 400px; overflow: hidden; width: 300px; position: absolute; top: 0; left: -300px; display: none; background-color: white; border: 1px solid  #dedede"
        visible="true" runat="server" id="divscroll">
        <h5 class="title" style="position: fixed;">
            <asp:Label Text="" runat="server" ID="lblText" /></h5>
        <asp:Repeater runat="server" ID="RptNotificationList">
            <ItemTemplate>
                <ul class="dropdown-list normal-list">
                    <li class="new"></li>
                </ul>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</div>

<script type="text/javascript">

    function AlertTest(Id) {
        debugger
        var TopPos = $("[id$=DivNoti" + Id + "]").position().top;
        var TypeNoti = $("[id$=DivNoti" + Id + "]").attr('data-type')
        var hdnType = TypeNoti;
        if (hdnType == "Stock Disposition") {
            var UserID = getCookie1();
            if (UserID == "43") {
                window.open("/StockDistributionArrroval_BackOffice.aspx");
            }
            else {
                window.open("/StockDispositionApprovalNew.aspx");
            }
        }
        if (hdnType == "Sample Approval (Factory)") {
            window.open("/SampleRequestApproval_Factory.aspx");

        }
        if (hdnType == "Sample Approval (Back Office)") {
            window.open("/SampleRequestForSalesEmployeeApprovalList.aspx");
        }
        if (hdnType == "Sample Request(Back From HQ)") {
            window.open("/SampleRequestListForSalesEmployee.aspx");

        }
        if (hdnType == "Leave Approval") {
            window.open("/LeaveApprovalNew.aspx");
        }
        if (hdnType == "Expence") {
            window.open("/ExpenseApprovalNew.aspx");

        }

        if (hdnType == "Purchase Orders") {
            // window.open("");
        }

        if (hdnType == "Goods Receipt") {
            // window.open("");
        }

        if (hdnType == "Phyical Inventory") {
            //  window.open("");
        }

        if (hdnType == "Stock Disposition") {
            //window.open("");
        }
        if (hdnType == "Payment Notification") {
            // window.open("");
        }

        //}
        $.post("WebViewHandler.ashx?GetSubNoti=" + "True" + "&Type=" + TypeNoti + "&Click=" + "True", function (data) {
            if (data.toString() != "" && data.toString() != "[object XMLDocument]") {
                $("[id$=divscroll]").css({ "top": TopPos }).html(data.toString()).show();
                //setTimeout("location.reload(true);", 250);
            }

        });
    }

    function openHTML(Id) {
        var TopPos = $("[id$=DivNoti" + Id + "]").position().top;
        var TypeNoti = $("[id$=DivNoti" + Id + "]").attr('data-type')
        var hdnType = TypeNoti;
        $.post("WebViewHandler.ashx?GetSubNoti=" + "True" + "&Type=" + TypeNoti + "&Click=" + "False", function (data) {

            if (data.toString() != "" && data.toString() != "[object XMLDocument]") {

                $("[id$=divscroll]").html("");
                $("[id$=divscroll]").css({ "top": TopPos }).html(data.toString()).show();
                //setTimeout("location.reload(true);", 250);
            }
            else {
                $("[id$=divscroll]").html("");
            }

        });
    }
    function closeHTML(Id) {
        var TopPos = $("[id$=DivNoti" + Id + "]").position().top;
        var TypeNoti = $("[id$=DivNoti" + Id + "]").attr('data-type')
        var hdnType = TypeNoti;
        $("[id$=divscroll]").fadeOut
        $.post("WebViewHandler.ashx?GetSubNoti=" + "True" + "&Type=" + TypeNoti + "&Click=" + "False", function (data) {

            if (data.toString() != "" && data.toString() != "[object XMLDocument]") {
                //$("[id$=divscroll]").is(':visible=False').html("");
                $("[id$=divscroll]").hide();
                //setTimeout("location.reload(true);", 250);
            }

        });
    }


    function getCookie1() {
        var UserID;
        var splitResult = $.cookie("UserLoginCookie").split('&');//UserID
        console.log(splitResult);

        for (var i = 0; i < splitResult.length; i++) {

            var splitValue = splitResult[i].split('=');
            //Name

            if (splitValue[0] == 'UserID') {

                console.log(splitValue[1]);
                $("#UserID").html(splitValue[1]);
                UserID = splitValue[1];

            }

        }
        return UserID;
    }
</script>
