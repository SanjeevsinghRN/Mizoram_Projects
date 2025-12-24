using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

public class DashboardDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection connExpMis = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnEXPMIS2"].ConnectionString);

    HelperDateUI objHelperDateUI = null;
    #endregion

    #region PUBLIC METHODS

    /********CONSTRUCTOR********/
    public DashboardDAL()
    {


    }
    /**********End*************/

    /********Preauth************/
    public DataTable getPreauth()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT PREAUTHSTATUS,NO,AMOUNT,updatedon FROM DASHBOARD_CONSOLIDATED"
            + " where TYPE='P' ORDER BY PREAUTHSTATUS ";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getPreauthAgeWise(string ageFlag)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT AGE_LIMIT,PREAUTHSTATUS,NO,AMOUNT FROM DASHBOARD_AGEWISE"
            + " WHERE AGE_LIMIT=? and TYPE='P' ORDER BY AGE_LIMIT,PREAUTHSTATUS";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
            cmd.Parameters.AddWithValue("@Age", ageFlag);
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
        }
        return dt;
    }

    public DataTable getPreauthGenderWise()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT GENDER_TYPE,PREAUTHSTATUS,NO,AMOUNT FROM DASHBOARD_GENDERWISE"
            + " where TYPE='P' ORDER BY GENDER_TYPE,PREAUTHSTATUS";


            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getPreauthDistrictWise(string district)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT PREAUTHSTATUS,NO,AMOUNT FROM  DASHBOARD_DISTRICTWISE  WHERE UPPER(DISTRICT)=?"
                        + " and TYPE='P' ORDER BY DASHBOARD_DISTRICTWISE.PREAUTHSTATUS";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 60;
            cmd.Parameters.AddWithValue("@district", district);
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
        }
        return dt;
    }
    /**********End*************/

    /*********Claims************/
    public DataTable getClaims()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT * FROM DASHBOARD_CONSOLIDATED where TYPE='C' ORDER BY PREAUTHSTATUS ";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getClaimsAgeWise(string ageFlag)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT AGE_LIMIT,PREAUTHSTATUS,NO,AMOUNT,updatedon FROM DASHBOARD_AGEWISE WHERE AGE_LIMIT=?"
            + " and TYPE='C' ORDER BY AGE_LIMIT,PREAUTHSTATUS";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
            cmd.Parameters.AddWithValue("@Age", ageFlag);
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
        }
        return dt;
    }

    public DataTable getClaimsGenderWise()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT GENDER_TYPE,PREAUTHSTATUS,NO,AMOUNT,updatedon FROM DASHBOARD_GENDERWISE  where TYPE='C' ORDER BY GENDER_TYPE,PREAUTHSTATUS";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getClaimsDistrictWise(string district)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT PREAUTHSTATUS,NO,AMOUNT,updatedon FROM  DASHBOARD_DISTRICTWISE  WHERE UPPER(DISTRICT)=?"
                        + " and TYPE='C' ORDER BY DASHBOARD_DISTRICTWISE.PREAUTHSTATUS";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 60;
            cmd.Parameters.AddWithValue("@district", district);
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
        }
        return dt;
    }
    /**********End*************/

    /*********e-Payment************/

    public DataTable getCancelled()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT ZONES,NO,AMOUNT FROM  DASHBOARD_EPAYMENT where STATUS='CANCELLED' ORDER BY ZONES";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getPaid()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT ZONES,NO,AMOUNT,updatedon FROM  DASHBOARD_EPAYMENT where STATUS='PAID' ORDER BY ZONES";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }

    public DataTable getUnPaid()
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT ZONES,NO,AMOUNT FROM  DASHBOARD_EPAYMENT where STATUS='UNPAID' ORDER BY ZONES";

            cmd = new OleDbCommand(str, conn);
            cmd.CommandTimeout = 600;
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
        }
        return dt;
    }
    /**********End*************/
    #endregion

    public DataTable getEmpMis_PrauthStatus()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_STATUS_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getEmpMis_ClaimsStatus()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_STATUS_CLAIMS", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getEmpMis_Zone_Preauth(string zone)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_ZONE_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZONE", zone);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getEmpMis_Zone_Claims(string zone)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_ZONE_CLAIMS", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZONE", zone);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getEmpMis_Gender_Preauth(string gender)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_GENDER_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GENDER", gender);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getEmpMis_Gender_Claims(string gender)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_GENDER_CLAIMS", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@GENDER", gender);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getEmpMis_Proc_Preauth()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_PROC_LIST_PREAUTH", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataTable getEmpMis_Proc_Claims()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_PROC_LIST_CLAIMS", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }


    public DataTable getEmpMis_Procedure()
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_TNDASHBOARD_PROC", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return dt;
    }

    public DataSet FillHospitalProfile(string entitycode, string userid, string userRole, string hospName)
    {
        SqlDataAdapter adpt = null;
        DataSet ds = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HOSPITAL_PROFILE", connExpMis);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospName);

            connExpMis.Open();
            cmd.CommandTimeout = 600;
            adpt = new SqlDataAdapter(cmd);
            ds = new DataSet();
            adpt.Fill(ds);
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
            if (connExpMis.State != ConnectionState.Closed)
            {
                connExpMis.Close();
            }
        }
        return ds;
    }
}
