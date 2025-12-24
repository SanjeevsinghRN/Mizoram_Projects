
$(document).ready(function () {
    //if ($(document).width() <= 1024) {
    //    $('.calendarn').addClass('calendarn1');
    //    $('body').css('width', '1024px');
    //    $('.calendar').addClass('calendar2');
    //    $('.calendar1').addClass('calendar3');
    //    $('.calendar0').addClass('calendar4');
    //    $('.search').addClass('search2');
    //    $('.search1').addClass('search3');
    //    $('.room').attr('width', '42%');
    //}
    //$(".datepicker").datepicker({ changeYear: true, changeMonth: true, showMonthAfterYear: true });
    //$('.upsubtab').hide();
    $('#uploadtab li').click(function () {
        $('#uploadtab a').removeClass('active');
        $('.upsubtab:visible').hide();
        $("#" + $(this).attr("title")).show();
        $(this).find('a').addClass('active');
    })

    $('.pasttop').click(function () {
        $(window).scrollTop(0);
    });

    //$('#configuration a').css({'color':'rgba(197, 188, 188, 1)});
    $('#configuration').click(function () {
        return false;
    });
    $('#materhide').hide();
    $('#accidenthide').hide();
    $('#admiselect').change(function () {
        $('#admiselect option:selected').each(function () {
            if ($(this).text() != "MATERNITY") {
                $('#materhide').hide();
            }
            else { $('#materhide').show(); }

            if ($(this).text() != "ACCIDENT") {
                $('#accidenthide').hide();
            }
            else { $('#accidenthide').show(); }

        });
    });

    $('#accordion .title').click(function () {
        $(this).find('p.plus').toggle();
        $(this).find('p.minus').toggle();
        $(this).next().toggle();

        var divid = $(this).next().attr('id')

        if ($('#' + divid).css('display') == 'block') {
            switch (divid) {
                case "divAttachmentDetail":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divBillItem":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divprocedure":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divtariffdetails":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divpastillness":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPreAttachmentDetails":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPreBillingDetails":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPreProcedureDisease":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPrePastIllness":
                    scrolled = $('#' + divid).offset().top - 200;
                    scrollUP(scrolled);
                    break;
            }
        }
        else if ($('#' + divid).css('display') == 'none') {


            switch (divid) {
                case "divAttachmentDetail":
                    scrolled = 0;
                    scrollUP(scrolled);
                    break;

                case "divBillItem":
                    scrolled = $("#divAttachmentDetail").offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divprocedure":
                    scrolled = $("#divBillItem").offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divtariffdetails":
                    scrolled = $("#divprocedure").offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divpastillness":
                    scrolled = $("#divtariffdetails").offset().top - 200;
                    scrollUP(scrolled);
                    break;


                case "divPreAttachmentDetails":
                    scrolled = 0;
                    scrollUP(scrolled);
                    break;

                case "divPreBillingDetails":
                    scrolled = $("#divPreAttachmentDetails").offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPreProcedureDisease":
                    scrolled = $("#divPreProcedureDisease").offset().top - 200;
                    scrollUP(scrolled);
                    break;

                case "divPrePastIllness":
                    scrolled = $("#divPrePastIllness").offset().top - 200;
                    scrollUP(scrolled);
                    break;
            }
        }
        return false;
    });

    function scrollUP(scrolled) {
        jQuery("html, body").animate({
            scrollTop: scrolled
        }, 900);
    }


    $('#accordionhistory .title').click(function () {

        $(this).find('p.plus').toggle();
        $(this).find('p.minus').toggle();

        $(this).next().toggle();
        return false;
    });



    $('#bilinfo .minus').hide();
    $('#bilinfo .title').click(function () {
        $(this).find('p.plus').toggle();
        $(this).find('p.minus').toggle();
        $(this).next().slideToggle();
        return false;
    });

    /* Original Vesrion Commented
    $('.tab-section').hide();
    $('#tabs a').bind('click', function (e) {
        $('#tabs a.current').removeClass('current');
        $('#tabs li.licurrent').removeClass('licurrent');
        $('.tab-section:visible').hide();
        $(this.hash).show();
        $(this).addClass('current');
        $(this).parent('li').addClass('licurrent');
        e.preventDefault();
    }).filter(':first').click();

    */

    $('.billsec').hide();
    $('#claimtabs a').bind('click', function (e) {
        $('#claimtabs a.current').removeClass('current');
        $('#claimtabs li.licurrent').removeClass('licurrent');
        $('.billsec:visible').hide();
        $(this.hash).show();
        $(this).addClass('current');
        $(this).parent('li').addClass('licurrent');
        e.preventDefault();
    }).filter(':first').click();

    $('.validsec').hide();
    $('#validtabs a').bind('click', function (e) {
        $('#validtabs a.current').removeClass('current');
        $('#validtabs li.licurrent').removeClass('licurrent');
        $('.validsec:visible').hide();
        $(this.hash).show();
        $(this).addClass('current');
        $(this).parent('li').addClass('licurrent');
        e.preventDefault();
    }).filter(':first').click();


    $('#request a.active').show();
    $('.pre-section').hide();
    $('#requesttabs a').hover(function () {
        var txt;
        $('#request').width('100%');//bug id 6616    

        if ($(this).text() != "|") {
            $('#request a').removeClass('active');
            //txt = $(this).text();
            //txt = txt + '  >';
            //$(this).text(txt);
            $(this).css('color', 'red');
            $(this).css('background - color', 'black');
            //$('#request a').removeClass('active');
            $('.pre-section:visible').hide();
            $(this.hash).show();
            $(this).addClass('active');
        }
    });
    $('#requesttabs a').mouseleave(function () {
        if ($(this).text() != "|") {
            $(this).css('background - color', 'white');
            $(this).css('color', '');
        }
    });
    $('#newrequest').hover(function () {
        $('.pre-section:visible').hide();
        $('#request a').removeClass('active');
    });


    $('.claimsec').hide();
    $('#claimhead li a').click(function () {
        $('#claimhead a').removeClass('active');
        $('#actionid').hide();
        $('#pdcname').hide();
        if ($(this).text() == 'Action') {
            $('#actionid').show();
        }
        if ($(this).text() == 'PDC') {
            $('#actionid').show();
            $('#pdcname').show();
        }

        $('.claimsec:visible').hide();
        $(this.hash).show();
        $(this).addClass('active');
    }).filter(':first').click();

    //bug id 6616

    $.clientID('preauthorization').mouseleave(function () {
        $('#preauthorization').show();
        $('#claims').hide();
        $('#Re-claims').hide();
        $('#Dr-claims').hide();
        $('#request').width('12%');

    });

    $.clientID('Menu2').mouseenter(function () {
        $('#preauthorization').hide();
        $('#claims').hide();
        $('#Re-claims').hide();
        $('#Dr-claims').hide();
        $('#request').width('16%');
    });

    $('#dashboardtabs a').hover(function () {
        $(this).css('color', 'red');
        $(this).css('background - color', 'black');

    });

    $('#dashboardtabs a').mouseleave(function () {
        $(this).css('color', '');
        $(this).css('background - color', 'white');
    });

    //bug id 6616


    //$.clientID('userdetails').mouseleave(function () {
    //    $('#user').hide();
    //});

    //$.clientID('userdetails').mouseenter(function () {
    //    $('#user').show();
    //});
    //$.clientID('userdetails').click(function () {
    //    if ($("#user").is(':hidden') == true) { $('#user').show(); }
       
    //});
    //$.clientID('userdetails1').mouseenter(function () {
    //    if ($("#user").is(':hidden') == true) {
    //        $('#user').show();
    //    }

    //});
   
    $('#lnkLogout').click(function () {
        $('#user').hide();
    });
    $('#btnChngPwd').click(function () {
        $('#user').hide();
    });

    $('#btnExportTatD').mouseenter(function () {
        //$('#user').css('display','inline-block');			
        $('#export').show();

    });


    //$('.arrow p.down').hide();
    //$('.arrow p.up').css('opacity', '0');
    //$('.arrow').on('click', function (e) {
    //    $('.arrow').css('border-bottom', '2px solid #000000');
    //    $('.arrow p.up').css('opacity', '0');
    //    $('.arrow p.down').css('opacity', '0');
    //    $(this).css('border-bottom', '2px solid #fe4902');
    //    $(this).find('p.up').css('opacity', '1');
    //    $(this).find('p.down').css('opacity', '1');
    //    $(this).find('p.up').toggle();
    //    $(this).find('p.down').toggle();

    //});
    /*tooltip*/

    $('.uploadattach').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".upload").html(function () {
            $('.uploadtip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.close').on('click', function () {
        $('.uploadtip').hide(100);
        $('.backup').css('display', 'none');
        $(".upload").fadeOut("slow");

    });



    $('.tarif').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".tarifsearch").html(function () {
            $('.tarifsearchtip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.tarifclose').on('click', function () {
        $('.tarifsearchtip').hide(100);
        $('.backup').css('display', 'none');
        $(".tarifsearch").fadeOut("slow");

    });
    $('.uploadattach1').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".upload1").html(function () {
            $('.uploadtip1').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.cancelup').on('click', function () {
        $('.uploadtip1').hide(100);
        $('.backup').css('display', 'none');
        $(".upload1").fadeOut("slow");

    });

    $('.multiup').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".multi").html(function () {
            $('.multitip1').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.multiclose').on('click', function () {
        $('.multitip1').hide(100);
        $(".multi").fadeOut("slow");

    });




    $('.disprocap').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".disease").html(function () {
            $('.diseasetip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.cappingdis').hide();
    $('.diseok').on('click', function () {
        $('.diseasetip').hide(100);
        $('.backup').css('display', 'none');
        $(".disease").fadeOut("slow");
        $('.cappingdis').show();

    });
    $('.cancel').on('click', function () {
        $('.diseasetip').hide(100);
        $('.backup').css('display', 'none');
        $(".disease").fadeOut("slow");

    });

    $('.billcapbut').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".billcap").html(function () {
            $('.billcaptip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.cancelbill').on('click', function () {
        $('.billcaptip').hide(100);
        $('.backup').css('display', 'none');
        $(".billcap").fadeOut("slow");

    });



    $('.tarifadd').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".add").html(function () {
            $('.addtip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.closeadd').on('click', function () {
        $('.addtip').hide(100);
        $('.backup').css('display', 'none');
        $(".add").fadeOut("slow");

    });
    $('.tarifadd1').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".add1").html(function () {
            $('.addtip1').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.courierattach').click(function () {
        var $this = $(this);
        $('.backup').css('display', 'block');

        $(".courierup").html(function () {
            $('.courieruptip').css({
                left: $this.position() + '100px',
                top: $this.position() + '100px'
            }).show(100);

        }).fadeIn("slow");


    });
    $('.couriercanc').on('click', function () {
        $('.courieruptip').hide(100);
        $('.backup').css('display', 'none');
        $(".courierup").fadeOut("slow");

    });
    $('.closeadd1').on('click', function () {
        $('.addtip1').hide(100);
        $('.backup').css('display', 'none');
        $(".add1").fadeOut("slow");

    });

    $('#uploadButton').on('click', function (evt) {
        evt.preventDefault();
        $('#FileUpload').trigger('click');
    });
    $('#FileUpload').change(function () {
        var file1 = $(this).val().replace(/C:\\fakepath\\/ig, '');
        $('#filename').text(file1);
    });




    $('#dashtable1,#dashtable2,#dashtable3,#dashtable4').each(function () {
        var table = $(this);

        $('#ref_id,#pname,#tname,#prov,#mem_id,#amt')
            .wrapInner('<span title="sort this column"/>')
            .each(function () {
                var th = $(this),
                    thIndex = th.index(),
                    inverse = false;
                th.click(function () {
                    //alert(table.find('td').html());
                    table.find('td').filter(function () {
                        return $(this).index() === thIndex;

                    }).sortElements(function (a, b) {

                        return $.text([a]) > $.text([b]) ?
                            inverse ? -1 : 1
                            : inverse ? 1 : -1;

                    }, function () {

                        // parentNode is the element we want to move
                        return this.parentNode;

                    });

                    inverse = !inverse;

                });

            });

    });
    //$('#accordion').on('click', function () {
    //    $('#claimsub').focus();
    //});






});




