using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for TPAPackageBufferDAL
/// </summary>
public class TPAPackageBufferDAL
{
    #region PRIVATE FIELDS

    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter adpt = null;

    #endregion


    #region CONSTRUCTOR

    public TPAPackageBufferDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion


    #region PUBLIC METHODS


    public DataTable CheckBufferAmt(string entitycode, string PolicyName)
    {

        DataTable dt = null;
        try
        {
            string sql = "Select ISNULL(BUFFER_COVERAGE_FAMILY1,0) BUFFER_COVERAGE_FAMILY1,ISNULL(BUFFER_COVERAGE_FAMILY2,0) BUFFER_COVERAGE_FAMILY2 from PAYER_POLICY where POLICYNAME=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPolicyName", PolicyName);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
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

    public double getBufferAmount(string entitycode, string PolicyID, string healthSchemeId)
    {

        double bufferAmount = 0;
        try
        {
            string sql = "SELECT ISNULL(BUFFER_COVERAGE_FAMILY2,0) FROM PAYER_HEALTHSCHEME WHERE GETDATE()"
                        + " BETWEEN FROMDATE AND TODATE AND SCHEMEID=? And ENTITYCODE=? and UID=?";
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPolicyID", PolicyID);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vhealthSchemeId", healthSchemeId);
            conn.Open();
            if (cmd.ExecuteScalar() != null)
            {
                bufferAmount = Convert.ToDouble(cmd.ExecuteScalar());
            }

        }
        catch (Exception Ex)
        {
            throw (Ex);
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
        return bufferAmount;
    }


    public DataTable FillPayerPackageBufferdetails(string entitycode, object ProcedureName, string PolicyProduct, string healthSchemeId)
    {
        DataTable dt = null;
        try
        {
            string sql = "Select * from PayerPackageBuffer where ENTITYCODE=? AND PROCEDURENAME=? AND POLICYPRODUCT=? and healthSchemeId=? order by UpdatedOn desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vProcedureName", ProcedureName);
            cmd.Parameters.AddWithValue("vPolicyName", PolicyProduct);
            cmd.Parameters.AddWithValue("VhealthSchemeId", healthSchemeId);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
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

    public void SaveTPAPackageBuffer(string entitycode, int Hid, string PolicyProduct, string ProcedureCode, string ProcedureName, double BufferAmount, string user, DateTime UpdatedOn, string PolicyId, string isEnabled, int IsCommtAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {
        OleDbCommand cmd1 = null;

        try
        {
            string sql = "INSERT INTO PayerPackageBuffer(EntityCode,PolicyProduct,ProcedureCode,ProcedureName,BufferAmount,UpdatedBy,UpdatedOn,PolicyId,isEnabled, IsCommtAppReq, isCmoApp, isCHApp,HEALTHSCHEMEID) VALUES(?,?,?,?,?,?,getdate(),?,?,?,?,?,?)";
            string sql1 = "INSERT INTO PayerPackageBufferTrail(EntityCode,Hid,PolicyProduct,ProcedureCode,ProcedureName,BufferAmount,UpdatedBy,UpdatedOn,PolicyId,isEnabled, IsCommtAppReq, isCmoApp, isCHApp,HEALTHSCHEMEID) VALUES(?,?,?,?,?,?,?,getdate(),?,?,?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("EntityCode", entitycode);
            cmd.Parameters.AddWithValue("PolicyProduct", PolicyProduct);
            cmd.Parameters.AddWithValue("ProcedureCode", ProcedureCode);
            cmd.Parameters.AddWithValue("ProcedureName", ProcedureName);
            cmd.Parameters.AddWithValue("BufferAmount", BufferAmount);
            cmd.Parameters.AddWithValue("UpdatedBy", user);
            //cmd.Parameters.AddWithValue("UpdatedOn", UpdatedOn);
            cmd.Parameters.AddWithValue("PolicyId", PolicyId);
            cmd.Parameters.AddWithValue("isEnabled", isEnabled);
            cmd.Parameters.AddWithValue("IsCommtAppReq", IsCommtAppReq);
            cmd.Parameters.AddWithValue("isCmoApp", isCmoApp);
            cmd.Parameters.AddWithValue("isCHApp", isCHApp);
            cmd.Parameters.AddWithValue("healthSchemeId", healthSchemeId);

            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("EntityCode", entitycode);
            cmd1.Parameters.AddWithValue("Hid", Hid);
            cmd1.Parameters.AddWithValue("PolicyProduct", PolicyProduct);
            cmd1.Parameters.AddWithValue("ProcedureCode", ProcedureCode);
            cmd1.Parameters.AddWithValue("ProcedureName", ProcedureName);
            cmd1.Parameters.AddWithValue("BufferAmount", BufferAmount);
            cmd1.Parameters.AddWithValue("UpdatedBy", user);
            //cmd1.Parameters.AddWithValue("UpdatedOn", UpdatedOn);
            cmd1.Parameters.AddWithValue("PolicyId", PolicyId);
            cmd1.Parameters.AddWithValue("isEnabled", isEnabled);
            cmd1.Parameters.AddWithValue("IsCommtAppReq", IsCommtAppReq);
            cmd1.Parameters.AddWithValue("isCmoApp", isCmoApp);
            cmd1.Parameters.AddWithValue("isCHApp", isCHApp);
            cmd1.Parameters.AddWithValue("healthSchemeId", healthSchemeId);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
        }
    }


    public DataTable FillGridTPAPackageTrail(string entitycode, string ProcedureName, string PolicyProduct, string healthSchemeId)
    {
        DataTable dt = null;
        try
        {
            string sql = "Select *,(CASE isEnabled WHEN 0 THEN 'Enable'WHEN 1 THEN 'Disable' END) EnabledVal,convert(varchar(10),UpdatedOn,103)+' '+RIGHT(convert(varchar, UpdatedOn,100),7) UpdatedOn1, (CASE isnull(IsCommtAppReq,0) WHEN 0 THEN 'No'WHEN 1 THEN 'Yes' END) IsCmtAppReq,  (CASE isnull(IsCmoApp,0) WHEN 0 THEN 'No'WHEN 1 THEN 'Yes' END) IsCmoAppReq , (CASE isnull(IsCHApp,0) WHEN 0 THEN 'No'WHEN 1 THEN 'Yes' END) IsCHAppReq  from PayerPackageBufferTrail where ENTITYCODE=? AND PROCEDURENAME=? AND POLICYPRODUCT=? and healthSchemeId=? order by UpdatedOn desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vPROCEDURENAME", ProcedureName);
            cmd.Parameters.AddWithValue("vPOLICYPRODUCT", PolicyProduct);
            cmd.Parameters.AddWithValue("vhealthSchemeId", healthSchemeId);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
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

    public void UpdateTPAPackageBuffer(string entitycode, int Hid, string PolicyProduct, string ProcedureCode, string ProcedureName, double BufferAmount, string user, DateTime UpdatedOn, string PolicyId, string isEnabled, int IsCommAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {
        OleDbCommand cmd1 = null;

        try
        {
            string sql = "Update PayerPackageBuffer SET BufferAmount=?,UpdatedBy=?,UpdatedOn=? , IsCommtAppReq =?, isCmoApp=?, isCHApp=? where  ENTITYCODE=? AND PROCEDURENAME=? AND POLICYPRODUCT=? and HEALTHSCHEMEID=?";
            string sql1 = "INSERT INTO PayerPackageBufferTrail(EntityCode,Hid,PolicyProduct,ProcedureCode,ProcedureName,BufferAmount,UpdatedBy,UpdatedOn,PolicyId,isEnabled, IsCommtAppReq,isCmoApp,isCHApp,HEALTHSCHEMEID) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("BufferAmount", BufferAmount);
            cmd.Parameters.AddWithValue("UpdatedBy", user);
            cmd.Parameters.AddWithValue("UpdatedOn", UpdatedOn);
            cmd.Parameters.AddWithValue("IsCommtAppReq", IsCommAppReq);
            cmd.Parameters.AddWithValue("isCmoApp", isCmoApp);
            cmd.Parameters.AddWithValue("isCHApp", isCHApp);
            cmd.Parameters.AddWithValue("EntityCode", entitycode);
            cmd.Parameters.AddWithValue("ProcedureName", ProcedureName);
            cmd.Parameters.AddWithValue("PolicyProduct", PolicyProduct);
            cmd.Parameters.AddWithValue("healthSchemeId", healthSchemeId);

            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("EntityCode", entitycode);
            cmd1.Parameters.AddWithValue("Hid", Hid);
            cmd1.Parameters.AddWithValue("PolicyProduct", PolicyProduct);
            cmd1.Parameters.AddWithValue("ProcedureCode", ProcedureCode);
            cmd1.Parameters.AddWithValue("ProcedureName", ProcedureName);
            cmd1.Parameters.AddWithValue("BufferAmount", BufferAmount);
            cmd1.Parameters.AddWithValue("UpdatedBy", user);
            cmd1.Parameters.AddWithValue("UpdatedOn", UpdatedOn);
            cmd1.Parameters.AddWithValue("PolicyId", PolicyId);
            cmd1.Parameters.AddWithValue("isEnabled", isEnabled);
            cmd1.Parameters.AddWithValue("IsCommtAppReq", IsCommAppReq);
            cmd1.Parameters.AddWithValue("isCmoApp", isCmoApp);
            cmd1.Parameters.AddWithValue("isCHApp", isCHApp);
            cmd1.Parameters.AddWithValue("healthSchemeId", healthSchemeId);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
        }
    }

    public DataTable FillPayPkgBufferdetails(string ENTITYCODE, string PolicyProduct, string healthSchemeId)
    {
        DataTable dt = null;
        try
        {
            string sql = "Select *, convert(varchar(10),UpdatedOn,103)+' '+RIGHT(convert(varchar, UpdatedOn,100),7) UpdatedOn1,(CASE isnull(isEnabled,0) WHEN 0 THEN 'Enable'WHEN 1 THEN 'Disable' END) EnabledVal, (CASE isnull(IsCommtAppReq,0) WHEN 0 THEN 'No'WHEN 1 THEN 'Yes' END) IsCmtAppReq,(CASE isnull(IsCmoApp,0) WHEN 0 THEN 'No' WHEN 1 THEN 'Yes' END) IsCmoAppReq,(CASE isnull(IsCHApp,0) WHEN 0 THEN 'No' WHEN 1 THEN 'Yes' END) IsCHAppReq  from PayerPackageBuffer where ENTITYCODE=? AND POLICYPRODUCT=? and HEALTHSCHEMEID=? order by UpdatedOn desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("vPolicyName", PolicyProduct);
            cmd.Parameters.AddWithValue("vhealthSchemeId", healthSchemeId);
            dt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw (Ex);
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

    public void UpdatePackageBufferEnableDisable(string entitycode, string isEnabled, string PolicyProduct, string ProcedureName, string PolicyId, string ProcedureCode, string userid, string BuffAmt, int IsCommtAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {
        string strQry1 = "";
        string strQry2 = "";
        string strQry3 = "";
        int hid = 0;
        OleDbCommand oledbCmd1 = null;
        OleDbCommand oledbCmd2 = null;
        OleDbCommand oledbCmd3 = null;
        OleDbDataReader dr = null;
        try
        {

            strQry1 = "Select (isNull(MAX( hid),0) + 1)hid From PayerPackageBufferTrail  Where PolicyProduct=? And ProcedureName=? And EntityCode=? and healthSchemeId=?";
            strQry2 = "Update PayerPackageBuffer Set isEnabled=? Where PolicyProduct=? And ProcedureName=? And EntityCode=? and healthSchemeId=?";
            strQry3 = "INSERT INTO PayerPackageBufferTrail(EntityCode,Hid,PolicyProduct,ProcedureCode,ProcedureName,BufferAmount,UpdatedBy,UpdatedOn,PolicyId,isEnabled,IsCommtAppReq,isCmoApp,isCHApp,healthSchemeId) VALUES(?,?,?,?,?,?,?,GETDATE(),?,?,?,?,?,?)";
            oledbCmd1 = new OleDbCommand(strQry1, conn);
            oledbCmd2 = new OleDbCommand(strQry2, conn);
            oledbCmd3 = new OleDbCommand(strQry3, conn);

            oledbCmd1.Parameters.AddWithValue("@PolicyProduct", PolicyProduct);
            oledbCmd1.Parameters.AddWithValue("@ProcedureName", ProcedureName);
            oledbCmd1.Parameters.AddWithValue("@EntityCode", entitycode);
            oledbCmd1.Parameters.AddWithValue("@healthSchemeId", healthSchemeId);

            oledbCmd2.Parameters.AddWithValue("@isEnabled", isEnabled);
            oledbCmd2.Parameters.AddWithValue("@PolicyProduct", PolicyProduct);
            oledbCmd2.Parameters.AddWithValue("@ProcedureName", ProcedureName);
            oledbCmd2.Parameters.AddWithValue("@EntityCode", entitycode);
            oledbCmd2.Parameters.AddWithValue("@healthSchemeId", healthSchemeId);

            conn.Open();
            dr = oledbCmd1.ExecuteReader();
            if (dr.Read())
            {
                hid = Convert.ToInt32(dr["hid"]);
            }
            oledbCmd3.Parameters.AddWithValue("@EntityCode", entitycode);
            oledbCmd3.Parameters.AddWithValue("@Hid", hid);
            oledbCmd3.Parameters.AddWithValue("@PolicyProduct", PolicyProduct);
            oledbCmd3.Parameters.AddWithValue("@ProcedureCode", ProcedureCode);
            oledbCmd3.Parameters.AddWithValue("@ProcedureName", ProcedureName);
            oledbCmd3.Parameters.AddWithValue("@BufferAmount", BuffAmt);
            oledbCmd3.Parameters.AddWithValue("@UpdatedBy", userid);
            oledbCmd3.Parameters.AddWithValue("@PolicyId", PolicyId);
            oledbCmd3.Parameters.AddWithValue("@isEnabled", isEnabled);
            oledbCmd3.Parameters.AddWithValue("@IsCommtAppReq", IsCommtAppReq);
            oledbCmd3.Parameters.AddWithValue("@isCmoApp", isCmoApp);
            oledbCmd3.Parameters.AddWithValue("@isCHApp", isCHApp);
            oledbCmd3.Parameters.AddWithValue("@healthSchemeId", healthSchemeId);

            oledbCmd2.ExecuteNonQuery();
            oledbCmd3.ExecuteNonQuery();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (oledbCmd1 != null) oledbCmd1.Dispose();
            if (oledbCmd2 != null) oledbCmd2.Dispose();
            if (oledbCmd3 != null) oledbCmd3.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public bool isPackageRequiredCommiteApproval(string entitycode, string package)
    {
        OleDbDataReader odr = null;
        Boolean isCommiteApp = false;
        try
        {
            string sql = "Select * from PayerPackageBuffer where ENTITYCODE=? AND PROCEDURENAME=?  order by UpdatedOn desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vProcedureName", package);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                if (odr["IsCommtAppReq"].Equals("1"))
                {
                    isCommiteApp = true;
                }
            }
            //conn.Close();
        }
        catch (Exception Ex)
        {
            throw (Ex);
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();

        }
        return isCommiteApp;
    }
#endregion

}
