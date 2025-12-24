using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Web;


public class PackageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn2 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperUI objHelperUI = new HelperUI();

    #endregion

    #region PackageRate Update Management

    public PackageDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillPackageProcs(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable Packagedt = null;
        try
        {
            Packagedt = new DataTable();
            string sql = "SELECT procedurecode,procedure_description FROM PACKAGEDESCRIPTION WHERE PAYERCODE=@entitycode_var ORDER BY procedurecode ASC";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@entitycode_var", entitycode);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(Packagedt);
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return Packagedt;
    }

    public void SaveUpdatePackageRate(PPNClaimResetTrailBO PPNClaimResetBO, string procedurecode, string NewRate, string TPACODE, string ExistRate)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string strsql = "";
        string strsql1 = "";
        int proccode = 0;
        try
        {
            //proccode = Convert.ToInt16(procedurecode);
            proccode = Convert.ToInt16(procedurecode.TrimStart('H'));
            if (proccode <= 1700)
            {
                strsql = "UPDATE PACKAGERATE_DATA1 SET " + procedurecode + "=? WHERE PAYER=? AND " + procedurecode + "=?";
            }
            else if (proccode <= 2697)
            {
                strsql = "UPDATE PACKAGERATE_DATA2 SET " + procedurecode + "=? WHERE PAYER=? AND " + procedurecode + "=?";
            }

            if (strsql.Length > 0)
            {
                strsql1 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,GETDATE(),?)";
                cmd = new OleDbCommand(strsql, conn);
                cmd.Parameters.AddWithValue("@vprocedurecode", NewRate);
                cmd.Parameters.AddWithValue("@vPAYER", TPACODE);
                cmd.Parameters.AddWithValue("@vprocedurecode1", ExistRate);
                cmd1 = new OleDbCommand(strsql1, conn);
                cmd1.Parameters.AddWithValue("@vREFNO", PPNClaimResetBO.RefNo);
                cmd1.Parameters.AddWithValue("@vENTITYCODE", PPNClaimResetBO.EntityCode);
                cmd1.Parameters.AddWithValue("@vPPNClaimResetBO", PPNClaimResetBO.EntityName);
                cmd1.Parameters.AddWithValue("@vPPNClaimResetBO", PPNClaimResetBO.UserId);
                cmd1.Parameters.AddWithValue("@vPPNClaimResetBO", PPNClaimResetBO.UserName);
                cmd1.Parameters.AddWithValue("@vPPNClaimResetBO", PPNClaimResetBO.UserRole);
                cmd1.Parameters.AddWithValue("@vPPNClaimResetBO", PPNClaimResetBO.ResetType);
                conn.Open();
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
            }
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
        }
    }

    public double GetPackageProviderCount(string procedurecode, string TPACODE, string ExistRate)
    {
        double result = 0;
        OleDbCommand cmd = null;
        string strsql = "";
        string strsql1 = "";
        OleDbDataReader odr = null;
        OleDbDataAdapter oda = null;
        DataTable odt = null;
        string Count = "";
        int cnt = 0;
        int proccode = 0;
        try
        {
            proccode = Convert.ToInt32(procedurecode.TrimStart('H'));
            odt = new DataTable();
            oda = new OleDbDataAdapter();
            string sql = "";
            if (procedurecode.Length > 1)
            {
                proccode = Convert.ToInt32(procedurecode.TrimStart('H'));
            }
            if (proccode <= 1700)
            {
                sql = "Select count(PROVIDER) from PACKAGERATE_DATA1 WHERE PAYER=? AND " + procedurecode + "=?";
            }
            else if (proccode <= 2697)
            {
                sql = "Select count(PROVIDER) from PACKAGERATE_DATA2 WHERE PAYER=? AND " + procedurecode + "=?";
            }
            if (sql.Length > 0)
            {
                conn.Open();
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vPayer", TPACODE);
                cmd.Parameters.AddWithValue("vExistRate", ExistRate);
                oda = new OleDbDataAdapter(cmd);
                oda.Fill(odt);
                Count = odt.Rows[0][0].ToString();
                cnt = Convert.ToInt32(Count);
            }
            if (cnt > 0)
            {
                result = cnt;
            }
            else
            {
                result = 0.0;
            }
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
            if (oda != null)
            {
                oda.Dispose();
            }
            if (odt != null)
            {
                odt.Dispose();
            }

        }
        return result;
    }

    public DataTable GetUploadedExcelSheetInfo(string payercode)
    {
        SqlCommand TemplateCmd = null;
        SqlDataAdapter oAdpt = null;
        DataTable oDt = null;
        try
        {
            oDt = new DataTable();
            string sql = "SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = @PayerCode_var ORDER BY PACKAGEDESCRIPTION.PROCEDURECODE ASC";
            TemplateCmd = new SqlCommand(sql, conn2);
            TemplateCmd.Parameters.AddWithValue("@PayerCode_var", payercode);
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oAdpt.Fill(oDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return oDt;
    }

    public DataTable GetPackageDescription()
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable PackageDescriptiondt = null;
        try
        {
            PackageDescriptiondt = new DataTable();
            string sql = "select * from PACKAGEDESCRIPTION";
            cmd = new SqlCommand(sql, conn2);
            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(PackageDescriptiondt);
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return PackageDescriptiondt;
    }

    public void InsertExcelTemplate(string excelFileLocation, string PayerCode)
    {
        OleDbDataAdapter dataAdapter = null;
        DataTable ExcelTemplateDt = null;
        DataTable odt = null;
        OleDbDataAdapter odataadapter = null;
        OleDbCommand cmd = null;
        OleDbCommandBuilder cmdBuilder;
        int proc_code_count = 1000;
        try
        {
            odt = new DataTable();
            string sql = "select * from PACKAGEDESCRIPTION";
            cmd = new OleDbCommand(sql, conn);
            odataadapter = new OleDbDataAdapter(cmd);
            odataadapter.Fill(odt);
            odt.Rows.Clear();
            objHelperUI = new HelperUI();
            ExcelTemplateDt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
            string columnname = "";
            DataRow odr;
            foreach (DataRow dr in ExcelTemplateDt.Rows)
            {
                odr = odt.NewRow();
                if (dr[dr.Table.Columns[1]].ToString().Trim().Length > 0)
                {
                    columnname = dr.Table.Columns[1].ColumnName.ToString();

                    odr["PAYERCODE"] = PayerCode;
                    odr["PROCEDURECODE"] = "H" + proc_code_count.ToString();
                    odr["PROCEDURE_DESCRIPTION"] = dr[columnname];
                    odt.Rows.Add(odr);
                    proc_code_count++;
                }
            }
            conn.Open();
            cmdBuilder = new OleDbCommandBuilder(odataadapter);
            odataadapter.UpdateCommand = cmdBuilder.GetUpdateCommand();
            odataadapter.Update(odt);
            conn.Close();
            odataadapter.Dispose();
            cmdBuilder.Dispose();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {

            if (dataAdapter != null)
            {
                dataAdapter.Dispose();
            }
            if (ExcelTemplateDt != null)
            {
                ExcelTemplateDt.Dispose();
            }
            if (odataadapter != null)
            {
                odataadapter.Dispose();
            }
            if (odt != null)
            {
                odt.Dispose();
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
    }

    public double GetTemplateAlreadyExist(string payercode)
    {
        double result = 0;
        SqlCommand cmd = null;
        string strsql = "";
        string strsql1 = "";
        SqlDataReader odr = null;
        try
        {
            string sql = "SELECT DISTINCT payercode FROM PACKAGEDESCRIPTION WHERE PAYERCODE=@vPayerCode";
            conn2.Open();
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vPayerCode", payercode);
            odr = cmd.ExecuteReader();
            result = 0;
            if (odr.Read())
            {
                result = 1.0;
            }
            else
            {
                result = 0.0;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
        }
        return result;
    }

    public void DeleteExistingTemplate(string PayerCode)
    {
        SqlCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "DELETE FROM PACKAGEDESCRIPTION WHERE PAYERCODE=@vprocedurecode";
            cmd = new SqlCommand(strsql, conn2);
            cmd.Parameters.AddWithValue("@vprocedurecode", PayerCode);
            conn2.Open();
            cmd.ExecuteNonQuery();
        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public double GetPackageAlreadyUpload(string payercode, string providercode)
    {
        double result = 0;
        string selectquery = "SELECT PAYERCODE PROVIDERCODE FROM PACKAGERATE_GRADE WHERE PAYERCODE='" + payercode + "' AND PROVIDERCODE='" + providercode + "'";
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            conn.Open();
            cmd = new OleDbCommand(selectquery, conn);
            odr = cmd.ExecuteReader();
            bool isdata = odr.Read();
            if (isdata)
            {
                result = 1.0;
            }
            else
            {
                result = 0.0;
            }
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
        }
        return result;
    }

    public DataTable GetIsTemplateUpload(string PayerCode)
    {
        OleDbCommand TemplateCmd = null;
        OleDbDataAdapter oAdpt = null;
        DataTable oDt = null;
        string sql = "";
        try
        {
            oDt = new DataTable();
            sql = "SELECT procedurecode,procedure_description FROM PACKAGEDESCRIPTION WHERE PAYERCODE=? ORDER BY procedurecode ASC";
            TemplateCmd = new OleDbCommand(sql, conn);
            TemplateCmd.Parameters.AddWithValue("@entitycode_var", PayerCode);
            oAdpt = new OleDbDataAdapter(TemplateCmd);
            oAdpt.Fill(oDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return oDt;
    }

    public void InsertPackageData(string excelFileLocation, string payercode, string providercode, string Grade)
    {
        DataTable dt = null;
        DataTable odt = null;
        DataTable oracleDT1 = null;
        DataTable oracleDT2 = null;
        OleDbDataAdapter odataadapter1 = null;
        OleDbDataAdapter odataadapter2 = null;
        OleDbCommand GradeCmd = null;
        OleDbCommandBuilder cmdBuilder1 = null;
        OleDbCommandBuilder cmdBuilder2 = null;
        string oracleCommandString1 = "";
        string oracleCommandString2 = "";
        string gradequery = "";
        try
        {
            oracleCommandString1 = "select * from PACKAGERATE_DATA1";
            oracleCommandString2 = "select * from PACKAGERATE_DATA2";
            odataadapter1 = new OleDbDataAdapter(oracleCommandString1, conn);
            odataadapter2 = new OleDbDataAdapter(oracleCommandString2, conn);
            cmdBuilder1 = new OleDbCommandBuilder(odataadapter1);
            cmdBuilder2 = new OleDbCommandBuilder(odataadapter2);
            oracleDT1 = new System.Data.DataTable();
            oracleDT2 = new System.Data.DataTable();
            odataadapter1.Fill(oracleDT1);
            odataadapter2.Fill(oracleDT2);
            oracleDT1.Rows.Clear();
            oracleDT2.Rows.Clear();
            objHelperUI = new HelperUI();
            dt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
            string columnname = "";
            int count = 0;
            int excelcolumn_count = dt.Columns.Count;
            DataRow oracleDR1;
            DataRow oracleDR2;
            for (int i = 0; i < excelcolumn_count - 2; i++)
            {
                oracleDR1 = oracleDT1.NewRow();
                oracleDR2 = oracleDT2.NewRow();
                count = 1000;
                oracleDR1["PAYER"] = payercode;
                oracleDR1["PROVIDER"] = providercode;
                oracleDR2["PAYER"] = payercode;
                oracleDR2["PROVIDER"] = providercode;
                oracleDR1["RATEORDER"] = i + 1;
                oracleDR2["RATEORDER"] = i + 1;

                foreach (DataRow dr in dt.Rows)
                {
                    if (dr[dr.Table.Columns[1]].ToString().Length > 0)
                    {
                        if (count <= 1700)
                        {
                            columnname = "H" + count.ToString();
                            oracleDR1[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];
                        }
                        else
                        {
                            columnname = "H" + count.ToString();
                            oracleDR2[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];

                        }
                        if (count == 2697)
                        {
                            break;
                        }
                        count++;
                    }
                }
                oracleDT1.Rows.Add(oracleDR1);
                oracleDT2.Rows.Add(oracleDR2);
            }
            gradequery = "INSERT INTO PACKAGERATE_GRADE(PAYERCODE,PROVIDERCODE,GRADE) VALUES(?,?,?)";
            GradeCmd = new OleDbCommand(gradequery, conn);

            conn.Open();
            odataadapter1.Update(oracleDT1);
            odataadapter2.Update(oracleDT2);

            GradeCmd.Parameters.AddWithValue("PAYERCODE", payercode);
            GradeCmd.Parameters.AddWithValue("PROVIDERCODE", providercode);
            GradeCmd.Parameters.AddWithValue("GRADE", Grade);
            GradeCmd.ExecuteNonQuery();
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
            if (odataadapter1 != null)
            {
                odataadapter1.Dispose();
            }
            if (odataadapter2 != null)
            {
                odataadapter2.Dispose();
            }
            if (odt != null)
            {
                odt.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
            if (oracleDT1 != null)
            {
                oracleDT1.Dispose();
            }
            if (oracleDT2 != null)
            {
                oracleDT2.Dispose();
            }
            if (GradeCmd != null)
            {
                GradeCmd.Dispose();
            }
            if (cmdBuilder1 != null)
            {
                cmdBuilder1.Dispose();
            }
            if (cmdBuilder2 != null)
            {
                cmdBuilder2.Dispose();
            }
        }
    }

    public DataTable ShowProviderInfo(string entitycode)
    {
        DataTable oDt = null;
        OleDbDataAdapter oAdpt = null;
        OleDbCommand cmd = null;
        string selectQuery = null;
        try
        {
            selectQuery = "SELECT p.payercode, m.hospcode , m.hospname,m.LOC, p.grade  FROM MASTERHOSPITAL m,PACKAGERATE_GRADE p WHERE p.providercode=m.hospcode AND p.payercode=? order by m.hospname asc";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            oAdpt = new OleDbDataAdapter(cmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);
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
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return oDt;
    }

    public void RemovePackage(string payer, string provider)
    {
        OleDbCommand DelCmd1 = null;
        OleDbCommand DelCmd2 = null;
        OleDbCommand DelCmd3 = null;
        string delquery1 = "";
        string delquery2 = "";
        string delquery3 = "";
        try
        {
            delquery1 = "DELETE FROM PACKAGERATE_DATA1 WHERE PAYER=? AND PROVIDER=?";
            delquery2 = "DELETE FROM PACKAGERATE_DATA2 WHERE PAYER=? AND PROVIDER=?";
            delquery3 = "DELETE FROM PACKAGERATE_GRADE WHERE PAYERCODE=? AND PROVIDERCODE=?";
            DelCmd1 = new OleDbCommand(delquery1, conn);
            DelCmd2 = new OleDbCommand(delquery2, conn);
            DelCmd3 = new OleDbCommand(delquery3, conn);
            DelCmd1.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd1.Parameters.AddWithValue("PROVIDERCODE", provider);
            DelCmd2.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd2.Parameters.AddWithValue("PROVIDERCODE", provider);
            DelCmd3.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd3.Parameters.AddWithValue("PROVIDERCODE", provider);
            conn.Open();
            DelCmd1.ExecuteNonQuery();
            DelCmd2.ExecuteNonQuery();
            DelCmd3.ExecuteNonQuery();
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
            if (DelCmd1 != null)
            {
                DelCmd1.Dispose();
            }
            if (DelCmd2 != null)
            {
                DelCmd2.Dispose();
            }
            if (DelCmd3 != null)
            {
                DelCmd3.Dispose();
            }
        }
    }

    public void UpdatePackageGrade(string Grade, string payercode, string providercode)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE PACKAGERATE_GRADE SET GRADE=? where PAYERCODE=? AND  PROVIDERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vGRADE", Grade);
            cmd.Parameters.AddWithValue("vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", providercode);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2)
    {
        OleDbTransaction txn = null;
        OleDbCommand cmd = null;
        string Result = "";
        try
        {
            cmd = new OleDbCommand("PPN_PACKAGERATEBULKIMPORT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPAYERCODE", entityCode);
            cmd.Parameters.AddWithValue("@vHOSPCODE1", hospCode1);
            cmd.Parameters.AddWithValue("@vHOSPCODE2", hospCode2);
            OleDbParameter vRESULT = new OleDbParameter("@vRESULT", OleDbType.VarChar);
            vRESULT.Direction = ParameterDirection.Output;
            vRESULT.Size = 50;
            cmd.Parameters.Add(vRESULT);
            conn.Open();
            txn = conn.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            Result = Convert.ToString(vRESULT.Value);
        }
        catch (Exception ex)
        {
            txn.Rollback();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return Result;
    }

//Method Overloading of "BulkPackageImport"
    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2, string userid)
    {
        OleDbTransaction txn = null;
        OleDbCommand cmd = null;
        string Result = "";
        try
        {
            //cmd = new OleDbCommand("PPN_PACKAGERATEBULKIMPORT", conn);
            cmd = new OleDbCommand("USP_PAYER_PACKAGERATEBULKIMPORT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPAYERCODE", entityCode);
            cmd.Parameters.AddWithValue("@vHOSPCODE1", hospCode1);
            cmd.Parameters.AddWithValue("@vHOSPCODE2", hospCode2);
            cmd.Parameters.AddWithValue("@vuserid", userid);
            OleDbParameter vRESULT = new OleDbParameter("@vRESULT", OleDbType.VarChar);
            vRESULT.Direction = ParameterDirection.Output;
            vRESULT.Size = 50;
            cmd.Parameters.Add(vRESULT);
            conn.Open();
            txn = conn.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            Result = Convert.ToString(vRESULT.Value);
        }
        catch (Exception ex)
        {
            txn.Rollback();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return Result;
    }
    //END
    //public void InsertTPAPackageData(string excelFileLocation, string payercode, string providercode)
    //{
    //    OleDbCommand delcmd1 = null;
    //    OleDbCommand delcmd2 = null;
    //    OleDbDataAdapter oracleDataAdapter1 = null;
    //    OleDbDataAdapter oracleDataAdapter2 = null;
    //    OleDbCommandBuilder cmdBuilder1 = null;
    //    OleDbCommandBuilder cmdBuilder2 = null;
    //    DataTable oracleDT1 = null;
    //    DataTable oracleDT2 = null;
    //    DataTable dt = null;
    //    try
    //    {
    //        string Delete_string1 = "DELETE FROM PACKAGERATE_DATA1 where PAYER='" + payercode + "' AND PROVIDER='" + providercode + "'";
    //        string Delete_string2 = "DELETE FROM PACKAGERATE_DATA2 where PAYER='" + payercode + "' AND PROVIDER='" + providercode + "'";
    //        delcmd1 = new OleDbCommand(Delete_string1, conn);
    //        delcmd2 = new OleDbCommand(Delete_string2, conn);

    //        string oracleCommandString1 = "select * from PACKAGERATE_DATA1";
    //        string oracleCommandString2 = "select * from PACKAGERATE_DATA2";

    //        oracleDataAdapter1 = new OleDbDataAdapter(oracleCommandString1, conn);
    //        oracleDataAdapter2 = new OleDbDataAdapter(oracleCommandString2, conn);
    //        cmdBuilder1 = new OleDbCommandBuilder(oracleDataAdapter1);
    //        cmdBuilder2 = new OleDbCommandBuilder(oracleDataAdapter2);

    //        oracleDT1 = new DataTable();
    //        oracleDT2 = new DataTable();
    //        oracleDataAdapter1.Fill(oracleDT1);
    //        oracleDataAdapter2.Fill(oracleDT2);
    //        oracleDT1.Rows.Clear();
    //        oracleDT2.Rows.Clear();
    //        dt = new DataTable();
    //        dt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);

    //        string columnname = "";
    //        DataRow oracleDR1;
    //        DataRow oracleDR2;
    //        for (int i = 0; i < 3; i++)
    //        {
    //            oracleDR1 = oracleDT1.NewRow();
    //            oracleDR2 = oracleDT2.NewRow();
    //            int count = 1000;
    //            oracleDR1["PAYER"] = payercode;
    //            oracleDR1["PROVIDER"] = providercode;
    //            oracleDR2["PAYER"] = payercode;
    //            oracleDR2["PROVIDER"] = providercode;
    //            oracleDR1["RATEORDER"] = i + 1;
    //            oracleDR2["RATEORDER"] = i + 1;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                if (dr[dr.Table.Columns[1]].ToString().Length > 0)
    //                {
    //                    if (count <= 1700)
    //                    {
    //                        columnname = "H" + count.ToString();
    //                        oracleDR1[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];

    //                    }
    //                    else
    //                    {
    //                        columnname = "H" + count.ToString();
    //                        oracleDR2[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];
    //                    }
    //                    count++;
    //                }
    //            }
    //            oracleDT1.Rows.Add(oracleDR1);
    //            oracleDT2.Rows.Add(oracleDR2);
    //        }
    //        conn.Open();
    //        delcmd1.ExecuteNonQuery();
    //        delcmd2.ExecuteNonQuery();
    //        oracleDataAdapter1.Update(oracleDT1);
    //        oracleDataAdapter2.Update(oracleDT2);
    //    }

    //    finally
    //    {
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //        if (delcmd1 != null)
    //        {
    //            delcmd1.Dispose();
    //        }
    //        if (delcmd2 != null)
    //        {
    //            delcmd2.Dispose();
    //        }
    //        if (oracleDataAdapter1 != null)
    //        {
    //            oracleDataAdapter1.Dispose();
    //        }
    //        if (oracleDataAdapter2 != null)
    //        {
    //            oracleDataAdapter2.Dispose();
    //        }
    //        if (cmdBuilder1 != null)
    //        {
    //            cmdBuilder1.Dispose();
    //        }
    //        if (cmdBuilder2 != null)
    //        {
    //            cmdBuilder2.Dispose();
    //        }
    //        if (oracleDT1 != null)
    //        {
    //            oracleDT1.Dispose();
    //        }
    //        if (oracleDT2 != null)
    //        {
    //            oracleDT2.Dispose();
    //        }
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //    }
    //}
    public void InsertTPAPackageData(string excelFileLocation, string payercode, string providercode)
    {
        OleDbCommand delcmd1 = null;
        OleDbCommand delcmd2 = null;
        OleDbDataAdapter oracleDataAdapter1 = null;
        OleDbDataAdapter oracleDataAdapter2 = null;
        OleDbCommandBuilder cmdBuilder1 = null;
        OleDbCommandBuilder cmdBuilder2 = null;
        DataTable oracleDT1 = null;
        DataTable oracleDT2 = null;
        DataTable dt = null;
        try
        {
            string Delete_string1 = "DELETE FROM PACKAGERATE_DATA1 where PAYER='" + payercode + "' AND PROVIDER='" + providercode + "'";
            string Delete_string2 = "DELETE FROM PACKAGERATE_DATA2 where PAYER='" + payercode + "' AND PROVIDER='" + providercode + "'";
            delcmd1 = new OleDbCommand(Delete_string1, conn);
            delcmd2 = new OleDbCommand(Delete_string2, conn);

            string oracleCommandString1 = "select * from PACKAGERATE_DATA1";
            string oracleCommandString2 = "select * from PACKAGERATE_DATA2";

            oracleDataAdapter1 = new OleDbDataAdapter(oracleCommandString1, conn);
            oracleDataAdapter2 = new OleDbDataAdapter(oracleCommandString2, conn);
            cmdBuilder1 = new OleDbCommandBuilder(oracleDataAdapter1);
            cmdBuilder2 = new OleDbCommandBuilder(oracleDataAdapter2);

            oracleDT1 = new DataTable();
            oracleDT2 = new DataTable();
            oracleDataAdapter1.Fill(oracleDT1);
            oracleDataAdapter2.Fill(oracleDT2);
            oracleDT1.Rows.Clear();
            oracleDT2.Rows.Clear();
            dt = new DataTable();
            dt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);

            string columnname = "";
            DataRow oracleDR1;
            DataRow oracleDR2;
            for (int i = 0; i < 3; i++)
            {
                oracleDR1 = oracleDT1.NewRow();
                oracleDR2 = oracleDT2.NewRow();
                int count = 1000;
                int j = 1;
                oracleDR1["PAYER"] = payercode;
                oracleDR1["PROVIDER"] = providercode;
                oracleDR2["PAYER"] = payercode;
                oracleDR2["PROVIDER"] = providercode;
                oracleDR1["RATEORDER"] = i + 1;
                oracleDR2["RATEORDER"] = i + 1;
                foreach (DataRow dr in dt.Rows)
                {
                    int c = dt.Rows.Count;
                    if (dr[dr.Table.Columns[1]].ToString().Length > 0)
                    {
                        if (j <= 1700)
                        {
                            columnname = "H" + count.ToString();
                            oracleDR1[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];

                        }
                        else
                        {
                            columnname = "H" + count.ToString();
                            oracleDR2[columnname] = dr[dr.Table.Columns[i + 2].ColumnName];
                        }
                        count++;
                        j++;
                    }

                }
                oracleDT1.Rows.Add(oracleDR1);
                oracleDT2.Rows.Add(oracleDR2);
            }
            conn.Open();
            delcmd1.ExecuteNonQuery();
            delcmd2.ExecuteNonQuery();
            oracleDataAdapter1.Update(oracleDT1);
            oracleDataAdapter2.Update(oracleDT2);
        }

        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (delcmd1 != null)
            {
                delcmd1.Dispose();
            }
            if (delcmd2 != null)
            {
                delcmd2.Dispose();
            }
            if (oracleDataAdapter1 != null)
            {
                oracleDataAdapter1.Dispose();
            }
            if (oracleDataAdapter2 != null)
            {
                oracleDataAdapter2.Dispose();
            }
            if (cmdBuilder1 != null)
            {
                cmdBuilder1.Dispose();
            }
            if (cmdBuilder2 != null)
            {
                cmdBuilder2.Dispose();
            }
            if (oracleDT1 != null)
            {
                oracleDT1.Dispose();
            }
            if (oracleDT2 != null)
            {
                oracleDT2.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public void UpdateTPAPackageData(string tablename, string columname, string Rate_General, string payercode, string providercode, string Rate_SemiPvt, string Rate_Pvt)
    {
        string updatequery = "";
        OleDbCommand cmd_General = null;
        OleDbCommand cmd_SemiPrivate = null;
        OleDbCommand cmd_Private = null;
        try
        {
            if (tablename == "PACKAGERATE_DATA1")
            {
                updatequery = "UPDATE PACKAGERATE_DATA1 SET " + columname + "= ? WHERE PAYER=? AND PROVIDER=? AND ";
            }
            if (tablename == "PACKAGERATE_DATA2")
            {
                updatequery = "UPDATE PACKAGERATE_DATA2 SET " + columname + "= ? WHERE PAYER= ? AND PROVIDER=? AND ";
            }
            string Generalward_query = "";
            string SemePvt_query = "";
            string Pvt_query = "";
            //Generalward_query = updatequery + "RATEORDER=(SELECT MIN(RATEORDER) FROM " + tablename + " WHERE payer=:PAYERCODE AND provider=:PROVIDERCODE)";
            //SemePvt_query = updatequery + "RATEORDER NOT IN((SELECT MAX(RATEORDER) FROM " + tablename + " WHERE payer=:PAYERCODE AND provider=:PROVIDERCODE),(SELECT MIN(RATEORDER) FROM " + tablename + " WHERE payer=:PAYERCODE AND provider=:PROVIDERCODE))";
            //Pvt_query = updatequery + "RATEORDER=(SELECT MAX(RATEORDER) FROM " + tablename + " WHERE payer=:PAYERCODE AND provider=:PROVIDERCODE)";
            Generalward_query = updatequery + "RATEORDER='1'";
            SemePvt_query = updatequery + "RATEORDER ='2'";
            Pvt_query = updatequery + "RATEORDER='3'";

            conn.Open();
            cmd_General = new OleDbCommand(Generalward_query, conn);
            cmd_General.Parameters.AddWithValue("NEW_PACKAGERATE", Rate_General);
            cmd_General.Parameters.AddWithValue("PAYERCODE", payercode);
            cmd_General.Parameters.AddWithValue("PROVIDERCODE", providercode);
            cmd_General.ExecuteNonQuery();

            cmd_SemiPrivate = new OleDbCommand(SemePvt_query, conn);
            cmd_SemiPrivate.Parameters.AddWithValue("NEW_PACKAGERATE", Rate_SemiPvt);
            cmd_SemiPrivate.Parameters.AddWithValue("PAYERCODE", payercode);
            cmd_SemiPrivate.Parameters.AddWithValue("PROVIDERCODE", providercode);
            cmd_SemiPrivate.ExecuteNonQuery();

            cmd_Private = new OleDbCommand(Pvt_query, conn);
            cmd_Private.Parameters.AddWithValue("NEW_PACKAGERATE", Rate_Pvt);
            cmd_Private.Parameters.AddWithValue("PAYERCODE", payercode);
            cmd_Private.Parameters.AddWithValue("PROVIDERCODE", providercode);
            cmd_Private.ExecuteNonQuery();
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
            if (cmd_General != null)
            {
                cmd_General.Dispose();
            }
            if (cmd_SemiPrivate != null)
            {
                cmd_SemiPrivate.Dispose();
            }
            if (cmd_Private != null)
            {
                cmd_Private.Dispose();
            }
        }
    }

    public DataTable ShowPackageData(string providercode, string PayerCode)
    {
        string selectQuery = "";
        SqlCommand cmd = null;
        SqlDataAdapter oAdpt = null;
        DataTable oDt = null;
        try
        {
            selectQuery = "SELECT p.providercode, m.tpacode , m.tpaname, p.grade  FROM MASTERTPA m,PACKAGERATE_GRADE p WHERE p.payercode=m.tpacode AND p.providercode=@provider1 and payercode not in (@provider2)";
            cmd = new SqlCommand(selectQuery, conn2);
            cmd.Parameters.AddWithValue("@provider1", providercode);
            cmd.Parameters.AddWithValue("@provider2", PayerCode);
            oAdpt = new SqlDataAdapter(cmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);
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
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return oDt;
    }

    public void AdvancePackageSearchCache(string payercode)
    {
        SqlDataAdapter oAdpt = null;
        SqlDataAdapter oAdpt1 = null;
        SqlDataAdapter data2 = null;
        DataTable oDt = null;
        DataTable oDt1 = null;
        DataTable oDt2 = null;
        DataTable oracleDT = null;
        SqlCommand Rate1Cmd = null;
        SqlCommand TemplateCmd = null;
        SqlCommand Rate2Cmd = null;
        DataRow oracleDR;
        SqlParameter package_cursor = null;
        string selectQuery = "";

        try
        {
            string cachekey = payercode + "_PR";
            selectQuery = " SELECT distinct PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION ORDER BY PACKAGEDESCRIPTION.PROCEDURECODE ASC";
            TemplateCmd = new SqlCommand(selectQuery, conn2);
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);
            oracleDT = new DataTable();
            oracleDT.Columns.Add("procedure_description");
            oracleDT.Columns.Add("procedurecode");
            int count = 1000;

            foreach (DataRow dr in oDt.Rows)
            {
                oracleDR = oracleDT.NewRow();
                oracleDR[0] = dr[dr.Table.Columns[1]].ToString();
                oracleDR[1] = dr[dr.Table.Columns[0]].ToString();
                oracleDT.Rows.Add(oracleDR);
                count++;
            }
            HttpRuntime.Cache.Insert(cachekey, oracleDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (oAdpt1 != null)
            {
                oAdpt1.Dispose();
            }
            if (data2 != null)
            {
                data2.Dispose();
            }
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (oDt1 != null)
            {
                oDt1.Dispose();
            }
            if (oDt2 != null)
            {
                oDt2.Dispose();
            }
            if (oracleDT != null)
            {
                oracleDT.Dispose();
            }
            if (Rate1Cmd != null)
            {
                Rate1Cmd.Dispose();
            }
            if (Rate2Cmd != null)
            {
                Rate2Cmd.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }

    public void CreatePackageRateCache(string payercode, string providercode)
    {
        SqlDataAdapter oAdpt = null;
        SqlDataAdapter oAdpt1 = null;
        SqlDataAdapter data2 = null;
        DataTable oDt = null;
        DataTable oDt1 = null;
        DataTable oDt2 = null;
        DataTable oracleDT = null;
        SqlCommand Rate1Cmd = null;
        SqlCommand TemplateCmd = null;
        SqlCommand Rate2Cmd = null;
        DataRow oracleDR;
        SqlParameter package_cursor = null;

        try
        {
            string cachekey = payercode + providercode + "_PR";
            TemplateCmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeTemplate", conn2);
            TemplateCmd.CommandType = CommandType.StoredProcedure;
            TemplateCmd.Parameters.AddWithValue("@PayerCode_var", payercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            TemplateCmd.Parameters.Add(package_cursor);
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);

            Rate1Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate1", conn2);
            Rate1Cmd.CommandType = CommandType.StoredProcedure;
            Rate1Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate1Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate1Cmd.Parameters.Add(package_cursor);
            oAdpt1 = new SqlDataAdapter(Rate1Cmd);
            oDt1 = new DataTable();
            oAdpt1.Fill(oDt1);

            Rate2Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate2", conn2);
            Rate2Cmd.CommandType = CommandType.StoredProcedure;
            Rate2Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate2Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate2Cmd.Parameters.Add(package_cursor);
            data2 = new SqlDataAdapter(Rate2Cmd);
            oDt2 = new DataTable();
            data2.Fill(oDt2);

            oracleDT = new DataTable();

            oracleDT.Columns.Add("procedure_description");
            oracleDT.Columns.Add("Rate_GeneralWard");
            oracleDT.Columns.Add("Rate_SemiPvt");
            oracleDT.Columns.Add("Rate_Pvt");
            oracleDT.Columns.Add("procedurecode");
			oracleDT.Columns.Add("IsCommiteApp");
            int count = 1000;

            foreach (DataRow dr in oDt.Rows)
            {
                oracleDR = oracleDT.NewRow();
                oracleDR[0] = dr[dr.Table.Columns[1]].ToString();
                oracleDR[4] = dr[dr.Table.Columns[0]].ToString();
				oracleDR[5] = dr[dr.Table.Columns[2]].ToString();

                if (count <= 1700)
                {
                    int j = 0;
                    foreach (DataRow row in oDt1.Rows)
                    {
                        j++;
                        for (int i = 0; i < oDt1.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[j] = row[row.Table.Columns[i].ColumnName].ToString();
                            }
                        }

                    }
                }
                else
                {
                    int k = 0;
                    foreach (DataRow row1 in oDt2.Rows)
                    {
                        k++;
                        for (int i = 0; i < oDt2.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row1.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[k] = row1[row1.Table.Columns[i].ColumnName].ToString();
                            }
                        }
                    }
                }
                oracleDT.Rows.Add(oracleDR);
                count++;
            }
            HttpRuntime.Cache.Insert(cachekey, oracleDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (oAdpt1 != null)
            {
                oAdpt1.Dispose();
            }
            if (data2 != null)
            {
                data2.Dispose();
            }
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (oDt1 != null)
            {
                oDt1.Dispose();
            }
            if (oDt2 != null)
            {
                oDt2.Dispose();
            }
            if (oracleDT != null)
            {
                oracleDT.Dispose();
            }
            if (Rate1Cmd != null)
            {
                Rate1Cmd.Dispose();
            }
            if (Rate2Cmd != null)
            {
                Rate2Cmd.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }

    public DataTable GetPACKAGERATEDATA(string payercode, string providercode)
    {

        OleDbCommand cmd = null;
        DataTable getDT = null;
        OleDbDataAdapter oda = null;

        try
        {
            string strQry = "select PAYER,PROVIDER FROM PACKAGERATE_DATA1 where PAYER=? AND PROVIDER=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@payercode", payercode);
            cmd.Parameters.AddWithValue("@providercode", providercode);
            oda = new OleDbDataAdapter(cmd);
            getDT = new DataTable();
            oda.Fill(getDT);
        }
        catch (Exception Ex)
        {
            throw Ex;

        }

        finally
        {


            if (cmd != null) cmd.Dispose();
            if (oda != null)
            {
                oda.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return getDT;

    }

    public DataTable FillBillPackage(string entityCode, string HidTpaCode, string HidInsCode, string RoomType, string searchStr, int RoomTypeSelected)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string TpaCode = "";
        bool flag = false;
        double cacheExp = 5;
        try
        {
            string sql = "SELECT a.*,b.ENTITYNAME CORPNAME,c.SPECIALITYNAME FROM (SELECT a.SPECIALITY,a.PACKAGEID,a.PACKAGENAME ,CASE WHEN dataLENGTH(a.description)>50 THEN SUBSTRing(a.description,1,50) + '...' ELSE a.description end DESCRIPTION ,b.TPAID,c.ENTITYNAME TPANAME,b.CORPID,CEILING(b.TOTALCHARGE) TOTALCHARGE,b.EDATE,convert(varchar(10), b.EDATE,103)+' '+RIGHT(convert(varchar, b.EDATE,100),7)EDATE1,b.SDATE,convert(varchar(10),b.SDATE,103)+' '+RIGHT(convert(varchar,b.SDATE,100),7)SDATE1,b.STATUS,b.PKGTPAID,b.ENTITYCODE,b.ROOMTYPE,case b.TPAID when null then '' when isnull(m.INSCOMPNAME,'ALL') then 'ALL' end inscompname,b.INSCOMP_CODE FROM HCOMM_BILLPACKAGE a,H_BILLPKG_TPA b LEFT OUTER JOIN hsentity_view c ON(b.TPAID=c.ENTITYCODE) LEFT OUTER JOIN MASTERINSURANCECOMPANY m ON( b.INSCOMP_CODE = m.INSCOMPCODE) WHERE (a.PACKAGEID=b.PACKAGEID)) a LEFT OUTER JOIN hsentity_view b ON(a.CORPID=b.ENTITYCODE),MEDICALSPECIALITY c WHERE (a.SPECIALITY=c.SPECIALITYID) AND a.ENTITYCODE= ?";
            if (HidTpaCode.Length > 2)
            {
                sql += " AND a.TPAID=?";
            }

            if (HidInsCode.Length > 2)
            {
                sql += " AND ( a.INSCOMP_CODE= ? OR a.INSCOMP_CODE='0') ";
            }
            if (RoomTypeSelected > 0)
            {
                sql += " AND a.ROOMTYPE= ? ";
            }
            if (searchStr.Length > 2)
            {
                if (flag)
                {
                    sql += " AND a.TOTALCHARGE=?";
                }
                else
                {
                    sql += " AND ( LOWER(a.TPANAME) LIKE '%'+?+'%' OR LOWER(b.ENTITYNAME) LIKE '%'+?+'%' OR LOWER(a.PACKAGENAME) LIKE '%'+?+'%' OR LOWER(c.SPECIALITYNAME) LIKE '%'+?+'%')";
                }
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);

            if (HidTpaCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("vTPACODE", HidTpaCode);
            }

            if (HidInsCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("vINSCOMPCODE", HidInsCode);
            }

            if (RoomTypeSelected > 0)
            {
                cmd.Parameters.AddWithValue("vROOMTYPE", RoomType);
            }

            if (searchStr.Length > 2)
            {
                if (flag)
                {
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                }
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (da != null)
                da.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable CreateUserZonCache()
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT * from USER_ZONEAFF";
            adpt = new OleDbDataAdapter(query, conn);
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillHospcode(string entitytype, string entitycode, string loc)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string query = "";
        try
        {

            if (entitytype.Equals("H"))
            {
                query = "SELECT AREACODE,HOSPNAME ENTITYNAME,HOSPCODE ENTITYCODE FROM MASTERHOSPITAL WHERE HOSPCODE IN(SELECT HOSPCODE FROM GROUP_AFFILIATION WHERE GROUPNAME=(SELECT GROUPNAME FROM GROUP_AFFILIATION WHERE HOSPCODE=?)) AND LOWER(LOC)=?";
            }
            else
            {
                query = "SELECT AREACODE,DCLABNAME ENTITYNAME,DCLABCODE ENTITYCODE FROM MASTERDCLAB WHERE DCLABCODE IN(SELECT HOSPCODE FROM GROUP_AFFILIATION WHERE GROUPNAME=(SELECT GROUPNAME FROM GROUP_AFFILIATION WHERE HOSPCODE=?)) AND LOWER(LOC)=?";
            }
            dt = new DataTable();
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vloc", loc);
            oda = new OleDbDataAdapter(cmd);
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillPackageData(string pkgtpaId, string entityCode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string query = "";
        try
        {
            string sql = "SELECT DISTINCT a.PACKAGEID,a.TPAID,a.CORPID ,convert(varchar(24),A.SDATE,103)SDATE,convert(varchar(24),A.EDATE,103)EDATE,CEILING(a.TOTALCHARGE) TOTALCHARGE,a.STATUS,b.TPANAME,c.INSCOMPNAME,D.CORPNAME,A.PACKAGEPRIORITY,A.EMPLOYMENTSTATUS,A.EMPLOYMENTGRADE,A.RELATION,A.ROOMTYPE,A.INSCOMP_CODE FROM H_BILLPKG_TPA a left outer join MASTERINSURANCECOMPANY c on a.INSCOMP_CODE=c.INSCOMPCODE left outer join CORPORATE_ENTITY d on a.CORPID =D.CORPCODE ,MASTERTPA b WHERE a.TPAID=b.TPACODE AND a.PKGTPAID=?  AND a.ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            oda.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillPackageItemData(string pkgId, string pkgtpaId, string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            if (pkgId.Length > 2)
            {
                string sql = "";
                if (pkgtpaId != null)
                {
                    sql = "SELECT a.*,b.ITEMNAME,CASE WHEN DATALENGTH(b.ITEMNAME)>45 THEN SUBSTRing(b.ITEMNAME,1,45)+'...' ELSE b.ITEMNAME END ITEMNAME1,b.DESCRIPTION,CASE WHEN DATALENGTH(b.DESCRIPTION)>45 THEN SUBSTRING(b.DESCRIPTION,1,45)+'...' ELSE b.DESCRIPTION  END DESCRIPTION1 FROM (SELECT a.ITEMID,a.PACKAGEID,CEILING(ITEMCHARGE) ITEMCHARGE,CEILING(b.TOTALCHARGE) TOTALCHARGE FROM H_BILLPKGITEM_TPA a LEFT OUTER JOIN H_BILLPKG_TPA b ON(a.PKGTPAID=b.PKGTPAID) WHERE a.PKGTPAID=? AND a.ENTITYCODE=?)a LEFT OUTER JOIN HCOMM_BILLPACKAGEITEM b ON(a.ITEMID=b.ITEMID AND a.PACKAGEID =b.PACKAGEID) ORDER BY LOWER(ITEMNAME)";
                }
                else
                {
                    sql = "SELECT a.*,CEILING(b.TOTALCHARGE) TOTALCHARGE FROM (SELECT ITEMID,ITEMNAME,CEILING(ITEMCHARGE) ITEMCHARGE,CASE WHEN DATALENGTH(ITEMNAME)>45 THEN SUBSTRING(ITEMNAME,1,45)+'...' ELSE ITEMNAME END ITEMNAME1,DESCRIPTION,CASE WHEN DATALENGTH(DESCRIPTION)>45 THEN SUBSTRING(DESCRIPTION,1,45)+'...' ELSE DESCRIPTION END DESCRIPTION1,REMARKS,CASE WHEN DATALENGTH(REMARKS)>45 THEN SUBSTRING(REMARKS,1,45)+'...' ELSE REMARKS END REMARKS1,PACKAGEID FROM HCOMM_BILLPACKAGEITEM WHERE PACKAGEID=? AND ENTITYCODE=?)a LEFT OUTER JOIN HCOMM_BILLPACKAGE b ON(a.PACKAGEID=b.PACKAGEID) ORDER BY LOWER(ITEMNAME)";
                }

                cmd = new OleDbCommand(sql, conn);
                if (pkgtpaId != null)
                {
                    cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
                }
                else
                {
                    cmd.Parameters.AddWithValue("vPACKAGEID", pkgId);
                }
                cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
                da = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
                da.Dispose();
            if (cmd != null)
                cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillGVPkgTPAPackageData(string pkgtpaId, string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (pkgtpaId != null)
            {
                sql = "SELECT a.*,b.ENTITYNAME CORPNAME FROM (SELECT a.ENTITYCODE,a.PACKAGEID,a.PACKAGENAME,b.TPAID,c.ENTITYNAME TPANAME,b.CORPID,b.TOTALCHARGE,b.EDATE,convert(varchar,EDATE, 103)EDATE1,b.SDATE,convert(varchar,b.SDATE, 103)SDATE1,b.STATUS,b.PKGTPAID,b.HID  FROM  HCOMM_BILLPACKAGE a,H_BILLPKGTPA_HIST b LEFT OUTER JOIN hsentity_view c ON(b.TPAID=c.ENTITYCODE) WHERE  (a.PACKAGEID=b.PACKAGEID AND a.ENTITYCODE=b.ENTITYCODE) )a LEFT OUTER JOIN hsentity_view b ON(a.CORPID=b.ENTITYCODE) WHERE a.HID<(SELECT MAX(isnull(HID,0)) FROM H_BILLPKGTPA_HIST WHERE PKGTPAID=?) AND a.ENTITYCODE=? AND a.PKGTPAID=? ORDER BY (a.SDATE) DESC";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
                cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
                cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
                da = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                da.Fill(dt);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (dt != null)
                dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetBillPackage(string ENTITYCODE, string Status)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT PACKAGEID,PACKAGENAME FROM HCOMM_BILLPACKAGE WHERE ENTITYCODE=? AND STATUS=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@vENTITYCODE", Status);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
                cmd.Dispose();
            if (da != null)
                da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void EnableBillPackage(string status, string EnableRem, string UserID, string pkgtpaId, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string sql = "";
        string sql1 = "";
        try
        {
            sql = "UPDATE H_BILLPKG_TPA SET STATUS=?,EN_DIS_REM=?,EN_DIS_BY=?,EN_DIS_DATE=GETDATE() WHERE PKGTPAID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vEN_DIS_REM", EnableRem);
            cmd.Parameters.AddWithValue("@vEN_DIS_BY", UserID);
            cmd.Parameters.AddWithValue("@vPACKAGEID", pkgtpaId);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);

            sql1 = "UPDATE H_BILLPKGTPA_HIST  SET STATUS=?,EN_DIS_REM=?,EN_DIS_BY=?,EN_DIS_DATE=GETDATE() WHERE PKGTPAID=? AND ENTITYCODE=? AND HID=(SELECT MAX(isnull(HID,0)) FROM H_BILLPKGTPA_HIST WHERE PKGTPAID=?)";

            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@vSTATUS", status);
            cmd1.Parameters.AddWithValue("@vEN_DIS_REM", EnableRem);
            cmd1.Parameters.AddWithValue("@vEN_DIS_BY", UserID);
            cmd1.Parameters.AddWithValue("@vPACKAGEID", pkgtpaId);
            cmd1.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd1.Parameters.AddWithValue("@vPACKAGEID1", pkgtpaId);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
        }
    }

    public void HCOMM_BILLPACKAGEMANAGE(HospitalBillPackageTPABO HospitalBillPackageBO, string opType, int Count, string histFlag, string itemcode, string itemchg, string HidInsCode, int PkgPriority, int EmpStatus, int EmpGrade, int Relation)
    {
        OleDbCommand cmd = new OleDbCommand();
        bool emailSend = false;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "HCOMM_BILLPACKAGEMANAGE_TPA";
            cmd.Parameters.AddWithValue("@v_PKGTPAID", HospitalBillPackageBO.PKGTPAID);
            cmd.Parameters.AddWithValue("@vPACKAGEID", HospitalBillPackageBO.PACKAGEID);
            cmd.Parameters.AddWithValue("@vTPAID", HospitalBillPackageBO.TPAID);

            if (HospitalBillPackageBO.CORPID.Trim().Length > 1)
                cmd.Parameters.AddWithValue("vCORPID", HospitalBillPackageBO.CORPID);
            else
                cmd.Parameters.AddWithValue("vCORPID", "0");
            cmd.Parameters.AddWithValue("vTOTALCHARGE", HospitalBillPackageBO.TOTALCHARGE);
            if ((HospitalBillPackageBO.SDATE.Length == 10) && (HospitalBillPackageBO.EDATE.Length == 10))
            {
                cmd.Parameters.AddWithValue("vSDATE", HospitalBillPackageBO.SDATE);
                cmd.Parameters.AddWithValue("vEDATE", HospitalBillPackageBO.EDATE);
            }
            cmd.Parameters.AddWithValue("vSTATUS", "Y");
            cmd.Parameters.AddWithValue("vENTRYBY", HospitalBillPackageBO.ENTRYBY);
            cmd.Parameters.AddWithValue("vEN_DIS_BY", HospitalBillPackageBO.EN_DIS_BY);
            cmd.Parameters.AddWithValue("vENTITYCODE", HospitalBillPackageBO.ENTITYCODE);
            if (HidInsCode.Trim().Length > 1)
                cmd.Parameters.AddWithValue("vINSCOMP_CODE", HospitalBillPackageBO.INSCOMP_CODE);
            else
                cmd.Parameters.AddWithValue("vINSCOMP_CODE", "0");
            cmd.Parameters.AddWithValue("vROOMTYPE", HospitalBillPackageBO.ROOMTYPE);
            if (PkgPriority != 0)
                cmd.Parameters.AddWithValue("vPACKAGEPRIORITY", HospitalBillPackageBO.PACKAGEPRIORITY);
            else
                cmd.Parameters.AddWithValue("vPACKAGEPRIORITY", "");
            if (EmpStatus != 0)
                cmd.Parameters.AddWithValue("vEMPLOYMENTSTATUS", HospitalBillPackageBO.EMPLOYMENTSTATUS);
            else
                cmd.Parameters.AddWithValue("vEMPLOYMENTSTATUS", "");
            if (EmpGrade != 0)
                cmd.Parameters.AddWithValue("vEMPLOYMENTGRADE", HospitalBillPackageBO.EMPLOYMENTGRADE);
            else
                cmd.Parameters.AddWithValue("vEMPLOYMENTGRADE", "");
            if (Relation != 0)
                cmd.Parameters.AddWithValue("vRELATION", HospitalBillPackageBO.RELATION);
            else
                cmd.Parameters.AddWithValue("vRELATION", "");

            cmd.Parameters.AddWithValue("vOPTYPE", opType);
            cmd.Parameters.AddWithValue("vITEMIDS", itemcode);
            cmd.Parameters.AddWithValue("vITEMCHARGES", itemchg);
            cmd.Parameters.AddWithValue("vHISTFLAG", histFlag);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void UpdatePackageItemCharge(string itemamt, string userrole, string itemid, string pkgtpaId, string entityCode)
    {
        string sql = "";
        string sql1 = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            sql = "UPDATE  H_BILLPKGITEM_TPA SET ITEMCHARGE=? ,ENTRYBY=?,ENTRYON=GETDATE() WHERE ITEMID=? AND PKGTPAID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vITEMCHARGE", itemamt);
            cmd.Parameters.AddWithValue("vENTRYBY", userrole);
            cmd.Parameters.AddWithValue("vITEMID", itemid);
            cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            sql1 = "UPDATE H_BILLPKGITEMTPA_HIST SET ITEMCHARGE=? ,ENTRYBY=?,ENTRYON=GETDATE() WHERE  ITEMID=? AND PKGTPAID=? AND ENTITYCODE=? AND HID=(SELECT MAX(isnull(HID,0)) FROM H_BILLPKGTPA_HIST WHERE PKGTPAID=?)";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("vITEMCHARGE", itemamt);
            cmd1.Parameters.AddWithValue("vENTRYBY", userrole);
            cmd1.Parameters.AddWithValue("vITEMID", itemid);
            cmd1.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
            cmd1.Parameters.AddWithValue("vENTITYCODE", entityCode);
            cmd1.Parameters.AddWithValue("vPKGTPAID1", pkgtpaId);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
        }
    }

    public DataTable GetPackageItemCharges(string pkgtpaId, string entityCode, string hid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (pkgtpaId != null)
            {
                sql = "SELECT a.* ,b.PACKAGENAME FROM(SELECT a.*,b.ITEMNAME,CASE WHEN DATALENGTH(b.ITEMNAME)>45 THEN SUBSTRING(b.ITEMNAME,1,45)+'...' ELSE b.ITEMNAME END ITEMNAME1,b.DESCRIPTION,CASE WHEN DATALENGTH(b.DESCRIPTION)>45 THEN SUBSTRING(b.DESCRIPTION,1,45)+'...' ELSE b.DESCRIPTION END DESCRIPTION1 FROM (SELECT a.ITEMID,a.PACKAGEID,CEILING(ITEMCHARGE) ITEMCHARGE,CEILING(b.TOTALCHARGE) TOTALCHARGE FROM H_BILLPKGITEMTPA_HIST a LEFT OUTER JOIN H_BILLPKGTPA_HIST b ON(a.PKGTPAID=b.PKGTPAID AND a.HID=b.HID) WHERE a.PKGTPAID=? AND a.ENTITYCODE=? AND a.HID=?)a LEFT OUTER JOIN HCOMM_BILLPACKAGEITEM b ON(a.ITEMID=b.ITEMID AND a.PACKAGEID =b.PACKAGEID))a,HCOMM_BILLPACKAGE b WHERE (a.PACKAGEID=b.PACKAGEID) ORDER BY LOWER(a.ITEMNAME)";
                cmd = new OleDbCommand(sql, conn);
            }
            if (pkgtpaId != null)
            {
                cmd.Parameters.AddWithValue("vPKGTPAID", pkgtpaId);
            }
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            cmd.Parameters.AddWithValue("vHID", hid);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return dt;
    }

    public DataTable ExistingPkgTPA(HospitalBillPackageTPABO objHospitalBillPackageTPABO, int hidTpaCodeLength, int hidCorporateLength, int HidInsCodeLength, int iRoomType, string Package, int SDateLength, int TDateLength, string HidPkg, string HidTPA, string tpa, string Hidcompcode1, string Hidroomtype, string RoomType, string HidTpaCode, string hidCorporate, string HidFromDate, string HidToDate, string FromDate, string ToDate, string HidInsCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        string conditionQry = "";

        try
        {
            if (hidTpaCodeLength > 0)
            {
                conditionQry = " AND TPAID=?";
            }
            else
            {
                conditionQry = " AND TPAID IS NULL";
            }
            if (hidCorporateLength > 0)
            {
                conditionQry += " AND CORPID=?";
            }
            else
            {
                conditionQry += " AND CORPID ='0' ";
            }

            if (HidInsCodeLength > 0)
            {
                conditionQry += " AND INSCOMP_CODE=?";
            }
            else
            {
                conditionQry += " AND INSCOMP_CODE ='0' ";
            }
            if (RoomType.Length > 0)
            {
                conditionQry += " AND ROOMTYPE=?";
            }

            if (HidPkg.Equals(Package) && HidTPA.Equals(tpa) && Hidcompcode1.Equals(HidInsCode) && Hidroomtype.Equals(RoomType) && hidCorporate.Equals(objHospitalBillPackageTPABO.CORPID) && (HidFromDate != FromDate || HidToDate != ToDate))
            {
                if ((HidFromDate != FromDate && HidToDate == ToDate) || (HidFromDate == FromDate && HidToDate != ToDate))
                    conditionQry += " AND ENTRYBY != ?";
            }

            sql = "SELECT PKGTPAID FROM H_BILLPKG_TPA WHERE ENTITYCODE=? AND PACKAGEID=? AND ((SDATE<=convert(Date,?,103) AND EDATE>=convert(Date,?,103)) OR (SDATE<=convert(Date,?,103) AND EDATE>=convert(Date,?,103)) OR (SDATE>=convert(Date,?,103) AND EDATE<=convert(Date,?,103)))";
            sql += conditionQry;

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objHospitalBillPackageTPABO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPACKAGEID", objHospitalBillPackageTPABO.PACKAGEID);
            if ((FromDate.Length == 10) && (ToDate.Length == 10))
            {
                cmd.Parameters.AddWithValue("vSDATE", FromDate);
                cmd.Parameters.AddWithValue("vEDATE", ToDate);
                cmd.Parameters.AddWithValue("vSDATE", FromDate);
                cmd.Parameters.AddWithValue("vEDATE", ToDate);
                cmd.Parameters.AddWithValue("vSDATE", FromDate);
                cmd.Parameters.AddWithValue("vEDATE", ToDate);
            }
            if (HidTpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vTPAID", objHospitalBillPackageTPABO.TPAID);
            }
            if (hidCorporate.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vCORPID", hidCorporate);
            }
            if (HidInsCodeLength > 0)
            {
                cmd.Parameters.AddWithValue("@vINSCOMP_CODE", HidInsCode.Trim());
            }
            if (iRoomType > 0)
            {
                cmd.Parameters.AddWithValue("@vROOMTYPE", RoomType.Trim());
            }
            if (HidPkg.Equals(Package) && HidTPA.Equals(tpa) && Hidcompcode1.Equals(HidInsCode) && Hidroomtype.Equals(RoomType) && hidCorporate.Equals(objHospitalBillPackageTPABO.CORPID) && (HidFromDate != FromDate || HidToDate != ToDate))
            {
                if ((HidFromDate != FromDate && HidToDate == ToDate) || (HidFromDate == FromDate && HidToDate != ToDate))
                    cmd.Parameters.AddWithValue("@vENTRYBY", objHospitalBillPackageTPABO.ENTRYBY);
            }

            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
        }
        return dt;
    }

    public DataTable FillEmployeeGrade(string CORPID)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";

        try
        {
            sql = "SELECT  GRADEID,GRADE  FROM PAYER_GRADE_MST  WHERE CORP=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vCORP", CORPID);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string Hcomm_PackageBulkImport(string PayerID, string CORPID, string ENTRYBY, string ENTITYCODE)
    {
        OleDbTransaction txn = null;
        OleDbCommand cmd = null;
        OleDbParameter vRESULT = null;
        string Result = "";
        try
        {
            cmd = new OleDbCommand("Hcomm_PackageBulkImport", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPayerID", PayerID);
            cmd.Parameters.AddWithValue("@vCORPID", CORPID);
            cmd.Parameters.AddWithValue("@vENTRYBY", ENTRYBY);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            vRESULT = new OleDbParameter("@vRESULT", OleDbType.VarChar);
            vRESULT.Direction = ParameterDirection.Output;
            vRESULT.Size = 4000;
            cmd.Parameters.Add(vRESULT);
            conn.Open();
            txn = conn.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            Result = Convert.ToString(vRESULT.Value);
        }
        catch (Exception ex)
        {
            txn.Rollback();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return Result;
    }

    public string Hcomm_PackageBulkImportTPA(string SPAYERID, string DPAYERID, string ENTRYBY, string ENTITYCODE)
    {
        OleDbTransaction txn = null;
        OleDbCommand cmd = null;
        string PkgCntpayer = "";
        try
        {
            cmd = new OleDbCommand("HCOMM_PACKAGEBULKIMPORT_TPA", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPayerID", SPAYERID);
            cmd.Parameters.AddWithValue("@vCORPID", DPAYERID);
            cmd.Parameters.AddWithValue("@vENTRYBY", ENTRYBY);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            OleDbParameter vRESULT1 = new OleDbParameter("@vRESULT", OleDbType.VarChar);
            vRESULT1.Direction = ParameterDirection.Output;
            vRESULT1.Size = 4000;
            cmd.Parameters.Add(vRESULT1);
            conn.Open();
            txn = conn.BeginTransaction();
            cmd.Transaction = txn;
            cmd.ExecuteNonQuery();
            txn.Commit();
            PkgCntpayer = Convert.ToString(vRESULT1.Value);
        }
        catch (Exception ex)
        {
            txn.Rollback();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }

        }
        return PkgCntpayer;
    }

    public DataTable hCommFillBillPackageTPA(string searchStr, bool flag, string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT a.PACKAGEID,CASE WHEN DATALENGTH(a.PACKAGENAME)>50 THEN SUBSTRING(a.PACKAGENAME,1,50) +'...' ELSE a.PACKAGENAME END PACKAGENAME,b.SPECIALITYNAME SPECIALITY,a.WARDTYPE,CEILING(a.TOTALCHARGE) TOTALCHARGE,CASE WHEN DATALENGTH(a.DESCRIPTION)>50 THEN SUBSTRING(a.DESCRIPTION,1,50) +'...' ELSE a.DESCRIPTION END DESCRIPTION,a.STATUS FROM HCOMM_BILLPACKAGE a,MEDICALSPECIALITY b WHERE a.SPECIALITY=b.SPECIALITYID AND a.ENTITYCODE=?";
            if (searchStr.Length > 2)
            {
                if (flag)
                {
                    sql += " AND a.TOTALCHARGE=?";
                }
                else
                {
                    sql += " AND ( LOWER(a.PACKAGEID) LIKE '%'+?+'%' OR LOWER(a.PACKAGENAME) LIKE '%'+?+'%' OR LOWER(b.SPECIALITYNAME) LIKE '%'+ ? +'%' OR LOWER(a.WARDTYPE) LIKE '%'+ ? +'%' )";
                }
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            if (searchStr.Length > 2)
            {
                if (flag)
                {
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                    cmd.Parameters.AddWithValue("vSEARCHSTR", searchStr);
                }
            }
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string HCOMM_BILLPACKAGE(HCOMM_BILLPACKAGEBO objHCOMM_BILLPACKAGEBO)
    {
        string sql = "";
        SqlCommand cmd = null;
        string Result = "";
        SqlTransaction txn = null;
        SqlParameter PackID = null;
        try
        {
            cmd = new SqlCommand("Hcomm_BillPackageManage", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vPACKAGENAME", objHCOMM_BILLPACKAGEBO.PACKAGENAME);
            cmd.Parameters.AddWithValue("vSPECIALITY", objHCOMM_BILLPACKAGEBO.SPECIALITY);
            cmd.Parameters.AddWithValue("vWARDTYPE", objHCOMM_BILLPACKAGEBO.WardType);
            cmd.Parameters.AddWithValue("vTOTALCHARGE", objHCOMM_BILLPACKAGEBO.TotalCharge);
            cmd.Parameters.AddWithValue("vDESCRIPTION", objHCOMM_BILLPACKAGEBO.DESCRIPTION);
            cmd.Parameters.AddWithValue("vSTATUS", "Y");
            cmd.Parameters.AddWithValue("vENTRYBY", objHCOMM_BILLPACKAGEBO.ENTRYBY);
            cmd.Parameters.AddWithValue("vENTITYCODE", objHCOMM_BILLPACKAGEBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("vOPTYPE", objHCOMM_BILLPACKAGEBO.OPTYPE);
            if (objHCOMM_BILLPACKAGEBO.OPTYPE == "save")
            {
                PackID = new SqlParameter("@vPACKAGEID", SqlDbType.VarChar);
                PackID.Direction = ParameterDirection.Output;
                PackID.Size = 8000;
                cmd.Parameters.Add(PackID);
            }
            else
            {
                cmd.Parameters.AddWithValue("vPackageID", objHCOMM_BILLPACKAGEBO.PackageID);
            }
            conn2.Open();
            cmd.ExecuteNonQuery();
            //conn2.Close();
            if (objHCOMM_BILLPACKAGEBO.OPTYPE == "save")
            {
                Result = Convert.ToString(PackID.Value);
            }
            else
            {
                Result = objHCOMM_BILLPACKAGEBO.PackageID;
            }
        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return Result;
    }

    public void HCOMM_BILLPACKAGEITEMMANAGE(Hcomm_BillPackageItemManageBO objBillPackageItemManageBO)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbParameter PackID = null;
        string Result = "";
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "Hcomm_BillPackageItemManage";
            cmd.Parameters.AddWithValue("vPACKAGEID", objBillPackageItemManageBO.PACKAGEID);
            cmd.Parameters.AddWithValue("vITEMNAME", objBillPackageItemManageBO.ITEMNAME);
            cmd.Parameters.AddWithValue("vDESCRIPTION", objBillPackageItemManageBO.DESCRIPTION);
            cmd.Parameters.AddWithValue("vITEMCHARGE", objBillPackageItemManageBO.ITEMCHARGE);
            cmd.Parameters.AddWithValue("vREMARKS", objBillPackageItemManageBO.REMARKS);
            cmd.Parameters.AddWithValue("vENTRYBY", objBillPackageItemManageBO.ENTRYBY);
            cmd.Parameters.AddWithValue("vENTITYCODE", objBillPackageItemManageBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("vOPTYPE", objBillPackageItemManageBO.OPTYPE);
            cmd.Parameters.AddWithValue("vITEMID", objBillPackageItemManageBO.ITEMID);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void EnableHCOMM_BILLPACKAGE(string Status, string EN_DIS_REM, string EN_DIS_BY, string PACKAGEID, string ENTITYCODE)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbParameter PackID = null;
        string Result = "";
        try
        {
            sql = "UPDATE HCOMM_BILLPACKAGE SET STATUS=?,EN_DIS_REM=?,EN_DIS_BY=?,EN_DIS_DATE=GetDate() WHERE PACKAGEID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", Status);
            cmd.Parameters.AddWithValue("vEN_DIS_REM", EN_DIS_REM);
            cmd.Parameters.AddWithValue("vEN_DIS_BY", EN_DIS_BY);
            cmd.Parameters.AddWithValue("vPACKAGEID", PACKAGEID);
            cmd.Parameters.AddWithValue("vENTITYCODE", ENTITYCODE);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void CreateBillPkgNameCache(string entityCode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbParameter PackID = null;
        string Result = "";
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            sql = "SELECT PACKAGEID,PACKAGENAME FROM HCOMM_BILLPACKAGE WHERE ENTITYCODE=? AND STATUS=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            cmd.Parameters.AddWithValue("@vSTATUS", "Y");
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            cmd.Dispose();
            adpt.Dispose();
            DataRow dRow = dt.NewRow();
            dRow["PACKAGEID"] = "0";
            dRow["PACKAGENAME"] = "Select Bill Package";
            dt.Rows.InsertAt(dRow, 0);
            string cachekey = "hCommBillPkgName_" + entityCode;
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public DataTable FillPackageData_hComm(string pkgId, string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT PACKAGENAME,SPECIALITY,WARDTYPE,CEILING(TOTALCHARGE) TOTALCHARGE,DESCRIPTION,STATUS FROM HCOMM_BILLPACKAGE WHERE PACKAGEID=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPACKAGEID", pkgId);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable FillPackageItemData_hComm(string pkgId, string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT ITEMID,ITEMNAME,CEILING(ITEMCHARGE) ITEMCHARGE,CASE WHEN DATALENGTH(ITEMNAME)>45  THEN SUBSTRING(ITEMNAME,1,45)+'...' ELSE   ITEMNAME END ITEMNAME1,DESCRIPTION,CASE WHEN DATALENGTH(DESCRIPTION)>45 THEN SUBSTRING(DESCRIPTION,1,45)+'...'   ELSE DESCRIPTION END DESCRIPTION1,REMARKS,CASE WHEN DATALENGTH(REMARKS)>45 THEN   SUBSTRING(REMARKS,1,45)+'...' ELSE REMARKS END REMARKS1 FROM HCOMM_BILLPACKAGEITEM   WHERE PACKAGEID=? AND ENTITYCODE=? ORDER BY LOWER(ITEMNAME)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPACKAGEID", pkgId);
            cmd.Parameters.AddWithValue("vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public DataTable GetWardType(string ENTITYCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT WID,WNAME FROM WARDINFO WHERE HOSPCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable ExistingPkg_hComm(string ENTITYCODE, string PACKAGENAME)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            sql = "SELECT PACKAGEID FROM HCOMM_BILLPACKAGE WHERE ENTITYCODE=? AND UPPER(PACKAGENAME) =? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPACKAGENAME", PACKAGENAME);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateProviderPackage(string entitycode, string PKGcode, string ICDcode, string pcscode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            cmd = conn.CreateCommand();
            sql = "INSERT INTO PKGANDICDMAPPING(ENTITYCODE,PKGCODE,ICDCODE,PCSCODE) VALUES(?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vPKGCODE", PKGcode);
            cmd.Parameters.AddWithValue("@vICDCODE", ICDcode);
            cmd.Parameters.AddWithValue("@vPCSCODE", pcscode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
        }
    }

    public void DeletePKGANDICDMAPPING(string entitycode, string PKGcode, string icdcode, string cptcode)
    {
        OleDbCommand UpdateCmd = null;
        string query = "";
        try
        {
            query = "delete from PKGANDICDMAPPING where ENTITYCODE=? and PKGCODE=? and ICDCODE=? and PCSCODE =? ";
            UpdateCmd = new OleDbCommand(query, conn);
            UpdateCmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            UpdateCmd.Parameters.AddWithValue("@vPKGCODE", PKGcode);
            UpdateCmd.Parameters.AddWithValue("@vICDCODE", icdcode);
            UpdateCmd.Parameters.AddWithValue("@vPCSCODE", cptcode);
            conn.Open();
            UpdateCmd.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (UpdateCmd != null)
                UpdateCmd.Dispose();
        }
    }

    public DataTable FillPKGIC10PCS(string entitycode, string PKGcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataTable columnDt = null;
        try
        {
            sql = "SELECT ENTITYCODE,PKGCODE,a.ICDCODE,PCSCODE,PACKAGENAME,DESCRIPTION FROM(SELECT PKGCODE,ICDCODE,PCSCODE,a.ENTITYCODE,b.PACKAGENAME FROM(SELECT PKGCODE,ICDCODE,PCSCODE,ENTITYCODE   FROM  PKGANDICDMAPPING  WHERE ENTITYCODE=? AND PKGCODE=? )a LEFT OUTER JOIN HCOMM_BILLPACKAGE b ON(a.PKGCODE=b.PACKAGEID AND a.ENTITYCODE=b.ENTITYCODE))a LEFT OUTER JOIN ICD10PCS b ON(a.PCSCODE=b.ICDCODE) ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vPKGCODE", PKGcode);
            adpt = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            adpt.Fill(columnDt);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
        }
        return columnDt;
    }

    public void DeletePAYERPROVIDERPKGMAPPING(string entitycode, string payercode, string payerpkg, string providerpkg)
    {
        OleDbCommand UpdateCmd = null;
        string query = "";
        try
        {
            query = "delete from PAYERPROVIDERPKGMAPPING where ENTITYCODE=? and PAYERCODE=? and PAYERPKGCODE=? and PROVIDERPKGCODE =? ";
            UpdateCmd = new OleDbCommand(query, conn);
            UpdateCmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            UpdateCmd.Parameters.AddWithValue("@vPKGCODE", payercode);
            UpdateCmd.Parameters.AddWithValue("@vICDCODE", payerpkg);
            UpdateCmd.Parameters.AddWithValue("@vPCSCODE", providerpkg);
            conn.Open();
            UpdateCmd.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (UpdateCmd != null)
                UpdateCmd.Dispose();
        }
    }

    public void UpdatePAYERPROVIDERPKGMAPPING(string entitycode, string payercode, string payerpkg, string providerpkg)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            cmd = conn.CreateCommand();
            sql = "INSERT INTO PAYERPROVIDERPKGMAPPING(ENTITYCODE,PAYERCODE,PAYERPKGCODE,PROVIDERPKGCODE) VALUES(?,?,?,?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vPKGCODE", payercode);
            cmd.Parameters.AddWithValue("@vICDCODE", payerpkg);
            cmd.Parameters.AddWithValue("@vPCSCODE", providerpkg);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
        }
    }

    public DataTable FillPKG(string entitycode, string PAYERCODE)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataTable columnDt = null;
        try
        {
            sql = " SELECT a.ENTITYCODE,a.PAYERCODE,a.PAYERPKGCODE,a.PROVIDERPKGCODE,b.TPANAME,c.PROCEDURE_DESCRIPTION,d.PACKAGENAME  FROM  PAYERPROVIDERPKGMAPPING a,MASTERTPA b , PACKAGEDESCRIPTION c ,HCOMM_BILLPACKAGE d WHERE a.PAYERCODE=b.TPACODE AND a.PAYERPKGCODE =c.PROCEDURECODE AND a.PROVIDERPKGCODE =d.PACKAGEID AND c.PAYERCODE=a.PAYERCODE AND a.ENTITYCODE=? AND a.PAYERCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vPKGCODE", PAYERCODE);
            adpt = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            adpt.Fill(columnDt);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
            if (adpt != null)
                adpt.Dispose();
        }
        return columnDt;
    }

    public void CreateProviderPackageCache(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        DataTable columnDt = null;
        try
        {
            sql = "SELECT PACKAGEID,PACKAGENAME  FROM HCOMM_BILLPACKAGE where ENTITYCODE=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            columnDt = new DataTable();
            adpt.Fill(columnDt);

            string cacheKey = entitycode + "_PROVIDERPACKAGE";
            HttpRuntime.Cache.Insert(cacheKey, columnDt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
            if (adpt != null)
                adpt.Dispose();
        }
    }

    public DataTable GetPPNPACKAGEICDRULES(string entitycode, string city, string gender, string age, string packcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        string query = "";
        DataTable dt = null;
        try
        {
            query = "SELECT * FROM PPN_PACKAGEICD_RULES where ENTITYCODE=? and PROVIDERCITY=? and GENDER=? and AGEGROUP=? and PKGICDCODE=? ";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vcity", city);
            cmd.Parameters.AddWithValue("vgender", gender);
            cmd.Parameters.AddWithValue("vage", age);
            cmd.Parameters.AddWithValue("vpackagename", packcode);
            ada = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            ada.Fill(dt);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
            if (ada != null)
                ada.Dispose();
            if (dt != null)
                dt.Dispose();
        }
        return dt;
    }

    public void SaveUpdate_PPNPACKAGEICDRULES(PPNPACKAGEICDRULESBO ICDPkgBO, string flag)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            cmd = new OleDbCommand("PPN_ICDPCS_RULES", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFlag", flag);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ICDPkgBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vPKGICDCODE", ICDPkgBO.PKGICDCODE);
            cmd.Parameters.AddWithValue("@vPKGICDDESC", ICDPkgBO.PKGICDDESC);
            cmd.Parameters.AddWithValue("@vPROVIDERCITY", ICDPkgBO.PROVIDERCITY);
            cmd.Parameters.AddWithValue("@vPKG_GAMIN", ICDPkgBO.PKG_GAMIN);
            cmd.Parameters.AddWithValue("@vPKG_GAMAX", ICDPkgBO.PKG_GAMAX);
            cmd.Parameters.AddWithValue("@vPKG_GBMIN", ICDPkgBO.PKG_GBMIN);
            cmd.Parameters.AddWithValue("@vPKG_GBMAX", ICDPkgBO.PKG_GBMAX);
            cmd.Parameters.AddWithValue("@vPKG_GCMIN", ICDPkgBO.PKG_GCMIN);
            cmd.Parameters.AddWithValue("@vPKG_GCMAX", ICDPkgBO.PKG_GCMAX);
            cmd.Parameters.AddWithValue("@vPKG_GDMIN", ICDPkgBO.PKG_GDMIN);
            cmd.Parameters.AddWithValue("@vPKG_GDMAX", ICDPkgBO.PKG_GDMAX);
            cmd.Parameters.AddWithValue("@vSTAYDURMIN", ICDPkgBO.STAYDURMIN);
            cmd.Parameters.AddWithValue("@vSTAYDURMAX", ICDPkgBO.STAYDURMAX);
            if (ICDPkgBO.TOTALBILL == null)
            {
                cmd.Parameters.AddWithValue("@vTOTALBILL", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTOTALBILL", ICDPkgBO.TOTALBILL);
            }

            cmd.Parameters.AddWithValue("@vROOMRENT_MIN", ICDPkgBO.ROOMRENT_MIN);
            cmd.Parameters.AddWithValue("@vROOMRENT_MAX", ICDPkgBO.ROOMRENT_MAX);
            cmd.Parameters.AddWithValue("@vROOMRENT_GAMIN", ICDPkgBO.ROOMRENT_GAMIN);
            cmd.Parameters.AddWithValue("@vROOMRENT_GAMAX", ICDPkgBO.ROOMRENT_GAMAX);
            cmd.Parameters.AddWithValue("@vROOMRENT_GBMIN", ICDPkgBO.ROOMRENT_GBMIN);
            cmd.Parameters.AddWithValue("@vROOMRENT_GBMAX", ICDPkgBO.ROOMRENT_GBMAX);
            cmd.Parameters.AddWithValue("@vROOMRENT_GCMIN", ICDPkgBO.ROOMRENT_GCMIN);
            cmd.Parameters.AddWithValue("@vROOMRENT_GCMAX", ICDPkgBO.ROOMRENT_GCMAX);
            cmd.Parameters.AddWithValue("@vROOMRENT_GDMIN", ICDPkgBO.ROOMRENT_GDMIN);
            cmd.Parameters.AddWithValue("@vROOMRENT_GDMAX", ICDPkgBO.ROOMRENT_GDMAX);
            cmd.Parameters.AddWithValue("@vICU_MIN", ICDPkgBO.ICU_MIN);
            cmd.Parameters.AddWithValue("@vICU_MAX", ICDPkgBO.ICU_MAX);
            cmd.Parameters.AddWithValue("@vICU_GAMIN", ICDPkgBO.ICU_GAMIN);
            cmd.Parameters.AddWithValue("@vICU_GAMAX", ICDPkgBO.ICU_GAMAX);
            cmd.Parameters.AddWithValue("@vICU_GBMIN", ICDPkgBO.ICU_GBMIN);
            cmd.Parameters.AddWithValue("@vICU_GBMAX", ICDPkgBO.ICU_GBMAX);
            cmd.Parameters.AddWithValue("@vICU_GCMIN", ICDPkgBO.ICU_GCMIN);
            cmd.Parameters.AddWithValue("@vICU_GCMAX", ICDPkgBO.ICU_GCMAX);
            cmd.Parameters.AddWithValue("@vICU_GDMIN", ICDPkgBO.ICU_GDMIN);
            cmd.Parameters.AddWithValue("@vICU_GDMAX", ICDPkgBO.ICU_GDMAX);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_MIN", ICDPkgBO.SURGEONFEE_MIN);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_MAX", ICDPkgBO.SURGEONFEE_MAX);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GAMIN", ICDPkgBO.SURGEONFEE_GAMIN);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GAMAX", ICDPkgBO.SURGEONFEE_GAMAX);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GBMIN", ICDPkgBO.SURGEONFEE_GBMIN);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GBMAX", ICDPkgBO.SURGEONFEE_GBMAX);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GCMIN", ICDPkgBO.SURGEONFEE_GCMIN);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GCMAX", ICDPkgBO.SURGEONFEE_GCMAX);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GDMIN", ICDPkgBO.SURGEONFEE_GDMIN);
            cmd.Parameters.AddWithValue("@vSURGEONFEE_GDMAX", ICDPkgBO.SURGEONFEE_GDMAX);
            cmd.Parameters.AddWithValue("@vDOCFEE_MIN", ICDPkgBO.DOCFEE_MIN);
            cmd.Parameters.AddWithValue("@vDOCFEE_MAX", ICDPkgBO.DOCFEE_MAX);
            cmd.Parameters.AddWithValue("@vDOCFEE_GAMIN", ICDPkgBO.DOCFEE_GAMIN);
            cmd.Parameters.AddWithValue("@vDOCFEE_GAMAX", ICDPkgBO.DOCFEE_GAMAX);
            cmd.Parameters.AddWithValue("@vDOCFEE_GBMIN", ICDPkgBO.DOCFEE_GBMIN);
            cmd.Parameters.AddWithValue("@vDOCFEE_GBMAX", ICDPkgBO.DOCFEE_GBMAX);
            cmd.Parameters.AddWithValue("@vDOCFEE_GCMIN", ICDPkgBO.DOCFEE_GCMIN);
            cmd.Parameters.AddWithValue("@vDOCFEE_GCMAX", ICDPkgBO.DOCFEE_GCMAX);
            cmd.Parameters.AddWithValue("@vDOCFEE_GDMIN", ICDPkgBO.DOCFEE_GDMIN);
            cmd.Parameters.AddWithValue("@vDOCFEE_GDMAX", ICDPkgBO.DOCFEE_GDMAX);
            cmd.Parameters.AddWithValue("@vNURSEFEE_MIN", ICDPkgBO.NURSEFEE_MIN);
            cmd.Parameters.AddWithValue("@vNURSEFEE_MAX", ICDPkgBO.NURSEFEE_MAX);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GAMIN", ICDPkgBO.NURSEFEE_GAMIN);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GAMAX", ICDPkgBO.NURSEFEE_GAMAX);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GBMIN", ICDPkgBO.NURSEFEE_GBMIN);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GBMAX", ICDPkgBO.NURSEFEE_GBMAX);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GCMIN", ICDPkgBO.NURSEFEE_GCMIN);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GCMAX", ICDPkgBO.NURSEFEE_GCMAX);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GDMIN", ICDPkgBO.NURSEFEE_GDMIN);
            cmd.Parameters.AddWithValue("@vNURSEFEE_GDMAX", ICDPkgBO.NURSEFEE_GDMAX);
            cmd.Parameters.AddWithValue("@vPHARMA_MIN", ICDPkgBO.PHARMA_MIN);
            cmd.Parameters.AddWithValue("@vPHARMA_MAX", ICDPkgBO.PHARMA_MAX);
            cmd.Parameters.AddWithValue("@vPHARMA_GAMIN", ICDPkgBO.PHARMA_GAMIN);
            cmd.Parameters.AddWithValue("@vPHARMA_GAMAX", ICDPkgBO.PHARMA_GAMAX);
            cmd.Parameters.AddWithValue("@vPHARMA_GBMIN", ICDPkgBO.PHARMA_GBMIN);
            cmd.Parameters.AddWithValue("@vPHARMA_GBMAX", ICDPkgBO.PHARMA_GBMAX);
            cmd.Parameters.AddWithValue("@vPHARMA_GCMIN", ICDPkgBO.PHARMA_GCMIN);
            cmd.Parameters.AddWithValue("@vPHARMA_GCMAX", ICDPkgBO.PHARMA_GCMAX);
            cmd.Parameters.AddWithValue("@vPHARMA_GDMIN", ICDPkgBO.PHARMA_GDMIN);
            cmd.Parameters.AddWithValue("@vPHARMA_GDMAX", ICDPkgBO.PHARMA_GDMAX);
            cmd.Parameters.AddWithValue("@vLAB_MIN", ICDPkgBO.LAB_MIN);
            cmd.Parameters.AddWithValue("@vLAB_MAX", ICDPkgBO.LAB_MAX);
            cmd.Parameters.AddWithValue("@vLAB_GAMIN", ICDPkgBO.LAB_GAMIN);
            cmd.Parameters.AddWithValue("@vLAB_GAMAX", ICDPkgBO.LAB_GAMAX);
            cmd.Parameters.AddWithValue("@vLAB_GBMIN", ICDPkgBO.LAB_GBMIN);
            cmd.Parameters.AddWithValue("@vLAB_GBMAX", ICDPkgBO.LAB_GBMAX);
            cmd.Parameters.AddWithValue("@vLAB_GCMIN", ICDPkgBO.LAB_GCMIN);
            cmd.Parameters.AddWithValue("@vLAB_GCMAX", ICDPkgBO.LAB_GCMAX);
            cmd.Parameters.AddWithValue("@vLAB_GDMIN", ICDPkgBO.LAB_GDMIN);
            cmd.Parameters.AddWithValue("@vLAB_GDMAX", ICDPkgBO.LAB_GDMAX);
            cmd.Parameters.AddWithValue("@vIMPLANT_MIN", ICDPkgBO.IMPLANT_MIN);
            cmd.Parameters.AddWithValue("@vIMPLANT_MAX", ICDPkgBO.IMPLANT_MAX);
            cmd.Parameters.AddWithValue("@vIMPLANT_GAMIN", ICDPkgBO.IMPLANT_GAMIN);
            cmd.Parameters.AddWithValue("@vIMPLANT_GAMAX", ICDPkgBO.IMPLANT_GAMAX);
            cmd.Parameters.AddWithValue("@vIMPLANT_GBMIN", ICDPkgBO.IMPLANT_GBMIN);
            cmd.Parameters.AddWithValue("@vIMPLANT_GBMAX", ICDPkgBO.IMPLANT_GBMAX);
            cmd.Parameters.AddWithValue("@vIMPLANT_GCMIN", ICDPkgBO.IMPLANT_GCMIN);
            cmd.Parameters.AddWithValue("@vIMPLANT_GCMAX", ICDPkgBO.IMPLANT_GCMAX);
            cmd.Parameters.AddWithValue("@vIMPLANT_GDMIN", ICDPkgBO.IMPLANT_GDMIN);
            cmd.Parameters.AddWithValue("@vIMPLANT_GDMAX", ICDPkgBO.IMPLANT_GDMAX);
            cmd.Parameters.AddWithValue("@vOT_MIN", ICDPkgBO.OT_MIN);
            cmd.Parameters.AddWithValue("@vOT_MAX", ICDPkgBO.OT_MAX);
            cmd.Parameters.AddWithValue("@vOT_GAMIN", ICDPkgBO.OT_GAMIN);
            cmd.Parameters.AddWithValue("@vOT_GAMAX", ICDPkgBO.OT_GAMAX);
            cmd.Parameters.AddWithValue("@vOT_GBMIN", ICDPkgBO.OT_GBMIN);
            cmd.Parameters.AddWithValue("@vOT_GBMAX", ICDPkgBO.OT_GBMAX);
            cmd.Parameters.AddWithValue("@vOT_GCMIN", ICDPkgBO.OT_GCMIN);
            cmd.Parameters.AddWithValue("@vOT_GCMAX", ICDPkgBO.OT_GCMAX);
            cmd.Parameters.AddWithValue("@vOT_GDMIN", ICDPkgBO.OT_GDMIN);
            cmd.Parameters.AddWithValue("@vOT_GDMAX", ICDPkgBO.OT_GDMAX);
            cmd.Parameters.AddWithValue("@vDIALYSIS_MIN", ICDPkgBO.DIALYSIS_MIN);
            cmd.Parameters.AddWithValue("@vDIALYSIS_MAX", ICDPkgBO.DIALYSIS_MAX);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GAMIN", ICDPkgBO.DIALYSIS_GAMIN);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GAMAX", ICDPkgBO.DIALYSIS_GAMAX);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GBMIN", ICDPkgBO.DIALYSIS_GBMIN);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GBMAX", ICDPkgBO.DIALYSIS_GBMAX);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GCMIN", ICDPkgBO.DIALYSIS_GCMIN);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GCMAX", ICDPkgBO.DIALYSIS_GCMAX);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GDMIN", ICDPkgBO.DIALYSIS_GDMIN);
            cmd.Parameters.AddWithValue("@vDIALYSIS_GDMAX", ICDPkgBO.DIALYSIS_GDMAX);
            cmd.Parameters.AddWithValue("@vGENDER", ICDPkgBO.GENDER);
            cmd.Parameters.AddWithValue("@vAGEGROUP", ICDPkgBO.AGEGROUP);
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

    public void CreateHospAffPayerCache(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        string sql = "";
        DataTable dt = null;
        try
        {
            sql = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN (SELECT TPACODE FROM AFFILIATION WHERE HOSPCODE=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vHOSPCODE", entitycode);
            ada = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            ada.Fill(dt);

            string cacheKey = entitycode + "_AFF";
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
            if (ada != null)
                ada.Dispose();
            if (dt != null)
                dt.Dispose();
        }
    }

    public DataTable FillSearchDetail(string searchstr, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        string type = "string";
        string condquery = "";
        try
        {
            if (searchstr.Length > 2)
            {
                condquery += " AND (( m.hospname) LIKE  '%'+?+'%' OR (m.LOC) LIKE  '%'+ ? +'%' )";
            }
            string sql = "SELECT p.payercode, m.hospcode , m.hospname,m.LOC, p.grade  FROM MASTERHOSPITAL m,PACKAGERATE_GRADE p WHERE p.providercode=m.hospcode AND p.payercode=? " + condquery + " order by m.hospname asc";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("searchkey", searchstr);
                cmd.Parameters.AddWithValue("searchkey", searchstr);
            }
            Agentdt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(Agentdt);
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
        return Agentdt;
    }

    public void CreateCategoryPackageRateCache(string payercode, string providercode, string category)
    {
        SqlDataAdapter oAdpt = null;
        SqlDataAdapter oAdpt1 = null;
        SqlDataAdapter data2 = null;
        DataTable oDt = null;
        DataTable oDt1 = null;
        DataTable oDt2 = null;
        DataTable oracleDT = null;
        SqlCommand Rate1Cmd = null;
        SqlCommand TemplateCmd = null;
        SqlCommand Rate2Cmd = null;
        DataRow oracleDR;
        SqlParameter package_cursor = null;

        try
        {
            string cachekey = payercode + providercode + category + "_PR";
            TemplateCmd = new SqlCommand("CATEGORY_PACKAGERATE_MANAGER$GetPackgeTemplate", conn2);
            TemplateCmd.CommandType = CommandType.StoredProcedure;
            TemplateCmd.Parameters.AddWithValue("@PayerCode_var", payercode);
            TemplateCmd.Parameters.AddWithValue("@Category", category);   //
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            TemplateCmd.Parameters.Add(package_cursor);
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);

            Rate1Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate1", conn2);
            Rate1Cmd.CommandType = CommandType.StoredProcedure;
            Rate1Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate1Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate1Cmd.Parameters.Add(package_cursor);
            oAdpt1 = new SqlDataAdapter(Rate1Cmd);
            oDt1 = new DataTable();
            oAdpt1.Fill(oDt1);

            Rate2Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate2", conn2);
            Rate2Cmd.CommandType = CommandType.StoredProcedure;
            Rate2Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate2Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate2Cmd.Parameters.Add(package_cursor);
            data2 = new SqlDataAdapter(Rate2Cmd);
            oDt2 = new DataTable();
            data2.Fill(oDt2);

            oracleDT = new DataTable();

            oracleDT.Columns.Add("procedure_description");
            oracleDT.Columns.Add("Rate_GeneralWard");
            oracleDT.Columns.Add("Rate_SemiPvt");
            oracleDT.Columns.Add("Rate_Pvt");
            oracleDT.Columns.Add("procedurecode");
            oracleDT.Columns.Add("IsCommiteApp");
            int count = 1000;

            foreach (DataRow dr in oDt.Rows)
            {
                oracleDR = oracleDT.NewRow();
                oracleDR[0] = dr[dr.Table.Columns[1]].ToString();
                oracleDR[4] = dr[dr.Table.Columns[0]].ToString();
                oracleDR[5] = dr[dr.Table.Columns[2]].ToString();

                if (count <= 1700)
                {
                    int j = 0;
                    foreach (DataRow row in oDt1.Rows)
                    {
                        j++;
                        for (int i = 0; i < oDt1.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[j] = row[row.Table.Columns[i].ColumnName].ToString();
                            }
                        }

                    }
                }
                else
                {
                    int k = 0;
                    foreach (DataRow row1 in oDt2.Rows)
                    {
                        k++;
                        for (int i = 0; i < oDt2.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row1.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[k] = row1[row1.Table.Columns[i].ColumnName].ToString();
                            }
                        }
                    }
                }
                oracleDT.Rows.Add(oracleDR);
                count++;
            }
            HttpRuntime.Cache.Insert(cachekey, oracleDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (oAdpt1 != null)
            {
                oAdpt1.Dispose();
            }
            if (data2 != null)
            {
                data2.Dispose();
            }
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (oDt1 != null)
            {
                oDt1.Dispose();
            }
            if (oDt2 != null)
            {
                oDt2.Dispose();
            }
            if (oracleDT != null)
            {
                oracleDT.Dispose();
            }
            if (Rate1Cmd != null)
            {
                Rate1Cmd.Dispose();
            }
            if (Rate2Cmd != null)
            {
                Rate2Cmd.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }



    #endregion

    #region TPAPREAUTH
    public bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            //string select_string = "SELECT PAYER,PROVIDER FROM PACKAGERATE_DATA1 where PAYER=? AND PROVIDER=?";
            string select_string = "SELECT PAYERCODE,PROVIDERCODE FROM PAYER_PROVIDER_PROCEDURE_AFFILIATION where PAYERCODE=@vPAYERCODE AND PROVIDERCODE=@vPROVIDERCODE";
            cmd = new SqlCommand(select_string, conn2);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", providercode);
            conn2.Open();
            odr = cmd.ExecuteReader();
            bool odrData = odr.Read();
            return odrData;
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            if (odr != null) odr.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }
    #endregion

    #region PACKAGE CATEGORY
    public string InsertPackageCategory(string categoryname, string entitycode, string createdby)
    {
        string msg = "";
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("USP_INSERT_CATEGORY", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CATEGORYNAME", categoryname);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@CREATEDBY", createdby);
            cmd.Parameters.Add("@MSG", OleDbType.VarChar, 100).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            msg = cmd.Parameters["@MSG"].Value.ToString();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return msg;
    }

    public DataTable FillPackageCategory(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            //sql = "SELECT * FROM  PACKAGESPECIALITYMASTER WHERE ENTITYCODE=?";
            sql = "SELECT * FROM  PaclageCategoryMaster WHERE ENTITYCODE=? order by CategoryName ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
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
    public DataTable FillPackageCategoryDayCareProcedure(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            
            
            sql = "select distinct(pkg_category) as pkg_name,pkg_category from PACKAGE_SPECIALITY with(nolock) where DAYCARE_PROCEDURE = 'Yes' and ENTITYCODE = ? order by pkg_category ASC";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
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
    public void UpdatePackageCategoryMaster(string categoryname, string entitycode, string createdby, string categoryId)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("UPDATE PaclageCategoryMaster SET CategoryName=?,EntityCode=?,CreatedBy=?,CreatedDate =GETDATE() WHERE CategoryId=?", conn);
            cmd.Parameters.AddWithValue("@CATEGORYNAME", categoryname);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@CREATEDBY", createdby);
            cmd.Parameters.AddWithValue("@categoryid", categoryId);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillPackageSpecialityCategory(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            //sql = "SELECT * FROM  PaclageCategoryMaster WHERE ENTITYCODE=?";
            sql = "SELECT * FROM  PACKAGESPECIALITYMASTER WHERE ENTITYCODE=? order by SPECIALITYNAME ASC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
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

    public string InsertPackageSpeciality(string specialityname, string entitycode, string createdby)
    {
        string msg = "";
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("USP_INSERT_PACKAGESPECIALITY", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SPECIALITYNAME", specialityname);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@CREATEDBY", createdby);
            cmd.Parameters.Add("@MSG", OleDbType.VarChar, 100).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            msg = cmd.Parameters["@MSG"].Value.ToString();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return msg;
    }

    public string UpdatePackageSpecialityMaster(string specialityname, string entitycode, string createdby, string subcategoryId)
    {
        OleDbCommand cmd = null;
        string msg = "";
        try
        {
            cmd = new OleDbCommand("USP_UPDATE_PACKAGESPECIALITY", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SPECIALITYNAME", specialityname);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@CREATEDBY", createdby);
            cmd.Parameters.AddWithValue("@SUBCATEGORYID", subcategoryId);
            cmd.Parameters.Add("@MSG", OleDbType.VarChar, 100).Direction = ParameterDirection.Output;
            conn.Open();
            cmd.ExecuteNonQuery();
            msg = cmd.Parameters["@MSG"].Value.ToString();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return msg;
    }

    public void CreateCategoryPackageRateCache(string payercode, string providercode,string category,string speciality)
    {
        SqlDataAdapter oAdpt = null;
        SqlDataAdapter oAdpt1 = null;
        SqlDataAdapter data2 = null;
        DataTable oDt = null;
        DataTable oDt1 = null;
        DataTable oDt2 = null;
        DataTable oracleDT = null;
        SqlCommand Rate1Cmd = null;
        SqlCommand TemplateCmd = null;
        SqlCommand Rate2Cmd = null;
        DataRow oracleDR;
        SqlParameter package_cursor = null;

        try
        {
            //string cachekey = payercode + providercode + "_PR";
            string cachekey = payercode + providercode + category + speciality + "_PR";
            TemplateCmd = new SqlCommand("PACKAGERATE_GetPackgeTemplate", conn2);
            TemplateCmd.CommandType = CommandType.StoredProcedure;
            TemplateCmd.Parameters.AddWithValue("@PayerCode_var", payercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            TemplateCmd.Parameters.Add(package_cursor);
            TemplateCmd.Parameters.AddWithValue("@CATEGORY", category);
            TemplateCmd.Parameters.AddWithValue("@SPECIALITY", speciality);
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);

            Rate1Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate1", conn2);
            Rate1Cmd.CommandType = CommandType.StoredProcedure;
            Rate1Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate1Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate1Cmd.Parameters.Add(package_cursor);
            oAdpt1 = new SqlDataAdapter(Rate1Cmd);
            oDt1 = new DataTable();
            oAdpt1.Fill(oDt1);

            Rate2Cmd = new SqlCommand("PACKAGERATE_MANAGER$GetPackgeRate2", conn2);
            Rate2Cmd.CommandType = CommandType.StoredProcedure;
            Rate2Cmd.Parameters.AddWithValue("@PayerCode", payercode);
            Rate2Cmd.Parameters.AddWithValue("@ProviderCode", providercode);
            package_cursor = new SqlParameter("@package_cursor", SqlDbType.VarChar);
            package_cursor.Direction = ParameterDirection.Output;
            package_cursor.Size = 8000;
            Rate2Cmd.Parameters.Add(package_cursor);
            data2 = new SqlDataAdapter(Rate2Cmd);
            oDt2 = new DataTable();
            data2.Fill(oDt2);

            oracleDT = new DataTable();

            oracleDT.Columns.Add("procedure_description");
            oracleDT.Columns.Add("Rate_GeneralWard");
            oracleDT.Columns.Add("Rate_SemiPvt");
            oracleDT.Columns.Add("Rate_Pvt");
            oracleDT.Columns.Add("procedurecode");
            int count = 1000;

            foreach (DataRow dr in oDt.Rows)
            {
                oracleDR = oracleDT.NewRow();
                oracleDR[0] = dr[dr.Table.Columns[1]].ToString();
                oracleDR[4] = dr[dr.Table.Columns[0]].ToString();

                if (count <= 1700)
                {
                    int j = 0;
                    foreach (DataRow row in oDt1.Rows)
                    {
                        j++;
                        for (int i = 0; i < oDt1.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[j] = row[row.Table.Columns[i].ColumnName].ToString();
                            }
                        }

                    }
                }
                else
                {
                    int k = 0;
                    foreach (DataRow row1 in oDt2.Rows)
                    {
                        k++;
                        for (int i = 0; i < oDt2.Columns.Count; i++)
                        {
                            if (dr[dr.Table.Columns[0]].ToString() == row1.Table.Columns[i].ColumnName.ToString())
                            {
                                oracleDR[k] = row1[row1.Table.Columns[i].ColumnName].ToString();
                            }
                        }
                    }
                }
                oracleDT.Rows.Add(oracleDR);
                count++;
            }
            HttpRuntime.Cache.Insert(cachekey, oracleDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (TemplateCmd != null)
            {
                TemplateCmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (oAdpt1 != null)
            {
                oAdpt1.Dispose();
            }
            if (data2 != null)
            {
                data2.Dispose();
            }
            if (oDt != null)
            {
                oDt.Dispose();
            }
            if (oDt1 != null)
            {
                oDt1.Dispose();
            }
            if (oDt2 != null)
            {
                oDt2.Dispose();
            }
            if (oracleDT != null)
            {
                oracleDT.Dispose();
            }
            if (Rate1Cmd != null)
            {
                Rate1Cmd.Dispose();
            }
            if (Rate2Cmd != null)
            {
                Rate2Cmd.Dispose();
            }
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }

    }
    #endregion

    #region Package Master

    public DataTable FillPayerProviderPackageRatesGrid(string payercode, string providercode, string packagegrade, string procedurename)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            //sql = "select pd.PROCEDURECODE,pd.PROCEDURE_DESCRIPTION,ppgv.GRADE_RATES from PACKAGEDESCRIPTION pd left outer join PAYER_PACKAGE_GRADE_VALUES ppgv on pd.PROCEDURECODE=ppgv.PROCEDURE_CODE and pd.PAYERCODE=ppgv.PAYERCODE where ppgv.PAYERCODE=? and ppgv.PROCEDURE_GRADE=? order by pd.PROCEDURECODE asc";
            //sql = "select pd.PROCEDURECODE,pd.PROCEDURE_DESCRIPTION,ppgv.GRADE_RATES,ps.PKG_CATEGORY from PACKAGEDESCRIPTION pd left outer join PACKAGE_SPECIALITY ps on pd.PAYERCODE=ps.ENTITYCODE and pd.PROCEDURECODE=ps.PROCEDUREID and pd.PROCEDURE_DESCRIPTION=ps.PROCEDURECODE left outer join PAYER_PACKAGE_GRADE_VALUES ppgv on pd.PROCEDURECODE=ppgv.PROCEDURE_CODE and pd.PAYERCODE=ppgv.PAYERCODE where ppgv.PAYERCODE=? and ppgv.PROCEDURE_GRADE=? and ps.PKG_CATEGORY in (select PKG_CATEGORY from Payer_Provider_category ppc where  ppc.PAYERCODE=? and ppc.PROVIDERCODE = ? and ppc.PROCEDURE_GRADE = ?) order by ps.PKG_CATEGORY asc";
            sql = "select * from (select pd.PROCEDURECODE,pd.PROCEDURE_DESCRIPTION,isnull(pa.GRADE_RATES,ppgv.GRADE_RATES) GRADE_RATES,ps.PKG_CATEGORY,CASE when pa.GRADE_RATES  >0 then 'Yes' else 'No' end Available,GOVTPROC from PACKAGEDESCRIPTION pd left outer join PACKAGE_SPECIALITY ps on pd.PAYERCODE=ps.ENTITYCODE and pd.PROCEDURECODE=ps.PROCEDUREID and pd.PROCEDURE_DESCRIPTION=ps.PROCEDURECODE left outer join PAYER_PACKAGE_GRADE_VALUES ppgv on pd.PROCEDURECODE=ppgv.PROCEDURE_CODE and pd.PAYERCODE=ppgv.PAYERCODE left outer join PAYER_PROVIDER_PROCEDURE_AFFILIATION pa on pa.PAYERCODE=ppgv.PAYERCODE and pa.PROVIDER_GRADE=ppgv.PROCEDURE_GRADE and pa.PROCEDURECODE=ppgv.PROCEDURE_CODE and pa.PROVIDERCODE=? where ppgv.PAYERCODE=? and ppgv.PROCEDURE_GRADE=? and ps.PKG_CATEGORY in (select PKG_CATEGORY from Payer_Provider_category ppc where  ppc.PAYERCODE=? and ppc.PROVIDERCODE = ? and ppc.PROCEDURE_GRADE = ?) and (pd.PROCEDURE_DESCRIPTION like ? or pa.GRADE_RATES is not null) ) x " +
                " where (Available ='Yes' or " +
                " (Available ='No' and (" +
			    " ((select OWNERTYPE from MASTERHOSPITAL where HOSPCODE=?)='Government') " +
                " or ((select isnull(OWNERTYPE,'') from MASTERHOSPITAL where HOSPCODE=?)<>'Government' and x.GOVTPROC<>'Yes') " +
                " ))) order by x.Available desc, x.PKG_CATEGORY asc";
			cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("hPROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("vPROCEDURE_GRADE", packagegrade);
            cmd.Parameters.AddWithValue("vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("vPROCEDURE_GRADE", packagegrade);
            cmd.Parameters.AddWithValue("vPROCEDURE_NAME", procedurename + "%");
            cmd.Parameters.AddWithValue("vHospCode", providercode);
            cmd.Parameters.AddWithValue("vHospCode1", providercode);
            cmd.CommandTimeout = 1000;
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

    public void SavePayerProviderPackageRatesAff(DataTable dtRates, string payercode, string providercode, string packagegrade, string userid)
    {
        SqlCommand cmd = null;
        try
        {
            //cmd = new SqlCommand("USP_PAYERPROVIDER_PACKAGE_AFF", conn2);
            cmd = new SqlCommand("USP_PAYERPROVIDER_PACKAGE_AFF_NEW", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@PACKAGERATE_DEATAILS", SqlDbType.Structured);
            param.Value = dtRates;
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@PACKAGEGRADE", packagegrade);
            cmd.Parameters.AddWithValue("@USERID", userid);
            conn2.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }

    public DataTable FillPayerProviderPackageRatesAffiliation(string payercode, string packagegrade, string providercode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select PROCEDURECODE,GRADE_RATES from PAYER_PROVIDER_PROCEDURE_AFFILIATION where PAYERCODE=@vPAYERCODE and PROVIDERCODE=@vPROVIDERCODE and PROVIDER_GRADE=@vPROCEDURE_GRADE order by PROCEDURECODE asc";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@vPROCEDURE_GRADE", packagegrade);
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public void UpdatePayerProviderPackageRate(string PAYERCODE,string PROVIDERCODE,string PROCEDURECODE,string PROVIDER_GRADE,string GRADE_RATES,string userid)
    {
        string upadtequery = "";
        string auditrialquery = "";
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            upadtequery = "update PAYER_PROVIDER_PROCEDURE_AFFILIATION set GRADE_RATES=? where PAYERCODE=? and PROVIDERCODE=? and PROCEDURECODE=? and PROVIDER_GRADE=?";
            
            cmd = new OleDbCommand(upadtequery, conn);
            
            cmd.Parameters.AddWithValue("@vGRADE_RATES", GRADE_RATES);
            cmd.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", PROVIDERCODE);
            cmd.Parameters.AddWithValue("@vPROCEDURECODE", PROCEDURECODE);
            cmd.Parameters.AddWithValue("@vPROVIDER_GRADE", PROVIDER_GRADE);

            conn.Open();
            cmd.ExecuteNonQuery();

            auditrialquery = @"INSERT INTO PAYER_PROVIDER_PROCEDURE_AFFILIATION_AUDITRIAL(HID,PAYERCODE,PROVIDERCODE,PROCEDURECODE,PROVIDER_GRADE
                              ,GRADE_RATES,CREATEDBY,CREATEDON) values((SELECT ISNULL(MAX(CAST(HID as integer))+1,'1') FROM PAYER_PROVIDER_PROCEDURE_AFFILIATION_AUDITRIAL WHERE  PAYERCODE=? AND PROVIDERCODE=?	AND  PROCEDURECODE=? AND PROVIDER_GRADE=?) ,?,?,?,?,?,?,SYSDATETIME())";

            cmd1 = new OleDbCommand(auditrialquery, conn);

            cmd1.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            cmd1.Parameters.AddWithValue("@vPROVIDERCODE", PROVIDERCODE);
            cmd1.Parameters.AddWithValue("@vPROCEDURECODE", PROCEDURECODE);
            cmd1.Parameters.AddWithValue("@vPROVIDER_GRADE", PROVIDER_GRADE);
            cmd1.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            cmd1.Parameters.AddWithValue("@vPROVIDERCODE", PROVIDERCODE);
            cmd1.Parameters.AddWithValue("@vPROCEDURECODE", PROCEDURECODE);
            cmd1.Parameters.AddWithValue("@vPROVIDER_GRADE", PROVIDER_GRADE);
            cmd1.Parameters.AddWithValue("@vGRADE_RATES", GRADE_RATES);
            cmd1.Parameters.AddWithValue("@vCREATEDBY", userid);

            
            cmd1.ExecuteNonQuery();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd1.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillPackageRatesAuditrial(string PAYERCODE, string PROVIDERCODE, string PROCEDURECODE, string PROVIDER_GRADE)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select *,(CONVERT(varchar,CREATEDON,103)+' '+ RIGHT(convert(varchar, CREATEDON,100),7))CREATEDON1,b.PROCEDURE_DESCRIPTION from PAYER_PROVIDER_PROCEDURE_AFFILIATION_AUDITRIAL a inner join PACKAGEDESCRIPTION b on a.PAYERCODE=b.PAYERCODE and a.PROCEDURECODE=b.PROCEDURECODE where a.PAYERCODE=? and PROVIDERCODE=? and PROVIDER_GRADE=? and a.PROCEDURECODE=? order by CREATEDON asc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", PROVIDERCODE);
            cmd.Parameters.AddWithValue("vPROCEDURE_GRADE", PROVIDER_GRADE);
            cmd.Parameters.AddWithValue("vPROCEDURECODE", PROCEDURECODE);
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

    public DataTable FillPackageRateAuditTrial(string PAYERCODE, string PROVIDERCODE, string PROCEDURECODE)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select a.PAYERCODE,a.PROVIDERCODE, h.HOSPNAME, a.PROVIDER_GRADE, a.PROCEDURECODE,b.PROCEDURE_DESCRIPTION,a.GRADE_RATES,a.CREATEDBY,a.CREATEDON,(CONVERT(varchar,CREATEDON,103)+' '+ RIGHT(convert(varchar, CREATEDON,100),7))CREATEDON1 from PAYER_PROVIDER_PROCEDURE_AFFILIATION_AUDITRIAL a inner join PACKAGEDESCRIPTION b on a.PAYERCODE=b.PAYERCODE and a.PROCEDURECODE=b.PROCEDURECODE inner join (select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=?)) h on h.HOSPCODE=a.PROVIDERCODE where a.PAYERCODE=? ";
            if (!String.IsNullOrEmpty(PROVIDERCODE)) sql += " and a.PROVIDERCODE=?";
            if (!String.IsNullOrEmpty(PROCEDURECODE)) sql += " and a.PROCEDURECODE=?";
            sql += " order by h.HOSPNAME,a.PROCEDURECODE,b.PROCEDURE_DESCRIPTION, CREATEDON desc";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("vPAYERCODE", PAYERCODE);

            if (!String.IsNullOrEmpty(PROVIDERCODE)) cmd.Parameters.AddWithValue("vPROVIDERCODE", PROVIDERCODE);
            if (!String.IsNullOrEmpty(PROCEDURECODE)) cmd.Parameters.AddWithValue("vPROCEDURECODE", PROCEDURECODE);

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

    public void RemovePayerProviderPackage(string payer, string provider,string grade)
    {
        OleDbCommand DelCmd1 = null;
        OleDbCommand DelCmd3 = null;
        OleDbCommand DelCmd2 = null;
        string delquery1 = "";
        string delquery3 = "";
        string delquery2 = "";
        try
        {
            //delquery1 = "DELETE FROM PAYER_PROVIDER_PROCEDURE_AFFILIATION WHERE PAYERCODE=? AND PROVIDERCODE=? and PROVIDER_GRADE=?";
            //delquery3 = "DELETE FROM PACKAGERATE_GRADE WHERE PAYERCODE=? AND PROVIDERCODE=? and GRADE=?";
            delquery1 = "DELETE FROM PAYER_PROVIDER_PROCEDURE_AFFILIATION WHERE PAYERCODE=? AND PROVIDERCODE=? ";
            delquery3 = "DELETE FROM PACKAGERATE_GRADE WHERE PAYERCODE=? AND PROVIDERCODE=? ";
            delquery2 = "DELETE FROM Payer_Provider_category where PAYERCODE=? and PROVIDERCODE=?";

            DelCmd1 = new OleDbCommand(delquery1, conn);
            DelCmd3 = new OleDbCommand(delquery3, conn);
            DelCmd2 = new OleDbCommand(delquery2, conn);

            DelCmd1.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd1.Parameters.AddWithValue("PROVIDERCODE", provider);
            //DelCmd1.Parameters.Add("PROVIDER_GRADE", grade);

            DelCmd3.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd3.Parameters.AddWithValue("PROVIDERCODE", provider);
            //DelCmd3.Parameters.Add("GRADE", grade);

            DelCmd2.Parameters.AddWithValue("PAYERCODE", payer);
            DelCmd2.Parameters.AddWithValue("PROVIDERCODE", provider);

            conn.Open();
            DelCmd1.ExecuteNonQuery();
            DelCmd3.ExecuteNonQuery();
            DelCmd2.ExecuteNonQuery();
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
            if (DelCmd1 != null)
            {
                DelCmd1.Dispose();
            }
            if (DelCmd3 != null)
            {
                DelCmd3.Dispose();
            }
        }
    }

    public void FillProviderPackageRates(string payercode, string provider, string grade)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        string sql = "";
        string cachekey = payercode + provider + grade + "_PR";
        try
        {
            //Start:  Commented By Raj on 29-4-13: For Adding Category
            //sql = "select b.PROCEDURECODE,b.PROCEDURE_DESCRIPTION,a.GRADE_RATES,a.PROVIDER_GRADE from PAYER_PROVIDER_PROCEDURE_AFFILIATION a inner join PACKAGEDESCRIPTION b on a.PAYERCODE=b.PAYERCODE and a.PROCEDURECODE=b.PROCEDURECODE where a.PAYERCODE=? and a.PROVIDERCODE=? and a.PROVIDER_GRADE=? order by a.PROCEDURECODE asc";
            //New query
            sql = @"select PS.PKG_CATEGORY,b.PROCEDURECODE,b.PROCEDURE_DESCRIPTION,a.GRADE_RATES,a.PROVIDER_GRADE
                    from PAYER_PROVIDER_PROCEDURE_AFFILIATION a with (nolock) inner join PACKAGEDESCRIPTION b with (nolock)
                    on a.PAYERCODE=b.PAYERCODE and a.PROCEDURECODE=b.PROCEDURECODE
                    inner Join PACKAGE_SPECIALITY PS with (nolock) on PS.ENTITYCODE = a.PAYERCODE and PS.PROCEDUREID=a.PROCEDURECODE
                    where a.PAYERCODE=@PAYERCODE and a.PROVIDERCODE=@PROVIDERCODE and a.PROVIDER_GRADE=@PROVIDER_GRADE order by PS.PKG_CATEGORY asc";
            //End
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", provider);
            cmd.Parameters.AddWithValue("@PROVIDER_GRADE", grade);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        //return dt;
    }

    public string GetProviderPackageGrade(string payercode, string providercode)
    {
        SqlCommand cmd = null;
        string str = "";
        try
        {
            string Qry = "select GRADE from PACKAGERATE_GRADE where PAYERCODE=@vPAYERCODE and PROVIDERCODE=@vPROVIDERCODE ";
            cmd = new SqlCommand(Qry, conn2);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", providercode);
            conn2.Open();
            str = (string)cmd.ExecuteScalar();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return str;
    }

    public void CreateCategoryPackageRateCache_New(string payercode, string providercode, string packagegrade)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        //string PolicyId ="";
        //if(payercode == "T_18193")
        //{
        //    PolicyId = "116935";
        //}
        //else if(payercode == "T_19671")
        //{
        //    PolicyId = "117670"; 
        //}
        string sql = "";
        string cachekey = payercode + providercode + "_PR";
        try
        {
            //sql = " SELECT distinct PACKAGEDESCRIPTION.PROCEDURECODE , PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION,ppa.GRADE_RATES , isnull(pb.IsCommtAppReq,0)IsCommiteApp FROM dbo.PACKAGEDESCRIPTION  Left Outer Join PayerPackageBuffer pb On (PACKAGEDESCRIPTION.PROCEDURECODE=pb.ProcedureCode And PACKAGEDESCRIPTION.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=? ) left outer join PAYER_PROVIDER_PROCEDURE_AFFILIATION ppa on (ppa.PAYERCODE=PACKAGEDESCRIPTION.PAYERCODE and ppa.PROCEDURECODE= PACKAGEDESCRIPTION.PROCEDURECODE) left outer join PACKAGE_SPECIALITY on PACKAGE_SPECIALITY.PROCEDURECODE= PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION Where PACKAGEDESCRIPTION.PAYERCODE=? and PACKAGE_SPECIALITY.PKG_CATEGORY=? and ppa.PROVIDERCODE=? and ppa.PROVIDER_GRADE=? ORDER BY PACKAGEDESCRIPTION.PROCEDURECODE ASC";
            //sql = "SELECT distinct PACKAGEDESCRIPTION.PROCEDURECODE , PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION,ppa.GRADE_RATES , isnull(pb.IsCommtAppReq,0)IsCommiteApp FROM dbo.PACKAGEDESCRIPTION  Left Outer Join PayerPackageBuffer pb On (PACKAGEDESCRIPTION.PROCEDURECODE=pb.ProcedureCode And PACKAGEDESCRIPTION.PAYERCODE=pb.EntityCode And isEnabled=1 And PolicyId=(select top 1 SCHEMEID from PAYER_HEALTHSCHEME where ENTITYCODE=PACKAGEDESCRIPTION.PAYERCODE order by TODATE desc) ) left outer join PAYER_PROVIDER_PROCEDURE_AFFILIATION ppa on (ppa.PAYERCODE=PACKAGEDESCRIPTION.PAYERCODE and ppa.PROCEDURECODE= PACKAGEDESCRIPTION.PROCEDURECODE) Where PACKAGEDESCRIPTION.PAYERCODE=@PAYERCODE and ppa.PROVIDERCODE=@PROVIDERCODE and ppa.PROVIDER_GRADE=@PROVIDER_GRADE ORDER BY PACKAGEDESCRIPTION.PROCEDURECODE ASC";

            cmd = new SqlCommand("USP_GET_PACKAGE", conn2);
            cmd.CommandType = CommandType.StoredProcedure;   
            //cmd = new SqlCommand(sql, conn2);
            //cmd.Parameters.AddWithValue("PolicyId", PolicyId);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            //cmd.Parameters.AddWithValue("PKG_CATEGORY", category);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@PROVIDER_GRADE", packagegrade);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        //return dt;
    }

    public DataTable FillSpeciality(string entitycode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select distinct PKG_CATEGORY  from PACKAGE_SPECIALITY where EntityCode=@vEntityCode order by PKG_CATEGORY asc";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }

    public void SavePayerProviderCategory(DataTable categorydt, string payercode, string providercode, string grade)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_PAYERPROVIDER_CATEGORYS", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@CATEGORYS", SqlDbType.Structured);
            param.Value = categorydt;
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@PACKAGEGRADE", grade);
            conn2.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }

    public DataTable FillPayerPackageCategory(string payercode, string providercode, string packagegrade)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        string sql = "";
        try
        {
            sql = "select PKG_CATEGORY from Payer_Provider_category where  PAYERCODE=@vPAYERCODE and PROVIDERCODE =@vPROVIDERCODE and PROCEDURE_GRADE =@vPROCEDURE_GRADE order by PKG_CATEGORY asc";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@vPROCEDURE_GRADE", packagegrade);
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return dt;
    }


    public string isExistingProviderGrade(string PAYERCODE, string PROVIDERCODE)
    {
        string result = string.Empty;
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            string sql = "SELECT GRADE FROM PACKAGERATE_GRADE where PAYERCODE=@vPAYERCODE and PROVIDERCODE=@vPROVIDERCODE";
            cmd = new SqlCommand(sql, conn2);
            cmd.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@vPROVIDERCODE", PROVIDERCODE);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count>0)
            {
                result = dt.Rows[0]["GRADE"].ToString();
            }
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
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
        return result;
    }

    public void ProviderGradeChange(string userid, string PAYERCODE, string PROVIDERCODE, string PROVIDER_GRADE_TO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_PROVIDER_PACKAGE_GRADE_CHANGE", conn2);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@PAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", PROVIDERCODE);
            cmd.Parameters.AddWithValue("@PACKAGEGRADE_TO", PROVIDER_GRADE_TO);
            conn2.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn2.State != ConnectionState.Closed)
            {
                conn2.Close();
            }
        }
    }
    #endregion
}
