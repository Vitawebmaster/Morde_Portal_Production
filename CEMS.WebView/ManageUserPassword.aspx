<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageUserPassword.aspx.cs" Inherits="CEMS.WebView.ManageUserPassword"   %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <style type="text/css">
.VeryPoorStrength
{
background: Red;
color:White;
font-weight:bold;

}

.WeakStrength
{
background: Gray;
color:White;
font-weight:bold;
}
.AverageStrength
{
background: orange;
color:black;
font-weight:bold;
}
.GoodStrength


{
background: blue;
color:White;
font-weight:bold;
}
.ExcellentStrength

{
background: Green;
color:White;
font-weight:bold;
}
.BarBorder
{
border-style:solid;
border-width: 0.1em;
width: 10em;
padding:0em;
}
</style>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0">
    <meta name="description" content="">
    <meta name="author" content="AmitRoy">
    <link rel="shortcut icon" href="#" type="image/png">

    <title>Login</title>

    <link href="css/style.css" rel="stylesheet">
    <link href="css/style-responsive.css" rel="stylesheet">

    <!-- HTML5 shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!--[if lt IE 9]>
    <script src="js/html5shiv.js"></script>
    <script src="js/respond.min.js"></script>
    <![endif]-->
</head>




<body class="login-body">

    <div class="container">

        <form class="form-signin" runat="server">
            <asp:ScriptManager runat="server" />
            <div class="form-signin-heading text-center">
                <img src="images/login-logo.png" alt="" />
            </div>
            
            <div class="login-wrap">

                <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in Email ID." ControlToValidate="txtEmailID" runat="server" ValidationGroup="vgSubmit" Display="Dynamic" />
                <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in password." ControlToValidate="txtSecurityCode" runat="server" ValidationGroup="vgSubmit" />
                <asp:TextBox runat="server" ID="txtEmailID" class="form-control" placeholder="Email ID" />
                <asp:TextBox runat="server" ID="txtSecurityCode" class="form-control" placeholder="Security Code" />
                <table>
                    <tr>
                        <td>
                             <asp:TextBox runat="server" ID="txtNewPassword" Width="24em" TextMode="Password" CssClass="form-control" PlaceHolder="New Password" > </asp:TextBox>
               </td> <asp:Label ID="lblhelp1" runat="server"/>
                        <asp:Label ID="lblhelp" runat="server"/>
                        <ajax:passwordstrength id="PasswordStrength1" targetcontrolid="txtNewPassword" strengthindicatortype="BarIndicator" prefixtext="Strength:" helpstatuslabelid="lblhelp" preferredpasswordlength="8"
                           minimumUpperCaseCharacters="1" minimumnumericcharacters="1" minimumsymbolcharacters="1" barbordercssclass="BarBorder" textstrengthdescriptionstyles="VeryPoorStrength;WeakStrength;AverageStrength;GoodStrength;ExcellentStrength" runat="server"  RequiresUpperAndLowerCaseCharacters="True" />
                       
                            
                        
                    </tr>
                </table>
                

                 
               
                 <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in password." ControlToValidate="txtNewPassword" runat="server" ValidationGroup="vgSubmit" />
               
                <asp:TextBox runat="server" ID="txtConfirmPassword" TextMode="Password" CssClass="form-control" PlaceHolder="Confirm New Password"> </asp:TextBox>
                
                <asp:RequiredFieldValidator CssClass="divError" ErrorMessage="Please fill in password." ControlToValidate="txtConfirmPassword" runat="server" ValidationGroup="vgSubmit" />
                
                 <asp:RegularExpressionValidator ID="Regex5"  runat="server" ControlToValidate="txtNewPassword" ValidationGroup="vgSubmit" Font-Size="Smaller"
                     ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}" ErrorMessage=""
                         ForeColor="Red" Display="Dynamic" />
                <asp:CompareValidator id="comparePasswords"  runat="server" ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmPassword" ErrorMessage="Wrong Password"  />
                <asp:Button Text="Reset" ID="btnReset" class="btn btn-lg btn-login btn-block fa fa-check" runat="server" ValidationGroup="vgSubmit" OnClick="btnReset_Click"/>
                <%--<div class="registration">
                    <label class="checkbox">
                        <asp:CheckBox Text="Remember Me" ID="ChkRememberMe" runat="server" />
                        <span class="pull-right">
                            <a data-toggle="modal" href="#myModal">Forgot Password?</a>

                        </span>
                    </label>
                </div>--%>
                 
            </div>
         
            
        <!-- Modal -->
         
            <!-- modal -->

        </form>
       
    </div>
   



    <!-- Placed js at the end of the document so the pages load faster -->

    <!-- Placed js at the end of the document so the pages load faster -->
    <script src="js/jquery-1.10.2.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
    <script src="js/modernizr.min.js"></script>

</body>
</html>
