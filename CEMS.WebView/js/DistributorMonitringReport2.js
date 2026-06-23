var Counter = 0;

$(document).ready(function () {
    

    BindDealersMR();
    BindMonth();

    $('.fullloader').fadeIn();

//  FilterClick();
   // DocumentTypeClick();

});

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

    $('.FltrDocTypeDrpHld').click(function () {

        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $('.FltrDocTypeDrpHld').next().slideUp();
            $(this).next().slideDown();

        }

    });

}

function ClickLifilter() {
    $(".uldrpHld li").unbind("click");
    $(".uldrpHld li").bind("click");
    $(".uldrpHld li").not('.NoLI').click(function () {
        var HiddenField = $(this).parent().attr('data-hiddenfld');
        var ID = $(this).attr('data-ID');
        var spanName = $(this).attr('data-label');
        //if ($(this).hasClass('liFlterCheck')) {
        //    $(this).removeClass('liFlterCheck');
            $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val().split(',').remByVal(ID.toString()));

      //  }
        //else {
        //    var Selected = $("[id$=" + HiddenField + "]").val() == "" ? $("[id$=" + HiddenField + "]").val(ID + ",") : $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val() + ID + ",");
        //    $("[id$=" + HiddenField + "]").val(Selected.val());
        //    $(this).addClass('liFlterCheck');
    //    }

        ShowSelectCount();
    });
    ShowSelectCount();
}



function ClickLifiltertype() {
    $(".ulFilterHld li").unbind("click");
    $(".ulFilterHld li").bind("click");
    $(".ulFilterHld li").not('.NoLI').click(function () {
        var HiddenField = $(this).parent().attr('data-hiddenfld');
        var ID = $(this).attr('data-ID');
        //var spanName = $(this).attr('data-label');
   
            $("[id$=" + HiddenField + "]").val($("[id$=" + HiddenField + "]").val().split(',').remByVal(ID.toString()));
            $(this).parent().prev().html('yes');
    });
    $(this).parent().prev().html('yes');
   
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
        url: 'DistributorMonitringReport2.aspx/BindDealersMR',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulDistributor]").html(response.d);
                DocumentTypeClick();
                //ClickLifilter();
            }
            else {
                $("[id$=ulDistributor]").html("<li class='NoLI'>No Data Found</li>");
            }
        },

        error: function () {
        }
    });
}

function BindMonth() {

    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'DistributorMonitringReport2.aspx/BindMonth',
        success: function (response) {
            if (response.d != "") {
                $("[id$=ulMonth]").html(response.d);
                // ClickLifilter();
                MonthClick();
             //   ClickLifilter();
            }
            else {
                $("[id$=ulMonth]").html("<li class='NoLI'>No Data Found</li>");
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
    if (!$(".FltrDocTypeDrpHld").is(e.target) && $(".FltrTypeDrpHld").has(e.target).length === 0 && !$(".drpDownHld").is(e.target) && $(".drpDownHld").has(e.target).length === 0) {
        $('.FltrDocTypeDrpHld').next().slideUp();
    }

});

function CallOnPostback() {
    if ($("[id$=hfIsFilterOpen]").val() == "true") {
        $('.FltrTypeHld').show();
        if ($("[id$=hfDistributor]").val() != "") {
            $("[id$=spanDistributor]").html($("[id$=hfDistributor]").val());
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

function DocumentTypeClick() {
 
    $("[id$=spanDistributor]").click(function () {
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $(this).next().slideDown();

        }
    });
    $(".uldocumentTypeID li").click(function () {
        $("[id$=spanDistributor]").html($(this).html());
        $("[id$=hfDistributor]").val($(this).attr('data-id'));
        $("[id$=spanDistributor]").next().slideUp();


    });
}

function MonthClick() {
  
    $("[id$=spanMonth]").click(function () {
        if ($(this).next().is(':visible'))
        { $(this).next().slideUp(); }
        else {
            $(this).next().slideDown();

        }
    });
    
    $(".ulFilterHld li").click(function () {
     
        $("[id$=spanMonth]").html($(this).html());
        $("[id$=hfMonth]").val($(this).attr('data-id'));
        $("[id$=spanMonth]").next().slideUp();


    });
}

function Search() {

    $.ajax({
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        url: 'DistributorMonitringReport2.aspx/GetReport',
        //data: JSON.stringify({
        //    "Month": $("[id$=hfMonth]").val(), "Dealers": $("[id$=hfDistributor]").val()
        //}),

        data: JSON.stringify({
            "Month": $("[id$=hfMonth]").val(), "Dealers": $("[id$=hfDistributor]").val()
        }),


        success: function (response) {
            $("[id$=GridRecord]").html(response.d)
        },

        error: function () {
        }
    });


}



