/// <reference path="../Scripts/jquery-1.10.2.js" />
/// <reference path="../Scripts/jquery.signalR-2.1.1.js" />

/*!
    ASP.NET SignalR Stock Ticker Sample
*/

// Crockford's supplant method (poor man's templating)
if (!String.prototype.supplant) {
    String.prototype.supplant = function (o) {
        return this.replace(/{([^{}]*)}/g,
            function (a, b) {
                var r = o[b];
                return typeof r === 'string' || typeof r === 'number' ? r : a;
            }
        );
    };
}

// A simple background color flash effect that uses jQuery Color plugin
jQuery.fn.flash = function (color, duration) {
    var current = this.css('backgroundColor');
    this.animate({ backgroundColor: 'rgb(' + color + ')' }, duration / 2)
        .animate({ backgroundColor: current }, duration / 2);
};

$(function () {
    var ticker = $.connection.messageNotification; // the generated client-side hub proxy
    // Add client-side hub methods that the server will call
    $.extend(ticker.client, {
        updateVelocityIndexNotification: function (message, notificationLogId,sender,sendDate,senderName,sourceType) {
           
            var html = '<div class="msg notification-messages info" data-notificationLogId="' + notificationLogId + '" >' +
                '<div class="message-wrapper">' +
                '<div class="heading">' +
                senderName +'<small>-'+sourceType+'</small>'+
                '</div>' +
                '<div class="description">' +
                '<a  data-id="' +notificationLogId + '" id="btn-view-notification">'+message+'</a>' +
                '</div>' +
                '<div class="pull-left">' +
                  sendDate+
                 //'<a style="margin-right:1em" href="/Backend/Notification/ViewNotificationDetails/'+notificationLogId+'">View</a>sendDate' +
                ' </div>' +
                '</div>' +
                '<div class="clearfix"></div>' +
                '</div>';

            //console.log(html);
            var divWithWidth = $(document).find('#notification-list #msgList div.msg');
            $(document).find('#notification-list #msgList').prepend(html);

            //if (divWithWidth.length > 0) {
            //    $(document).find('#notification-list #msgList').prepend(html);
            //} else {
            //    html += '<div class="notification-message info">' +
            //        '<div class="message-wrapper">' +
            //        '<a href="/backend/notification/GetAllNotificationView" id="btn-showAll" class="btn btn-default">Show All</a>' +
            //        '</div>' +
            //        '</div>';
              
            //    var a = '<div id="msgList" style="width:300px" data-counter="0">' + html + '</div>';
            //    $(document).find('#notification-list #msgList').append(a);

            //}
            if ($(document).find('#notification-list #msgList div.msg').length > 5) {
                $(document).find('#notification-list #msgList div.msg:last').remove();
            };
            //setTimeout(function() {
            //    if (divWithWidth.length > 5) {

            //        
            //    };
            //}, 2000);
       
            var counter = $(document).find('#counter').text();
            if (!counter) {
                counter = 1;
            } else {
                counter = parseInt(counter) + 1;
            }
            $(document).find('#notification-list #msgList').attr('data-counter', counter);
            $(document).find('#counter').text(counter);
        }
    });

    $.connection.hub.start();
});