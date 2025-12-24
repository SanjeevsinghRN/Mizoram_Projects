using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class HCChiefComplaintMasterDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HCChiefComplaintMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateChiefComplaint(string btnType, string entitycode, string ChiefComplaint, string UserId, string ChiefComplaintId)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_CHIEF_COMPLAINT_MASTER(ENTITY_CODE ,CHIEF_COMPLAINT ,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,GETDATE())";
            }
            else
            {
                sql = "UPDATE HC_CHIEF_COMPLAINT_MASTER SET ENTITY_CODE=?,CHIEF_COMPLAINT=?,UPDATED_BY=?,UPDATE_TIME=GETDATE() WHERE CHIEF_COMPLAINT_MASTER_ID =? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@CHIEF_COMPLAINT", ChiefComplaint);
            cmd.Parameters.AddWithValue("@vUPDATED_BY", UserId);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@CHIEF_COMPLAINT_MASTER_ID", Convert.ToDouble(ChiefComplaintId));
            }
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

    public DataTable GetChiefComplaint(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            strQry = "select CHIEF_COMPLAINT_MASTER_ID,ENTITY_CODE ,CHIEF_COMPLAINT,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_CHIEF_COMPLAINT_MASTER WHERE ENTITY_CODE  = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool CheckChiefComplaint(string entitycode, string ChiefComplaint)
    {
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        bool flag =false;
        try
        {
            string strQry = "select *  from  HC_CHIEF_COMPLAINT_MASTER WHERE ENTITY_CODE  = ? and CHIEF_COMPLAINT=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ChiefComplaint", ChiefComplaint);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                flag = true;
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
            
        }
        return flag;
    }

    public DataTable GetChiefComplaintsAuto(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            strQry = "select CHIEF_COMPLAINT_MASTER_ID,CHIEF_COMPLAINT from  HC_CHIEF_COMPLAINT_MASTER where ENTITY_CODE=?";
            cmd = new OleDbCommand(strQry, conn); 
            cmd.Parameters.AddWithValue("@ENTITYCODE",entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
