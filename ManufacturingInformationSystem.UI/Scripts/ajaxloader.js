$(document).ready(function () {
    if ($('#loadingDiv').length == 0) {
        $('body').append($('<div id = "loadingDiv"><i class="fa fa-refresh fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span>'));
    }
    $('#loadingDiv').css("width", $('body').width());
    $('#loadingDiv').css("height", $('body').height());

    $('#loadingDiv')
    .hide();  // hide it initially
    $(document).ajaxStart(function () {
        $('#loadingDiv').css("width", $('body').width());
        $('#loadingDiv').css("height", $('body').height());
        $('html, body').css({ 'overflow': 'hidden', 'height': '100%' });
        //$('#loadingDiv').center();
        //$('#loadingDiv').css("height", document.body.clientWidth);
        $('#loadingDiv').show();
    })
    $(document).ajaxStop(function () {
        $('#loadingDiv').hide();
        $('html, body').removeAttr('style');
    });
});

function showLoadingDiv() {
    $('#loadingDiv').css("width", $('body').width());
    $('#loadingDiv').css("height", $('body').height());
    //$('#loadingDiv').center();
    //$('#loadingDiv').css("height", document.body.clientWidth);
    $('#loadingDiv').show();
}

function hideLoadingDiv() {
    $('#loadingDiv').hide();
}