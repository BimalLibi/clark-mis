/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.TruckFamilyQuestionSetManagement = (function ($) {
    var view = $('#table-list');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.createTruckFamily', fnCreate);
        $(document).on('click', '.btnTruckFamilyEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnConfirmDelete);
        $(document).on('click', '.hrefClick', fnHrefClick);
        $(document).on('click', '#warning-box .btn-Ok', function (e) {
            e.preventDefault();
            $('#warning-box').removeClass('open');
            var obj = $(this).data('param');
            var params = JSON.parse(obj)

            fnDelete(params.id);
            $(this).data('param', "");
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            refreshGrid();
        });
    },
    initUI = function () {
        refreshGrid();

    },
    initValidation = function (frmDialog) {
        var form = frmDialog.find('div.modal-body').find("form");
        form.removeData('validator');
        form.removeData('unobtrusiveValidation');
    },
    tableStyles = function () {
        $('.dataTables_filter input').addClass("input-small");
        $('.dataTables_filter input').parent().parent().parent().addClass("text-right");
        $('.dataTables_length select').addClass("select2-wrapper span12");
        $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
        $('.dataTables_length').parent().removeClass('col-sm-6');
        $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
        $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
    },
    refreshGrid = function () {
        var table = view.DataTable({
            "bProcessing": false,
            "bPaginate": false,
            "bAutoWidth": false,
            "destroy": true,
            "scrollX": true,
            "bServerSide": true,
            "sAjaxSource": "/TruckFamilyQuestionSetManagement/GetAllTruckFamily",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false

                },
                {
                    "mData": 'TruckFamily',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'Quality1',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2],
                    "mRender": function (data, type, row) {
                        data = '<a href="" class="hrefClick" data-Id="' + data + '">' + 'Manage Questions' + '</a>';
                        return data;
                    }
                
                },
                   {
                       "mData": 'Quality2',
                       "bSearchable": false,
                       "bSortable": false,
                       "aTargets": [3],
                       "mRender": function (data, type, row) {
                           data = '<a href="" class="hrefClick" data-Id="' + data + '">' + 'Manage Questions' + '</a>';
                           return data;
                       }
                   },
                {
                    "mData": 'Quality1',
                    "aTargets": [4],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, row) {
                        var button = '';
                        button += '<button class="btn btn-primary no-border btnTruckFamilyEdit" data-Quality1Id="' + row.Quality1 + '" data-Quality2Id="' + row.Quality2 
                                    + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';
                        return button;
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
    fnCreate = function (e) {
        e.preventDefault();
        var url = "/TruckFamilyQuestionSetManagement/Create";
        window.location.href = url;
        },

        fnHrefClick = function (e) {
            e.preventDefault();
            var id = $(this).attr('data-Id');
            var url = "/TruckFamilyQuestionManagement/Create/"+id;
            window.location.href = url;
        },

    fnEdit = function (e) {
        e.preventDefault();
        var quality1Id = $(this).attr('data-Quality1Id');
        var url = "/TruckFamilyQuestionSetManagement/Edit?Quality1Id=" + quality1Id + "&Quality2Id=" + $(this).attr('data-Quality2Id');
        window.location.href = url;
    },
    fnConfirmDelete = function (e) {
        e.preventDefault();
        var id = $(this).attr("data-Id");
        var param = { id: id };
        var message = '<p>Are you sure you want to delete this Question Set?</p>';
        warningBox(message, param);
    },
    fnDelete = function (id) {
        var url = '/Station/Delete';
        $.ajax({
            type: 'POST',
            url: '/TruckFamilyQuestionSetManagement/Delete?Id=' + id,
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                successBox(message);
                //refreshGrid();
            } else {
                errorBox(message);
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            //notification(message, error);
            errorBox(message);
            return false;
        });

    },
    notification = function (message, type) {
        var notify = noty({
            text: message,
            layout: 'topCenter',
            type: type
        })

        notify.setTimeout(2000);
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
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.TruckFamilyQuestionSetManagement.onDocumentReady);
