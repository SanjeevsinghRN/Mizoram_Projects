Option Explicit On

Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Collections
Imports System.Collections.Specialized
Imports System.Messaging
Imports System.Xml
Imports System.Xml.Serialization
Imports System.IO
Imports System.Data
Imports System.Data.OleDb
Imports Encrypt
Imports com.healthsprint.hsint
Imports System.Diagnostics
Imports System.Transactions
Imports System.EnterpriseServices



<WebService(Namespace:="http://www.remedinet.com/hsppn/hswebserices/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class HSWebService
    Inherits System.Web.Services.WebService

    <WebMethod(EnableSession:=True)> _
    Public Function isUserLogedIn() As Boolean
        Dim loginUserID As String

        loginUserID = Context.Session("UserID")
        If IsDBNull(loginUserID) Then
            Return False
        Else
            If IsNothing(loginUserID) Then
                Return False
            Else
                Return True
            End If
        End If

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function login(ByVal userID As String, ByVal password As String) As Boolean
        Dim conStr As String
        Dim sqlStr As String
        'Dim conn As OleDbConnection
        Dim comm As OleDbCommand
        Dim dbReader As OleDbDataReader
        Dim result As Boolean
        Dim encrypt As New Encrypt.FE_Symmetric
        Dim encryptedPassword As String
        'Dim iTxn As ITransaction

        System.Environment.NewLine()

        conStr = ConfigurationManager.ConnectionStrings("tpaUserDbConnection").ConnectionString
        sqlStr = "SELECT * FROM logindetails WHERE userid='" & userID & "' AND entitytype='T'"

        Using conn As OleDbConnection = New OleDbConnection(conStr)
            Try
                Context.Session.Clear()
                comm = New OleDbCommand(sqlStr, conn)
                'conn.EnlistTransaction()
                conn.Open()
                'iTxn = CType(ContextUtil.Transaction, ITransaction)
                'conn.EnlistTransaction()
                'If Not iTxn Is Nothing Then
                'conn.EnlistDistributedTransaction(iTxn)
                'End If

                dbReader = comm.ExecuteReader()
                While (dbReader.Read())
                    encryptedPassword = encrypt.EncryptData(password, password)
                    If dbReader.Item("PASSWORD") = encryptedPassword Then
                        Context.Session("UserID") = userID
                        Context.Session("TPACODE") = dbReader.Item("entitycode")
                    End If
                End While
                dbReader.Close()
                comm.Dispose()
                encrypt = Nothing
                If IsNothing(Context.Session("TPACODE")) Then
                    result = False
                Else
                    result = True
                End If
            Catch ex As Exception
                WriteToEventLog(ex.ToString())
                Throw ex
                result = False
            Finally
                conn.Close()
            End Try
        End Using
        Return result
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function logout() As Boolean
        If isUserLogedIn() Then
            Context.Session.Clear()
            Return True
        Else
            Return False
        End If
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function readInsuranceData() As String
        Dim tpaCode As String
        Dim msgBody As String
        Dim resultStr As String = Nothing
        Dim queue As MessageQueue
        Dim msg As Message
        Dim messageList As MessageEnumerator
        Dim strColl As StringCollection
        Dim writer As StringWriter
        Dim ser As XmlSerializer
        'Dim i As Integer
        Dim qConStr As String
        Dim mqTxn As MessageQueueTransaction = Nothing

        If Not isUserLogedIn() Then
            Return Nothing
        End If

        Try
            tpaCode = Context.Session("TPACODE")
            strColl = New StringCollection()
            qConStr = ".\PRIVATE$\" & tpaCode.Trim()
            qConStr = qConStr.ToLower()

            mqTxn = New MessageQueueTransaction()
            mqTxn.Begin()
            queue = New MessageQueue(qConStr)
            queue.Formatter = New XmlMessageFormatter(New Type() {GetType(System.String)})
            'messageList = queue.GetAllMessages()
            messageList = queue.GetMessageEnumerator2()
            While (messageList.MoveNext())
                msg = messageList.RemoveCurrent(mqTxn)
                'For i = 0 To messageList.Length - 1
                'msg = messageList(i)
                msg.Formatter = New XmlMessageFormatter(New Type() {GetType(System.String)})
                msgBody = msg.Body.ToString()
                resultStr = msgBody
                strColl.Add(msgBody)
                'Next
                'Exit While
            End While
            If strColl.Count = 0 Then
                resultStr = Nothing
            Else
                writer = New StringWriter()
                ser = New XmlSerializer(strColl.GetType())
                ser.Serialize(writer, strColl)
                resultStr = writer.ToString()
            End If
            mqTxn.Commit()
        Catch oledbEx As OleDbException
            mqTxn.Abort()
        Catch ex As Exception
            mqTxn.Abort()
            WriteToEventLog(ex.ToString())
        End Try
        Return resultStr
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function postTPAResponse(ByVal xmlData As String) As Boolean
        Dim reader As StringReader
        Dim ser As XmlSerializer
        'Dim strColl As StringCollection
        'Dim i As Integer
        Dim tpaResponseStr As String = ""
        Dim tpaResponseObj As New TpaResponse
        'Dim xmlText As String
        Dim result As Boolean
        Dim tmpStr As String

        Try
            If Not isUserLogedIn() Then
                WriteToEventLog("User Not Logged In")
                Return False
            End If

            'reader = New StringReader(xmlData)
            'strColl = New StringCollection()
            'ser = New XmlSerializer(strColl.GetType())
            'strColl = ser.Deserialize(reader)
            'WriteToEventLog(xmlData)

            ser = New XmlSerializer(tpaResponseObj.GetType())

            'For i = 0 To strColl.Count - 1
            'reader.Close()
            'reader.Dispose()
            'reader = New StringReader(e.Result.ToString()) 'strColl(i).ToString())
            reader = New StringReader(xmlData) 'strColl(i).ToString())
            'xmlText = reader.ToString()
            WriteToEventLog(xmlData)
            If Not IsNothing(xmlData) Then
                tpaResponseObj = ser.Deserialize(reader)
                If IsNothing(tpaResponseObj) Then
                    WriteToEventLog("TPA Response Deserialization Error....")
                    result = False
                Else
                    tmpStr = tpaResponseObj.InstrumentType.Trim().ToUpper()
                    WriteToEventLog(tmpStr)
                    If tmpStr.Equals("PREAUTH") Then
                        WriteToEventLog("====================Preauth ")
                        result = insertTpaPreAuthResponseToDb(tpaResponseObj)
                    ElseIf tmpStr.Equals("CLAIMS") Then
                        WriteToEventLog("====================CLaims ")
                        result = insertTpaClaimsResponseToDb(tpaResponseObj)
                    Else
                        WriteToEventLog("Response Object's Instrument Type : " & tmpStr)
                    End If
                End If
                'WriteToEventLog("Ref No " & preAuthObj.REFNO_Var)
                'insertIntoDatabase(preAuthObj)
            End If
            'Next
        Catch ex As Exception
            WriteToEventLog(ex.ToString())
            result = False
        End Try

        Return result
    End Function

    <WebMethod(EnableSession:=True)> _
    Private Function insertTpaPreAuthResponseToDb(ByVal tpaResObj As TpaResponse) As Boolean

        Dim updateSqlStr As String
        'Dim updateSqlStr2 As String
        Dim conn As OleDbConnection = Nothing
        Dim updateCommand As OleDbCommand
        'Dim updateCommand2 As OleDbCommand
        Dim txn As OleDbTransaction = Nothing
        Dim conStr As String
        'Dim reader As StringReader
        'Dim ser As XmlSerializer
        Dim histCommand As OleDbCommand

        Try
            'reader = New StringReader(xmlStr)
            'ser = New XmlSerializer(tpaResObj.GetType())
            'tpaResObj = ser.Deserialize(reader)

            'WriteToEventLog("Entered in PreAuth Response Code...")
            conStr = ConfigurationManager.ConnectionStrings("tpaUserDbConnection").ConnectionString
            conn = New OleDbConnection(conStr)
            conn.Open()
            txn = conn.BeginTransaction()
            '            updateSqlStr = "Update tpadetails SET AUTHRIZATIONNO=:AUTHRIZATIONNO ,tparesponse = :tparesponse,preauthstatus=:preauthstatus,APPAMOUNT = :APPAMOUNT,APPAMOUNTWORDS = :APPAMOUNTWORDS,APPROVEDBY=:APPROVEDBY,REMARKS = :REMARKS,ROOMRENT = :ROOMRENT,DOCTORFEE= :DOCTORFEE,OTHERS = :OTHERS,UPLOADEDTIME = :UPLOADEDTIME,AUTHORIZEDTIME = :AUTHORIZEDTIME,TIMEDIFF  = :TIMEDIFF,totalappamount=:totalappamount where RefNo = :RefNo "
            updateSqlStr = "Update tpadetails SET AUTHRIZATIONNO=?,tparesponse = ?,preauthstatus=?,APPAMOUNT = ?,APPAMOUNTWORDS = ?,APPROVEDBY=?,REMARKS = ?,ROOMRENT = ?,DOCTORFEE= ?,OTHERS = ?,UPLOADEDTIME = ?,AUTHORIZEDTIME = ?,TIMEDIFF  = ?,totalappamount=? where RefNo = ?"
            updateCommand = New OleDbCommand(updateSqlStr, conn, txn)

            updateCommand.Parameters.AddWithValue("AUTHRIZATIONNO", tpaResObj.AUTHRIZATIONNO_Var)
            updateCommand.Parameters.AddWithValue("tparesponse", tpaResObj.tparesponse_Var)
            updateCommand.Parameters.AddWithValue("preauthstatus", tpaResObj.preauthstatus_Var)
            updateCommand.Parameters.AddWithValue("APPAMOUNT", tpaResObj.APPAMOUNT_Var)
            updateCommand.Parameters.AddWithValue("APPAMOUNTWORDS", tpaResObj.APPAMOUNTWORDS_Var)
            updateCommand.Parameters.AddWithValue("APPROVEDBY", tpaResObj.APPROVEDBY_Var)
            updateCommand.Parameters.AddWithValue("REMARKS", tpaResObj.REMARKS_Var)
            updateCommand.Parameters.AddWithValue("ROOMRENT", tpaResObj.ROOMRENT_Var)
            updateCommand.Parameters.AddWithValue("DOCTORFEE", tpaResObj.DOCTORFEE_Var)
            updateCommand.Parameters.AddWithValue("OTHERS", tpaResObj.OTHERS_Var)
            updateCommand.Parameters.AddWithValue("UPLOADEDTIME", tpaResObj.UPLOADEDTIME_Var)
            updateCommand.Parameters.AddWithValue("AUTHORIZEDTIME", tpaResObj.AUTHORIZEDTIME_Var)
            updateCommand.Parameters.AddWithValue("TIMEDIFF", tpaResObj.TIMEDIFF_Var)
            updateCommand.Parameters.AddWithValue("totalappamount", tpaResObj.totalappamount_Var)
            updateCommand.Parameters.AddWithValue("RefNo", tpaResObj.RefNo_Var)



            updateCommand.ExecuteNonQuery()

            histCommand = New OleDbCommand("HISTORYATTPA", conn, txn)
            histCommand.CommandType = CommandType.StoredProcedure
            histCommand.Parameters.AddWithValue("getrefno", tpaResObj.RefNo_Var)

            histCommand.ExecuteNonQuery()





            'Dim histidSql As String = "select HIST_TABLE_SIZE from hospdetails where refno='" + tpaResObj.RefNo_Var + "'"
            'Dim histid As String = Nothing
            ''WriteToEventLog(histidSql)

            'Dim hsCmd As OleDbCommand = New OleDbCommand(histidSql, conn, txn)
            'Dim histRdr As OleDbDataReader
            'histRdr = hsCmd.ExecuteReader()

            'If histRdr.Read() Then
            '    histid = histRdr("HIST_TABLE_SIZE").ToString()
            '    'WriteToEventLog(histid)
            'End If

            'updateSqlStr2 = "Update historytable SET AUTHRIZATIONNO=?,tparesponse = ?,preauthstatus=?,APPAMOUNT = ?,APPAMOUNTWORDS = ?,APPROVEDBY=?,REMARKS = ?,TPAROOMRENT = ?,TPADOCTORFEE= ?,TPAOTHERS = ?,UPLOADEDTIME = ?,AUTHORIZEDTIME = ?,TIMEDIFF  = ?,totalappamount=? where RefNo = ? and historyid=?"
            'updateCommand2 = New OleDbCommand(updateSqlStr2, conn, txn)

            'updateCommand2.Parameters.AddWithValue("AUTHRIZATIONNO", tpaResObj.AUTHRIZATIONNO_Var)
            'updateCommand2.Parameters.AddWithValue("tparesponse", tpaResObj.tparesponse_Var)
            'updateCommand2.Parameters.AddWithValue("preauthstatus", tpaResObj.preauthstatus_Var)
            'updateCommand2.Parameters.AddWithValue("APPAMOUNT", tpaResObj.APPAMOUNT_Var)
            'updateCommand2.Parameters.AddWithValue("APPAMOUNTWORDS", tpaResObj.APPAMOUNTWORDS_Var)
            'updateCommand2.Parameters.AddWithValue("APPROVEDBY", tpaResObj.APPROVEDBY_Var)
            'updateCommand2.Parameters.AddWithValue("REMARKS", tpaResObj.REMARKS_Var)
            'updateCommand2.Parameters.AddWithValue("TPAROOMRENT", tpaResObj.ROOMRENT_Var)
            'updateCommand2.Parameters.AddWithValue("TPADOCTORFEE", tpaResObj.DOCTORFEE_Var)
            'updateCommand2.Parameters.AddWithValue("TPAOTHERS", tpaResObj.OTHERS_Var)
            'updateCommand2.Parameters.AddWithValue("UPLOADEDTIME", tpaResObj.UPLOADEDTIME_Var)
            'updateCommand2.Parameters.AddWithValue("AUTHORIZEDTIME", tpaResObj.AUTHORIZEDTIME_Var)
            'updateCommand2.Parameters.AddWithValue("TIMEDIFF", tpaResObj.TIMEDIFF_Var)
            'updateCommand2.Parameters.AddWithValue("totalappamount", tpaResObj.totalappamount_Var)
            'updateCommand2.Parameters.AddWithValue("RefNo", tpaResObj.RefNo_Var)
            'updateCommand2.Parameters.AddWithValue("historyid", histid)


            'updateCommand2.ExecuteNonQuery()
            txn.Commit()
            Return True
            'WriteToEventLog("Executed the PreAuth Response Code...")
        Catch ex As Exception
            WriteToEventLog(ex.ToString())
            txn.Rollback()
            Return False
        Finally
            conn.Close()
            conn = Nothing
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Private Function insertTpaClaimsResponseToDb(ByVal tpaResObj As TpaResponse) As Boolean

        Dim updateSqlStr As String
        Dim conn As OleDbConnection
        Dim updateCommand As OleDbCommand
        Dim txn As OleDbTransaction = Nothing
        Dim conStr As String
        Dim result As Boolean = False
        Dim histCommand As OleDbCommand
        'Dim reader As StringReader
        'Dim ser As XmlSerializer

        Try
            'reader = New StringReader(xmlStr)
            'ser = New XmlSerializer(tpaResObj.GetType())
            'tpaResObj = ser.Deserialize(reader)

            WriteToEventLog("Entered into Claims Response Code...")
            conStr = ConfigurationManager.ConnectionStrings("tpaUserDbConnection").ConnectionString
            conn = New OleDbConnection(conStr)
            conn.Open()
            txn = conn.BeginTransaction()
            '            updateSqlStr = "Update tpadetails SET AUTHRIZATIONNO=:AUTHRIZATIONNO ,tparesponse = :tparesponse,preauthstatus=:preauthstatus,APPAMOUNT = :APPAMOUNT,APPAMOUNTWORDS = :APPAMOUNTWORDS,APPROVEDBY=:APPROVEDBY,REMARKS = :REMARKS,ROOMRENT = :ROOMRENT,DOCTORFEE= :DOCTORFEE,OTHERS = :OTHERS,UPLOADEDTIME = :UPLOADEDTIME,AUTHORIZEDTIME = :AUTHORIZEDTIME,TIMEDIFF  = :TIMEDIFF,totalappamount=:totalappamount where RefNo = :RefNo "
            'updateSqlStr = "Update tpadetails SET AUTHRIZATIONNO=?,tparesponse = ?,preauthstatus=?,APPAMOUNT = ?,APPAMOUNTWORDS = ?,APPROVEDBY=?,REMARKS = ?,ROOMRENT = ?,DOCTORFEE= ?,OTHERS = ?,UPLOADEDTIME = ?,AUTHORIZEDTIME = ?,TIMEDIFF  = ?,totalappamount=? where RefNo = ?"
            '            updateSqlStr = "update tpadetails set CLAIMPROTIME=?, CLAIMAPPAMOUNT=?, CLAIMRESPSTATUS=?, CLAIMSTATUS=?, CLAIMNUM =?,CLAIMAPPAMTINWORDS=?,CLAIM_ROOMRENT =?,CLAIM_CAPDOCFEE=?,CLAIMAPPROVER=?,CLAIM_OTHERS=?, CLAIM_REMARKS =? where REFNO=?"
            updateSqlStr = "update tpadetails set CLAIMPROTIME=?, CLAIMAPPAMOUNT=?, CLAIMRESPSTATUS=?, CLAIMSTATUS=?, CLAIMNUM =?,CLAIMAPPAMTINWORDS=?,CLAIM_ROOMRENT =?,CLAIM_CAPDOCFEE=?,CLAIMAPPROVER=?,CLAIM_OTHERS=?, CLAIM_REMARKS =? where REFNO=?"
            updateCommand = New OleDbCommand(updateSqlStr, conn, txn)


            WriteToEventLog("Enter into claims response....")

            updateCommand.Parameters.AddWithValue("@CLAIMPROTIME", tpaResObj.CLAIMPROTIME_var)
            updateCommand.Parameters.AddWithValue("@CLAIMAPPAMOUNT", tpaResObj.CLAIMAPPAMOUNT_var)
            updateCommand.Parameters.AddWithValue("@CLAIMRESPSTATUS", tpaResObj.CLAIMRESPSTATUS_var)
            updateCommand.Parameters.AddWithValue("@CLAIMSTATUS", tpaResObj.CLAIMSTATUS_var)
            updateCommand.Parameters.AddWithValue("@CLAIMNUM", tpaResObj.CLAIMNUM_var)
            updateCommand.Parameters.AddWithValue("@CLAIMAPPAMTINWORDS", tpaResObj.CLAIMAPPAMTINWORDS_var)
            updateCommand.Parameters.AddWithValue("@CLAIM_ROOMRENT", tpaResObj.CLAIM_ROOMRENT_var)
            updateCommand.Parameters.AddWithValue("@CLAIM_CAPDOCFEE", tpaResObj.CLAIM_CAPDOCFEE_var)
            updateCommand.Parameters.AddWithValue("@CLAIMAPPROVER", tpaResObj.CLAIMAPPROVER_var)
            updateCommand.Parameters.AddWithValue("@CLAIM_OTHERS", tpaResObj.CLAIM_OTHERS_var)
            updateCommand.Parameters.AddWithValue("@CLAIM_REMARKS", tpaResObj.CLAIM_REMARKS_var)
            updateCommand.Parameters.AddWithValue("@RefNo", tpaResObj.RefNo_Var)




            updateCommand.ExecuteNonQuery()
            WriteToEventLog("=====> Updated....")

            histCommand = New OleDbCommand("CLAIMHISTORYATTPA", conn, txn)
            histCommand.CommandType = CommandType.StoredProcedure
            histCommand.Parameters.AddWithValue("getrefno", tpaResObj.RefNo_Var)

            histCommand.ExecuteNonQuery()

            txn.Commit()
            result = True
        Catch ex As Exception
            WriteToEventLog(ex.ToString())
            txn.Rollback()
            result = False
        End Try
        Return result
    End Function

    Public Function WriteToEventLog(ByVal Entry As String, _
                                    Optional ByVal AppName As String = "HS Web Services", _
                                    Optional ByVal EventType As EventLogEntryType = EventLogEntryType.Information, _
                                    Optional ByVal LogName As String = "Application") As Boolean
        Dim objEventLog As New EventLog()

        Try
            'Register the App as an Event Source
            If Not EventLog.SourceExists(AppName) Then
                EventLog.CreateEventSource(AppName, LogName)
            End If

            objEventLog.Source = AppName
            objEventLog.WriteEntry(Entry, EventType)
            objEventLog.Close()
            Return True
        Catch Ex As Exception
            Return False
        End Try

    End Function

End Class
