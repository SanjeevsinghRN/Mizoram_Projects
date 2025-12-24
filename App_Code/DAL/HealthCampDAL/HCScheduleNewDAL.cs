using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for HCScheduleNewDAL
/// </summary>
public class HCScheduleNewDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    #endregion

    #region  CONSTRUCTOR
    public HCScheduleNewDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region  PUBLIC METHODS 

    public DataTable GetHCDoc(string Entitycode,string provoidercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT  MF.FIELDDOCID,MF.DOCNAME,MF.MOBILE FROM MASTER_FIELDDOCTOR MF LEFT OUTER JOIN AFF_FIELDDOC_PROVIDER AF ON MF.FIELDDOCID=AF.FIELDDOC    where ENTITYCODE=? AND AF.PROVIDERCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", Entitycode);
             cmd.Parameters.AddWithValue("@PROVIDERCODE", provoidercode);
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
    
    public DataTable GetHCTaluk(string Entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT TALUKID,TALUKNAME FROM ENTITY_TALUK where ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", Entitycode);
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

    public DataTable SaveHCPackages(string pkgid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT  HC_PACKAGE_MASTER.PACKAGE_ID, PACKAGE_ITEM,FLOOR(ITEM_CHARGES) ITEM_CHARGES,PACKAGE_NAME,PT.PACKAGE_ITEM_ID FROM HC_PACKAGE_ITEM_MASTER PT INNER JOIN HC_PACKAGE_ITEMS_AFFILIATE  PF ON PT.PACKAGE_ITEM_ID = PF.PACKAGE_ITEM_ID INNER JOIN HC_PACKAGE_MASTER ON PF.PACKAGE_ID =HC_PACKAGE_MASTER.PACKAGE_ID where  HC_PACKAGE_MASTER.PACKAGE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PACKAGE_ID", pkgid);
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

    public DataTable LoadStatus(string role)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "select STATUS_CODE,STATUS_DETAIL FROM HC_STATUS_BY_ROLE WHERE USER_ROLE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("USER_ROLE", role);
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

    public DataTable GetPackagesID(string pkid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT  HC_PACKAGE_MASTER.PACKAGE_ID,PF.PACKAGE_ITEM_ID,ITEM_CHARGES,TOTAL_PACKAGE_CHARGES FROM HC_PACKAGE_ITEM_MASTER PT INNER JOIN HC_PACKAGE_ITEMS_AFFILIATE  PF ON PT.PACKAGE_ITEM_ID = PF.PACKAGE_ITEM_ID INNER JOIN HC_PACKAGE_MASTER ON PF.PACKAGE_ID =HC_PACKAGE_MASTER.PACKAGE_ID where  HC_PACKAGE_MASTER.PACKAGE_NAME  in (" + pkid + ")";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("Package_id", pkid);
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

    public string InsertScheduleNewDetails(HCScheduleBO objHCScheduleBO,DataTable SpDt,DataTable pkgDt,string userid,string type)
    {
        SqlCommand cmd = null;
        string refNo = "";
        try
        {
            cmd = new SqlCommand("HC_SCHEDULENEW", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID",objHCScheduleBO.HID);
            cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@SUBMIT_BY", userid);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.Scheme);
            cmd.Parameters.AddWithValue("@PAYER_CODE",  objHCScheduleBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@HOSPITAL_ZONE",  objHCScheduleBO.HOSPITAL_ZONE);
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", objHCScheduleBO.HOSPITAL_CODE);
            cmd.Parameters.AddWithValue("@HC_DISTRICT",objHCScheduleBO.HC_DISTRICT );
            cmd.Parameters.AddWithValue("@HC_TALUK",objHCScheduleBO.HC_TALUK );
            cmd.Parameters.AddWithValue("@HC_VILLAGE", objHCScheduleBO.HC_VILLAGE);
            cmd.Parameters.AddWithValue("@HC_ADDRESS",objHCScheduleBO.HC_ADDRESS );
            cmd.Parameters.AddWithValue("@HEALTH_CAMP_TYPE", objHCScheduleBO.HEALTH_CAMP_TYPE);
            cmd.Parameters.AddWithValue("@CAMP_DR_ID", objHCScheduleBO.CAMP_DR_NAME);
            cmd.Parameters.AddWithValue("@CONTACT_NO", objHCScheduleBO.CONTACT_NO);
            cmd.Parameters.AddWithValue("@HC_DATE_FROM",Convert.ToDateTime(objHCScheduleBO.HC_DATE_FROM ));
            cmd.Parameters.AddWithValue("@HC_DATE_TO", Convert.ToDateTime(objHCScheduleBO.HC_DATE_TO));
            cmd.Parameters.AddWithValue("@HC_TIME",objHCScheduleBO.HC_TIME);
            cmd.Parameters.AddWithValue("@HC_ENDTIME", objHCScheduleBO.HC_ENDTIME);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1", objHCScheduleBO.UPLOAD_PLAN_DOC1);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2", objHCScheduleBO.UPLOAD_PLAN_DOC2);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC1_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC2_REMARKS);
            cmd.Parameters.AddWithValue("@PAYER_REMARKS", objHCScheduleBO.PAYER_REMARKS);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            SqlParameter param = cmd.Parameters.AddWithValue("@SPEC", SqlDbType.Structured);
            param.Value = SpDt;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = pkgDt;
            // Karthick NCD Update 14/02/2015
            cmd.Parameters.AddWithValue("@DM_MALE_SCREENED", objHCScheduleBO.DM_MALE_SCREENED);
            cmd.Parameters.AddWithValue("@DM_FEMALE_SCREENED", objHCScheduleBO.DM_FEMALE_SCREENED);
            cmd.Parameters.AddWithValue("@DM_MALE_POSITIVE", objHCScheduleBO.DM_MALE_POSITIVE);
            cmd.Parameters.AddWithValue("@DM_FEMALE_POSITIVE", objHCScheduleBO.DM_FEMALE_POSITIVE);
            cmd.Parameters.AddWithValue("@HT_MALE_SCREENED", objHCScheduleBO.HT_MALE_SCREENED);
            cmd.Parameters.AddWithValue("@HT_FEMALE_SCREENED", objHCScheduleBO.HT_FEMALE_SCREENED);
            cmd.Parameters.AddWithValue("@HT_MALE_POSITIVE", objHCScheduleBO.HT_MALE_POSITIVE);
            cmd.Parameters.AddWithValue("@HT_FEMALE_POSITIVE", objHCScheduleBO.HT_FEMALE_POSITIVE);
            cmd.Parameters.AddWithValue("@type", type);
            SqlParameter RefId = null;
            RefId = new SqlParameter("@refid", SqlDbType.VarChar);
            RefId.Direction = ParameterDirection.Output;
            RefId.Size = 30;
            cmd.Parameters.Add(RefId);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = RefId.Value.ToString();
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

        return refNo;
    }

    public void InsertScheduleCancelDetails(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable pkgDt, string userid)
    {
        SqlCommand cmd = null;     
        try
        {
            cmd = new SqlCommand("HC_SCHEDULECANCEL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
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
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1", objHCScheduleBO.UPLOAD_PLAN_DOC1);          
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC1_REMARKS);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2", objHCScheduleBO.UPLOAD_PLAN_DOC2);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC2_REMARKS);
            cmd.Parameters.AddWithValue("@PAYER_REMARKS", objHCScheduleBO.PAYER_REMARKS);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            SqlParameter param = cmd.Parameters.AddWithValue("@SPEC", SqlDbType.Structured);
            param.Value = SpDt;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = pkgDt;
            // cmd.Parameters.AddWithValue("@pkg", objHCScheduleBO.VALIDATOR_REMARKS);
            //SqlParameter RefId = null;
            //RefId = new SqlParameter("@refid", SqlDbType.VarChar);
            //RefId.Direction = ParameterDirection.Output;
            //RefId.Size = 30;
            //cmd.Parameters.Add(RefId);
            conn1.Open();
            cmd.ExecuteNonQuery();
           // refNo = RefId.Value.ToString();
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

    public void InsertScheduleResubmitDetails(HCScheduleBO objHCScheduleBO, DataTable SpDt, DataTable pkgDt, string userid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_SCHEDULERESUBMIT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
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
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1", objHCScheduleBO.UPLOAD_PLAN_DOC1);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC1_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2", objHCScheduleBO.UPLOAD_PLAN_DOC2);
            //cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC2_REMARKS);           
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            SqlParameter param = cmd.Parameters.AddWithValue("@SPEC", SqlDbType.Structured);
            param.Value = SpDt;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@PACKAGE", SqlDbType.Structured);
            param1.Value = pkgDt;

            // Karthick NCD Update 14/02/2015
            cmd.Parameters.AddWithValue("@DM_MALE_SCREENED", objHCScheduleBO.DM_MALE_SCREENED);
            cmd.Parameters.AddWithValue("@DM_FEMALE_SCREENED", objHCScheduleBO.DM_FEMALE_SCREENED);
            cmd.Parameters.AddWithValue("@DM_MALE_POSITIVE", objHCScheduleBO.DM_MALE_POSITIVE);
            cmd.Parameters.AddWithValue("@DM_FEMALE_POSITIVE", objHCScheduleBO.DM_FEMALE_POSITIVE);
            cmd.Parameters.AddWithValue("@HT_MALE_SCREENED", objHCScheduleBO.HT_MALE_SCREENED);
            cmd.Parameters.AddWithValue("@HT_FEMALE_SCREENED", objHCScheduleBO.HT_FEMALE_SCREENED);
            cmd.Parameters.AddWithValue("@HT_MALE_POSITIVE", objHCScheduleBO.HT_MALE_POSITIVE);
            cmd.Parameters.AddWithValue("@HT_FEMALE_POSITIVE", objHCScheduleBO.HT_FEMALE_POSITIVE);
            // cmd.Parameters.AddWithValue("@pkg", objHCScheduleBO.VALIDATOR_REMARKS);
            //SqlParameter RefId = null;
            //RefId = new SqlParameter("@refid", SqlDbType.VarChar);
            //RefId.Direction = ParameterDirection.Output;
            //RefId.Size = 30;
            //cmd.Parameters.Add(RefId);
            conn1.Open();
            cmd.ExecuteNonQuery();
            // refNo = RefId.Value.ToString();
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


    public void InsertImages(string img1,string remarks1, string img2,string remarks2, string Refno,int HID)
    {
        OleDbCommand cmd = null;
        try
        {
            String sql = "UPDATE HC_SCHEDULE SET UPLOAD_PLAN_DOC1=?,UPLOAD_PLAN_DOC1_REMARKS=?,UPLOAD_PLAN_DOC2=?,UPLOAD_PLAN_DOC2_REMARKS=? WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1", img1);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC1_REMARKS", remarks1);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2", img2);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC2_REMARKS", remarks2);
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            cmd.Parameters.AddWithValue("@HID", HID);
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

    public void InsertRescheduleDetails(string userid,string REFNO,int HID)
    {
        OleDbCommand cmd = null;
        try
        {
            String sql = "UPDATE HC_SCHEDULE SET  SUBMIT_TIME=SYSDATETIME(),SUBMIT_BY  =? ,CURRENT_STATUS =?,APPROVE_STATUS=?,APPROVE_BY=?,APPROVE_TIME=SYSDATETIME() WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@SUBMIT_BY", userid);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", "CANCELLED");          
            cmd.Parameters.AddWithValue("@APPROVE_STATUS", "CANCELLED");
            cmd.Parameters.AddWithValue("@APPROVE_BY", userid);
            cmd.Parameters.AddWithValue("@REFNO", REFNO);
            cmd.Parameters.AddWithValue("@HID", HID);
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

    public void DeletePackage(string refno, int hid,string packageid)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "DELETE FROM HC_PACKAGE_AFFILIATE WHERE REFNO=? AND HID=? AND PACKAGE_ID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            cmd.Parameters.AddWithValue("@PACKAGE_ID", packageid);
            conn.Open();
            cmd.ExecuteNonQuery();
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
    }


    public string InsertNCDCamp(NCDScheduleBO objHCScheduleBO)
    {
        SqlCommand cmd = null;
        string refNo = "";
        try
        {
            cmd = new SqlCommand("NCD_SCHEDULENEW", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objHCScheduleBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHCScheduleBO.HID);

            cmd.Parameters.AddWithValue("@SUBMIT_STATUS", objHCScheduleBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@SUBMIT_BY", objHCScheduleBO.SUBMIT_BY);
            cmd.Parameters.AddWithValue("@PAYER_REMARKS", objHCScheduleBO.PAYER_REMARKS);

            cmd.Parameters.AddWithValue("@APPROVE_STATUS", objHCScheduleBO.APPROVE_STATUS);
            cmd.Parameters.AddWithValue("@APPROVE_BY", objHCScheduleBO.APPROVE_BY);
            cmd.Parameters.AddWithValue("@PROVIDER_REMARKS", objHCScheduleBO.PROVIDER_REMARKS);

            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHCScheduleBO.CURRENT_STATUS);
            
            cmd.Parameters.AddWithValue("@PAYER_SCHEME_CODE", objHCScheduleBO.PAYER_SCHEME_CODE);
            cmd.Parameters.AddWithValue("@PAYER_CODE", objHCScheduleBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@HOSPITAL_ZONE", objHCScheduleBO.HOSPITAL_ZONE);
            cmd.Parameters.AddWithValue("@HOSPITAL_CODE", objHCScheduleBO.HOSPITAL_CODE);

            cmd.Parameters.AddWithValue("@HC_DISTRICT", objHCScheduleBO.HC_DISTRICT);
            cmd.Parameters.AddWithValue("@HC_TALUK", objHCScheduleBO.HC_TALUK);
            cmd.Parameters.AddWithValue("@HC_VILLAGE", objHCScheduleBO.HC_VILLAGE);
            cmd.Parameters.AddWithValue("@HC_ADDRESS", objHCScheduleBO.HC_ADDRESS);
            
            cmd.Parameters.AddWithValue("@HEALTH_CAMP_TYPE", objHCScheduleBO.HEALTH_CAMP_TYPE);
            cmd.Parameters.AddWithValue("@HC_DATE_FROM", Convert.ToDateTime(objHCScheduleBO.HC_DATE_FROM));
            cmd.Parameters.AddWithValue("@HC_DATE_TO", Convert.ToDateTime(objHCScheduleBO.HC_DATE_TO));            
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC", objHCScheduleBO.UPLOAD_PLAN_DOC);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC_REMARKS", objHCScheduleBO.UPLOAD_PLAN_DOC_REMARKS);



            cmd.Parameters.AddWithValue("@CA_CX_SCREENED", objHCScheduleBO.CA_CX_SCREENED);
            cmd.Parameters.AddWithValue("@CA_BR_SCREENED", objHCScheduleBO.CA_BR_SCREENED);
            cmd.Parameters.AddWithValue("@CA_CX_POSITIVE", objHCScheduleBO.CA_CX_POSITIVE);
            cmd.Parameters.AddWithValue("@CA_BR_POSITIVE", objHCScheduleBO.CA_BR_POSITIVE);

            //SqlParameter param = cmd.Parameters.AddWithValue("@SPEC", SqlDbType.Structured);
            //param.Value = SpDt;

            SqlParameter RefId = null;
            RefId = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            RefId.Direction = ParameterDirection.Output;
            RefId.Size = 30;
            cmd.Parameters.Add(RefId);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = RefId.Value.ToString();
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

        return refNo;
    }


    public void UploadNCDCampFile(string Refno, int HID, string fileName, string remarks)
    {
        OleDbCommand cmd = null;
        try
        {
            String sql = "UPDATE NCD_SCHEDULE SET UPLOAD_PLAN_DOC=?,UPLOAD_PLAN_DOC_REMARKS=? WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC", fileName);
            cmd.Parameters.AddWithValue("@UPLOAD_PLAN_DOC_REMARKS", remarks);            
            cmd.Parameters.AddWithValue("@REFNO", Refno);
            cmd.Parameters.AddWithValue("@HID", HID);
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
#endregion
}
