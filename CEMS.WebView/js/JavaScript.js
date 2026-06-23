$(document).ready(function () {
    
    getCookie();
});

function getCookie() {
    var splitResult = $.cookie("UserLoginCookie").split('&');
    console.log(splitResult);

    for (var i = 0; i < splitResult.length; i++) {

        var splitValue = splitResult[i].split('=');
        //Name
        if (splitValue[0] == 'Name') {
            console.log(splitValue[1]);
            $('#userNameHeader').html(splitValue[1]);
            $('#userNameBody').html(splitValue[1]);
        }
        //Role
        if (splitValue[0] == 'RoleName') {
            console.log(splitValue[1]);
            $('#roleName').html(splitValue[1]);
        }

    }
}
