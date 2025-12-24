
using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;
using System.Data.SqlClient;


public class PackagePayerUploadDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    public PackagePayerUploadDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PUBLIC METHODS

    public ArrayList CreateDBStructure()
    {
        string selectQuery = string.Empty;
        ArrayList objArrayList = new ArrayList();
        OleDbCommand cmd = null;
        OleDbDataAdapter ValidAdpt = null;

        try
        {

            selectQuery = "SELECT * FROM PACKAGE_PAYERTEMPLATE WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            ValidAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(ValidAdpt);
            DataTable ValidDt = new DataTable();
            ValidAdpt.Fill(ValidDt);
            objArrayList.Add(ValidDt);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }

            if (ValidAdpt != null) { ValidAdpt.Dispose(); }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return objArrayList;
    }

    public DataTable ExcelDt(string conn_exl, string qry)
    {
        DataTable ExcelDt = null;
        try
        {
            using (OleDbDataAdapter ExcelDAptr = new OleDbDataAdapter(qry, conn_exl))
            {
                ExcelDt = new DataTable();
                ExcelDAptr.Fill(ExcelDt);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ExcelDt;

    }

    public void SaveExcelData(DataTable ValidDt, string payercode, string userid, string mode)
    {

        string sql = string.Empty;
        try
        {
            using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLConn2"].ConnectionString))
            {
                cn.Open();
                using (SqlBulkCopy copy = new SqlBulkCopy(cn))
                {
                    #region PATIENTINFODETAILS BULK UPLOAD
                    copy.DestinationTableName = "PACKAGE_PAYERTEMPLATE";


                    SqlBulkCopyColumnMapping PAYERCODE =
                        new SqlBulkCopyColumnMapping("PAYERCODE", "PAYERCODE");
                    copy.ColumnMappings.Add(PAYERCODE);

                    SqlBulkCopyColumnMapping PROC_CODE =
                        new SqlBulkCopyColumnMapping("PROC_CODE", "PROC_CODE");
                    copy.ColumnMappings.Add(PROC_CODE);

                    SqlBulkCopyColumnMapping PROC_NAME =
                        new SqlBulkCopyColumnMapping("PROC_NAME", "PROC_NAME");
                    copy.ColumnMappings.Add(PROC_NAME);


                    SqlBulkCopyColumnMapping PAYER_GRADE1 =
                       new SqlBulkCopyColumnMapping("PAYER_GRADE1", "PAYER_GRADE1");
                    copy.ColumnMappings.Add(PAYER_GRADE1);

                    SqlBulkCopyColumnMapping PAYER_GRADE2 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE2", "PAYER_GRADE2");
                    copy.ColumnMappings.Add(PAYER_GRADE2);

                    SqlBulkCopyColumnMapping PAYER_GRADE3 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE3", "PAYER_GRADE3");
                    copy.ColumnMappings.Add(PAYER_GRADE3);

                    SqlBulkCopyColumnMapping PAYER_GRADE4 =
                       new SqlBulkCopyColumnMapping("PAYER_GRADE4", "PAYER_GRADE4");
                    copy.ColumnMappings.Add(PAYER_GRADE4);

                    SqlBulkCopyColumnMapping PAYER_GRADE5 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE5", "PAYER_GRADE5");
                    copy.ColumnMappings.Add(PAYER_GRADE5);

                    SqlBulkCopyColumnMapping PAYER_GRADE6 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE6", "PAYER_GRADE6");
                    copy.ColumnMappings.Add(PAYER_GRADE6);

                    SqlBulkCopyColumnMapping PAYER_GRADE7 =
                      new SqlBulkCopyColumnMapping("PAYER_GRADE7", "PAYER_GRADE7");
                    copy.ColumnMappings.Add(PAYER_GRADE7);


                    SqlBulkCopyColumnMapping PAYER_GRADE8 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE8", "PAYER_GRADE8");
                    copy.ColumnMappings.Add(PAYER_GRADE8);

                    SqlBulkCopyColumnMapping PAYER_GRADE9 =
                      new SqlBulkCopyColumnMapping("PAYER_GRADE9", "PAYER_GRADE9");
                    copy.ColumnMappings.Add(PAYER_GRADE9);

                    SqlBulkCopyColumnMapping PAYER_GRADE10 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE10", "PAYER_GRADE10");
                    copy.ColumnMappings.Add(PAYER_GRADE10);

                    SqlBulkCopyColumnMapping PAYER_GRADE11 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE11", "PAYER_GRADE11");
                    copy.ColumnMappings.Add(PAYER_GRADE11);


                    SqlBulkCopyColumnMapping PAYER_GRADE12 =
                        new SqlBulkCopyColumnMapping("PAYER_GRADE12", "PAYER_GRADE12");
                    copy.ColumnMappings.Add(PAYER_GRADE12);

                    SqlBulkCopyColumnMapping PAYER_GRADE13 =
                      new SqlBulkCopyColumnMapping("PAYER_GRADE13", "PAYER_GRADE13");
                    copy.ColumnMappings.Add(PAYER_GRADE13);

                    SqlBulkCopyColumnMapping PAYER_GRADE14 =
                      new SqlBulkCopyColumnMapping("PAYER_GRADE14", "PAYER_GRADE14");
                    copy.ColumnMappings.Add(PAYER_GRADE14);


                    SqlBulkCopyColumnMapping PAYER_GRADE15 =
                      new SqlBulkCopyColumnMapping("PAYER_GRADE15", "PAYER_GRADE15");
                    copy.ColumnMappings.Add(PAYER_GRADE15);


                    SqlBulkCopyColumnMapping CATEGORY =
                      new SqlBulkCopyColumnMapping("CATEGORY", "CATEGORY");
                    copy.ColumnMappings.Add(CATEGORY);


                    copy.WriteToServer(ValidDt);
                    #endregion
                }

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = cn;
                    cmd.CommandText = "USP_PAYER_PACKAGE_SPLIT";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("PAYERCODE", payercode);
                    cmd.Parameters.AddWithValue("userid", userid);
                    cmd.Parameters.AddWithValue("mode", mode);
                    cmd.ExecuteNonQuery();
                }
                cn.Close();
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            if (ValidDt != null) { ValidDt.Dispose(); }
        }
    }

    public int getPayerTemplateMaxId(string payercode)
    {

        int MaxHid = 0;
        int payerTemplateMaxId = 1000;
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {

            string Strsql = "select MAX(CAST(replace(proc_code,SUBSTRING(proc_code,1,1),'') as integer)) ProcMaxId from PACKAGE_PAYERTEMPLATE where PAYERCODE=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payercode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            if (int.TryParse(dt.Rows[0]["ProcMaxId"].ToString(), out MaxHid))
            {
                payerTemplateMaxId = MaxHid;
            }
            else
            {
                payerTemplateMaxId = 1000;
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return payerTemplateMaxId;
    }

    public void SaveAuditTrail(string entityCode, string filename, double hid, string uploadedBy)
    {
        OleDbCommand cmd = null;
        try
        {
            string updatetpadetails = "Insert into PACKAGE_PAYERTEMPLATE_AUDITRAIL "
                            + " (PAYERCODE,FILENAME,HID,UPLOADEDBY,UPLOADTIME) "
                            + " values(?,?,?,?,sysdatetime())";
            cmd = new OleDbCommand(updatetpadetails, conn);

            cmd.Parameters.AddWithValue("PAYERCODE", entityCode);
            cmd.Parameters.AddWithValue("FILENAME", filename);
            cmd.Parameters.AddWithValue("hid", hid);
            cmd.Parameters.AddWithValue("uploadedBy", uploadedBy);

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
            if (cmd != null) cmd.Dispose();

        }
    }

    public void DeletePackageTemplate(string entitycode)
    {
        try
        {
            string query = "Delete from PACKAGE_PAYERTEMPLATE where PAYERCODE=?";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);
                conn.Open();
                cmd.ExecuteNonQuery();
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
        }
    }

    public double getHid(string entitycode)
    {
        double hid = 0;
        try
        {
            DataTable dt = new DataTable();
            string query = "select Max(Hid) from  PACKAGE_PAYERTEMPLATE_AUDITRAIL where PAYERCODE=?";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        if (Convert.ToString(dt.Rows[0][0]).Length > 0)
                            hid = Convert.ToDouble(dt.Rows[0][0]);
                    }
                }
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
        }
        return hid;
    }

    public DataTable getAudiTrail(string entitycode)
    {
        DataTable dt = null;
        try
        {
            string query = "select FILENAME,CONVERT(VARCHAR(17),UPLOADTIME,113)as UPLOADTIME ,UPLOADEDBY from PACKAGE_PAYERTEMPLATE_AUDITRAIL where PAYERCODE=? order by UPLOADTIME desc";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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
        }
        return dt;
    }

    public DataTable getPackageData(string entitycode)
    {
        DataTable dt = null;
        try
        {
            string query = @"select PD.PROCEDURECODE,PS.PKG_CATEGORY, p.Payercode,PROCEDURE_DESCRIPTION,A1,A2,A3,A4,A5,A6,S1,S2,[A1 + 10%],[A1 + 20%],pd.GOVTPROC
					 from (select * from PAYER_PACKAGE_GRADE_VALUES pivot (max(Grade_rates) 
                     for procedure_grade in ([A1],[A2],[A3],[A4],[A5],[A6],[S1],[S2],[A1 + 10%],[A1 + 20%])) as 
                     procedure_gradeValues )p right outer join PACKAGEDESCRIPTION PD on PD.PAYERCODE =p.Payercode  
                     And PD.PROCEDURECODE  = p.procedure_code INNER join PACKAGE_SPECIALITY PS on 
                     PD.PAYERCODE  = PS.ENTITYCODE and PD.PROCEDURECODE  = PS.PROCEDUREID
                     where Pd.payercode=? order by PD.PROCEDURECODE";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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
        }
        return dt;
    }

    public DataTable getPackageDataByProcedureCode(string entitycode, string proc_code)
    {
        DataTable dt = null;
        try
        {
            string query = @"select PD.PROCEDURECODE,PS.PKG_CATEGORY, p.Payercode,PROCEDURE_DESCRIPTION,A1,A2,A3,A4,A5,A6,S1,S2,[A1 + 10%],[A1 + 20%]
				     from (select * from PAYER_PACKAGE_GRADE_VALUES pivot (max(Grade_rates) 
                     for procedure_grade in ([A1],[A2],[A3],[A4],[A5],[A6],[S1],[S2],[A1 + 10%],[A1 + 20%])) as 
                     procedure_gradeValues )p inner join PACKAGEDESCRIPTION PD on p.Payercode =PD.PAYERCODE 
                     And PD.PROCEDURECODE=p.procedure_code 
                     inner join PACKAGE_SPECIALITY PS on PS.ENTITYCODE=p.PAYERCODE 
                     and PS.PROCEDUREID=p.PROCEDURE_CODE where p.payercode=? and p.PROCEDURE_CODE=? order by PD.PROCEDURECODE";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@proc_code", proc_code);
                dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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
        }
        return dt;
    }

    public void UpdatePackageData(string payercode, string procode, string procname, string category, ArrayList gradedata, ArrayList gradeValues, int procdeschid, int pkggradhid, string userid, string subtime, int categryhid)
    {
        try
        {
            conn.Open();

            using (OleDbCommand cmd = new OleDbCommand())
            {
                cmd.Connection = conn;

                string query = "delete from PAYER_PACKAGE_GRADE_VALUES where PAYERCODE=? "
                               + " AND PROCEDURE_CODE=?";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@payercode", payercode);
                cmd.Parameters.AddWithValue("@procode", procode);
                cmd.ExecuteNonQuery();
            }

            for (int index = 0; index < gradedata.Count; index++)
            {
                //using (OleDbTransaction tran = conn.BeginTransaction())
                //{

                    using (OleDbCommand cmd4 = new OleDbCommand())
                    {
                        cmd4.Connection = conn;
                        //cmd4.Transaction = tran;
                        string insertquery = " insert into PAYER_PACKAGE_GRADE_VALUES "
                            + " (PAYERCODE,PROCEDURE_CODE,PROCEDURE_GRADE,GRADE_RATES)values (?,?,?,?)";
                        cmd4.CommandText = insertquery;
                        cmd4.Parameters.AddWithValue("@payercode", payercode);
                        cmd4.Parameters.AddWithValue("@procode", procode);
                        cmd4.Parameters.AddWithValue("@gradesName", gradedata[index]);
                        cmd4.Parameters.AddWithValue("@gradesValues", gradeValues[index]);
                        cmd4.ExecuteNonQuery();
                    }

                    using (OleDbCommand cmd1 = new OleDbCommand())
                    {
                        cmd1.Connection = conn;
                        //cmd1.Transaction = tran;
                        string query1 = "insert into PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL "
                                    + " (HID,PAYERCODE,PROCEDURE_CODE,PROCEDURE_GRADE,GRADE_RATES,CREATEDBY,CREATEDON)"
                                    + " values (?,?,?,?,?,?, ?)";
                        cmd1.CommandText = query1;
                        cmd1.Parameters.AddWithValue("@hid", pkggradhid);
                        cmd1.Parameters.AddWithValue("@payercode", payercode);
                        cmd1.Parameters.AddWithValue("@procode", procode);
                        cmd1.Parameters.AddWithValue("@gradesName", gradedata[index]);
                        cmd1.Parameters.AddWithValue("@gradesValues", gradeValues[index]);
                        cmd1.Parameters.AddWithValue("@userid", userid);
                        cmd1.Parameters.AddWithValue("@subtime", subtime);
                        cmd1.ExecuteNonQuery();
                    }

                    //tran.Commit();

                //}

            }

            using (OleDbCommand cmd2 = new OleDbCommand())
            {
                cmd2.Connection = conn;
                //cmd2.Transaction = tran;
                string query2 = "update PACKAGEDESCRIPTION set PROCEDURE_DESCRIPTION= ? where PAYERCODE=? and PROCEDURECODE =?";
                cmd2.CommandText = query2;
                cmd2.Parameters.AddWithValue("@procname", procname);
                cmd2.Parameters.AddWithValue("@payercode", payercode);
                cmd2.Parameters.AddWithValue("@procode", procode);
                cmd2.ExecuteNonQuery();
            }

            using (OleDbCommand cmd3 = new OleDbCommand())
            {
                cmd3.Connection = conn;
                //cmd3.Transaction = tran;
                string query3 = "insert into PACKAGEDESCRIPTION_AUDITRIAL (PAYERCODE,PROCEDURECODE, "
                        + " PROCEDURE_DESCRIPTION ,HID ,updatedby, updatedOn) values (?,?,?,?,?,?)";
                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@payercode", payercode);
                cmd3.Parameters.AddWithValue("@procode", procode);
                cmd3.Parameters.AddWithValue("@procname", procname);
                cmd3.Parameters.AddWithValue("@hid", procdeschid);
                cmd3.Parameters.AddWithValue("@userid", userid);
                cmd3.Parameters.AddWithValue("@subtime", subtime);
                cmd3.ExecuteNonQuery();
            }

            using (OleDbCommand cmd5 = new OleDbCommand())
            {
                cmd5.Connection = conn;
                //cmd2.Transaction = tran;
                string query5 = "update PACKAGE_SPECIALITY set PROCEDURECODE =?, PKG_CATEGORY= ? where ENTITYCODE=? and PROCEDUREID =?";
                cmd5.CommandText = query5;
                cmd5.Parameters.AddWithValue("@packgname", procname);
                cmd5.Parameters.AddWithValue("@procname", category);
                cmd5.Parameters.AddWithValue("@payercode", payercode);
                cmd5.Parameters.AddWithValue("@procode", procode);
                cmd5.ExecuteNonQuery();
            }

            using (OleDbCommand cmd6 = new OleDbCommand())
            {
                cmd6.Connection = conn;
                //cmd2.Transaction = tran;
                string query6 = @"insert into PACKAGE_SPECIALITY_AUDITRAIL (HID,ENTITYCODE,PROCEDURECODE,
                        SPECIALITY,PKG_CATEGORY,PROCEDUREID,updatedOn,updatedby)select ?,ENTITYCODE,
                        PROCEDURECODE,SPECIALITY,PKG_CATEGORY,PROCEDUREID,?,? from PACKAGE_SPECIALITY
                        where ENTITYCODE=? and PROCEDUREID =? ";
                cmd6.CommandText = query6;
                cmd6.Parameters.AddWithValue("@hid", categryhid);
                cmd6.Parameters.AddWithValue("@updatedon", subtime);
                cmd6.Parameters.AddWithValue("@userid", userid);
                cmd6.Parameters.AddWithValue("@payercode", payercode);
                cmd6.Parameters.AddWithValue("@procode", procode);

                cmd6.ExecuteNonQuery();
            }
            //int count = 0;
            //using (OleDbCommand cmd7 = new OleDbCommand())
            //{
            //    cmd7.Connection = conn;
            //    DataTable dt = new DataTable();
            //    string query7 = @"Select COUNT(*) From PaclageCategoryMaster WHERE EntityCode=?";
            //    cmd7.CommandText = query7;
            //    cmd7.Parameters.AddWithValue("@payercode", payercode);
            //    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd7))
            //    {   
            //        da.Fill(dt);
            //        if (dt.Rows.Count>0)
            //        {
            //            count= Convert.ToInt32(da.Fill(dt));
            //        }
            //    }
            //}

            //if (count > 0)
            //{
                using (OleDbCommand cmd8 = new OleDbCommand())
                {
                    cmd8.Connection = conn;
                   
                    string query8 = @"Delete From PaclageCategoryMaster WHERE EntityCode=? And 
                    CategoryName =? ;Insert Into PaclageCategoryMaster (CategoryName,EntityCode,
                    CreatedBy,CreatedDate)values(?,?,?,?)";
                    
                    cmd8.CommandText = query8;
                    cmd8.Parameters.AddWithValue("@payercode", payercode);
                    cmd8.Parameters.AddWithValue("@catgry", category);
                    cmd8.Parameters.AddWithValue("@catgry1", category);
                    cmd8.Parameters.AddWithValue("@payercode1", payercode);
                    cmd8.Parameters.AddWithValue("@userid", userid);
                    cmd8.Parameters.AddWithValue("@updatedon", subtime);
                    cmd8.ExecuteNonQuery();
                }
            //}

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

        }
    }

    public DataSet getHids(string payercode, string procode)
    {
        DataSet ds = null;
        try
        {
            string query = "select MAX(hid) from PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL where payercode=? and PROCEDURE_CODE =?";
            ds = new DataSet();
            DataTable dt1 = new DataTable("PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL");
            DataTable dt2 = new DataTable("PACKAGEDESCRIPTION_AUDITRIAL");
            DataTable dt3 = new DataTable("PACKAGE_SPECIALITY_AUDITRAIL");
            
            using(OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@payercode", payercode);
                cmd.Parameters.AddWithValue("@procode", procode);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt1);
                }
            }

            string query1 = "select MAX(hid) from PACKAGEDESCRIPTION_AUDITRIAL where payercode=? and PROCEDURECODE =?";
            using (OleDbCommand cmd1 = new OleDbCommand(query1, conn))
            {
                cmd1.Parameters.AddWithValue("@payercode", payercode);
                cmd1.Parameters.AddWithValue("@procode", procode);
                using (OleDbDataAdapter da1 = new OleDbDataAdapter(cmd1))
                {
                    da1.Fill(dt2);
                }
            }

            string query2 = @"select MAX(hid) from PACKAGE_SPECIALITY_AUDITRAIL where ENTITYCODE=? and PROCEDUREID=?";
            using (OleDbCommand cmd2 = new OleDbCommand(query2, conn))
            {
                cmd2.Parameters.AddWithValue("@payercode", payercode);
                cmd2.Parameters.AddWithValue("@procode", procode);
                using (OleDbDataAdapter da2 = new OleDbDataAdapter(cmd2))
                {
                    da2.Fill(dt3);
                }
            }
            ds.Tables.Add(dt1);
            ds.Tables.Add(dt2);
            ds.Tables.Add(dt3);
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
        }
        return ds;
    }

    public DataTable getPackageEditAuditrail(string entitycode, string proc_code)
    {
        DataTable dt = null;
        try
        {
             string query = @"select p.CREATEDON,p.CREATEDBY, PD.PROCEDURECODE,PD.PROCEDURE_DESCRIPTION, 
                            PS.PKG_CATEGORY,p.Payercode, A1,A2,A3,A4,A5,A6,S1,S2,[A1 + 10%],[A1 + 20%] from 
                            (select * from PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL  pivot (max(Grade_rates) 
                            for procedure_grade in ([A1],[A2],[A3],[A4],[A5],[A6],[S1],[S2],[A1 + 10%],[A1 + 20%])) as 
                            procedure_gradeValues)p Left Outer join PACKAGEDESCRIPTION_AUDITRIAL PD 
                            on p.Payercode =PD.PAYERCODE And pd.HID=p.HID And PD.PROCEDURECODE=p.PROCEDURE_CODE 
                            inner join PACKAGE_SPECIALITY_AUDITRAIL PS on PS.ENTITYCODE=p.PAYERCODE and 
                            p.HID=PS.hid and PS.PROCEDUREID=p.PROCEDURE_CODE where p.payercode=? and p.PROCEDURE_CODE=? 
                            order by p.CREATEDON desc";
             using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@proc_code", proc_code);
                dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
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
        }
        return dt;
    }

    public bool IsExistPackage(string entitycode, string proc_code, string proc_desc)
    {

        DataTable dt = null;
        bool isPackag = false;
        try
        {
            string query = @"select PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION   where PAYERCODE=? and PROCEDURE_DESCRIPTION=? 
                            except (select PROCEDURE_DESCRIPTION from PACKAGEDESCRIPTION where PAYERCODE=?
                            and PROCEDURECODE=?)";
            using (OleDbCommand cmd = new OleDbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
                cmd.Parameters.AddWithValue("@procdesc", proc_desc);
                cmd.Parameters.AddWithValue("@entitycode1", entitycode);
                cmd.Parameters.AddWithValue("@proc_code", proc_code);
                dt = new DataTable();
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                isPackag = true;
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
        }
        return isPackag;

    }


    public void UpdateGovtProcedure(string payercode, string procode, string userid)
    {
        try
        {
            conn.Open();         

            using (OleDbCommand cmd2 = new OleDbCommand())
            {
                cmd2.Connection = conn;
                string query2 = "update PACKAGEDESCRIPTION set GOVTPROC=case when GOVTPROC = 'Yes' then 'No' else 'Yes' end where PAYERCODE=? and PROCEDURECODE=?";
                cmd2.CommandText = query2;
                cmd2.Parameters.AddWithValue("@payercode", payercode);
                cmd2.Parameters.AddWithValue("@procode", procode);
                cmd2.ExecuteNonQuery();
            }

            using (OleDbCommand cmd3 = new OleDbCommand())
            {
                cmd3.Connection = conn;
                string query3 = "insert into PACKAGEDESCRIPTION_AUDITRIAL  " +
                                " (PAYERCODE,PROCEDURECODE,PROCEDURE_DESCRIPTION,GOVTPROC,HID,updatedOn,updatedby) " +
                                " select PAYERCODE,PROCEDURECODE,PROCEDURE_DESCRIPTION,GOVTPROC, " +
                                " hid = (select MAX(CAST(a.hid as integer)) + 1 from PACKAGEDESCRIPTION_AUDITRIAL a where a.PROCEDURECODE=p.PROCEDURECODE and a.PAYERCODE=p.PAYERCODE ), " +
                                " GETDATE() udpatedOn,? updatedby  " +
                                " from PACKAGEDESCRIPTION p " +
                                " where PAYERCODE=? and PROCEDURECODE=? ";

                cmd3.CommandText = query3;
                cmd3.Parameters.AddWithValue("@userid", userid);
                cmd3.Parameters.AddWithValue("@payercode", payercode);
                cmd3.Parameters.AddWithValue("@procode", procode);         
                cmd3.ExecuteNonQuery();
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

        }
    }

    #endregion
}
