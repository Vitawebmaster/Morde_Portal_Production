<%@ Page Title="" Language="C#" MasterPageFile="~/CEMS.master" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="CEMS.WebView.WebForm2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .container_order {
            width: 100%;
            margin-top: 50px;
        }

        .stepwizard-step p {
            margin-top: 10px;
        }

        .stepwizard-row {
            display: table-row;
        }

        .stepwizard {
            display: table;
            width: 100%;
            position: relative;
        }

        .stepwizard-step button[disabled] {
            opacity: 1 !important;
            filter: alpha(opacity=100) !important;
        }

        .stepwizard-row:before {
            top: 14px;
            bottom: 0;
            position: absolute;
            content: " ";
            width: 100%;
            height: 1px;
            background-color: #ccc;
            z-order: 0;
        }

        .stepwizard-step {
            display: table-cell;
            text-align: center;
            position: relative;
        }

        .btn-circle {
            width: 30px;
            height: 30px;
            text-align: center;
            padding: 6px 0;
            font-size: 12px;
            line-height: 1.428571429;
            border-radius: 15px;
        }

        .invoice {
            background: #fff none repeat scroll 0 0;
            border: 1px solid #f4f4f4;
            width: 100%;
            position: relative;
            margin: 0;
        }

        .hideGridColumn {
            display: none;
        }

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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" />
    <%-- <asp:Button ID="btnmac" Text="get mac" runat="server" OnClientClick="showMacAddress();" />
             <asp:Label  ID="lblIP" runat="server" />
         <asp:Label  ID="Label1" runat="server" />--%>
    <asp:HiddenField runat="server" ID="hdnfCountryCode" />
    <asp:HiddenField runat="server" ID="hdnfIP" />
    <asp:HiddenField runat="server" ID="hdnfCity" />

    <div class="result">
    </div>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.11.1/jquery.min.js"></script>
    <!--Using freegeoip.net API-->
    <script type="text/javascript">
        $.getJSON('http://freegeoip.net/json/', function (location) {

            $get("<%=hdnfCountryCode.ClientID %>").value = location.country_name;
            $get("<%=hdnfIP.ClientID %>").value = location.ip;
            $get("<%=hdnfCity.ClientID %>").value = location.city;
            
            alert($("#ctl00_ContentPlaceHolder1_hdnfCountryCode").val());
            alert($("#ctl00_ContentPlaceHolder1_hdnfIP").val());
            alert($("#ctl00_ContentPlaceHolder1_hdnfCity").val());
            $(".result").append('<br>Using freegeoip.net : Your country code is ' + location.country_code + '<br>');
            $(".result").append('<br>Using freegeoip.net : Your country Name is ' + location.country_name + '<br>');
            //  String abc= document.getElementById(+ location.country_name +);
            $(".result").append('<br>Using freegeoip.net : Your IP is ' + location.ip + '<br>');
        });
    </script>
    <!--Using hostip.info API-->
    <script type="text/javascript">
        $.get("http://api.hostip.info/country.php", function (data) {
            $(".result").append('<br>Using hostip.info : Your country code is ' + data + '<br>');

        });
    </script>
    <!--Using codehelper.io API-->
    <script type="text/javascript" src="http://www.codehelper.io/api/ips/?js"></script>
    <script type="text/javascript">
        $(".result").append('<br>Using CodeHelper : Your country code is ' + codehelper_ip.Country + '<br>');

    </script>

   <%-- <script language="javascript" type="text/javascript">
        function showMacAddress() {

            //document.getElementById("box").innerHTML = output;
        }
    </script>--%>
    <!-- page script -->

</asp:Content>

