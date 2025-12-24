<%@ Application Language="VB" %>
<%@ Import Namespace="System.net.Mail" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub
        
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a new session is started
        Session.Timeout = 30
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends. 
        ' Note: The Session_End event is raised only when the sessionstate mode
        ' is set to InProc in the Web.config file. If session mode is set to StateServer 
        ' or SQLServer, the event is not raised.
        
        Dim mail As MailMessage
        Dim smtpC As SmtpClient
        Try
            mail = New MailMessage("nithya.k@remedinet.com", "karthick.e@remedinet.com")
            mail.Body = "Test Mail From remedinet Session Timeout Event"
            smtpC = New SmtpClient("mail.healthsprint.com")
            smtpC.Send(mail)            
        Catch ex As Exception

        End Try
    End Sub
       
</script>