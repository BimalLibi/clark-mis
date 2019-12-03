/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.andonreport = (function ($) {
    var view = $('#table-list-role');
    var $andOnCommentModal = $("#andon-comment-modal");
    var $adnOnCommentEditSave = $('#btn-edit-comment');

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
        $(document).on("click", ".tab-report", function (e) {
            e.preventDefault();
            if ($(this).attr("data-attr") == "CommentLogReport") {
                refreshGridCommentLog();
            }
        });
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
        $("#btnSearchCommentLog").on("click", function (e) {
            e.preventDefault();
            refreshGridCommentLog();
        });
        //$(document).on("click", ".btnEditCommentLog", function (e) {
        //    e.preventDefault();
        //    fnEditCommentLog($(this).attr("data-id"), $(this).attr("data-comment"));
        //});
        
        $(document).off("click", ".btnEditCommentLog");
        $(document).on("click", ".btnEditCommentLog", function(e) {
            e.preventDefault();
            $.when(fnGetComment($(this).attr("data-id")))
                .done(function (response) {
                    if (response) {
                        $andOnCommentModal.find(".modal-body").html("");
                        $andOnCommentModal.find(".modal-body").html(response);
                        $andOnCommentModal.modal({
                            backdrop: 'static'
                        });
                    }
                })
                .fail(function (err) {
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

        $adnOnCommentEditSave.off("click");
        $adnOnCommentEditSave.on("click", function (e) {
            e.preventDefault();
            var data = {
                Id: $(document).find("#Id").val(),
                AndOnIssueLevelId: $(document).find("#AndOnIssueLevel").val(),
                AndOnCategoryId: $(document).find("#AndOnCategory").val(),
                Comments: $(document).find("#Comments").val()
            };

            if (data.AndOnIssueLevelId === "") {
                var message = "Andon Issue level is required. <br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                swal({
                    html: message,
                    timer: 3000,
                    showConfirmButton: false
                });
                return;
            }
            
            if (data.AndOnCategoryId === "") {
                var message = "Andon Category is required. <br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                swal({
                    html: message,
                    timer: 3000,
                    showConfirmButton: false
                });
                return;
            }

            if (!data.Comments) {
                var message = "Andon Comment is required. <br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                swal({
                    html: message,
                    timer: 3000,
                    showConfirmButton: false
                });
                return;
            }

            fnEditAndOnComment(data);
        })


        $("#btnExportCommentLog").on("click", function (e) {
            e.preventDefault();
            fnAndOnReportCommentLogExport();
        });
        $("#btnSearchCommentLog").trigger("click");
    },

    fnEditAndOnComment = function (data) {
        var url = "/AndonReport/EditAndonComment";
        $.post(url, data)
            .done(function (response) {
                refreshGridCommentLog();
                
                if (response.success) {
                    $andOnCommentModal.find(".modal-body").html("");
                    $andOnCommentModal.modal("hide");
                }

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
            })
            .fail(function(err) {
                var message = "Error occurred. Query cannot be processed.";
                swal({
                    text: message,
                    showCancelButton: true,
                    cancelButtonClass: 'btn-secondary waves-effect',
                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                });
                return false;
            });
    },

    fnGetComment = function(id) {
        if (id == "") {
            return;
        }
        var $deferred = $.Deferred();
        var url = "/AndonReport/GetAndonComment";
        var data = { id: id };
        $.get(url, data)
            .done(function (response) {
                $deferred.resolve(response);
            }).fail(function(err){
                $deferred.reject(err);
            });
        return $deferred.promise();
    },

    fnEditCommentLog = function (id, comment) {
        //comment = 'test';
        if (comment == " null") {
            comment = "";
        }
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
                // fnAndOnReportCommentLog();
                refreshGridCommentLog();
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
        if (fromDate == '' || toDate == '') {
            swal(
                '',
                 'Please select From Date and To Date.',
                 'warning'
               );
            return;
        }
        $.ajax({
            type: 'GET',
            url: '/AndonReport/AndonReportChartData',
            data: { "startDate": fromDate, "endDate": toDate, "issueLevelId": issueLevelId }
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
    refreshGridCommentLog = function () {
        var fromDate = $('#fromDateCategory').val();
        var toDate = $('#toDateCategory').val();
        var issueLevelId = $("#andonissuelevelCL").val();
        var categoryId = $("#category").val();
        if (fromDate == '' || toDate == '') {
            swal(
                '',
                 'Please select From Date and To Date.',
                 'warning'
               );
            return;
        }
        //$('#table-list-commentlog').css({ visibility: 'collapse' });
        var table = $("#table-list-commentlog").DataTable({
            "dom": '<lf<"table-responsive"t>ip>',
            "responsive": {
                details: {
                    display: $.fn.dataTable.Responsive.display.childRowImmediate,
                    type: ''
                }
            },
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            //"deferLoading": 0,
            "searching": false,
            "responsive": true,
            "destroy": true,
            "bServerSide": true,
            "order": [[2, "desc"]],
            "sAjaxSource": "/AndonReport/AndonReportCommentLog",
            "fnServerParams": function (aoData) {
                aoData.push({ "name": "fromDate", "value": fromDate });
                aoData.push({ "name": "toDate", "value": toDate });
                aoData.push({ "name": "issueLevelId", "value": issueLevelId });
                aoData.push({ "name": "categoryId", "value": categoryId });

            },
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'AndOnStation',
                    "bSearchable": false,
                    "bSortable": true,
                    "aTargets": [1]
                },
                {
                    "mData": 'IssueStartTimeString',
                    "bSearchable": false,
                    "bSortable": true,
                    "aTargets": [2]
                },

                {
                    "mData": 'Duartion',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [3]
                },
                {
                    "mData": 'ResponseTime',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [4]
                },
                {
                    "mData": 'AndOnCategory',
                    "bSearchable": false,
                    "bSortable": true,
                    "aTargets": [5]
                },
                {
                    "mData": 'AndOnIssueLevel',
                    "bSearchable": false,
                    "bSortable": true,
                    "aTargets": [6]
                },
                {
                     "mData": 'Comments',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [7]
                },
                {
                    "mData": 'Id',
                    "aTargets": [8],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var buttons = '';
                        if (full.IsEditable) {
                            buttons = '<button class="btn btn-primary no-border btnEditCommentLog"  data-id="' + data + '" data-comment=" ' + full.Comments + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';// +
                        }
                        //var button = '<button class="btn btn-primary no-border btnEditCommentLog"  data-id="' + data + '" hidden="' + full.IsEdiable + '" data-comment=" ' + full.Comments + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';// +
                        //button += '<button class="btn btn-success no-border btnUserCreatePasscode" data-moduleId="' + data + '" title="Generate Passcode"><i class="fa fa-pencil"></i>&nbsp Generate Passcode</button> ';
                        //button += '<button class="btn btn-success no-border btnUserSetPasscode" data-moduleId="' + data + '" title="Set Passcode"><i class="fa fa-pencil"></i>&nbsp Set Passcode</button> ';
                        return buttons;
                    }
                }
            ],
            "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                $('.page-content').css('height', $('.page-container').height());
            },
            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

            },
            "oLanguage": {
                "sLengthMenu": "_MENU_ ",
                "oLanguage": { "search": "" },
                "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
            },
            "createdRow": function (row, data, index) {
                var pageInfo = table.page.info();
                $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
            }
        });
        $('.dataTables_filter input[type="search"]').attr('placeholder', 'Search').html("<i class='fa fa-search'></i>");
        table.on('search.dt', function () {
            var regex = /\<(.*?)/;
            var searchValue = table.search();
            if (regex.test(searchValue)) {
                $('.dataTables_filter input[type="search"]').val("");
                notification("Search parameter invalid, cannot search data enclosed by < >", 'error');
                table.search("");
            }
        });
        //tableStyles();
    },
    //fnAndOnReportCommentLog = function () {
    //    var fromDate = $('#fromDateCategory').val();
    //    var toDate = $('#toDateCategory').val();
    //    var issueLevelId = $("#andonissuelevelCL").val();
    //    var categoryId = $("#category").val();
    //    $.ajax({
    //        type: 'GET',
    //        url: '/AndonReport/AndonReportCommentLog',
    //        data: { startDate: fromDate, endDate: toDate, issueLevel: issueLevelId, category: categoryId },
    //        success: function (data) {
    //            $("#AndOnCommentLogTable").html(data);
    //        }
    //    });
    //},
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
                text: 'Occurrence Report'
            },
            xAxis: {
                type: 'category'
                //type: 'Line'
            },
            yAxis: {
                title: {
                    text: 'Total number of occurrence'
                }

            },
            legend: {
                enabled: true
            },
            plotOptions: {
                column: {
                    stacking: 'normal',
                    pointPadding: 0.2,
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        color: (Highcharts.theme && Highcharts.theme.dataLabelsColor) || 'white'
                    }
                },
                series: {
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        //format: '{point.y}',
                        formatter: function () {
                            var val = this.y;
                            if (val <= 0) {
                                return '';
                            }
                            return val;
                        },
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
                text: 'Downtime Report'
            },
            xAxis: {
                type: 'category'
                //type: 'Line'
            },
            yAxis: {
                title: {
                    text: 'Total Downtime (minutes)'
                }

            },
            legend: {
                enabled: true
            },
            plotOptions: {
                column: {
                    stacking: 'normal',
                    // pointPadding: 0.2,
                    // borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        //rotation: 270,
                        //y: -20,
                        color: (Highcharts.theme && Highcharts.theme.dataLabelsColor) || 'white'
                    }
                },
                series: {
                    borderWidth: 0,
                    dataLabels: {
                        enabled: true,
                        //format: '{point.y}'
                        formatter: function () {
                            var val = this.y;
                            if (val <= 0) {
                                return '';
                            }
                            return val;
                        },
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
        var issueLevel = $("#andonissuelevel").val();
        if (fromDate == '' || toDate == '') {
            swal(
                '',
                 'Please select From Date and To Date.',
                 'warning'
               );
            return;
        }
        $.ajax({
            type: 'GET',
            url: '/AndonReport/GetAllReportData',
            data: { "startDate": fromDate, "endDate": toDate, "issueLevelId": issueLevel },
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
