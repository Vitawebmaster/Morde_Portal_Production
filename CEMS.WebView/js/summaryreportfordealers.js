var Counter = 0;
$(document).ready(function () {
    BindProductDiv();
    BindProductCategory();
    BindProductDescription();

    $('.fullloader').fadeIn();
    DocumentTypeClick();
    FilterClick();

});

function BindProductDiv() {
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'SummaryReportForDealers.aspx/BindProductDivision',
        data: JSON.stringify({ "ProductDivisionID": $("[id$=hfProductDivision]").val(), }),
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
        url: 'SummaryReportForDealers.aspx/BindProductCategory',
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
        url: 'SummaryReportForDealers.aspx/BindProductDescription',
        data: JSON.stringify({ "ProductDivisionID": $("[id$=hfProductDivision]").val(), "dealerid": $("[id$=hfDistributorID]").val() }),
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

function FilterClick() {

    ClickLifilter();

        $('.drpClkToOpn').click(function () {
            $('.FltrTypeHld').fadeIn();
            $("[id$=hfIsFilterOpen]").val("true");
        });
        $('.FltrTypeDrpHld').click(function () {
   
            if ($(this).next().is(':visible'))
            { $(this).next().slideUp(); }
            else {
                $('.FltrTypeDrpHld').next().slideUp();
                $(this).next().slideDown();
            }
        });

}

function ClickLifilter() {
    $(".ulFilterHld li").unbind("click");
    $(".ulFilterHld li").bind("click");
    $(".ulFilterHld li").not('.NoLI').click(function () {
        var HiddenField = $(this).parent().attr('data-hiddenfld');
        var ID = $(this).attr('data-ID');



        if ($(this).hasClass('liFlterCheck')) {
            $(this).removeClass('liFlterCheck');
            $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val().split(',').remByVal(ID.toString()));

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
        }
        ShowSelectCount();
    });
    ShowSelectCount();
}

function ShowSelectCount() {

    $(".ulFilterHld").each(function () {
        if ($(this).find('.liFlterCheck').length > 0) {
            $(this).parent().prev().html($(this).find('li.liFlterCheck').length + ' ' + 'Selected');
        }
        else {
            $(this).parent().prev().html('Select');

        }

    });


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
            url: 'SummaryReportForDealers.aspx/' + URL,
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
                    //hideOnPageLoad();
                }
            },

            error: function () {
            }
        });

    }
    else {

    }
}

function View() {
    //$('#chkregion').is(':checked')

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
        url: 'SummaryReportForDealers.aspx/BindGridview',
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
            , "chkproductCategory": $("[id$=hfchkboxProductCategory]").val(), "ProductCategory": $("[id$=hfProductCategory]").val()
        }),
        success: function (response) {
            $("[id$=GridRecord]").html(response.d)
        },

        error: function () {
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

Array.prototype.remByVal = function (val) {
    for (var i = 0; i < this.length; i++) {
        if (this[i] === val) {
            this.splice(i, 1);
            i--;
        }
    }
    return this;
}
