using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Web;

public class OPPackageDAL
{

    #region PRIVATE FIELDS

    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    public static SqlConnection conn2 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    HelperUI objHelperUI = new HelperUI();

    #endregion

    #region CONSTRUCTOR

    public OPPackageDAL()
	{
		//
		// TODO: Add constructor logic here
        //
    }

    #endregion

    #region PackageRate Update Management

    public void DeleteExistingTemplate(string PayerCode)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "DELETE FROM OP_PACKAGEDESCRIPTION WHERE PAYER_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@vPAYER_CODE", PayerCode);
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

    public void InsertExcelTemplate(string excelFileLocation, string PayerCode, string userid)
    {
        OleDbDataAdapter dataAdapter = null;
        DataTable ExcelTemplateDt = null;
        DataTable odt = null;
        OleDbDataAdapter odataadapter = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        OleDbCommandBuilder cmdBuilder;
        int proc_code_count = 1000;
        string sql ="";
        try
        {
            odt = new DataTable();
            //sql = "select * from OP_PACKAGEDESCRIPTION";
            sql = "select * from OP_PACKAGEDESCRIPTION where 1 = 2";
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

                    odr["PAYER_CODE"] = PayerCode;
                    odr["PROCEDURE_CODE"] = "D" + proc_code_count.ToString();
                    odr["PROCEDURE_DESCRIPTION"] = dr[columnname];
                    odt.Rows.Add(odr);
                    proc_code_count++;
                }
            }
            conn.Open();
            cmdBuilder = new OleDbCommandBuilder(odataadapter);
            odataadapter.UpdateCommand = cmdBuilder.GetUpdateCommand();
            odataadapter.Update(odt);
            
            //conn.Open();
            cmd2 = new OleDbCommand("USP_OP_PACKAGEDESCRIPTION_AUDITRAIL", conn);
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@vPAYER_CODE", PayerCode);
            cmd2.Parameters.AddWithValue("@vUPDATEDBY", userid);
            cmd2.ExecuteNonQuery();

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
            if (cmd2 != null)
            {
                cmd2.Dispose();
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
        OleDbCommand cmd = null;
        string strsql = "";
        string strsql1 = "";
        OleDbDataReader odr = null;
        try
        {
            string sql = "SELECT DISTINCT PAYER_CODE FROM OP_PACKAGEDESCRIPTION WHERE PAYER_CODE=?";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPAYER_CODE", payercode);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            odr.Close();
        }
        return result;
    }

    public DataTable GetUploadedExcelSheetInfo(string payercode)
    {
        OleDbCommand TemplateCmd = null;
        OleDbDataAdapter oAdpt = null;
        DataTable oDt = null;
        try
        {
            oDt = new DataTable();
            //string sql = "SELECT pd.PROCEDURE_CODE, PD.PROCEDURE_DESCRIPTION,PDA.UPDATEDBY CreatedBy,CONVERT(VARCHAR,PDA.UPDATEDON,103) +' '+ RIGHT(CONVERT(VARCHAR,PDA.UPDATEDON,100),7) CreatedOn  FROM OP_PACKAGEDESCRIPTION PD left outer join OP_PACKAGEDESCRIPTION_AUDITRAIL PDA on PD.PAYER_CODE=PDA.PAYER_CODE and PDA.HID=(select MAX(hid) from OP_PACKAGEDESCRIPTION_AUDITRAIL OPD where OPD.PAYER_CODE=?) and PD.PROCEDURE_CODE=PDA.PROCEDURE_CODE and PD.PROCEDURE_DESCRIPTION=PDA.PROCEDURE_DESCRIPTION  WHERE pd.PAYER_CODE = ?  ORDER BY pd.PROCEDURE_CODE ASC";
            string sql = "SELECT pd.PROCEDURE_CODE, PD.PROCEDURE_DESCRIPTION,PDA.UPDATEDBY ,CONVERT(VARCHAR,PDA.UPDATEDON,103) +' '+ RIGHT(CONVERT(VARCHAR,PDA.UPDATEDON,100),7) UPDATEDON  FROM OP_PACKAGEDESCRIPTION PD left outer join OP_PACKAGEDESCRIPTION_AUDITRAIL PDA on PD.PAYER_CODE=PDA.PAYER_CODE and PDA.HID=(select MAX(hid) from OP_PACKAGEDESCRIPTION_AUDITRAIL OPD where OPD.PAYER_CODE=?) and PD.PROCEDURE_CODE=PDA.PROCEDURE_CODE and PD.PROCEDURE_DESCRIPTION=PDA.PROCEDURE_DESCRIPTION  WHERE pd.PAYER_CODE = ?  ORDER BY pd.PROCEDURE_CODE ASC";
            TemplateCmd = new OleDbCommand(sql, conn);
            TemplateCmd.Parameters.AddWithValue("@PAYER_CODE", payercode);
            TemplateCmd.Parameters.AddWithValue("@PAYER_CODE", payercode);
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

    public DataTable GetIsTemplateUpload(string PayerCode)
    {
        OleDbCommand TemplateCmd = null;
        OleDbDataAdapter oAdpt = null;
        DataTable oDt = null;
        string sql = "";
        try
        {
            oDt = new DataTable();
            sql = "SELECT PROCEDURE_CODE,PROCEDURE_DESCRIPTION FROM OP_PACKAGEDESCRIPTION WHERE PAYER_CODE=? ORDER BY PROCEDURE_CODE ASC";
            TemplateCmd = new OleDbCommand(sql, conn);
            TemplateCmd.Parameters.AddWithValue("@PAYER_CODE", PayerCode);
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

    public double GetPackageAlreadyUpload(string payercode, string providercode)
    {
        double result = 0;
        string selectquery = "SELECT PAYER_CODE PROVIDERCODE FROM OP_PACKAGERATE_GRADE WHERE PAYER_CODE='" + payercode + "' AND PROVIDER_CODE='" + providercode + "'";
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
            odr.Close();
        }
        return result;
    }

    public void InsertPackageData(string excelFileLocation, string payercode, string providercode, string Grade, string userid)
    {
        OleDbDataAdapter dataAdapter = null;
        DataTable ExcelTemplateDt = null;
        DataTable odt = null;
        OleDbDataAdapter odataadapter = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        OleDbCommandBuilder cmdBuilder;
        OleDbCommand GradeCmd = null;
        int proc_code_count = 1000;
        string sql ="";
        string gradequery = "";
        try
        {
            odt = new DataTable();
            sql = "select * from OP_PACKAGERATE_DATA where 1 = 2";
            cmd = new OleDbCommand(sql, conn);
            odataadapter = new OleDbDataAdapter(cmd);
            odataadapter.Fill(odt);
            odt.Rows.Clear();
            objHelperUI = new HelperUI();
            ExcelTemplateDt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
            string columnname1 = "";
            string columnname2 = "";
            string columnname3 = "";
            string columnname4 = "";
            DataRow odr;
            foreach (DataRow dr in ExcelTemplateDt.Rows)
            {
                odr = odt.NewRow();
                if (dr[dr.Table.Columns[1]].ToString().Trim().Length > 0)
                {
                    columnname1 = dr.Table.Columns[1].ColumnName.ToString();
                    columnname2 = dr.Table.Columns[2].ColumnName.ToString();
                    columnname3 = dr.Table.Columns[3].ColumnName.ToString();
                    columnname4 = dr.Table.Columns[4].ColumnName.ToString();

                    odr["PAYER_CODE"] = payercode;
                    odr["PROVIDER_CODE"] = providercode;
                    odr["PROCEDURE_CODE"] = "D" + proc_code_count.ToString();
                    odr["ROOM1_RATE"] = dr[columnname2];
                    odr["ROOM2_RATE"] = dr[columnname3];
                    odr["ROOM3_RATE"] = dr[columnname4];
                    odt.Rows.Add(odr);
                    proc_code_count++;
                }
            }
            conn.Open();
            cmdBuilder = new OleDbCommandBuilder(odataadapter);
            odataadapter.UpdateCommand = cmdBuilder.GetUpdateCommand();
            odataadapter.Update(odt);


            gradequery = "INSERT INTO OP_PACKAGERATE_GRADE(PAYER_CODE,PROVIDER_CODE,GRADE) VALUES(?,?,?)";
            GradeCmd = new OleDbCommand(gradequery, conn);
            
            GradeCmd.Parameters.AddWithValue("@PAYER_CODE", payercode);
            GradeCmd.Parameters.AddWithValue("@PAYER_CODE", providercode);
            GradeCmd.Parameters.AddWithValue("@GRADE", Grade);
            GradeCmd.ExecuteNonQuery();

            cmd2 = new OleDbCommand("USP_OP_PACKAGERATE_DATA_AUDITRAIL", conn);
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@vPAYER_CODE", payercode);
            cmd2.Parameters.AddWithValue("@vPROVIDER_CODE", providercode);
            cmd2.Parameters.AddWithValue("@vUPDATEDBY", userid);
            cmd2.ExecuteNonQuery();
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
            if (GradeCmd != null)
            {
                GradeCmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void CreatePackageRateCache(string payercode, string providercode)
    {
        SqlCommand Cmd = null;
        SqlDataAdapter oAdpt = null;
        DataTable oDt = null;
        string sql = "";

        try
        {
            string cachekey = payercode + providercode + "_OP_PR";
            oDt = new DataTable();
            //sql = "select pd.PROCEDURE_DESCRIPTION procedure_description,prd.ROOM1_RATE Rate_GeneralWard,prd.ROOM2_RATE Rate_SemiPvt,prd.ROOM3_RATE Rate_Pvt,prd.PROCEDURE_CODE from  OP_PACKAGERATE_DATA prd , OP_PACKAGEDESCRIPTION pd where pd.PROCEDURE_CODE=prd.PROCEDURE_CODE and pd.PAYER_CODE=prd.PAYER_CODE and prd.PAYER_CODE=? and prd.PROVIDER_CODE=? order by prd.PROCEDURE_CODE ASC";
            sql = "select distinct pd.PROCEDURE_DESCRIPTION procedure_description,prd.ROOM1_RATE Rate_GeneralWard,prd.ROOM2_RATE Rate_SemiPvt,prd.ROOM3_RATE Rate_Pvt,prd.PROCEDURE_CODE,prda.UPDATEDBY,CONVERT(VARCHAR,prda.UPDATEDON,103) +' '+ RIGHT(CONVERT(VARCHAR,prda.UPDATEDON,100),7) UPDATEDON,pd.flag from  OP_PACKAGERATE_DATA prd inner join OP_PACKAGEDESCRIPTION pd on prd.PAYER_CODE=pd.PAYER_CODE and prd.PROCEDURE_CODE=pd.PROCEDURE_CODE inner join OP_PACKAGERATE_DATA_AUDITRAIL prda on prd.PAYER_CODE=prda.PAYER_CODE and prd.PROVIDER_CODE=prda.PROVIDER_CODE and prd.PROCEDURE_CODE=prda.PROCEDURE_CODE and prda.HID=(select MAX(hid) from OP_PACKAGERATE_DATA_AUDITRAIL prda where prda.PAYER_CODE=@PAYER_CODE AND prda.PROVIDER_CODE=@PROVIDER_CODE and prd.PROCEDURE_CODE=prda.PROCEDURE_CODE) where prd.PAYER_CODE=@PAYER_CODE1 and prd.PROVIDER_CODE=@PROVIDER_CODE1  and flag = 'K' order by prd.PROCEDURE_CODE ASC";
            Cmd = new SqlCommand(sql, conn1);
            Cmd.Parameters.AddWithValue("@PAYER_CODE", payercode);
            Cmd.Parameters.AddWithValue("@PROVIDER_CODE", providercode);
            Cmd.Parameters.AddWithValue("@PAYER_CODE1", payercode);
            Cmd.Parameters.AddWithValue("@PROVIDER_CODE1", providercode);
            oAdpt = new SqlDataAdapter(Cmd);
            oAdpt.Fill(oDt);
            if (oDt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, oDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (oAdpt != null)
            {
                oAdpt.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable ShowProviderInfo(string entitycode, string hospName)
    {
        DataTable oDt = null;
        OleDbDataAdapter oAdpt = null;
        OleDbCommand cmd = null;
        string selectQuery = null;
        try
        {
            //selectQuery = "select p.PAYER_CODE, m.DCLABCODE ,m.DCLABNAME,m.LOC,p.GRADE from MASTERDCLAB m, OP_PACKAGERATE_GRADE p WHERE p.PROVIDER_CODE=m.DCLABCODE AND p.PAYER_CODE=? order by m.DCLABNAME asc";
            selectQuery = "select p.PAYER_CODE, m.HOSPCODE DCLABCODE , m.HOSPNAME DCLABNAME,m.LOC,p.GRADE from MASTERHOSPITAL m, OP_PACKAGERATE_GRADE p WHERE p.PROVIDER_CODE=m.HOSPCODE AND p.PAYER_CODE=? and m.HOSPNAME like ? order by DCLABNAME asc";  // 05.02.2013 santhosh
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("vDCLABNAME", entitycode);
            cmd.Parameters.AddWithValue("vHOSPNAME", hospName + "%");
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

    public void RemovePackage(string payer, string provider, string userid)
    {
        OleDbCommand DelCmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand DelCmd3 = null;
        string delquery1 = "";
        string delquery2 = "";
        string delquery3 = "";
        try
        {
            cmd2 = new OleDbCommand("USP_OP_PACKAGERATE_DATA_AUDITRAIL", conn);
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@vPAYER_CODE", payer);
            cmd2.Parameters.AddWithValue("@vPROVIDER_CODE", provider);
            cmd2.Parameters.AddWithValue("@vUPDATEDBY", userid);
            

            delquery1 = "delete from OP_PACKAGERATE_DATA where PAYER_CODE=? AND PROVIDER_CODE=?";
            delquery3 = "delete from OP_PACKAGERATE_GRADE where PAYER_CODE=? AND PROVIDER_CODE=?";
            DelCmd1 = new OleDbCommand(delquery1, conn);
            DelCmd3 = new OleDbCommand(delquery3, conn);
            DelCmd1.Parameters.AddWithValue("PAYER_CODE", payer);
            DelCmd1.Parameters.AddWithValue("PROVIDER_CODE", provider);
            DelCmd3.Parameters.AddWithValue("PAYER_CODE", payer);
            DelCmd3.Parameters.AddWithValue("PROVIDER_CODE", provider);
            conn.Open();
            cmd2.ExecuteNonQuery();
            DelCmd1.ExecuteNonQuery();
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
            if (cmd2 != null)
            {
                cmd2.Dispose();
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
            string sql = "UPDATE OP_PACKAGERATE_GRADE set GRADE=? where PAYER_CODE=? and PROVIDER_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vGRADE", Grade);
            cmd.Parameters.AddWithValue("vPAYER_CODE", payercode);
            cmd.Parameters.AddWithValue("vPROVIDER_CODE", providercode);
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

    public void InsertTPAPackageData(string excelFileLocation, string payercode, string providercode, string userid)
    {
        OleDbCommand delcmd1 = null;
        OleDbDataAdapter dataAdapter = null;
        DataTable ExcelTemplateDt = null;
        DataTable odt = null;
        OleDbDataAdapter odataadapter = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        OleDbCommandBuilder cmdBuilder;
        OleDbCommand GradeCmd = null;
        int proc_code_count = 1000;
        string sql = "";
        try
        {
            string Delete_string = "DELETE FROM OP_PACKAGERATE_DATA where PAYER_CODE='" + payercode + "' AND PROVIDER_CODE='" + providercode + "'";
            delcmd1 = new OleDbCommand(Delete_string, conn);

            odt = new DataTable();
            sql = "select * from OP_PACKAGERATE_DATA where 1 = 2";
            cmd = new OleDbCommand(sql, conn);
            odataadapter = new OleDbDataAdapter(cmd);
            odataadapter.Fill(odt);
            odt.Rows.Clear();
            objHelperUI = new HelperUI();
            ExcelTemplateDt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
            string columnname1 = "";
            string columnname2 = "";
            string columnname3 = "";
            string columnname4 = "";
            DataRow odr;
            foreach (DataRow dr in ExcelTemplateDt.Rows)
            {
                odr = odt.NewRow();
                if (dr[dr.Table.Columns[1]].ToString().Trim().Length > 0)
                {
                    columnname1 = dr.Table.Columns[1].ColumnName.ToString();
                    columnname2 = dr.Table.Columns[2].ColumnName.ToString();
                    columnname3 = dr.Table.Columns[3].ColumnName.ToString();
                    columnname4 = dr.Table.Columns[4].ColumnName.ToString();

                    odr["PAYER_CODE"] = payercode;
                    odr["PROVIDER_CODE"] = providercode;
                    odr["PROCEDURE_CODE"] = "D" + proc_code_count.ToString();
                    odr["ROOM1_RATE"] = dr[columnname2];
                    odr["ROOM2_RATE"] = dr[columnname3];
                    odr["ROOM3_RATE"] = dr[columnname4];
                    odt.Rows.Add(odr);
                    proc_code_count++;
                }
            }
            conn.Open();
            delcmd1.ExecuteNonQuery();
            cmdBuilder = new OleDbCommandBuilder(odataadapter);
            odataadapter.UpdateCommand = cmdBuilder.GetUpdateCommand();
            odataadapter.Update(odt);

            cmd2 = new OleDbCommand("USP_OP_PACKAGERATE_DATA_AUDITRAIL", conn);
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@vPAYER_CODE", payercode);
            cmd2.Parameters.AddWithValue("@vPROVIDER_CODE", providercode);
            cmd2.Parameters.AddWithValue("@vUPDATEDBY", userid);
            cmd2.ExecuteNonQuery();

            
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
            if (delcmd1 != null)
            {
                delcmd1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateTPAPackageData(string payercode, string providercode, string Rate_General, string Rate_SemiPvt, string Rate_Pvt, string procedurecode, string userid)
    {
        OleDbCommand cmdupdate = null;
        OleDbCommand cmdmax = null;
        OleDbCommand cmdinsert = null;
        string sqlupdate = "";
        string sqlmax = "";
        string sqlinsert = "";
        int hid = 0;
        try
        {
            sqlupdate = "UPDATE OP_PACKAGERATE_DATA  SET ROOM1_RATE=?,ROOM2_RATE=?,ROOM3_RATE=? WHERE PAYER_CODE=? AND PROVIDER_CODE=? and PROCEDURE_CODE=?";
            cmdupdate = new OleDbCommand(sqlupdate, conn);
            cmdupdate.Parameters.AddWithValue("ROOM1_RATE", Rate_General);
            cmdupdate.Parameters.AddWithValue("ROOM2_RATE", Rate_SemiPvt);
            cmdupdate.Parameters.AddWithValue("ROOM3_RATE", Rate_Pvt);
            cmdupdate.Parameters.AddWithValue("PAYER_CODE", payercode);
            cmdupdate.Parameters.AddWithValue("PROVIDER_CODE", providercode);
            cmdupdate.Parameters.AddWithValue("PROCEDURE_CODE", procedurecode);
            conn.Open();
            cmdupdate.ExecuteNonQuery();

            sqlmax = "select isnull(MAX(HID),0)+1 from OP_PACKAGERATE_DATA_AUDITRAIL where PAYER_CODE=? AND PROVIDER_CODE=? AND PROCEDURE_CODE=?";
            cmdmax = new OleDbCommand(sqlmax, conn);
            cmdmax.Parameters.AddWithValue("PAYER_CODE", payercode);
            cmdmax.Parameters.AddWithValue("PROVIDER_CODE", providercode);
            cmdmax.Parameters.AddWithValue("PROCEDURE_CODE", procedurecode);
            hid = Convert.ToInt32(cmdmax.ExecuteScalar());

            sqlinsert = "INSERT INTO OP_PACKAGERATE_DATA_AUDITRAIL (HID,PAYER_CODE,PROVIDER_CODE,PROCEDURE_CODE,ROOM1_RATE,ROOM2_RATE,ROOM3_RATE,UPDATEDBY,UPDATEDON) values (?,?,?,?,?,?,?,?,GETDATE())";
            cmdinsert = new OleDbCommand(sqlinsert, conn);
            cmdinsert.Parameters.AddWithValue("HID", hid);
            cmdinsert.Parameters.AddWithValue("PAYER_CODE", payercode);
            cmdinsert.Parameters.AddWithValue("PROVIDER_CODE", providercode);
            cmdinsert.Parameters.AddWithValue("PROCEDURE_CODE", procedurecode);
            cmdinsert.Parameters.AddWithValue("ROOM1_RATE", Rate_General);
            cmdinsert.Parameters.AddWithValue("ROOM2_RATE", Rate_SemiPvt);
            cmdinsert.Parameters.AddWithValue("ROOM3_RATE", Rate_Pvt);
            cmdinsert.Parameters.AddWithValue("UPDATEDBY", userid);
            //cmdinsert.Parameters.Add("UPDATEDON", System.DateTime.Now());
            cmdinsert.ExecuteNonQuery();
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
            if (cmdupdate != null)
            {
                cmdupdate.Dispose();
            }
            if (cmdinsert != null)
            {
                cmdinsert.Dispose();
            }
        }
    }

    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2, string userid)
    {
        OleDbTransaction txn = null;
        OleDbCommand cmd = null;
        string Result = "";
        try
        {
            cmd = new OleDbCommand("USP_OP_PACKAGERATEBULKIMPORT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vPAYERCODE", entityCode);
            cmd.Parameters.AddWithValue("@vHOSPCODE1", hospCode1);
            cmd.Parameters.AddWithValue("@vHOSPCODE2", hospCode2);
            cmd.Parameters.AddWithValue("@vUSERID", userid);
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

    public DataTable ShowPackageData(string providercode, string PayerCode)
    {
        string selectQuery = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter oAdpt = null;
        DataTable oDt = null;
        try
        {
            //selectQuery = "SELECT a.TPACODE entitycode,m.TPANAME entityname,p.grade GRADE FROM AFFILIATION a inner join MASTERTPA m on a.TPACODE=m.TPACODE  left outer join  OP_PACKAGERATE_GRADE p on a.HOSPCODE=p.PROVIDER_CODE and a.TPACODE=p.PAYER_CODE WHERE a.HOSPCODE=? and m.TPACODE not in ('?')";
            //selectQuery = "SELECT a.TPACODE Providercode,m.TPANAME Providername,p.grade GRADE FROM AFFILIATION a inner join MASTERTPA m on a.TPACODE=m.TPACODE  left outer join  OP_PACKAGERATE_GRADE p on a.HOSPCODE=p.PROVIDER_CODE and a.TPACODE=p.PAYER_CODE WHERE a.HOSPCODE=? order by m.TPANAME ASC";
            selectQuery = "SELECT p.PROVIDER_CODE Providercode, m.tpacode Providername, m.tpaname Payername, p.grade  FROM MASTERTPA m,OP_PACKAGERATE_GRADE p WHERE p.PAYER_CODE=m.tpacode AND p.PROVIDER_CODE=? and p.PAYER_CODE not in (?)";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", providercode);
            cmd.Parameters.AddWithValue("PAYER_CODE", PayerCode);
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

    #region TPAPREAUTH

    public bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        SqlCommand cmd = null;
        SqlDataReader odr = null;
        try
        {
            //string select_string = "SELECT PAYER,PROVIDER FROM PACKAGERATE_DATA1 where PAYER=? AND PROVIDER=?";
            string select_string = "SELECT PAYER_CODE,PROVIDER_CODE FROM OP_PACKAGERATE_DATA where PAYER_CODE=@vPAYER AND PROVIDER_CODE=@vPROVIDER";
            cmd = new SqlCommand(select_string, conn1);
            cmd.Parameters.AddWithValue("@vPAYER", payercode);
            cmd.Parameters.AddWithValue("@vPROVIDER", providercode);
            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    #endregion

    #region Advance Search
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
            string cachekey = payercode + "_OP_PR";
            //string subqry = "where OP_PACKAGEDESCRIPTION.PAYER_CODE=?";
            
            
            //if (payercode.Length > 3)
            //{
            //    selectQuery = "SELECT distinct OP_PACKAGEDESCRIPTION.PROCEDURE_CODE, OP_PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM OP_PACKAGEDESCRIPTION " + subqry + " ORDER BY OP_PACKAGEDESCRIPTION.PROCEDURE_CODE ASC";
            //}
            //else
            //{
                selectQuery = "SELECT distinct OP_PACKAGEDESCRIPTION.PROCEDURE_CODE, OP_PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM OP_PACKAGEDESCRIPTION ORDER BY OP_PACKAGEDESCRIPTION.PROCEDURE_CODE ASC";
            //}
            TemplateCmd = new SqlCommand(selectQuery, conn2);
            //if (payercode.Length > 3)
            //{
            //    TemplateCmd.Parameters.AddWithValue("PAYER_CODE", payercode);
            //}
            oAdpt = new SqlDataAdapter(TemplateCmd);
            oDt = new DataTable();
            oAdpt.Fill(oDt);
            oracleDT = new DataTable();
            oracleDT.Columns.Add("PROCEDURE_DESCRIPTION");
            oracleDT.Columns.Add("PROCEDURE_CODE");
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

    #endregion

    #endregion
}
