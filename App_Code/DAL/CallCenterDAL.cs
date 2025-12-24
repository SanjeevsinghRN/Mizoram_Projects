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
public class CallCenterDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    public CallCenterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void getAffEntities(string entitycode, string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;

        try
        {
            string keyEntityCodeCahe = entitycode + "_CCAFF";
            string selectQuery = "";

            switch (entitytype)
            {
                //case "H":
                //    selectQuery = " select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode=?) order by LOWER(tpaname) asc";
                //    break;

                //case "T":
                //    selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode=?) order by LOWER(hospname) asc ";
                //    break;

                case "CC":
                    selectQuery = "select hospcode,hospname from masterhospital  order by LOWER(hospname) asc ";
                    break;
            }

            if (selectQuery.Length > 5)
            {
                cmd = new OleDbCommand(selectQuery, conn);
                cmd.Parameters.AddWithValue("ventitycode", entitycode);
                oda = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                oda.Fill(dt);
                HttpRuntime.Cache.Insert(keyEntityCodeCahe, dt, null, DateTime.MaxValue, TimeSpan.FromHours(1));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public string GetAutoGenerate_Cno()
    {
        string Complainno = "";
        DataTable dt = new DataTable();
        SqlCommand cmd = null;
        SqlDataAdapter Adpt = null;
        try
        {
            string Strsql = "select   sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_EMPNAL_REFNO')";
            cmd = new SqlCommand(Strsql, conn1); 
            Adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            Complainno = "CNO_" + Convert.ToString(dt.Rows[0][0]);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {                cmd.Dispose();             }
            if (Adpt != null)
            {                Adpt.Dispose();             }
            if (dt != null)
            {                dt.Dispose();             }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Complainno;
    }
    

    public string CallCenter_Insert(CallCenterInsertBO objcCenterBO)
    {
        string refNo = "";
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_CALLCENTER_INSERT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //CultureInfo cul = new CultureInfo("ru-RU");
            //DateTime dt = Convert.ToDateTime(objcCenterBO.COMPLAINT_DATE, cul);
            cmd.Parameters.AddWithValue("@vREFNO", objcCenterBO.REFNO);
            cmd.Parameters.AddWithValue("@vCALL_REGARDING", objcCenterBO.CALL_REGARDING);
            cmd.Parameters.AddWithValue("@vCALLCENTER_CODE", objcCenterBO.CALLCENTER_CODE);
            cmd.Parameters.AddWithValue("@vCOMPLAINT_NAME", objcCenterBO.COMPLAINANT_NAME);
            cmd.Parameters.AddWithValue("@vMOBILE_NO", objcCenterBO.MOBILE_NO);
            cmd.Parameters.AddWithValue("@vLANDLINENO", objcCenterBO.LANDLINENO);
            cmd.Parameters.AddWithValue("@vCOMPLAIN_TYPE", objcCenterBO.COMPLAIN_TYPE);
            cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT", objcCenterBO.SOURCECOMPLAINT);
            cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT_REFNO", objcCenterBO.SOURCECOMPLAINT_REFNO);
            cmd.Parameters.AddWithValue("@vHOSPITAL_ZONE", objcCenterBO.HOSPITAL_ZONE);
            cmd.Parameters.AddWithValue("@vTPA", objcCenterBO.TPA);
            cmd.Parameters.AddWithValue("@vISSUEDETAILS", objcCenterBO.ISSUEDETAILS);
            cmd.Parameters.AddWithValue("@vHOSP_TYPE", objcCenterBO.HOSP_TYPE);
            cmd.Parameters.AddWithValue("@vRATIONCARD", objcCenterBO.RATIONCARD);
            cmd.Parameters.AddWithValue("@vAADHAARNO", objcCenterBO.AADHAARNO);
            cmd.Parameters.AddWithValue("@vURNNO", objcCenterBO.URNNO);
            cmd.Parameters.AddWithValue("@vOWNERSHIPTYPE", objcCenterBO.OWNERSHIPTYPE);
            cmd.Parameters.AddWithValue("@vPRIORITY", objcCenterBO.PRIORITY);
            cmd.Parameters.AddWithValue("@vHOSP_CODE", objcCenterBO.HOSPCODE);
            cmd.Parameters.AddWithValue("@vHOSP_NAME", objcCenterBO.HOSPNAME);
            cmd.Parameters.AddWithValue("@vPREAUTH_REFNO", objcCenterBO.PREAUTH_REFNO);
            cmd.Parameters.AddWithValue("@vPATIENT_NAME", objcCenterBO.PATIENT_NAME);
            cmd.Parameters.AddWithValue("@vPATIENT_ZONE", objcCenterBO.PATIENT_ZONE);
            cmd.Parameters.AddWithValue("@vESCALATED_TO", objcCenterBO.ESCALATED_TO);
            cmd.Parameters.AddWithValue("@vACTION_TAKEN", objcCenterBO.ACTION_TAKEN);
            cmd.Parameters.AddWithValue("@vCOMMENTS", objcCenterBO.COMMENTS);
            cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", objcCenterBO.COMPLAIN_STATUS);
            cmd.Parameters.AddWithValue("@vUSERROLE", objcCenterBO.USERROLE);
            cmd.Parameters.AddWithValue("@vUSERID", objcCenterBO.USERID);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE1", objcCenterBO.UPLOADFILE1);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE2", objcCenterBO.UPLOADFILE2);
            cmd.Parameters.AddWithValue("@vUPLOAD_FILE3", objcCenterBO.UPLOADFILE3);
            cmd.Parameters.AddWithValue("@vEMAIL", objcCenterBO.EMAIL);
            cmd.Parameters.AddWithValue("@vHOSP_ZONE_OTHERS", objcCenterBO.HOSP_ZONE_OTHERS);
            cmd.Parameters.AddWithValue("@vPATIENT_ZONE_OTHERS", objcCenterBO.PATIENT_ZONE_OTHERS);
            cmd.Parameters.AddWithValue("@vWORKSTATION_NO", objcCenterBO.WORKSTATION_NO);
            cmd.Parameters.AddWithValue("@vREFNOPREFIX", "");
         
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
    public void SaveCallCenterFiles(CallCenterInsertBO objcCenterBO, string refno, string hidfile)
    {
        SqlCommand Cmd = null;
        string SaveFilequery = "";
        try
        {
            SaveFilequery = "UPDATE TBL_CALLCENTER_ENTRY SET UPLOAD_FILE1=@VUPLOAD_FILE1,UPLOAD_FILE2 =@VUPLOAD_FILE2,UPLOAD_FILE3 =@VUPLOAD_FILE3 WHERE REFNO=@VREFNO"
                + " and  HISTORYID=@VHISTORYID  ";
            Cmd = new SqlCommand(SaveFilequery, conn1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE1", objcCenterBO.UPLOADFILE1);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE2", objcCenterBO.UPLOADFILE2);
            Cmd.Parameters.AddWithValue("@VUPLOAD_FILE3", objcCenterBO.UPLOADFILE3);
            Cmd.Parameters.AddWithValue("@VREFNO", refno);
            Cmd.Parameters.AddWithValue("@VHISTORYID", hidfile);
            conn1.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    //public void CallCenter_Update(string CompNo, string Status, string Action, string Comments, string Updatedby)
    //{
    //    SqlCommand cmd = null;
    //    try
    //    {
    //        cmd = new SqlCommand("USP_CALLCENTER_UPDATE", conn1);
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.AddWithValue("@vCOMPLAINT_NO", CompNo);
    //        cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", Status);
    //        cmd.Parameters.AddWithValue("@vACTION_TAKEN", Action);
    //        cmd.Parameters.AddWithValue("@vCOMMENTS", Comments);
    //        cmd.Parameters.AddWithValue("@vUPDATEDBY", Updatedby);
    //        conn1.Open();
    //        cmd.ExecuteNonQuery();

    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (cmd != null) cmd.Dispose();
    //        if (conn1.State == ConnectionState.Open)
    //        {
    //            conn1.Close();
    //        }
    //    }
    //}

    public DataTable GetCallcenterInbox(Int16 noofdays, string refno, string comName, string mobileNo, string patName, string entitycode, string status, string esclatedto, string SourceComplaint, string complaintType, string userrole, string hospcode, string moneycollect, string FromDate, string ToDate, string searchCC)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //int noOfDays = 16;
            //string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";


            cmd = new SqlCommand("USP_CALLCENTER_INBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NoOfDays", noofdays);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);

            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vREFNO", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREFNO", DBNull.Value);
            }
            if (comName.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vCOMPLAINANT_NAME", comName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCOMPLAINANT_NAME", DBNull.Value);
            }

            if (patName.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", patName);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPATIENT_NAME", DBNull.Value);
            }

            if (!status.Equals("all") && !(userrole.ToLower().Equals("callcenter auditor")) && !(userrole.ToLower().Equals("master viewer")))
            {
                cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", status);
            }
            else if (userrole.ToLower().Equals("callcenter auditor"))
            {
                if (status.ToLower().Equals("open"))
                {
                    cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", "AuditorOpen");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", "AuditorClose");
                }
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", DBNull.Value);
            }

            if (!esclatedto.Equals("all"))
            {
                cmd.Parameters.AddWithValue("@vESCALATED_TO", esclatedto);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vESCALATED_TO", DBNull.Value);
            }

            if (!SourceComplaint.Equals("all"))
            {
                cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT", SourceComplaint);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT", DBNull.Value);
            }

            if (!complaintType.Equals("all"))
            {
                cmd.Parameters.AddWithValue("@vCOMPLAINT_TYPE", complaintType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCOMPLAINT_TYPE", DBNull.Value);
            }

            if (userrole.Length > 3 && !(userrole.ToLower().Equals("callcenter executive")) && !(userrole.ToLower().Equals("callcenter auditor")))
            {
                cmd.Parameters.AddWithValue("@vUserRole", userrole);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vUserRole", DBNull.Value);
            }
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHOSPCODE", DBNull.Value);
            }

            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@vSEARCHCC", searchCC);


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
    public DataTable GetCallcenterHospitalInbox(string hospcode, string entitycode,  string userrole, string FromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_CALLCENTER_HOSPITALINBOX", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@NoOfDays", noofdays);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            if (hospcode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vHOSPCODE", hospcode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHOSPCODE", DBNull.Value);
            }
            //if (userrole.Length > 3 && !(userrole.ToLower().Equals("callcenter executive")) && !(userrole.ToLower().Equals("callcenter executive")) && !(userrole.ToLower().Equals("callcenter auditor")))
            //{
            //    cmd.Parameters.AddWithValue("@vUserRole", userrole);
            //}
            //else
            //{
            //    cmd.Parameters.AddWithValue("@vUserRole", DBNull.Value);
            //}
            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", DBNull.Value);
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

    public DataSet GetCallcenterDisplay(string CompNo, string hid)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataSet preauthData = null;
        try
        {
            cmd = new SqlCommand("USP_CALLCENTER_DISPLAY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vCompNO", CompNo);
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


    public DataTable SearchMISReport(string entitycode, string status, string escalateto, string hosptype, string hospzone, string patzone, string ownertype, string callregarding, string sourcecomplaint,string complaintType, string FromDate,string ToDate)
    {

        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            //string mode = btnType.Length > 3 ? btnType.ToLower() : "unprocessed";
            cmd = new SqlCommand("USP_CALLCENTER_MIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure; 
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            
            if (status.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", status);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCOMPLAIN_STATUS", DBNull.Value);
            }
            if (escalateto.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vESCALATED_TO", escalateto);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vESCALATED_TO", DBNull.Value);
            }
            if (hosptype.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vHOSP_TYPE", hosptype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHOSP_TYPE", DBNull.Value);
            }
            if (hospzone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vHOSPITAL_ZONE", hospzone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vHOSPITAL_ZONE", DBNull.Value);
            }
            if (patzone.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vPATIENT_ZONE", patzone);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vPATIENT_ZONE", DBNull.Value);
            }
            if (ownertype.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vOWNERSHIPTYPE", ownertype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vOWNERSHIPTYPE", DBNull.Value);
            }
            if (callregarding.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vCALL_REGARDING", callregarding);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vCALL_REGARDING", DBNull.Value);
            }
            if (sourcecomplaint.Length > 1)
            {
                cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT", sourcecomplaint);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vSOURCECOMPLAINT", DBNull.Value);
            }
            if (complaintType.Length > 1)
            {
                cmd.Parameters.AddWithValue("vCOMPLAINT_TYPE", complaintType);
            }
            else
            {
                cmd.Parameters.AddWithValue("vCOMPLAINT_TYPE", DBNull.Value);
            }
            if (FromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", FromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_FROM", DBNull.Value);
            }
            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vDATE_TO", DBNull.Value);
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
}