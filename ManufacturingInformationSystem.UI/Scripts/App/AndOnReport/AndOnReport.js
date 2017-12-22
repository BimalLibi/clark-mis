/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.andonreport = (function ($) {

    $(window).resize(function () {
        //setTimeout(function () {
        //    $('#andonReportChart').highcharts().reflow();
        //    console.log("this");
        //}, 1000);
        // $('#andonReportChart').highcharts().setSize(900, 400);
    });
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).find("#toDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        $(document).find("#fromDate").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        
        //$("#test").scroll(function () {
        //    console.log("here");
        //    var scroll = $(window).scrollTop();
        //    if (scroll >= 145) {
        //        $('.report-tab .panel-heading.shadow-header').addClass('fixed-top');
        //    } else {
        //        $('.report-tab .panel-heading.shadow-header').removeClass('fixed-top');
        //    }
        //});
    },
    initUI = function () {
        fnAndOnReport();
        fnShowReport();
        $("#btnSearch").on("click", function (e) {
            e.preventDefault();
            fnAndOnReport();
            fnShowReport();
        });
        $("#btnExport").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportExport();
        });
    },
    fnAndOnReportExport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var issueLevelId = $("#andonissuelevel").val();
        window.location.href = "/AndonReport/ExportReportData?startDate=" + fromDate + "&endDate=" + toDate + "&issueLevelId=" + issueLevelId;
    },
    fnShowReport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        var issueLevelId = $("#andonissuelevel").val();
        $.ajax({
            type: 'GET',
            url: '/AndonReport/AndonReportChartData',
            data: { startDate: fromDate, endDate: toDate, issueLevel: issueLevelId }
        }).done(function (response) {
            if (response.success) {
                fnDisplayReportData(response.data.ReportData);
            } else {
                $('#message-box-warning .mb-content').find('p').html('Access denied.');
                $('#message-box-warning').toggleClass("open");
                return false;
            }
        }).fail(function (response) {
            var message = "";

            if (response.status == 530) {
                message = "User access denied.";
            } else {
                message = "Error occurred. Query cannot be processed.";
            }

            $('#message-box-danger .mb-content').find('p').html(message);
            $('#message-box-danger').toggleClass("open");
            return false;
        });
    },
    fnDisplayReportData = function (reportData) {
        Highcharts.chart('andonReportChart', {
            chart: {
                // width: '100%',
                type: 'column',
                spacingBottom: 50,
                spacingTop: 50,
                spacingLeft: 30,
                spacingRight: 30,
                style: {
                    fontFamily: '"Roboto", sans-serif'
                }
            },
            title: {
                text: 'Occurance Report'
            },
            xAxis: {
                type: 'category'
                //type: 'Line'
            },
            yAxis: {
                title: {
                    text: 'Total number of occurance'
                }

            },
            legend: {
                enabled: false
            },
            plotOptions: {
                series: {
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        format: 'OCC : {point.y}<br/> DownTime : {point.duration}'
                    }
                }
            },

            tooltip: {
                pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y}</b>'
            },

            series: [{
                name: 'Lines',
                colorByPoint: true,
                data: reportData
            }]
        });
        $('#andonReportChart').highcharts().hasUserSize = false;
        //$("#andonReportChart").highcharts({
        //    chart: {
        //        type: 'column'
        //    },
        //    title: {
        //        text: ' '
        //    },
        //    credits: {
        //        enabled: false
        //    },
        //    xAxis: {
        //        type: 'category'
        //    },
        //    yAxis: {
        //        min: 0,
        //        max: (10),
        //        title: {
        //            text: ' '
        //        }
        //    },
        //    tooltip: {
        //        pointFormat: '{point.y}'
        //    },
        //    legend: {
        //        enabled: false,
        //        labelFormatter: function () {
        //            return '<div class="' + this.name + '-arrow"></div><span style="font-family: \'Advent Pro\', sans-serif; font-size:12px">' + this.name + '</span><span style="font-size:12px; color:#ababaa"> : $' + this.options.total + '</span>';
        //        }

        //    },
        //    exporting: { enabled: false },
        //    series: [{
        //        colorByPoint: true,
        //        data: reportData
        //    }]
        //});
    },
    fnAndOnReport = function () {
        var fromDate = $('#fromDate').val();
        var toDate = $('#toDate').val();
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "startDate": fromDate, "endDate": toDate },
            success: function (data) {
                $("#AndOnReportTable").html(data);
            }
        });
    }
    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.andonreport.onDocumentReady);
