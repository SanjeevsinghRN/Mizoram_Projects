using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;
/// <summary>
/// Summary description for CallCenterDal
/// </summary>
public class HighEndDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    public HighEndDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }


    public DataTable getHighEndPackagesByHospCode(string payercode, string providercode, string meetingHeldAtNo)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        string sql = "";
        try
        {
            sql = "select R.PROCEDURENAME ,ppa.GRADE_RATES, ppa.PROCEDURECODE, R.CONSULTANT1,R.CONSULTANT2,R.CONSULTANT3, R.CONSULTANT4,R.CONSULTANT5,R.CONSULTANT6 " +
                     " , convert(varchar(30),ppa.GRADE_RATES) + '€' + R.CONSULTANT1 + '€' +  R.CONSULTANT2 + '€' + R.CONSULTANT3 + '€' + R.CONSULTANT4 + '€' +  R.CONSULTANT5 + '€' + R.CONSULTANT6 + '€' + ppa.PROCEDURECODE AS RATE_CONSULTANT" +
                     " from HIGHEND_COMMITTEE_MEETING R with (nolock) "+
                     " INNER JOIN PayerPackageBuffer pb with (nolock) on pb.ProcedureName=R.PROCEDURENAME AND PB.EntityCode=R.TPACODE and IsCommtAppReq=1 and pb.healthschemeid=( select top 1 UID from PAYER_HEALTHSCHEME where ENTITYCODE=pb.EntityCode and r.submitted_Date between fromdate and todate order by TODATE desc) " +
                     " inner join PAYER_PROVIDER_PROCEDURE_AFFILIATION ppa with (nolock) on ppa.PAYERCODE=pb.EntityCode and ppa.PROCEDURECODE= pb.ProcedureCode "+
                     " inner join PACKAGERATE_GRADE g with (nolock) on g.PAYERCODE=pb.EntityCode and g.PROVIDERCODE=ppa.PROVIDERCODE and g.GRADE=ppa.PROVIDER_GRADE "+
                     " where R.AVAILABLE=1 and R.TPACODE=@PAYERCODE and ppa.PROVIDERCODE=@PROVIDERCODE " +
                     " AND R.MEETING_HELDAT_NO=@meetingHeldAtNo";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@meetingHeldAtNo", meetingHeldAtNo);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public void getHighEndPackages(string payercode, string providercode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;

        string sql = "";
        string cachekey = payercode + providercode + "_HPR";
        try
        {
            sql = "select distinct p.PROCEDURECODE,p.PROCEDURE_DESCRIPTION,ppa.GRADE_RATES,isnull(pb.IsCommtAppReq,0)IsCommiteApp " +
                    " from PACKAGEDESCRIPTION p  with (nolock) " +
                    " inner Join PayerPackageBuffer pb with (nolock) On pb.ProcedureCode=p.PROCEDURECODE And pb.EntityCode=p.PAYERCODE And pb.isEnabled=1 and pb.IsCommtAppReq=1  " +
                    " And HEALTHSCHEMEID=(select top 1 UID from PAYER_HEALTHSCHEME where ENTITYCODE=p.PAYERCODE order by TODATE desc)  " +
                    " inner join PAYER_PROVIDER_PROCEDURE_AFFILIATION ppa with (nolock) on ppa.PAYERCODE=p.PAYERCODE and ppa.PROCEDURECODE= p.PROCEDURECODE  " +
                    " inner join PACKAGERATE_GRADE g with (nolock) on g.PAYERCODE=p.PAYERCODE and g.PROVIDERCODE=ppa.PROVIDERCODE and g.GRADE=ppa.PROVIDER_GRADE  " +
                    " Where p.PAYERCODE=? and ppa.PROVIDERCODE=? ORDER BY p.PROCEDURECODE ASC ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.Add("PAYERCODE", payercode);
            cmd.Parameters.Add("PROVIDERCODE", providercode);
            adpt = new OleDbDataAdapter(cmd);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        //return dt;
    }

    public DataTable GetUsersByUserRole(string entitycode, string userrole)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {

            string sql = "select userid,username from logindetails with (nolock) where entitycode=@entityCode and userrole=@userrole";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@entityCode", entitycode);
            cmd.Parameters.AddWithValue("@userrole", userrole);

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

    public DataTable GetHighEndPackages(string mode, string entitycode, string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            if (mode == "available")
            {
                string sql = "select R.COMMITTEE_MEETING_ID,R.COMMITTEE_MEETING_DATE,R.TPACODE,T.TPANAME, R.PROCEDURENAME,CONSULTANT1,CONSULTANT2,CONSULTANT3,CONSULTANT4,CONSULTANT5,CONSULTANT6 " +
                            " from HIGHEND_COMMITTEE_MEETING R with (nolock) "+
                            " INNER JOIN PayerPackageBuffer pb with (nolock) on pb.ProcedureName=R.PROCEDURENAME AND PB.EntityCode=R.TPACODE and isEnabled=1 and IsCommtAppReq=1 and pb.HEALTHSCHEMEID=( select top 1 UID from PAYER_HEALTHSCHEME where ENTITYCODE=pb.EntityCode and R.SUBMITTED_DATE between fromdate and todate order by TODATE desc) " +
                            " inner join MASTERTPA T on T.TPACODE = R.TPACODE"+
                            " where R.AVAILABLE=1 and R.TPACODE=@entityCode" +
                            " AND MEETING_HELDAT_NO=@heldAtNo";

                cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@entityCode", entitycode);
                cmd.Parameters.AddWithValue("@heldAtNo", refno);
            }
            else if (mode == "new")
            {
                string sql = "SELECT  A.ProcedureName, 0 AVAILABLE, '' CONSULTANT1,'' CONSULTANT2,'' CONSULTANT3, '' CONSULTANT4,'' CONSULTANT5,'' CONSULTANT6 FROM PayerPackageBuffer A with (nolock) " +
                            " WHERE A.isEnabled=1 and A.IsCommtAppReq=1 and A.HEALTHSCHEMEID=(select top 1 UID from PAYER_HEALTHSCHEME with (nolock) where ENTITYCODE=A.EntityCode and getdate() between fromdate and todate order by TODATE desc) AND A.EntityCode=@VentityCode";

                cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@VentityCode", entitycode);
            }            
            else
            {
                string sql = "SELECT  A.ProcedureName,B.AVAILABLE,B.CONSULTANT1,B.CONSULTANT2,B.CONSULTANT3,B.CONSULTANT4,B.CONSULTANT5,B.CONSULTANT6 FROM PayerPackageBuffer A with (nolock) " +
                            " LEFT JOIN (SELECT * FROM  HIGHEND_COMMITTEE_MEETING with (nolock) " +
                            " WHERE TPACODE=@entityCode and MEETING_HELDAT_NO=@heldAtNo) B ON A.ProcedureName=B.PROCEDURENAME " +
                            " WHERE A.isEnabled=1 and A.IsCommtAppReq=1 and A.HEALTHSCHEMEID=(select top 1 UID from PAYER_HEALTHSCHEME with (nolock) where ENTITYCODE=A.EntityCode and B.SUBMITTED_DATE between fromdate and todate order by TODATE desc) AND A.EntityCode=@VentityCode";

                cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@entityCode", entitycode);
                cmd.Parameters.AddWithValue("@heldAtNo", refno);
                cmd.Parameters.AddWithValue("@VentityCode", entitycode);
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

    public DataTable getMeetingHeldAt(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "select t.TPANAME, a.*, " +
                         " convert(varchar(10),convert(date,SUBMITTED_DATE,101),103)+' '+RIGHT(convert(varchar, convert(datetime, SUBMITTED_DATE,101),100),7) SUBMITTED_DATE1, " +
                         " convert(varchar(10),convert(date, a.COMMITTEE_MEETING_DATE,101),103) COMMITTEE_MEETING_DATE1 " +
                         " from HIGHEND_COMMITTEE_MEETING_HELDAT a with (nolock) " +
                         " inner join MASTERTPA t with (nolock) on t.tpacode = a.TPACODE " +
                         " where a.MEETING_HELDAT_NO=@vRefno";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@vRefno", refno);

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

    public DataTable getHighEndLastHistory(string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string sql = "select * from HIGHEND_DRAFT V with (nolock) where V.REFNO=@refno AND V.HISTORYID = (SELECT MAX(X.HISTORYID) FROM HIGHEND_DRAFT X WHERE X.REFNO=V.REFNO)";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@refno", refno);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public string SaveHighEndDraft(HighEndDraftBO objHighEndBO, string refnoPrefix)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@tpa_request", objHighEndBO.TPA_REQUEST);
            cmd.Parameters.AddWithValue("@COMMITTEE_MEETING_DATE", objHighEndBO.COMMITTEE_MEETING_DATE);
            cmd.Parameters.AddWithValue("@MEETING_HELDAT_ID", objHighEndBO.MEETING_HELDAT_ID);

            cmd.Parameters.AddWithValue("@vREFNO", objHighEndBO.REFNO);
            cmd.Parameters.AddWithValue("@PR_TPAID", objHighEndBO.PR_TPAID);
            cmd.Parameters.AddWithValue("@FAMILY_CARD_NO", objHighEndBO.FAMILY_CARD_NO);

            if (objHighEndBO.AADHAR_CARD_NO.Length > 3)
            {
                cmd.Parameters.AddWithValue("@AADHAR_CARD_NO", objHighEndBO.AADHAR_CARD_NO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@AADHAR_CARD_NO", DBNull.Value);
            }
            
            cmd.Parameters.AddWithValue("@TPA_CODE", objHighEndBO.TPA_CODE);
            cmd.Parameters.AddWithValue("@HOSP_CODE", objHighEndBO.HOSP_CODE);
            cmd.Parameters.AddWithValue("@PAYER_ZONE", objHighEndBO.PAYER_ZONE);

            if (objHighEndBO.FAMILY_CARD_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILY_CARD_TYPE", objHighEndBO.FAMILY_CARD_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_CARD_TYPE", DBNull.Value);
            }

            if (objHighEndBO.FAMILY_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FAMILY_TYPE", objHighEndBO.FAMILY_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_TYPE", DBNull.Value);
            }


            if (objHighEndBO.ENROLMENTTYPE > 0)
            {
                cmd.Parameters.AddWithValue("@ENROLMENTTYPE", objHighEndBO.ENROLMENTTYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ENROLMENTTYPE", DBNull.Value);
            }

            if (objHighEndBO.FAMILY_HEAD_NAME.Length > 0 )
            {
                cmd.Parameters.AddWithValue("@FAMILY_HEAD_NAME", objHighEndBO.FAMILY_HEAD_NAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FAMILY_HEAD_NAME", DBNull.Value);
            }

            if (objHighEndBO.PATIENT_VILLAGE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_VILLAGE", objHighEndBO.PATIENT_VILLAGE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_VILLAGE", DBNull.Value);
            }

            if (objHighEndBO.PATIENT_TALUK.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_TALUK", objHighEndBO.PATIENT_TALUK);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_TALUK", DBNull.Value);
            }

            if (objHighEndBO.PATIENT_DISTRICT.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_DISTRICT", objHighEndBO.PATIENT_DISTRICT);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_DISTRICT", DBNull.Value);
            }

            if (objHighEndBO.PATIENT_STATE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_STATE", objHighEndBO.PATIENT_STATE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_STATE", DBNull.Value);
            }

            if (objHighEndBO.PATIENT_COUNTRY.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PATIENT_COUNTRY", objHighEndBO.PATIENT_COUNTRY);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PATIENT_COUNTRY", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@PINCODE", objHighEndBO.PINCODE);
            cmd.Parameters.AddWithValue("@ADDRESS", objHighEndBO.ADDRESS);
            cmd.Parameters.AddWithValue("@PATIENT_NAME", objHighEndBO.PATIENT_NAME);

            if (objHighEndBO.FATHER_NAME.Length > 0)
            {
                cmd.Parameters.AddWithValue("@FATHER_NAME", objHighEndBO.FATHER_NAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@FATHER_NAME", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@AGE", objHighEndBO.AGE);
            cmd.Parameters.AddWithValue("@AGE_TIME", objHighEndBO.AGE_TIME);

            if (objHighEndBO.DATE_OF_BIRTH.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", objHighEndBO.DATE_OF_BIRTH);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DATE_OF_BIRTH", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@GENDER", objHighEndBO.GENDER);
            cmd.Parameters.AddWithValue("@CASTE", objHighEndBO.CASTE);
            cmd.Parameters.AddWithValue("@RELATION_WITH_HEAD", objHighEndBO.RELATION_WITH_HEAD);

            if (objHighEndBO.MARITAL_STATUS.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MARITAL_STATUS", objHighEndBO.MARITAL_STATUS);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MARITAL_STATUS", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@IS_CHILD", objHighEndBO.IS_CHILD);
            cmd.Parameters.AddWithValue("@MOBILE", objHighEndBO.MOBILE);
            cmd.Parameters.AddWithValue("@EMAIL", objHighEndBO.EMAIL);            

            //cmd.Parameters.AddWithValue("@UPLOAD_FILE1", objHighEndBO.UPLOAD_FILE1);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE2", objHighEndBO.UPLOAD_FILE2);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE3", objHighEndBO.UPLOAD_FILE3);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE4", objHighEndBO.UPLOAD_FILE4);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE5", objHighEndBO.UPLOAD_FILE5);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE1_REMARKS", objHighEndBO.UPLOAD_FILE1_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE2_REMARKS", objHighEndBO.UPLOAD_FILE2_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE3_REMARKS", objHighEndBO.UPLOAD_FILE3_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE4_REMARKS", objHighEndBO.UPLOAD_FILE4_REMARKS);
            //cmd.Parameters.AddWithValue("@UPLOAD_FILE5_REMARKS", objHighEndBO.UPLOAD_FILE5_REMARKS);


            if (objHighEndBO.REMARKS.Length > 3)
            {
                cmd.Parameters.AddWithValue("@REMARKS", objHighEndBO.REMARKS);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REMARKS", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@PACKAGE_PRO", objHighEndBO.PACKAGE_PRO);
            cmd.Parameters.AddWithValue("@PACKAGE_RATE", objHighEndBO.PACKAGE_RATE);

            if (objHighEndBO.DONOR_NAME.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DONOR_NAME", objHighEndBO.DONOR_NAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_NAME", DBNull.Value);
            }

            if (objHighEndBO.DONOR_FATHERNAME.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DONOR_FATHERNAME", objHighEndBO.DONOR_FATHERNAME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_FATHERNAME", DBNull.Value);
            }

            if (objHighEndBO.DONOR_RELATION.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DONOR_RELATION", objHighEndBO.DONOR_RELATION);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_RELATION", DBNull.Value);
            }

            if (objHighEndBO.DONOR_DATE_OF_BIRTH.Length > 3)
            {
                cmd.Parameters.AddWithValue("@DONOR_DATE_OF_BIRTH", objHighEndBO.DONOR_DATE_OF_BIRTH);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_DATE_OF_BIRTH", DBNull.Value);
            }


            if (objHighEndBO.DONOR_AGE !=0 )
            {
                cmd.Parameters.AddWithValue("@DONOR_AGE", objHighEndBO.DONOR_AGE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_AGE", DBNull.Value);
            }

            if (objHighEndBO.DONOR_AGE_TIME.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DONOR_AGE_TIME", objHighEndBO.DONOR_AGE_TIME);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_AGE_TIME", DBNull.Value);
            }

            if (objHighEndBO.DONOR_GENDER.Length > 0)
            {
                cmd.Parameters.AddWithValue("@DONOR_GENDER", objHighEndBO.DONOR_GENDER);
            }
            else
            {
                cmd.Parameters.AddWithValue("@DONOR_GENDER", DBNull.Value);
            }

            if (objHighEndBO.TRANSPLANT_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@TRANSPLANT_TYPE", objHighEndBO.TRANSPLANT_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TRANSPLANT_TYPE", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@CONSULTANT1", objHighEndBO.CONSULTANT1);
            cmd.Parameters.AddWithValue("@CONSULTANT2", objHighEndBO.CONSULTANT2);

            if (objHighEndBO.CONSULTANT3.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CONSULTANT3", objHighEndBO.CONSULTANT3);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CONSULTANT3", DBNull.Value);
            }

            if (objHighEndBO.CONSULTANT4.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CONSULTANT4", objHighEndBO.CONSULTANT4);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CONSULTANT4", DBNull.Value);
            }

            if (objHighEndBO.CONSULTANT5.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CONSULTANT5", objHighEndBO.CONSULTANT5);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CONSULTANT5", DBNull.Value);
            }

            if (objHighEndBO.CONSULTANT6.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CONSULTANT6", objHighEndBO.CONSULTANT6);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CONSULTANT6", DBNull.Value);
            }

            if (objHighEndBO.BMT_SETTING.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BMT_SETTING", objHighEndBO.BMT_SETTING);
            }
            else
            {
                cmd.Parameters.AddWithValue("@BMT_SETTING", DBNull.Value);
            }
            if (objHighEndBO.BMT_TYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BMT_TYPE", objHighEndBO.BMT_TYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@BMT_TYPE", DBNull.Value);
            }
            if (objHighEndBO.BMT_SUBTYPE.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BMT_SUBTYPE", objHighEndBO.BMT_SUBTYPE);
            }
            else
            {
                cmd.Parameters.AddWithValue("@BMT_SUBTYPE", DBNull.Value);
            }
            if (objHighEndBO.STAGE_SETTING.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STAGE_SETTING", objHighEndBO.STAGE_SETTING);
            }
            else
            {
                cmd.Parameters.AddWithValue("@STAGE_SETTING", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@SUBMITTED_BY", objHighEndBO.SUBMITTED_BY); 
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoPrefix);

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

    public void SaveHighEndInvestigation(string refno, string hid, DataTable dtInvestigation)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_INSERT_INVESTIGATION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_INVESTIGATION", SqlDbType.Structured);
            param1.Value = dtInvestigation;
           
            conn1.Open();
            cmd.ExecuteNonQuery();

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
    }
    public void SaveHighEndDraftFiles(HighEndDraftBO objHighEndBO, string refno)
    {
        OleDbCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE HIGHEND_DRAFT SET UPLOAD_FILE1=?,UPLOAD_FILE2 =?,UPLOAD_FILE3 =?,UPLOAD_FILE4 =?,UPLOAD_FILE5 =?,UPLOAD_FILE6 =?,UPLOAD_FILE1_REMARKS=?,UPLOAD_FILE2_REMARKS=?,UPLOAD_FILE3_REMARKS=?,UPLOAD_FILE4_REMARKS=?,UPLOAD_FILE5_REMARKS=?,UPLOAD_FILE6_REMARKS=? WHERE REFNO=? and HISTORYID =(select MAX(x.historyId) from HIGHEND_DRAFT x where x.REFNO=HIGHEND_DRAFT.REFNO)";
            Cmd = new OleDbCommand(SaveFilequery, conn);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objHighEndBO.UPLOAD_FILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objHighEndBO.UPLOAD_FILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3", objHighEndBO.UPLOAD_FILE3);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4", objHighEndBO.UPLOAD_FILE4);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5", objHighEndBO.UPLOAD_FILE5);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE6", objHighEndBO.UPLOAD_FILE6);

            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objHighEndBO.UPLOAD_FILE1_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objHighEndBO.UPLOAD_FILE2_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3_REMARKS", objHighEndBO.UPLOAD_FILE3_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4_REMARKS", objHighEndBO.UPLOAD_FILE4_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5_REMARKS", objHighEndBO.UPLOAD_FILE5_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE6_REMARKS", objHighEndBO.UPLOAD_FILE6_REMARKS);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    // commented by raju at 2nd May 2024
    /*
    public void SaveHighEndDraftFiles(HighEndDraftBO objHighEndBO, string refno)
    {
        OleDbCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE HIGHEND_DRAFT SET UPLOAD_FILE1=?,UPLOAD_FILE2 =?,UPLOAD_FILE3 =?,UPLOAD_FILE4 =?,UPLOAD_FILE5 =?,UPLOAD_FILE1_REMARKS=?,UPLOAD_FILE2_REMARKS=?,UPLOAD_FILE3_REMARKS=?,UPLOAD_FILE4_REMARKS=?,UPLOAD_FILE5_REMARKS=? WHERE REFNO=? and HISTORYID =(select MAX(x.historyId) from HIGHEND_DRAFT x where x.REFNO=HIGHEND_DRAFT.REFNO)";
            Cmd = new OleDbCommand(SaveFilequery, conn);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objHighEndBO.UPLOAD_FILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objHighEndBO.UPLOAD_FILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3", objHighEndBO.UPLOAD_FILE3);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4", objHighEndBO.UPLOAD_FILE4);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5", objHighEndBO.UPLOAD_FILE5);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objHighEndBO.UPLOAD_FILE1_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objHighEndBO.UPLOAD_FILE2_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3_REMARKS", objHighEndBO.UPLOAD_FILE3_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4_REMARKS", objHighEndBO.UPLOAD_FILE4_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5_REMARKS", objHighEndBO.UPLOAD_FILE5_REMARKS);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }
    */

    //public void SaveHighEndByValidator(string refno, string hid, string userid, string valRemarks)
    //{
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("USP_HIGHEND_SAVEBY_VALIDATOR", conn1);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.AddWithValue("@REFNO", refno);
    //        cmd.Parameters.AddWithValue("@HID", hid);
    //        cmd.Parameters.AddWithValue("@userid", userid);
    //        cmd.Parameters.AddWithValue("@valRemarks", valRemarks);
    //        conn1.Open();
    //        cmd.ExecuteNonQuery();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (conn1.State != ConnectionState.Closed)
    //        {
    //            conn1.Close();
    //        }
    //    }
    //}

    public void SaveHighEndByUserRole(string userrole, string userid, string status, string remarks, Int64 appAmount, HighEndDraftBO objHighEndDraftBO, string diagnosis)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_SAVEBY_USERROLE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERROLE", userrole);
            cmd.Parameters.AddWithValue("@REFNO", objHighEndDraftBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHighEndDraftBO.HISTORYID);
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@STATUS", status);
            cmd.Parameters.AddWithValue("@REMARKS", remarks);

            if(appAmount > 0)
                 cmd.Parameters.AddWithValue("@AMOUNT", appAmount);
            else
                cmd.Parameters.AddWithValue("@AMOUNT", DBNull.Value);

            if (objHighEndDraftBO.CM_CELL_PETITION_NO.Length > 0)
                cmd.Parameters.AddWithValue("@CM_CELL_PETITION_NO", objHighEndDraftBO.CM_CELL_PETITION_NO);
            else
                cmd.Parameters.AddWithValue("@CM_CELL_PETITION_NO", DBNull.Value);

            if (objHighEndDraftBO.PRESENTING_COMPLAINT.Length > 0)
                cmd.Parameters.AddWithValue("@PRESENTING_COMPLAINT", objHighEndDraftBO.PRESENTING_COMPLAINT);
            else
                cmd.Parameters.AddWithValue("@PRESENTING_COMPLAINT", DBNull.Value);

            if (objHighEndDraftBO.SIGNIFICANT_PAST_ILLNESS.Length > 0)
                cmd.Parameters.AddWithValue("@SIGNIFICANT_PAST_ILLNESS", objHighEndDraftBO.SIGNIFICANT_PAST_ILLNESS);
            else
                cmd.Parameters.AddWithValue("@SIGNIFICANT_PAST_ILLNESS", DBNull.Value);

            if (objHighEndDraftBO.POSITIVE_CLINICAL_FINDINGS.Length > 0)
                cmd.Parameters.AddWithValue("@POSITIVE_CLINICAL_FINDINGS", objHighEndDraftBO.POSITIVE_CLINICAL_FINDINGS);
            else
                cmd.Parameters.AddWithValue("@POSITIVE_CLINICAL_FINDINGS", DBNull.Value);

            if (objHighEndDraftBO.PROVISIONAL_DIAGNOSIS.Length > 0)
                cmd.Parameters.AddWithValue("@PROVISIONAL_DIAGNOSIS", objHighEndDraftBO.PROVISIONAL_DIAGNOSIS);
            else
                cmd.Parameters.AddWithValue("@PROVISIONAL_DIAGNOSIS", DBNull.Value);

            if (objHighEndDraftBO.INVESTIGATION_DIAGNOSIS.Length > 0)
                cmd.Parameters.AddWithValue("@INVESTIGATION_DIAGNOSIS", objHighEndDraftBO.INVESTIGATION_DIAGNOSIS);
            else
                cmd.Parameters.AddWithValue("@INVESTIGATION_DIAGNOSIS", DBNull.Value);

            if (objHighEndDraftBO.DECLARTION_BY_TREATING_CONSULTANT.Length > 0)
                cmd.Parameters.AddWithValue("@DECLARTION_BY_TREATING_CONSULTANT", objHighEndDraftBO.DECLARTION_BY_TREATING_CONSULTANT);
            else
                cmd.Parameters.AddWithValue("@DECLARTION_BY_TREATING_CONSULTANT", DBNull.Value);

            if (objHighEndDraftBO.BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT.Length > 0)
                cmd.Parameters.AddWithValue("@BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT", objHighEndDraftBO.BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT);
            else
                cmd.Parameters.AddWithValue("@BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT", DBNull.Value);           

            if (objHighEndDraftBO.STAGE_LEVEL.Length > 0)
                cmd.Parameters.AddWithValue("@STAGE_LEVEL", objHighEndDraftBO.STAGE_LEVEL);
            else
                cmd.Parameters.AddWithValue("@STAGE_LEVEL", DBNull.Value);

            if (objHighEndDraftBO.STAGE.Length > 0)
                cmd.Parameters.AddWithValue("@STAGE", objHighEndDraftBO.STAGE);
            else
                cmd.Parameters.AddWithValue("@STAGE", DBNull.Value);

            if (diagnosis.Length > 0)
                cmd.Parameters.AddWithValue("@DIAGNOSIS", diagnosis);
            else
                cmd.Parameters.AddWithValue("@DIAGNOSIS", DBNull.Value);

            if (objHighEndDraftBO.BMT_TYPE.Length > 0)
                cmd.Parameters.AddWithValue("@BMT_TYPE", objHighEndDraftBO.BMT_TYPE);
            else
                cmd.Parameters.AddWithValue("@BMT_TYPE", DBNull.Value);

            if (objHighEndDraftBO.BMT_SUBTYPE.Length > 0)
                cmd.Parameters.AddWithValue("@BMT_SUBTYPE", objHighEndDraftBO.BMT_SUBTYPE);
            else
                cmd.Parameters.AddWithValue("@BMT_SUBTYPE", DBNull.Value);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetHighEndInbox(Int16 noofdays, string entitycode, string userrole, string btnType, string hospcode, string tpazone, string refno, string status, string userid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_HIGHEND_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);

            if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }

            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@HospCode", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpazone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@REFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REFNO", DBNull.Value);
            }          
            
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Status", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Status", DBNull.Value);
            }

            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@UserID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UserID", DBNull.Value);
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

    public DataTable GetHighEndCorpusAmount(Int16 noofDays, string entitycode, string userrole, string btnType, string hospcode, string tpazone, string refno, string Package, string userid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unsubmitted";

            cmd = new SqlCommand("USP_HIGHEND_CORPUS_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);

            if (entitycode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }

            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@HospCode", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            if (tpazone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpazone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@REFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REFNO", DBNull.Value);
            }

            if (Package.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Package", Package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Package", DBNull.Value);
            }

            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@UserID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UserID", DBNull.Value);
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

    public DataTable GetHighEndInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (entitycode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());

            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Status", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Status", DBNull.Value);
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

    public DataTable GetHighEndCorpusAmountInboxSearch(string entitycode, string userrole, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string package)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_CORPUS_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (entitycode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EntityCode", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());

            if (refno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@RefNo", DBNull.Value);
            }

            if (name.Length > 2)
            {
                cmd.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Name", DBNull.Value);
            }

            if (urnno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@UrnNo", urnno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UrnNo", DBNull.Value);
            }

            if (cardno.Length > 2)
            {
                cmd.Parameters.AddWithValue("@CardNo", cardno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@CardNo", DBNull.Value);
            }

            if (tpaZone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@TpaZone", tpaZone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TpaZone", DBNull.Value);
            }

            if (hospCode.Length == 0 || hospCode.ToLower() == "all")
            {
                cmd.Parameters.AddWithValue("@HospCode", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HospCode", hospCode);
            }

            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Package", DBNull.Value);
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

    public DataSet GetHighEndDisplay(string refNo, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_DISPLAY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", refNo);
            cmd.Parameters.AddWithValue("@vHISTORYID", hid);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataSet();
            da.Fill(preauthData);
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
        return preauthData;
    }

    public DataTable GetPackageInvestigation(string entitycode, string patient_type, string procedure, string refno, string hid)
    {
        DataTable dtTable = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT  A.INVESTIGATION_ID,A.PATIENT_TYPE,A.PROCEDURENAME,p.PROCEDURE_DESCRIPTION,A.TESTNAME, B.AVAILABLE, B.TESTDATE, convert(varchar(15),B.TESTDATE,103) TESTDATE1, B.RESULT ,B.REMARKS, B.DOCUMENT1, B.REFNO,B.HISTORYID FROM PACKAGE_INVESTIGATION A with (nolock) " +
                " inner join PACKAGEDESCRIPTION p with (nolock) on p.PROCEDURE_DESCRIPTION=a.PROCEDURENAME and p.PAYERCODE=a.entitycode " +
                " LEFT JOIN ( SELECT * FROM  HIGHEND_PACKAGE_INVESTIGATION with (nolock) WHERE REFNO=@vRefNo and HISTORYID=@vHid ) B " +
                " ON  A.PATIENT_TYPE = B.PATIENT_TYPE  and p.PROCEDURE_DESCRIPTION = B.PACKAGE_PRO and A.TESTNAME = B.TESTNAME  " +
                " WHERE A.ENTITYCODE=@ventitycode and A.PATIENT_TYPE=@vpatient_type and p.PROCEDURE_DESCRIPTION=@vprocedure AND ((@REFNO IS NULL AND ACTIVE='Y') OR (@REFNO IS NOT NULL))";

            cmd = new SqlCommand("USP_HIGHEND_PACKAGE_INVESTIGATION_GET", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vRefNo", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vRefNo", DBNull.Value);
            }
            if (hid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vHid", hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHid", DBNull.Value);
            }

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vpatient_type", patient_type);
            cmd.Parameters.AddWithValue("@vprocedure", procedure);

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dtTable);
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
        return dtTable;
    }

    public string SaveHighEnd_Committee_Meeting(string tpaCode, string meetingdate, string meetingHeldAt, string submitBy, DataTable dtProc, string refno, string refnoprefix)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MEETING_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TPACODE", tpaCode);
            cmd.Parameters.AddWithValue("@MEETING_DATE", meetingdate);
            cmd.Parameters.AddWithValue("@MEETING_HELDAT", meetingHeldAt);
            cmd.Parameters.AddWithValue("@SUBMITTED_BY", submitBy);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_COMMITTEE_MEETING", SqlDbType.Structured);
            param1.Value = dtProc;

            cmd.Parameters.AddWithValue("@vREFNO", refno);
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

    public DataTable GetHighEnd_MeetingInbox(string inboxType, Int16 noofdays, string entitycode, string userrole, string userid, string btnType, string package)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            int noOfDays = 16;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";

            cmd = new SqlCommand("USP_HIGHEND_MEETING_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@InboxType", inboxType);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());
            cmd.Parameters.AddWithValue("@Mode", mode);
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);

            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Package", DBNull.Value);
            }

            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@UserID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UserID", DBNull.Value);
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

    public DataTable GetHighEnd_MeetingInboxSearch(string inboxType, string entitycode, string userrole, string userid, string package, string meetingDate, string meetingHeldAt)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {      
            cmd = new SqlCommand("USP_HIGHEND_MEETING_INBOX_SEARCH", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@InboxType", inboxType);
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
            cmd.Parameters.AddWithValue("@UserRole", userrole.ToLower());

            if (meetingDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@MeetingDate", meetingDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MeetingDate", DBNull.Value);
            }

            if (package.Length > 3)
            {
                cmd.Parameters.AddWithValue("@Package", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Package", DBNull.Value);
            }

            if (userid.Length > 3)
            {
                cmd.Parameters.AddWithValue("@UserID", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@UserID", DBNull.Value);
            }

            if (meetingHeldAt.Length > 3)
            {
                cmd.Parameters.AddWithValue("@MeetingHeldAt", meetingHeldAt);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MeetingHeldAt", DBNull.Value);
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

    public DataTable GetAllHighEndPackages(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {

            //string sql = "SELECT  A.ProcedureName,A.ProcedureCode FROM PayerPackageBuffer A with (nolock) " +
            //                " WHERE A.isEnabled=1 and A.IsCommtAppReq=1 and A.HEALTHSCHEMEID=(select top 1 uid from PAYER_HEALTHSCHEME with (nolock) where ENTITYCODE=A.EntityCode order by TODATE desc) AND A.EntityCode=@VentityCode";

            string sql = "SELECT distinct A.ProcedureName,A.ProcedureCode FROM PayerPackageBuffer A with (nolock) " +
                            " WHERE A.isEnabled=1 and A.IsCommtAppReq=1 AND A.EntityCode=@VentityCode";

                cmd = new SqlCommand(sql, conn1);
                cmd.Parameters.AddWithValue("@VentityCode", entitycode);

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

    public DataTable GetHighEnd_MeetingList(string meetingId, string reportType, string pdApprovedDate, string userrole, string userid, string entitycode, string hospcode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MEETING_LIST", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MeetingId", meetingId);
            cmd.Parameters.AddWithValue("@reportType", reportType);     
            if (pdApprovedDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@pdApprovedDate", pdApprovedDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pdApprovedDate", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@userrole", userrole);
            cmd.Parameters.AddWithValue("@userid", userid);

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (hospcode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@hospcode", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospcode", DBNull.Value);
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

    public string SaveHighEnd_Meeting_Patient_Approve(string TPACODE, string USERROLE, string SUBMITTED_BY, DataTable dtProc)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MEETING_PATIENT_APPROVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TPACODE", TPACODE);
            cmd.Parameters.AddWithValue("@USERROLE", USERROLE);
            cmd.Parameters.AddWithValue("@USERID", SUBMITTED_BY);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_PATIENT", SqlDbType.Structured);
            param1.Value = dtProc;

            conn1.Open();
            cmd.ExecuteNonQuery();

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


    public DataTable GetHighEnd_LetterFormat(string entitycode, string letterType, string meetingId, string hospCode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_LETTER", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@LETTER_TYPE", letterType);
            if (meetingId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEETTING_ID", meetingId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@MEETTING_ID", DBNull.Value);
            }
            if (hospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", hospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HOSPCODE", DBNull.Value);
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

    public string SaveHighEnd_Meeting_Letter(string userrole, HighEndMeetingBO objMeetingBO)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MEETING_LETTER_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MEETINGID", objMeetingBO.COMMITTEE_MEETING_ID);
            cmd.Parameters.AddWithValue("@LETTER_TYPE", objMeetingBO.LETTER_TYPE);
            cmd.Parameters.AddWithValue("@GENERATED_BY", objMeetingBO.LETTER_GENERATED_BY);           
            cmd.Parameters.AddWithValue("@FROM_ADDRESS", objMeetingBO.FROM_ADDRESS);
            cmd.Parameters.AddWithValue("@TO_ADDRESS", objMeetingBO.TO_ADDRESS);
            cmd.Parameters.AddWithValue("@ROCNO", objMeetingBO.ROCNO);
            cmd.Parameters.AddWithValue("@SUBJECT", objMeetingBO.SUBJECT);
            cmd.Parameters.AddWithValue("@REF", objMeetingBO.REF);
            cmd.Parameters.AddWithValue("@CONTENT", objMeetingBO.CONTENT);
           
            conn1.Open();
            cmd.ExecuteNonQuery();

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


    public DataTable GetMeetingHeldAt(string payercode, string meetingDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        string sql = "";
        try
        {
            sql = "select * from HIGHEND_COMMITTEE_MEETING_HELDAT a with (nolock) where a.TPACODE=@PAYERCODE AND CONVERT(VARCHAR(10), COMMITTEE_MEETING_DATE,103)=@meetingDate";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@meetingDate", meetingDate);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GetMeeting_HeldAt(string entitycode, string committeeDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "select * from HIGHEND_COMMITTEE_MEETING_HELDAT with (nolock) where TPACODE=@entityCode and convert(varchar(10),COMMITTEE_MEETING_DATE,103)=@committeeDate";

            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@entityCode", entitycode);
            cmd.Parameters.AddWithValue("@committeeDate", committeeDate);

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

    public void SaveHighEnd_Meeting_HeldAt(string mode, string MeetingHeldId, string entitycode, string committeeDate, string heldAt, string submitBy)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MEETING_HELDAT_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MODE", mode);
            cmd.Parameters.AddWithValue("@MEETING_HELDAT_ID", MeetingHeldId);
            cmd.Parameters.AddWithValue("@TPACODE", entitycode);
            cmd.Parameters.AddWithValue("@COMMITTEE_MEETING_DATE", committeeDate);
            cmd.Parameters.AddWithValue("@MEETING_HELDAT", heldAt);
            cmd.Parameters.AddWithValue("@SUBMITTED_BY", submitBy);

            conn1.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable GetPackageInvestigationSetting(string entitycode, string procedure)
    {
        DataTable dtTable = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "select * from PACKAGE_INVESTIGATION_SETTING p with (nolock) " +
                " WHERE p.ENTITYCODE=@ventitycode and p.PROCEDURENAME=@vprocedure ";

            cmd = new SqlCommand(strQry, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vprocedure", procedure);

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(dtTable);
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
        return dtTable;
    }

    public DataTable GetHighEnd_Followup_Inbox(string hospCode, string userrole, string btnType, string tpaCode, string refNo, string patientName, string claimStatus)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            int noOfDays = 100;
            string mode = btnType.Length > 3 ? btnType.ToLower() : "pageload";

            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            if (hospCode.Length > 3)
            {
                cmd.Parameters.Add("@HospCode", hospCode);
            }
            else
            {
                cmd.Parameters.Add("@HospCode", DBNull.Value);
            }

            cmd.Parameters.Add("@UserRole", userrole.ToLower());
            cmd.Parameters.Add("@Mode", mode);
            cmd.Parameters.Add("@NoOfDays", noOfDays);

            if (tpaCode.Length > 3)
            {
                cmd.Parameters.Add("@TpaCode", tpaCode);
            }
            else
            {
                cmd.Parameters.Add("@TpaCode", DBNull.Value);
            }

            if (refNo.Length > 2)
            {
                cmd.Parameters.Add("@RefNo", refNo);
            }
            else
            {
                cmd.Parameters.Add("@RefNo", DBNull.Value);
            }

            if (patientName.Length > 2)
            {
                cmd.Parameters.Add("@PatientName", patientName);
            }
            else
            {
                cmd.Parameters.Add("@PatientName", DBNull.Value);
            }

            if (claimStatus.Length > 3)
            {
                cmd.Parameters.Add("@ClaimStatus", claimStatus);
            }
            else
            {
                cmd.Parameters.Add("@ClaimStatus", DBNull.Value);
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


    public string SaveHighEndFollowup(HighEndFollowupBO objHighEndBO, string refnoPrefix, DataTable dtFiles)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@vREFNO", objHighEndBO.REFNO);
            //cmd.Parameters.AddWithValue("@vHISTORYID", objHighEndBO.HISTORYID);
            cmd.Parameters.AddWithValue("@vTPACODE", objHighEndBO.TPACODE);
            cmd.Parameters.AddWithValue("@vCURRENT_QUARTER", objHighEndBO.CURRENT_QUARTER);

            cmd.Parameters.AddWithValue("@vQUARTER1_VISIT_DATE", objHighEndBO.QUARTER1_VISIT_DATE);
            cmd.Parameters.AddWithValue("@vQUARTER1_REQUESTED_AMOUNT", objHighEndBO.QUARTER1_REQUESTED_AMOUNT);
            cmd.Parameters.AddWithValue("@vQUARTER1_DISCHARGE_TYPE", objHighEndBO.QUARTER1_DISCHARGE_TYPE);

            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE1", objHighEndBO.Q1_UPLOAD_FILE1);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE2", objHighEndBO.Q1_UPLOAD_FILE2);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE3", objHighEndBO.Q1_UPLOAD_FILE3);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE4", objHighEndBO.Q1_UPLOAD_FILE4);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE5", objHighEndBO.Q1_UPLOAD_FILE5);

            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE1_REMARKS", objHighEndBO.Q1_UPLOAD_FILE1_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE2_REMARKS", objHighEndBO.Q1_UPLOAD_FILE2_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE3_REMARKS", objHighEndBO.Q1_UPLOAD_FILE3_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE4_REMARKS", objHighEndBO.Q1_UPLOAD_FILE4_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_FILE5_REMARKS", objHighEndBO.Q1_UPLOAD_FILE5_REMARKS);

            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_VIDEDO1", objHighEndBO.Q1_UPLOAD_VIDEDO1);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_VIDEDO2", objHighEndBO.Q1_UPLOAD_VIDEDO2);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_VIDEDO1_REMARKS", objHighEndBO.Q1_UPLOAD_VIDEDO1_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_UPLOAD_VIDEDO2_REMARKS", objHighEndBO.Q1_UPLOAD_VIDEDO2_REMARKS);

            cmd.Parameters.AddWithValue("@vQUARTER1_REMARKS", objHighEndBO.Q1_REMARKS);
            cmd.Parameters.AddWithValue("@vQUARTER1_SUBMITTED_STATUS", objHighEndBO.Q1_SUBMITTED_STATUS);
            cmd.Parameters.AddWithValue("@vQUARTER1_SUBMITTED_BY", objHighEndBO.Q1_SUBMITTED_BY);
            cmd.Parameters.AddWithValue("@vCOMMITTEE_PACKAGE_RATE", objHighEndBO.COMMITEERATE);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", refnoPrefix);


            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_FILES", SqlDbType.Structured);
            param1.Value = dtFiles;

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

    public void SaveHighEndFollowupFiles(HighEndFollowupBO objHighEndBO, string refno)
    {
        OleDbCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE HIGHEND_FOLLOWUP SET QUARTER1_UPLOAD_FILE1=?,QUARTER1_UPLOAD_FILE2 =?,QUARTER1_UPLOAD_FILE3 =?,QUARTER1_UPLOAD_FILE4 =?,QUARTER1_UPLOAD_FILE5 =?,QUARTER1_UPLOAD_FILE1_REMARKS=?,QUARTER1_UPLOAD_FILE2_REMARKS=?,QUARTER1_UPLOAD_FILE3_REMARKS=?,QUARTER1_UPLOAD_FILE4_REMARKS=?,QUARTER1_UPLOAD_FILE5_REMARKS=? WHERE REFNO=? and HISTORYID =(select MAX(x.historyId) from HIGHEND_FOLLOWUP x where x.REFNO=HIGHEND_DRAFT.REFNO)";
            Cmd = new OleDbCommand(SaveFilequery, conn);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objHighEndBO.Q1_UPLOAD_FILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objHighEndBO.Q1_UPLOAD_FILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3", objHighEndBO.Q1_UPLOAD_FILE3);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4", objHighEndBO.Q1_UPLOAD_FILE4);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5", objHighEndBO.Q1_UPLOAD_FILE5);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1_REMARKS", objHighEndBO.Q1_UPLOAD_FILE1_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2_REMARKS", objHighEndBO.Q1_UPLOAD_FILE2_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3_REMARKS", objHighEndBO.Q1_UPLOAD_FILE3_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE4_REMARKS", objHighEndBO.Q1_UPLOAD_FILE4_REMARKS);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE5_REMARKS", objHighEndBO.Q1_UPLOAD_FILE5_REMARKS);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public DataSet GetHighEndFollowupDisplay(string refNo, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_DISPLAY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", refNo);
            cmd.Parameters.AddWithValue("@vHISTORYID", hid);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataSet();
            da.Fill(preauthData);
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
        return preauthData;
    }

    public DataSet GetHighEndCorpusDisplay(string refNo, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_CORPUS_DISPLAY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", refNo);
            cmd.Parameters.AddWithValue("@vHISTORYID", hid);
            da = new SqlDataAdapter(cmd);
            preauthData = new DataSet();
            da.Fill(preauthData);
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
        return preauthData;
    }

    public void SaveHighEndFollowupByUiicPM(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_SAVEBY_UIIC_PM", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERROLE", userrole);
            cmd.Parameters.AddWithValue("@REFNO", objHighEndFollowupBO.REFNO);
            cmd.Parameters.AddWithValue("@USERID", objHighEndFollowupBO.Q1_UIIC_PM_BY);
            cmd.Parameters.AddWithValue("@STATUS", objHighEndFollowupBO.Q1_UIIC_PM_STATUS);
            cmd.Parameters.AddWithValue("@REMARKS", objHighEndFollowupBO.Q1_UIIC_PM_REMARKS);        

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void SaveHighEndCorpusByMO(HighEndCorpusBO objHighEndCorpusBO, string userrole)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_CORPUS_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vUSERROLE", userrole);
            cmd.Parameters.AddWithValue("@vREFNO", objHighEndCorpusBO.REFNO);
            cmd.Parameters.AddWithValue("@vTPACODE", objHighEndCorpusBO.TPACODE);
            cmd.Parameters.AddWithValue("@vCOMMITTEE_PACKAGE_RATE", objHighEndCorpusBO.COMMITTEPACKAGERATE);
            cmd.Parameters.AddWithValue("@vCORPUS_AMOUNT_MO ", objHighEndCorpusBO.CORPUSAMOUNT_MO);



            if (objHighEndCorpusBO.CORPUSRELEASEDDATE_MO.Length >= 10)
            {
                cmd.Parameters.AddWithValue("@vCORPUS_RELEASED_DATE_MO", objHighEndCorpusBO.CORPUSRELEASEDDATE_MO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCORPUS_RELEASED_DATE_MO", DBNull.Value);
            }

            //cmd.Parameters.AddWithValue("@vCORPUS_RELEASED_DATE_MO", objHighEndCorpusBO.CORPUSRELEASEDDATE_MO);
            cmd.Parameters.AddWithValue("@vCORPUS_STATUS_MO", objHighEndCorpusBO.CORPUSSTATUS_MO);
            cmd.Parameters.AddWithValue("@vCORPUS_REMARKS_MO", objHighEndCorpusBO.CORPUSREMARKS_MO);
            cmd.Parameters.AddWithValue("@vCORPUS_MO_BY", objHighEndCorpusBO.CORPUS_MOBY);

            //SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_FILES", SqlDbType.Structured);
            //param1.Value = dtFiles;

            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@REFF_NO", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 30;
            cmd.Parameters.Add(Reffno);
            conn1.Open();
            cmd.ExecuteNonQuery();
            refNo = Reffno.Value.ToString();

            
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }


    public void SaveHighEndFollowupByDCMO(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_SAVEBY_DCMO", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERROLE", userrole);
            cmd.Parameters.AddWithValue("@REFNO", objHighEndFollowupBO.REFNO);
            cmd.Parameters.AddWithValue("@USERID", objHighEndFollowupBO.Q1_DCMO_BY);
            cmd.Parameters.AddWithValue("@STATUS", objHighEndFollowupBO.Q1_DCMO_STATUS);
            cmd.Parameters.AddWithValue("@REMARKS", objHighEndFollowupBO.Q1_DCMO_REMARKS);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void SaveHighEndFollowupByMO(string userrole, HighEndFollowupBO objHighEndFollowupBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_SAVEBY_MO", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERROLE", userrole);
            cmd.Parameters.AddWithValue("@REFNO", objHighEndFollowupBO.REFNO);
            cmd.Parameters.AddWithValue("@APPROVED_AMOUNT", objHighEndFollowupBO.Q1_MO_APPROVED_AMOUNT);
            cmd.Parameters.AddWithValue("@PAYMENT_RELEASED_DATE", objHighEndFollowupBO.Q1_MO_PAYMENT_RELEASED_DATE);
            cmd.Parameters.AddWithValue("@USERID", objHighEndFollowupBO.Q1_MO_BY);
            cmd.Parameters.AddWithValue("@STATUS", objHighEndFollowupBO.Q1_MO_STATUS);
            cmd.Parameters.AddWithValue("@REMARKS", objHighEndFollowupBO.Q1_MO_REMARKS);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GenerateHighEndFollowup_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_FOLLOWUP_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userrole", userrole);

            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entityCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (HospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", HospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (FromDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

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


    public DataTable GenerateHighEndcorpus_Mis(string userrole, string TpaCode,  string FromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_CORPUS_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userrole", userrole);

            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entityCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (FromDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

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

    public void SaveHighEnd_LetterTemplate(string userrole, HighEndMeetingBO objMeetingBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_LETTER_FORMAT_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@USERID", objMeetingBO.LETTER_GENERATED_BY);
            cmd.Parameters.AddWithValue("@LETTER_TYPE", objMeetingBO.LETTER_TYPE);
            cmd.Parameters.AddWithValue("@ENTITYCODE", objMeetingBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@FROM_ADDRESS", objMeetingBO.FROM_ADDRESS);
            cmd.Parameters.AddWithValue("@TO_ADDRESS", objMeetingBO.TO_ADDRESS);
            cmd.Parameters.AddWithValue("@ROCNO", objMeetingBO.ROCNO);
            cmd.Parameters.AddWithValue("@SUBJECT", objMeetingBO.SUBJECT);
            cmd.Parameters.AddWithValue("@REF", objMeetingBO.REF);
            cmd.Parameters.AddWithValue("@CONTENT", objMeetingBO.CONTENT);
            cmd.Parameters.AddWithValue("@PACKAGE_NAME", objMeetingBO.PROCEDURENAME);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable GetHighEnd_LetterTemplate(string entitycode, string letterType, string package)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_LETTER_FORMAT_GET", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@LETTER_TYPE", letterType);
            if (package.Length > 0)
            {
                cmd.Parameters.AddWithValue("@PACKAGE_NAME", package);
            }
            else
            {
                cmd.Parameters.AddWithValue("@PACKAGE_NAME", DBNull.Value);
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

    public DataTable GenerateHighEnd_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userrole", userrole);

            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entityCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (HospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", HospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (FromDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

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

    public DataTable isHighEndExists(string PAYERCODE, string PR_TPAID, string PATIENT_NAME, string REFNO, string meetingDate)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            //string strQry = "select REFNO from HIGHEND_DRAFT WITH (NOLOCK) where TPA_CODE=@TPA_CODE and PR_TPAID=@PR_TPAID and PATIENT_NAME=@PATIENT_NAME order by CREATED_DATE";
            cmd = new SqlCommand("USP_HIGHENDEXISTS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;            
            cmd.Parameters.AddWithValue("@TPA_CODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@PR_TPAID", PR_TPAID);
            cmd.Parameters.AddWithValue("@PATIENT_NAME", PATIENT_NAME);
            cmd.Parameters.AddWithValue("@MEETING_DATE", meetingDate);
            if (REFNO.Length > 0)
            {
                cmd.Parameters.AddWithValue("@REFNO", REFNO);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REFNO", DBNull.Value);
            }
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateHighEndPackageClaims_Mis(string userrole, string TpaCode, string HospCode, string FromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHENDPACKAGECLAIMS_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userrole", userrole);

            if (TpaCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@entityCode", TpaCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entityCode", DBNull.Value);
            }

            if (HospCode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospCode", HospCode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospCode", DBNull.Value);
            }

            if (FromDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@fromDate", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length == 10)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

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

    public DataTable getHighEndDMOEmailID(string tpaCode)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_DMO_EMAIL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TPACODE", tpaCode);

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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable getHighEndInvestigationSettings(string tpaCode, DataTable dtProc)
    {
        DataTable dt = null;
        SqlCommand cmd = null;
        SqlDataAdapter adpt = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_INVESTIGATION_SETTINGS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TPACODE", tpaCode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_PACKAGE", SqlDbType.Structured);
            param1.Value = dtProc;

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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataSet GetHighendSetting_Investigation(string entitycode, string procedure)
    {
        DataSet ds = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            ds = new DataSet();
            cmd = new SqlCommand("USP_HIGHEND_SETTING_INVESTIGATION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;          

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vprocedure", procedure);

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(ds);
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
        return ds;
    }

    public void AddHighendSetting_Investigation(string userrole, HighEndInvestigationBO objMeetingBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_SETTING_INVESTIGATION_ADD", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", objMeetingBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@PATIENT_TYPE", objMeetingBO.PATIENT_TYPE);
            cmd.Parameters.AddWithValue("@PROCEDURENAME", objMeetingBO.PROCEDURENAME);
            cmd.Parameters.AddWithValue("@TESTNAME", objMeetingBO.TESTNAME);
            cmd.Parameters.AddWithValue("@ACTIVE", objMeetingBO.ACTIVE);
            cmd.Parameters.AddWithValue("@DISPLAYORDER", objMeetingBO.DISPLAYORDER);
            cmd.Parameters.AddWithValue("@CREATEDBY", objMeetingBO.CREATEDBY);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void UpdateHighendSetting_Investigation(string entitycode, string userid, DataTable dtInvestigation)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_SETTING_INVESTIGATION_UPDATE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@CREATEDBY", userid);

            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_INVESTIGATION", SqlDbType.Structured);
            param1.Value = dtInvestigation;

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void SaveHighendSetting_Investigation(string userrole, HighEndInvestigationSettingBO objMeetingBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_SETTING_INVESTIGATION_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", objMeetingBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@PROCEDURENAME", objMeetingBO.PROCEDURENAME);
            cmd.Parameters.AddWithValue("@DONOR", objMeetingBO.DONOR);
            cmd.Parameters.AddWithValue("@STAGE", objMeetingBO.STAGE);
            cmd.Parameters.AddWithValue("@BMT", objMeetingBO.BMT);
            cmd.Parameters.AddWithValue("@TRANSPLANTTYPE", objMeetingBO.TRANSPLANTTYPE);
            cmd.Parameters.AddWithValue("@TRANSPLANTTYPE_NAME", objMeetingBO.TRANSPLANTTYPE_NAME);
            cmd.Parameters.AddWithValue("@COMMITTEE_PACKAGE_RATE", objMeetingBO.COMMITTEE_PACKAGE_RATE);
            cmd.Parameters.AddWithValue("@PROCEDURE_SHORTNAME", objMeetingBO.PROCEDURE_SHORTNAME);
            cmd.Parameters.AddWithValue("@CREATEDBY", objMeetingBO.CREATEDBY);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }




    public DataSet GetHighendSetting_Followup(string entitycode, string procedure)
    {
        DataSet ds = null;
        SqlDataAdapter adpt = null;
        SqlCommand cmd = null;
        try
        {
            ds = new DataSet();
            cmd = new SqlCommand("USP_HIGHEND_SETTING_FOLLOWUP", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vprocedure", procedure);

            adpt = new SqlDataAdapter(cmd);
            adpt.Fill(ds);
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
        return ds;
    }

    public void SaveHighendSetting_Followup(string userrole, HighEndFollowupSettingBO objMeetingBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_SETTING_FOLLOWUP_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", objMeetingBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@PROCEDURENAME", objMeetingBO.PROCEDURENAME);
            cmd.Parameters.AddWithValue("@ACTIVE", objMeetingBO.ACTIVE);
            cmd.Parameters.AddWithValue("@CYCLE", objMeetingBO.CYCLE);
            cmd.Parameters.AddWithValue("@REQUEST_AMOUNT_FOLLOWUP1", objMeetingBO.REQUEST_AMOUNT_FOLLOWUP1);
            cmd.Parameters.AddWithValue("@REQUEST_AMOUNT_FOLLOWUP2", objMeetingBO.REQUEST_AMOUNT_FOLLOWUP2);
            cmd.Parameters.AddWithValue("@REQUEST_AMOUNT_FOLLOWUP3", objMeetingBO.REQUEST_AMOUNT_FOLLOWUP3);
            cmd.Parameters.AddWithValue("@REQUEST_AMOUNT_FOLLOWUP4", objMeetingBO.REQUEST_AMOUNT_FOLLOWUP4);
            cmd.Parameters.AddWithValue("@DURATION_MONTHS_FOLLOWUP1", objMeetingBO.DURATION_MONTHS_FOLLOWUP1);
            cmd.Parameters.AddWithValue("@DURATION_MONTHS_FOLLOWUP2", objMeetingBO.DURATION_MONTHS_FOLLOWUP2);
            cmd.Parameters.AddWithValue("@DURATION_MONTHS_FOLLOWUP3", objMeetingBO.DURATION_MONTHS_FOLLOWUP3);
            cmd.Parameters.AddWithValue("@DURATION_MONTHS_FOLLOWUP4", objMeetingBO.DURATION_MONTHS_FOLLOWUP4);
            cmd.Parameters.AddWithValue("@CREATEDBY", objMeetingBO.CREATEDBY);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public DataTable get_highendFilesIssue(string module, string entitycode, string refnoPrefix, string refno, string eftFileId, string userrole, string userid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EPAYMENT_BLANK_DEDUCTION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (module.Length > 0)
            {
                cmd.Parameters.AddWithValue("@module", module);
            }
            else
            {
                cmd.Parameters.AddWithValue("@module", DBNull.Value);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (eftFileId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@eftFileId", eftFileId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@eftFileId", DBNull.Value);
            }

            if (userrole.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userid", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userid", DBNull.Value);
            }

            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }


    public DataTable get_highEndNoFiles(string module, string entitycode, string refnoPrefix, string refno, string historyId, string userrole, string userid)
    {
        SqlDataAdapter adpt = null;
        DataTable dt = null;
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HIGHEND_DOCUMENT_BLANK", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            if (module.Length > 0)
            {
                cmd.Parameters.AddWithValue("@module", module);
            }
            else
            {
                cmd.Parameters.AddWithValue("@module", DBNull.Value);
            }

            if (entitycode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@entitycode", DBNull.Value);
            }

            if (refnoPrefix.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", refnoPrefix);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refNoPrefix", DBNull.Value);
            }

            if (refno.Length > 0)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (historyId.Length > 0)
            {
                cmd.Parameters.AddWithValue("@historyId", historyId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@historyId", DBNull.Value);
            }

            if (userrole.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userrole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userrole", DBNull.Value);
            }

            if (userid.Length > 0)
            {
                cmd.Parameters.AddWithValue("@userid", userid);
            }
            else
            {
                cmd.Parameters.AddWithValue("@userid", DBNull.Value);
            }

            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public bool delete_highendDraft(string module, string entitycode, string refno, string historyId)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_HIGHEND_DELETE";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@historyId", historyId);

            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }

    public bool move_highendDraftFiles(string module, string entitycode, string refno, string historyId_from, string historyid_to)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_HIGHEND_DOCUEMNT_MOVE";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyId_from", historyId_from);
            cmd.Parameters.AddWithValue("@historyId_to", historyid_to);

            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }

    public bool create_highendDraftFiles(string module, string entitycode, string refno,string hid,string procedure)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_HIGHEND_DOCUEMNT_CREATE";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@module", module);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@vprocedure", procedure);

            cmd.CommandTimeout = 300;
            conn1.Open();
            cmd.ExecuteNonQuery();
            flag = true;

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;
    }
}