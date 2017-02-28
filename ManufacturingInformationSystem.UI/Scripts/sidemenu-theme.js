//Start window resize js for responsive
//reseting to resize
var windowWidth;
function renderHeight() {
    windowWidth = $(window).width();
    var windowHeight = $(window).height();
    $(window).off('scroll');
}

function menuResponsiveToggle() {
    renderHeight();
    if (windowWidth >= 1024 && windowWidth <= 1365) {
        if (!$("#toggleNav").hasClass("mini-toggle")) {
            $("#toggleNav").addClass("mini-toggle");
            $('.main-content').addClass('collapsed-menu');
        }
    }
}

//Responsive menu toggle in window width 1024 to 1365
$(document).ready(function () {
    menuResponsiveToggle();
});

var width1 = $(window).width(), height1 = $(window).height();
    $(window).off("resize");
    $(window).on("resize", function () {
        renderHeight();
        if (windowWidth < 1024)
        {
            if ($("#toggleNav").hasClass("mini-toggle"))
            {
                $("#toggleNav").removeClass("mini-toggle");
            }
        }
        else
        {
            if (!$("#toggleNav").hasClass("mini-toggle")) {
                //$("#toggleNav").addClass("mini-toggle");
                $('.main-content').removeClass('collapsed-menu');
            } else {
                $('.main-content').addClass('collapsed-menu');
            }
        }
        menuResponsiveToggle();
        if ($(window).width() != width1 && $(window).height() != height1) {
            width1 = $(window).width();
            height1 = $(window).height();
            renderHeight();
        }
    });
    //End window resize js for responsive

    //Aside quick navigation
    $('.aside-quick-toggle').on('click', function (e) {
        e.preventDefault();
        $('.aside-quick-toggle').toggleClass('active');
        $('body').toggleClass('scrollOff');
        $('.aside-quick').toggleClass('quickContent');
        $('.qucikoverlay').toggleClass('active');
    });

    //toggle nav on mobile screen view
    $('.nav-toggle').on('click', function (e) {
        e.preventDefault();
        $('.sidebarMenu').toggleClass('active');
        $(this).toggleClass('active');
    });

    //toggle nav on main view
    $('.main-nav-toggle').on('click', function (e) {
        e.preventDefault();
        $('.sidebarMenu').toggleClass('mini-toggle');

        //Check if main menu has class mini-toggle and if yes change width of main content
        if ($('.sidebarMenu').hasClass('mini-toggle')) {
            $('.main-content').addClass('collapsed-menu');
        } else {
            $('.main-content').removeClass('collapsed-menu');
        }
    });