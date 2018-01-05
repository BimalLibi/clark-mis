/// <reference path="../../jquery-2.1.1.min.js" />


if (!window.app) {
    window.app = {};
}

window.app.userCreate = (function ($) {
    var message = "";
    var isEditUpdate = false;
    var selectedrowId = "";
    var defaultModal = {
        FirstName: '',
        LastName: '',
        Email: '',
        RoleIds: '',
        IsActive: '',
        UserName: '',
        CellPhone: '',
        CellPhoneProvider: '',
        UserNotificationMatrixList: []
    };

    var messageFunc = function () { return message; };
    var onDocumentReady = function () {
        initEvent();
        initUI();
    },
    initEvent = function () {
        $('#roles').select2({
            placeholder: "Select a Role",
            width: "100%"
        });

        var selectedRoles = $("#SelectedRoleIds").val();
        if (selectedRoles != "" && selectedRoles != undefined) {
            $("#roles").val(selectedRoles.split(',')).trigger('change');
        }

        window.onbeforeunload = confirmExit;

    },
    confirmExit = function () {
        var _isDirty = fnIsAnytingChangedInForm();
        if (!_isDirty) {
            if (!isEditUpdate) {
                return "Do you wish to discard the changes?";
            }
        }
    }
    initUI = function () {
        $(document).on('click', '#btn_Save', fnCreateUser);
        $(document).on('click', '#btn_Cancel', function () {
            document.location.href = "/UserManagement";
        });
        $(document).on('click', '#btn_Update', fnEditUser);
        $("#warning-box").find(".btn-Ok").on('click', fnupdaterow);
        $(document).on('blur', "#Email", fnEmailValidator);
        $(document).on('blur', "#CellPhone", fnCellPhoneValidator);
        $(document).on('change', "#CellPhoneProvider", fnCellPhoneProviderValidator);

        $("#success-box").find(".mb-control-close").on('click', function (e) {
            e.preventDefault();
            window.location.href = "/UserManagement/Index";
        });

        $(document).off('click', '#btn-addtotable');
        $(document).on('click', '#btn-addtotable', addNewRow);
        $(document).on('click', '#user-notification-list .delete', deleteRow);
        fnUpdateInitialModalValues();
        fnCheckAllSelection();
        var index = 2;
        $('<option value="allCategory">' + 'All Category' + '</option>').insertBefore("#andoncategory option:nth-child(" + index + ")");
        $('<option value="allIssueLevel">' + 'All Issue Level' + '</option>').insertBefore("#andoncolor option:nth-child(" + index + ")");
        $('<option value="allLocation">' + 'All Line' + '</option>').insertBefore("#andonlocation option:nth-child(" + index + ")");
    },
    initValidation = function (frmDialog) {
        var form = frmDialog.find('div.modal-body').find("form");
        form.removeData('validator');
        form.removeData('unobtrusiveValidation');
    },
    fnUpdateInitialModalValues = function () {
        defaultModal.FirstName = $("#FirstName").val();
        defaultModal.LastName = $("#LastName").val();
        defaultModal.Email = $("#Email").val();
        defaultModal.RoleIds = $("#roles").val();
        defaultModal.IsActive = $('#IsActive').prop('checked');
        defaultModal.UserName = $('#userName').val();
        defaultModal.CellPhone = $('#CellPhone').val();
        defaultModal.CellPhoneProvider = $('#CellPhoneProvider').val();
        defaultModal.UserNotificationMatrixList = [];

        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            var notificationModel = {
                AndOnCategoryId: $(v).find(".category").attr("data-categoryid"),
                AndOnLocationId: $(v).find(".line").attr("data-locationid"),
                AndOnIssueLevelId: $(v).find(".color").attr("data-colorid")
            };
            defaultModal.UserNotificationMatrixList.push(notificationModel);
        });
    },
    fnEmailValidator = function () {
        var regex = /^[a-z][a-zA-Z0-9_]*(\.[a-zA-Z][a-zA-Z0-9_]*)?@[a-z][a-zA-Z-0-9]*\.[a-z]+(\.[a-z]+)?$/;

        if (!regex.test($("#Email").val())) {
            $(".field-validation-valid").each(function () {
                if ($(this).attr("data-valmsg-for") == "Email") {

                    $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                    $(this).html("<span for='Email'>Please enter a valid email.</span>");
                }
                return;
            })
        }
    },
    fnCellPhoneValidator = function () {
        if ($("#CellPhone").val() != "") {
            var regex = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
            if (regex.test($("#CellPhone").val()) == false) {
                $(".field-validation-valid").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhone") {
                        $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                        $(this).html("<span for='CellPhone'>Please enter a valid phone number.</span>");
                    }
                    return;
                })
            }
            else
            {
                $(".field-validation-error").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhone") {
                        $(this).removeClass("field-validation-error").addClass("field-validation-valid");
                        $(this).html("");
                    }
                    return;
                })
            }
        }
    },
    fnCellPhoneProviderValidator = function () {
        if ($("#CellPhoneProvider").val() != "") {
            $(".field-validation-error").each(function () {
                if ($(this).attr("data-valmsg-for") == "CellPhoneProvider") {
                    $(this).removeClass("field-validation-error").addClass("field-validation-valid");
                    $(this).html("");
                }
            })
        }
    },
    validateForm = function () {
        $.validator.addMethod("regx", function (value, element, regexpr) {
            //console.log(element);
            if (element.id == "FirstName" || element.id == "LastName") {
                message = "Invalid Datatype. Please enter alphabets only.";
                return this.optional(element) || regexpr.test(value);
            } else if (element.id == "Email") {
                //console.log("Email");
                message = "Please enter a valid email.";
                return this.optional(element) || regexpr.test(value);
            }
        }, messageFunc);

        var form = $("#UserCreateForm");
        form.validate({
            ignore: [],
            rules: {
                FirstName: {
                    required: true,
                    regx: /^[a-zA-Z0-9 ]+$/
                },
                LastName: {
                    required: true,
                    regx: /^[a-zA-Z0-9 ]+$/
                },
                Email: {
                    required: true,
                    regx: /^[+a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/i,
                    minlength: 2
                    //regx: /^[a-zA-Z ]*$/
                },
                roles: {
                    required: true
                }
            },
            errorPlacement: function (error, element) {
                error.appendTo(element.parent());
                //error.appendTo('.validation-error-message');
            },
            highlight: function (element) {
                $(element).addClass('error-input')
            },
            unhighlight: function (element) {
                $(element).removeClass('error-input')
            }
        });
    },
    fnCreateUser = function (e) {
        e.preventDefault();
        jQuery.ajaxSettings.traditional = false;
        var form = $("#UserCreateForm");
        if (!form.valid()) {
            return;
        }
        isEditUpdate = true;

        var isActive = $('#IsActive').prop('checked');
        var regex = /^[a-z][a-zA-Z0-9_]*(\.[a-zA-Z][a-zA-Z0-9_]*)?@[a-z][a-zA-Z-0-9]*\.[a-z]+(\.[a-z]+)?$/;
        var regexForPhone = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
        var validEmail = true;

        if (regex.test($("#Email").val()) == false) {
            validEmail = false;
            $(".field-validation-valid").each(function () {
                if ($(this).attr("data-valmsg-for") == "Email") {
                $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                    $(this).html("<span for='Email'>Please enter a valid email.</span>");
                }
                return;
            })
        }
        if (!validEmail) {
            return;
        }
        var validPhone = true;

        if ($("#CellPhone").val() != "") {
            if (regexForPhone.test($("#CellPhone").val()) == false) {
                validPhone = false;
                $(".field-validation-valid").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhone") {
                        $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                        $(this).html("<span for='CellPhone'>Please enter a valid phone number.</span>");
                        return;
                    }
                })
            }
        }
        if (!validPhone) {
            return;
        }


        var model = {
            FirstName: $("#FirstName").val(),
            LastName: $("#LastName").val(),
            Email: $("#Email").val(),
            RoleIds: $("#roles").val(),
            IsActive: isActive,
            UserName: $('#userName').val(),
            CellPhone: $('#CellPhone').val(),
            CellPhoneProvider: $('#CellPhoneProvider').val(),
            UserNotificationMatrixList: []
        };

        if (model.CellPhone != "") {
            if (model.CellPhoneProvider == "") {
                $(".field-validation-valid").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhoneProvider") {
                        $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                        $(this).html("<span for='CellPhoneProvider'>This field is required.</span>");
                        validPhone = false;
                        return;
                    }
                })
            }
        }
        if (model.CellPhoneProvider != "" && model.CellPhone == "") {
            validPhone = false;
            $(".field-validation-valid").each(function () {
                if ($(this).attr("data-valmsg-for") == "CellPhone") {
                    $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                    $(this).html("<span for='CellPhone'>This field is required.</span>");

                    return;
                }
            })
        }

        if (!validPhone) {
            return;
        }

        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            var notificationModel = {
                AndOnCategoryId: $(v).find(".category").attr("data-categoryid"),
                AndOnLocationId: $(v).find(".line").attr("data-locationid"),
                AndOnIssueLevelId: $(v).find(".color").attr("data-colorid")
            };
            model.UserNotificationMatrixList.push(notificationModel);
        });

        _isDirty = false;
        $.ajax({
            type: 'POST',
            url: '/UserManagement/SaveUser',
            data: JSON.stringify({ model: model }),
            contentType: "application/json;charset=utf-8"
        }).done(function (response) {
            var title = response.success == true ? "Success" : "Warning";

            if (response.message.toLowerCase().indexOf("error") != -1) {
                title = response.success == true ? "Success" : "Error";
            }

            message = response.message;
            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            $('#loadingDiv').hide();
            notification(message, title);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            notification(message, "error");
            return false;
        });
    },
    fnEditUser = function (e) {
        e.preventDefault();

        isEditUpdate = true;
        jQuery.ajaxSettings.traditional = false;
        validPhone = true;
        var form = $("#UserCreateForm");

        if (!form.valid()) {
            return;
        }
        var isActive = $('#IsActive').prop('checked');
        var regex = /^[a-z][a-zA-Z0-9_]*(\.[a-zA-Z][a-zA-Z0-9_]*)?@[a-z][a-zA-Z-0-9]*\.[a-z]+(\.[a-z]+)?$/;
        var regexForPhone = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
        if (!regex.test($("#Email").val())) {
            $(".field-validation-valid").each(function () {
                if ($(this).attr("data-valmsg-for") == "Email") {
                    $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                    $(this).html("<span for='Email'>Please enter a valid email.</span>");

                    return;
                }
            })
        }
        if ($("#CellPhone").val() != "") {
            if (regexForPhone.test($("#CellPhone").val()) == false) {
                validPhone = false;
                $(".field-validation-valid").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhone") {
                        $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                        $(this).html("<span for='CellPhone'>Please enter a valid phone number.</span>");
                        return;
                    }
                })
            }
        }
        if (!validPhone) {
            return;
        }

        var model = {
            Id: $('#applicationUser-id').attr('data-userid'),
            FirstName: $("#FirstName").val(),
            LastName: $("#LastName").val(),
            Email: $("#Email").val(),
            RoleIds: $("#roles").val(),
            IsActive: isActive,
            UserName: $('#userName').val(),
            CellPhone: $('#CellPhone').val(),
            CellPhoneProvider: $('#CellPhoneProvider').val(),
            UserNotificationMatrixList: []
        };

        if (model.CellPhone != "") {
            if (model.CellPhoneProvider == "") {
                $(".field-validation-valid").each(function () {
                    if ($(this).attr("data-valmsg-for") == "CellPhoneProvider") {
                        $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                        $(this).html("<span for='CellPhoneProvider'>This field is required.</span>");
                        validPhone = false;
                        return;
                    }
                })
            }
        }
        if (model.CellPhoneProvider != "" && model.CellPhone == "") {
            validPhone = false;
            $(".field-validation-valid").each(function () {
                if ($(this).attr("data-valmsg-for") == "CellPhone") {
                    $(this).removeClass("field-validation-valid").addClass("field-validation-error");
                    $(this).html("<span for='CellPhone'>This field is required.</span>");

                    return;
                }
            })
        }

        if (!validPhone) {
            return;
        }

        var notificationModel = {};
        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            notificationModel = {
                AndOnCategoryId: $(v).find(".category").attr("data-categoryid"),
                AndOnLocationId: $(v).find(".line").attr("data-locationid"),
                AndOnIssueLevelId: $(v).find(".color").attr("data-colorid")
            };
            model.UserNotificationMatrixList.push(notificationModel);
        });
        $.ajax({
            type: 'POST',
            url: '/UserManagement/SaveUser',
            data: JSON.stringify({ model: model }),
            contentType: "application/json;charset=utf-8"
        }).done(function (response) {
            var title = response.success == true ? "Success" : "Warning";

            if (response.message.toLowerCase().indexOf("error") != -1) {
                title = response.success == true ? "Success" : "Error";
            }

            message = response.message;
            $('#loadingDiv').hide();

            buttonClass = response.success == true ? "btn-success" : "btn-danger";
            notification(message, title);
        }).fail(function (err) {
            var message = "Error occurred. Query cannot be processed.";
            notification(message, "error");
            return false;
        });
    },
    fnCheckAllSelection = function (e) {
        $("#andoncategory,#andoncolor,#andonlocation").change(function () {
            if ($("#andoncategory").val() == 'allCategory' && $("#andoncolor").val() == 'allIssueLevel' && $("#andonlocation").val() == 'allLocation') {
                var message = "You cannot select all category, all issue level and all line.";
                notification(message, "error");
                $("#andoncolor").val('');
                $("#andonlocation").val('');
                $("#andoncategory").val('');
                return false;
            }
            else {
                return true;
            }
        });

    },
    addNewRow = function (e) {
        e.preventDefault();
        var form = $("#UserCreateForm");
        var category = form.find('#andoncategory').val();
        var color = form.find('#andoncolor').val();
        var location = form.find('#andonlocation').val();
        var categoryVal = form.find('#andoncategory option:selected').text();
        var colorVal = form.find('#andoncolor option:selected').text();
        var locationVal = form.find('#andonlocation option:selected').text();
        var index = $('#user-notification-list tbody tr').length;
        var nextIndex = index + 1;

        if (category != "" && color != "" && location != "") {
            var isDuplicate = false;
            $("#user-notification-list > tbody  > tr").each(function (i, v) {
                var existingCategory = $(v).find(".category").attr("data-categoryid");
                var existingColor = $(v).find(".color").attr("data-colorid");
                var existingLine = $(v).find(".line").attr("data-locationid");

                if (existingCategory == category && existingColor == color && existingLine == location) {
                    isDuplicate = true;
                }
            });
            if (isDuplicate) {
                notification("Duplicate entry not allowed", "Error");
            }
            else {
                if (category == "allCategory" || location == "allLocation"
                    || color == "allIssueLevel") {
                    if (category == "allCategory") {
                        var allCategoryList = document.getElementById('andoncategory');
                        for (var i = 2; i < allCategoryList.length; i++) {
                            var allCategory = allCategoryList[i].value;
                            var allCategoryText = allCategoryList[i].text;
                            if (location == "allLocation") {
                                var allLocationList = document.getElementById('andonlocation');
                                for (var j = 2; j < allLocationList.length; j++) {
                                    var allLocation = allLocationList[j].value;
                                    var allLocationText = allLocationList[j].text;
                                    if (color == "allIssueLevel") {
                                        var allIssueLevelList = document.getElementById('andoncolor');
                                        for (var k = 2; k < allIssueLevelList.length; k++) {
                                            var allIssueLevel = allIssueLevelList[k].value;
                                            var allIssueLevelText = allIssueLevelList[k].text;
                                            $('#user-notification-list').append(
                                               "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                           );
                                            nextIndex += 1;
                                        }
                                    }
                                    else {
                                        var allIssueLevel = color;
                                        var allIssueLevelText = colorVal;
                                        $('#user-notification-list').append(
                                           "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                       );
                                        nextIndex += 1;
                                    }
                                }
                            }
                            else if (color == "allIssueLevel") {
                                var allLocation = location;
                                var allLocationText = locationVal;
                                var allIssueLevelList = document.getElementById('andoncolor');
                                for (var k = 2; k < allIssueLevelList.length; k++) {
                                    var allIssueLevel = allIssueLevelList[k].value;
                                    var allIssueLevelText = allIssueLevelList[k].text;
                                    $('#user-notification-list').append(
                                       "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                   );
                                    nextIndex += 1;
                                }
                            }
                            else {
                                var allIssueLevel = color;
                                var allIssueLevelText = colorVal;
                                var allLocation = location;
                                var allLocationText = locationVal;
                                $('#user-notification-list').append(
                                   "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                               );
                                nextIndex += 1;
                            }
                        }
                    }
                    else if (location == "allLocation" || color == "allIssueLevel") {
                        var allCategory = category;
                        var allCategoryText = categoryVal;
                        if (location == "allLocation") {
                            var allLocationList = document.getElementById('andonlocation');
                            for (var j = 2; j < allLocationList.length; j++) {
                                var allLocation = allLocationList[j].value;
                                var allLocationText = allLocationList[j].text;
                                if (color == "allIssueLevel") {
                                    var allIssueLevelList = document.getElementById('andoncolor');
                                    for (var k = 2; k < allIssueLevelList.length; k++) {
                                        var allIssueLevel = allIssueLevelList[k].value;
                                        var allIssueLevelText = allIssueLevelList[k].text;
                                        $('#user-notification-list').append(
                                           "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                       );
                                        nextIndex += 1;
                                    }
                                }
                                else {
                                    var allIssueLevel = color;
                                    var allIssueLevelText = colorVal;
                                    $('#user-notification-list').append(
                                       "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                   );
                                    nextIndex += 1;
                                }
                            }
                        }
                        else if (color == "allIssueLevel") {
                            var allLocation = location;
                            var allLocationText = locationVal;
                            var allIssueLevelList = document.getElementById('andoncolor');
                            for (var k = 2; k < allIssueLevelList.length; k++) {
                                var allIssueLevel = allIssueLevelList[k].value;
                                var allIssueLevelText = allIssueLevelList[k].text;
                                $('#user-notification-list').append(
                                       "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + allCategory + "'>" + allCategoryText + "</td><td class='color' data-colorid='" + allIssueLevel + "'>" + allIssueLevelText + "</td><td class='line' data-locationid='" + allLocation + "'>" + allLocationText + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                                   );
                                nextIndex += 1;
                            }
                        }
                    }
                }
                else {
                    $('#user-notification-list').append(
                    "<tr id=" + nextIndex + "><td>" + nextIndex + "</td><td class='category' data-categoryid='" + category + "'>" + categoryVal + "</td><td class='color' data-colorid='" + color + "'>" + colorVal + "</td><td class='line' data-locationid='" + location + "'>" + locationVal + "</td><td>" + '<button class="btn btn-xs btn-secondary delete" data-id="' + nextIndex + '"><i class="fa fa-trash"></i>Delete</button>' + "</td></tr>"
                );
                }

                notification("Add success", "addsuccess");
            }

            $("#andoncolor").val('');
            $("#andonlocation").val('');
            $("#andoncategory").val('');
        }
        else {
            notification("Please select category, issue level and line", "error");
        }
    },
    fnIsAnytingChangedInForm = function () {
        var model = {
            FirstName: $("#FirstName").val(),
            LastName: $("#LastName").val(),
            Email: $("#Email").val(),
            RoleIds: $("#roles").val(),
            IsActive: $('#IsActive').prop('checked'),
            UserName: $('#userName').val(),
            CellPhone: $('#CellPhone').val(),
            CellPhoneProvider: $('#CellPhoneProvider').val(),
            UserNotificationMatrixList: []
        };

        //$("#user-notification-list > tbody  > tr").each(function (i, v) {
        //    var notificationModel = {
        //        AndOnCategoryId: $(v).find(".category").attr("data-categoryid"),
        //        AndOnLocationId: $(v).find(".line").attr("data-locationid"),
        //        AndOnIssueLevelId: $(v).find(".color").attr("data-colorid")
        //    };
        //    model.UserNotificationMatrixList.push(notificationModel);
        //});
        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            if ($(v).find(".category").attr("data-categoryid") == "allCategory" || $(v).find(".line").attr("data-locationid") == "allLocation"
                || $(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                if ($(v).find(".category").attr("data-categoryid") == "allCategory") {
                    var allCategoryList = document.getElementById('andoncategory');
                    for (var i = 1; i < allCategoryList.length - 1; i++) {
                        var allCategory = allCategoryList[i].value;
                        if ($(v).find(".line").attr("data-locationid") == "allLocation") {
                            var allLocationList = document.getElementById('andonlocation');
                            for (var j = 1; j < allLocationList.length - 1; j++) {
                                var allLocation = allLocationList[j].value;
                                if ($(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                                    var allIssueLevelList = document.getElementById('andoncolor');
                                    for (var k = 1; k < allIssueLevelList.length - 1; k++) {
                                        var allIssueLevel = allIssueLevelList[k].value;
                                        notificationModel =
                                            {
                                                AndOnCategoryId: allCategory,
                                                AndOnLocationId: allLocation,
                                                AndOnIssueLevelId: allIssueLevel
                                            };
                                        model.UserNotificationMatrixList.push(notificationModel);
                                    }
                                }
                                else {
                                    var allIssueLevel = $(v).find(".color").attr("data-colorid");
                                    notificationModel =
                                        {
                                            AndOnCategoryId: allCategory,
                                            AndOnLocationId: allLocation,
                                            AndOnIssueLevelId: allIssueLevel
                                        };
                                    model.UserNotificationMatrixList.push(notificationModel);
                                }
                            }
                        }
                        else if ($(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                            var allLocation = $(v).find(".line").attr("data-locationid")
                            var allIssueLevelList = document.getElementById('andoncolor');
                            for (var k = 1; k < allIssueLevelList.length - 1; k++) {
                                var allIssueLevel = allIssueLevelList[k].value;
                                notificationModel =
                                    {
                                        AndOnCategoryId: allCategory,
                                        AndOnLocationId: allLocation,
                                        AndOnIssueLevelId: allIssueLevel
                                    };
                                model.UserNotificationMatrixList.push(notificationModel);
                            }
                        }
                        else {
                            var allIssueLevel = $(v).find(".color").attr("data-colorid");
                            var allLocation = $(v).find(".line").attr("data-locationid");
                            notificationModel =
                                    {
                                        AndOnCategoryId: allCategory,
                                        AndOnLocationId: allLocation,
                                        AndOnIssueLevelId: allIssueLevel
                                    };
                            model.UserNotificationMatrixList.push(notificationModel);
                        }
                    }
                }
                else if ($(v).find(".line").attr("data-locationid") == "allLocation" || $(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                    var allCategory = $(v).find(".category").attr("data-categoryid");
                    if ($(v).find(".line").attr("data-locationid") == "allLocation") {
                        var allLocationList = document.getElementById('andonlocation');
                        for (var j = 1; j < allLocationList.length - 1; j++) {
                            var allLocation = allLocationList[j].value;
                            if ($(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                                var allIssueLevelList = document.getElementById('andoncolor');
                                for (var k = 1; k < allIssueLevelList.length - 1; k++) {
                                    var allIssueLevel = allIssueLevelList[k].value;
                                    notificationModel =
                                        {
                                            AndOnCategoryId: allCategory,
                                            AndOnLocationId: allLocation,
                                            AndOnIssueLevelId: allIssueLevel
                                        };
                                    model.UserNotificationMatrixList.push(notificationModel);
                                }
                            }
                            else {
                                var allIssueLevel = $(v).find(".color").attr("data-colorid");
                                notificationModel =
                                    {
                                        AndOnCategoryId: allCategory,
                                        AndOnLocationId: allLocation,
                                        AndOnIssueLevelId: allIssueLevel
                                    };
                                model.UserNotificationMatrixList.push(notificationModel);
                            }
                        }
                    }
                    else if ($(v).find(".color").attr("data-colorid") == "allIssueLevel") {
                        var allLocation = $(v).find(".line").attr("data-locationid");
                        var allIssueLevelList = document.getElementById('andoncolor');
                        for (var k = 1; k < allIssueLevelList.length - 1; k++) {
                            var allIssueLevel = allIssueLevelList[k].value;
                            notificationModel =
                                {
                                    AndOnCategoryId: allCategory,
                                    AndOnLocationId: allLocation,
                                    AndOnIssueLevelId: allIssueLevel
                                };
                            model.UserNotificationMatrixList.push(notificationModel);
                        }
                    }
                }
            }
            else {
                notificationModel = {
                    AndOnCategoryId: $(v).find(".category").attr("data-categoryid"),
                    AndOnLocationId: $(v).find(".line").attr("data-locationid"),
                    AndOnIssueLevelId: $(v).find(".color").attr("data-colorid")
                };
                model.UserNotificationMatrixList.push(notificationModel);
            }
        });
        return (JSON.stringify(model) === JSON.stringify(defaultModal));
    },
    deleteRow = function (e) {
        e.preventDefault();
        selectedrowId = $(this).parent().parent().attr("id");
        console.log(selectedrowId)
        $('#cofirm-box').removeAttr('hidden');
        warningBox("Are you Sure you want to delete?", "warning");
        $("#success-box").find(".mb-control-close").on('click', function (e) {
            selectedrowId = 0;
            $('#warning-box').removeClass('open');
        });

    },

    fnupdaterow = function (e) {
        e.preventDefault();
        $('#warning-box').removeClass('open');
        $("#user-notification-list #" + selectedrowId).remove();
        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            $(this).children('td:first').html(i + 1);
            $(v).attr("id", i + 1);
        });
        selectedrowId = 0;
        console.log(selectedrowId)
    },


    validationForDuplicateEntry = function (category, color, location) {
        $("#user-notification-list > tbody  > tr").each(function (i, v) {
            var existingCategory = $(v).find(".category").attr("data-categoryid");
            var existingColor = $(v).find(".color").attr("data-colorid");
            var existingLine = $(v).find(".line").attr("data-locationid");

            if (existingCategory == category && existingColor == color && existingLine == location) {
                return false;
            }
        });

        return true;
    },
    warningBox = function (message, param) {
        $('#warning-box .mb-content').empty();
        $('#warning-box .mb-content').html(message);
        $('#warning-box').addClass('open');

        $('#warning-box .btn-Ok').data("param", JSON.stringify(param));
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

            //$('#warning-box .btn-Ok').data("param", JSON.stringify(param));
        }
    };
    return {
        onDocumentReady: onDocumentReady,
    };

}(jQuery));

jQuery(app.userCreate.onDocumentReady);
