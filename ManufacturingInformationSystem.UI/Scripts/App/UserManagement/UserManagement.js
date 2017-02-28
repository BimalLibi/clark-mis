/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.userManagement = (function ($) {
    var view = $('#table-list-role');
    var listData = $('#table-list tbody');

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.createUser', fnCreateUser);
        $(document).on('click', '.btnUserEdit', fnEditUser);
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
        $('.dataTables_length').parent().removeClass('col-sm-6').addClass('col-sm-11');
        $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
        $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
    },
    refreshGrid = function () {
        var table = view.DataTable({
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            "responsive": true,
            "bServerSide": true,
            "sAjaxSource": "/UserManagement/GetAllUsers",
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'UserName',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'FullName',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                 {
                     "mData": 'UserType',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [3]
                 },
                  {
                      "mData": 'Roles',
                      "bSearchable": false,
                      "bSortable": false,
                      "aTargets": [4]
                  },
                {
                    "mData": 'Id',
                    "aTargets": [5],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        return '<button class="btn btn-primary no-border btnUserEdit" data-moduleId="' + data + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';// +
                    }
                }
            ],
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
    fnCreateUser = function (e) {
        e.preventDefault();
        var url = "/UserManagement/CreateUser";
        window.location.href = url;
    },
    fnEditUser = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-moduleid');
        var url = "/UserManagement/EditUser/" + id;
        window.location.href = url;
    },
    fnDelete = function (url, id, model) {
        $.post(url, { id: id }, function (response) {
            if (response.success) {
                noty({ text: response.message, layout: 'topRight', type: 'success' });

                if (model == 'role') {
                    refreshGrid();
                } else {
                    refreshGridModules();
                }

            } else {
                notification(response.message, 'error');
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
    notification = function (message, type) {
        swal({
            text: message,
            type: type
        });
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.userManagement.onDocumentReady);
