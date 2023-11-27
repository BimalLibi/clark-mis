/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport4 = (function ($) {
    var view = $('#table-list');
    var table;//= view.DataTable();  

    var onDocumentReady = function () {
        initEvent();
    },
        initEvent = function () {
            $('#qualityModule').select2({
                placeholder: "Select Quality Module",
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

            $("#modelFamily").on("change", function (e) {
                e.preventDefault();
                fnSetQuestionDropdown();
            });

            $('#qualityModule').on('select2:select', function (e) {
                fnSetQuestionDropdown();
            });
            $('#qualityModule').on('select2:unselect', function (e) {
                fnSetQuestionDropdown();
            });

            $("#btnSearch").on("click", function (e) {
                e.preventDefault();

                var question = $("#questions").val();
                if (question === '' || question === null || !question) {
                    //swal(
                    //    '',
                    //    'Please select all fields.',
                    //    'warning'
                    //);
                    notification('Please select Family and Quality Module to populate Questions and then select a question.', 'warning');
                    return;
                }

                initUI();
            });

            $("#btnExport").on("click", function (e) {
                e.preventDefault();
                var questions = $("#questions").val();

                if (!questions || questions == null || questions == undefined || questions == "") {
                    swal(
                        '',
                        'Please select all fileds.',
                        'warning'
                    );
                    return;
                }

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
        fnSetQuestionDropdown = function () {

            $("#questions").html("<option  value='' selected>Select Question</option>");

            var qualityModule = ($("#qualityModule").val() != null || $("#qualityModule").val() != undefined) ? $("#qualityModule").val().join(',') : "";
            var modelFamily = $("#modelFamily").val();
            if (qualityModule === '' || qualityModule === null || !qualityModule || modelFamily === '' || modelFamily === null || !modelFamily) {
                return;
            }

            $.ajax({
                type: 'GET',
                url: '/QualityModuleReport/GetQuestionsByQualityModuleAndModelFamily?qualityModule=' + qualityModule + "&modelFamily=" + modelFamily,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                //set question options 
                if (response && response.success) {
                    var questions = response.data;
                    var options = "<option value='' selected>Select Question</option>";
                    $.each(questions, function (index, value) {
                        options += "<option value='" + value.Id + "' >" + value.Question + "</option>";
                    });

                    $("#questions").html(options);
                }


            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                // notification(message, error);
                return false;
            });
        }
    fnClearAllFilter = function (e) {
        var d = new Date();
        $('#fromDate').val(window.moment(d).format("MM/DD/YYYY"));
        $('#toDate').val(window.moment(d).format("MM/DD/YYYY"));
        $("#modelFamily").val("");
        $("#qualityModule").select2("val", "");
        $("#questions").val("");
    },
        initUI = function () {
            if (table) {
                table.destroy();
            }
            $("#report-header-table").html("");
            $("#table-list tbody").html("");

            var questions = $("#questions").val();

            if (!questions || questions == null || questions == undefined || questions == "") {
                swal(
                    '',
                    'Please select all fileds.',
                    'warning'
                );
                return;
            }

            $.ajax({
                type: 'GET',
                url: '/QualityModuleReport/InitQualityModelReport4?questions=' + questions,
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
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
                swal(
                    '',
                    'Please select From Date and To Date.',
                    'warning'
                );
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
                    "url": "/QualityModuleReport/GetQualityModelReport4",
                    "type": "POST",
                    "dataSrc": function (response) {
                        //let resultList = JSON.parse(response.aaData); 
                        //return resultList;
                        dataSrcList = JSON.parse(response.aaData);
                        return dataSrcList;
                    },
                    "data": function (aoData) {
                        aoData.fromDate = $('#fromDate').val();
                        aoData.toDate = $('#toDate').val();
                        aoData.modelFamily = $("#modelFamily").val();
                        aoData.qualityModuleIds = ($("#qualityModule").val() != null || $("#qualityModule").val() != undefined) ? $("#qualityModule").val().join(',') : "";
                        aoData.questions = $("#questions").val();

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

            view.on('draw.dt', function () {
                setTimeout(
                    function () {
                        //do something special                        
                        fn_RenderTFootTable(dataSrcList, dataTableColumn);
                    }, 1000);
            });

        },
        fnAndOnReportExport = function () {
            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            var modelFamily = $("#modelFamily").val();
            var qualityModuleIds = ($("#qualityModule").val() != null || $("#qualityModule").val() != undefined) ? $("#qualityModule").val().join(',') : "";
            var questions = $("#questions").val();

            window.location.href = "/QualityModuleReport/ExportQualityModelReport4?fromDate=" + fromDate + "&toDate=" + toDate + "&modelFamily=" + modelFamily + "&qualityModuleIds=" + qualityModuleIds + "&questions=" + questions;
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
    //fn_RenderTFootTable = function (dataList = []) {
    //    debugger;
    //    console.log(dataList);
    //    if (Array.isArray(dataList)) {

    //        var foot = $('#table-list').find('tfoot');
    //        if (!foot.length)
    //            foot = $('<tfoot>').appendTo("#table-list");

    //        if (dataList.length > 0) {

    //            var sum_Station1 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Station1'] }, 0);
    //            var sum_Station2 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Station2'] }, 0);
    //            var sum_Station3 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Station3'] }, 0);
    //            var sum_Station4 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Station4'] }, 0);
    //            var sum_Station5 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Station5'] }, 0);

    //            var sum_SubStation1 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Substation1'] }, 0);
    //            var sum_SubStation2 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Substation2'] }, 0);
    //            var sum_SubStation3 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Substation3'] }, 0);
    //            var sum_SubStation4 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Substation4'] }, 0);
    //            var sum_SubStation5 = dataList.reduce((accumulator, curr) => { return accumulator + curr['Substation5'] }, 0);


    //            const count_Project = dataList.filter((item) => { return item['Project'] != null }).length || 0;
    //            const count_SearialNumber = dataList.filter((item) => { return item['SerialNumber'] != null }).length || 0;
    //            const count_PassFail = dataList.filter((item) => { return item['PassFail'] != null }).length || 0;
    //            const Count_Comments = dataList.filter((item) => { return item['Comments'] != null }).length || 0;


    //            var tfootRow = `<tr><td> </td>
    //                            <td>${count_Project}</td>
    //                            <td>${count_SearialNumber}</td>                                
    //                            <td>${count_PassFail}</td>
    //                            <td>${Count_Comments}</td>

    //                            <td>${sum_Station1}</td>
    //                            <td>${sum_Station2}</td>
    //                            <td>${sum_Station3}</td>
    //                            <td>${sum_Station4}</td>
    //                            <td>${sum_Station5}</td>

    //                            <td>${sum_SubStation1}</td>
    //                            <td>${sum_SubStation2}</td>
    //                            <td>${sum_SubStation3}</td>
    //                            <td>${sum_SubStation4}</td>
    //                            <td>${sum_SubStation5}</td>

    //                        </tr>`;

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
            console.clear();
            console.log(dataList);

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

                        //console.log('propertyNames =>',Object.getOwnPropertyNames(item));

                        //if number is found 
                        //var filteredSumableList = dataList.filter(x => x[item.mData]);
                        //console.log(`${item.mData} => `, filteredSumableList);

                        //var filteredSumableList = dataList
                        //    .filter((x) => {
                        //        //var propertyList = Object.getOwnPropertyNames(x);
                        //        //console.log(propertyList, item.mData);
                        //        console.log('x =>', x);
                        //        console.log(`x[${item.mData}] =>`, x[item.mData]);

                        //        return x[item.mData] == null || x[item.mData] ;
                        //    })
                        //   ;

                        //console.log(`List for ${item.mData}  => `, filteredSumableList);
                        //console.log(`================================================== `);




                        var isSumable = dataList
                            .filter((element) => { return element[item.mData] != null })
                            .reduce((acc, currentItem) => {                                
                                var currentValue = currentItem[item.mData];
                                console.log(currentValue);

                                if (currentValue != null) {
                                    return !isNaN(parseFloat(currentItem[item.mData])) && !isNaN(currentItem[item.mData]);
                                }

                               
                            }, {});
                        if (typeof (isSumable) == 'boolean' && isSumable ) {
                            var sum = dataList.reduce((accumulator, curr) => { return accumulator + curr[item.mData] }, 0)
                            tfootRow += `<td>${sum}</td>`;
                        }
                        else {
                            tfootRow += `<td> </td>`;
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

jQuery(app.QualityModuleReport4.onDocumentReady);
