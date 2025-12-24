$(document).ready(function() {
	/*overlay*/
	adjustOverlay();
	$('.overlay').hide();
	$('.light-window').hide();
	
	/*image highlighting*/
	$("img.gallery").bind('mouseenter',function(e) {	
		e.preventDefault();			
		
		$(this).siblings('.highlight').css('width',$(this).width());
		$(this).siblings('.highlight').css('height',$(this).height());				
		
		
		$(this).siblings('.highlight').fadeIn("slow");		
	});		
	
	$(".highlight").bind('mouseleave',function(e) {	
		e.preventDefault();	
		$(this).fadeOut("slow");	
	});	
	
	$('.overlay').click(function(){
		$('.light-window').hide();
		$(this).hide();
	});
	
	$('.zoom').click(function(){
		adjustOverlay();
		$('.overlay').show();
		$('.light-window').show();
		
		var img_obj = $(this).parent().parent().siblings('img');		
		var zoom_img = $('<img/>').attr({
				src: img_obj.attr('src'),
				title: img_obj.attr('title'),
				alt: img_obj.attr('title'),
				style:'width:100%;height:100%'
		});			
		
		$('.zoom-content').empty();
		$('.zoom-content').append(zoom_img);		
	});
	
	/*Menu*/
	$(".nav li a").each(function() {
		if ($(this).next().length > 0) {
			$(this).addClass("parent");
		};
	})

	$(".toggleMenu").click(function(e) {
		e.preventDefault();
		$(this).toggleClass("active");
		$(".nav").toggle();
	});
	adjustMenu();
	
	
	/*Silder*/	
	adjustSilder();
	
	var speed = 5000;	
	var run = setInterval('rotate()', speed);		
	
	var item_width=$(window).width() + 20;
	var left_value = item_width * (-1); 	
		
	$('#slides li:first').before($('#slides li:last'));
	$('#slides ul').css({'left' : left_value});

	$('#prev').click(function() {
			var left_indent = parseInt($('#slides ul').css('left')) + item_width;
			$('#slides ul:not(:animated)').animate({'left' : left_indent}, 200,function(){  
				$('#slides li:first').before($('#slides li:last'));    
				$('#slides ul').css({'left' : left_value});		
			});
			
			return false;
	});
		
	$('#next').click(function() {
			var left_indent = parseInt($('#slides ul').css('left')) - item_width;
			
			$('#slides ul:not(:animated)').animate({'left' : left_indent}, 200, function () {
				$('#slides li:last').after($('#slides li:first')); 
				$('#slides ul').css({'left' : left_value});
			});
			
			return false;
	});	
})
	
/*window resize*/
$(window).bind('resize orientationchange', function() {		
	adjustMenu();
	adjustSilder();
	adjustOverlay();
});

/*Menu*/
var adjustMenu = function() {
	var ww = $(window).width()
	if (ww < 600) {
		$(".toggleMenu").css("display", "inline-block");
		if (!$(".toggleMenu").hasClass("active")) {
			$(".nav").hide();
		} else {
			$(".nav").show();
		}	
		$(".nav li").unbind('mouseenter mouseleave');
		$(".nav li a.parent").unbind('click').bind('click', function(e) {
		// must be attached to anchor element to prevent bubbling
			e.preventDefault();
			$(this).parent("li").toggleClass("hover");
		});
	}
	else if (ww >= 600) {
		$(".toggleMenu").css("display", "none");
		$(".nav").show();
		$(".nav li").removeClass("hover");
		$(".nav li a").unbind('click');
		$(".nav li").unbind('mouseenter mouseleave').bind('mouseenter mouseleave', function() {
			// must be attached to li so that mouseleave is not triggered when hover over submenu
			$(this).toggleClass('hover');
		});
	}
} 

/*Silder*/
var adjustSilder=function(){				
		var item_width=$(window).width() + 20;		
		var items_count= $('#slides ul li').length;
		var ul_width= (item_width+10) * items_count;
		$('#slides ul img').css('width',item_width);
		$('#slides ul').css('width',ul_width);
}

var rotate = function(){
		$('#next').click();
}

/*overlay*/
var adjustOverlay = function(){
		//$('.overlay').css('width','100%');
		//$('.overlay').css('height','100%');
		var ww = $(document).width();
		var wh = $(document).height();		
		
		$('.overlay').css('width',ww);
		$('.overlay').css('height',wh);
		$('.light-window').css('left',(($(window).width() - $('.light-window').width())/2));
}