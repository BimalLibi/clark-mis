/* ==========================================================================
   main.js
   ========================================================================== */
var $j = jQuery.noConflict();

$j(function(){

    var dials = $j(".dials ol li");
    var index;
    var number = $j(".number");
    var total;
    var passcodeLength = $j("#passcodeLength").val();

    dials.click(function(){

        index = dials.index(this);

        if(index == 9){

            number.val(number.val() + "*");

        }else if(index == 10){

            number.val(number.val() + "0");

        }else if(index == 11){

            number.val(number.val() + "#");

        }else if(index == 12){

            number.val("");

        }else if(index == 13){

            total = number.val();
            total = total.slice(0,-1);
            number.val("").val(total);

        }else if(index == 14){

            //add any call action here

        } else {
            var value = index + 1;
            var dataLength = number.val().length;
            if (dataLength < parseInt(passcodeLength)) {
                number.val(number.val() + value);
            }
        }
    });

    function handleKeyDown(e) {
        var dataLength = number.val().length;
        if (dataLength < parseInt(passcodeLength)) {
            switch (e.which) {

                case 96:

                    number.val(number.val() + "0");
                    break;

                case 97:

                    number.val(number.val() + "1");
                    break;

                case 98:

                    number.val(number.val() + "2");
                    break;

                case 99:

                    number.val(number.val() + "3");
                    break;

                case 100:

                    number.val(number.val() + "4");
                    break;

                case 101:

                    number.val(number.val() + "5");
                    break;

                case 102:

                    number.val(number.val() + "6");
                    break;

                case 103:

                    number.val(number.val() + "7");
                    break;

                case 104:

                    number.val(number.val() + "8");
                    break;

                case 105:

                    number.val(number.val() + "9");
                    break;

                case 8:

                    total = number.val();
                    total = total.slice(0, -1);
                    number.val("").val(total);
                    break;

                case 27:

                    number.val("");
                    break;

                case 106:

                    number.val(number.val() + "*");
                    break;

                case 35:

                    number.val(number.val() + "#");
                    break;

                case 13:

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
});