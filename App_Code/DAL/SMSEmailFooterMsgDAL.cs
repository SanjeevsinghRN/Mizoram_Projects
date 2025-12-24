using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Data.SqlClient;

/// <summary>
/// Summary description for SMSEmailFooterMsgDAL
/// </summary>
public class SMSEmailFooterMsgDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public SMSEmailFooterMsgDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertFooterMessage(string HidOperation, string StrHidEntity, string StrSms, string StrEmail, string UserId)
    {
        string updateQry = "";
        OleDbCommand cmd = null;
        try
        {
            if (HidOperation.Equals("I"))
            {
                updateQry = "INSERT INTO ENTITYMSG_SMSEMAIL(SMSFOOTER,EMAILFOOTER,ENTRYBY,ENTRYON,ENTITYCODE) VALUES (?,?,?, sysdatetime(),?)";
            }
            else
            {
                updateQry = "UPDATE ENTITYMSG_SMSEMAIL SET SMSFOOTER=?,EMAILFOOTER=?,ENTRYBY=?,ENTRYON= sysdatetime() WHERE ENTITYCODE=?";
            }

            cmd = new OleDbCommand(updateQry, conn);
            cmd.Parameters.AddWithValue("@SMSFOOTER", StrSms);
            cmd.Parameters.AddWithValue("@EMAILFOOTER", StrEmail);
            cmd.Parameters.AddWithValue("@ENTRYBY", UserId);
            cmd.Parameters.AddWithValue("@ENTITYCODE", StrHidEntity);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable CreateEntitySMSMessageCache(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = new DataTable();
        try
        {
            string sql = "SELECT SMSFOOTER,EMAILFOOTER FROM ENTITYMSG_SMSEMAIL WHERE ENTITYCODE=?";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetFooterMessage(string user, string EntityCode)
    {
        string selectQry = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            if (user.Equals("HS"))
            {
                selectQry = "SELECT a.ENTITYCODE,a.ENTITYNAME,b.SMSFOOTER,b.EMAILFOOTER,CASE WHEN b.ENTITYCODE IS NULL THEN 'I' ELSE 'U' END OPERATION FROM HSENTITY_VIEW a LEFT OUTER JOIN ENTITYMSG_SMSEMAIL b ON (a.ENTITYCODE=b.ENTITYCODE) ORDER BY LOWER(a.ENTITYNAME)";
            }
            else
            {
                selectQry = "SELECT SMSFOOTER,EMAILFOOTER FROM ENTITYMSG_SMSEMAIL WHERE ENTITYCODE=?";
            }

            cmd = new OleDbCommand(selectQry, conn);
            if (user.Equals("ENTITY"))
            {
                cmd.Parameters.AddWithValue("@ENTITYCODE", EntityCode);
            }
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string InsertSMSAuditTrail( string entitycode, string refno, string mobileno, string smsmessage, string smstatus, string UserId, string tpa_status, string tran_type,string response, string enableStatus, string msgLang)
    {
        SqlDataAdapter seqAdpt = null;
        string seqID = string.Empty;
        DataTable seqDT = null;
        string seqNo = string.Empty;
        try
        {
            int count = 0;
            while (count < 5)
            {
                seqAdpt = new SqlDataAdapter("select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo',N'SEQREF_No')", conn1);
                seqDT = new DataTable();
                seqAdpt.Fill(seqDT);
                seqID = Convert.ToString(seqDT.Rows[0].ItemArray.GetValue(0));
                count++;
                if (Convert.ToInt32(seqID.Length) > 0) break;
            }

            if (seqID.ToString().Length == 0) //sequence no is not generated
            {
                string SeqQry = "select count(*) from SMSAuditTrail";
                using (SqlCommand cmd = new SqlCommand(SeqQry, conn1))
                {
                    conn1.Open();
                    int numrows = (int)cmd.ExecuteScalar();
                    if (numrows > 0)
                    {
                        seqID = "S_" + numrows.ToString();
                    }
                    else
                    {
                        seqID = "S_0000";
                    }
                }
            }
            string Qry = "INSERT INTO SMSAuditTrail(sequenceNo,Entitycode,REFNO,MobileNo,SMSMESSAGE,SMSStatus,createdby,Tran_status,TranType,SMS_Response,Enable_Status,createdon, LANGTYPE) VALUES (@sequenceNo,@entitycode,@refno,@mobileno,@smsmessage,@smstatus,@UserId,@tpastatus,@trantype,@response,@enable, sysdatetime(),@LANGTYPE)";
            using (SqlCommand cmd = new SqlCommand(Qry, conn1))
            {
                cmd.Parameters.AddWithValue("@sequenceNo", seqID);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.Parameters.AddWithValue("@mobileno", mobileno);
                cmd.Parameters.AddWithValue("@smsmessage", smsmessage);
                cmd.Parameters.AddWithValue("@smstatus", smstatus);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@tpastatus", tpa_status);
                cmd.Parameters.AddWithValue("@trantype", tran_type);
                cmd.Parameters.AddWithValue("@response", response);
                cmd.Parameters.AddWithValue("@enable", enableStatus);
                cmd.Parameters.AddWithValue("@LANGTYPE", msgLang);
                conn1.Open();
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (seqDT != null)
            {
                seqDT.Dispose();
            }
            if (seqAdpt != null)
            {
                seqAdpt.Dispose();
            }
        }
        return seqID;
    }

    public DataTable getSMSMIS(string entitycode, string provider, string zone, string calender1, string calender2)
    {
        string selectQry = string.Empty;
        string strcondition = string.Empty;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        CultureInfo cul;
        DateTime todate;
        DateTime fromdate;
        try
        {

            cul = new CultureInfo("ru-RU");
            todate = new DateTime();
            fromdate = new DateTime();

            if (calender1.Length > 0 && calender2.Length > 0)
            {

                strcondition += @" and createdon between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
                
            }
            else
            {

                strcondition += "  and createdon >GETDATE()-15 ";
                
            }

            if (zone.Length > 0)
            {
                strcondition += " and PD.PAYER_ZONE=? ";
                
            }

            if (provider.Length > 0)
            {
                strcondition += " and PD.HOSP_CODE=? ";

            }

            selectQry = @"Select ST.REFNO,PD.PAYER_ZONE,HS.HOSPNAME, MobileNo,SMSMESSAGE,SMSStatus,createdby,createdon,case 
when ST.LANGTYPE='ENGLISH' and LEN(ST.SMSMESSAGE)>160 then ceiling (LEN(ST.SMSMESSAGE)/ cast(153 As float))
when ST.LANGTYPE='ENGLISH' and LEN(ST.SMSMESSAGE)<=160 then ceiling (LEN(ST.SMSMESSAGE)/ cast( LEN(ST.SMSMESSAGE) as float))
when ST.LANGTYPE='OTHERS' and LEN(ST.SMSMESSAGE)>67 then ceiling (LEN(ST.SMSMESSAGE)/cast(67 As float))
when ST.LANGTYPE='OTHERS' and LEN(ST.SMSMESSAGE)<=67 then ceiling (LEN(ST.SMSMESSAGE)/ CAST( LEN(ST.SMSMESSAGE) AS float) )
end SMS_Count,sms_response,LANGTYPE from SMSAuditTrail ST inner join PREAUTH_DRAFT PD on ST.REFNO= PD.REFNO inner join HOSPDETAILS HS on HS.REFNO= ST.REFNO 
                                where ST.Entitycode=? " + strcondition +" order by createdon desc";

            cmd = new OleDbCommand(selectQry, conn);

            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);

            if (calender1.Length > 0 && calender2.Length > 0)
            {
                if (DateTime.TryParse(calender1, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(calender2, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", todate);
                    cmd.Parameters.AddWithValue("@tillparam", fromdate);
                }
            }
           

            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("vtpazone", zone);
            }
            if (provider.Length > 0)
            {
                cmd.Parameters.AddWithValue("vhospcode", provider);
            }
                      
            
            
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getSMSContent(string entitycode, string trantype, string status)
    {
        string selectQry = string.Empty;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            
            selectQry = @"Select ISNULL(VMSG, '') VMSG, ISNULL(EMSG, '') EMSG, SMSLang from Tbl_SMSMsgTemplate where entitycode = ? 
                          and STATUs = ? and TranType=?";
            
            cmd = new OleDbCommand(selectQry, conn);

            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@trantype", trantype);
            
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getAllRefNo(string entitycode)
    {
        string selectQry = string.Empty;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {

            selectQry = @"select Refno from SMSAuditTrail where Entitycode =? group by REFNO";

            cmd = new OleDbCommand(selectQry, conn);

            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            

            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void setSMSResponse(string refno, string response, string entitycode)
    {
        try
        {

            string Qry = @"update SMSAuditTrail set SMS_Response = ? where RefNo =? and entitycode=? ";
                           

            using (OleDbCommand cmd = new OleDbCommand(Qry, conn))
            {

                cmd.Parameters.AddWithValue("@response", response);
                cmd.Parameters.AddWithValue("@refno", refno);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                conn.Open();
                cmd.ExecuteNonQuery();

            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

        }
    }
    public void UpdateSMSResponse(string smsResponse, string seqNo)
    {
        try
        {

            string Qry = @"update SMSAuditTrail set SMS_Response = ?, smsstatus='send' where sequenceNo=? ";
            using (OleDbCommand cmd = new OleDbCommand(Qry, conn))
            {
                cmd.Parameters.AddWithValue("@smsResponse", smsResponse);
                cmd.Parameters.AddWithValue("@seqNo", seqNo);
                conn.Open();
                cmd.ExecuteNonQuery();
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

        }
    }
    #endregion
}
