var Counter = 0;

$(document).ready(function () {
    

    BindDealersMR();

    $('.fullloader').fadeIn();

    FilterClick();
});

function FilterClick() {
    debugger;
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
        //var spanName = $(this).attr('data-label');
        if ($(this).hasClass('liFlterCheck')) {
            $(this).removeClass('liFlterCheck');
            $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val().split(',').remByVal(ID.toString()));

        }
        else {
            var Selected = $("[id$=" + HiddenField + "]").val() == "" ? $("[id$=" + HiddenField + "]").val(ID + ",") : $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val() + ID + ",");
            $("[id$=" + HiddenField + "]").val(Selected.val());
            $(this).addClass('liFlterCheck');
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

function BindDealersMR() {
 
    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'DistributorMonitringReport1.aspx/BindDealersMR',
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

$(document).ajaxStop(function () {
    $('.fullloader').fadeOut();
});

$(document).click(function (e) {
    
    if (!$(".FltrTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
        $('.FltrTypeDrpHld').next().slideUp();
    }


});

function CallOnPostback() {
    if ($("[id$=hfIsFilterOpen]").val() == "true") {
        $('.FltrTypeHld').show();
        if ($("[id$=hfDistributorID]").val() != "") {
            $("[id$=spanDistributor]").html($("[id$=hfDistributorID]").val());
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

function Search() {

    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'DistributorMonitringReport1.aspx/GetReport',
        data: JSON.stringify({
            "FromDateValue": $("[id$=txtFromDate]").val(), "TodateValue": $("[id$=txtToDate]").val()
            , "Dealers": $("[id$=hfDistributorID]").val()
        }),
        success: function (response) {
            $("[id$=GridRecord]").html(response.d)
        },

        error: function () {
        }
    });


}