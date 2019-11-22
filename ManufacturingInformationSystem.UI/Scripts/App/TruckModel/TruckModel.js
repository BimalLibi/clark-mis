/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.truckModel = (function ($) {
    var view = $('#table-list');
    var typingTimer;                //timer identifier
    var doneTypingInterval = 300;  //time in ms, 2 second for example
    var $hvlineOfflineConfig = $("#HVLineOfflineDays");
    var $lvlineOfflineConfig = $("#LVLineOfflineDays");
    var $cl3lineOfflineConfig = $("#CL3LineOfflineDays");
    var $hvlineSubScheduleConfig = $("#HVLineSubScheduleDays");
    var $lvlineSubScheduleConfig = $("#LVLineSubScheduleDays");
    var $cl3lineSubScheduleConfig = $("#CL3LineSubScheduleDays");


    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $(document).on('click', '.createTruckModel', fnCreate);
        $(document).on('click', '.btnTruckModelEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnConfirmDelete);
        //$hvlineOfflineConfig.on("change", fnUpdateOfflineConfigDays);
        $hvlineOfflineConfig.on("keyup", fnUpdateOfflineConfigDays);
        $lvlineOfflineConfig.on("keyup", fnUpdateOfflineConfigDays);
        $cl3lineOfflineConfig.on("keyup", fnUpdateOfflineConfigDays);
        $hvlineSubScheduleConfig.on("keyup", fnUpdateSubScheduleConfigDays);
        $lvlineSubScheduleConfig.on("keyup", fnUpdateSubScheduleConfigDays);
        $cl3lineSubScheduleConfig.on("keyup", fnUpdateSubScheduleConfigDays);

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
        //$('.dataTables_filter input').parent().parent().parent().addClass("text-right");
        $('.dataTables_length select').addClass("select2-wrapper span12");
        $('.dataTables_paginate').parent().removeClass('span12 col-md-7').addClass('col-md-6 col-xs-12 col-sm-7');
        $('.dataTables_length').parent().removeClass('col-sm-6');
        $('.dataTables_paginate').parent().parent().removeClass('row-fluid').addClass('row');
        $('.dataTables_info').parent().removeClass('col-md-5').addClass('col-md-6 col-xs-12 col-sm-5');
    },
    refreshGrid = function () {
        var table = view.DataTable({
            "orderSequence": ["desc"],
            "bProcessing": false,
            "sPagination": true,
            "bAutoWidth": false,
            "destroy": true,
            //"responsive": true,
            "bServerSide": true,
            "scrollX": true,
            "sAjaxSource": "/TruckModel/GetAllTruckModels",
            "pagingType": "simple_numbers",
            "aoColumnDefs": [
                {
                    "mData": null,
                    "aTargets": [0],
                    "bSortable": false,
                    "bSearchable": false
                },
                {
                    "mData": 'Name',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
                {
                    "mData": 'Caption',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                 {
                     "mData": 'Category',
                     "bSearchable": false,
                     "bSortable": false,
                     "aTargets": [3]
                 },
                {
                    "mData": 'IsActive',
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
                        return '<button class="btn btn-primary no-border btnTruckModelEdit" data-Id="' + data
                                    + '" title="Edit"><i class="fa fa-pencil"></i>&nbsp Edit</button> ' +
                                    '<button class="btn btn-danger no-border btnDelete" data-Id="' + data
                                            + '" title="Delete"><i class="fa fa-times"></i>&nbsp Delete</button>';
                    }
                }
            ],
           
            "fnDrawCallback": function (oSettings) {
                $(oSettings.aoColumns[0].nTh).attr("class", "");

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
    fnCreate = function (e) {
        e.preventDefault();
        var url = "/TruckModel/Create";
        window.location.href = url;
    },
    fnEdit = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        var url = "/TruckModel/Edit/" + id;
        window.location.href = url;
    },
    fnConfirmDelete = function (e) {
        e.preventDefault();
        var id = $(this).attr("data-Id");
        var param = { id: id };
        var message = '<p>Are you sure you want to delete this model?</p>';
        warningBox(message, param);
    },
    fnDelete = function (id) {

        $.ajax({
            type: 'POST',
            url: '/TruckModel/Delete?Id=' + id,
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        }).done(function (response) {
            message = response.message;

            if (response.success) {
                successBox(message);
                // refreshGrid();
                
            } else {
                errorBox(message);
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
            // notification(message, error);
            return false;
        });


        //noty({
        //    text: 'Are you sure you want to delete this item?',
        //    layout: 'topCenter',
        //    buttons: [
        //            {
        //                addClass: 'btn btn-success btn-clean', text: 'Ok', onClick: function ($noty) {
        //                    $noty.close();

                         

        //                }
        //            },
        //            {
        //                addClass: 'btn btn-danger btn-clean', text: 'Cancel', onClick: function ($noty) {
        //                    $noty.close();
        //                }
        //            }
        //    ]
        //});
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

    fnUpdateOfflineConfigDays = function () {
        var $this = $(this);
        //var keySystemName = $(this).attr("id");
        //var keyValue = $(this).val();
        //if (keyValue == "" || keyValue == "0") {
        //    return;
        //}

        //var url = "/TruckModel/UpdateConfigOfflineNumberOfDays";
        //$.post(url, { keySystemName: keySystemName, day: keyValue })
        //    .done(function (response) {
        //        if (response.success) {
        //            successBox(response.message);
        //        } else {
        //            errorBox(response.message);
        //        }
        //    });
        clearTimeout(typingTimer);
        typingTimer = setTimeout(function () {
            var keySystemName = $this.attr("id");
            var keyValue = $this.val();
            if (keyValue == "" || keyValue == "0") {
                return;
            }
            var url = "/TruckModel/UpdateConfigOfflineNumberOfDays";
            $.post(url, { keySystemName: keySystemName, day: keyValue })
                .done(function (response) {
                    if (response.success) {
                        successBox(response.message);
                    } else {
                        errorBox(response.message);
                    }
                });
        }, 300);

        
    };

    fnUpdateSubScheduleConfigDays = function () {
        var $this = $(this);
        clearTimeout(typingTimer);
        typingTimer = setTimeout(function () {
            var keySystemName = $this.attr("id");
            var keyValue = $this.val();
            if (keyValue == "" || keyValue == "0") {
                return;
            }
            var url = "/TruckModel/UpdateConfigSubScheduleNumberOfDays";
            $.post(url, { keySystemName: keySystemName, day: keyValue })
                .done(function (response) {
                    if (response.success) {
                        successBox(response.message);
                    } else {
                        errorBox(response.message);
                    }
                });
        }, 300);
    };
     
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.truckModel.onDocumentReady);
