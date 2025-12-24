using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for EntityGradeMasterDAL
/// </summary>
public class EntityGradeMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public EntityGradeMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PUBLIC METHODS
    public void SaveGradeMaster(string btnType, string entitycode, double ENTITYGRADEMASTERID, string ENTITYTYPE, string GRADE, string Userid)
    {
        OleDbCommand cmd = null;     
        try
        {           
            cmd = new OleDbCommand("ENTITYPACKAGEGRADEMASTER", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@type", btnType);
            cmd.Parameters.AddWithValue("@ENTITYGRADEMASTERID", ENTITYGRADEMASTERID);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ENTITYTYPE", ENTITYTYPE);
            cmd.Parameters.AddWithValue("@GRADE", GRADE);
            cmd.Parameters.AddWithValue("@UPDATED_BY", Userid);           
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public DataTable FillGrademasterGrid(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select m.* , (CONVERT(VARCHAR(10),m.UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,m.UPDATE_TIME ,100),7))UPDATE_TIME  from ENTITYGRADEMASTER m where  m.ENTITYCODE = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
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

    public bool GrademasterExists(string entitytype,string grade,string entitycode)
    {
        OleDbDataReader odr = null; 
        bool flag = false;
        OleDbCommand cmd = null;      
        try
        {
           
            string strQry = "SELECT * FROM ENTITYGRADEMASTER WHERE ENTITYTYPE=? AND GRADE=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYTYPE", entitytype);
            cmd.Parameters.AddWithValue("@GRADE", grade);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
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
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) { cmd.Dispose(); }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
          
        }
        return flag;
    }

    public string[] GetEntityGrade(double ENTITYGRADEMASTERID)
    {
        DataTable dt = null;
        string[] str = new string[2];
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select ENTITYTYPE ,GRADE  from  ENTITYGRADEMASTER   where  ENTITYGRADEMASTERID =?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYGRADEMASTERID", ENTITYGRADEMASTERID);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            str[0] = dt.Rows[0]["ENTITYTYPE"].ToString();
            str[1] = dt.Rows[0]["GRADE"].ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return str;
    }

    public DataTable FillGrademaster(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string type = "HOSPITAL";
            string strQry = "select m.*  from ENTITYGRADEMASTER m where  m.ENTITYCODE = ? AND ENTITYTYPE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ENTITYTYPE", type);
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

    public DataTable FillDiagnosticCenterGrademaster(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            //string type = "DIAGNOSTIC CENTER";
            string type = "HOSPITAL";                  // added on 05.02.2013 santhosh
            string strQry = "select m.*  from ENTITYGRADEMASTER m where  m.ENTITYCODE = ? AND ENTITYTYPE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@ENTITYTYPE", type);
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

    #region Packagemaster

    public DataTable FillPayerPackageGrade(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dt = new DataTable();
            string strQry = "select distinct PROCEDURE_GRADE from PAYER_PACKAGE_GRADE_VALUES where PAYERCODE=? order by PROCEDURE_GRADE asc";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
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

    #endregion
}
