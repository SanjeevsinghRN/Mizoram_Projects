using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for HealthInsuranceSchemeDAL
/// </summary>
public class HealthInsuranceSchemeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
   #endregion

    #region CONSTRUCTOR
    public HealthInsuranceSchemeDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillPayerHealthScheme()
    {
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery =  "SELECT convert(varchar(10), FROMDATE,103) FROMDATE,convert(varchar(10),TODATE,103) TODATE,convert(varchar(10), UPDATEON,103)+' '+RIGHT(convert(varchar, UPDATEON,100),7) UPDATEON, a.*,b.tpaname,FLOOR(a.SUM_ASSURED) SUM_ASSURED1 from PAYER_HEALTHSCHEME a,mastertpa b  where a.entitycode=b.tpacode order by tpaname,HEALTHSCHEME asc ";
            EntityAdpt = new OleDbDataAdapter(selectQuery, conn);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);          
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetPayerPolicyScheme(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT POLICYID,POLICYNAME,PAYER_ZONE FROM PAYER_POLICY WHERE STATUS=? AND entitycode=? ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("vSTATUS", "Active");
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);            
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            //return EntityDT;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public string SaveUpdate(string btnType, HealthInsuranceSchemeBO objHealthInsuranceSchemeBO, string OldSchemeID)
    {
        string isShemeExst = "";
        OleDbCommand cmd = null;
        string sql = "";
        string flag = "";
        try
        {           
            cmd = new OleDbCommand("Payer_ManageHealthScheme", conn);
            cmd.CommandType = CommandType.StoredProcedure;
             if (btnType == "Save")
            {
                cmd.Parameters.AddWithValue("@vflag", "INSERT");
            }
            else if (btnType == "Update")
            {
                cmd.Parameters.AddWithValue("@vflag", "Update");
            }
            cmd.Parameters.AddWithValue("@vENTITY_CODE", objHealthInsuranceSchemeBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vSCHEMEID", objHealthInsuranceSchemeBO.SCHEMEID);
            cmd.Parameters.AddWithValue("@vHEALTHSCHEME", objHealthInsuranceSchemeBO.HEALTHSCHEME);
            cmd.Parameters.AddWithValue("@vFROMDATE", objHealthInsuranceSchemeBO.FROMDATE);
            cmd.Parameters.AddWithValue("@vTODATE", objHealthInsuranceSchemeBO.TODATE);
            cmd.Parameters.AddWithValue("@vSUM_ASSURED", objHealthInsuranceSchemeBO.SUM_ASSURED);
            cmd.Parameters.AddWithValue("@vSTATE", objHealthInsuranceSchemeBO.STATE);
            cmd.Parameters.AddWithValue("@vREMARKS", objHealthInsuranceSchemeBO.REMARKS);
            cmd.Parameters.AddWithValue("@vUPDATEBY", objHealthInsuranceSchemeBO.UPDATEBY);
            cmd.Parameters.AddWithValue("@vGroupPlociyNo", objHealthInsuranceSchemeBO.GROUPPOLICYNO);
            cmd.Parameters.AddWithValue("@vBufferCoverage", objHealthInsuranceSchemeBO.BUFFERCOVERAGE);
            cmd.Parameters.AddWithValue("@vUID", objHealthInsuranceSchemeBO.UID);
            cmd.Parameters.AddWithValue("@vOldSchemeID", OldSchemeID);

            OleDbParameter IsExist = new OleDbParameter("@vIsExist", OleDbType.VarChar);
            IsExist.Direction = ParameterDirection.Output;
            IsExist.Size = 30;
            cmd.Parameters.Add(IsExist);
           
            conn.Open();           
            cmd.ExecuteNonQuery();
            isShemeExst = IsExist.Value.ToString();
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
        return isShemeExst;
    }

    public double GetHealthschemeSumAssured(string entitycode)
    {
        double sumassured = 0;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string selectQuery = "SELECT SUM_ASSURED FROM PAYER_HEALTHSCHEME WHERE entitycode=?";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            
            if (odr.Read())
            {
                if (Double.TryParse(Convert.ToString(odr["SUM_ASSURED"]), out sumassured))
                {
                    sumassured = Convert.ToDouble(Convert.ToString(odr["SUM_ASSURED"]));
                }
            }
            odr.Close();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
        }
        return sumassured;
    }


    public DataTable GetHealthSchemeScheme(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_HEALTHSCHEME WHERE  entitycode=? ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            //return EntityDT;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    #endregion
}
