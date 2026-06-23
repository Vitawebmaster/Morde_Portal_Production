var Counter = 0;
$(document).ready(function () {

    //


    //
    hideOnPageLoad();
    BindProductDiv();
    BindProductDescription();
    BindRegion();
    BindFromMonth();

    BindFromYear();
    //BindToYear();

   // BindToMonth();
    BindForecastNameList();
    BindState();
    BindDealers();
    BindDesignation();
    BindUser($("[id$=hfCookieUserID]").val());
    //BindEmployee();
    $('.fullloader').fadeIn();
    DocumentTypeClick();
    FilterClick();
    // MonthClick();
    //MonthClick1();

    //Sys.WebForms.PageRequestManager.getInstance().add_endRequest(FilterClick);
});


///
function YearClick() {

    $("[id$=spanFromYear]").click(function () {
        if ($(this).next().is(':visible'))
        {
            $(this).next().slideUp();
        }
        else {
            $(this).next().slideDown();

        }
    });

    $(".uldocumentTypeYear1 li").click(function () {
        $("[id$=spanFromYear]").css("border", "1px solid #E8DDDD");
        $("[id$=spanFromYear]").html($(this).html());
        $("[id$=hfFromYearId]").val($(this).attr('data-id'));
        if ($("[id$=hfFromMonthId]").val() == "11" || $("[id$=hfFromMonthId]").val()=="12") {   
            $("[id$=hfToYearId]").val((JSON.parse($("[id$=hfFromYearId]").val()) + 1));
        }
        else {
            $("[id$=hfToYearId]").val($("[id$=hfFromYearId]").val());
        }
        
        $("[id$=spanFromYear]").next().slideUp();

        BindToYear($("[id$=hfToYearId]").val());


    });
}

function YearClick1() {

    $("[id$=spanToYear]").click(function () {
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $(this).next().slideDown();

        }
    });

    $(".uldocumentTypeYear2 li").click(function () {

        $("[id$=spanToYear]").html($(this).html());
        $("[id$=hfToYearId]").val($(this).attr('data-id'));
        $("[id$=spanToYear]").next().slideUp();


    });
}

function MonthClick() {

    $("[id$=spanFromMonth]").click(function () {
        
        if ($(this).next().is(':visible'))
        {
            $(this).next().slideUp();
            
        }
        else {
            $(this).next().slideDown();
            
        }
    });

    $(".uldocumentTypeID1 li").click(function () {
        $("[id$=spanFromMonth]").css("border", "1px solid #E8DDDD");
        $("[id$=spanFromMonth]").html($(this).html());
        $("[id$=hfFromMonthId]").val($(this).attr('data-id'));
        $("[id$=hfToMonthId]").val((JSON.parse($("[id$=hfFromMonthId]").val())+2));
        $("[id$=spanFromMonth]").next().slideUp();
        BindToMonth($("[id$=hfFromMonthId]").val());
        
        if($("[id$=spanToYear]").text!="Select")
        {
            if($("[id$=hfFromMonthId]").val()==11 || $("[id$=hfFromMonthId]").val()==12)
            {               
                BindToYear((JSON.parse($("[id$=hfFromYearId]").val()) + 1));
                $("[id$=hfToYearId]").val((JSON.parse($("[id$=hfFromYearId]").val()) + 1));

            }
            else {
                BindToYear(JSON.parse($("[id$=hfFromYearId]").val()));
                $("[id$=hfToYearId]").val($("[id$=hfFromYearId]").val());
            }            
        }
    });
}

function MonthClick1() {

    $("[id$=spanToMonth]").click(function () {
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $(this).next().slideDown();
        }
    });

    $(".uldocumentTypeID2 li").click(function () {

        $("[id$=spanToMonth]").html($(this).html());
        $("[id$=hfToMonthId]").val($(this).attr('data-id'));
        $("[id$=spanToMonth]").next().slideUp();
    });
}


function ForecastNameClick() {

    $("[id$=spanForecastName]").click(function () {
        if ($(this).next().is(':visible'))
        {
            $(this).next().slideUp();
        }
        else {
            $(this).next().slideDown();
        }
    });

    $(".uldocumentTypeID3 li").click(function () {

        $("[id$=spanForecastName]").html($(this).html());
        //    var HiddenField = $(this).parent().attr('data-hiddenfld');
        $("[id$=hfForecastID]").val($(this).attr('data-id'));
        $("[id$=spanForecastName]").next().slideUp();
        $("[id$=spanForecastName]").css("border", "1px solid #E8DDDD");
    });
}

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
        url: 'RSForecastReport.aspx/BindProductDivision',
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
function BindProductDescription() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'RSForecastReport.aspx/BindProductDescription',
        data: JSON.stringify({ "ProductDivisionID": $("[id$=hfProductDivision]").val() }),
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
        url: 'RSForecastReport.aspx/BindRegionList',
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
function BindToYear(ToYearID) {
    debugger;
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        data:JSON.stringify({"ToYearID":ToYearID}),
        url: 'RSForecastReport.aspx/BindToYearList',
        success: function (response) {
            if (response.d != "") {
                //$("[id$=ulToYear]").html(response.d);
                // ClickLifilter();
                $("[id$=spanToYear]").html(response.d);
               // YearClick1();

            }
            else {
                $("[id$=ulToYear]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}
function BindFromYear() {
    debugger;
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'RSForecastReport.aspx/BindFromYearList',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulFromYear]").html(response.d);
                // ClickLifilter();

                YearClick();

            }
            else {
                $("[id$=ulFromYear]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}


function BindFromMonth() {

    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'RSForecastReport.aspx/BindFromMonthList',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulFromMonth]").html(response.d);
                // ClickLifilter();

                MonthClick();

            }
            else {
                $("[id$=ulFromMonth]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}


function BindToMonth(FromMonthId) {

    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify({ "FromMonthId": FromMonthId }),
        url: 'RSForecastReport.aspx/BindToMonthList',
        success: function (response) {
            if (response.d != "") {
                //$("[id$=ulToMonth]").html(response.d);
                // ClickLifilter();
                $("[id$=spanToMonth]").html(response.d);
                //MonthClick1();
            }
            else {
                $("[id$=ulToMonth]").html("<li class='NoLI'>No Data Found</li>");
            }
        },
        error: function () {
        }
    });
}



//function BindTargetNameList() {

//    $.ajax({
//        type: 'POST',
//        dataType: 'json',
//        contentType: 'application/json',
//        url: 'RSForecastReport.aspx/BindTargetNameList',
//        success: function (response) {
//            if (response.d != "") {
//                $("[id$=ulForecastName]").html(response.d);
//                TargetNameClick();
//                //   ClickLifilter();

//            }
//            else {
//                $("[id$=ulForecastName]").html("<li class='NoLI'>No Data Found</li>");
//            }
//        },

//        error: function () {
//        }
//    });

function BindForecastNameList() {

        $.ajax({
            type: 'POST',
            dataType: 'json',
            contentType: 'application/json',
            url: 'RSForecastReport.aspx/BindForecastNameList',
            success: function (response) {
                if (response.d != "") {
                    $("[id$=ulForecastName]").html(response.d);
                    ForecastNameClick();
                    //   ClickLifilter();

                }
                else {
                    $("[id$=ulForecastName]").html("<li class='NoLI'>No Data Found</li>");
                }
            },

            error: function () {
            }
        });
    //
    //$.ajax({
    //    type: 'POST',
    //    dataType: 'json',
    //    contentType: 'application/json',
    //    url: 'NewSummaryReport.aspx/BindTargetNameList',
    //    success: function (response) {
    //        if (response.d != "") {
    //            $("[id$=ulForecastName]").html(response.d);


    //            TargetNameClick();
    //        }
    //        else {
    //            $("[id$=ulForecastName]").html("<li class='NoLI'>No Data Found</li>");
    //        }
    //    },
    //    error: function () {
    //    }
    //});
}



function BindState() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'RSForecastReport.aspx/BindState',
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
        url: 'RSForecastReport.aspx/BindLocation',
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
        url: 'RSForecastReport.aspx/BindDealers',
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
        url: 'RSForecastReport.aspx/BindDesignation',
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
        url: 'RSForecastReport.aspx/BindEmployee',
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
        url: 'RSForecastReport.aspx/BindUsers',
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
                //case "hfFromMonthId":
                //    BindFromMonth();
                //    break;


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


    $('.drpClkToOpn').click(function () {
        $('.FltrTypeHld').fadeIn();
        $("[id$=hfIsFilterOpen]").val("true");
    });

    $('.FltrTypeDrpHld').click(function () {

        if ($(this).next().is(':visible')) {
            $(this).next().slideUp();
            $('.FltrDocTypeDrpHld').next().slideUp();
        }
        else {
            $('.FltrDocTypeDrpHld').next().slideUp();
            $('.FltrTypeDrpHld').next().slideUp();
            $(this).next().slideDown();
        }
    });


    $('.FltrDocTypeDrpHld').click(function () {

        //if ($(this).next().is(':visible'))
        //{
        $('.FltrDocTypeDrpHld').next().slideUp();
           
        //}
        //else {
            $('.FltrTypeDrpHld').next().slideUp();
        //    $(this).next().slideDown();
        //    alert("2");
        //}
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


    window.location.href = "RSForecastReport.aspx";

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

//$(document).click(function (e) {

//    if (!$(".FltrTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
//        $('.FltrTypeDrpHld').next().slideUp();


//    }

//    if (!$(".FltrDocTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
//        $('.FltrDocTypeDrpHld').next().slideUp();

//    }
//});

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



    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'RSForecastReport.aspx/FilterValuesforNational',
        data: JSON.stringify({

            "ProductDivison": $("[id$=hfProductDivision]").val(),
            "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
            "State": $("[id$=hfStateID]").val(), "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(),
            "Designation": $("[id$=hfDesignationID]").val(), "Designation1": $("[id$=hfCookieDesignationID]").val(),
            "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val(),

            "Forecast": $("[id$=hfForecastID]").val(), "FromMonth": $("[id$=hfFromMonthId]").val(), "ToMonth": $("[id$=hfToMonthId]").val()


        }),
        success: function (response) {



            if (response.d != "") {

                $("[id$=panel]").hide();
                $("[id$=divPrint]").removeClass('hidden');

                $("[id$=txtFromDate]").show();
                $("[id$=txtToDate]").show();

                $("[id$=lblFromDate]").text(fromdate);

                if (P2fromdate != "") {
                    $("[id$=lblP2FromDate]").text(P2fromdate);


                }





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



}


function View() {
    //$('#chkregion').is(':checked')

    ////////////// region 
    $("[id$=GridRecord]").html("");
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
    ////////////////// prod Description
    if ($('#chkDescription').is(':checked') == true) {

        $("[id$=hfchkboxDescription]").val("1");
    }
    else {

        $("[id$=hfchkboxDescription]").val("0");
    }

    if ($("[id$=spanForecastName]").html() == "Select" || $("[id$=spanFromYear]").html() == "Select" || $("[id$=spanFromMonth]").html() == "Select") {

        if ($("[id$=spanForecastName]").html() == "Select") {
           // alert("Please Select Forecast Name");
            $("[id$=spanForecastName]").css("border-color", "red");
        }        
        if ($("[id$=spanFromMonth]").html() == "Select") {
           // alert("Please Select From Month");
            $("[id$=spanFromMonth]").css("border-color", "red");
        }

        if ($("[id$=spanFromYear]").html() == "Select") {
            //alert("Please Select From Year");
            $("[id$=spanFromYear]").css("border-color", "red");
        }
        
    }
    else {
        $.ajax({
            type: 'POST',
            dataType: 'json',
            contentType: 'application/json',
            url: 'RSForecastReport.aspx/BindGridview',

            data: JSON.stringify({


                "ProductDivison": $("[id$=hfProductDivision]").val(),
                "ProductDescription": $("[id$=hfProductDescriptionID]").val(), "region": $("[id$=hfRegionID]").val(),
                "State": $("[id$=hfStateID]").val(),
                "Location": $("[id$=hfLocationID]").val(), "Dealers": $("[id$=hfDistributorID]").val(), "Designation": $("[id$=hfDesignationID]").val(),
                "Designation1": $("[id$=hfCookieDesignationID]").val(),
                "Employee": $("[id$=hfEmployeeID]").val(), "Employee1": $("[id$=hfCookieUserID]").val(), "UserName": $("[id$=hfUserID]").val(), "GridType": "productdivision",

                "chkRegion": $("[id$=hfchkboxRegion]").val(), "chkASM": $("[id$=hfchkboxASM]").val(), "chkSE_SSE": $("[id$=hfchkboxSe_SSE]").val(),
                "chkstate": $("[id$=hfchkboxState]").val(), "chklocation": $("[id$=hfchkboxLocation]").val(), "chkDistributorName": $("[id$=hfchkboxDistributorName]").val(),
                "chkproductDivion": $("[id$=hfchkboxProductDivision]").val(), "chkmaterialdescription": $("[id$=hfchkboxDescription]").val(),
                "Forecast": $("[id$=hfForecastID]").val(), "FromMonth": $("[id$=hfFromMonthId]").val(), "ToMonth": $("[id$=hfToMonthId]").val()
                , "FromYear": $("[id$=hfFromYearId]").val(), "ToYear": $("[id$=hfToYearId]").val()
            }),
            success: function (response) {
                $("[id$=GridRecord]").html(response.d)
            },

            error: function () {
            }
        });

    }
}