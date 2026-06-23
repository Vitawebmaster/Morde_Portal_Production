<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NewLogIn.aspx.cs" Inherits="CEMS.WebView.NewLogIn" %>

<%@ Register Src="~/UserControls/uscMsgBox.ascx" TagName="uscMsgBox" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC"-//W3C//DTD XHTML 1.0 Transitional//EN" "https://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="https://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0">
    <meta name="description" content="">
    <meta name="author" content="AmitRoy">
    <link rel="shortcut icon" href="#" type="image/png">

    <title>Login</title>

    <link href="css/style.css" rel="stylesheet">
    <link href="css/style-responsive.css" rel="stylesheet">
    <script type="text/javascript">

            //$(document).keypress(function (e) {
            //    if (e.which == 13 || event.keyCode == 13) {
            //        alert('enter key is pressed');
            //    }
            //});
        



    function DoLogin() {
        $.ajax({
            type: "POST",
            url: "NewLogIn.aspx/DoLogin",
            data: "{'userName':'" + ($("[name=userid]"))[0].value + "','password':'" + ($("[name=password]"))[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: true,
            success: function (msg) {
                if (!msg.d) {
                    alert('Log in failed !!!');
                }
                else {
                    window.location.href = "LandingPage.aspx";
                }
            },
            error: function (msg) {

            }

        });

    }

    //$(function () {
    //    $(':text').bind('keydown', function (e) {
    //        //on keydown for all textboxes
    //        if (e.target.className != "form-control")
    //            //excludes specific textbox like SearchTextBox
    //        {
    //            alert("hiii");
    //            if (e.keyCode == 13) { //if this is enter key
    //                e.preventDefault();
    //                return false;
    //            }
    //            else
    //                return true;
    //        }
    //        else
    //            return true;
    //    });
    //});
</script>
    </head>



<body class="login-body">

    <div class="container">

        <form id="form1" class="form-signin" runat="server">
            <asp:ScriptManager runat="server" />

            <asp:UpdatePanel runat="server" UpdateMode="Conditional" ID="LoginPanel">
                <ContentTemplate>
                    <uc1:uscMsgBox ID="uscMsgBox1" runat="server" class="panel-heading" />
                    <asp:HiddenField runat="server" ID="hdnfCountryCode" />
                    <asp:HiddenField runat="server" ID="hdnfIP" />
                    <asp:HiddenField runat="server" ID="hdnfCity" />

                   <%-- <div class="result">
                    </div>--%>
                    <div class="form-signin-heading text-center">
                        <asp:Label ID="lblmac" Text="" runat="server" />
                        <img src="images/login-logo.png" alt="" />
                    </div>
                    <div  class="login-wrap">

                        <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in Email ID." ControlToValidate="txtEmailID" runat="server" ValidationGroup="vgSubmit" Display="Dynamic" />
                        <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in password." ControlToValidate="txtPassword" runat="server" ValidationGroup="vgSubmit" />
                        <asp:TextBox runat="server" ID="txtEmailID" class="form-control" placeholder="User ID"  />
                        <asp:TextBox runat="server" ID="txtPassword" TextMode="Password" class="form-control" placeholder="Password"  />



                        <table>
                            <tr>
                                <td>
                                    <asp:Image ID="imgCaptcha" runat="server" class="form-control"  />
                                </td>
                                <td>
                                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/refresh.png" OnClick="ImageButton1_Click" />
                                </td>


                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtCaptcha" runat="server" class="form-control" ></asp:TextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblMessage" runat="server" ></asp:Label>
                                </td>
                            </tr>
                        </table>


                        <asp:Button Text="Login" onkeyup="searchKeyPress(e)"  ID="btnLogin" class="btn btn-lg btn-login btn-block fa fa-check" runat="server" ValidationGroup="vgSubmit" OnClick="btnLogin_Click" />
                        <div class="registration">
                            <label class="checkbox">
                                <asp:CheckBox Text="Remember Me" ID="ChkRememberMe" runat="server" />
                                <span class="pull-right">
                                    <a data-toggle="modal" href="#myModal">Password Help?</a>

                                </span>
                            </label>
                        </div>
                    </div>

                    <!-- Modal -->
                    <div aria-hidden="true" aria-labelledby="myModalLabel" role="dialog" tabindex="-1" id="myModal" class="modal fade">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                                    <h4 class="modal-title">Forgot Password ?</h4>
                                </div>
                                <div class="modal-body">
                                    <p>Enter your Registered e-mail address and Mobile Number below to reset your password.</p>
                                    <asp:TextBox runat="server" ID="txtEmail" class="form-control" placeholder="Email" onkeydown="return (event.keyCode!=13);" />
                                    <asp:TextBox runat="server" ID="txtMobileNumber" class="form-control" placeholder="MobileNumber" onkeydown="return (event.keyCode!=13);" />
                                </div>
                                <div class="modal-footer">
                                    <button data-dismiss="modal" class="btn btn-default" type="button">Cancel</button>
                                    <asp:Button Text="Submit" ID="btnForgetPassword" class="btn btn-primary" runat="server" OnClick="lbForgorPassword_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <!-- modal -->
                   
                </ContentTemplate>
                                
                <Triggers>
                    <asp:PostBackTrigger ControlID="ImageButton1" />
                </Triggers>
            </asp:UpdatePanel>
        </form>

    </div>



    <!-- Placed js at the end of the document so the pages load faster -->

    <!-- Placed js at the end of the document so the pages load faster -->
    <script src="js/jquery-1.10.2.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/modernizr.min.js"></script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.1/jquery.min.js"></script>
    <!--Using freegeoip.net API-->
    <script type="text/javascript">

        function searchKeyPress(e) {

        // look for window.event in case event isn't passed in
        if (typeof e == 'undefined' && window.event) { e = window.event; }
        if (e.keyCode == 13) {
            document.getElementById('<%=btnLogin.ClientID%>').click();
        }
    }


        $(document).ready(function () {
            $.getJSON('https://freegeoip.net/json/', function (location) {

                // $get("<%=hdnfCountryCode.ClientID %>").value = 
                $('#hdnfCountryCode').val(location.country_name);
                // alert($('#hdnfCountryCode').val());

                $('#hdnfIP').val(location.ip);
                // alert($('#hdnfIP').val());


                $('#hdnfCity').val(location.city);
                //alert($('#hdnfCity').val());
                return;
                // $get('<%=hdnfCity.ClientID %>').value = location.city;

                //var userNameEntry = (location.country_name);
                // $get("<%=hdnfCountryCode.ClientID %>").value = userNameEntry;




                //alert($("#ctl00_ContentPlaceHolder1_hdnfCountryCode").val());
                //alert($("#ctl00_ContentPlaceHolder1_hdnfIP").val());
                //alert($("#ctl00_ContentPlaceHolder1_hdnfCity").val());
                // $(".result").append('<br>Using freegeoip.net : Your country code is ' + location.country_code + '<br>');
                //$(".result").append('<br>Using freegeoip.net : Your country Name is ' + location.country_name + '<br>');            
                //$(".result").append('<br>Using freegeoip.net : Your IP is ' + location.ip + '<br>');
            });


        });
    </script>
    <!--Using hostip.info API-->
    <script type="text/javascript">
        $.get("https://api.hostip.info/country.php", function (data) {
            $(".result").append('<br>Using hostip.info : Your country code is ' + data + '<br>');

        });
    </script>
    <!--Using codehelper.io API-->
    <script type="text/javascript" src="https://www.codehelper.io/api/ips/?js"></script>
    <script type="text/javascript">
        $(".result").append('<br>Using CodeHelper : Your country code is ' + codehelper_ip.Country + '<br>');

    </script>
</body>
</html>



