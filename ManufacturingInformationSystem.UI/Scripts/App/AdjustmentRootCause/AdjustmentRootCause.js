/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.adjustmentRootCause = (function ($) {
    var view = $('#table-list');
    var typingTimer;                //timer identifier
    var doneTypingInterval = 300;  //time in ms, 2 second for example
   

    var onDocumentReady = function () {
        initEvent();
        initUI();
        
    },
        initEvent = function () {
            fnReorder();
            
        $(document).on('click', '.createAdjustmentRootCause', fnCreate);

        $(document).on('click', '.btn-submit', nfnSave);
        $(document).on('click', '.btnCancel', function () {
            document.location.href = "/AdjustmentRootCause";
        });
        $(document).on('click', '.btnAdjustmentRootCauseEdit', fnEdit);
        $(document).on('click', '.btnDelete', fnConfirmDelete);

        //??????????
        $(document).on('click', '#warning-box .btn-Ok', function (e) {
            e.preventDefault();
            $('#warning-box').removeClass('open');
            var obj = $(this).data('param');
            var params = JSON.parse(obj);

            fnDelete(params.id);
            $(this).data('param', "");
        });
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            refreshGrid();
        });

        //$('#table-list').on('draw.dt', function () {
            //    alert('Hello....');
            //});
       
        },



    initUI = function () {
        refreshGrid();
        },

        nfnSave = function (e) {
            e.preventDefault();
            jQuery.ajaxSettings.traditional = false;

            var table = $("table tbody");
            var dataArray = [];
            table.find('tr').each(function (i) {
                var $tds = $(this).find('td'),
                    cause = $tds.eq(1).text();
                dataArray.push(cause);
            });
            // console.log(dataArray);

            $.ajax({
                type: 'POST',
                url: '/AdjustmentRootCause/UpdateReorder',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify(dataArray),
                dataType: "json"
            }).done(function (response) {
                message = response.message;
                console.log(response);
                if (response.success) {
                    successBox(message);
                    refreshGrid();
                    //setTimeout(function () {
                    //    $('#success-box').removeClass('open');
                    //    window.location.href = "/TruckModel/Index";
                    //}, 1000);
                } else {
                    if (message.toLowerCase().indexOf("error") != -1) {
                        errorBox(message);
                    } else {
                        $('#loadingDiv').hide();
                        warningBox(message);
                    }

                    //notification(message, "error");
                }

            }).fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                errorBox(message);
                //notification(message, "error");
                return false;
            });

        },

        

    //??????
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
            "bPaginate": false,
            "bAutoWidth": false,
            "destroy": true,            
            "bServerSide": true,
            "scrollX": true,
            "sAjaxSource": "/AdjustmentRootCause/GetAllAdjustmentRootCause", 
            "sPagination": false,
            //"pagingType": "simple_numbers",
            //"responsive": true,
            "aoColumnDefs": [
                //{
                //    "mData": null,
                //    "aTargets": [0],
                //    "bSortable": false,
                //    "bSearchable": false
                //},
                {
                    "mData": 'displayOrder',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [0]
                },
                {
                    "mData": 'Name',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [1]
                },
              
                {
                    "mData": 'IsActive',
                    "bSearchable": false,
                    "bSortable": false,
                    "aTargets": [2]
                },
                 
                {
                    "mData": 'Id',
                    "aTargets": [3],
                    "bSortable": false,
                    "bSearchable": false,
                    "mRender": function (data, type, full) {
                        return '<button class="btn btn-primary no-border btnAdjustmentRootCauseEdit" data-Id="' + data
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

        fnReorder = function () {
            $('#sortable').sortable({
                placeholder: 'placeholder',
                axis: 'y',
                opacity: '0.5'
            });
        },

    fnCreate = function (e) {
        e.preventDefault();
        var url = "/AdjustmentRootCause/Create"; //Create is Controller
        window.location.href = url;
    },

    
    fnEdit = function (e) {
        e.preventDefault();
        var id = $(this).attr('data-Id');
        var url = "/AdjustmentRootCause/Edit/" + id;
        window.location.href = url;
    },
    fnConfirmDelete = function (e) {
        e.preventDefault();
        var id = $(this).attr("data-Id");
        var param = { id: id };
        var message = '<p>Are you sure you want to delete this Adjustment Root Cause?</p>';
        warningBox(message, param);
    },
    fnDelete = function (id) {

        $.ajax({
            type: 'POST',
            url: '/AdjustmentRootCause/Delete?Id=' + id,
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
        });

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
            var url = "/AdjustmentRootCause/UpdateConfigOfflineNumberOfDays";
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
        onDocumentReady: onDocumentReady
    };

}(jQuery));

jQuery(app.adjustmentRootCause.onDocumentReady);
