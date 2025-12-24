using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class OtherDuductionDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

	public OtherDuductionDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS
    public DataTable getDeductionType(string entitycode, string ownershipType)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT DEDUCTIONTYPE,DEDUCTIONPERC FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE=?"
                        + " AND Upper(PROVIDEOWNERSHIP) =?  group by DEDUCTIONTYPE,DEDUCTIONPERC";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@Ownership", ownershipType);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveOtherDeduction(OtherDuductionBO ObjOtherDuductionBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = string.Empty;

            sql = "INSERT INTO ProviderDeductionTypeAff(entitycode,ProvideOwnership,ProviderCode"
            + " , DeductionType,deductionPerc,Updatedby,UpdatedOn,RefnoPrefix) VALUES(?,?,?,?,?,?,sysdatetime(),?)";

            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vEntitycode", ObjOtherDuductionBO.PayerCode);
            cmd.Parameters.AddWithValue("vProvideOwnership", ObjOtherDuductionBO.ProviderOwnership);
            cmd.Parameters.AddWithValue("vProviderCode", ObjOtherDuductionBO.ProviderCode);
            cmd.Parameters.AddWithValue("vDeductionType", ObjOtherDuductionBO.DeductionType);
            cmd.Parameters.AddWithValue("vDeductionPerc", ObjOtherDuductionBO.DeductionPerc);
            cmd.Parameters.AddWithValue("vupdatedby", ObjOtherDuductionBO.UpdatedBy);
            cmd.Parameters.AddWithValue("vRefnoPrefix", ObjOtherDuductionBO.RefNoPrefix);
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

    public void DeleteOtherDeduction(string entitycode, string ownershipType,string deductionType)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = string.Empty;

            sql = "DELETE FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE =? AND "
            + " UPPER(PROVIDEOWNERSHIP) =? AND DEDUCTIONTYPE =?";

            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
            cmd.Parameters.AddWithValue("vProvideOwnership", ownershipType);
            cmd.Parameters.AddWithValue("vDeductionType", deductionType);
           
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

    public DataTable getHospCode(string entitycode, string ownership,string deductionType)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT PROVIDERCODE, deductionPerc,RefnoPrefix  FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE=? AND"
            +" UPPER(PROVIDEOWNERSHIP) =? AND DEDUCTIONTYPE =?";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@Ownership", ownership);
            cmd.Parameters.AddWithValue("@deductionType", deductionType);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool IsExistDeductionType(string entitycode, string deductionType)
    {
        OleDbDataAdapter adpt = null;
        bool existDeductionType = false;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT COUNT(*) FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE= ? AND DEDUCTIONTYPE =?";
                //AND PROVIDEOWNERSHIP =?";
            int count = 0;
            conn.Open();
            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vdeductionType", deductionType);
            count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count > 0)
                existDeductionType = true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
        return existDeductionType;
    }

    public DataTable getDeductionType(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT distinct DEDUCTIONTYPE+'('+ProvideOwnership+')',DEDUCTIONTYPE FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE=?";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool IsExistPrefix(string entitycode, string refNoPrefix)
    {

        OleDbDataAdapter adpt = null;
        bool Prefix = false;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT COUNT(*) FROM PROVIDERDEDUCTIONTYPEAFF WHERE ENTITYCODE=? AND RefnoPrefix=?";
           
            int count = 0;
            conn.Open();
            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@refNoPrefix", refNoPrefix);
            count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count > 0)
                Prefix = true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }

            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
        return Prefix;
    }

    #endregion


}
