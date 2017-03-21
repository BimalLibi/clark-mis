/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.userManagement = (function ($) {
    var view = $('#table-list-role');
    var listData = $('#table-list tbody');
    var frmDialogPasscode = $('#set-passCode');
    var message = "Required";
    var messageFunc = function () { return message; };

    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.createUser', fnCreateUser);
        $(document).on('click', '.btnUserEdit', fnEditUser);
        $(document).on('click', '.btnUserCreatePasscode', fnCreatePasscode);
        $(document).on('click', '.btnUserSetPasscode', fnSetPasscode);
        $(document).on('click', '#btnModelSave', fnSavePasscode);
    },
    initUI = function () {
        refreshGrid();
    },
    initValidation = function (frmDialog) {
        var form = frmDialog.find('div.modal-body').find("form");
        form.removeData('validator');
        form.removeData('unobtrusiveValidation');
    },
    validatePasscode = function () {
        $("#passCode").rules("add", {
            required: true,
            minlength: parseInt($("#passcodeLength").val()),
            regx: /^\d+$/,
            messages: {
                required: "Required field",
                minlength: jQuery.validator.format("Passcode should be of {0} digits")
            }
        });

        $.validator.addMethod("regx", function (value, element, regexpr) {
            //console.log($('#' + element.id + '').parent());
            if (element.id == "passCode") {
                message = "Invalid Datatype. Please enter digits only.";
                return this.optional(element) || regexpr.test(value);
            }
        }, messageFunc);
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
            //"responsive": true,
            "bServerSide": true,
            "scrollX": true,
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
                    "mData": 'Roles',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [3]
                },
                {
                    "mData": 'Id',
                    "aTargets": [4],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        var button = '<button class="btn btn-primary no-border btnUserEdit" data-moduleId="' + data + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ';// +
                        //button += '<button class="btn btn-success no-border btnUserCreatePasscode" data-moduleId="' + data + '" title="Generate Passcode"><i class="fa fa-pencil"></i>&nbsp Generate Passcode</button> ';
                        button += '<button class="btn btn-success no-border btnUserSetPasscode" data-moduleId="' + data + '" title="Set Passcode"><i class="fa fa-pencil"></i>&nbsp Set Passcode</button> ';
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
    fnSetPasscode = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-moduleid');
        $.get('/UserManagement/SetPassCode', { id: id }, function (response) {
            frmDialogPasscode.find('div.modal-body').html(response);
            frmDialogPasscode.modal({ backdrop: 'static' });
            frmDialogPasscode.find('.modal-title').html('Set Passcode');
        });

    },
    fnSavePasscode = function (e) {
        e.preventDefault();
        var value = $("#passCode").val();
        var userId = $("#user-id").val();
        initValidation(frmDialogPasscode);
        validatePasscode();
        if ($('#userPasscodeForm').valid()) {
            $.post('/UserManagement/SetUserPassCode', { id: userId, passcode: value }, function (response) {
                var title = "error";
                if (response.success) {
                    frmDialogPasscode.modal('hide');
                    title = "success";
                }
                message = response.message;
                buttonClass = response.success == true ? "btn-success" : "btn-danger";
                notification(message, title);
                //swal({
                //    text: message,
                //    showCancelButton: false,
                //    confirmButtonClass: buttonClass,
                //    confirmButtonText: 'Ok',
                //    closeOnConfirm: response
                //});
            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                notification(message, "error");
                return false;
            });
        }

    },
    initValidation = function (frmDialog) {
        var form = frmDialog.find('div.modal-body').find("form");
        form.removeData('validator');
        form.removeData('unobtrusiveValidation');
        $.validator.unobtrusive.parse(form);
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
    fnCreatePasscode = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-moduleid');
        $.ajax({
            type: "POST",
            url: '/UserManagement/GeneratePassCode',
            data: { id: id },
            dataType: 'json'
        }).done(function (response) {
            var title = "error";
            if (response.success) {
                title = "success";
            }
            message = response.message;
            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            notification(message, title);
            //swal({
            //    text: message,
            //    showCancelButton: false,
            //    confirmButtonClass: buttonClass,
            //    confirmButtonText: 'Ok',
            //    closeOnConfirm: response
            //});
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            notification(message, "error");
            //swal({
            //    text: message,
            //    showCancelButton: true,
            //    cancelButtonClass: 'btn-secondary waves-effect',
            //    confirmButtonClass: 'btn-danger waves-effect waves-light'
            //});
            return false;
        });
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
        if (type.toLowerCase() == "error") {
            $('#error-box .mb-content').empty();
            $('#error-box .mb-content').html(message);
            $('#error-box').addClass('open');
        } else if (type.toLowerCase() == "success") {
            $('#success-box .mb-content').empty();
            $('#success-box .mb-content').html(message);
            $('#success-box').addClass('open');
        } else if (type.toLowerCase() == "warning") {
            $('#warning-box .mb-content').empty();
            $('#warning-box .mb-content').html(message);
            $('#warning-box').addClass('open');

            $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
        }
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.userManagement.onDocumentReady);
