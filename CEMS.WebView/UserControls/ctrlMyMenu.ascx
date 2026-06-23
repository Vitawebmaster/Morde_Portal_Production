<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ctrlMyMenu.ascx.cs" Inherits="CEMS.WebView.UserControls.ctrlMyMenu" %>
<script type="text/javascript">

    $(document).ready(function () {
        if ($.cookie("MyParentMenuId") != null) {
            var id = $.cookie("MyParentMenuId");
            $("#liParent_" + id).addClass("active");
            $("#ulChild_" + id).slideDown();

        }


        $(".toggle-btn").click(function () {
        
            var id = $.cookie("MyParentMenuId");
            if ($("#txtSideBarStatus").val() == "1") {
                $("#txtSideBarStatus").val("0")
                $("#liParent_" + id).removeClass("active");
                console.log(id + '-if');
            }
            else {
                $("#txtSideBarStatus").val("1")
                $("#liParent_" + id).addClass("active");
                console.log(id + '-else');
            }

        });

    });
    var ManageMyMenu = {
        MenuIdRepeater: '#rptrMyMenu',
        SetActive: function (parentObj) {
            var splitResult = parentObj.split('_');
            $.cookie("MyParentMenuId", splitResult[1]);
            console.log(splitResult[1]);
            // $.cookie('MyParentMenuId', '', { expires: -1 });
        }
    }
</script>
<!--logo and iconic logo start-->
<div class="logo">
    <input type="hidden" value="1" id="txtSideBarStatus" />
    <a href="LandingPage1.aspx">
        <img src="images/copia-logo.png" alt=""></a>
</div>

<div class="logo-icon text-center">
    <a href="LandingPage1.aspx">
        <%--<img src="images/copia-logo-icon.png" alt="">--%></a>
</div>
<!--logo and iconic logo end-->

<div class="left-side-inner">

    <!-- visible to small devices only -->
    <div class="visible-xs hidden-sm hidden-md hidden-lg">
        <div class="media logged-user">
            <img alt="" src="images/user-avatar.png" class="media-object">
            <div class="media-body">
                <h4><a href="#">Mangesh Kaijkar</a></h4>
                <span>"Hello There..."</span>
            </div>
        </div>

        <h5 class="left-nav-title">Account Information</h5>
        <ul class="nav nav-pills nav-stacked custom-nav">
            <li><a href="#"><i class="fa fa-user"></i><span>Profile</span></a></li>
            <li><a href="#"><i class="fa fa-cog"></i><span>Settings</span></a></li>
            <li><a href="Logout.aspx"><i class="fa fa-sign-out"></i><span>Sign Out</span></a></li>
        </ul>
    </div>

    <ul class="nav nav-pills nav-stacked custom-nav">
         <li><a href="MyFavourites.aspx"><i class="fa fa-tachometer"></i><span>My Fav</span></a></li>
        <li><a href="LandingPage.aspx"><i class="fa fa-tachometer"></i><span>Dashboard</span></a></li>

       
        <asp:Repeater runat="server" ID="rptrMyMenu">

            <ItemTemplate>
                <li class="menu-list" id="liParent_<%# DataBinder.Eval(Container.DataItem, "ParentID")%>"><a href=""><%# DataBinder.Eval(Container.DataItem, "IsIcon")%> <span><%# DataBinder.Eval(Container.DataItem, "Title")%></span></a>
                    <asp:HiddenField runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "ParentID")%>' ID="hdnParentId" />
                    <ul class="sub-menu-list" id="ulChild_<%# DataBinder.Eval(Container.DataItem, "ParentID")%>">
                        <asp:Repeater runat="server" ID="childRepeater">
                            <ItemTemplate>
                                <li id="liChild_<%# DataBinder.Eval(Container.DataItem, "ParentID")%>" onclick="ManageMyMenu.SetActive(this.id);">
                                    <asp:HyperLink ID="hyperlink1" runat="server" NavigateUrl='<%#"~/"+ DataBinder.Eval (Container.DataItem, "Url")%>' Text='<%# DataBinder.Eval(Container.DataItem, "PageName")%>'>
                                    </asp:HyperLink>

                                </li>
                            </ItemTemplate>
                        </asp:Repeater>
                    </ul>
                </li>
            </ItemTemplate>


            <FooterTemplate>
            </FooterTemplate>
        </asp:Repeater>

    </ul>

</div>
