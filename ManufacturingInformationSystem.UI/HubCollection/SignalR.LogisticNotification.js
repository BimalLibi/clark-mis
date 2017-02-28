/// <reference path="../Scripts/jquery-1.10.2.js" />
/// <reference path="../Scripts/jquery.signalR-2.1.1.js" />

$(function () {

    var logistic = $.connection.logisticNotification,
        $listNotification = $("#listNotification");

    //function init() {
    //    return logistic.server.getAllNotifications().done(function (notifications) {
    //        console.log(notifications);
    //        $.each(notifications, function (index, item) {
    //            var lis = "";
    //            lis += "<li>" +
    //                "<a href='" + item.NotificationUrl + "' class='noticebar-item'>" +
    //                "<span class='noticebar-item-image'>" +
    //                "<i class='fa fa-cloud-upload text-success'></i>" +
    //                "</span>" +
    //                "<span class='noticebar-item-body'>" +
    //                "<strong class='noticebar-item-title notificationTitle'>" + item.notificationTitle + "</strong>" +
    //                "<span class='noticebar-item-text notificationText'>" + item.NotificationText + "</span>" +
    //                "<span class='noticebar-item-time notificationDateTime'>" + item.NotificationDateTime +
    //                "<i class='fa fa-clock-o'></i>" +
    //                "</span>" +
    //                "</span>" +
    //                "</a>" +
    //                "</li>";
    //            $listNotification.find("li").after(lis);
    //        });
    //    });
    //}

    // Add client-side hub methods that the server will call
    $.extend(logistic.client, {
        showLogisticNotification: function (notificationUrl, notificationTitle, notificationText, notificationDateTime) {
            var lis = "";
            lis += "<li>" +
                "<a href='" + notificationUrl + "' class='noticebar-item'>" +
                "<span class='noticebar-item-image'>" +
                "<i class='fa fa-cloud-upload text-success'></i>" +
                "</span>" +
                "<span class='noticebar-item-body'>" +
                "<strong class='noticebar-item-title notificationTitle'>" + notificationTitle + "</strong>" +
                "<span class='noticebar-item-text notificationText'>" + notificationText + "</span>" +
                "<span class='noticebar-item-time notificationDateTime'>" + notificationDateTime +
                "<i class='fa fa-clock-o'></i>" +
                "</span>" +
                "</span>" +
                "</a>" +
                "</li>";
            $listNotification.find("li").after(lis);
        },

        //logisticReset: function () {
        //    return init();
        //}
    });

    // Start the connection
    $.connection.hub.start();
    //.then(init);
});
