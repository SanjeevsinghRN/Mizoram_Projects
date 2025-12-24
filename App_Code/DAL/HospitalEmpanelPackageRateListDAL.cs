using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;


/// <summary>
/// Summary description for HospitalEmpanelPackageRateListDAL
/// </summary>
public class HospitalEmpanelPackageRateListDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HospitalEmpanelPackageRateListDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string GetUploadFileSequenceName()
    {
        string strSequenceName = string.Empty;

        OleDbCommand cmd = null;
        try
        {
            string strQry = "USP_SELECT_SEQUENCE";
            cmd = new OleDbCommand(strQry, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SEQUENCE", OleDbType.VarChar, 50).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();

            strSequenceName = cmd.Parameters["@SEQUENCE"].Value.ToString();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strSequenceName;
    }

    public DataTable GetEmpanelPackageRateListData(string entitycode)
    { 
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT PACKAGE_RATE_LIST_ID,ENTITY_CODE,PROVIDER_GRADE,PACKAGE_RATELIST_FILE,CONVERT(varchar(10),VALID_FROM,103)VALID_FROM,CONVERT(varchar(10),VALID_TO,103)VALID_TO,CREATED_BY,CONVERT(varchar(10),CREATED_ON,103) +' '+ RIGHT(CONVERT(varchar,cast(CREATED_ON as datetime),100),7) CREATED_ON FROM HOSP_EMPANEL_PACKAGE_RATE_LIST WHERE ENTITY_CODE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return dtTable;
    }

    public Boolean InsertEmpanelPackageRateList(HospitalEmpanelPackageRateListBO objHospitalEmpanelPackageRateListBO)
    { 
        string strSql = string.Empty;
        OleDbCommand cmd = null;
        Boolean IsExecute;
        try
        {
           // strSql = "INSERT INTO HOSP_EMPANEL_PACKAGE_RATE_LIST(ENTITY_CODE,PROVIDER_GRADE,PACKAGE_RATELIST_FILE,VALID_FROM,VALID_TO,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,?,?)";

            cmd = new OleDbCommand("USP_INSERT_EMPANEL_PACKAGE_RATE_LIST", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ENTITY_CODE", objHospitalEmpanelPackageRateListBO.ENTITY_CODE);
            cmd.Parameters.AddWithValue("@PROVIDER_GRADE", objHospitalEmpanelPackageRateListBO.PROVIDER_GRADE);
            cmd.Parameters.AddWithValue("@PACKAGE_RATELIST_FILE", objHospitalEmpanelPackageRateListBO.PACKAGE_RATELIST_FILE);
            cmd.Parameters.AddWithValue("@VALID_FROM", objHospitalEmpanelPackageRateListBO.VALID_FROM);
            cmd.Parameters.AddWithValue("@VALID_TO", objHospitalEmpanelPackageRateListBO.VALID_TO);
            cmd.Parameters.AddWithValue("@CREATED_BY", objHospitalEmpanelPackageRateListBO.CREATED_BY);
            cmd.Parameters.AddWithValue("@CREATED_ON", objHospitalEmpanelPackageRateListBO.CREATED_ON);
            cmd.Parameters.Add("@OUTPUT_RESULT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@VALID_FROM_DT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@VALID_TO_DT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();

            IsExecute =Convert.ToBoolean( cmd.Parameters["@OUTPUT_RESULT"].Value.ToString());
            objHospitalEmpanelPackageRateListBO.VALID_FROM=cmd.Parameters["@VALID_FROM_DT"].Value.ToString();
            objHospitalEmpanelPackageRateListBO.VALID_TO = cmd.Parameters["@VALID_TO_DT"].Value.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex; 
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return IsExecute;
    }

    public Boolean UpdateEmpanelPackageRateList(HospitalEmpanelPackageRateListBO objHospitalEmpanelPackageRateListBO)
    { 
        string strSql = string.Empty;
        OleDbCommand cmd = null;
        Boolean IsExecute;
        try
        {
           // strSql = "UPDATE HOSP_EMPANEL_PACKAGE_RATE_LIST SET PROVIDER_GRADE=?,PACKAGE_RATELIST_FILE=?,VALID_FROM=?,VALID_TO=?,CREATED_BY=?,CREATED_ON=? WHERE PACKAGE_RATE_LIST_ID=?";

            cmd = new OleDbCommand("USP_UPDATE_EMPANEL_PACKAGE_RATE_LIST", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ENTITY_CODE", objHospitalEmpanelPackageRateListBO.ENTITY_CODE);
            cmd.Parameters.AddWithValue("@PROVIDER_GRADE", objHospitalEmpanelPackageRateListBO.PROVIDER_GRADE);
            cmd.Parameters.AddWithValue("@PACKAGE_RATELIST_FILE", objHospitalEmpanelPackageRateListBO.PACKAGE_RATELIST_FILE);
            cmd.Parameters.AddWithValue("@VALID_FROM", objHospitalEmpanelPackageRateListBO.VALID_FROM);
            cmd.Parameters.AddWithValue("@VALID_TO", objHospitalEmpanelPackageRateListBO.VALID_TO);
            cmd.Parameters.AddWithValue("@CREATED_BY", objHospitalEmpanelPackageRateListBO.CREATED_BY);
            cmd.Parameters.AddWithValue("@CREATED_ON", objHospitalEmpanelPackageRateListBO.CREATED_ON);
            cmd.Parameters.AddWithValue("@PACKAGE_RATE_LIST_ID", objHospitalEmpanelPackageRateListBO.PACKAGE_RATE_LIST_ID);

            cmd.Parameters.Add("@OUTPUT_RESULT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@VALID_FROM_DT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@VALID_TO_DT", OleDbType.VarChar, 10).Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();

            IsExecute = Convert.ToBoolean(cmd.Parameters["@OUTPUT_RESULT"].Value.ToString());
            objHospitalEmpanelPackageRateListBO.VALID_FROM = cmd.Parameters["@VALID_FROM_DT"].Value.ToString();
            objHospitalEmpanelPackageRateListBO.VALID_TO = cmd.Parameters["@VALID_TO_DT"].Value.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex; 
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return IsExecute;
    }

    public string GetPackageListFileName(string entitycode)
    { 
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string filename = string.Empty;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT PACKAGE_RATELIST_FILE FROM HOSP_EMPANEL_PACKAGE_RATE_LIST WHERE CONVERT(datetime,GETDATE(),102) between CONVERT(datetime,VALID_FROM,102) AND CONVERT(datetime,VALID_TO,102) AND ENTITY_CODE=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
            if (dtTable.Rows.Count > 0)
            {
                filename =Convert.ToString(dtTable.Rows[0]["PACKAGE_RATELIST_FILE"]);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return filename;
    }
    #endregion


}
