/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.andonreport = (function ($) {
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
    },
    initUI = function () {
        fnAndOnReport();
        fnShowReport();
        $("#btnSearch").on("click", function (e) {
            e.preventDefault();
            fnAndOnReport();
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
        console.log(reportData);
        Highcharts.chart('andonReportChart', {
            chart: {
                type: 'column'
            },
            title: {
                text: 'Andon Report'
            },
            xAxis: {
                type: 'Line'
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
                        format: '{point.y:.1f}%'
                    }
                }
            },

            tooltip: {
                headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.2f}%</b> of total<br/>'
            },

            series: [{
                name: 'Brands',
                colorByPoint: true,
                data: reportData
            }]
        });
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
        var issueLevelId = $("#andonissuelevel").val();
        console.log(issueLevelId);
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "startDate": fromDate, "endDate": toDate, "issueLevelId": issueLevelId },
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
