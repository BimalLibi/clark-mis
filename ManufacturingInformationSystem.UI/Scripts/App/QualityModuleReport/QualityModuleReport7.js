/// <reference path="../../jquery-2.1.1.min.js" />

/*const { debug } = require("console");*/


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport7 = (function ($) {
    var view = $('#table-list');
    var table;//= view.DataTable();      
    var tableDataArr = [];

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
        initEvent = function () {
            var fnSetQuestionDropdown = function () {
                $("#questions").select2('destroy');
                $("#questions").select2({
                    placeholder: "Select Question",
                });

                var qualitymoduleJson = $("#qualitymodel").val();
                var modelFamilyJson = $("#truckmodelfamily").val();
                var serverityData = $('#severity').val();
                var serverityJson = serverityData == null ? "" : serverityData.join(',');

                if (!qualitymoduleJson) {
                    qualitymoduleJson = "";
                }

                if (modelFamilyJson == null) {
                    modelFamilyJson = "";
                }

                $.ajax({
                    type: 'GET',
                    url: '/QualityModuleReport/GetQuestionsByReport7Filter?families=' + modelFamilyJson + '&severities=' + serverityJson + '&qualitymodules=' + qualitymoduleJson,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json"
                }).done(function (response) {
                    if (response && response.success) {
                        var options = "<option value='' selected>Select Question</option>";
                        $.each(response.questions, function (index, value) {
                            options += "<option value='" + value.Id + "' >" + value.Question + "</option>";
                        });

                        $("#questions").html(options);

                        $("#questions").select2('destroy');
                        $("#questions").select2({
                            placeholder: "Select Question",
                        });
                    }
                }).fail(function (err) {
                    var message = "Error occurred. Query cannot be processed.";
                    errorBox(message);
                    // notification(message, error);
                    return false;
                });
            }

            table = $('#example').DataTable({         
                responsive: false,
                searching: false,
                paging: false,
                data: tableDataArr,
                ajax: {
                    url: "/QualityModuleReport/GetQualityModelReport7",
                    type: "POST",
                    dataSrc: function (response) {
                        var dataSrcList = response.aaData;
                        return dataSrcList;
                    },
                    "data": function (aoData) {
                        aoData.fromDate = $('#fromDate').val();
                        aoData.toDate = $('#toDate').val();
                        aoData.questionIds = $("#questions").val();
                        aoData.isActive = $("#active").prop('checked');
                    }
                },
                language: {
                    emptyTable: "No data available in table"
                },
                columnDefs: [
                    {
                        targets: [0], orderable: false, data:'SN' 
                    },
                    { targets: [1], orderable: false, data: 'Project'},
                    { targets: [2], orderable: false, data: 'SerialNumber'},
                    { targets: [3], orderable: false, data: 'ProjectCloseDate' },
                    { targets: [4], orderable: false, data: 'TruckFamily'},
                    { targets: [5], orderable: false, data: 'QAPerson'},
                    { targets: [6], orderable: false, data: 'Comment'},
                ],
                fnDrawCallback: function (oSettings) {
                    $(oSettings.aoColumns[0].nTh).attr("class", "");

                },
                fnInfoCallback: function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                    $('.page-content').css('height', $('.page-container').height());
                },
                fnRowCallback: function (nRow, aData, iDisplayIndex) {
                    $("td:first", nRow).html(iDisplayIndex + 1);
                    return nRow;
                },
            });
            tableStyles();
            $('#qualitymodel').select2({
                placeholder: "Select Quality Module",
                width: "100%",
                minimumResultsForSearch: -1
            }).hide();

            $('#qualitymodel').on('select2:select', function (e) {
                fnSetQuestionDropdown();
            });

            $('#qualitymodel').on('select2:unselect', function (e) {
                fnSetQuestionDropdown();
            });          


            $('#truckmodelfamily').select2({
                placeholder: "Select Family",
                width: "100%",
                minimumResultsForSearch: -1
            });
            $("#truckmodelfamily").on("change", function (e) {
                e.preventDefault();
                fnSetQuestionDropdown();
            });

            $('#severity').select2({
                placeholder: "Select Severity",
                width: "100%",
                minimumResultsForSearch: -1
            });
            $("#severity").on("change", function (e) {
                e.preventDefault();
                fnSetQuestionDropdown();
            });

            $("#questions").select2({
                placeholder: "Select Question",
            }).hide();


            $(document).find("#toDate").datepicker({
                format: applicationConfig.datePickerFormat,
                autoclose: true
            });
            $(document).find("#fromDate").datepicker({
                format: applicationConfig.datePickerFormat,
                autoclose: true
            });

            $("#btnSearch").on("click", function (e) {
                e.preventDefault();

                var question = $('#questions').val();
                if (!question) {
                    notification("Please select Family and QA Question Set to populate Questions and then select a question.", 'warning');
                    return;
                }

                table.ajax.reload();
            });

            $("#btnExport").on("click", function (e) {
                e.preventDefault();
                fnAndOnReportExport();
            });

            $("#btnResetSearchFilter").on("click", function (e) {
                e.preventDefault();
                fnClearAllFilter();
                table.ajax.reload();
            });
        },
        fnClearAllFilter = function (e) {
            var d = new Date();
            $('#fromDate').val(window.moment(d).format("MM/DD/YYYY"));
            $('#toDate').val(window.moment(d).format("MM/DD/YYYY"));
            $("#truckmodelfamily").select2("val", "");
            $("#severity").select2("val", "");
            $("#qualitymodel").select2("val", "");
            $("#questions").select2("val", "");

        },
        initUI = function () {
            if (table) {
                table.destroy();
            }
        },
        tableStyles = function () {
            $('.dataTables_filter input').addClass("input-small");
            //$('.dataTables_filter input').parent().parent().parent().addClass("text-right");
            $('.dataTables_length select').addClass("select2-wrapper span12");
            $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
            $('.dataTables_length').parent().removeClass('col-sm-6');
            $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
            $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
        },
        fnAndOnReportExport = function () {
           
            var param = {
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val(),
                questionIds: $("#questions").val(),
            };
           
            var question = $('#questions').val();
            if (question == '') {
                notification("Please select Family and QA Question Set to populate Questions and then select a question.", 'warning');
                return;
            }

            window.location.href = "/QualityModuleReport/ExportQualityModelReport7?fromDate=" + param.fromDate + "&toDate=" + param.toDate + "&questionIds=" + param.questionIds;
        },
        notification = function (message, type) {
            if (type.toLowerCase() == "error") {
                $('#error-box .mb-content').empty();
                $('#error-box .mb-content').html(message);
                $('#error-box').addClass('open');
            } else if (type.toLowerCase() == "success") {
                $('#success-box .mb-content').empty();
                $('#success-box .mb-content').html(message);
                $('#success-box').addClass('open');
            } else if (type.toLowerCase() == "warning") {
                $('#warning-box-2 .mb-content').empty();
                $('#warning-box-2 .mb-content').html(message);
                $('#warning-box-2').addClass('open');
            } else if (type.toLowerCase() == "addsuccess") {
                $('#addsuccess-box .mb-content').empty();
                $('#addsuccess-box .mb-content').html(message);
                $('#addsuccess-box').addClass('open');

                $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
            }
        },
        errorBox = function (message) {
            $('#error-box .mb-content').empty();
            $('#error-box .mb-content').html(message);
            $('#error-box').addClass('open');
        },
        successBox = function (message) {
            $('#success-box .mb-content').empty();
            $('#success-box .mb-content').html(message);
            $('#success-box').addClass('open');
        },
        warningBox = function (message, param) {
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));

        };
    return {
        onDocumentReady: onDocumentReady
    };
}(jQuery));

jQuery(app.QualityModuleReport7.onDocumentReady);
