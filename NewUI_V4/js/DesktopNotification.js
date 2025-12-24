$(document).ready(function () {

    $("#NotiClose").click(function () {

        if ($("#ctl00_details").css("display") === "block") {
            $("#ctl00_details").hide();
        }
        else {
            $("#ctl00_details").show();
        }
    });

    if ($(".notification-wrapper").attr("v") != "") {
        setInterval(GetNotification, 60000);
    }

            function GetNotification() {
                var objReq = new Object();
                objReq.input = $(".notification-wrapper").attr("v");

                $.ajax({
                    method: "POST",
                    url: $("#hdnNotifiUrl").val(),
                    data: JSON.stringify(objReq)
                })
                    .done(function (response) {                        
                        if (response != null && response.lstNotifi!=null) {
                            $("#ctl00_divNotification").show();
                            for (let lst of response.lstNotifi) {                            
                                getNotificationHTML(lst);
                            }
                        }

                    });

                if (typeof Notification !== "undefined" && Notification.permission !== "granted") {
                    try {
                        Notification.requestPermission();
                    }
                    catch (err) {
                        //ignore
                    }
                }

                function getNotificationHTML(lst) {
                    // var duration = (index) * 10000;
                    var message = '';

                    var style = "padding: 2px 20px;font-size: 14px;";
                    var strNotification = "<div class=\"notif-container notif-container" + lst.Index + "\" style=\"display:block;float:left;width:100%;color:#444;\"><div style=\"padding: 9px 0px 2px 5px;font-size:11px; \"><b>Patient Name :</b> " + lst.PatientName + "</div><div style=\"padding:2px 20px 2px 5px;font-size: 11px;\"><b>Status : </b>" + lst.Status + "</div><div style=\"padding:2px 20px 9px 5px;font-size: 11px;\"><b>Time : </b>" + lst.Time + "</div></div>";
                    $(".notification-wrapper").html(strNotification + $(".notification-wrapper").html());

                    var matched = $(".notif-container");
                    if (matched.length > 11) {
                        $(".notif-container").last().remove();
                    }

                    if (lst.Time == "")
                        message = ('\nPatient Name :' + lst.PatientName + '\n' + 'Status :' + lst.Status);
                    else
                        message = ('\nPatient Name :' + lst.PatientName + '\n' + 'Status :' + lst.Status + '\n' + 'Time : ' + lst.Time);

                    if (!Notification && Notification.permission == "granted") {
                        var notification = new Notification('Status Update Information', {
                            icon: '',
                            body: message,
                        });
                    }
                }
            }
        });