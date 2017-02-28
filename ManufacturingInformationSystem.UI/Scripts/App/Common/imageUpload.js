if (!window.app) {
    window.app = {};
}
window.app.imageUpload = (function ($) {
    var tfm_path = '/Scripts/tinymce';
    var editor;
    var showEditor = false;
    var givenProfile = "default";
    var init = function (showHide,_profile) {
        showEditor = showHide;
        givenProfile = _profile;
       
        initEvent();
    },
    initEvent = function () {
        tinymce.init({
            theme: "modern",
            mode: "specific_textareas",
            selector: '#Description',
            height: "400",
            plugins: [
       "advlist autolink lists link image charmap print preview hr anchor pagebreak",
       "searchreplace wordcount visualblocks visualchars code fullscreen",
       "insertdatetime media nonbreaking save table contextmenu directionality",
       "emoticons template paste textcolor"
            ],
            toolbar1: "insertfile undo redo | styleselect | bold italic | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image",
            toolbar2: "print preview media | forecolor backcolor emoticons",
            image_advtab: true,
            templates: [
                { title: 'Test template 1', content: 'Test 1' },
                { title: 'Test template 2', content: 'Test 2' }
            ],
            external_plugins: {
                // 'tinyfilemanager.net': '/Scripts/tinymce/plugins/tinyfilemanager.net/plugin.js'
            },
            image_advtab: true,
            file_picker_callback: function (callback, value, meta) {
                openManager(editor, callback, givenProfile);
            },
            file_picker_types: 'file image media',
            setup: function (ed) {
                ed.on('init', function (e) {
                    if (!showEditor) {
                        e.target.hide();
                    }
                });
            }
        }).then(function (editors) {
            editor = editors[0];
        });

        $(".btn-Image-Upload").on("click", function () {
            var profileName = $(this).attr('data-profile');
            var imgUrl = $(this).attr('data-img');
            var prevImg = $(this).attr('data-preview');
            var image_container=$(this).attr('data-img-container')

            openManager(editor, function (response) {
                var link = response;
                var aTag = document.createElement('a'); 
                aTag.href = link;                       
                var url_pathname = aTag.pathname;
                if (prevImg != undefined) {
                    $('.'+image_container).css("display", "block");
                   
                    $('#' + prevImg).attr('src', url_pathname);
                    //$('.ImgUrl').val(url_pathname);
                    //$('#prevImg').attr('src', url_pathname);
                }
                $('.' + imgUrl).val(url_pathname);
            }, profileName);
        });
    },
    
    openManager = function (editor, callback, profile) {
        editor.windowManager.open(
        {
            title: 'File Manager',
            file: tfm_path + '/dialog.aspx?editor=' + editor.id + '&profile=' + profile,
            filetype: 'all',
            classes: 'tinyfilemanager.net',
            width: 900,
            height: 600,
            inline: 0
        }, {
            callback: callback
        });
    }
    return {
        init: init
    };

}(jQuery));
//jQuery(app.imageUpload.init());