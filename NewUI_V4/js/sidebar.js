$(function () {
    let sidebar = $('.sidebar'),
        allDropdown = $('.sidebar-dropdown'),
        sidebarInnerDiv = $('.sidebarInnerDiv'),
        width = 270,//sidebar.width();
        overlayBody = $('#overlayBody');

    function hideSidebar() {
        if (!sidebar.hasClass('hidden')) {
            sidebar.one('transitionend', function () {
                sidebar.addClass('hidden');
            });
            sidebar.width(0);
            //sidebarInnerDiv.removeClass('sidebarInnerDivBorder');
            $('.btn-sidebar-close').hide();
            overlayBody.hide();
            hideInnerMenu();
            //$('.sidebar-submenu-inner-div').width(0);
            //$('.sidebar-submenu-inner-div').hide();
        }
    }
    function showSidebar() {
        sidebar.removeClass('hidden');
        sidebar.width(width);
        //sidebarInnerDiv.addClass('sidebarInnerDivBorder');
        $('.btn-sidebar-close').show();
        overlayBody.show();
    }
    function dropdown() {
        let parent = $(this).parent('.sidebar-dropdown');
        if (parent.hasClass('active')) {
            parent.removeClass('active');
        } else {
            allDropdown.removeClass('active');
            parent.addClass('active');
        }
        //$('.sidebar-submenu-inner-div').width(0);
        //$('.sidebar-submenu-inner-div').hide();
    }

    $('#btn-hide, .btn-sidebar-close').on('click', hideSidebar);
    $('#overlayBody').on('click', hideSidebar);
    $('#overlayBody').on('mouseover', hideInnerMenu);
    $('#btn-show, .btn-sidebar-show').on('click', showSidebar);
    $('.sidebar-dropdown a.sidebar-dropdown-nav').on('click', dropdown);


    function showhideInnerMenu() {
        hideInnerMenu();
        let child = $(this).siblings('.sidebar-submenu-inner-div');
        if (child.is(":hidden")) {
            child.show();
            child.width(300);
            //child.animate({
            //    width: 270
            //});
        } else {
            $('.sidebar-submenu-inner-div').width(0);
            child.hide();
        }
    }

    function hideInnerMenu() {
        $('.sidebar-submenu-inner-div').width(0);
        $('.sidebar-submenu-inner-div').hide();
    }

    function hideInnerMenuOnMouseOut() {
        $('.sidebar-submenu-inner-div').width(0);
        $('.sidebar-submenu-inner-div').hide();
    }

    $('.sidebar-submenu a.sidebar-submenu-inner-nav').on('mouseover', showhideInnerMenu);
    $('.menu-text, .btn-sidebar-close').on('mouseover', hideInnerMenu);
    //$('.sidebar-submenu-inner-div').on('mouseout', hideInnerMenuOnMouseOut);

});

$(function () {
    let sidebarRight = $('.sidebar-right'),
        sidebarInnerDivRight = $('.sidebarInnerDiv-right'),
        width = 270,//sidebar.width();
        overlayBody = $('#overlayBody');

    function hideSidebarRight() {
        if (!sidebarRight.hasClass('hidden')) {
            sidebarRight.one('transitionend', function () {
                sidebarRight.addClass('hidden');
            });
            sidebarRight.width(0);
            $('.btn-sidebar-right-close').hide();
            //sidebarInnerDivRight.removeClass('sidebarInnerDivBorder-right');
            overlayBody.hide();
            //$('.sidebar-submenu-inner-div').width(0);
            //$('.sidebar-submenu-inner-div').hide();
        }
    }
    function showSidebarRight() {
        sidebarRight.removeClass('hidden');
        sidebarRight.width(width);
        //sidebarInnerDivRight.addClass('sidebarInnerDivBorder-right');
        overlayBody.show();
        $('.btn-sidebar-right-close').show();
    }

    $('.btn-sidebar-right-close').on('click', hideSidebarRight);
    $('#filterBtn').on('click', showSidebarRight);
    $('#overlayBody').on('click', hideSidebarRight);


    $("#liMode").on({
        'mouseenter': function () { $('#divModes').show(); },
    });
    $("#user li:not(#liMode)").on({
        'mouseenter': function () { $('#divModes').hide(); },
    });
    $("#divModes").on({
        'mouseleave': function () { $('#divModes').hide(); }
    });
    $("#divModes li a").on({
        'click': function () { $('#divModes').hide(); }
    });

    //$('#liMode').on('mouseenter', showModes);
    //function showModes() {
    //    $('#divModes').show();
    //}

    //$('#divModes').on('mouseout', hideModes);
    //function hideModes() {
    //    $('#divModes').hide();
    //}

});
