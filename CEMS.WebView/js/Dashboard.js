var Counter = 0;
$(document).ready(function () {
    hideOnPageLoad();
    BindProductDiv();
    BindProductCategory();
    BindProductDescription();
    
    BindRegion();
    BindState();
    BindDealers();
    BindDesignation();
    BindUser($("[id$=hfCookieUserID]").val());

    //BindEmployee();
    $('.fullloader').fadeIn();
    DocumentTypeClick();
    FilterClick();

    //Sys.WebForms.PageRequestManager.getInstance().add_endRequest(FilterClick);
});


///

function DocumentTypeClick() {
    $("[id$=spandocumentType]").click(function () {
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $(this).next().slideDown();

        }
    });
    $(".uldocumentTypeID li").click(function () {
        $("[id$=spandocumentType]").html($(this).html());
        $("[id$=hfDocumentType]").val($(this).attr('data-id'));
        $("[id$=spandocumentType]").next().slideUp();


    });
}
function BindProductDiv() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindProductDivision',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulProductDivison]").html(response.d);
                ClickLifilter();
            }
            else {
                $("[id$=ulProductDivison]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}

function BindProductCategory() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindProductCategory',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulProductCategory]").html(response.d);
                ClickLifilter();
            }
            else {
                $("[id$=ulProductCategory]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindProductDescription() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindProductDescription',
        data: JSON.stringify({ "ProductCategoryID": $("[id$=hfProductCategory]").val() }),
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulProductDescription]").html(response.d);
                ClickLifilter();

            }
            else {
                $("[id$=ulProductDescription]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindRegion() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindRegionList',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulRegion]").html(response.d);
                ClickLifilter();

            }
            else {
                $("[id$=ulRegion]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}

function BindState() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindState',
        data: JSON.stringify({ "regionID": $("[id$=hfRegionID]").val() }),
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulState]").html(response.d);
                ClickLifilter();
            }
            else {
                $("[id$=ulState]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindLocation() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindLocation',
        data: JSON.stringify({ "StateID": $("[id$=hfStateID]").val() }),
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulLocation]").html(response.d);
                $("[id$=ulLocation]").parent().prev().removeClass('disableClk');
                ClickLifilter();
            }
            else {
                $("[id$=ulLocation]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindDealers() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindDealers',
        data: JSON.stringify({ "LocationID": $("[id$=hfLocationID]").val() }),
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulDistributor]").html(response.d);
                ClickLifilter();
            }
            else {
                $("[id$=ulDistributor]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}


function BindDesignation() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindDesignation',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulDesignation]").html(response.d);
                ClickLifilter();
                $("[id$=spanDesignation]").html($("[id$=ulDesignation] li[data-id=" + $("[id$=hfCookieDesignationID]").val() + "]").html());
            }
            else {
                $("[id$=ulDesignation]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindEmployee() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindEmployee',
        data: JSON.stringify({ "DesignationID": $("[id$=hfDesignationID]").val() }),
        success: function (response) {
            if (response.d != "") {
                if ($("[id$=hfDesignationID]").val().split(',').length == 2) {
                    if ($.inArray($("[id$=hfCookieDesignationID]").val(), $("[id$=hfDesignationID]").val().split(',')) == 0) {
                        $("[id$=spanEmployee]").addClass('disableClk');
                        $("[id$=spanEmployee]").html($("[id$=hfCookieUserName]").val());
                    }
                    else {
                        $("[id$=spanEmployee]").removeClass('disableClk');
                    }

                }
                else {
                    $("[id$=spanEmployee]").removeClass('disableClk');
                }
                $("[id$=ulEmployee]").html(response.d);
                ClickLifilter();

            }
            else {
                $("[id$=ulEmployee]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindUser(EmployeeID) {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindUsers',
        data: JSON.stringify({ "EmployeeID": EmployeeID }),
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulUser]").html(response.d);
                ClickLifilter();
                $("[id$=ulUser]").parent().prev().removeClass('disableClk');
            }
            else {
                $("[id$=ulUser]").parent().prev().addClass('disableClk');
                $("[id$=ulUser]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function ClickLifilter() {
    $(".ulFilterHld li").unbind("click");
    $(".ulFilterHld li").bind("click");
    $(".ulFilterHld li").not('.NoLI').click(function () {
        var HiddenField = $(this).parent().attr('data-hiddenfld');
        var ID = $(this).attr('data-ID');
        //var spanName = $(this).attr('data-label');



        if ($(this).hasClass('liFlterCheck')) {
            $(this).removeClass('liFlterCheck');
            $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val().split(',').remByVal(ID.toString()));

            //if ($(this).find('.liFlterCheck').length == 0) {
            //    //$(this).parent().prev().html($(this).find('Select'));
            //    $(".RowFtlrLbl").text('Select');
            //}
        }
        else {
            var Selected = $("[id$=" + HiddenField + "]").val() == "" ? $("[id$=" + HiddenField + "]").val(ID + ",") : $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val() + ID + ",");
            $("[id$=" + HiddenField + "]").val(Selected.val());
            $(this).addClass('liFlterCheck');

        }
        switch (HiddenField.toLowerCase()) {
            case "hfproductdivision":
                BindProductDescription();
                break;
            case "hfproductcategory":
                BindProductDescription();
                break;
            case "hfregionid":
                BindState();
                break;
            case "hfstateid":
                BindLocation();
                break;
            case "hflocationid":
                BindDealers();
                break;
            case "hfdesignationid":
                if ($("[id$=hfDesignationID]").val() != '') {
                    BindEmployee();
                }
                else {
                    $("[id$=spanEmployee]").html($("[id$=hfCookieUserName]").val()).addClass('disableClk');
                    //$("[id$=spanEmployee]");
                }
                break;
            case "hfemployeeid":
                BindUser($("[id$=hfEmployeeID]").val());
                break;
        }
        ShowSelectCount();
    });
    ShowSelectCount();
}

/////
function FilterClick() {

    ClickLifilter();
    $(".btnFiltersubmit").click(function () {
        //BindGridView();
        if ($(".FromDate").val() != "") {
            if ($(".ToDate").val() == "") {
                alert("Please select To Date");
                return;
            }
        }
        //if ($(".btnShowGrid").hasClass('active')) {
        //    GetGridRowCount();
        //}
        GetGridRowCount();
        drawRegionWise();
        drawStateWise();
        drawDivisionWise();
        drawProductWise();
        drawLeadSourceWise();
        drawLeadStatusWise();
        drawSalesAllocated();
        drawSalesOpen();
        //$(".BtnApplyFilter").removeClass('Active').html("Apply filter");
        //$("#FilterBox").slideUp("fast");
        //$('.FltrTypeDrpHld').next().slideUp();
        $('.fullloader').fadeIn();
    });

    //apply advance filter
    $('.drpClkToOpn').click(function () {
        $('.FltrTypeHld').fadeIn();
        $("[id$=hfIsFilterOpen]").val("true");
    });
    $('.FltrTypeDrpHld').click(function () {
        //$('.FltrTypeDrpHld')
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $('.FltrTypeDrpHld').next().slideUp();
            $(this).next().slideDown();

        }

    });
    //SetFromToDate($(".FromDate"), $(".ToDate"));
    ////clear all click

    //$('.ClearAllClk').click(function () {
    //    $(".ulFilterHld li.liFlterCheck").removeClass('liFlterCheck');

    //    $("[id$=txtFromDate]").val($("[id$=hfFromDate]").val());
    //    $("[id$=txtToDate]").val($("[id$=hfToDate]").val());
    //    $("[id$=hfDivisionID]").val("");
    //    $("[id$=hfProductID]").val("");
    //    $("[id$=hfModelID]").val("");
    //    $("[id$=hfRegionId]").val("");
    //    $("[id$=hfStateID]").val("");
    //    $("[id$=hfSourceID]").val("");
    //    $("[id$=hfSubSourceID]").val("");
    //    $("[id$=hfSubSource2ID]").val("");
    //    $("[id$=hfLeadStatusID]").val("");
    //    $("[id$=txtFromDate]").text("");
    //    $("[id$=txtToDate]").text("");
    //    $('.fullloader').fadeIn();
    //    //BindGridView();
    //    GetGridRowCount();
    //    drawStateWise();
    //    drawDivisionWise();
    //    drawRegionWise();
    //    drawProductWise();
    //    drawLeadSourceWise();
    //    drawLeadStatusWise();
    //    drawSalesAllocated();
    //    drawSalesOpen();
    //    ShowSelectCount();
    //    BindProduct("");
    //    bindModel("");
    //    BindState("");
    //    BindDistrict("");
    //    BindSubSource("");
    //    BindSubsource2("");

    //});

    //$(".btnShowGrid").click(function () {
    //    if ($(this).hasClass('active')) {
    //        $(".GridFullSection").slideUp();
    //        $(this).html("show List").removeClass("active");
    //    }
    //    else {
    //        $('.fullloader').fadeIn();
    //        $(".GridFullSection").show();
    //        GetGridRowCount();
    //        $(this).html("Hide List").addClass("active");
    //    }

    //    //BindGridView();

    //});

}

function ShowSelectCount() {

    $(".ulFilterHld").each(function () {
        if ($(this).find('.liFlterCheck').length > 0) {
            //$(this).parent().prev().html($(this).find('li.liFlterCheck').length + ' ' + $(this).parent().prev().attr('data-name') + ' ' + 'Selected');
            $(this).parent().prev().html($(this).find('li.liFlterCheck').length + ' ' + 'Selected');
        }
        else {
            //if ("[id$=hfCookieDesignationID]" == "[id$=hfDesignationID]" || "[id$=hfCookieUserName]" == "[id$=hfEmployeeID]") {
            //     $(this).parent().prev().html('Select');
            //}
            $(this).parent().prev().html('Select');
            //if ("[id$=hfDesignationID]"!='' ||"[id$=hfEmployeeID]"!='') {
            //    $(this).parent().prev().html('Select');
            //}
            //else {
            //    $("[id$=divdesignation]").text("[id$=hfCookieDesignationID]");
            //}

        }

    });


}

function Clear() {
    

    window.location.href = "SummaryReport.aspx";

    // $(".ulFilterHld li.liFlterCheck").removeClass('liFlterCheck');

    // $("[id$=hfProductDivision]").val("");
    // $("[id$=hfProductDescriptionID]").val("");
    // $("[id$=hfRegionID]").val("");
    // $("[id$=hfStateID]").val("");
    // $("[id$=hfLocationID]").val("");
    // $("[id$=hfDistributorID]").val("");
    // $("[id$=hfDesignationID]").val("");
    // $("[id$=hfEmployeeID]").val("");
    // $("[id$=hfUserID]").val("");
    // $("[id$=hfDocumentType]").val("");


    // BindProductDiv();
    // BindProductDescription();
    // BindRegion();
    // BindState();
    // BindDealers();
    // BindDesignation();
    // BindUser($("[id$=hfCookieUserID]").val());

    // $('.fullloader').fadeIn();
    // DocumentTypeClick();
    // FilterClick();

    //hideOnPageLoad();

}

//function BindGrid(type) {

//    $.ajax({
//        type: 'POST',
//        dataType: 'json',
//        contentType: 'application/json',
//        url: 'SummaryReport.aspx/BindGridview',
//        data: JSON.stringify({
//            "DocumentType": $("[id$=hfDocumentType]").val(),
//            "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val(), "ProductDivison": $("[id$=hfProductDivision]").val(),
//            "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
//            "State": $("[id$=hfStateID]").val(),
//            "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(), "Designation": $("[id$=hfDesignationID]").val(),
//            "Designation1": $("[id$=hfCookieDesignationID]").val(),
//            "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val(), "GridType": type,

//            "chkRegion": $("[id$=chkregion]").val(), "chkASM": $("[id$=chkASM]").val(), "chkSE_SSE": $("[id$=chkSe_SSE]").val(),
//            "chkstate": $("[id$=chkState]").val(), "chklocation": $("[id$=chkLocation]").val(), "chkDistributorName": $("[id$=chkDistributorName]").val(),
//            "chkproductDivion": $("[id$=chkProductDivision]").val(), "chkmaterialdescription": $("[id$=chkDescription]").val()
//        }),
//        success: function (response) {
//            $("[id$=GridRecord]").html(response.d)
//        },

//        error: function () {
//        }
//    });


//}
/////////////// example begin ////////////
function isCheckedById(id) {
    alert(id);
    var checked = $("input[@id=" + id + "]:checked").length;
    alert(checked);

    if (checked == 0) {
        return false;
    } else {
        return true;
    }
}
/////////////// example ends ////////////
function hideOnPageLoad() {

    $("[id$=divPrint]").addClass('hidden');


    $("[id$=lblProductDivision]").addClass('hidden');
    $("[id$=lblProductDescription]").addClass('hidden');
    $("[id$=lblState]").addClass('hidden');
    $("[id$=lbllocation]").addClass('hidden');
    $("[id$=lblRegion]").addClass('hidden');
    $("[id$=lblProductDescription]").addClass('hidden');


    $("[id$=lblProductDivision]").hide();
    $("[id$=lblProductDescription]").hide();
    $("[id$=lblRegion]").hide();
    $("[id$=lblState]").hide();
    $("[id$=lbllocation]").hide();
    $("[id$=lblDealers]").hide();
    $("[id$=lblqty]").hide();
    $("[id$=lblval]").hide();

    $("[id$=lbldoctype]").hide();
    $("[id$=lbltotalValue]").hide();
    $("[id$=lblQuantity]").hide();

    $("[id$=panel]").hide();


}


function BindGridView(RowCount) {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'Dashboard.aspx/GetFilterGridData',
        data: JSON.stringify({
            "FromDate": $('.FromDate').val(), "ToDate": $('.ToDate').val(), "LeadStatus": $("[id$=hfLeadStatusID]").val(),
            "Division": $("[id$=hfDivisionID]").val(), "Product": $("[id$=hfProductID]").val(), "Model": $("[id$=hfModelID]").val(),
            "Region": $("[id$=hfRegionId]").val(), "State": $("[id$=hfStateID]").val(), "District": $("[id$=hfDistrictID]").val(),
            "LeadSource": $("[id$=hfSourceID]").val(), "SubSource": $("[id$=hfSubSourceID]").val()
           , "SubSource2": $("[id$=hfSubSource2ID]").val(), "FromRowCount": RowCount
        }),
        success: function (response) {
            var xmlDoc = $.parseXML(response.d);
            var xml = $(xmlDoc);
            var LeadDat = xml.find("Table");
            
            var row = $("[id*=gvsummarydetails] tr:last-child").clone(true);
            
            if (xml.find("Table").length > 0) {
                $("[id*=gvAllData] tr").not($("[id*=gvAllData] tr:first-child")).remove();
                $.each(LeadDat, function () {
                    var LeadDat = $(this);
                    $("td", row).eq(0).html($(this).find("Region").text());
                    $("td", row).eq(1).html($(this).find("State").text());
                    $("td", row).eq(2).html($(this).find("district").text());
                    $("td", row).eq(3).html($(this).find("division").text());
                    $("td", row).eq(4).html($(this).find("Product").text());
                    $("td", row).eq(5).html($(this).find("ModelNo").text());
                    $("td", row).eq(6).html($(this).find("open").text());
                    $("td", row).eq(7).html($(this).find("Valid").text());
                    $("td", row).eq(8).html($(this).find("On_x0020_Hold").text());
                    $("td", row).eq(9).html($(this).find("InValid").text());
                    $("td", row).eq(10).html($(this).find("Allocated").text());
                    $("td", row).eq(11).html($(this).find("Returned").text());
                    $("td", row).eq(12).html($(this).find("Converted").text());
                    $("td", row).eq(13).html($(this).find("Closed").text());
                    $("td", row).eq(14).html($(this).find("Database").text());
                    $("[id*=gvAllData]").append(row);
                    row = $("[id*=gvAllData] tr:last-child").clone(true);
                    $(".FridNoDataFound").html("");
                    $("[id*=gvAllData]").show();

                });
            }
            else {
                $("[id*=gvAllData]").hide();
                $(".FridNoDataFound").html("No Data found");

            }
        },

        error: function () {
            alert("Error loading data! Please try again.");
        }
    });
}

function GetGridRowCount() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'Dashboard.aspx/GetRowCount',
        data: JSON.stringify({
            "FromDate": $('.FromDate').val(), "ToDate": $('.ToDate').val(), "LeadStatus": $("[id$=hfLeadStatusID]").val(),
            "Division": $("[id$=hfDivisionID]").val(), "Product": $("[id$=hfProductID]").val(), "Model": $("[id$=hfModelID]").val(),
            "Region": $("[id$=hfRegionId]").val(), "State": $("[id$=hfStateID]").val(), "District": $("[id$=hfDistrictID]").val(),
            "LeadSource": $("[id$=hfSourceID]").val(), "SubSource": $("[id$=hfSubSourceID]").val()
           , "SubSource2": $("[id$=hfSubSource2ID]").val()
        }),
        success: function (response) {
            var RowCount = response.d;
            if (parseInt(response.d) > 0) {
                if (parseInt(response.d) > 10) {
                    if ((parseInt(response.d) / 10) > 0) {
                        var Count = Math.ceil((parseInt(response.d) / 10));
                        var OutPut = '';
                        for (i = 1; i <= parseInt(Count) ; i++) {
                            OutPut += "<div style='float: left;font-family: robotolight;font-size: 13px;padding: 2px 5px;cursor:pointer' onclick='BindGridView(" + (i + 5) + ")'>" + i + "</div>";
                        }
                        $(".Pagination").html(OutPut);
                    }
                }

            }
            BindGridView(0)

        },

        error: function () {
            alert("Error loading data! Please try again.");
        }
    });
}

$(document).ajaxStop(function () {
    $('.fullloader').fadeOut();
});

$(document).click(function (e) {

    if (!$(".FltrTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
        $('.FltrTypeDrpHld').next().slideUp();


    }

    if (!$(".FltrDocTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
        $('.FltrDocTypeDrpHld').next().slideUp();

    }
});

function CallOnPostback() {
    if ($("[id$=hfIsFilterOpen]").val() == "true") {
        $('.FltrTypeHld').show();
        if ($("[id$=hfProductName]").val() != "") {
            $("[id$=SpanDropProduct]").html($("[id$=hfProductName]").val());
        }
        if ($("[id$=hfRegionName]").val() != "") {
            $("[id$=spanDropRegion]").html($("[id$=hfRegionName]").val());
        }
    }
}

Array.prototype.remByVal = function (val) {
    for (var i = 0; i < this.length; i++) {
        if (this[i] === val) {
            this.splice(i, 1);
            i--;
        }
    }
    return this;
}


function Seacrh() {
    //u have toc check date
    //if ($("[id$=hfDocumentType]").val() != "" && from !="") {
    if ($("[id$=hfDocumentType]").val() != "") {
        var URL;
        var title;

        fromdate = $("[id$=txtFromDate]").val() + " to " + $("[id$=txtToDate]").val();

        P2fromdate = $("[id$=txtperiod2FromText]").val() + " to " + $("[id$=txtPeriod2toDate]").val();
        switch (parseInt($("[id$=hfDocumentType]").val())) {

            case 1:
                URL = 'FilterValuesforPO';
                title = 'Primary Purchase Orders';


                break;
            case 2:
                URL = 'FilterValuesforSO';
                title = 'Secondary Sales Orders';
                break;

            case 3:
                URL = 'FilterValuesforBilling';
                title = 'Secondary Billing List';
                break;

            case 4:
                URL = 'FilterValuesforGR';
                title = 'Primary Goods Receipts';
                break;

            case 5:
                URL = 'FilterValuesforInvoice';
                title = 'Primary Invoice';
                break;


        }

        $.ajax({
            type: 'POST',
            dataType: 'json',
            contentType: 'application/json',
            url: 'SummaryReport.aspx/' + URL,
            data: JSON.stringify({
                "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val(),
                "Period2FromDateValue": $("[id$=txtperiod2FromText]").val(), "Period2TodateValue": $("[id$=txtPeriod2toDate]").val(),
                "ProductDivison": $("[id$=hfProductDivision]").val(),
                "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
                "State": $("[id$=hfStateID]").val(),
                "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(), "Designation": $("[id$=hfDesignationID]").val(),
                "Designation1": $("[id$=hfCookieDesignationID]").val(),
                "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val()
                , "ProductCategory": $("[id$=hfProductCategory]").val()
            }),
            success: function (response) {
                //show full div of repoort


                if (response.d != "") {

                    $("[id$=panel]").hide();
                    $("[id$=divPrint]").removeClass('hidden');

                    $("[id$=txtFromDate]").show();
                    $("[id$=txtToDate]").show();

                    $("[id$=lblFromDate]").text(fromdate);

                    if(P2fromdate !=""){
                        $("[id$=lblP2FromDate]").text(P2fromdate);
                       

                    }

                    //if ($("[id$=txtperiod2FromText]").val("")) {
                       
                    //    $("[id$=lbltotalValuep2]").hide();
                    //    $("[id$=lblQuantityP2]").hide();
                    //    $("[id$=lblP2FromDate]").hide();
                    //    $("[id$=lblqtyp2]").hide();
                    //    $("[id$=lblvalp2]").hide();
                    //}
                    

                    

                    $("[id$=lblval]").show();
                    $("[id$=lblqty]").show();

                    $("[id$=lbldoctype]").show();

                    $("[id$=lbltotalValue]").show();
                    $("[id$=lblQuantity]").show();

                    $("[id$=lbltotalValue]").text(response.d.split('#$#')[0]);
                    $("[id$=lblQuantity]").text(response.d.split('#$#')[1]);


                    $("[id$=lbltotalValuep2]").text(response.d.split('#$#')[2]);
                    $("[id$=lblQuantityP2]").text(response.d.split('#$#')[3]);

                    $("[id$=lblQuantityGrowth]").text(response.d.split('#$#')[4]);
                    $("[id$=lblValueGrowth]").text(response.d.split('#$#')[5]);

                    $("[id$=lbldoctype]").text(title);

                    if ($("[id$=hfProductDivision]").val() != "") {
                        $("[id$=lblProductDivision]").show();
                        $("[id$=lblProductDivision]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }
                    if ($("[id$=hfProductDescriptionID]").val() != "") {
                        $("[id$=lblProductDescription]").show();
                        $("[id$=lblProductDescription]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }
                    if ($("[id$=hfRegionID]").val() != "") {
                        $("[id$=lblRegion]").show();
                        $("[id$=lblRegion]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }
                    if ($("[id$=hfStateID]").val() != "") {
                        $("[id$=lblState]").show();
                        $("[id$=lblState]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }
                    if ($("[id$=hfLocationID]").val() != "") {
                        $("[id$=lbllocation]").show();
                        $("[id$=lbllocation]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }
                    if ($("[id$=hfDistributorID]").val() != "") {
                        $("[id$=lblDealers]").show();
                        $("[id$=lblDealers]").removeClass('hidden');
                        $("[id$=panel]").show();
                    }

                }
                else {
                    hideOnPageLoad();
                }
            },

            error: function () {
            }
        });
        //display none ur red label
        //$("labvelid").hide();
    }
    else {
        //display block ur red label
        //$("labvelid").show();
    }
}


function View(RowCount) {
    //$('#chkregion').is(':checked')
    debugger;
////////////// region 
    if ($('#chkregion').is(':checked') == true) {
    
        $("[id$=hfchkboxRegion]").val("1");
    }
    else {
     
        $("[id$=hfchkboxRegion]").val("0");
    }
////////////// ASM
    if ($('#chkASM').is(':checked') == true) {

        $("[id$=hfchkboxASM]").val("1");
    }
    else {

        $("[id$=hfchkboxASM]").val("0");
    }
/////////////// SE_SSE
    if ($('#chkSe_SSE').is(':checked') == true) {

        $("[id$=hfchkboxSe_SSE]").val("1");
    }
    else {

        $("[id$=hfchkboxSe_SSE]").val("0");
    }
/////////////// State
    if ($('#chkState').is(':checked') == true) {

        $("[id$=hfchkboxState]").val("1");
    }
    else {

        $("[id$=hfchkboxState]").val("0");
    }
///////////// Location
    if ($('#chkLocation').is(':checked') == true) {

        $("[id$=hfchkboxLocation]").val("1");
    }
    else {

        $("[id$=hfchkboxLocation]").val("0");
    } 
//////////////// distributor name
    if ($('#chkDistributorName').is(':checked') == true) {

        $("[id$=hfchkboxDistributorName]").val("1");
    }
    else {

        $("[id$=hfchkboxDistributorName]").val("0");
    }
////////////// prod div
    if ($('#chkProductDivision').is(':checked') == true) {

        $("[id$=hfchkboxProductDivision]").val("1");
    }
    else {

        $("[id$=hfchkboxProductDivision]").val("0");
    }



    ////////////// prod Category
    if ($('#chkProductCategory').is(':checked') == true) {

        $("[id$=hfchkboxProductCategory]").val("1");
    }
    else {

        $("[id$=hfchkboxProductCategory]").val("0");
    }
////////////////// prod Description
    if ($('#chkDescription').is(':checked') == true) {

        $("[id$=hfchkboxDescription]").val("1");
    }
    else {

        $("[id$=hfchkboxDescription]").val("0");
    }
   


    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/BindGridview',
        data: JSON.stringify({
            "DocumentType": $("[id$=hfDocumentType]").val(),
            "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val(),
            "Period2FromDateValue": $("[id$=txtperiod2FromText]").val(), "Period2TodateValue": $("[id$=txtPeriod2toDate]").val(),

            "ProductDivison": $("[id$=hfProductDivision]").val(),
            "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
            "State": $("[id$=hfStateID]").val(),
            "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(), "Designation": $("[id$=hfDesignationID]").val(),
            "Designation1": $("[id$=hfCookieDesignationID]").val(),
            "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val(), "GridType": "productdivision",

            "chkRegion": $("[id$=hfchkboxRegion]").val(), "chkASM": $("[id$=hfchkboxASM]").val(), "chkSE_SSE": $("[id$=hfchkboxSe_SSE]").val(),
            "chkstate": $("[id$=hfchkboxState]").val(), "chklocation": $("[id$=hfchkboxLocation]").val(), "chkDistributorName": $("[id$=hfchkboxDistributorName]").val(),
            "chkproductDivion": $("[id$=hfchkboxProductDivision]").val(), "chkmaterialdescription": $("[id$=hfchkboxDescription]").val()
             , "chkproductCategory": $("[id$=hfchkboxProductCategory]").val(), "ProductCategory": $("[id$=hfProductCategory]").val(), "FromRowCount": RowCount
        }),
        success: function (response) {
            console.log(response);
            $("[id$=GridRecord]").html(response.d)
        },

        error: function () {
        }
    });


}


function GetGridRowCount(frmCount) {
    $(".Pagination").html('');
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReport.aspx/GetRowCount',
        data: JSON.stringify({
            "DocumentType": $("[id$=hfDocumentType]").val(),
            "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val(),
            "Period2FromDateValue": $("[id$=txtperiod2FromText]").val(), "Period2TodateValue": $("[id$=txtPeriod2toDate]").val(),

            "ProductDivison": $("[id$=hfProductDivision]").val(),
            "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
            "State": $("[id$=hfStateID]").val(),
            "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(), "Designation": $("[id$=hfDesignationID]").val(),
            "Designation1": $("[id$=hfCookieDesignationID]").val(),
            "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val(), "GridType": "productdivision",

            "chkRegion": $("[id$=hfchkboxRegion]").val(), "chkASM": $("[id$=hfchkboxASM]").val(), "chkSE_SSE": $("[id$=hfchkboxSe_SSE]").val(),
            "chkstate": $("[id$=hfchkboxState]").val(), "chklocation": $("[id$=hfchkboxLocation]").val(), "chkDistributorName": $("[id$=hfchkboxDistributorName]").val(),
            "chkproductDivion": $("[id$=hfchkboxProductDivision]").val(), "chkmaterialdescription": $("[id$=hfchkboxDescription]").val()
             , "chkproductCategory": $("[id$=hfchkboxProductCategory]").val(), "ProductCategory": $("[id$=hfProductCategory]").val(), "FromRowCount": frmCount
        }),
        success: function (response) {
            var RowCount = response.d;
            console.log("hiiii");
            console.log(RowCount);
            if (parseInt(response.d) > 0) {
                if (parseInt(response.d) > 100) {
                    if ((parseInt(response.d) / 100) > 0) {
                        var Count = Math.ceil((parseInt(response.d) / 100));
                        var OutPut = '';
                        for (i = 0; i < parseInt(Count) ; i++) {

                            OutPut += "<div style='float: left;font-family: robotolight;font-size: 13px;padding: 2px 5px;cursor:pointer' onclick='View(" + (i * 10) + ")'>" + i + "</div>";

                        }
                        $(".Pagination").html(OutPut);
                        console.log(OutPut);
                    }
                }

            }
            //  BindGridView(0)

        },

        error: function () {
            alert("Error loading data! Please try again.");
        }
    });
}

