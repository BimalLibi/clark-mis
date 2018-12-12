/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.reorderQAPicklist = (function ($) {
    var view = $('#table-list');
    var typingTimer;                //timer identifier
    var doneTypingInterval = 300;  //time in ms, 2 second for example


    var onDocumentReady = function () {        
        initEvent();
        initUI();
        fnReorder();
    },
        initEvent = function () {

            $('#ddl').select2({
                placeholder: "Select Picklist Type",
                width: "100%",
                allowClear: true
            }); 
            $(document).on('click', '.btn-submit', fnSave);
            $(document).on('click', '.btnCancel', function () {
                document.location.href = "/QAPicklist/Reorder";               
            });
            $(document).on('click', '.btnBack', function () {
                document.location.href = "/QAPicklist";
            });

            //$(document).on('click', 'btn-goBack', function () {
            //    document.location.href = "/QAPicklist/Create";

            //});
            $('#ddl').change(function () {                
                var listId = document.getElementById("ddl").value;
                if (listId !== "") {
                    $('.btn-submit').show();
                    refreshGridFilter(listId);
                }
                else {
                    $('.btn-submit').hide();
                    resetId = '00000000-0000-0000-0000-000000000000'; // to empty table while no any picklist type is choosen.
                    refreshGridFilter(resetId);
                }
            });
           
            //??????????
            $(document).on('click', '#warning-box .btn-Ok', function (e) {
                e.preventDefault();
                $('#warning-box').removeClass('open');
                var obj = $(this).data('param');
                var params = JSON.parse(obj);

                fnDelete(params.id);
                $(this).data('param', "");
            });
            $("#success-box").find(".mb-control-close").on('click', function (e){
                e.preventDefault();
                refreshGrid();
            });
        },

        initUI = function () {
            //refreshGrid();
            $('.btn-submit').hide();
        },

        fnReorder = function () {
            $('#sortable').sortable({
                placeholder: 'placeholder',
                axis: 'y',
                opacity: '0.5'                
            });
        },

        fnSave = function (e) {
            e.preventDefault();
            $('#ddl').prop('selectedIndex', 0);
            jQuery.ajaxSettings.traditional = false;
            
            var table = $("table tbody");
            var dataArray = {};
            var arrayItem = [];
            table.find('tr').each(function (i) {
                var $tds = $(this).find('td'),
                    name = $tds.eq(1).text();       
                    type = $tds.eq(2).text();
                    dorder = $tds.eq(0).text();
                arrayItem.push({ Name: name, Type: type, DisplayOrder: dorder });
            });
            dataArray.Items = arrayItem;

            $.ajax({
                type: 'POST',
                url: '/QAPicklist/UpdateReorder',
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({ model: dataArray}),
                dataType: "json"
                
            }).done(function (response) {
                
                message = response.message;
                console.log(response);
                if (response.success) {
                    successBox(message);
                    
                    //setTimeout(function () {
                    //    $('#success-box').removeClass('open');
                    //window.location.href = "/QAPicklist/Index";
                    document.location.href = "/QAPicklist";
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
                "bProcessing": false,
                "bAutoWidth": false,
                "bPaginate": false,
                "searching": false,
                "destroy": true,
                //"responsive": true,
                "bServerSide": true,
                "scrollX": true,
                "sAjaxSource": "/QAPicklist/AllReorderQAPicklist",
                "aoColumnDefs": [ 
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
                        "mData": 'PickListType',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [2]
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
                //},
                //"createdRow": function (row, data, index) {
                //    var pageInfo = table.page.info();
                //    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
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

        refreshGridFilter = function (Id) {
            var table = view.DataTable({
                "orderSequence": ["desc"],
                "bProcessing": false,
                "bPaginate": false,
                "searching": false,
                "bAutoWidth": false,
                "destroy": true,
                "bServerSide": true,
                "scrollX": true,
                "sAjaxSource": "/QAPicklist/DdlFilter/" + Id,
                //"pagingType": "simple_numbers",
                //"responsive": true,
                "aoColumnDefs": [
                    {
                        "mData": 'Name',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [1]
                    },

                    {
                        "mData": 'PickListType',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [2]
                    },

                    {
                        "mData": 'displayOrder',
                        "bSearchable": false,
                        "bSortable": false,
                        "aTargets": [0]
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
                }
                //"createdRow": function (row, data, index) {
                //    var pageInfo = table.page.info();
                //    $('td', row).eq(0).html(index + 1 + pageInfo.page * pageInfo.length);
                //}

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
       

        clearTimeout(typingTimer);
        typingTimer = setTimeout(function () {
            var keySystemName = $this.attr("id");
            var keyValue = $this.val();
            if (keyValue == "" || keyValue == "0") {
                return;
            }
            var url = "/QAPicklist/UpdateConfigOfflineNumberOfDays";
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

jQuery(app.reorderQAPicklist.onDocumentReady);
