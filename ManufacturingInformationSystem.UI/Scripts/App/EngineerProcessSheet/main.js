/* ==========================================================================
   main.js
   ========================================================================== */
var $j = jQuery;


///----Search Project Number-----
$j(function(){

    var dials = $j(".dials ol li");
    var index;
    var number = $j(".project-no-search #projectNumber");
    var total;

    dials.click(function(){

        index = dials.index(this);

        if (index == 9) {
            ////window.app.Scan.pageIdleInterval();
            number.val(number.val() + "*");

        } else if (index == 10) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "0");

        } else if (index == 11) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "#");

        } else if (index == 12) {
            //window.app.Scan.pageIdleInterval();
            number.val("");

        } else if (index == 13) {
            //window.app.Scan.pageIdleInterval();
            total = number.val();
            total = total.slice(0,-1);
            number.val("").val(total);

        }else if(index == 14){//when done is click
            //fnGetSearchData();
            $(window).trigger("app.engineerProjectSheet.searchProject");

        } else {
            //window.app.Scan.pageIdleInterval();
            var value = index + 1;
            number.val(number.val() + value);
            
        }
    });

    function handleKeyDown(e) {
        var dataLength = number.val().length;
        if (dataLength < parseInt(passcodeLength)) {
            switch (e.which) {

                case 96:

                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "0");
                    break;

                case 97:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "1");
                    break;

                case 98:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "2");
                    break;

                case 99:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "3");
                    break;

                case 100:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "4");
                    break;

                case 101:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "5");
                    break;

                case 102:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "6");
                    break;

                case 103:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "7");
                    break;

                case 104:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "8");
                    break;

                case 105:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "9");
                    break;

                case 8:
                    //window.app.Scan.pageIdleInterval();
                    total = number.val();
                    total = total.slice(0, -1);
                    number.val("").val(total);
                    break;

                case 27:
                    //window.app.Scan.pageIdleInterval();
                    number.val("");
                    break;

                case 106:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "*");
                    break;

                case 35:
                    //window.app.Scan.pageIdleInterval();
                    number.val(number.val() + "#");
                    break;

                case 13:
                    //window.app.Scan.pageIdleInterval();
                    $j('.pad-action').click();
                    break;

                default: return;
            }
        }

        e.preventDefault();
    }
    $j(document).on('attachKeyDownEvent', function () {
        $j(document).on("keydown", handleKeyDown);
    });

    $j(document).on('detachKeyDownEvent', function () {
        $j(document).off("keydown",handleKeyDown);
    });

    var windowWidth = $(window).width();
    if (windowWidth < 1024) {
        $(document).find('.keypad-wrapper').hide();
    } else {
        $(document).find('.keypad-wrapper').show();
    }

    $(window).resize(function () {
        var windowWidth = $(window).width();
        if (windowWidth < 1024) {
            $(document).find('#search-planned-goals .keypad-wrapper').css('display','none');
        } else { 
            $(document).find('#search-planned-goals .keypad-wrapper').show();
        }
    });
});

///----Comment...Login ------
$j(function () {

    var dials = $j(".passcode-dials ol li");
    var index;
    var number = $j(".passcode-keypad-wrapper #passcode");
    var passcodeLength = $j("#passcodeLength").val();
    var total;
    var $passcode = $(document).find('.passcode-wrapper #passcode');

    dials.click(function () {
        index = dials.index(this);

        if (index == 9) {
            ////window.app.Scan.pageIdleInterval();
            number.val(number.val() + "*");

        } else if (index == 10) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "0");

        } else if (index == 11) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "#");

        } else if (index == 12) {
            //window.app.Scan.pageIdleInterval();
            number.val("");

        } else if (index == 13) {
            //window.app.Scan.pageIdleInterval();
            total = number.val();
            total = total.slice(0, -1);
            number.val("").val(total);

        } else if (index == 14) {//when done is click
            ////var $passcode = $(document).find('.passcode-wrapper #passcode');
            ////passcode = $passcode.val();
            ////fnValidatePassCode($passcode.val(), $passcode);
            //fnValidatePassCode();
            $(window).trigger("app.engineerProjectSheet.validatePasscode", [{                
                passcode: $passcode.val(),
                sender: $passcode
            }]);

        } else {
            //window.app.Scan.pageIdleInterval();
            var value = index + 1;
            var dataLength = number.val().length;
            if (dataLength < parseInt(passcodeLength)) {
                number.val(number.val() + value);
            }

        }
    });

    //function handlePasscodeKeyDown(e) {
    //    var dataLength = number.val().length;
    //    if (dataLength < parseInt(passcodeLength)) {
    //        switch (e.which) {

    //            case 96:
    //                number.val(number.val() + "0");
    //                break;

    //            case 97:
    //                number.val(number.val() + "1");
    //                break;

    //            case 98:
    //                number.val(number.val() + "2");
    //                break;

    //            case 99:
    //                number.val(number.val() + "3");
    //                break;

    //            case 100:
    //                number.val(number.val() + "4");
    //                break;

    //            case 101:
    //                number.val(number.val() + "5");
    //                break;

    //            case 102:
    //                number.val(number.val() + "6");
    //                break;

    //            case 103:
    //                number.val(number.val() + "7");
    //                break;

    //            case 104:
    //                number.val(number.val() + "8");
    //                break;

    //            case 105:
    //                number.val(number.val() + "9");
    //                break;

    //            case 8:
    //                total = number.val();
    //                total = total.slice(0, -1);
    //                number.val("").val(total);
    //                break;

    //            case 27:
    //                number.val("");
    //                break;

    //            case 106:
    //                number.val(number.val() + "*");
    //                break;

    //            case 35:
    //                number.val(number.val() + "#");
    //                break;

    //            case 13:
    //                $j('.passcode-pad-action').click();
    //                break;

    //            default: return;
    //        }
    //    }

    //    e.preventDefault();
    //}

    //$(document).find('.passcode-keypad-wrapper #passcode').on("keydown", handlePasscodeKeyDown);

    //$j(document).on('attachKeyDownEvent', function () {
    //    $j(document).on("keydown", handlePasscodeKeyDown);
    //});

    //$j(document).on('detachKeyDownEvent', function () {
    //    $j(document).off("keydown", handlePasscodeKeyDown);
    //});
    
});

///----For QA Login -----
$j(function () {

    var dials = $j(".passcode-dials ol li");
    var index;
    var number = $j(".passcode-keypad-wrapper #loginPasscode");
    var passcodeLength = $j("#passcodeLength").val();
    var total;
    var $passcode = $(document).find('.passcode-wrapper #loginPasscode');

    dials.click(function () {
        //alert('dial funct');
        index = dials.index(this);

        if (index == 9) {
            ////window.app.Scan.pageIdleInterval();
            number.val(number.val() + "*");

        } else if (index == 10) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "0");

        } else if (index == 11) {
            //window.app.Scan.pageIdleInterval();
            number.val(number.val() + "#");

        } else if (index == 12) {
            //window.app.Scan.pageIdleInterval();
            number.val("");

        } else if (index == 13) {
            //window.app.Scan.pageIdleInterval();
            total = number.val();
            total = total.slice(0, -1);
            number.val("").val(total);

        } else if (index == 14) {//when done is click
            ////var $passcode = $(document).find('.passcode-wrapper #passcode');
            ////passcode = $passcode.val();
            ////fnValidatePassCode($passcode.val(), $passcode);
            //fnValidatePassCode();

            $(window).trigger("app.engineerProjectSheet.validateLoginPasscode", [{ 
                passcode: $passcode.val(),
                sender: $passcode
            }]);

        } else {
            //window.app.Scan.pageIdleInterval();
            var value = index + 1;
            var dataLength = number.val().length;
            if (dataLength < parseInt(passcodeLength)) {
                number.val(number.val() + value);
            }

        }
    });

   

});