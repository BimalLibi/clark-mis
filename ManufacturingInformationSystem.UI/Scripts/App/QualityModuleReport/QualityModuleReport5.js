/// <reference path="../../jquery-2.1.3.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport5 = (function ($) {
    var view = $('#table-list');
    var table;    

    var onDocumentReady = function () {
        initEvent();
        initUI();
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

                var foot = $('#table-list').find('tfoot');
                if (foot.length) {
                    foot.html('');
                }                

            });
        },
        fnClearAllFilter = function (e) {
            var d = new Date();
            $('#fromDate').val(window.moment(d).format("MM/DD/YYYY"));
            $('#toDate').val(window.moment(d).format("MM/DD/YYYY"));
            $("#truckmodelfamily").select2("val", "");
            $("#severity").select2("val", "");

        },
        initUI = function () {

            $.ajax({
                type: 'GET',
                url: '/QualityModuleReport/InitQualityModelReport5',
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                $("#report-header-table").html(response.config.HTMLTable);

                refreshGrid(response.config.DataTableColumns);
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                return false;
            });
        },
        tableStyles = function () {
            $('.dataTables_filter input').addClass("input-small");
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
                    "url": "/QualityModuleReport/GetQualityModelReport5",
                    "type": "POST",
                    "dataSrc": function (response) {
                        // let resultList = JSON.parse(response.aaData);
                        dataSrcList = JSON.parse(response.aaData);
                        return dataSrcList;
                    },
                    "data": function (aoData) {
                        aoData.fromDate = $('#fromDate').val();
                        aoData.toDate = $('#toDate').val();
                        aoData.truckmodelfamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val().join(',') : "";
                        aoData.severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : "";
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
                fn_RenderTFootTable(dataSrcList, dataTableColumn);
            });
        },
        fnAndOnReportExport = function () {
            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            var truckModelFamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val().join(',') : ""
            var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : ""
            window.location.href = "/QualityModuleReport/ExportQualityModelReport5?fromDate=" + fromDate + "&toDate=" + toDate + "&truckmodelfamily=" + truckModelFamily + "&severity=" + severity;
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

    ////Tfoot Summary 
    //fn_RenderTFootTable = function (dataList = []) {
    //    console.log(dataList);
    //    if (Array.isArray(dataList)) {

    //        var foot = $('#table-list').find('tfoot');
    //        if (!foot.length)
    //            foot = $('<tfoot>').appendTo("#table-list"); 

    //        if (dataList.length > 0) {

    //            var sum_SelfInspection = dataList.reduce((accumulator, curr) => { return accumulator + curr['SelfInspection'] }, 0)
    //            var sum_MaterialsOrAssembly = dataList.reduce((accumulator, curr) => { return accumulator + curr['MaterialsOrAssembly'] }, 0)
    //            var sum_Wet = dataList.reduce((accumulator, curr) => { return accumulator + curr['Wet'] }, 0)
    //            var sum_Leaks = dataList.reduce((accumulator, curr) => { return accumulator + curr['Leaks'] }, 0)
    //            var sum_Fluid = dataList.reduce((accumulator, curr) => { return accumulator + curr['Fluid'] }, 0)
    //            var sum_Assembly = dataList.reduce((accumulator, curr) => { return accumulator + curr['Assembly'] }, 0)
    //            var sum_TorqueMarks = dataList.reduce((accumulator, curr) => { return accumulator + curr['TorqueMarks'] }, 0)
    //            var sum_Torque = dataList.reduce((accumulator, curr) => { return accumulator + curr['Torque'] }, 0)
    //            var sum_Function = dataList.reduce((accumulator, curr) => { return accumulator + curr['Function'] }, 0)
    //            var sum_Bu = dataList.reduce((accumulator, curr) => { return accumulator + curr['Bu'] }, 0)
    //            var sum_Sq = dataList.reduce((accumulator, curr) => { return accumulator + curr['Sq'] }, 0)
    //            var sum_Paint = dataList.reduce((accumulator, curr) => { return accumulator + curr['Paint'] }, 0)
    //            var sum_Quality = dataList.reduce((accumulator, curr) => { return accumulator + curr['Quality'] }, 0)
    //            var sum_SupplierQualityRejectPart = dataList.reduce((accumulator, curr) => { return accumulator + curr['SupplierQualityRejectPart'] }, 0)
    //            var sum_AssemblyError = dataList.reduce((accumulator, curr) => { return accumulator + curr['AssemblyError'] }, 0)
    //            var sum_BomConfigError = dataList.reduce((accumulator, curr) => { return accumulator + curr['BomConfigError'] }, 0)
    //            var sum_PickListError = dataList.reduce((accumulator, curr) => { return accumulator + curr['PickListError'] }, 0)
    //            var sum_EngineeringError = dataList.reduce((accumulator, curr) => { return accumulator + curr['EngineeringError'] }, 0)
    //            var sum_ProcessSheetError = dataList.reduce((accumulator, curr) => { return accumulator + curr['ProcessSheetError'] }, 0)
    //            var sum_EngProdSupOrQamRemovedAsCheckCriteria = dataList.reduce((accumulator, curr) => { return accumulator + curr['EngProdSupOrQamRemovedAsCheckCriteria'] }, 0)

    //            const count_Project = dataList.filter((item) => { return item['Project'] != null }).length || 0;
    //            const count_SearialNumber = dataList.filter((item) => { return item['SerialNumber'] != null }).length || 0;
               

    //            var tfootRow = `<tr><td> </td>
    //                            <td>${count_Project}</td>
    //                            <td>${count_SearialNumber}</td>
                                
    //                            <td>${sum_SelfInspection}</td>
    //                            <td>${sum_MaterialsOrAssembly}</td>
    //                            <td>${sum_Wet}</td>
    //                            <td>${sum_Leaks}</td>
    //                            <td>${sum_Fluid}</td>
    //                            <td>${sum_Assembly}</td>
    //                            <td>${sum_TorqueMarks}</td>
    //                            <td>${sum_Torque}</td>
    //                            <td>${sum_Function}</td>
    //                            <td>${sum_Bu}</td>
    //                            <td>${sum_Sq}</td>
    //                            <td>${sum_Paint}</td>
    //                            <td>${sum_Quality}</td>
    //                            <td>${sum_SupplierQualityRejectPart}</td>
    //                            <td>${sum_AssemblyError}</td>
    //                            <td>${sum_BomConfigError}</td>
    //                            <td>${sum_PickListError}</td>
    //                            <td>${sum_EngineeringError}</td>
    //                            <td>${sum_ProcessSheetError}</td>
    //                            <td>${sum_EngProdSupOrQamRemovedAsCheckCriteria}</td>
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

                        var isSumable = dataList
                            .filter((element) => { return element[item.mData] != null })
                            .reduce((acc, currentItem) => {
                                var currentValue = currentItem[item.mData];
                                console.log(currentValue);

                                if (currentValue != null) {
                                    return !isNaN(parseFloat(currentItem[item.mData])) && !isNaN(currentItem[item.mData]);
                                }


                            }, {});
                        if (typeof (isSumable) == 'boolean' && isSumable) {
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

jQuery(app.QualityModuleReport5.onDocumentReady);
