/// <reference path="../../jquery-2.1.1.min.js" />

/*const { debug } = require("console");*/


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport1 = (function ($) {
    var view = $('#table-list');
    var table;//= view.DataTable();      
    var tableDataArr = [];

    var onDocumentReady = function () {
        initEvent();
        initUI();

    },
        initEvent = function () {
            
            $('#example')
                .addClass('nowrap')
                .dataTable({
                    responsive: false,
                    searching: false,
                    paging: false,
                    data: tableDataArr,
                    //ajax: {
                    //    url: "/QualityModuleReport/GetQualityModelReport7",
                    //    type: "POST",
                    //    dataSrc: function (response) {

                    //        console.log('GetQualityModelReport7 =>', response);

                    //        dataSrcList = JSON.parse(response.aaData);
                           

                    //        return dataSrcList;
                    //    },
                    //    "data": function (aoData) {
                    //        if ($("#questions").val() == '') {
                    //            return;
                    //        }
                    //        aoData.fromDate = $('#fromDate').val();
                    //        aoData.toDate = $('#toDate').val();
                    //        aoData.questionIds = $("#questions").val() != '' ? $("#questions").val().join(',') : "";
                           
                    //    },
                    //    /*"aoColumnDefs": dataTableColumn*/
                    //},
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
                        debugger;
                        $('.page-content').css('height', $('.page-container').height());
                    },
                    fnRowCallback: function (nRow, aData, iDisplayIndex) {
                        $("td:first", nRow).html(iDisplayIndex + 1);
                        return nRow;
                    },

                });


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



            fnSetQuestionDropdown = function () {

                // $("#questions").html("<option  value='' selected>Select Question</option>");
                $("#questions").select2('destroy');
                $("#questions").select2({
                    placeholder: "Select Question",
                });


                var qualitymoduleJson = $("#qualitymodel").val();
                var modelFamilyJson = $("#truckmodelfamily").val();
                var serverityData = $('#severity').val();
                var serverityJson = serverityData == null ? "" : serverityData.join(',');

                $.ajax({
                    type: 'GET',
                    url: '/QualityModuleReport/GetQuestionsByReport7Filter?families=' + modelFamilyJson + '&severities=' + serverityJson + '&qualitymodules=' + qualitymoduleJson,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json"
                }).done(function (response) {
                    //set question options 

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
                    notification("Please select at least one Question.", 'warning');
                    return;
                }

                //table.ajax.reload();
                CallDataAccordingToQuestion();
                /*fn_RenderTFootTable(dataSrcList);*/
            });

            $("#btnExport").on("click", function (e) {
                e.preventDefault();
                fnAndOnReportExport();
            });

            $("#btnResetSearchFilter").on("click", function (e) {
                e.preventDefault();
                fnClearAllFilter();
                table.ajax.reload();

                var foot = $('#table-list').find('tfoot');
                if (foot.length) {
                    foot.destroy();
                }
            });
            //$("#btnExport").on("click", function (e) {
            //    e.preventDefault();
            //    fnAndOnReportExport();
            //});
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
            $("#report-header-table").html("");
            $("#table-list tbody").html("");

            var questions = $("#questions").val();
            refreshGrid_Client();


            //if (!questions || questions == null || questions == undefined || questions == "") {
            //    swal(
            //        '',
            //        'Please select all fileds.',
            //        'warning'
            //    );
            //    return;
            //}

            //$.ajax({
            //    type: 'GET',
            //    url: '/QualityModuleReport/InitQualityModelReport7',
            //    contentType: "application/json; charset=utf-8",
            //    dataType: "json"
            //})
            //    .done(function (response) {
            //        $("#report-header-table").html(response.config.HTMLTable);

            //        refreshGrid(response.config.DataTableColumns);
            //    })
            //    .fail(function (err) {
            //        var message = "Error occurred. Query cannot be processed.";
            //        errorBox(message);
            //        // notification(message, error);
            //        return false;
            //    });
        },
        refreshGrid_Client = function () {
            
            //var data = [{ SN: "1", Project: "a", SerialNumber: "b", ProjectClosedDate: "c", TruckFamily: "d", QAPerson: "e", Comment:"f"}]
            //tableDataArr = data;

            //var table = $("#example").DataTable();
            //table.clear().rows.add(tableDataArr).draw()

        },
        CallDataAccordingToQuestion = function () {

            var param = {
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val(),
                questionIds: $("#questions").val(),
            };

            $.ajax({
                url: "/QualityModuleReport/GetQualityModelReport7",
                type: "POST",
                async: true,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify(param),
                beforeSend: function (jqXHR) {
                    //debugger;
                    // $('#loadingDiv').show();
                },
                success: function (data, textStatus, jqXHR) {                    
                    console.log(data);

                    if (data.success) {
                        
                        tableDataArr = data.aaData;

                        var table = $("#example").DataTable();
                        table.clear().rows.add(tableDataArr).draw()

                    }
                    else {
                        errorBox(data.message);
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    errorBox(errorThrown);
                },
                complete: function () {

                }
            });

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
        refreshGrid = function (dataTableColumn) {
            console.log('dataTableColumn => ', dataTableColumn);
            var dataSrcList = [];

            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            if (fromDate === '' || toDate === '') {
                //swal(
                //    '',
                //    'Please select From Date and To Date.',
                //    'warning'
                //);
                notification("Please select From Date and To Date.", 'warning');
                return;
            }



            table = view.DataTable({
                "responsive": false,
                "deferRender": true,
                "orderSequence": ["desc"],
                "bProcessing": false,
                "sPagination": false,
                "bAutoWidth": false,
                "searching": false,
                "bDestroy": true,
                "bServerSide": true,
                "scrollX": true,
                "paging": false,
                "ajax": {
                    "url": "/QualityModuleReport/GetQualityModelReport7",
                    "type": "POST",
                    "data": function (aoData) {
                        aoData.fromDate = $('#fromDate').val();
                        aoData.toDate = $('#toDate').val();
                        //aoData.truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : "";
                        //aoData.severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
                        //// aoData.qualityModuleIds = ($("#qualitymodel").val() != null || $("#qualitymodel").val() != undefined) ? $("#qualitymodel").val() : "";
                        aoData.questions = $("#questions").val();
                    },
                    "dataSrc": function (response) {
                        let resultList = JSON.parse(response.aaData);
                        console.log(resultList);
                        dataSrcList = JSON.parse(response.aaData);
                        return resultList;
                    },

                    "aoColumnDefs": dataTableColumn
                },
                "pagingType": "simple_numbers",
                "aoColumnDefs": dataTableColumn,

                "fnDrawCallback": function (oSettings) {
                    $(oSettings.aoColumns[0].nTh).attr("class", "");
                },
                "fnHeaderCallback": function (thead, data, start, end, display) {
                    //jQuery(thead).find('th').eq(0).css('width', '5px');
                },
                "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
                    $('.page-content').css('height', $('.page-container').height());
                },
                "oLanguage": {
                    "sLengthMenu": "_MENU_ ",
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
            tableStyles();

        },
        fnAndOnReportExport = function () {
           
            var param = {
                fromDate: $('#fromDate').val(),
                toDate: $('#toDate').val(),
                questionIds: $("#questions").val(),
            };
           
            var question = $('#questions').val();
            if (question == '') {
                notification("Please select at least one Question.", 'warning');
                return;
            }

            window.location.href = "/QualityModuleReport/ExportQualityModelReport7?fromDate=" + param.fromDate + "&toDate=" + param.toDate + "&questionIds=" + param.questionIds;
        },
        //notification = function (message, type) {
        //    var notify = noty({
        //        text: message,
        //        layout: 'topCenter',
        //        type: type
        //    });
        //    notify.setTimeout(2000);
        //},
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

jQuery(app.QualityModuleReport1.onDocumentReady);
