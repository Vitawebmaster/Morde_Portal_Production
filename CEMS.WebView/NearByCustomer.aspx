<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="NearByCustomer.aspx.cs" Inherits="CEMS.WebView.NearByCustomer" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="js/jquery-1.10.2.min.js"></script>
    <style type="text/css">
        .CustmerListRow {
            overflow: hidden;
            padding: 4px 10px;
        }

        .CustmerListHld {
            width: 200px;
            padding: 5px 0px;
            border-bottom: 1px solid #c4c4c4;
            background-color: #fff;
        }

            .CustmerListHld:hover {
                background-color: #eae1e1;
            }

        .CustmerListView {
            overflow: auto;
            height: 100%;
        }

        .MenuToggleClick {
            cursor: pointer;
            background-color:#fff;
        }
    </style>
    <%-- <script type="text/javascript" 
        src="https://maps.googleapis.com/maps/api/js?v=3&amp;key=AIzaSyD7kvPUKquhcLFmPEU0w8n46Y4NabLcgiY"></script>--%>
    <%--<script src="http://maps.google.com/maps?file=api&amp;v=2&amp;sensor=false&amp;key=AIzaSyD7kvPUKquhcLFmPEU0w8n46Y4NabLcgiY" type="text/javascript"></script>--%>
    <script type="text/javascript" src="https://maps.googleapis.com/maps/api/js?sensor=false&amp;key=AIzaSyD7kvPUKquhcLFmPEU0w8n46Y4NabLcgiY"></script>

    <script src="http://code.jquery.com/jquery-1.8.2.js" type="text/javascript"></script>


</head>
<body onunload="GUnload()">
    <div id="Map" style="width: 1500px; height: 550px;">
    </div>
    <script type="text/javascript">
        var contentstring = [];
        var regionlocation = [];
        var markers = [];
        var iterator = 0;
        var areaiterator = 0;
        var map;
        var infowindow = [];
        geocoder = new google.maps.Geocoder();
        $(document).ready(function () {
            setTimeout(function () { initialize(); }, 400);
            $(".MenuToggleClick").click(function () {
                //$("[id$=btnlatlng]").click();
                if ($(this).hasClass('ActiveList')) {
                    $(this).removeClass('ActiveList');
                    $(".divListViewCont").animate({
                        left: "-197px"
                    }, 500, "linear", function () {
                        $(".MenuToggleClick").html("Expand")
                    });
                }
                else {
                    $(this).addClass('ActiveList');
                    $(".divListViewCont").animate({
                        left: "0px"
                    }, 500, "linear", function () {
                        $(".MenuToggleClick").html("Collapse")
                    });
                }


            });
        });


        function initialize() {
            infowindow = [];
            markers = [];

            GetValues();

        }

        function GetValues() {
            //Get the Latitude and Longitude of a Point site : http://itouchmap.com/latlong.html
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(success);
                function success(position) {

                    var lat = position.coords.latitude;
                    var long = position.coords.longitude;
                    // var city = position.coords.locality;

                    var input = {
                        "lattitude": lat,
                        "longitude": long

                    };
                    $(document).ready(function () {
                        $('#hdnlat').val(lat);
                        // alert($('#hdnlat').val());
                        $('#hdnlng').val(long);
                        // alert($('#hdnlng').val());

                    });
                    $.ajax({
                        type: "POST",
                        url: "NearByCustomer.aspx/FindNearestCustomer",
                        data: JSON.stringify(input),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {

                            function DynamicDiv() {
                                var dynDiv = document.createElement("div");
                                dynDiv.id = "divDyna";
                                dynDiv.innerHTML = "Created using JavaScript";
                                dynDiv.style.height = "20px";
                                dynDiv.style.width = "300px";
                                dynDiv.style.backgroundColor = 'gray';
                                document.body.appendChild(dynDiv);
                            }

                            var location = "";
                            var htmlStructure = "";
                            var dataArray = ([['Lattitude', 'Longitude']]);
                            for (var i = 0; i < data.d.length; i++) {
                                //in contentstring u can pass ur dynamic name for that u have to add in c# code than bind here like regionlocation.
                                contentstring[i] = data.d[i].CustomerName;
                                regionlocation[i] = data.d[i].Lattitude + "," + data.d[i].Longitude;
                                htmlStructure += "<div class='CustmerListHld' "
                                + " onmouseover=markers[" + i + "].setIcon('http://maps.google.com/mapfiles/kml/paddle/blu-circle.png');"
                               + " onmouseout=markers[" + i + "].setIcon('http://maps.google.com/mapfiles/ms/icons/red-dot.png')>" +
                               "<div class='CustmerListRow'><b><span class='gvRowHeading'>Customer Name : </span></b>"
                                 + data.d[i].CustomerName +
                                "</div><div class='CustmerListRow'><b><span class='gvRowHeading'>Address : </span></b>"
                              + data.d[i].address +
                                "</div><div class='CustmerListRow'><b><span class='gvRowHeading'>City: </span></b>"
                                 + data.d[i].location +
                            "</div></div>";
                                //dataArray.push([data.d[i].Lattitude, data.d[i].Longitude]);
                                //totalCount = parseInt(totalCount) + parseInt(response.d[i].LeadCount);
                            }
                            iterator = 0;
                            areaiterator = 0;
                            region = new google.maps.LatLng(regionlocation[areaiterator].split(',')[0], regionlocation[areaiterator].split(',')[1]);
                            map = new google.maps.Map(document.getElementById("Map"), {
                                zoom: 11,
                                mapTypeId: google.maps.MapTypeId.ROADMAP,
                                center: region,
                            });
                            $(".CustmerListView").html(htmlStructure);
                            drop();
                            drop1();
                        }
                    });
                }
            }

        }

        function drop() {
            for (var i = 0; i < contentstring.length; i++) {
                setTimeout(function () {
                    addMarker();
                }, 800);
            }

        }
        function drop1() {
            for (var i = 0; i < 1; i++) {
                setTimeout(function () {
                    addMarker1();
                }, 800);
            }
        }
        function addMarker1() {
            var address = contentstring[areaiterator];
            var icons = 'http://maps.google.com/mapfiles/kml/paddle/blu-circle.png';
            var templat = hdnlat.value;
            var templong = hdnlng.value;
            var temp_latLng = new google.maps.LatLng(templat, templong);
            markers.push(new google.maps.Marker(
            {
                position: temp_latLng,
                map: map,
                icon: icons,
                draggable: false
            }));
            iterator++;
            info1(iterator);
            areaiterator++;
        }

        function info1(i) {
            var contentstring1 = hdnname.value;
            infowindow[i] = new google.maps.InfoWindow({
                content: contentstring1
            });
            infowindow[i].content = contentstring1;
            google.maps.event.addListener(markers[i - 1], 'click', function () {
                for (var j = 1; j < contentstring.length + 1; j++) {
                    infowindow[j].close();
                }
                infowindow[i].open(map, markers[i - 1]);
            });
        }

        //function drop1(){
        //    var templat1 = 19.1480209;
        //    var templong1 = 72.997114;
        //    var icons = 'http://maps.google.com/mapfiles/kml/paddle/blu-circle.png';

        //    var temp_latLng1 = new google.maps.LatLng(templat1, templong1);
        //    markers.push(new google.maps.Marker(
        //   {
        //       position: temp_latLng1,
        //       map: map,
        //       icon: icons,
        //       draggable: false
        //   }));
        //    iterator++;
        //    info(iterator);
        //    areaiterator++;
        //}

        function addMarker() {
            var address = contentstring[areaiterator];
            var icons = 'http://maps.google.com/mapfiles/ms/icons/red-dot.png';
            var templat = regionlocation[areaiterator].split(',')[0];
            var templong = regionlocation[areaiterator].split(',')[1];
            var temp_latLng = new google.maps.LatLng(templat, templong);
            markers.push(new google.maps.Marker(
            {
                position: temp_latLng,
                map: map,
                icon: icons,
                draggable: false
            }));
            iterator++;
            info(iterator);
            areaiterator++;
        }

        function info(i) {
            infowindow[i] = new google.maps.InfoWindow({
                content: contentstring[i - 1]
            });
            infowindow[i].content = contentstring[i - 1];
            google.maps.event.addListener(markers[i - 1], 'click', function () {
                for (var j = 1; j < contentstring.length + 1; j++) {
                    infowindow[j].close();
                }
                infowindow[i].open(map, markers[i - 1]);
            });
        }
    </script>
    <script>
        function MyFunction(latval, longval) {

            document.getElementById("Map").style.display = "block";
            initialize(latval, longval);

        }
    </script>
    <form id="form1" runat="server">
        <div id="dvCustomers" align="left">
            <%--  <asp:Repeater ID="rptCustomers" runat="server">
            <ItemTemplate>
                <table class="tblCustomer" cellpadding="2" cellspacing="0" border="1">
                   <tr>
                        <th>
                            <b><u><span class="name">
                                <%# Eval("CustomerName") %></span></u></b>
                        </th>
                    </tr>
                    <tr>
                        <td>
                          <%--  <b>City: </b><span class="city"><%# Eval("City") %></span><br />
                            <b>Postal Code: </b><span class="postal"><%# Eval("PostalCode") %></span><br />
                            <b>Country: </b><span class="country"><%# Eval("Country")%></span><br />
                            <b>Phone: </b><span class="phone"><%# Eval("Phone")%></span><br />
                            <b>Fax: </b><span class="fax"><%# Eval("Fax")%></span><br />
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:Repeater>--%>
        </div>
        <asp:HiddenField ID="hdnname" runat="server" />
        <asp:HiddenField runat="server" ID="hdnlat" />
        <asp:HiddenField runat="server" ID="hdnlng" />

        <div class="divListViewCont" style="position: fixed; top: 0px; left: -197px; background-color: #fff; z-index: 999; height: 100%;">
            <div class="MenuToggleClick" style="position: absolute; right: -48px; top: -1px;">
                Expand
            </div>
            <div class="CustmerListView"></div>


        </div>

        <asp:GridView ID="grvshowdata" runat="server" HorizontalAlignment="left" AutoGenerateColumns="false" AutoGenerateSelectButton="false"
            Height="100px" Width="250px" BorderColor="#DEBA84" BorderStyle="None" BorderWidth="1px" CellPadding="3" CellSpacing="2" OnSelectedIndexChanged="grvshowdata_SelectedIndexChanged" Style="margin-left: 0px">
            <Columns>
                <asp:TemplateField>
                    <HeaderTemplate>
                        <div style="width: 200px;">
                            Customer Detail
                        </div>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <div style="width: 200px;">
                            <b><span class="gvRowHeading">Customer Name : </span></b>
                            <asp:Label ID="gvlblCustomerName" runat="server" Text='<%#Eval("CustomerName") %>'></asp:Label><br />
                            <b><span class="gvRowHeading">Address : </span></b>
                            <asp:Label ID="Label1" runat="server" Text='<%#Eval("Address1") %>'></asp:Label><br />
                            <b><span class="gvRowHeading">City: </span></b>

                            <asp:Label ID="lblCity" runat="server" Text='<%#Eval("City").ToString() %>'></asp:Label><br />


                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="lblmsg" Text="" runat="server" />
        <asp:Button ID="btnlatlng" Text="Show Customers List" Style="display: none" runat="server" OnClick="btnlatlng_Click" />

    </form>
</body>
</html>

