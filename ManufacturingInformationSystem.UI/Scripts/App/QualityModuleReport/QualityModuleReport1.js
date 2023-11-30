/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.QualityModuleReport1 = (function ($) {
    var view = $('#table-list');
    var table;//= view.DataTable();      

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

                table.ajax.reload();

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

        },
        initUI = function () {

            $.ajax({
                type: 'GET',
                url: '/QualityModuleReport/InitQualityModelReport1',
                contentType: "application/json; charset=utf-8",
                dataType: "json"
            }).done(function (response) {
                debugger;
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
                "scrollX":true,
                "paging": false,
                "ajax": {
                    "url": "/QualityModuleReport/GetQualityModelReport1",
                    "type": "POST",
                    "dataSrc": function (response) {
                        let resultList = JSON.parse(response.aaData);
                        dataSrcList = JSON.parse(response.aaData);
                        //var dd = dataTableColumn[0].sClass('rep');
                        return resultList;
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
                    
                    if (data.Assembly == 0 && data.AssemblyError == 0 && data.Bu == 0 && data.EngProdSupOrQamRemovedAsCheckCriteria == 0
                        && data.BomConfigError == 0 && data.EngineeringError == 0 && data.Fluid == 0 && data.Function == 0 && data.Leaks == 0 && 
                        data.MaterialsOrAssembly == 0 && data.Paint == 0 && data.PickListError == 0 && data.ProcessSheetError == 0 && data.Quality == 0 && data.SelfInspection == 0 && 
                        data.Sq == 0 && data.SupplierQualityRejectPart == 0 && data.Torque == 0 && data.TorqueMarks) {
                        $('td', row).css("color","blue");
                    }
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

            $('#table-list').on('draw.dt', function () {
                fn_RenderTFootTable(dataSrcList, dataTableColumn);
            });

            ////Render tfoot summary 
            //fn_RenderTFootTable(dataSrcList);

        },
        fnAndOnReportExport = function () {
            var fromDate = $('#fromDate').val();
            var toDate = $('#toDate').val();
            var truckModelFamily = ($("#truckmodelfamily").val() != null || $("#truckmodelfamily").val() != undefined) ? $("#truckmodelfamily").val().join(',') : ""
            var severity = ($("#severity").val() != null || $("#severity").val() != undefined) ? $("#severity").val().join(',') : ""
            window.location.href = "/QualityModuleReport/ExportQualityModelReport1?fromDate=" + fromDate + "&toDate=" + toDate + "&truckmodelfamily=" + truckModelFamily + "&severity=" + severity;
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

    fn_RenderTFootTable = function (dataList = [], dataTableColumn) {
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

jQuery(app.QualityModuleReport1.onDocumentReady);
