using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;

/// <summary>
/// Summary description for WellnessDAL
/// </summary>
public class WellnessDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
	public WellnessDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetAATAffZone()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT DISTRICT_CODE,DIST_NAME FROM AAT_DISTRICT";
            cmd = new OleDbCommand(sql, conn);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getAffEntities(string entitycode,string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string keyEntityCodeCahe = entitycode + "_AATHOSP_AFF";
            string selectQuery = "";

            switch (entitytype)
            {
                case "AT":
                    selectQuery = " select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?) order by LOWER(tpaname) asc";
                    break;

                case "T":
                    selectQuery = "select AATCODE,AATNAME from masteraat where AATCODE in(select hospcode from affiliation where tpacode=?) order by LOWER(AATNAME) asc ";
                    break;
            } 
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
            HttpRuntime.Cache.Insert(keyEntityCodeCahe, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    public DataTable GetAATAffVillage(string dist_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT VILLAGE_CODE,VILLAGE_NAME FROM AAT_VILLAGE where DISTRICT_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetAATAffTown(string dist_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT TOWN_CODE,TOWN_NAME FROM AAT_TOWN where DISTRICT_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetAATAffCity(string dist_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT CITY_CODE,CITY_NAME FROM AAT_CITY where DISTRICT_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetAATAffBlock(string dist_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT BLOCK_CODE,BLOCK_NAME FROM AAT_BLOCK where DISTRICT_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetPHCName(string dist_code, string block_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT PHC_UHP_CODE,PHC_UHP_NAME FROM AAT_PHC_UHP where DISTRICT_CODE = ? and BLOCK_CODE =? and PHC_UHP_TYPE ='PHC'";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            cmd.Parameters.AddWithValue("@vBLOCK_CODE", block_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHSCName(string dist_code, string block_code)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT HSC_CODE,HSC_NAME FROM AAT_HSC where DISTRICT_CODE = ? and BLOCK_CODE =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vDISTRICT_CODE", dist_code);
            cmd.Parameters.AddWithValue("@vBLOCK_CODE", block_code);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string Wellness_Insert(WellnessBO objWelnessBO, string refnoprefix)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_WELLNESS_CHECKUP_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //CultureInfo cul = new CultureInfo("ru-RU");
            //DateTime dt = Convert.ToDateTime(objWelnessBO.COMPLAINT_DATE, cul);
            cmd.Parameters.AddWithValue("@vREFNO", objWelnessBO.REFNO);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", objWelnessBO.HOSPCODE);
            cmd.Parameters.AddWithValue("@vTPA_CODE", objWelnessBO.TPACODE);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objWelnessBO.PATIENT_NAME);
            if (objWelnessBO.DATE_OF_BIRTH.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", objWelnessBO.DATE_OF_BIRTH);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_OF_BIRTH", DBNull.Value);
            }
            if (objWelnessBO.AGE != 0)
            {
                cmd.Parameters.AddWithValue("@vAGE", objWelnessBO.AGE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE", DBNull.Value);
            }
            if (!(objWelnessBO.AGE_TIME.Equals("00")))
            {
                cmd.Parameters.AddWithValue("@vAGE_TIME", objWelnessBO.AGE_TIME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAGE_TIME", DBNull.Value);
            }
            //cmd.Parameters.AddWithValue("@vAGE_TIME", objWelnessBO.AGE_TIME);
            cmd.Parameters.AddWithValue("@vGENDER", objWelnessBO.GENDER);
            cmd.Parameters.AddWithValue("@vMOBILE", objWelnessBO.MOBILE);
            cmd.Parameters.AddWithValue("@vADDRESS", objWelnessBO.ADDRESS);
            cmd.Parameters.AddWithValue("@vPATIENT_VILLAGE", objWelnessBO.PATIENT_VILLAGE);
            cmd.Parameters.AddWithValue("@vPATIENT_TALUK", objWelnessBO.PATIENT_TALUK);
            cmd.Parameters.AddWithValue("@vPATIENT_DISTRICT", objWelnessBO.PATIENT_DISTRICT);
            cmd.Parameters.AddWithValue("@vPATIENT_STATE", objWelnessBO.PATIENT_STATE);
            cmd.Parameters.AddWithValue("@vPATIENT_COUNTRY", objWelnessBO.PATIENT_COUNTRY);
            cmd.Parameters.AddWithValue("@vPINCODE", objWelnessBO.PINCODE);
            cmd.Parameters.AddWithValue("@vLOCALITY_TYPE", objWelnessBO.LOCALITY_TYPE);
            if (objWelnessBO.AADHAARNO != 0)
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", objWelnessBO.AADHAARNO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vFAMILY_CARD_NO", objWelnessBO.FAMILY_CARD_NO);
            cmd.Parameters.AddWithValue("@vCMCHISTNNO", objWelnessBO.CMCHISTNNO);
            cmd.Parameters.AddWithValue("@vHMISNO", objWelnessBO.HMISNO);
            cmd.Parameters.AddWithValue("@vBLOCK", objWelnessBO.BLOCK);
            cmd.Parameters.AddWithValue("@vPHC", objWelnessBO.PHC);
            cmd.Parameters.AddWithValue("@vHSC", objWelnessBO.HSC);
            cmd.Parameters.AddWithValue("@vVHN", objWelnessBO.VHN);
            cmd.Parameters.AddWithValue("@vUSERROLE", objWelnessBO.USERROLE);
            cmd.Parameters.AddWithValue("@vSUBMIT_BY", objWelnessBO.SUBMIT_BY);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoprefix);

            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return refNo;
    }

    public DataTable GetWellness_Checkup( string refno, string aadhaarNo, string rationcardno, string patientName, string mobileNo, string urnno, string district, string localitytype, string villagetowncity, string taluk, string pincode, string gender, string hmisipno, string tpacode, string hospcode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {

            cmd = new SqlCommand("USP_WELLNESS_CHECKUP_FETCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@NoOfDays", noofdays);

            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
            }
            if (aadhaarNo.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", aadhaarNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", DBNull.Value);
            }
            if (rationcardno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vrationcardno", rationcardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vrationcardno", DBNull.Value);
            }
            if (patientName.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", patientName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", DBNull.Value);
            }

            if (mobileNo.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vMOBILE", mobileNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vMOBILE", DBNull.Value);
            }
            if (urnno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vurnno", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vurnno", DBNull.Value);
            }
            if (district.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vdistrict", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vdistrict", DBNull.Value);
            }
            if (localitytype.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vlocalitytype", localitytype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vlocalitytype", DBNull.Value);
            }
            if (villagetowncity.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vvillagetowncity", villagetowncity);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vvillagetowncity", DBNull.Value);
            }
            if (taluk.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vtaluk", taluk);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vtaluk", DBNull.Value);
            }
            if (pincode.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vpincode", pincode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vpincode", DBNull.Value);
            }
            if (gender.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vgender", gender);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vgender", DBNull.Value);
            }
            if (hmisipno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vhmisipno", hmisipno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vhmisipno", DBNull.Value);
            }
            if (hospcode.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vHOSP_CODE", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHOSP_CODE", DBNull.Value);
            }
            if (tpacode.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vTPA_CODE", tpacode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vTPA_CODE", DBNull.Value);
            }
            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string Wellness_ReportInsert(WellnessReportBO FitnessReportBO, string refnoprefix)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_WELLNESS_CHECKUPREPORT_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //CultureInfo cul = new CultureInfo("ru-RU");
            //DateTime dt = Convert.ToDateTime(objWelnessBO.COMPLAINT_DATE, cul);
            cmd.Parameters.AddWithValue("@vREFNO", FitnessReportBO.REFNO);
            cmd.Parameters.AddWithValue("@vREPORTREFNO", FitnessReportBO.REPORTREFNO);
            cmd.Parameters.AddWithValue("@vCHECKUP_HISTORYID", FitnessReportBO.CHECKUP_HISTORYID);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", FitnessReportBO.HOSPCODE);
            cmd.Parameters.AddWithValue("@vTPA_CODE", FitnessReportBO.TPACODE);
            cmd.Parameters.AddWithValue("@vHEIGHTS", FitnessReportBO.HEIGHTS);
            cmd.Parameters.AddWithValue("@vWEIGHTS", FitnessReportBO.WEIGHTS);
            cmd.Parameters.AddWithValue("@vBMI", FitnessReportBO.BMI);
            cmd.Parameters.AddWithValue("@vBP", FitnessReportBO.BP);
            cmd.Parameters.AddWithValue("@vBP1", FitnessReportBO.BP1);
            cmd.Parameters.AddWithValue("@vPR", FitnessReportBO.PR);
            cmd.Parameters.AddWithValue("@vRBS", FitnessReportBO.RBS);
            cmd.Parameters.AddWithValue("@vCANCER_CERVIX", FitnessReportBO.CANCER_CERVIX);
            cmd.Parameters.AddWithValue("@vCANCER_BREAST", FitnessReportBO.CANCER_BREAST);
            cmd.Parameters.AddWithValue("@vCANCER_ORAL", FitnessReportBO.CANCER_ORAL);
            cmd.Parameters.AddWithValue("@vEYE_ACUITYVISION", FitnessReportBO.EYE_ACUITYVISION);
            cmd.Parameters.AddWithValue("@vEYE_SCREENING", FitnessReportBO.EYE_SCREENING);
            cmd.Parameters.AddWithValue("@vEYE_SCREENING_TYPE", FitnessReportBO.EYE_SCREENING_TYPE);
            cmd.Parameters.AddWithValue("@vEYE_SCREENING_REMARKS", FitnessReportBO.EYE_SCREENING_REMARKS);
            cmd.Parameters.AddWithValue("@vSKIN_SCREENING", FitnessReportBO.SKIN_SCREENING);
            cmd.Parameters.AddWithValue("@vSKIN_SCREENING_TYPE", FitnessReportBO.SKIN_SCREENING_TYPE);
            cmd.Parameters.AddWithValue("@vSKIN_SCREENING_REMARKS", FitnessReportBO.SKIN_SCREENING_REMARKS);
            cmd.Parameters.AddWithValue("@vUSG_ABDOMEN", FitnessReportBO.USG);
            cmd.Parameters.AddWithValue("@vUSG_ABDOMEN_TYPE", FitnessReportBO.USG_TYPE);
            cmd.Parameters.AddWithValue("@vUSG_ABDOMEN_REMARKS", FitnessReportBO.USG_REMARKS);
            cmd.Parameters.AddWithValue("@vECG", FitnessReportBO.ECG);
            cmd.Parameters.AddWithValue("@vECG_TYPE", FitnessReportBO.ECG_TYPE);
            cmd.Parameters.AddWithValue("@vECG_REMARKS", FitnessReportBO.ECG_REMARKS);
            cmd.Parameters.AddWithValue("@vOTHERS", FitnessReportBO.OTHERS);
            if (FitnessReportBO.DATEOFVISIT.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATEOFVISIT", FitnessReportBO.DATEOFVISIT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATEOFVISIT", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vBLOOD_COUNT", FitnessReportBO.BLOOD_COUNT);
            cmd.Parameters.AddWithValue("@vDIFFERENTIAL_COUNT_N", FitnessReportBO.DIFFERENTIAL_COUNT_N);
            cmd.Parameters.AddWithValue("@vDIFFERENTIAL_COUNT_E", FitnessReportBO.DIFFERENTIAL_COUNT_E);
            cmd.Parameters.AddWithValue("@vDIFFERENTIAL_COUNT_L", FitnessReportBO.DIFFERENTIAL_COUNT_L);
            cmd.Parameters.AddWithValue("@vDIFFERENTIAL_COUNT_M", FitnessReportBO.DIFFERENTIAL_COUNT_M);
            cmd.Parameters.AddWithValue("@vDIFFERENTIAL_COUNT_B", FitnessReportBO.DIFFERENTIAL_COUNT_B);
            cmd.Parameters.AddWithValue("@vHEMOGLOBIN", FitnessReportBO.HEMOGLOBIN);
            cmd.Parameters.AddWithValue("@vBLOOD_CHOLESTEROL", FitnessReportBO.BLOOD_CHOLESTEROL);
            cmd.Parameters.AddWithValue("@vBLOOD_CREATININE", FitnessReportBO.BLOOD_CREATININE);
            cmd.Parameters.AddWithValue("@vBLOOD_GROUPING_AND_TYPING", FitnessReportBO.BLOOD_GROUPING_AND_TYPING);
            cmd.Parameters.AddWithValue("@vPERIPHERAL_SMEAR", FitnessReportBO.PERIPHERAL_SMEAR);
            cmd.Parameters.AddWithValue("@vSPUTUM_MICROSCOPY", FitnessReportBO.SPUTUM_MICROSCOPY);
            cmd.Parameters.AddWithValue("@vURINE_ALBUMIN", FitnessReportBO.URINE_ALBUMIN);
            cmd.Parameters.AddWithValue("@vURINE_SUGAR", FitnessReportBO.URINE_SUGAR);
            cmd.Parameters.AddWithValue("@vURINE_DEPOSITS", FitnessReportBO.URINE_DEPOSITS);
            cmd.Parameters.AddWithValue("@vX_RAY", FitnessReportBO.X_RAY);
            cmd.Parameters.AddWithValue("@vX_RAY_TYPE", FitnessReportBO.X_RAY_TYPE);
            cmd.Parameters.AddWithValue("@vX_RAY_REMARKS", FitnessReportBO.X_RAY_REMARKS);
            cmd.Parameters.AddWithValue("@vGENERAL_EXAMINATION", FitnessReportBO.GENERAL_EXAMINATION);
            if (FitnessReportBO.REVIEW_DATE.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vREVIEW_DATE", FitnessReportBO.REVIEW_DATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREVIEW_DATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vUSERROLE", FitnessReportBO.USERROLE);
            cmd.Parameters.AddWithValue("@vSUBMIT_BY", FitnessReportBO.SUBMIT_BY);
            if (FitnessReportBO.SUBMIT_DATE.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vSUBMIT_DATE", FitnessReportBO.SUBMIT_DATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSUBMIT_DATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vSUBMIT_STATUS", FitnessReportBO.SUBMIT_STATUS);
            cmd.Parameters.AddWithValue("@vREPORTREFNOPREFIX", refnoprefix);
            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REPORTREFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return refNo;
    }

    public DataSet GetWellnessrDisplay(string Refno, string ReportRefno, string usergroup)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet WellnessData = null;
        try
        {
            if (usergroup.Equals("DPH"))
            {
                cmd = new SqlCommand("USP_WELLNESS_DISPLAY_DPH", conn1);
            }
            else
            {
                cmd = new SqlCommand("USP_WELLNESS_DISPLAY", conn1);
            }
            
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vRefNo", Refno);
            cmd.Parameters.AddWithValue("@vReportRefno", ReportRefno);
            //cmd.Parameters.AddWithValue("@vAadhaarNo", AadhaarNo);
            da = new SqlDataAdapter(cmd);
            WellnessData = new DataSet();
            da.Fill(WellnessData);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
        }
        return WellnessData;
    }

    public DataTable GetWellness_CheckupReport(Int16 noofdays, string refno, string aadhaarno, string patientname, string mobileno, string reportrefno, string hospcode, string tpacode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {

            cmd = new SqlCommand("USP_WELLNESS_CHECKUPREPORT_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NoOfDays", noofdays);

            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
            }

            if (aadhaarno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", aadhaarno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vAADHAARNO", DBNull.Value);
            }

            if (patientname.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", patientname);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", DBNull.Value);
            }

            if (mobileno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vMOBILE", mobileno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vMOBILE", DBNull.Value);
            }
            if (reportrefno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vREPORTREFNO", reportrefno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREPORTREFNO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vhospcode", hospcode);
            if (!tpacode.Equals("All"))
            {
                cmd.Parameters.AddWithValue("@vtpacode", tpacode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vtpacode", DBNull.Value);
            }
            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getUserGroupAAtHospDetails(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();
        try
        {
            cmd = new SqlCommand("select SERVICETYPE,DEPARTMENT,DISTRICT_CODE,BLOCK_CODE from masteraat where AATCODE =@userid ", conn1);
            //cmd.Parameters.AddWithValue("@hospcode", hospcode);
            cmd.Parameters.AddWithValue("@userid", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable GetReportInbox(string entitycode, string district, string hospcode, string status, string FromDate, string ToDate, string refno, string mobileNo, string patientName, string reportrefno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_WELLNESS_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vTpaCode", entitycode);
            if (!district.Equals("Select District"))
            {
                cmd.Parameters.AddWithValue("@vDistrict", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDistrict", DBNull.Value);
            }
            if (!hospcode.Equals("Select Hospital"))
            {
                cmd.Parameters.AddWithValue("@vHospCode", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHospCode", DBNull.Value);
            }
            if (!status.Equals("Select Status"))
            {
                cmd.Parameters.AddWithValue("@vStatus", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vStatus", DBNull.Value);
            }
            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vFromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vFromDate", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vEndDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vEndDate", DBNull.Value);
            }
            if (refno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
            } 

            if (patientName.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", patientName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", DBNull.Value);
            }

            if (mobileNo.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vMOBILE", mobileNo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vMOBILE", DBNull.Value);
            }
            if (reportrefno.Length >= 3)
            {
                cmd.Parameters.AddWithValue("@vREPORTREFNO", reportrefno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREPORTREFNO", DBNull.Value);
            }

            cmd.CommandTimeout = 3000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
}