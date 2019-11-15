///// <reference path="../../jquery-2.1.1.min.js" />


//if (!window.app) {
//    window.app = {};
//}
//window.app.TaktTimeCreate = (function ($) {

//    var view = $('#table-list');
//    var views = null;
//    var onDocumentReady = function () {
//        initEvent();
//        initUI();
//    },
//        initEvent = function () {
//            $(document).on('click', '.createTaktTime', fnCreate);
//            $(document).on('click', '.btnTaktTimeEdit', fnEdit);
//            $(document).on('click', '.btnDelete', fnConfirmDelete);
//            $(document).on('click', '#warning-box .btn-Ok', function (e) {
//                e.preventDefault();
//                $('#warning-box').removeClass('open');
//                var obj = $(this).data('param');
//                var params = JSON.parse(obj)

//                fnDelete(params.id);
//                $(this).data('param', "");
//            });
//            $("#success-box").find(".mb-control-close").on('click', function (e) {
//                e.preventDefault();
//                refreshGrid();
//            });
//        },
//        initUI = function () {
//            $(document).on('click', '.btn-submit', fnSave);
//            $(document).on('click', '.btnCancel', function (e) {
//                resetElements();
//            });
//            $(document).on('click', '.btnCancelEdit', function (e) {
//                e.preventDefault();
//                //var questionId = $("#editQuestionId").val();
//                //var questionSetId = $("#TruckFamilyQualityModuleQuestionSetId").val();
//                //loadEditQuestionSection(questionId, questionSetId);
//            });

//            $(document).on('click', '.btnDelete', function (e) {
//                e.preventDefault();
//                var id = $(this).attr("data-Id");
//                var param = { id: id };
//                var message = '<p>Are you sure you want to delete this Takt Time?</p>';
//                warningBox(message, param, 'DELETE-TAKT-TIME');
//            });

//            $(document).on('click', '#warning-box .btn-Ok', function (e) {
//                e.preventDefault();
//                $('#warning-box').removeClass('open');
//                var obj = $(this).data('param');
//                var params = JSON.parse(obj)
//                var operation = $(this).data("operation");
//                if (operation == "DELETE-QUESTION") {
//                    fnDelete(params.id);
//                } else if (operation == "ADD-TAKT-TIME") {
//                    fnCreateTaktTime(params);
//                }
//                $(this).data('param', "");
//                $(this).data('operation', '');
//            });
//            $(document).on('click', '.btnEdit', fnEdit);

//            $(document).on('click', '.btnBack', function () {
//                window.location.href = "/TaktTime";
//            });

//            $(document).on('click', '.btn-reorder', startReorder);

//            $(document).off('click', '.btnAdd');

//            $(document).on('click', '.btnAdd', function (e) {
//                e.preventDefault();
//                renderAddMode();
//            });

//            $(document).off('click', '.createTaktTime');

//            $(document).on('click', '.createTaktTime', function (e) {
//                e.preventDefault();
                
//            });

//        },
//        initValidation = function (frmDialog) {
//            var form = frmDialog.find('div.modal-body').find("form");
//            form.removeData('validator');
//            form.removeData('unobtrusiveValidation');
//        },
//        tableStyles = function () {
//            $('.dataTables_filter input').addClass("input-small");
//            $('.dataTables_filter input').parent().parent().parent().addClass("text-right");
//            $('.dataTables_length select').addClass("select2-wrapper span12");
//            $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
//            $('.dataTables_length').parent().removeClass('col-sm-6');
//            $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
//            $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
//        },
//        refreshGrid = function () {
//            var table = view.DataTable({
//                "bProcessing": false,
//                "sPagination": true,
//                "bAutoWidth": false,
//                "destroy": true,
//                //"responsive": true,
//                "scrollX": true,
//                "bServerSide": true,
//                "sAjaxSource": "/TaktTime/GetAllTaktTime",
//                "pagingType": "simple_numbers",
//                "aoColumnDefs": [
//                    {
//                        "mData": null,
//                        "aTargets": [0],
//                        "bSortable": false,
//                        "bSearchable": false
//                    },
//                    {
//                        "mData": 'MonthYear',
//                        "bSearchable": false,
//                        "bSortable": false,
//                        "aTargets": [1]
//                    },
//                    {
//                        "mData": 'HVTarget',
//                        "bSearchable": false,
//                        "bSortable": false,
//                        "aTargets": [2]
//                    },
//                    {
//                        "mData": 'LVTarget',
//                        "bSearchable": false,
//                        "bSortable": false,
//                        "aTargets": [3]
//                    },
//                    {
//                        "mData": 'Id',
//                        "aTargets": [4],
//                        "bSortable": false,
//                        "bSearchable": false,
//                        "mRender": function (data, type, full) {
//                            var button = '';
//                            button += '<button class="btn btn-primary no-border btnStationEdit" data-Id="' + data
//                                + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';
//                            button += '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
//                                + '" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button> ';

//                            //button += '<button class="btn btn-primary no-border btnBarcode" data-Id="' + full.Barcode
//                            //            + '" title="Barcode"><i class="fa fa-barcode"></i>&nbsp Barcode</button> ';

//                            return button;
//                        }
//                    }
//                ],
//                "fnInfoCallback": function (oSettings, iStart, iEnd, iMax, iTotal, sPre) {
//                    $('.page-content').css('height', $('.page-container').height());
//                },
//                "fnDrawCallback": function (oSettings) {
//                    $(oSettings.aoColumns[0].nTh).attr("class", "");

//                },
//                "oLanguage": {
//                    "sLengthMenu": "_MENU_ ",
//                    "sInfo": "Showing <b>_START_ to _END_</b> of _TOTAL_ entries"
//                },
//                "createdRow": function (row, data, index) {
//                    var pageInfo = table.page.info();
//                    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
//                }
//            });
//            $('.dataTables_filter input[type="search"]').attr('placeholder', 'Search').html("<i class='fa fa-search'></i>");
//            table.on('search.dt', function () {
//                var regex = /\<(.*?)/;
//                var searchValue = table.search();
//                if (regex.test(searchValue)) {
//                    $('.dataTables_filter input[type="search"]').val("");
//                    notification("Search parameter invalid, cannot search data enclosed by < >", 'error');
//                    table.search("");
//                }
//            });
//            tableStyles();

//        },
//        fnCreateTaktTime = function (param) {
//            $.ajax({
//                type: 'POST',
//                url: '/TaktTime/Create',
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                data: JSON.stringify(param)
//            }).done(function (response) {
//                message = response.message;

//                if (response.success) {
//                    projectInProductionModal.modal('hide');
//                    successBox(message);
//                    //refreshGrid();
//                } else {
//                    errorBox(message);
//                }
//            }).fail(function (err) {
//                var message = "Error occurred. Query cannot be processed.";
//                //notification(message, error);
//                errorBox(message);
//                return false;
//            });

//        },



//        fnCreate = function (e) {
//            e.preventDefault();
//            var url = "/TaktTime/Create";
//            window.location.href = url;
//        },
//        fnEdit = function (e) {
//            e.preventDefault();
//            var id = $(this).attr('data-Id');
//            var url = "/TaktTime/Edit/" + id;
//            window.location.href = url;
//        },
//        fnConfirmDelete = function (e) {
//            e.preventDefault();
//            var id = $(this).attr("data-Id");
//            var param = { id: id };
//            var message = '<p>Are you sure you want to delete this Takt Time?</p>';
//            warningBox(message, param);
//        },
//        fnDelete = function (id) {
//            var url = '/TaktTime/Delete';
//            $.ajax({
//                type: 'POST',
//                url: '/TaktTime/Delete?Id=' + id,
//                contentType: "application/json; charset=utf-8",
//                dataType: "json"
//            }).done(function (response) {
//                message = response.message;

//                if (response.success) {
//                    successBox(message);
//                    //refreshGrid();
//                } else {
//                    errorBox(message);
//                }
//            }).fail(function (err) {
//                var message = "Error occurred. Query cannot be processed.";
//                //notification(message, error);
//                errorBox(message);
//                return false;
//            });

//        },
//        notification = function (message, type) {
//            var notify = noty({
//                text: message,
//                layout: 'topCenter',
//                type: type
//            })

//            notify.setTimeout(2000);
//        },
//        errorBox = function (message) {
//            $('#error-box .mb-content').empty();
//            $('#error-box .mb-content').html(message);
//            $('#error-box').addClass('open');
//        },
//        successBox = function (message) {
//            $('#success-box .mb-content').empty();
//            $('#success-box .mb-content').html(message);
//            $('#success-box').addClass('open');
//        },
//        warningBox = function (message, param) {
//            $('#warning-box .mb-content').empty();
//            $('#warning-box .mb-content').html(message);
//            $('#warning-box').addClass('open');

//            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
//        };
//    return {
//        onDocumentReady: onDocumentReady,
//    };
//}(jQuery));

//jQuery(app.TaktTimeManagement.onDocumentReady);














//jQuery(app.TaktTimeCreate.onDocumentReady);