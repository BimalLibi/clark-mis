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
        $(document).find("#fromDateCategory").datepicker({
            format: applicationConfig.datePickerFormat,
            autoclose: true
        });
        $(document).find("#toDateCategory").datepicker({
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
        fnAndOnReportCommentLog();
        $("#btnSearch").on("click", function (e) {
            e.preventDefault();
            fnAndOnReport();
            fnShowReport();
        });
        $("#btnExport").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportExport();
        });
        $("#btnSearchCommentLog").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportCommentLog();
        });
        $(document).on("click", ".btnEditCommentLog", function (e) {
            e.preventDefault();
            fnEditCommentLog($(this).attr("data-id"), $(this).attr("data-comment"));
        });
        $("#btnExportCommentLog").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportCommentLogExport();
        });
    },


    fnEditCommentLog = function (id, comment) {
        //comment = 'test';
        swal({
            input: "textarea",
            text: "EDIT COMMENT LOG",
            showCancelButton: true,
            cancelButtonClass: 'btn-secondary waves-effect',
            confirmButtonClass: 'btn-warning',
            confirmButtonText: "Save",
            closeOnConfirm: false,
            inputValue: comment
        }).then(function () {
            $.ajax({
                type: 'GET',
                //url: '/EditCommentLog/EditCommentLog?ECRId=' + id + '&comments=' + $(".swal2-textarea").val(),
                url: '/AndonReport/EditCommentLog/',
                data: { id: id, comment: $(".swal2-textarea").val() },
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                fnAndOnReportCommentLog();
                message = response.data;

                buttonClass = response.success == true ? "btn-success" : "btn-danger";

                swal({
                    text: message,

                    showCancelButton: false,
                    confirmButtonClass: buttonClass,
                    confirmButtonText: 'Ok',
                    closeOnConfirm: response
                }).then(function (isConfirm) {
                    //if (response.success) {
                    //    window.location.href = "/ECRReview/Index";
                    //}

                });
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                swal({
                    text: message,

                    showCancelButton: true,
                    cancelButtonClass: 'btn-secondary waves-effect',
                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                });
                return false;
            });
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
                setTimeout(function () {
                    var isDataAvailable = $("#IsDataAvailable").val();
                    fnDisplayReportData(response.data.ReportData);
                    fnDisplayReportDataDurationBasis(response.data.ReportDataDurationBasis);
                    if (isDataAvailable == "False") {
                        $("#andonReportChart").addClass("hidden");
                        $("#andonReportChart1").addClass("hidden");
                    }
                    else {
                        $("#andonReportChart").removeClass("hidden");
                        $("#andonReportChart1").removeClass("hidden");
                    }
                }, 100);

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
    fnAndOnReportCommentLog = function () {
        var fromDate = $('#fromDateCategory').val();
        var toDate = $('#toDateCategory').val();
        var issueLevelId = $("#andonissuelevelCL").val();
        var categoryId = $("#category").val();
        $.ajax({
            type: 'GET',
            url: '/AndonReport/AndonReportCommentLog',
            data: { startDate: fromDate, endDate: toDate, issueLevel: issueLevelId, category: categoryId },
            success: function (data) {
                $("#AndOnCommentLogTable").html(data);
            }
        });
    },
    fnAndOnReportCommentLogExport = function () {
        var fromDate = $('#fromDateCategory').val();
        var toDate = $('#toDateCategory').val();
        var issueLevelId = $("#andonissuelevelCL").val();
        var categoryId = $("#category").val();
        window.location.href = "/AndonReport/ExportAndonReportCommentLog?startDate=" + fromDate + "&endDate=" + toDate + "&issueLevel=" + issueLevelId + "&category=" + categoryId;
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
                enabled: true
            },
            plotOptions: {
                series: {
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        format: '{point.y}'
                    }
                }
            },

            tooltip: {
                pointFormat: '<span style="color:{point.color}">{series.name}</span><br/>OCC: <b>{point.y}</b><br/>DownTime : {point.duration}'
            },

            series: reportData
        });
        $('#andonReportChart').highcharts().hasUserSize = false;
    },
    fnDisplayReportDataDurationBasis = function (reportData) {
        Highcharts.chart('andonReportChart1', {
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
                text: 'DownTime Report'
            },
            xAxis: {
                type: 'category'
                //type: 'Line'
            },
            yAxis: {
                title: {
                    text: 'Total DownTime (minutes)'
                }

            },
            legend: {
                enabled: true
            },
            plotOptions: {
                column: {
                    pointPadding: 0.2,
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        rotation: 270,
                        y: -20
                    }
                },
                series: {
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        format: '{point.y}'
                    }
                }
            },

            tooltip: {
                pointFormat: '<span style="color:{point.color}">{series.name}</span><br/>DownTime: <b>{point.y}</b><br/>OCC : {point.occurance}'
            },

            series: reportData
        });
        $('#andonReportChart1').highcharts().hasUserSize = false;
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
