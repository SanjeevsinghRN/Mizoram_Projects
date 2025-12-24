using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Web;

/// <summary>
/// Summary description for PmJayDAL
/// </summary>
public class PmJayDAL
{

    #region PRIVATE FIELDS
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    SqlConnection pmjayConn = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConnPmJay"].ConnectionString);
    double dblVal = 0;
    #endregion

    public PmJayDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string InsertPmjayService(string serviceName, string entitycode, string refno, string status, string module, string json,  string enable, string userid, string resetRefNo, string historyID, string trnEventDate, string tranAmount)
    {
        string result = string.Empty;
        string sql = "";
        try
        {
            if (pmjayConn.State != ConnectionState.Open)
            {
                pmjayConn.Open();
            }

            using (SqlTransaction tran = pmjayConn.BeginTransaction())
            {
                //using (SqlCommand Cmd = new SqlCommand())
                //{
                //    sql = @"insert into PMJAYSERVICE (ENTITYCODE,REFNO,STATUS,MODULE,SERVICENAME,JSON,ENABLE,CREATEDBY) VALUES (@ENTITYCODE,@REFNO,@STATUS,@MODULE,@SERVICENAME,@JSON,@ENABLE,@CREATEDBY)";
                //    Cmd.Transaction = tran;
                //    Cmd.Connection = pmjayConn;
                //    Cmd.CommandText = sql;
                //    Cmd.CommandType = CommandType.Text;
                //    Cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
                //    Cmd.Parameters.AddWithValue("@REFNO", refno);
                //    Cmd.Parameters.AddWithValue("@STATUS", status);
                //    Cmd.Parameters.AddWithValue("@MODULE", module);
                //    Cmd.Parameters.AddWithValue("@SERVICENAME", serviceName);
                //    Cmd.Parameters.AddWithValue("@JSON", json);
                //    Cmd.Parameters.AddWithValue("@ENABLE", enable);
                //    Cmd.Parameters.AddWithValue("@CREATEDBY", userid);
                //    Cmd.ExecuteNonQuery();                   
                //}

                //using (SqlCommand Cmd = new SqlCommand())
                //{
                //    string query2 = "Select @@Identity";
                //    Cmd.Transaction = tran;
                //    Cmd.Connection = pmjayConn;
                //    Cmd.CommandText = query2;
                //    object res = Cmd.ExecuteScalar();
                //    result = (string) res.ToString();
                //}

                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = pmjayConn;
                    Cmd.CommandText = "USP_PMJAYSERVICE_SAVE";
                    Cmd.CommandType = CommandType.StoredProcedure;                  
                    Cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
                    Cmd.Parameters.AddWithValue("@REFNO", refno);
                    Cmd.Parameters.AddWithValue("@STATUS", status);
                    Cmd.Parameters.AddWithValue("@MODULE", module);
                    Cmd.Parameters.AddWithValue("@SERVICENAME", serviceName);
                    Cmd.Parameters.AddWithValue("@JSON", json);
                    Cmd.Parameters.AddWithValue("@CREATEDBY", userid);

                    if (!String.IsNullOrEmpty(resetRefNo))
                    {
                        Cmd.Parameters.AddWithValue("@RESET_REFNO", resetRefNo);
                    }
                    else
                    {
                        Cmd.Parameters.AddWithValue("@RESET_REFNO", DBNull.Value);
                    }

                    if (!String.IsNullOrEmpty(historyID))
                    {
                        Cmd.Parameters.AddWithValue("@HISTORYID", historyID);
                    }
                    else
                    {
                        Cmd.Parameters.AddWithValue("@HISTORYID", DBNull.Value);
                    }                                       

                    if (!String.IsNullOrEmpty(trnEventDate))
                    {
                        Cmd.Parameters.AddWithValue("@TRANDATE", trnEventDate);
                    }
                    else
                    {
                        Cmd.Parameters.AddWithValue("@TRANDATE", DBNull.Value);
                    }

                    if (!String.IsNullOrEmpty(tranAmount))
                    {
                        Cmd.Parameters.AddWithValue("@TRANAMOUNT", tranAmount);
                    }
                    else
                    {
                        Cmd.Parameters.AddWithValue("@TRANAMOUNT", DBNull.Value);
                    }

                    Cmd.Parameters.Add("@SEQUENCENO_OUTPUT", SqlDbType.VarChar,50).Direction = ParameterDirection.Output;
                    Cmd.ExecuteNonQuery();

                    result = Cmd.Parameters["@SEQUENCENO_OUTPUT"].Value.ToString();

                }
                tran.Commit();
                pmjayConn.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (pmjayConn.State != ConnectionState.Closed)
            {
                pmjayConn.Close();
            }
        }
        return result;
    }

    public void UpdatePmjayService(string sequenceNo, string response, string responseCode)
    {
        string sql = "";
        try
        {
            if (!String.IsNullOrEmpty(sequenceNo))
            {
                if (pmjayConn.State != ConnectionState.Open)
                {
                    pmjayConn.Open();
                }

                using (SqlTransaction tran = pmjayConn.BeginTransaction())
                {
                    using (SqlCommand Cmd = new SqlCommand())
                    {
                        sql = @"update PMJAYSERVICE SET RESPONSE=@RESPONSE,RESPONSECODE=@RESPONSECODE,UPDATEDON=getdate() where SEQUENCENO=@SEQUENCENO";
                        Cmd.Transaction = tran;
                        Cmd.Connection = pmjayConn;
                        Cmd.CommandText = sql;
                        Cmd.CommandType = CommandType.Text;
                        Cmd.Parameters.AddWithValue("@RESPONSE", response);
                        Cmd.Parameters.AddWithValue("@RESPONSECODE", responseCode);
                        Cmd.Parameters.AddWithValue("@SEQUENCENO", sequenceNo);
                        Cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    pmjayConn.Close();
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (pmjayConn.State != ConnectionState.Closed)
            {
                pmjayConn.Close();
            }
        }
    }

    public DataTable getPmjayMappedPackages(string entitycode)
    {
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dt = new DataTable();
            string strQry = "select * from PACKAGEDESCRIPTION_MAPPING_PMJAY where PAYERCODE=@entitycode";
            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPaidCases(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = module.Equals("EPAYMENT") ? "USP_PMJAY_PAIDCASES" : "USP_PMJAY_PAIDCASES_DC";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPaidDcCases(string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;

        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = "USP_PMJAY_PAIDCASES_DC";
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPreauthCasesNotinPmjay(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = module.Equals("PREAUTH") ? "USP_PMJAY_PREAUTH" : "USP_PMJAY_PREAUTH_DC";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getClaimCasesNotinPmjay(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = module.Equals("CLAIMS") ? "USP_PMJAY_CLAIMS" : "USP_PMJAY_CLAIMS_DC";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPreauthTotalAppAmount(string module, string refno, string historyid)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = module.Equals("PREAUTH") ? "USP_PMJAY_PREAUTH_TOTALAPPAMOUNT" : "USP_PMJAY_PREAUTH_TOTALAPPAMOUNT_DC";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@REFNO", refno);
                    Cmd.Parameters.AddWithValue("@HISTORYID", historyid);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPaidCasesNew(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = module.Equals("EPAYMENT") ? "USP_PMJAY_PAIDCASES_ADDLN" : "USP_PMJAY_PAIDCASES_DC_ADDLN";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getAttachments(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = String.Empty;
        if (module.Equals("HOSPITAL"))
        {
            sql = "USP_PMJAY_ATTACHMENTS_HOSPITAL";
        }
        else if (module.Equals("CLAIMS_DC"))
        {
            sql = "USP_PMJAY_ATTACHMENTS_DC";
        }
        else
        {
            sql = "USP_PMJAY_ATTACHMENTS";
        }

        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getHospitalAdditionalData(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = "USP_PMJAY_HOSPITAL_ADDLN";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    //public DataTable getAttachmentsHospEmpanel(string module, string preauthFirstSubmitDate)
    //{
    //    DataTable dt = new DataTable();
    //    SqlDataAdapter adpt = null;
    //    string sql = "USP_PMJAY_ATTACHMENTS_HOSPITAL";
    //    try
    //    {
    //        if (conn1.State != ConnectionState.Open)
    //        {
    //            conn1.Open();
    //        }

    //        using (SqlTransaction tran = conn1.BeginTransaction())
    //        {
    //            using (SqlCommand Cmd = new SqlCommand())
    //            {
    //                Cmd.Transaction = tran;
    //                Cmd.Connection = conn1;
    //                Cmd.CommandTimeout = 1000;
    //                Cmd.CommandText = sql;
    //                Cmd.CommandType = CommandType.StoredProcedure;
    //                Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
    //                Cmd.ExecuteNonQuery();

    //                adpt = new SqlDataAdapter(Cmd);
    //                adpt.Fill(dt);

    //            }

    //            tran.Commit();
    //            conn1.Close();
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (conn1.State != ConnectionState.Closed)
    //        {
    //            conn1.Close();
    //        }
    //    }
    //    return dt;
    //}

    public DataTable getHospgrupcode(string hospgrpcode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlCommand Cmd = new SqlCommand())
            {
                Dt = new DataTable();
                sql = "select MapperCode from MasterHospCodeMapper with(nolock) where hospcode='" + hospgrpcode + "'";
                cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@vhospgrpcode", hospgrpcode);
                Da = new SqlDataAdapter(cmd);
                Da.Fill(Dt);
            }
            conn1.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return Dt;
    }




    public DataTable getHospitalEmpanelInfraData(string module, string preauthFirstSubmitDate)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = "USP_PMJAY_HOSPITAL_INFRA";
        try
        {
            if (conn1.State != ConnectionState.Open)
            {
                conn1.Open();
            }

            using (SqlTransaction tran = conn1.BeginTransaction())
            {
                using (SqlCommand Cmd = new SqlCommand())
                {
                    Cmd.Transaction = tran;
                    Cmd.Connection = conn1;
                    Cmd.CommandTimeout = 1000;
                    Cmd.CommandText = sql;
                    Cmd.CommandType = CommandType.StoredProcedure;
                    Cmd.Parameters.AddWithValue("@PREAUTH_FIRSTSUBMIT_DATE", preauthFirstSubmitDate);
                    Cmd.ExecuteNonQuery();

                    adpt = new SqlDataAdapter(Cmd);
                    adpt.Fill(dt);

                }

                tran.Commit();
                conn1.Close();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getPmjayResponse(string entitycode)
    {
        DataTable dt = new DataTable();
        SqlDataAdapter adpt = null;
        string sql = "USP_PMJAYSERVICE_RESPONSE";
        try
        {
            if (pmjayConn.State != ConnectionState.Open)
            {
                pmjayConn.Open();
            }

            using (SqlCommand Cmd = new SqlCommand())
            {
                Cmd.Connection = pmjayConn;
                Cmd.CommandTimeout = 1000;
                Cmd.CommandText = sql;
                Cmd.CommandType = CommandType.StoredProcedure;
                Cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
                Cmd.ExecuteNonQuery();

                adpt = new SqlDataAdapter(Cmd);
                adpt.Fill(dt);
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (pmjayConn.State != ConnectionState.Closed)
            {
                pmjayConn.Close();
            }
        }
        return dt;
    }

    public bool RePushPmjayResponse(string entitycode, string response)
    {
        bool flag = false;
        try
        {
            if (!String.IsNullOrEmpty(response))
            {
                if (pmjayConn.State != ConnectionState.Open)
                {
                    pmjayConn.Open();
                }

                using (SqlTransaction tran = pmjayConn.BeginTransaction())
                {
                    using (SqlCommand Cmd = new SqlCommand())
                    {
                        string sql = @"USP_PMJAYSERVICE_RESPONSE_REPUSH";
                        Cmd.Transaction = tran;
                        Cmd.Connection = pmjayConn;
                        Cmd.CommandText = sql;
                        Cmd.CommandType = CommandType.StoredProcedure;
                        Cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
                        Cmd.Parameters.AddWithValue("@RESPONSE", response);
                        Cmd.ExecuteNonQuery();
                        flag = true;
                    }

                    tran.Commit();
                    pmjayConn.Close();
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;            
        }
        finally
        {
            if (pmjayConn.State != ConnectionState.Closed)
            {
                pmjayConn.Close();
            }
        }
        return flag;
    }

}