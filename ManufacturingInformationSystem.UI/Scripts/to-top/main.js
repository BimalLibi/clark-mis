jQuery(document).ready(function($) {
    // browser window scroll (in pixels) after which the "back to top" link is shown
    var offset = 300,
        //browser window scroll (in pixels) after which the "back to top" link opacity is reduced
        offset_opacity = 1200,
        //duration of the top scrolling animation (in ms)
        scroll_top_duration = 700,
        //grab the "back to top" link
        $back_to_top = $('.cd-top');

    //hide or show the "back to top" link
    $(window).scroll(function() {
        ($(this).scrollTop() > offset) ? $back_to_top.addClass('cd-is-visible'): $back_to_top.removeClass('cd-is-visible cd-fade-out');
        if ($(this).scrollTop() > offset_opacity) {
            $back_to_top.addClass('cd-fade-out');
        }
    });

    //smooth scroll to top
    $back_to_top.on('click', function(event) {
        event.preventDefault();
        $('body,html').animate({
            scrollTop: 0,
        }, scroll_top_duration);
    });

});

jQuery(window).load(function(){

    $('img').addClass('lazy');
        $("img.lazy").lazyload({
            effect : "fadeIn"
        }, 5000);

    // Add svg for all icons image
    $('img[src*=".svg"]').addClass('svg');
    $('.navbar-brand img[src*=".svg"]').removeClass('svg');
     /*
     * Replace all SVG images with inline SVG
     */
     jQuery('img.svg').each(function(){
        var $img = jQuery(this);
        var imgID = $img.attr('id');
        var imgClass = $img.attr('class');
        var imgURL = $img.attr('src');

        jQuery.get(imgURL, function(data) {
                // Get the SVG tag, ignore the rest
                var $svg = jQuery(data).find('svg');

                // Add replaced image's ID to the new SVG
                if(typeof imgID !== 'undefined') {
                    $svg = $svg.attr('id', imgID);
                }
                // Add replaced image's classes to the new SVG
                if(typeof imgClass !== 'undefined') {
                    $svg = $svg.attr('class', imgClass+' replaced-svg');
                }

                // Remove any invalid XML tags as per http://validator.w3.org
                $svg = $svg.removeAttr('xmlns:a');

                // Replace image with new SVG
                $img.replaceWith($svg);

            }, 'xml');

    });

 });

$(function(){
    $(".fixed-section").show();
    setTimeout(function() { 
        $(".fixed-section").css({
            'right': '-165px'
        }).addClass('shower');
    }, 500);
});

$(document).ready(function(){

    $('.fixed-section').hover(function(){
        $(this).toggleClass('changer');
    });

// Smooth scrolling for history
    $(function() {
      $('#slider-wrap a[href*="#"]:not([href="#"])').click(function() {
        $(this).toggleClass('click');
        $(this).parent().prevAll().find('a').removeClass('click');
        $(this).parent().nextAll().find('a').removeClass('click');
        if (location.pathname.replace(/^\//,'') == this.pathname.replace(/^\//,'') && location.hostname == this.hostname) {
          var target = $(this.hash);
          var bodyClass = $('body'),
              offsetTop = $('body.no-fix header').height(),
              offsetTop2 = $('body.fixed-header header').height(),
              offsetDiff = offsetTop2 + 16;
          target = target.length ? target : $('[name=' + this.hash.slice(1) +']');
          if (target.length) {
            $('html, body').animate({
              scrollTop: target.offset().top - (bodyClass.hasClass('fixed-header') ? offsetDiff : offsetTop)
            }, 1000);
            return false;
          }
        }
      });
    });

/**
 * You can target the .vLine class and change anything you want
 * Core Propreties that should be left untouched are:
     1. top value
     3. position declaration
 * Any other CSS properties should be changed to suit your style.
 * In some cases, you may want to change the left / right values
 * to fit the needs of the position of the vLine
 * simply use $('.vLine').css('left/right', 'value');
 */

    (function($){
        //define methods of the plugin
        var methods = {
            init: function(options){
                
                //set up some default values
                var defaults = {
                    'side' : 'left'            
                }
                    
                //for each element with vLine applied
                return this.each(function(){
                               
                    //override defaults with user defined options
                    var settings = $.extend({}, defaults, options);       
                       
                    //cache variable for performance
                    var $this = $(this);
                
                    //wrap the UL with a positioned object just in case
                    $this.wrap('<div style="position:relative;width:'+$this.css('width')+';height:'+$this.css('height')+';"></div>');
                
                    //test to see if element exists, if not, append it
                    if(!$('.vLine').length){
                        
                        //parent is the ul we wrapped
                        //insert the vLine element into the document
                        $this.parent().append($('<div style="position:absolute;top:'+$this.position().top+'px;height:'+$this.height() / $this.find('li').length+'px;width:4px;" class="vLine"></div>'));                            
                        //do we want to show it on the left or right?
                        if(settings.side = 'left'){
                            $('.vLine').css('left', '0');
                        }else if(settings.side = 'right'){
                            $('.vLine').css('right', '0');
                        }
                    }
                    
                    //define the hover functions for each li
                    $this.find('li').hover(function(e){                       
                        $('.vLine').stop().animate({
                            top: $(this).position().top    
                        },200);    
                    }, function(e){  
                       //we want to reset the line if this is met
                       if(['ul.history-slider', 'li'].indexOf(e.toElement.tagName) == -1){
                            $('.vLine').stop().animate({
                                top: '1px'
                            });                            
                        }                    
                    });                
                });
            }            
        }
            
        //make it a function!
        $.fn.vLine = function( method ) {
            if (methods[method]) {
                return methods[method].apply( this, Array.prototype.slice.call( arguments, 1 ));
            } else if (typeof method === 'object' || !method) {
                return methods.init.apply(this, arguments);
            } else {
                $.error( 'Method ' +  method + ' does not exist on jQuery.vLine' );
            }
        };
    })(jQuery);

    //on document ready
    $(function(){
        
        //invoke our vLine!
        $('ul.history-slider').vLine();
    });

});
