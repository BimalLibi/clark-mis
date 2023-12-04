/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.engineerProjectSheet = (function ($) {
    var loggedInUser = {};
    var overlay;
    var data = [];
    var $articles = $('.articles');
    var currentPage = 1;
    var $currentPage = $('#current-page');
    var totalArticles = 0;
    var articleLimit = 13;
    var totalPages = 0;
    var touchScrollStep = 1;
    var projectSheetStationScanLogId;
    var isReasonVisible;
    var passcodeValue;
    var projectNumber;
    var isSearchResult = false;
    //Used to check if root page for Support Files 
    var folderLocationUrl = "";

    var $passcode = $(document).find('.passcode-wrapper #passcode');
    var $passcodeOnly = $(document).find('.passcode-wrapper #passcodeOnly');


    var qualityOffline$ = $(document).find('#quality-module-1-id');
    var qualityOfflineMenu$ = $(document).find('#detail-planned-goals .button-wrapper .quality1');
    var finalQuality$ = $(document).find('#quality-module-2-id');
    var finalQualityMenu$ = $(document).find('#detail-planned-goals .button-wrapper .quality2');

    var QualityStatusConstants =
    {
        NOT_STARTED: "Quality Inspection Not Started",
        ISSUE_RAISED: "Quality Inspection Started With Issue",
        STARTED: "Quality Inspection Started Without Issue / With Issue And Checked In",
        APPROVED: "Quality Inspection Approved"
    };

    var onDocumentReady = function () {
        ajaxLoader();
        initEvent();
        $('#btnLogOut').hide();
        $('#loggedInLbl').hide();
        $('#loggedInUser').hide();
        var viewMode = getParameterByName("viewmode");
        if (viewMode) {
            sessionStorage.setItem('viewmode', viewMode)
        }

        if (sessionStorage.getItem('viewmode')) {
            $('body').addClass(sessionStorage.getItem('viewmode'))
        }
    };
    var initEvent = function () {
        $(".pagination-Popup").hide();
        $(document).on('click', '.lists li', fnDetail);
        $(document).on('click', '.search-lists li', fnGetSearchDetail);
        $(document).on('click', '#changeStation', fnChangeStation);
        $(document).on('click', '#searchbtn', fnSearch);
        $(document).on('click', '#searchProjectNumber', fnGetSearchData);
        $(document).on('click', '#back', fnBack);
        $(document).on('click', '#addComment', fnAddComment);
        $(document).on('click', '#btnLogin', fnLogin);
        $(document).on('click', '#btnLogOut', fnLogOut);
        $(document).on('click', '.division2 .print', fnPrint);
        $(document).on('click', '#detail-planned-goals .btn-details', fnLoadData);

        $(document).on('click', '#add-comment-form #btnSaveComment', fnSaveComment);
        $(document).on('click', "#add-comment-form .btn-cancel", fnClosePopup);

        $(document).on('click', '#refreshPickList', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetPickListByProjectSheet";
            fnGetData(url, projectSheetId, "Pick List");
        });
        $(document).on('click', '#refreshCBOM', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetCBOMByProjectSheet";
            fnGetData(url, projectSheetId, "CBOM");
        });
        $(document).on('click', '#refreshVariantOption', function (e) {
            e.preventDefault();
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetVariantOptionsByProjectSheet";
            fnGetData(url, projectSheetId, "Variant Option");
        });
        $(document).on('click', '#refreshSupportList', function (e) {
            e.preventDefault();
            folderLocationUrl = "";
            var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
            var url = "/EngineerProcessSheetSnapShot/GetSupportListByProjectSheet";
            fnGetData(url, projectSheetId, "Support Files");
        });

        $('.next').on('click', function () {
            currentPage++;
            if (currentPage > totalPages) {
                currentPage = 1;
            }
            changePage();
        });
        $('.prev').on('click', function () {
            currentPage--;
            if (currentPage < 1) {
                currentPage = totalPages;
            }
            changePage();
        });

        //$("tr[data-type='directory']").on("click", function () {
        //    console.log("clicked");
        //});


        $(document).off("click", ".support-file-directory");
        $(document).on("click", ".support-file-directory", function (e) {
            e.preventDefault();
            var folderPath = $(this).closest("tr").attr("data-url");
            folderLocationUrl = folderPath;
            fnGetSupportFiles(folderPath);
        });

        $(document).off("click", ".support-file-directory-breadcrumb");
        $(document).on("click", ".support-file-directory-breadcrumb", function (e) {
            e.preventDefault();
            var folderPath = $(this).attr("data-url");
            fnGetSupportFiles(folderPath);
        });


        $(window).on("app.engineerProjectSheet.searchProject", function (e) {
            e.preventDefault();
            fnGetSearchData();
        });

        $(window).on("app.engineerProjectSheet.validatePasscode", function (e, args) { 
            e.preventDefault();
            //passcode = args.passcode;
            fnValidatePassCode(args.passcode, args.sender);
        });

        $passcode.keypress(function (e) {
            if (e.which === 13) {
                //passcode = $passcode.val();
                fnValidatePassCode($passcode.val(), $passcode);
                //fnValidatePassCode();
            }
        });
        
        $(document).on('click', '#validate-passcode-mobile-view', function (e) {
            e.preventDefault();
            //passcode = $passcodeOnly.val();
            fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
        });

        $passcodeOnly.keypress(function (e) {
            if (e.which === 13) {
                //passcode = $passcodeOnly.val();
                fnValidatePassCode($passcodeOnly.val(), $passcodeOnly);
            }
        });
               
        $(document).keypress(function (e) {
            if (e.which == 13) {
                //if ($("#fromDate").val() != "" || $("#toDate").val() != "" || $("#txtSearch").val() != "")
                fnGetSearchData();
            }
        });


        $(window).off('app.engineerProjectSheet.loggedIn', onLoggedIn);
        $(window).on('app.engineerProjectSheet.loggedIn', onLoggedIn);

        $(window).off('app.qualityModule.getQualityInspectionStatus', fnOnQualityInspectionStatusChanged);
        $(window).on('app.qualityModule.getQualityInspectionStatus', fnOnQualityInspectionStatusChanged);


        $(window).resize(function () {
            var windowWidth = $(window).width();

            if (windowWidth >= 1024) {
                $('#detail-planned-goals').find('table.gradient').css('width', (windowWidth - 40) + 'px');
            }

            $('.tbl-content').slimScroll({ destroy: true });
            $('#detail-planned-goals').find('.tbl-header').parent().slimScroll({ destroy: true });
            $('#ProjectSheetForm .fixed-height').slimScroll({ destroy: true });
            //$('.eco-comment-wrapper').slimScroll({ destroy: true });
            $('.comment-lists-wrapper').slimScroll({ destroy: true });

            fnSlimScroll();
        });
    };

    var ajaxLoader = function () {
        if ($('#loadingDiv').length == 0) {
            $('body').append($('<div id = "loadingDiv"><i class="fa fa-refresh fa-spin fa-3x fa-fw"></i><span class="sr-only">Loading...</span>'));
        }
        $('#loadingDiv').css("width", $('body').width());
        $('#loadingDiv').css("height", $('body').height());

        $('#loadingDiv').hide();  // hide it initially
        $(document).ajaxStart(function () {
            $('#loadingDiv').css("width", $('body').width());
            $('#loadingDiv').css("height", $('body').height());
            $('html, body').css({ 'overflow': 'hidden', 'height': '100%' });
            $('#loadingDiv').show();
        })
        $(document).ajaxStop(function () {
            $('#loadingDiv').hide();
            $('html, body').removeAttr('style');
        });
    };

    var showLoadingDiv = function () {
        $('#loadingDiv').css("width", $('body').width());
        $('#loadingDiv').css("height", $('body').height());
        //$('#loadingDiv').center();
        //$('#loadingDiv').css("height", document.body.clientWidth);
        $('#loadingDiv').show();
    };

    var hideLoadingDiv = function () {
        $('#loadingDiv').hide();
    };

    var fnLoadData = function (e) {
        e.preventDefault();
        var detailOption = $(this).attr("data-tab");
        var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
        var qualityModuleId1 = $('#quality-module-1-id').val();
        var qualityModuleId2 = $('#quality-module-2-id').val();

        var url = "";
        $(".interactive-ui-login").addClass("hidden");
        if (detailOption == "Variant Option") {
            url = "/EngineerProcessSheetSnapShot/GetVariantOptionsByProjectSheet";
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "Home") {
            url = "/EngineerProcessSheetSnapShot/Detail?projectNumber=" + projectSheetId;
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "CBOM") {
            url = "/EngineerProcessSheetSnapShot/GetCBOMByProjectSheet";
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "Pick List") {
            url = "/EngineerProcessSheetSnapShot/GetPickListByProjectSheet";
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "Support Files") {
            url = "/EngineerProcessSheetSnapShot/GetSupportListByProjectSheet";
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "Quality 1") {
            url = "/QualityModuleWorkflow/GetQualityModule1?projectNumber=" + projectSheetId + "&qualityModuleId=" + qualityModuleId1;
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality2').removeClass("active");
            $(this).addClass('active');
        } else if (detailOption == "Quality 2") {
            url = "/QualityModuleWorkflow/GetQualityModule2?projectNumber=" + projectSheetId + "&qualityModuleId=" + qualityModuleId2;
            $(this).parent().find('.cbom').removeClass("active");
            $(this).parent().find('.home').removeClass("active");
            $(this).parent().find('.pick-list').removeClass("active");
            $(this).parent().find('.variant-option').removeClass("active");
            $(this).parent().find('.support-files').removeClass("active");
            $(this).parent().find('.quality1').removeClass("active");
            $(this).addClass('active');
        }

        fnGetData(url, projectSheetId, detailOption).done(function () {
            if (detailOption == "Variant Option") {
                $.ajax({
                    url: "/EngineerProcessSheetSnapShot/GetTruckImage?projectNumber=" + projectSheetId
                }).done(function (response) {
                    $(".division1 img").attr("src", response);
                });
            }

            if (detailOption == "Quality 1") {
                $(".interactive-ui-login").removeClass("hidden");
            }

            if (detailOption == "Quality 2") {
                $(".interactive-ui-login").removeClass("hidden");
            }
        });
       
    };
    var fnPrint = function (e) {
        e.preventDefault();
        var projectSheetNumber = $("#projectSheetId").val();
        return $.get("/QualityModuleWorkflow/GetVariantOptionPdf", { projectSheetId: projectSheetNumber }, function (base64response) {

            if (base64response == null || base64response.length == 0) {
                var message = 'Request Not Valid';
                swalAlert(message);

            }
            else {
                debugger;
                const blob = base64ToBlob(base64response, 'application/pdf');
                const url = URL.createObjectURL(blob);
                window.open(url, "_blank", 'scrollbars=1,height=600,width:800');
            }
        }).fail(function (error) {
            var message = 'Error on Requesting Issues Print';
            //swalAlert(message);

        });
            
        // alert("print selected");
    };
    var base64ToBlob = function (base64, type = "application/octet-stream") {
        const binStr = atob(base64);
        const len = binStr.length;
        const arr = new Uint8Array(len);
        for (let i = 0; i < len; i++) {
            arr[i] = binStr.charCodeAt(i);
        }
        return new Blob([arr], { type: type });
    }

    var fnChangeStation = function (e) {
        e.preventDefault();
        var id = '#' + $(this).attr('current-station');
        if ($(this).attr('current-station') == "planned-offline-goals") {
            $(id).hide();
            $('#planned-set-goals').show();
        } else {
            $(id).hide();
            $('#planned-offline-goals').show();
        }
    };

    var fnGetData = function (url, projectSheetId, page, folderPath) {
        return $.get(url, { projectSheetId: projectSheetId, folderPath: folderPath }, function (response) {
            debugger;
            currentPage = 1;
            $(document).find('div .table-detail').html('');
            $(document).find('div .table-detail').html(response);
            if (page === "Support Files") fnGenerateBreadCrumbs(folderPath);
            if (getParameterByName("pageName") == "scan") {
                if (page != undefined && page !== "Home" && page !== "Quality 1" && page !== "Quality 2") {
                    currentPage = 1;
                    $(".pagination-Popup").show();
                    totalArticles = $("#ModelCount").val();
                    var hasRemainder = (totalArticles % articleLimit);
                    totalPages = parseInt(totalArticles / articleLimit);
                    totalPages = (hasRemainder > 0) ? (totalPages + 1) : totalPages;
                    changePage();
                }
                else {
                    $(".pagination-Popup").hide();
                }
            }
            else {
                $(".pagination-Popup").hide();
            }
            fnSlimScroll();

        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            //return false;
        });
    };

    var changePage = function () {
        //$articles.hide();
        $("#scrollbar tr").each(function () {
            //if($(this).hasClass('articles'))
            //{
            $(this).hide();
            //}
        })
        $currentPage.html(currentPage);
        for (var i = 1; i <= articleLimit; i++) {
            $(($(document).find(".articles")[currentPage * articleLimit - i])).show();
            $(($(document).find(".articles")[currentPage * articleLimit - i])).next().show();
        }

        if ($("#scrollbar tr").length <= 2) {
            $("#scrollbar tr").show();
        }
    };

    var fnSlimScroll = function () {
        var scrollTop = $(window).scrollTop();
        var elementOffset = 0;

        //for variant option tab
        if ($('.tbl-header').length > 0) {
            elementOffset = $('.tbl-header').offset().top;
        }

        //for home tab
        var rightSectionHeight = 0;
        var leftSectionHeight = 0
        if ($(document).find('.button-wrapper .home').hasClass('active')) {

            leftSectionHeight = $(window).height() - $('#ProjectSheetForm .fixed-height').offset().top - 25;
            $('#ProjectSheetForm .fixed-height').slimScroll({
                size: '24px',
                width: '100%',
                height: leftSectionHeight + 'px',
                alwaysVisible: true,
                touchScrollStep: touchScrollStep
            });

            $('.comment-section').css({ height: leftSectionHeight });
            //$('.eco-comment').slimScroll({
            //    size: '20px',
            //    color: '#000',
            //    //height: '30px',
            //    height: (leftSectionHeight - 320) + 'px',
            //    width: '100%',
            //    alwaysVisible: true,
            //    touchScrollStep: touchScrollStep
            //});

            $('.comment-lists-wrapper').slimScroll({
                size: '20px',
                color: '#ffffff',
                height: (leftSectionHeight - 77) + 'px',
                width: '100%',
                alwaysVisible: true,
                touchScrollStep: touchScrollStep
            });
        }

        var distance = (elementOffset - scrollTop);
        var tableHeight = $(window).height() - distance - $('.tbl-header').height();

        var _horiheight = $(window).width() <= 768 ? 360 : tableHeight - 70 + 200;//to fixed scroll going down issue
        $('#detail-planned-goals').find('.tbl-header').parent().slimScroll({
            size: '14px',
            width: '100%',
            axis: 'x',
            height: _horiheight + 'px',
            alwaysVisible: true,
            touchScrollStep: touchScrollStep
        });


        setTimeout(function () {
            var headerWidth = $('#detail-planned-goals').find('.tbl-header > table').width();
            if ($('.button-wrapper .variant-option').hasClass('active')) {
                tableHeight = tableHeight - 20;
            }
            if ($('.button-wrapper .support-files').hasClass('active')) {
                if (getParameterByName("pageName") == "scan") {
                    tableHeight = tableHeight - 70;
                } else {
                    tableHeight = tableHeight - 120;
                }
                
            }
            var _height = $(window).width() <= 768 ? 360 - 70 : tableHeight - 70;//to fixed scroll going down issue
            $('div .table-detail .tbl-content').slimScroll({
                size: '24px',
                //color: '#ffffff',
                width: headerWidth + 'px', //'950px',
                height: _height + 'px',
                alwaysVisible: true,
                //railVisible: true,
                touchScrollStep: touchScrollStep
            });
        }, 500);
    };

    var fnSearch = function (e) {
        e.preventDefault();
        $('#projectNumber').val('');
        $('.search-result').html('');
        overlay = document.querySelector('#search-planned-goals');
        $('.search-result-wrapper').hide();
        toggleOverlay();
    };

    var fnGetSearchDetail = function (e) {
        e.preventDefault();
        //var projectNumber = $(this).attr('data-id');
        projectNumber = $(this).attr('data-id');
        var currentStateId = '#' + $(this).parent().attr('state-for');

        //$(currentStateId).hide();

        if (projectNumber == undefined || !projectNumber) {
            return;
        }

        fnGetQualityInspectionStatus();

        $(document).find('div .table-detail').html('');
        //$('#detail-planned-goals').show();
        $('#search-planned-goals').removeClass("open");
        $('#search-planned-goals').addClass("close");
        overlay = document.querySelector('#detail-planned-goals');
        toggleOverlay();
        $('html, body').addClass('noScroll');
        $('#detail-planned-goals').find('#projectSheetId').val(projectNumber);
        $.get('/EngineerProcessSheetSnapShot/GetTruckFamilyName', { projectSheetId: projectNumber }, function (response) {
            $('#detail-planned-goals').find('#projectSheetData').html('');
            $('#detail-planned-goals').find('#projectSheetData').html(response.data + "-" + projectNumber);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });

        var url = "/EngineerProcessSheetSnapShot/Detail?projectNumber=" + projectNumber;
        $(document).find('.variant-option').removeClass("active");
        $(document).find('.cbom').removeClass("active");
        $(document).find('.pick-list').removeClass("active");
        $(document).find('.support-files').removeClass("active");
        $(document).find('.home').addClass('active');

        fnGetData(url, projectNumber);

        $('#detail-planned-goals').find('#back').attr('state-for', currentStateId);
        $('#detail-planned-goals').find('#back').attr('data-url', "search-page");
    };

    var fnGetSearchData = function () {
        //e.preventDefault();
        var searchVal = $('#projectNumber').val();
        $.get('/EngineerProcessSheetSnapShot/GetDataByProjectNumber', { projectNumber: searchVal }, function (response) {
            $('.search-result').html('');
            $('.search-result').html(response);
            $('.search-result-wrapper').show();
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });
    };

    var fnBack = function (e) {
        e.preventDefault();
        var nextPage = '.' + $(this).attr('data-url');
        var currentState = $(this).attr('state-for');
        $(document).find('.support-files').removeClass("active");
        $(document).find('.cbom').removeClass("active");
        $(document).find('.pick-list').removeClass("active");
        $(document).find('.variant-option').removeClass("active");
        $(document).find('.home').removeClass("active");
        $(document).find('.quality1').removeClass("active");
        $(document).find('.quality2').removeClass("active");


        if ($(this).attr('data-url') == "first-page") {
            //$(currentState).show();
            //$('#detail-planned-goals').hide();
            toggleOverlay();
        } else if ($(this).attr('data-url') == "search-page") {
            $('#detail-planned-goals').find('#projectSheetData').html('');
            $('#detail-planned-goals').removeClass("open");
            $('#search-planned-goals').removeClass("close");
            $('#search-planned-goals').addClass("open");
            overlay = document.querySelector('#search-planned-goals');
        } else if ($(this).attr('data-url') == "search-planned-goals") {
            $("#passcode").val("");
            $('#passcode-overlay').removeClass("open");
            $('#detail-planned-goals').removeClass("close");
            $('#detail-planned-goals').addClass("open");
            overlay = document.querySelector('#detail-planned-goals');
        } else if ($(this).attr('data-url') == "detail-page") {
            $("#passcode").val("");
            $('#passcode-overlay').removeClass("open");
            $('#detail-planned-goals').removeClass("close");
            $('#detail-planned-goals').addClass("open");
            overlay = document.querySelector('#detail-planned-goals');
        } 
        else if ($(this).attr('data-url') == "qa-login-page") {
            $("#passcode").val("");
            $('#passcode-overlay').removeClass("open");
            $('#detail-planned-goals').removeClass("close");
            $('#detail-planned-goals').addClass("open");
            overlay = document.querySelector('#detail-planned-goals');
        }    
        else if ($(this).attr('data-url') == "loggedin-page") {
            //$("#passcode").val("");
            //$('#passcode-overlay').removeClass("open");
            //$('#detail-planned-goals').removeClass("close");
            //$('#detail-planned-goals').addClass("open");
            //overlay = document.querySelector('#detail-planned-goals');
            fnLogOut();
            toggleOverlay();
        }  

        $('html, body').removeClass('noScroll');

    };

    var fnToggleQualityStatusClass = function (status, selector$) {
        switch (status) {
            case QualityStatusConstants.NOT_STARTED:
                selector$.addClass('quality-inspection-not-started');
                selector$.removeClass('quality-inspection-issue-raised');
                selector$.removeClass('quality-inspection-started');
                selector$.removeClass('quality-inspection-approved');
                break;
            case QualityStatusConstants.ISSUE_RAISED:
                selector$.removeClass('quality-inspection-not-started');
                selector$.addClass('quality-inspection-issue-raised');
                selector$.removeClass('quality-inspection-started');
                selector$.removeClass('quality-inspection-approved');
                break;
            case QualityStatusConstants.STARTED:
                selector$.removeClass('quality-inspection-not-started');
                selector$.removeClass('quality-inspection-issue-raised');
                selector$.addClass('quality-inspection-started');
                selector$.removeClass('quality-inspection-approved');
                break;
            case QualityStatusConstants.APPROVED:
                selector$.removeClass('quality-inspection-not-started');
                selector$.removeClass('quality-inspection-issue-raised');
                selector$.removeClass('quality-inspection-started');
                selector$.addClass('quality-inspection-approved');
                break;
            default:
                selector$.removeClass('quality-inspection-not-started');
                selector$.removeClass('quality-inspection-issue-raised');
                selector$.removeClass('quality-inspection-started');
                selector$.removeClass('quality-inspection-approved');
        }
    };

    var fnOnQualityInspectionStatusChanged = function (e, args) {
        fnToggleQualityStatusClass(args.status, args.selector$);
    };

    var fnGetQualityInspectionStatus = function () {
        var qualityOfflineId = qualityOffline$.val();
        var finalQualityId = finalQuality$.val();

        var qualityOfflineStatusUrl = "/QualityModuleWorkflow/GetQualityStatus?projectNumber=" + projectNumber + "&qualityModuleId=" + qualityOfflineId;
        var finalQualityStatusUrl = "/QualityModuleWorkflow/GetQualityStatus?projectNumber=" + projectNumber + "&qualityModuleId=" + finalQualityId;

        // Get Quality Inspection Status for Quality Offline
        $.get(qualityOfflineStatusUrl)
            .then(function (res) {
                fnToggleQualityStatusClass(res.data.Status || '', qualityOfflineMenu$);
            })
            .fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                swal({
                    text: message,
                    showCancelButton: true,
                    cancelButtonClass: 'btn-secondary waves-effect',
                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                });
                return false;
            });

        // Get Quality Inspection Status for Final Quality
        $.get(finalQualityStatusUrl)
            .then(function (res) {
                fnToggleQualityStatusClass(res.data.Status || '', finalQualityMenu$);
            })
            .fail(function (err) {
                var message = "Error occurred. Query cannot be processed.";
                swal({
                    text: message,
                    showCancelButton: true,
                    cancelButtonClass: 'btn-secondary waves-effect',
                    confirmButtonClass: 'btn-danger waves-effect waves-light'
                });
                return false;
            });
    };

    var fnDetail = function (e) {
        e.preventDefault();
        //var projectNumber = $(this).attr('data-id');
        $(".interactive-ui-login").addClass("hidden");
        projectNumber = $(this).attr('data-id');
        var currentStateId = '#' + $(this).parent().attr('state-for');

        if (projectNumber == 'undefined' || !projectNumber) {
            return;
        }

        // Get Quality Inspection Status for Quality Offline and Final Quality
        fnGetQualityInspectionStatus();

        //$(currentStateId).hide();

        $(document).find('div .table-detail').html('');

        //$('#detail-planned-goals').show();
        overlay = document.querySelector('#detail-planned-goals');
        toggleOverlay();
        $('html, body').addClass('noScroll');
        $('#detail-planned-goals').find('#projectSheetId').val(projectNumber);
        $.get('/EngineerProcessSheetSnapShot/GetTruckFamilyName', { projectSheetId: projectNumber }, function (response) {
            $('#detail-planned-goals').find('#projectSheetData').html('');
            $('#detail-planned-goals').find('#projectSheetData').html(response.data + "-" + projectNumber);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });

        var url = "/EngineerProcessSheetSnapShot/Detail?projectNumber=" + projectNumber;
        $(document).find('.variant-option').removeClass("active");
        $(document).find('.cbom').removeClass("active");
        $(document).find('.pick-list').removeClass("active");
        $(document).find('.support-files').removeClass("active");
        $(document).find('.home').addClass('active');

        fnGetData(url, projectNumber);

        $('#detail-planned-goals').find('#back').attr('state-for', currentStateId);
        $('#detail-planned-goals').find('#back').attr('data-url', "first-page");
    };

    var transEndEventNames = {
        'WebkitTransition': 'webkitTransitionEnd',
        'MozTransition': 'transitionend',
        'OTransition': 'oTransitionEnd',
        'msTransition': 'MSTransitionEnd',
        'transition': 'transitionend'
    };

    var transEndEventName = transEndEventNames[Modernizr.prefixed('transition')];
    var support = { transitions: Modernizr.csstransitions };

    var getParameterByName = function (name, url) {
        if (!url) {
            url = window.location.href;
        }
        name = name.toLowerCase().replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
            results = regex.exec(url.toLowerCase());
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    };


    function toggleOverlay() { 
        if (classie.has(overlay, 'open')) {
            classie.remove(overlay, 'open');
            classie.add(overlay, 'close');
            var onEndTransitionFn = function (ev) {
                if (support.transitions) {
                    if (ev.propertyName !== 'visibility') return;
                    this.removeEventListener(transEndEventName, onEndTransitionFn);
                }
                classie.remove(overlay, 'close');
            };
            if (support.transitions) {
                overlay.addEventListener(transEndEventName, onEndTransitionFn);
            }
            else {
                onEndTransitionFn();
            }
        }
        else if (!classie.has(overlay, 'close')) {
            classie.add(overlay, 'open');
        } else {
            classie.add(overlay, 'open');
        }
    }



    var fnAddComment = function (e) {
        e.preventDefault();
        var currentStateId = '#' + 'passcode-page';

        projectSheetStationScanLogId = $(this).attr("data-scan-log-id");
        isReasonVisible = $(this).attr("data-is-reason-visible");

        $('#passCode').val('');

        $('#detail-planned-goals').removeClass("open");
        $('#detail-planned-goals').addClass("close");

        overlay = document.querySelector('#passcode-overlay');
        toggleOverlay();

        if ($('#detail-planned-goals #back').attr('data-url') == "search-page"){
            isSearchResult = true;
            $('#passcode-overlay').find('#back').attr('data-url', "search-planned-goals");
        } else {
            isSearchResult = false;
            $('#passcode-overlay').find('#back').attr('data-url', "detail-page");
        }
        $('#passcode-overlay').find('#back').attr('state-for', currentStateId);


    };

   ///---For QA Login------
    var fnLogin = function (e) {
        e.preventDefault();
        var currentStateId = '#' + 'login-passcode-page';

        $('#passCode').val('');

        $('#detail-planned-goals').removeClass("open");
        $('#detail-planned-goals').addClass("close");

        overlay = document.querySelector('#passcode-overlay');
        toggleOverlay();

        $('#passcode-overlay').find('#back').attr('data-url', "qa-login-page");
        $('#passcode-overlay').find('#back').attr('state-for', currentStateId);


    };


    var fnValidatePassCode = function (passcodeArg, $sender) {
        //fnValidatePassCode = function () {
        //passcode = $passcode.val();
        passcodeValue = passcodeArg;
        if (passcodeValue === "") {
            return;
        }
        var model = {
            passCode: passcodeValue
        };

        $.post('/EngineerProcessSheetSnapShot/ValidatePasscode?passCode=' + passcodeValue)
            .done(function (response) {
                if (response.success) {
                    $sender.val("");
                    //$passcode.val("");
                    var mode = $sender.parents('#passcode-overlay').find('#back').attr('data-url');
                    if (mode == 'qa-login-page') {            
                        $(window).trigger('app.engineerProjectSheet.loggedIn', response); //way to pass parameter in trigger
                    } else {
                        fnGetReasonsForComment();
                    }
                } else {
                    var message = response.message +
                        "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        showConfirmButton: false
                    });
                }
            });
    };

    var fnGetReasonsForComment = function () {
        var projectSheetId = $('#Id').val();
        var $commentPopup = $("#commentPopUp");
        $.get('/EngineerProcessSheetSnapShot/GetReasonsForComment', { projectSheetId: projectSheetId })
            .done(function (response) {
                $commentPopup.html('');
                $commentPopup.html(response);
                if (isReasonVisible.toLowerCase() == "true") {
                    setTimeout(function () {
                        $('#add-comment-form .reason-container').show();
                    }, 200)
                }

                $('#passcode-overlay').removeClass("open");

                $commentPopup.css("display", "block");
                $('#comment').keyboard();
            });
    };

    var fnClosePopup = function (e) {
        if (e != undefined) {
            e.preventDefault();
        }
        $("#commentPopUp").css("display", "none");
        fnGetProjectDetail();
    };

    var fnSaveComment = function (e) {
        e.preventDefault();

        var selectedReasonId = "";
        var selectedReasonName = "";

        $(".category-list").each(function (i, v) {
            if ($(v).hasClass("selected")) {
                selectedReasonId = $(v).attr("data-id");
                selectedReasonName = $(v).attr("data-name");
            }
        });
        var projectSheetId = $('#Id').val();
        var comment = $("#add-comment-form #comment").val();

        if (!comment) {
            var message = "Comment is required. <br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
            swal({
                html: message,
                timer: 10000,
                showConfirmButton: false
            });
            return;
        }

        if (isReasonVisible.toLowerCase() == "true" && !selectedReasonId) {
            var message = "Reason is required. <br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
            swal({
                html: message,
                timer: 10000,
                showConfirmButton: false
            });
            return;
        }

        $.post("/EngineerProcessSheetSnapShot/AddComment", { projectScanLogId: projectSheetStationScanLogId, comment: comment, reasonId: selectedReasonId, passcode: passcodeValue })
            .done(function (response) {
                if (response.success) {
                    projectSheetStationScanLogId = "";
                    passcodeValue = "";
                    $("#add-comment-form #comment").val('');

                    $("#commentPopUp").css("display", "none");


                    var message = response.message;// + "<br/ ><span class='success'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        showCancelButton: false,
                        confirmButtonClass: 'btn-danger waves-effect waves-light'
                    });
                    fnGetProjectDetail();

                } else {
                    var message = response.message + "<br/ ><span class='error'>Please click anywhere in the screen to close the popup.</span>";
                    swal({
                        html: message,
                        timer: 10000,
                        showConfirmButton: false
                    });
                }
            });
    };

    var fnGetProjectDetail = function () {
        $(document).find('div .table-detail').html('');
        $('#detail-planned-goals').removeClass("open");
        $('#detail-planned-goals').removeClass("close");
        overlay = document.querySelector('#detail-planned-goals');
        toggleOverlay();
        $('html, body').addClass('noScroll');
        $('#detail-planned-goals').find('#projectSheetId').val(projectNumber);
        $.get('/EngineerProcessSheetSnapShot/GetTruckFamilyName', { projectSheetId: projectNumber }, function (response) {
            $('#detail-planned-goals').find('#projectSheetData').html('');
            $('#detail-planned-goals').find('#projectSheetData').html(response.data + "-" + projectNumber);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            swal({
                text: message,
                showCancelButton: true,
                cancelButtonClass: 'btn-secondary waves-effect',
                confirmButtonClass: 'btn-danger waves-effect waves-light'
            });
            return false;
        });

        var url = "/EngineerProcessSheetSnapShot/Detail?projectNumber=" + projectNumber;
        $(document).find('.variant-option').removeClass("active");
        $(document).find('.cbom').removeClass("active");
        $(document).find('.pick-list').removeClass("active");
        $(document).find('.support-files').removeClass("active");
        $(document).find('.home').addClass('active');

        fnGetData(url, projectNumber);
        if (isSearchResult) {
            $('#detail-planned-goals').find('#back').attr('state-for', "search-planned-goals");
            $('#detail-planned-goals').find('#back').attr('data-url', "search-page");
        } else {
            $('#detail-planned-goals').find('#back').attr('state-for', "detail-page");
            $('#detail-planned-goals').find('#back').attr('data-url', "first-page");
        }

    };

    var fnGetSupportFiles = function (folderPath) {
        if (!folderPath) folderPath = "";
        var projectSheetId = $('#detail-planned-goals').find('#projectSheetId').val();
        var url = "/EngineerProcessSheetSnapShot/GetSupportListByProjectSheet";
        fnGetData(url, projectSheetId, "Support Files", folderPath);
    };

    var fnGenerateBreadCrumbs = function (folderPath) {
        var truckFamilyName = $("#truckFamilyName").val();
        var dataUrl = "";
        if (folderPath) {
            var breadcrumbs = folderPath.split("/");

            for (i = 0; i < breadcrumbs.length; i++) {
                var breadcrumbName = breadcrumbs[i];

                if (i !== breadcrumbs.length - 1) {
                    if (breadcrumbs[i] != "") {
                        dataUrl += "/" + breadcrumbs[i];

                        $(".table-detail .breadcrumb-wrapper ol").append("<li><a>" + breadcrumbName + "</a></li>");
                        $(".table-detail .breadcrumb-wrapper ol li:last").attr("class", "support-file-directory-breadcrumb");
                        $(".table-detail .breadcrumb-wrapper ol li:last").attr("data-url", dataUrl);
                    }
                } else {
                    $(".table-detail .breadcrumb-wrapper ol").append("<li>" + breadcrumbName + "</li>");
                }
            }
        } else {
            $(".table-detail .breadcrumb-wrapper ol").append("<li>" + truckFamilyName + "</li>");
        }



        //var fileUrl = $(".table-detail tr").last().attr("data-url");
        //if (fileUrl) {
        //    var truckFamilyName = $("#truckFamilyName").val();
        //    var subString = fileUrl.substr(fileUrl.indexOf(truckFamilyName)-1);

        //    var dataUrl = "";

        //    if ($(".table-detail tr").last().find("a").text() == " ") {
        //        var breadcrumbs = subString.split("/");

        //        for (i = 0; i < breadcrumbs.length; i++) {
        //            var breadcrumbName = breadcrumbs[i];

        //            if (i !== breadcrumbs.length - 1) {
        //                dataUrl += "/" + breadcrumbs[i];

        //                $(".table-detail .breadcrumb-wrapper ol").append("<li><a>" + breadcrumbName + "</a></li>");
        //                $(".table-detail .breadcrumb-wrapper ol li:last").attr("class", "support-file-directory-breadcrumb");
        //                $(".table-detail .breadcrumb-wrapper ol li:last").attr("data-url", dataUrl);
        //            } else {
        //                $(".table-detail .breadcrumb-wrapper ol").append("<li>" + breadcrumbName + "</li>");
        //            }
        //        }

        //        $(".table2 tbody tr").remove();
        //        $(".table2 tbody").append("<tr><td>" + "No Records Found" + "</td></tr>");
        //        $(".table2 tbody").find("td").addClass("no-records");
        //    } else {
        //        if (!folderLocationUrl) {
        //            //Need to show truck family name only in breadcrumb
        //            $(".table-detail .breadcrumb-wrapper ol").append("<li>" + truckFamilyName + "</li>");
        //        } else {
        //            var breadcrumbs = subString.split("/");

        //            for (i = 0; i < breadcrumbs.length - 1; i++) {
        //                var breadcrumbName = breadcrumbs[i];

        //                if (i !== breadcrumbs.length - 2) {
        //                    dataUrl += "/" + breadcrumbs[i];

        //                    $(".table-detail .breadcrumb-wrapper ol").append("<li><a>" + breadcrumbName + "</a></li>");
        //                    $(".table-detail .breadcrumb-wrapper ol li:last").attr("class", "support-file-directory-breadcrumb");
        //                    $(".table-detail .breadcrumb-wrapper ol li:last").attr("data-url", dataUrl);
        //                } else {
        //                    $(".table-detail .breadcrumb-wrapper ol").append("<li>" + breadcrumbName + "</li>");
        //                }
        //            }
        //        }
        //    }
        //}

       
    };
    var onLoggedIn = function (e, args) {
        $("#passcode").val("");
        $('#passcode-overlay').removeClass("open");
        $('#detail-planned-goals').removeClass("close");
        $('#detail-planned-goals').addClass("open");
        overlay = document.querySelector('#detail-planned-goals');

        loggedInUser = {
            name: args.name,
            username: args.username,
            userId: args.userId,
            modules: args.modules.slice(0)
        };
        $('#loggedInUser').text(args.name);
        $('#loggedInLbl').show();
        $('#btnLogin').hide();
        $('#btnLogOut').show();
        $('#detail-planned-goals').find('#back').attr('data-url', "loggedin-page");
        $('#loggedInUser').show();
    };

    var getLoggedInUser = function () {
        return loggedInUser;
    };

    var fnLogOut = function () {
        loggedInUser = {};
        $('#btnLogin').show();
        $('#btnLogOut').hide();
        $('#loggedInLbl').hide();
        $('#loggedInUser').hide();
        $(window).trigger('app.engineerProjectSheet.onLogOut');
    };
    

    return {
        onDocumentReady: onDocumentReady,
        getLoggedInUser: getLoggedInUser
    };
}(jQuery));

jQuery(app.engineerProjectSheet.onDocumentReady);
