using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class HCSignsSymptomsDAL
{
    
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HCSignsSymptomsDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateSignsSymptoms(string btnType, string entitycode, string SignsSymptoms, string UserId, string SignsSymptomsId)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_SIGNS_AND_SYMPTOMS_MASTER(ENTITY_CODE ,SIGNS_AND_SYMPTOMS  ,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,GETDATE())";
            }
            else
            {
                sql = "UPDATE HC_SIGNS_AND_SYMPTOMS_MASTER SET ENTITY_CODE=?,SIGNS_AND_SYMPTOMS =?,UPDATED_BY=?,UPDATE_TIME=GETDATE() WHERE SIGNS_AND_SYMPTOMS_ID  =? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@SIGNS_AND_SYMPTOMS", SignsSymptoms);
            cmd.Parameters.AddWithValue("@UPDATED_BY", UserId);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@SIGNS_AND_SYMPTOMS_ID", Convert.ToDouble(SignsSymptomsId));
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

    public DataTable GetSignsSymptoms(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            strQry = "select SIGNS_AND_SYMPTOMS_ID,ENTITY_CODE ,SIGNS_AND_SYMPTOMS,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_SIGNS_AND_SYMPTOMS_MASTER WHERE ENTITY_CODE  = ?";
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

    public bool CheckSignsSymptoms(string entitycode, string SignsSymptoms)
    {
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        bool flag =false;
        try
        {
            string strQry = "select *  from  HC_SIGNS_AND_SYMPTOMS_MASTER WHERE ENTITY_CODE  = ? and SIGNS_AND_SYMPTOMS=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@SignsSymptoms", SignsSymptoms);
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

    public DataTable GetSignsSymptomsAuto(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            strQry = "select SIGNS_AND_SYMPTOMS_ID,SIGNS_AND_SYMPTOMS from  HC_SIGNS_AND_SYMPTOMS_MASTER WHERE ENTITY_CODE=?";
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
