/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}
window.app.QuestionCreate = (function ($) {
    var view = $('#table-list');
    var onDocumentReady = function () {
        initEvent();
        initUI();
        $('#pickListRow').hide();
        refreshGrid();
    },
        initEvent = function () {
            $('#Category').select2({
                placeholder: "Select a Category",
                width: "100%"
            });
            $('#QuestionType').select2({
                placeholder: "Select a Question Type",
                width: "100%"
            });
            $('#Severity').select2({
                placeholder: "Select a Severity",
                width: "100%"
            });

            $('#PicklistType').select2({
                placeholder: "Select a Severity",
                width: "100%"
            });

            $("#QuestionType").change(function () {
                var pickList = this.value;
                $('panel-body').add('#pickListRow');
                if (pickList === '697eae3c-efde-4b9e-8cea-391f177a1e9b') {
                    $('#pickListRow').show();
                } else {
                    $('#pickListRow').hide();
                }
            });
        },
        initUI = function () {
            $(document).on('click', '.btn-submit', fnSave);
            $(document).on('click', '.btnCancel', function () {
                window.location.href = "/TruckFamilyQuestionSetManagement";
            });
            $("#success-box").find(".mb-control-close").on('click', function (e) {
                e.preventDefault();
                $("#table-list").load();
                refreshGrid();
                resetElements();
            });
        },


        resetElements = function () {
            $('#CreateQuestionForm')[0].reset();
            $('#Category').select2("val", "");
            $('#QuestionType').select2("val", "");
            $('#Severity').select2("val", "");
            $('#PicklistType').select2("val", "");
        },

        refreshGrid = function () {
            var table = view.DataTable({
                "orderSequence": ["desc"],
                "bProcessing": false,
                "bPaginate": false,
                "bAutoWidth": false,
                "searching": false,
                "destroy": true,
                "bServerSide": true,
                "scrollX": true,
                "sAjaxSource": "/TruckFamilyQuestionManagement/GetAllQuestion?truckFamilyQualityModuleQuestionSetId=" + $("#TruckFamilyQualityModuleQuestionSetId").val(),
                "sPagination": false,
                //"pagingType": "simple_numbers",
                //"responsive": true,
                "aoColumnDefs": [                    
                    
                    {
                        "mData": 'Question',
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
           // tableStyles();
        },
    fnSave = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;

        var form = $("#CreateQuestionForm");
        if (!form.valid()) {
            return;
        }
        var isActive = $('#active').prop('checked');
        $('#IsActive').val(isActive);
        $.ajax({
            type: 'POST',
            url: '/TruckFamilyQuestionManagement/Save',
            data: form.serialize()
        }).done(function (response) {
            message = response.message;
            if (response.success) {
                notification(message, "success");

                //setTimeout(function () {
                //    $('#success-box').removeClass('open');
                //    window.location.href = "/Station/Index";
                //}, 1000);
            } else {
                if (message.toLowerCase().indexOf("error") != -1) {
                    notification(message, "error");
                } else {
                    $('#loadingDiv').hide();
                    notification(message, "warning");
                }
                //notification(message, "error");
            }
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            errorBox(message);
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
                $('#warning-box-2 .mb-content').empty();
                $('#warning-box-2 .mb-content').html(message);
                $('#warning-box-2').addClass('open');
            } else if (type.toLowerCase() == "addsuccess") {
                $('#addsuccess-box .mb-content').empty();
                $('#addsuccess-box .mb-content').html(message);
                $('#addsuccess-box').addClass('open');

                $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
            }
        };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.QuestionCreate.onDocumentReady);
