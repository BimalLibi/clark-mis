/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport2And3 = (function ($) {
    var view = $('#table-list');
    var table;//= view.DataTable();  


    var onDocumentReady = function () {
        initEvent();
    },
        initEvent = function () {
            $('#truckmodelfamily').select2({
                placeholder: "Select Family",
                width: "100%",
                minimumResultsForSearch: -1
            });

            $('#severity').select2({
                placeholder: "Select Severity",
                width: "100%",
                minimumResultsForSearch: -1
            });

            $('#qualitymodel').select2({
                placeholder: "Select QA Question Set",
                width: "100%",
                minimumResultsForSearch: -1
            });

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
                var truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : "";
                if (truckmodelfamily === '' || truckmodelfamily === null) {
                    //swal(
                    //    '',
                    //    'Please select at least one severity.',
                    //    'warning'
                    //);
                    notification("Please select truck family.", 'warning');
                    return;
                }
                //var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
                //if (severity === '' || severity === null) { 
                //    //swal(
                //    //    '',
                //    //    'Please select at least one severity.',
                //    //    'warning'
                //    //);
                //    notification("Please select at least one severity.", 'warning');
                //    return;
                //}

                initUI();
            });

            $("#btnExport").on("click", function (e) {
                e.preventDefault();
                fnAndOnReportExport();
            });

            $("#btnResetSearchFilter").on("click", function (e) {
                e.preventDefault();
                fnClearAllFilter();
                //if (table) {
                //    table.destroy();
                //}
                $("#report-header-table").html("");
                $("#table-list tbody").html("");

                var foot = $('#table-list').find('tfoot');
                if (foot.length) {
                    foot.html('');
                }

                $('div.dataTables_scrollBody').hide();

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
            $("#categories").val("");
            $("#adjrootcause").val("");
            $("#qualitymodel").select2("val", "");

        },
        initUI = function () {
            if (table) {
                table.destroy();
            }
            $("#report-header-table").html("");
            $("#table-list tbody").html("");

            //var truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : "";
            //var categories = $("#categories").val();
            //var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
            //var qualitymodel = ($("#qualitymodel").val() != null || $("#qualitymodel").val() != undefined) ? $("#qualitymodel").val().join(',') : "";

            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            var truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : "";
            var categories = $("#categories").val();
            var adjRootCause = $("#adjrootcause").val();
            var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
            var qualitymodel = ($("#qualitymodel").val() != null || $("#qualitymodel").val() != undefined) ? $("#qualitymodel").val().join(',') : "";

            $.ajax({
                type: 'GET',
                url: '/QualityModuleReport/InitQualityModelReport2And3?modelFamily=' + truckmodelfamily + '&categories=' + categories + '&severity=' + severity + '&qualitymodel=' + qualitymodel + '&fromDate=' + fromDate + '&toDate=' + toDate + '&adjRootCause=' + adjRootCause,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                console.log('inital data => ', response)
                $("#report-header-table").html(response.config.HTMLTable);
                refreshGrid(response.config.DataTableColumns);
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                // notification(message, error);
                return false;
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
                fixedHeader: {
                    header: true,
                    footer: true
                },

                scrollY: '50vh',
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
                    "url": "/QualityModuleReport/GetQualityModelReport2And3",
                    "type": "POST",
                    "dataSrc": function (response) {
                        //let resultList = JSON.parse(response.aaData);
                        dataSrcList = JSON.parse(response.aaData);
                        console.log('GetQualityModelReport2And3 =>', response);
                       
                        return dataSrcList;
                    },
                    "data": function (aoData) {
                        aoData.fromDate = $('#fromDate').val();
                        aoData.toDate = $('#toDate').val();
                        aoData.truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : "";
                        aoData.categories = $("#categories").val();
                        aoData.adjRootCause = $("#adjrootcause").val();
                        aoData.severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
                        aoData.qualitymodel = ($("#qualitymodel").val() != null || $("#qualitymodel").val() != undefined) ? $("#qualitymodel").val().join(',') : "";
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
                },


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

            view.on('draw.dt', function () {

                setTimeout(
                    function () {
                        fn_RenderTFootTable(dataSrcList, dataTableColumn);
                    }, 1000);

            });
        },
        fnAndOnReportExport = function () {
            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            var truckModelFamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val() : ""
            var categories = $("#categories").val();
            var adjRootCause = $("#adjrootcause").val();
            var qualitymodel = ($("#qualitymodel").val() != null || $("#qualitymodel").val() != undefined) ? $("#qualitymodel").val().join(',') : "";

            var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : ""
            window.location.href = "/QualityModuleReport/ExportQualityModelReport2And3?fromDate=" + fromDate + "&toDate=" + toDate + "&truckmodelfamily=" + truckModelFamily + "&categories=" + categories + "&adjRootCause=" + adjRootCause + "&severity=" + severity + "&qualitymodel=" + qualitymodel;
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

    //Tfoot Summary 
    //fn_RenderTFootTable = function (dataList = [], dataTableColumn) {
    //    console.log(dataList);
    //    if (Array.isArray(dataList)) {

    //        var foot = $('#table-list').find('tfoot');
    //        if (!foot.length)
    //            foot = $('<tfoot>').appendTo("#table-list");

    //        if (dataList.length > 0) {

    //            var tfootRow = `<tr><td> </td>`;

    //            dataTableColumn.filter(x => x.mData != null).forEach(function (item, index, arr) {
    //                console.log("item: " + item.mData + " at index: " + index
    //                    //+ " in the array: " + arr
    //                );

    //                if (item.mData == 'Project' || item.mData == 'SerialNumber') {
    //                    var count = dataList.filter((element) => { return element[item.mData] != null }).length || 0
    //                    /* tfootRow += `<td>${item.title}-${count}</td>`;*/
    //                    tfootRow += `<td>${count}</td>`;
    //                }
    //                else {
    //                    var sum = dataList.reduce((accumulator, curr) => { return accumulator + curr[item.mData] }, 0)
    //                    tfootRow += `<td>${sum}</td>`;
    //                }


    //            });
    //            tfootRow += `</tr>`;

    //            foot.append($(tfootRow));
    //        }
    //        else {
    //            foot.remove();
    //        }

    //    }

    //};

    fn_RenderTFootTable = function (dataList = [], dataTableColumn) {
        //console.log(dataTableColumn);
        //console.log(dataList);
        if (Array.isArray(dataList)) {

            var foot = $('#table-list').find('tfoot');
            if (!foot.length) {
                foot = $('<tfoot>').appendTo("#table-list");
            }
            else {
                foot.html('');
            }


            if (dataList.length > 0) {

                var tfootRow = `<tr>`;

                dataTableColumn.forEach(function (item, index, arr) {
                    //console.log("item: " + item.mData + " at index: " + index
                    //    //+ " in the array: " + arr
                    //);

                    if (item.mData == 'Project') {
                        var count = dataList.filter((element) => { return element[item.mData] != null }).length || 0
                        /* tfootRow += `<td>${item.title}-${count}</td>`;*/
                        tfootRow += `<td>${count}</td>`;
                    }
                    else {

                        var isSumable = dataList
                            .filter((element) => { return element[item.mData] != null })
                            .reduce((acc, currentItem) => {
                                var currentValue = currentItem[item.mData];

                                if (currentValue != null) {
                                    return !isNaN(parseFloat(currentItem[item.mData])) && !isNaN(currentItem[item.mData]);
                                }


                            }, {});
                        if (typeof (isSumable) == 'boolean' && isSumable) {
                            var sum = dataList.reduce((accumulator, curr) => { return accumulator + curr[item.mData] }, 0)
                            tfootRow += `<td>${sum}</td>`;
                        }
                        else {
                            tfootRow += `<td></td>`;
                        }


                    }


                });
                tfootRow += `</tr>`;

                foot.append($(tfootRow));
            }


        }

    };




    return {
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.QualityModuleReport2And3.onDocumentReady);
