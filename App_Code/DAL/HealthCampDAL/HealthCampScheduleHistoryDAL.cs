using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;

/// <summary>
/// Summary description for HealthCampScheduleHistoryDAL
/// </summary>
public class HealthCampScheduleHistoryDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
	public HealthCampScheduleHistoryDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetScheduleHistory(string refno,int HID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            // Karthick NCD Update 14/02/2015
            //string sql = "SELECT HS.REFNO,HS.HID,HS.PAYER_SCHEME_CODE,PP.POLICYNAME,HS.HOSPITAL_ZONE,HS.HOSPITAL_CODE,MH.HOSPNAME,HS.PAYER_CODE,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,HS.HC_ADDRESS,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,HS.APPROVE_STATUS,convert(varchar(10), HS.HC_DATE_FROM,103) HC_DATE_FROM,convert(varchar(10), HS.HC_DATE_TO,103) HC_DATE_TO,CONVERT(VARCHAR,HS.HC_TIME,100) AS HC_TIME,CONVERT(VARCHAR,HS.HC_ENDTIME,100) AS HC_ENDTIME,HS.HEALTH_CAMP_TYPE ,HS.CAMP_DR_ID,FD.DOCNAME,HS.CONTACT_NO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.SUBMIT_STATUS,datediff(DD,HC_DATE_FROM,HC_DATE_TO)+1 as DURATION,HS.PAYER_REMARKS,HS.PROVIDER_REMARKS,HS.APPROVE_STATUS,UPLOAD_PLAN_DOC1,UPLOAD_PLAN_DOC2,UPLOAD_PLAN_DOC1_REMARKS ,UPLOAD_PLAN_DOC2_REMARKS,HS.IS_INDENT,HS.SUBMIT_STATUS FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE  LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID LEFT OUTER JOIN MASTER_FIELDDOCTOR FD ON HS.CAMP_DR_ID=FD.FIELDDOCID WHERE HS.REFNO =? AND HS.HID=?";
            string sql = "SELECT HS.REFNO,HS.HID,HS.PAYER_SCHEME_CODE,PP.POLICYNAME,HS.HOSPITAL_ZONE,HS.HOSPITAL_CODE,MH.HOSPNAME,HS.PAYER_CODE,MT.TPANAME,HS.HC_DISTRICT ,HS.HC_TALUK ,HS.HC_VILLAGE,HS.HC_ADDRESS,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,HS.APPROVE_STATUS,convert(varchar(10), HS.HC_DATE_FROM,103) HC_DATE_FROM,convert(varchar(10), HS.HC_DATE_TO,103) HC_DATE_TO,CONVERT(VARCHAR,HS.HC_TIME,100) AS HC_TIME,CONVERT(VARCHAR,HS.HC_ENDTIME,100) AS HC_ENDTIME,HS.HEALTH_CAMP_TYPE ,HS.CAMP_DR_ID,FD.DOCNAME,HS.CONTACT_NO,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.SUBMIT_STATUS,datediff(DD,HC_DATE_FROM,HC_DATE_TO)+1 as DURATION,HS.PAYER_REMARKS,HS.PROVIDER_REMARKS,HS.APPROVE_STATUS,UPLOAD_PLAN_DOC1,UPLOAD_PLAN_DOC2,UPLOAD_PLAN_DOC1_REMARKS ,UPLOAD_PLAN_DOC2_REMARKS,HS.IS_INDENT,HS.SUBMIT_STATUS,HS.DM_MALE_SCREENED,HS.DM_FEMALE_SCREENED,HS.DM_MALE_POSITIVE, HS.DM_FEMALE_POSITIVE, HS.HT_MALE_SCREENED, HS.HT_FEMALE_SCREENED, HS.HT_MALE_POSITIVE, HS.HT_FEMALE_POSITIVE FROM HC_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE  LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID LEFT OUTER JOIN MASTER_FIELDDOCTOR FD ON HS.CAMP_DR_ID=FD.FIELDDOCID WHERE HS.REFNO =? AND HS.HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno",refno);
            cmd.Parameters.AddWithValue("@HID", HID);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetNCDScheduleHistory(string refno, int HID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = @"SELECT HS.*,PP.POLICYNAME,MH.HOSPNAME,MT.TPANAME,convert(varchar(10), HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,HS.APPROVE_STATUS,convert(varchar(10), HS.HC_DATE_FROM,103) HC_FROM_DATE,convert(varchar(10), HS.HC_DATE_TO,103) HC_TO_DATE,HS.HEALTH_CAMP_TYPE ,HS.CURRENT_STATUS,HS.SUBMIT_BY,HS.SUBMIT_STATUS,datediff(DD,HC_DATE_FROM,HC_DATE_TO)+1 as DURATION FROM NCD_SCHEDULE HS LEFT OUTER JOIN MASTERHOSPITAL MH ON  MH.HOSPCODE=HS.HOSPITAL_CODE LEFT OUTER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE LEFT OUTER JOIN PAYER_POLICY PP ON HS.PAYER_SCHEME_CODE=PP.POLICYID WHERE HS.REFNO =? AND HS.HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", HID);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable LoadHistoryGv(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HS.REFNO,HS.HID, MT.TPANAME,HS.SUBMIT_STATUS,convert(varchar(10),HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar,HS.SUBMIT_TIME,100),7) SUBMIT_TIME,HS.SUBMIT_BY,HS.APPROVE_STATUS,HS.APPROVE_BY,convert(varchar(10),HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,HS.CURRENT_STATUS  FROM HC_SCHEDULE HS INNER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);            
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadNCDHistoryGv(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HS.REFNO,HS.HID, MT.TPANAME,HS.SUBMIT_STATUS,convert(varchar(10),HS.SUBMIT_TIME,103)+' '+RIGHT(convert(varchar,HS.SUBMIT_TIME,100),7) SUBMIT_TIME,HS.SUBMIT_BY,HS.APPROVE_STATUS,HS.APPROVE_BY,convert(varchar(10),HS.APPROVE_TIME,103)+' '+RIGHT(convert(varchar,HS.APPROVE_TIME,100),7) APPROVE_TIME,HS.CURRENT_STATUS  FROM NCD_SCHEDULE HS INNER JOIN MASTERTPA MT ON MT.TPACODE=HS.PAYER_CODE WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadSpecialiyGv(string refno ,int HID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT PM.CategoryName SPECIALITYNAME,SPECIALITY_ID FROM  HC_SCHEDULE_SPECIALITY_AFF SA inner join PaclageCategoryMaster PM  ON 	SA.SPECIALITY_ID=PM.CategoryId WHERE REFNO=? AND HID=?";
           // string sql = "SELECT PM.SPECIALITYNAME,SPECIALITY_ID FROM  HC_SCHEDULE_SPECIALITY_AFF SA inner join MEDICALSPECIALITY PM  ON SA.SPECIALITY_ID=PM.SPECIALITYID WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", HID);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadUploadFilesGv(string refno,int HID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HS.REFNO,HS.HID,HS.UPLOAD_PLAN_DOC1,HS.UPLOAD_PLAN_DOC2,HS.UPLOAD_PLAN_DOC1_REMARKS,HS.UPLOAD_PLAN_DOC2_REMARKS FROM HC_SCHEDULE HS WHERE HS.REFNO=? AND HS.HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID",HID);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadPackagesGv(string refno,int HID,string  pkgid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT PK.PACKAGE_AFFILIATE_ID,HP.PACKAGE_NAME,HP.PACKAGE_ID,PA.PACKAGE_ITEM,PA.ITEM_CHARGES,PA.PACKAGE_ITEM_ID,FLOOR(PK.AMOUNT) AS AMOUNT,FLOOR(pk.QUANTITY) AS QUANTITY,FLOOR(pk.BILL_AMOUNT) AS BILL_AMOUNT,pk.REMARKS FROM HC_PACKAGE_AFFILIATE  PK INNER JOIN HC_PACKAGE_MASTER HP ON PK.PACKAGE_ID=HP.PACKAGE_ID INNER JOIN HC_PACKAGE_ITEM_MASTER  PA ON PK.PACKAGE_ITEM_ID=PA.PACKAGE_ITEM_ID WHERE PK.REFNO=? AND PK.HID=? AND PK.PACKAGE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", HID);
            cmd.Parameters.AddWithValue("@pkgid", pkgid);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable LoadPackageName(string refno ,int HID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HS.REFNO,HP.PACKAGE_NAME,HP.PACKAGE_ID,floor(HP.TOTAL_PACKAGE_CHARGES) TOTAL_PACKAGE_CHARGES FROM HC_SCHEDULE HS INNER JOIN HC_PACKAGE_AFFILIATE  PK ON HS.REFNO=PK.REFNO INNER JOIN HC_PACKAGE_MASTER HP ON PK.PACKAGE_ID=HP.PACKAGE_ID WHERE HS.REFNO=? AND HS.HID=? GROUP BY HS.REFNO,HP.PACKAGE_NAME,HP.PACKAGE_ID,HP.TOTAL_PACKAGE_CHARGES ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", HID);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable InsertPackageItems(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HS.REFNO,HP.PACKAGE_NAME,HP.PACKAGE_ID FROM HC_SCHEDULE HS INNER JOIN HC_PACKAGE_AFFILIATE  PK ON HS.REFNO=PK.REFNO INNER JOIN HC_PACKAGE_MASTER HP ON PK.PACKAGE_ID=HP.PACKAGE_ID WHERE HS.REFNO=? GROUP BY HS.REFNO,HP.PACKAGE_NAME,HP.PACKAGE_ID ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertScheduleResponseDetails(HCScheduleBO objHCScheduleBO, DataTable pkgDt, string userid)
    {
        SqlCommand cmd = null;     
        try
        {
            cmd = new SqlCommand("HC_SCHEDULERESPONSE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);           
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.APPROVE_STATUS);        
            cmd.Parameters.AddWithValue("@PROVIDER_REMARKS", objHCScheduleBO.PROVIDER_REMARKS);
            cmd.Parameters.AddWithValue("@APPROVE_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@APPROVE_BY", userid);
            cmd.Parameters.AddWithValue("@IS_INDENT", objHCScheduleBO.HCIndent);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);          
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = pkgDt;
            conn1.Open();
            cmd.ExecuteNonQuery();        
        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }       
    }

    public void InsertResponseDetails(HCScheduleBO objHCScheduleBO, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            String sql = "UPDATE HC_SCHEDULE SET CURRENT_STATUS =?  ,PROVIDER_REMARKS=?,APPROVE_STATUS=?,APPROVE_BY=?,APPROVE_TIME=SYSDATETIME(),IS_INDENT=? WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);           
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@PROVIDER_REMARKS", objHCScheduleBO.PROVIDER_REMARKS);
            cmd.Parameters.AddWithValue("@APPROVE_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@APPROVE_BY", userid);
            cmd.Parameters.AddWithValue("@IS_INDENT", objHCScheduleBO.HCIndent);
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);
           
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
         finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }    
        }
    }

    public void InsertScheduleIndentResponseDetails(HCScheduleBO objHCScheduleBO, DataTable pkgDt, string userid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_SCHEDULEINDENTRESPONSE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@PROVIDER_REMARKS", objHCScheduleBO.PROVIDER_REMARKS);
            cmd.Parameters.AddWithValue("@APPROVE_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@APPROVE_BY", userid);
            cmd.Parameters.AddWithValue("@IS_INDENT", objHCScheduleBO.HCIndent);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = pkgDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void InsertCancelDetails(HCScheduleBO objHCScheduleBO, string userid)
    {
        OleDbCommand cmd = null;
        try
        {
            String sql = "INSERT INTO HC_SCHEDULE ( REFNO, HID, SUBMIT_STATUS,SUBMIT_TIME,SUBMIT_BY,CURRENT_STATUS ,PAYER_SCHEME_CODE, PAYER_CODE, HOSPITAL_ZONE, HOSPITAL_CODE, HC_DISTRICT, HC_TALUK, HC_VILLAGE,HC_ADDRESS, HEALTH_CAMP_TYPE,CAMP_DR_ID, CONTACT_NO, HC_DATE_FROM, HC_DATE_TO,PAYER_REMARKS)VALUES( ?, ?, ?, SYSDATETIME(),?,?,?,?, ?, ?, ?, ?, ?,?, ?, ?, ?, ?, ?, ?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);
            cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@SUBMIT_BY", userid);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.Scheme);
            cmd.Parameters.AddWithValue("@PAYER_CODE", objHCScheduleBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@HOSPITAL_ZONE", objHCScheduleBO.HOSPITAL_ZONE);
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", objHCScheduleBO.HOSPITAL_CODE);
            cmd.Parameters.AddWithValue("@HC_DISTRICT", objHCScheduleBO.HC_DISTRICT);
            cmd.Parameters.AddWithValue("@HC_TALUK", objHCScheduleBO.HC_TALUK);
            cmd.Parameters.AddWithValue("@HC_VILLAGE", objHCScheduleBO.HC_VILLAGE);
            cmd.Parameters.AddWithValue("@HC_ADDRESS", objHCScheduleBO.HC_ADDRESS);
            cmd.Parameters.AddWithValue("@HEALTH_CAMP_TYPE", objHCScheduleBO.HEALTH_CAMP_TYPE);
            cmd.Parameters.AddWithValue("@CAMP_DR_ID", objHCScheduleBO.CAMP_DR_NAME);
            cmd.Parameters.AddWithValue("@CONTACT_NO", objHCScheduleBO.CONTACT_NO);
            cmd.Parameters.AddWithValue("@HC_DATE_FROM", Convert.ToDateTime(objHCScheduleBO.HC_DATE_FROM));
            cmd.Parameters.AddWithValue("@HC_DATE_TO", Convert.ToDateTime(objHCScheduleBO.HC_DATE_TO));
            cmd.Parameters.AddWithValue("@PAYER_REMARKS", objHCScheduleBO.PAYER_REMARKS);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void InsertIndentInfo(string status,string refno)
    {
        OleDbCommand cmd1 = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr=null;
        String sql1 = "";
        String sql = "";
        try
        {
             sql1 = "SELECT REFNO FROM HC_INDENTINFO WHERE REFNO=?";
             cmd1 = new OleDbCommand(sql1, conn); 
             cmd1.Parameters.AddWithValue("@REFNO", refno);
             conn.Open();
             odr = cmd.ExecuteReader();
              if (odr.Read())
              {
                  if(odr.HasRows)
                  {
                   sql = "UPDATE HC_INDENTINFO SET SCHU_STATUS=? WHERE REFNO=? AND HID=(select max(HID) HID from HC_INDENTINFO WHERE REFNO=?) ";
                   cmd = new OleDbCommand(sql, conn);
                   cmd.Parameters.AddWithValue("@SCHU_STATUS", status);
                   cmd.Parameters.AddWithValue("@REFNO", refno);
                   cmd.Parameters.AddWithValue("@REFNO", refno);
                   conn.Open();
                   cmd.ExecuteNonQuery();
                  }
              }
              odr.Close();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public int getMaxHid(string Refno)
    {
        int Hid = 0;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select MAX(HID) HID from HC_SCHEDULE where REFNO=?";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", Refno);            
            Hid=Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }
          
        }
        return Hid;
    }

    public int getNCDCampMaxHid(string Refno)
    {
        int Hid = 0;
        OleDbCommand cmd = null;
        try
        {
            string sql = "select MAX(HID) HID from NCD_SCHEDULE where REFNO=?";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", Refno);
            Hid = Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) { cmd.Dispose(); }

        }
        return Hid;
    }
    public int CheckIndentation(string refno)
    {
        OleDbCommand cmd = null;
        int cnt = 0;
        try
        {
            string sql = "SELECT COUNT(REFNO) REFNO FROM HC_INDENTINFO WHERE REFNO=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
           cnt=Convert.ToInt16(cmd.ExecuteScalar());    
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
           
        }
        return cnt;
    }

    public void InsertScheduleNewIndent(HCScheduleBO objHCScheduleBO, DataTable SpDt,DataTable PkgDt, string userid,string Type)
    {
        SqlCommand cmd = null;
        string refNo = "";
        try
        {
            cmd = new SqlCommand("HC_SCHEDULEINDENT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TYPE", Type);
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);
            cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@SUBMIT_BY", userid);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.Scheme);
            cmd.Parameters.AddWithValue("@PAYER_CODE", objHCScheduleBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@HOSPITAL_ZONE", objHCScheduleBO.HOSPITAL_ZONE);
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", objHCScheduleBO.HOSPITAL_CODE);
            cmd.Parameters.AddWithValue("@HC_DISTRICT", objHCScheduleBO.HC_DISTRICT);
            cmd.Parameters.AddWithValue("@HC_TALUK", objHCScheduleBO.HC_TALUK);
            cmd.Parameters.AddWithValue("@HC_VILLAGE", objHCScheduleBO.HC_VILLAGE);
            cmd.Parameters.AddWithValue("@HC_ADDRESS", objHCScheduleBO.HC_ADDRESS);
            cmd.Parameters.AddWithValue("@HEALTH_CAMP_TYPE", objHCScheduleBO.HEALTH_CAMP_TYPE);
            cmd.Parameters.AddWithValue("@CAMP_DR_ID", objHCScheduleBO.CAMP_DR_NAME);
            cmd.Parameters.AddWithValue("@CONTACT_NO", objHCScheduleBO.CONTACT_NO);
            cmd.Parameters.AddWithValue("@HC_DATE_FROM", Convert.ToDateTime(objHCScheduleBO.HC_DATE_FROM));
            cmd.Parameters.AddWithValue("@HC_DATE_TO", Convert.ToDateTime(objHCScheduleBO.HC_DATE_TO));
            cmd.Parameters.AddWithValue("@HC_TIME", objHCScheduleBO.HC_TIME);
            cmd.Parameters.AddWithValue("@HC_ENDTIME", objHCScheduleBO.HC_ENDTIME);         
            cmd.Parameters.AddWithValue("@PAYER_REMARKS", objHCScheduleBO.PAYER_REMARKS);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@IS_INDENT", objHCScheduleBO.HCIndent);
            SqlParameter param = cmd.Parameters.AddWithValue("@SPEC", SqlDbType.Structured);
            param.Value = SpDt;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = PkgDt;
            conn1.Open();
            cmd.ExecuteNonQuery();           
        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable GetHistSpeaciality(string HospName, string PAYERCODE, string refno, int Hid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            //string sql = "select EF.*,hf.SPECIALITYNAME SPECIALITYNAME1,hf.SPECIALITY_ID  from (SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID SPECIALITY_ID1,MS.SPECIALITYNAME  FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO AND HE.HID = SD.HID LEFT OUTER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.PAYER_CODE=? AND HE.PROVIDER_CODE=?) EF LEFT OUTER JOIN (SELECT PM.SPECIALITYNAME,SPECIALITY_ID FROM  HC_SCHEDULE_SPECIALITY_AFF SA inner join MEDICALSPECIALITY PM  ON SA.SPECIALITY_ID=PM.SPECIALITYID WHERE REFNO=? AND HID=?)HF on EF.SPECIALITY_ID1=HF.SPECIALITY_ID";
            string sql = "SELECT PM.CategoryName SPECIALITYNAME,SPECIALITY_ID FROM  HC_SCHEDULE_SPECIALITY_AFF SA inner join PaclageCategoryMaster PM  ON SA.SPECIALITY_ID=PM.CategoryId WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("@PAYER_CODE", PAYERCODE);
            // cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", HospName);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", Hid);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
