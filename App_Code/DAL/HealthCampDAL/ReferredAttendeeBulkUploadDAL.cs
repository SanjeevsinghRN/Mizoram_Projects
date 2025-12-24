using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;
using System.Data.SqlClient;

public class ReferredAttendeeBulkUploadDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    public ReferredAttendeeBulkUploadDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PUBLIC METHODS

    public DataTable getTemplate()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string SqlQuery = "SELECT HCTYPE,EXCELCOL,MAPPINGFIELD,MANDATORY,LTRIM(substring(EXCELCOL,7,datalength(EXCELCOL))) "
                            + " FIELDID,EXCELCOL_HEADER FROM HEALTHCAMP_EXCELTEMPLATE WHERE "
                            + " HCTYPE='REFRRDHOSPULD' order by CAST(LTRIM(substring(EXCELCOL,7,datalength(EXCELCOL)))as int) asc";
            cmd = new OleDbCommand(SqlQuery, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }

        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;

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

    public ArrayList CreateDBStructure()
    {
        string selectQuery = string.Empty;
        ArrayList objArrayList = new ArrayList();
        OleDbCommand cmd = null;
        OleDbDataAdapter ValidAdpt = null;

        try
        {

            selectQuery = "SELECT * FROM HEALTHCAMP_REFFERDATTENDI WHERE 1=2";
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

    public void SaveExcelData(DataTable ValidDt)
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
                    copy.DestinationTableName = "HEALTHCAMP_REFFERDATTENDI";


                    SqlBulkCopyColumnMapping ENTITYTYPE =
                        new SqlBulkCopyColumnMapping("ENTITYTYPE", "ENTITYTYPE");
                    copy.ColumnMappings.Add(ENTITYTYPE);

                    SqlBulkCopyColumnMapping ENTITYCODE =
                        new SqlBulkCopyColumnMapping("ENTITYCODE", "ENTITYCODE");
                    copy.ColumnMappings.Add(ENTITYCODE);

                    SqlBulkCopyColumnMapping HEALTHCAMPID =
                        new SqlBulkCopyColumnMapping("HEALTHCAMPID", "HEALTHCAMPID");
                    copy.ColumnMappings.Add(HEALTHCAMPID);


                    SqlBulkCopyColumnMapping ATTENDENAME =
                       new SqlBulkCopyColumnMapping("ATTENDENAME", "ATTENDENAME");
                    copy.ColumnMappings.Add(ATTENDENAME);

                    SqlBulkCopyColumnMapping CARD_TYPE =
                        new SqlBulkCopyColumnMapping("CARD_TYPE", "CARD_TYPE");
                    copy.ColumnMappings.Add(CARD_TYPE);

                    SqlBulkCopyColumnMapping CARD_NO =
                        new SqlBulkCopyColumnMapping("CARD_NO", "CARD_NO");
                    copy.ColumnMappings.Add(CARD_NO);

                    SqlBulkCopyColumnMapping TPA_ID =
                       new SqlBulkCopyColumnMapping("TPA_ID", "TPA_ID");
                    copy.ColumnMappings.Add(TPA_ID);

                    SqlBulkCopyColumnMapping CONTACTNO =
                        new SqlBulkCopyColumnMapping("CONTACTNO", "CONTACTNO");
                    copy.ColumnMappings.Add(CONTACTNO);

                    SqlBulkCopyColumnMapping AGE =
                        new SqlBulkCopyColumnMapping("AGE", "AGE");
                    copy.ColumnMappings.Add(AGE);

                    SqlBulkCopyColumnMapping GENDER =
                      new SqlBulkCopyColumnMapping("GENDER", "GENDER");
                    copy.ColumnMappings.Add(GENDER);


                    SqlBulkCopyColumnMapping PROVISIONAL_DIAGNOSIS =
                        new SqlBulkCopyColumnMapping("PROVISIONAL_DIAGNOSIS", "PROVISIONAL_DIAGNOSIS");
                    copy.ColumnMappings.Add(PROVISIONAL_DIAGNOSIS);

                    SqlBulkCopyColumnMapping SCREENING_DOC =
                      new SqlBulkCopyColumnMapping("SCREENING_DOC", "SCREENING_DOC");
                    copy.ColumnMappings.Add(SCREENING_DOC);

                    SqlBulkCopyColumnMapping REFERRAL_STATUS =
                        new SqlBulkCopyColumnMapping("REFERRAL_STATUS", "REFERRAL_STATUS");
                    copy.ColumnMappings.Add(REFERRAL_STATUS);

                    SqlBulkCopyColumnMapping REFERRED_HOSP =
                        new SqlBulkCopyColumnMapping("REFERRED_HOSP", "REFERRED_HOSP");
                    copy.ColumnMappings.Add(REFERRED_HOSP);


                    SqlBulkCopyColumnMapping UPLOADTIME =
                        new SqlBulkCopyColumnMapping("UPLOADTIME", "UPLOADTIME");
                    copy.ColumnMappings.Add(UPLOADTIME);

                    SqlBulkCopyColumnMapping UPLOADEDBY =
                      new SqlBulkCopyColumnMapping("UPLOADEDBY", "UPLOADEDBY");
                    copy.ColumnMappings.Add(UPLOADEDBY);

                    SqlBulkCopyColumnMapping PATIENT_DISTRICT =
                      new SqlBulkCopyColumnMapping("PATIENT_DISTRICT", "PATIENT_DISTRICT");
                    copy.ColumnMappings.Add(PATIENT_DISTRICT);


                    SqlBulkCopyColumnMapping ADDRESS =
                      new SqlBulkCopyColumnMapping("ADDRESS", "ADDRESS");
                    copy.ColumnMappings.Add(ADDRESS);


                    SqlBulkCopyColumnMapping HEALTHCAMPREFERRALDATE =
                      new SqlBulkCopyColumnMapping("HEALTHCAMPREFERRALDATE", "HEALTHCAMPREFERRALDATE");
                    copy.ColumnMappings.Add(HEALTHCAMPREFERRALDATE);

                    SqlBulkCopyColumnMapping UPLOAD_ID =
                     new SqlBulkCopyColumnMapping("UPLOAD_ID", "UPLOAD_ID");
                    copy.ColumnMappings.Add(UPLOAD_ID);

                    copy.WriteToServer(ValidDt);
                    #endregion
                }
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

    public DataTable getExistingAttendee(string AttendeeID)
    {

        DataTable dt = null;
        try
        {
            string SqlQuery = "SELECT * FROM  HEALTHCAMP_REFFERDATTENDI where HEALTHCAMPID= ?";

            using (OleDbCommand cmd = new OleDbCommand(SqlQuery, conn))
            {
                cmd.Parameters.AddWithValue("@HEALTHCAMPID", AttendeeID);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    dt = new DataTable();
                    da.Fill(dt);
                }
            }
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
        }
        return dt;

    }

    public void SaveAuditTrail(string entitytype, string entityCode, string hcampId, string filename, double filesize, string uploadid, string uploadedBy)
    {
        OleDbCommand cmd = null;

        try
        {
            string updatetpadetails = "Insert into HEALTHCAMP_REFFERDATTENDI_TRAIL "
                            + " (ENTITYTYPE,ENTITYCODE,HEALTHCAMPID,FILENAME,ATTENDEESIZE,UPLOADEDBY,UPLOAD_ID,UPLOADTIME) "
                            + " values(?,?,?,?,?,?,?,sysdatetime())";
            cmd = new OleDbCommand(updatetpadetails, conn);

            cmd.Parameters.AddWithValue("ENTITYTYPE", entitytype);
            cmd.Parameters.AddWithValue("ENTITYCODE", entityCode);
            cmd.Parameters.AddWithValue("HEALTHCAMPID", hcampId);
            cmd.Parameters.AddWithValue("FILENAME", filename);
            cmd.Parameters.AddWithValue("ATTENDEESIZE", filesize);
            //cmd.Parameters.AddWithValue("FILETYPE", filetype);
            cmd.Parameters.AddWithValue("UPLOADEDBY", uploadedBy);
            cmd.Parameters.AddWithValue("UPLOAD_ID", uploadid);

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
    
    public DataTable GetHealthCampReferralDetails(string urnno, string rationcardno, string patientname)
    {
        DataTable globalDataTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            globalDataTable = new DataTable();
            string query = "select *,convert(varchar(15),HEALTHCAMPREFERRALDATE,103)HEALTHCAMPREFERRALDATE1 from HEALTHCAMP_REFFERDATTENDI where ATTENDENAME=? AND CARD_NO=? and TPA_ID=? and REFERRED_HOSP is not null order by UPLOADTIME desc";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ATTENDENAME", patientname);
            cmd.Parameters.AddWithValue("@CARD_NO", rationcardno);
            cmd.Parameters.AddWithValue("@TPA_ID", urnno);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return globalDataTable;

    }

    public DataTable FillAttendeeGrid(string AttendeeID)
    {
        DataTable dt = null;
        try
        {
            string SqlQuery = "SELECT ATTENDEESIZE,FILENAME,UPLOADEDBY,convert(varchar(15),UPLOADTIME ,103)UPLOADTIME,UPLOAD_ID FROM  HEALTHCAMP_REFFERDATTENDI_TRAIL where HEALTHCAMPID=? order by UPLOADTIME desc";

            using (OleDbCommand cmd = new OleDbCommand(SqlQuery, conn))
            {
                cmd.Parameters.AddWithValue("@HEALTHCAMPID", AttendeeID);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    dt = new DataTable();
                    da.Fill(dt);
                }
            }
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
        }
        return dt;
    }

    public DataTable getAttendees(string uploadid)
    {
        DataTable dt = null;
        try
        {
            string SqlQuery = "SELECT ATTENDENAME,TPA_ID,CARD_TYPE,CARD_NO,CONTACTNO,AGE,GENDER, "
            + " PROVISIONAL_DIAGNOSIS,SCREENING_DOC,REFERRAL_STATUS,REFERRED_HOSP,PATIENT_DISTRICT,"
            + " ADDRESS,HEALTHCAMPREFERRALDATE  from HEALTHCAMP_REFFERDATTENDI_TRAIL t inner join "
            + " HEALTHCAMP_REFFERDATTENDI h on  h.UPLOAD_ID =t.UPLOAD_ID where h.UPLOAD_ID =?";

            using (OleDbCommand cmd = new OleDbCommand(SqlQuery, conn))
            {
                cmd.Parameters.AddWithValue("@uploadid", uploadid);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    dt = new DataTable();
                    da.Fill(dt);
                }
            }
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
        }
        return dt;
    }

    public DataTable getHealthCampDetailByID(int hcId)
    {
        DataTable dt = null;
        try
        {            
           string SqlQuery = @"Select HealthcampID,CARD_NO,TPA_ID,ATTENDENAME,convert(varchar,HEALTHCAMPREFERRALDATE,103)HEALTHCAMPREFERRALDATE,REFERRED_HOSP,VILLAGE , 
                                HS.HEALTH_CAMP_TYPE,HEALTHCAMP_REFFERDATTENDI_SLNO,HR.ENTITYCODE from HEALTHCAMP_REFFERDATTENDI HR INNER 
                                JOIN HC_SCHEDULE HS ON HR.HEALTHCAMPID = HS.REFNO Where HEALTHCAMP_REFFERDATTENDI_SLNO=?";

            using (OleDbCommand cmd = new OleDbCommand(SqlQuery, conn))
            {
                cmd.Parameters.AddWithValue("@hcId", hcId);
                using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                {
                    dt = new DataTable();
                    da.Fill(dt);
                }
            }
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
        }
        return dt;
    }

    #endregion
}
