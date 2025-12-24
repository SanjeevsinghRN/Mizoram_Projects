using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

public class HealthCampBillRequestDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    int DateInterval = 30;    
    #endregion

    #region CONSTRUCTOR
    public HealthCampBillRequestDAL()
    {
    }
    #endregion

    #region  PUBLIC METHODS

    #region HISTORY
    public DataTable DisplayMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select HSD.SPECIALISTS_DETAILS_ID,HSD.REFNO,HSD.HID,HSD.SPECIALIST_ID,ESD.REGISTRATION_NO ,ESD.SPECIALIST_NAME,ESD.EXPERIENCE,ESD.QUALIFICATION,ESD.REGISTRATION_NO,ESD.NO_CASES_HANDLED,ESD.MOBILE_NO ,ESD.CONTRACT_TYPE,MS.SPECIALITYNAME from HC_SPECIALISTS_DETAILS HSD left outer join HOSP_EMPANEL_SPECIALISTS_DETAIL ESD on HSD.SPECIALIST_ID=ESD.SPECIALIST_ID left outer join MEDICALSPECIALITY MS ON ESD.SPECIALITY_ID=MS.SPECIALITYID  where HSD.REFNO=? and HSD.HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplayNonMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select HOSD.OTHER_STAFF_DETAILS_ID,HOSD.REFNO,HOSD.HID,HOSD.STAFFID,EOSD.DEPARTMENTID,EOSD.STAFF_NAME ,EOSD.JOB_ROLE ,EOSD.QUALIFICATION,EOSD.EXPERIENCE,EOSD.CONTRACT_TYPE ,EOSD.MOBILE_NO ,REMARKS from HC_OTHER_STAFF_DETAILS HOSD left outer join HOSP_EMPANEL_OTHER_STAFF_DETAILS EOSD on HOSD.STAFFID=EOSD.STAFFID where HOSD.REFNO=? and HOSD.HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplayFunctionaryGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select HOSD.OTHER_STAFF_DETAILS_ID,HOSD.REFNO,HOSD.HID,HOSD.STAFFID,EOSD.DEPARTMENTID,EOSD.STAFF_NAME ,EOSD.JOB_ROLE ,EOSD.QUALIFICATION,EOSD.EXPERIENCE,EOSD.CONTRACT_TYPE ,EOSD.MOBILE_NO ,REMARKS from HC_OTHER_STAFF_DETAILS HOSD left outer join HOSP_EMPANEL_OTHER_STAFF_DETAILS EOSD on HOSD.STAFFID=EOSD.STAFFID where HOSD.REFNO=? and HOSD.HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplaySpeacialityGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HSSA.SCHEDULE_SPECIALITY_AFF_ID,HSSA.REFNO,HSSA.HID,MS.SPECIALITYNAME  from HC_SCHEDULE_SPECIALITY_AFF HSSA LEFT OUTER JOIN MEDICALSPECIALITY MS ON HSSA.SPECIALITY_ID=MS.SPECIALITYID WHERE HSSA.REFNO=? AND HSSA.HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataSet DisplayHealthCampData(string Reffno, string Hid)
    {
        DataSet HealthCamphData = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            HealthCamphData = new DataSet();
            cmd = new SqlCommand("USP_FILLHEALTHCAMP_BILLHISTORY", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            da = new SqlDataAdapter(cmd);
            da.Fill(HealthCamphData);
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
        }
        return HealthCamphData;
    }

    public DataTable DisplayHealthBillDetailData(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HCBD.BILLING_DETAILS_ID ,HCBD.REFNO ,HCBD.HID ,HCBD.CHARGE_TYPE_ID ,HCBD.DETAILS ,floor(HCBD.BILL_AMOUNT)BILL_AMOUNT,floor(HCBD.AMOUNT_PAYABLE)AMOUNT_PAYABLE,floor(HCBD.AMOUNT_NOT_PAYABLE)AMOUNT_NOT_PAYABLE  ," +
                            " HCBD.CONFIRM_PACKAGE,CTM.BILL_CHARGE_TYPE,(case when HCBD.IS_PART_OF_PACKAGE='1' then 'Yes' else 'No' end)IS_PART_OF_PACKAGE,HCBD.CONFIRM_PACKAGE FROM HC_HEALTH_CAMP_BILLING_DETAILS HCBD left outer join HC_CHARGE_TYPE_MASTER CTM on HCBD.CHARGE_TYPE_ID =CTM.CHARGE_TYPE_ID where HCBD.REFNO=? AND HCBD.HID=? ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplayHCPackageGV(string Reffno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT FB.*,PM.PACKAGE_NAME FROM (SELECT PA.PACKAGE_ID,sum(PA.AMOUNT)AMOUNT FROM HC_PACKAGE_AFFILIATE PA WHERE PA.REFNO=? and hid=(select max(hid) from HC_PACKAGE_AFFILIATE  where REFNO =?) group by PA.PACKAGE_ID )FB LEFT OUTER JOIN HC_PACKAGE_MASTER PM ON FB.PACKAGE_ID=PM.PACKAGE_ID";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplatBillDetail(string Reffno, string hid)
    {
       DataTable dt = null;
        //OleDbCommand cmd = null;
        //OleDbDataAdapter Adpt = null;
        //try
        //{
        //    string Strsql = "select hcbd.BILLING_DETAILS_ID,hcbd.REFNO,hcbd.HID,hcbd.DETAILS,hcbd.CHARGE_TYPE_ID,hcbd.BILL_AMOUNT,hcbd.IS_PART_OF_PACKAGE,hcbd.CONFIRM_PACKAGE,hcbd.AMOUNT_PAYABLE,CTM.BILL_CHARGE_TYPE from HC_HEALTH_CAMP_BILLING_DETAILS hcbd left outer join HC_CHARGE_TYPE_MASTER CTM on hcbd.CHARGE_TYPE_ID=ctm.CHARGE_TYPE_ID where hcbd.REFNO=? AND hcbd.HID=?";
        //    cmd = new OleDbCommand(Strsql, conn);
        //    cmd.Parameters.AddWithValue("@vReffno", Reffno);
        //    cmd.Parameters.AddWithValue("@vhid", hid);
        //    Adpt = new OleDbDataAdapter(cmd);
        //    dt = new DataTable();
        //    Adpt.Fill(dt);
        //}
        //catch (Exception ex)
        //{
        //    throw ex;
        //}
        //finally
        //{
        //    if (cmd != null)
        //    {
        //        cmd.Dispose();
        //    }
        //    if (Adpt != null)
        //    {
        //        Adpt.Dispose();
        //    }
        //}
        return dt;
   }

    public DataTable DisplayHCPackageItemsGV(string PackageId, string Reffno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select PA.PACKAGE_ID,PA.PACKAGE_ITEM_ID,PIM.PACKAGE_ITEM,PIM.ITEM_CHARGES,PIM.DESCRIPTION from HC_PACKAGE_AFFILIATE PA LEFT OUTER JOIN HC_PACKAGE_ITEM_MASTER PIM ON PA.PACKAGE_ITEM_ID=PIM.PACKAGE_ITEM_ID WHERE PACKAGE_ID=? AND PA.REFNO=? and hid=(select max(hid) from HC_PACKAGE_AFFILIATE  where REFNO =?)";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vPackageId", PackageId);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public string GetMaxHid(string reffno)
    {
        string MaxHid = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT MAX(HID) HID FROM HC_BILL WHERE REFNO =?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            MaxHid = Convert.ToString(dt.Rows[0]["HID"]);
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
        }
        return MaxHid;
    }

    public void ApproverHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, double TotalPkgRate, double ApproveAmt,string ApproveAmtword, string ApproveBy)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_CAMP_BILREQUEST_APPROVER", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@APPROVE_DETAIL", SqlDbType.Structured);
            param.Value = dtTable;
            cmd.Parameters.AddWithValue("@APPROVERSTATUS", Status);
            cmd.Parameters.AddWithValue("@APPROVERREMARK", Remark);
            cmd.Parameters.AddWithValue("@AREFNO", ReffNo);
            cmd.Parameters.AddWithValue("@AHID", Convert.ToInt64(strHid));
            cmd.Parameters.AddWithValue("@APPROVEDBY", ApproveBy);
            cmd.Parameters.AddWithValue("@ATOTALPACKAGERATE", TotalPkgRate);
            cmd.Parameters.AddWithValue("@APPROVEDAMOUNT", ApproveAmt);
            cmd.Parameters.AddWithValue("@APPROVEAMTWORD", ApproveAmtword);

            conn1.Open();
           cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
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

    #endregion

    #region TpaBillinf Inbox

    private bool IsValidDate(string strDate)
    {
        DateTime date;

        if (DateTime.TryParseExact(strDate, "DD/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public DataTable GetHealthCampScheme(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string selectQuery = "select TT.SCHEMEID,TT.HEALTHSCHEME FROM PAYER_HEALTHSCHEME TT WHERE  TT.ENTITYCODE=? ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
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
        }
        return dt;
    }

    public DataTable FillHealthCampTpaInboxGrid(string Scheme, string zone, string Hospital, string Status, string SerachQuries, string entitycode, string FROMDATE, string TODATE, string condition1)
    {
        DataTable dt = null;
        string StrCondition = "";
        string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
       // string type = "string";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            if (searchstr.Length > 2)
            {
                //long mob;
                //if (Int64.TryParse(searchstr, out mob))
                //{
                //    condquery += " AND ( A.MD_MOBILE  LIKE '%'+?+'%') AND A.PROVIDER_STATUS !='DRAFT' ";
                //    type = "number";
                //}
                //else
                //{
                condquery += " AND (UPPER(HCBF.REFNO) LIKE  '%'+?+'%' OR UPPER(HCSF.HC_TALUK) LIKE  '%'+?+'%' OR UPPER(HCSF.HC_VILLAGE) LIKE  '%'+?+'%' ) ";
                // }
            }
            if (Scheme.Length > 0)
            {
                StrCondition += " AND HCSF.HEALTHSCHEME=? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND HCSF.HOSPITAL_ZONE=? ";
            }
            if (Hospital.Length > 0)
            {
                StrCondition += " AND HCBF.HOSPITAL_CODE =? ";
            }
            if (Status.Length > 0)
            {
                StrCondition += " AND HCBF.CURRENT_STATUS=? ";
            }
            //if (btntype != "draft")
            //{
            //    if (userRole.Equals("Empanel"))
            //    {
            if (FROMDATE.Length>0 && TODATE.Length>0)
            {
                StrCondition += " AND CONVERT(DATETIME,HCBF.SUBMIT_TIME,103) BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1";
            }
            else
            {
                StrCondition += " AND HCBF.SUBMIT_TIME >GETDATE() -" + DateInterval;
            }
            //}
            //if (userRole.Equals("Empanel-Validator"))
            //{
            //    if (StrCondition.Length < 3)
            //    {
            //        StrCondition += " AND A.PROVIDER_SUBMIT_TIME >GETDATE() -" + DateInterval;
            //    }
            //}

            //    Strdraftcondition += "where A.PROVIDER_SUBMIT_TIME !=''";
            //}

            //if (Speciality.Length > 0)
            //{
            //    QuriesStr = "select A.* ,B.* from ((select A.* from (SELECT A.REFNO,A.HID ,A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.MD_NAME ,A.MD_MOBILE,A.VALIDATOR_STATUS,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS,A.PROVIDER_SUBMIT_TIME,A.VALIDATOR_TIME,A.APPROVE_TIME FROM HOSPITAL_EMPANELMENT_DATA A)A inner join (SELECT A.REFNO, max(A.HID)HID FROM HOSPITAL_EMPANELMENT_DATA A " + Strdraftcondition + " group by A.REFNO)b on A.REFNO=b.REFNO and a.HID=b.HID where PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + ")A " +
            //                 " inner join (select REFNO,HID,SPECIALITY from HOSP_EMPANEL_SPEC_WISE_INF_DETAILS where SPECIALITY =?)B on A.REFNO=b.REFNO and a.HID=b.HID )order by a.REFNO";
            //}
            //else
            //{
            //QuriesStr = "SELECT A.REFNO,A.HID,A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.MD_NAME ,A.MD_MOBILE,A.VALIDATOR_STATUS ,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS  FROM HOSPITAL_EMPANELMENT_DATA A where PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by A.REFNO ASC  ";
            QuriesStr = "SELECT HCBF.PAYER_CODE,HCBF.REFNO,HCSF.HID,HCBF.HOSPNAME,HCSF.HEALTHSCHEME,HCSF.HOSPITAL_ZONE,HCSF.HC_TALUK,HCSF.HC_DISTRICT,HCSF.HC_VILLAGE,HCSF.HC_DATE_FROM,HCSF.HC_DATE_TO,HCSF.DURATION,(convert(varchar,HCBF.SUBMIT_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.SUBMIT_TIME,100),7))SUBMIT_TIME ,(convert(varchar,HCBF.APPROVE_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.APPROVE_TIME,100),7))APPROVE_TIME,HCBF.TAT,HCBF.CURRENT_STATUS,floor(HCBF.TOTAL_BILL_AMOUNT)TOTAL_BILL_AMOUNT,floor(HCBF.APPROVED_AMOUNT)APPROVED_AMOUNT,HCBF.SUBMIT_BY ,HCBF.APPROVE_BY FROM(SELECT HCB.PAYER_CODE,HCB.REFNO,HCB.HID,MH.HOSPNAME,HCB.HOSPITAL_CODE,HCB.SUBMIT_TIME,HCB.APPROVE_TIME,HCB.TOTAL_BILL_AMOUNT,HCB.APPROVED_AMOUNT ,HCB.SUBMIT_BY ,HCB.APPROVE_BY,(CONVERT(VARCHAR, DATEPART(DAY, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)))TAT,HCB.CURRENT_STATUS FROM HC_BILL HCB LEFT OUTER JOIN MASTERHOSPITAL MH ON HCB.HOSPITAL_CODE=MH.HOSPCODE )HCBF" +
                       " LEFT OUTER JOIN (SELECT HCS.PAYER_CODE,HCS.REFNO,HCS.HID,phs.HEALTHSCHEME,HCS.HOSPITAL_ZONE,HCS.HC_DISTRICT,HCS.HC_TALUK ,HCS.HC_VILLAGE,convert(varchar,HCS.HC_DATE_FROM,103)HC_DATE_FROM,convert(varchar,HCS.HC_DATE_TO,103)HC_DATE_TO,DATEDIFF(DAY,HCS.HC_DATE_FROM,HCS.HC_DATE_TO)+1 DURATION,HCS.SUBMIT_BY,HCS.APPROVE_BY FROM HC_SCHEDULE HCS left outer join PAYER_HEALTHSCHEME PHS on hcs.PAYER_SCHEME_CODE=phs.SCHEMEID where HCS.HID=(SELECT MAX(HID) FROM HC_SCHEDULE  WHERE REFNO =HCS.REFNO))HCSF ON HCSF.REFNO=HCBF.REFNO  where HCBF.PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by HCBF.REFNO ASC";
            //}
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);

            if (searchstr.Length > 2)
            {
                //cmd.Parameters.AddWithValue("@searchkey", searchstr);
                //if (type == "string")
                //{
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                //}
            }
            if (Scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vScheme", Scheme);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vzone", zone);
            }
            if (Hospital.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vHospital", Hospital);
            }
            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vStatus", Status);
            }
            if (FROMDATE.Length>0 && TODATE.Length>0)
            {
                cmd.Parameters.AddWithValue("@vFROMDATE", FROMDATE);
                cmd.Parameters.AddWithValue("@vTODATE", TODATE);
            }

            dt = new DataTable();
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable DisplayRequestFielInfo(string Reffno, string Hid)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string selectQuery = "select floor(HCB.APPROVED_AMOUNT)APPROVED_AMOUNT,HCB.APPROVED_AMOUNT_IN_WORDS,HCB.APPROVE_STATUS,HCB.APPROVE_TIME,HCB.PAYER_REMARKS,HCB.PROVIDER_REMARKS,HCB.REFNO,HCB.HID,HCB.TOTAL_BILL_AMOUNT from HC_BILL HCB where HCB.REFNO=? AND HCB.HID=? ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@vReffno", Reffno);
            cmd.Parameters.AddWithValue("@vHid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw (ex);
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
        }
        return dt;
    }
    #endregion

    #region Hospital Bill inbox
    public DataTable FillHealthCampHospitalBillInboxGV(string Payercode, string Scheme, string zone, string Status, string SerachQuries, string entitycode, string BillDate, string condition1,string btntype)
    {
        DataTable dt = null;
        string StrCondition = "";
        string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
        // string type = "string";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            if (searchstr.Length > 2)
            {
                condquery += " AND (UPPER(HCBF.REFNO) LIKE  '%'+?+'%' OR UPPER(HCSF.HC_TALUK) LIKE  '%'+?+'%' OR UPPER(HCSF.HC_VILLAGE) LIKE  '%'+?+'%' ) ";
            }
            if (Payercode.Length > 0)
            {
                StrCondition += " AND HCU.PAYER_CODE=? ";
            }
            if (Scheme.Length > 0)
            {
                StrCondition += " AND PHS.HEALTHSCHEME=? ";
            }
            if (zone.Length > 0)
            {
                StrCondition += " AND HCU.HOSPITAL_ZONE=? ";
            }
            if (Status.Length > 0)
            {
                StrCondition += " AND HCU.CURRENT_STATUS=? ";
            }
            if (btntype != "PageLoad")
            {
                if (BillDate.Length > 0)
                {
                    StrCondition += " AND CONVERT(DATETIME,HCU.SUBMIT_TIME,103)=? ";
                }
                else
                {
                    StrCondition += " AND HCU.SUBMIT_TIME >GETDATE() -" + DateInterval;
                }
                QuriesStr ="select hcu.PAYER_CODE,hcu.REFNO,hcu.HEALTHSCHEME,hcu.HOSPITAL_ZONE,hcu.HC_DISTRICT,hcu.HC_TALUK,hcu.HC_VILLAGE,hcu.HC_DATE_FROM,hcu.HC_DATE_TO,hcu.DURATION,hcu.TAT,hcu.APPROVE_BY,hcu.SUBMIT_TIME,hcu.APPROVE_TIME,hcu.CURRENT_STATUS,hcu.TOTAL_BILL_AMOUNT,hcu.APPROVED_AMOUNT from (SELECT HCBF.PAYER_CODE,HCBF.REFNO,HCSF.HID,HCSF.HEALTHSCHEME,HCSF.HOSPITAL_ZONE,HCSF.HC_TALUK,HCBF.HOSPITAL_CODE,HCSF.HC_DISTRICT,HCSF.HC_VILLAGE,HCSF.HC_DATE_FROM,HCSF.HC_DATE_TO,HCSF.DURATION, "+
                           " (convert(varchar,HCBF.SUBMIT_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.SUBMIT_TIME,100),7))SUBMIT_TIME ,(convert(varchar,HCBF.APPROVE_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.APPROVE_TIME,100),7))APPROVE_TIME,HCBF.TAT,HCBF.CURRENT_STATUS,floor(HCBF.TOTAL_BILL_AMOUNT)TOTAL_BILL_AMOUNT,floor(HCBF.APPROVED_AMOUNT)APPROVED_AMOUNT,HCBF.SUBMIT_BY ,HCBF.APPROVE_BY FROM(SELECT HCB.PAYER_CODE,HCB.REFNO,HCB.HID,HCB.HOSPITAL_CODE,HCB.SUBMIT_TIME,HCB.APPROVE_TIME,HCB.TOTAL_BILL_AMOUNT, "+
                           " HCB.APPROVED_AMOUNT ,HCB.SUBMIT_BY ,HCB.APPROVE_BY,(CONVERT(VARCHAR, DATEPART(DAY, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)))TAT,HCB.CURRENT_STATUS FROM HC_BILL HCB)HCBF LEFT OUTER JOIN (SELECT HCS.PAYER_CODE,HCS.REFNO,HCS.HID,HCS.HOSPITAL_ZONE,phs.HEALTHSCHEME,HCS.HC_DISTRICT, "+
                           " HCS.HC_TALUK ,HCS.HC_VILLAGE,convert(varchar,HCS.HC_DATE_FROM,103)HC_DATE_FROM,convert(varchar,HCS.HC_DATE_TO,103)HC_DATE_TO,DATEDIFF(DAY,HCS.HC_DATE_FROM,HCS.HC_DATE_TO)+1 DURATION,HCS.SUBMIT_BY,HCS.APPROVE_BY FROM HC_SCHEDULE HCS left outer join PAYER_HEALTHSCHEME PHS on hcs.PAYER_SCHEME_CODE=phs.SCHEMEID where HCS.HID=(SELECT MAX(HID) FROM HC_SCHEDULE  WHERE REFNO =HCS.REFNO))HCSF ON HCSF.REFNO=HCBF.REFNO)HCU where HCU.HOSPITAL_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by HCU.REFNO ASC";
            }
            else
            {
                QuriesStr = "SELECT HCU.*,DATEDIFF(DAY,HCU.HC_DATE_FROM,HCU.HC_DATE_TO)DURATION, PHS.HEALTHSCHEME FROM (SELECT  HS.REFNO,HS.HID,HS.HOSPITAL_CODE,HS.CURRENT_STATUS, HS.PAYER_CODE,CONVERT(VARCHAR,HS.HC_DATE_FROM,103)HC_DATE_FROM,CONVERT(VARCHAR,HS.HC_DATE_TO,103)HC_DATE_TO,HS.HC_DISTRICT,HS.HC_TALUK,HS.HC_VILLAGE,HS.HOSPITAL_ZONE,HS.PAYER_SCHEME_CODE,HS.SUBMIT_BY,(CONVERT(VARCHAR,HS.SUBMIT_TIME,103) +' '+ RIGHT(CONVERT(VARCHAR, HS.SUBMIT_TIME,100),7))SUBMIT_TIME,(CONVERT(VARCHAR,HS.APPROVE_TIME,103) +' '+ RIGHT(CONVERT(VARCHAR, HS.APPROVE_TIME,100),7))APPROVE_TIME,(CONVERT(VARCHAR, DATEPART(DAY, HS.APPROVE_TIME-HS.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HS.APPROVE_TIME-HS.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HS.APPROVE_TIME-HS.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HS.APPROVE_TIME-HS.SUBMIT_TIME)))TAT FROM HC_SCHEDULE HS WHERE REFNO NOT IN (SELECT REFNO FROM HC_BILL GROUP BY REFNO) AND APPROVE_STATUS='APPROVED')HCU LEFT OUTER JOIN PAYER_HEALTHSCHEME PHS ON HCU.PAYER_SCHEME_CODE=PHS.SCHEMEID WHERE HCU.HOSPITAL_CODE=? " + condquery + " " + StrCondition + " ORDER BY HCU.REFNO ASC ";
            }
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@HOSPITALCODE", entitycode);

            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
            }
            if (Payercode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vPayerCode", Payercode);
            }
            if (Scheme.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vScheme", Scheme);
            }
            if (zone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vzone", zone);
            }
            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vStatus", Status);
            }
            if (btntype != "PageLoad")
            {
                if(BillDate.Length > 0)
                {
                    cmd.Parameters.AddWithValue("@vBillDates", BillDate);
                }
            }

            dt = new DataTable();
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    #endregion

    #region  Bill Request
    //Rajesh A
    public DataTable GetFunctionaryDetails(string ProviderCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            //string sql = "SELECT  a.*,b.* FROM HOSP_EMPANEL_PROVIDER_FUNCTIONARIES a,Hosp_Empanel_Master_Data_Ref b where a.REFNO = b.REFNO AND a.HID = b.HID";
            string sql = "SELECT a.* FROM HOSP_EMPANEL_PROVIDER_FUNCTIONARIES a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", ProviderCode);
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
        }
        return dt;
    }

    public DataTable GetHospSpeciality(string ProviderCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            //sql = "SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO INNER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.REFNO = SD.REFNO AND HE.HID = SD.HID AND HE.PROVIDER_CODE=? GROUP BY HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME";
            sql = "SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME FROM HC_SCHEDULE HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO INNER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.REFNO = SD.REFNO AND HE.HID = SD.HID AND HE.PROVIDER_CODE=? GROUP BY HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", ProviderCode);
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
        }
        return dt;
    }

    public DataTable FillEmpStaffInfoGrid(string PROVIDER_CODE)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT a.* FROM HOSP_EMPANEL_SPECIALISTS_DETAIL a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE = ?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        finally
        {
        }
        return dt;
    }

    public DataTable FillOtherStaffDetails(string PROVIDER_CODE)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT * FROM HOSP_EMPANEL_OTHER_STAFF_DETAILS a  INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on  a.REFNO = b.REFNO AND a.HID = b.HID AND  b.PROVIDER_CODE = ?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        finally
        {
        }
        return dt;
    }

    public void SaveLabEquipments(int ItemName, int Purpose, int Nos)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO #Temp_HC_LAB_EQUIPMENT(ItemNameID,Purpose,Nos) VALUES(?,?,?)";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("ItemName", ItemName);
            cmd.Parameters.AddWithValue("Purpose", Purpose);
            cmd.Parameters.AddWithValue("Nos", Nos);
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

    //Some body else
    public DataTable FillGenericDDL(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = " SELECT DRUG_LIST_ID,GENERIC_NAME FROM HC_DRUG_LIST_MASTER  WHERE ENTITY_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable FillBrandDDL(string druglistid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = " SELECT BRAND_NAME,CLASS FROM HC_DRUG_LIST_MASTER where DRUG_LIST_ID=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@DRUG_LIST_ID", druglistid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    //Rajesh A
    public DataTable PromotionalMaterialName(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select ITEM_NAME_INVENTORY_MASTER_ID,ITEM_NAME from HC_ITEM_NAME_INVENTORY_MASTER WHERE ITEM_TYPE='PROMOTIONAL MATERIALS' AND ENTITY_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable PromotionalMaterialPurpoase(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT ITEM_PURPOSE_INVENTORY_MASTER_ID,PURPOSE FROM HC_ITEM_PURPOSE_INVENTORY_MASTER WHERE ITEM_TYPE='PROMOTIONAL MATERIALS' AND ENTITY_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable AdministrativeMaterialName(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select ITEM_NAME_INVENTORY_MASTER_ID,ITEM_NAME from HC_ITEM_NAME_INVENTORY_MASTER WHERE ITEM_TYPE='GENERAL AND ADMINISTRATIVE' AND ENTITY_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public DataTable AdministrativeMaterialPurpoase(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT ITEM_PURPOSE_INVENTORY_MASTER_ID,PURPOSE FROM HC_ITEM_PURPOSE_INVENTORY_MASTER WHERE ITEM_TYPE='GENERAL AND ADMINISTRATIVE' AND ENTITY_CODE=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
        }
        return dt;
    }

    public void SaveFunctionaryDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_FUNCTIONARY_DETAILS(REFNO,HID,PROVIDER_FUNCTIONARIES_ID,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("PROVIDER_FUNCTIONARIES_ID", objHealthCampBillRequestBO.PROVIDER_FUNCTIONARIES_ID);
            cmd.Parameters.AddWithValue("CREATED_BY", userid);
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

    public void SaveSpecialities(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_SCHEDULE_SPECIALITY_AFF(REFNO,HID,SPECIALITY_ID,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("SPECIALITY_ID", objHealthCampBillRequestBO.SPECIALITY_ID);
            cmd.Parameters.AddWithValue("CREATED_BY", userid);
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

    public void SaveSpecialist(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_SPECIALISTS_DETAILS(REFNO,HID,SPECIALIST_ID,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("SPECIALITY_ID", objHealthCampBillRequestBO.SPECIALITY_ID);
            cmd.Parameters.AddWithValue("CREATED_BY", userid);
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

    public void SaveOtherStaffDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HOSP_EMPANEL_OTHER_STAFF_DETAILS(REFNO,HID,DEPARTMENTID,STAFF_NAME,JOB_ROLE,QUALIFICATION,EXPERIENCE,CONTRACT_TYPE,MOBILE_NO,REMARKS,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,?,?,?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("DEPARTMENTID", objHealthCampBillRequestBO.DepartmentID);
            cmd.Parameters.AddWithValue("STAFF_NAME", objHealthCampBillRequestBO.STAFF_NAME);
            cmd.Parameters.AddWithValue("JOB_ROLE", objHealthCampBillRequestBO.JOB_ROLE);
            cmd.Parameters.AddWithValue("QUALIFICATION", objHealthCampBillRequestBO.QUALIFICATION);
            cmd.Parameters.AddWithValue("EXPERIENCE", objHealthCampBillRequestBO.EXPERIENCE);
            cmd.Parameters.AddWithValue("CONTRACT_TYPE", objHealthCampBillRequestBO.CONTRACT_TYPE);
            cmd.Parameters.AddWithValue("MOBILE_NO", objHealthCampBillRequestBO.MOBILE_NO);
            cmd.Parameters.AddWithValue("REMARKS", objHealthCampBillRequestBO.REMARKS);
            cmd.Parameters.AddWithValue("CREATED_BY", objHealthCampBillRequestBO.CREATED_BY);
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

    public void SaveLabEquipmentDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_LAB_EQUIPMENT(REFNO,HID,ITEM_NAME_ID,ITEM_PURPOSE_ID,NOS,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("ITEM_NAME_ID", objHealthCampBillRequestBO.ITEM_NAME_ID);
            cmd.Parameters.AddWithValue("Item_Purpose_ID", objHealthCampBillRequestBO.ITEM_PURPOSE_ID);
            cmd.Parameters.AddWithValue("NOS", objHealthCampBillRequestBO.NOS);
            cmd.Parameters.AddWithValue("CREATED_BY", objHealthCampBillRequestBO.CREATED_BY);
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

    public void SaveDrugListDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_DRUG_LIST(REFNO,HID,DRUG_LIST_MASTER_ID,STRENGTH,QUANTITY,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("ITEM_NAME_ID", objHealthCampBillRequestBO.DRUG_LIST_MASTER_ID);
            cmd.Parameters.AddWithValue("Item_Purpose_ID", objHealthCampBillRequestBO.STRENGTH);
            cmd.Parameters.AddWithValue("NOS", objHealthCampBillRequestBO.QUANTITY);
            cmd.Parameters.AddWithValue("CREATED_BY", objHealthCampBillRequestBO.CREATED_BY);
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

    public void SavePROMOTIONALMATERIALS(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string strsql = "";
        try
        {
            strsql = "INSERT INTO HC_PROMOTIONAL_MATERIALS(REFNO,HID,ITEM_NAME_ID,ITEM_PURPOSE_ID,NOS,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("ITEM_NAME_ID", objHealthCampBillRequestBO.ITEM_NAME_ID);
            cmd.Parameters.AddWithValue("ITEM_PURPOSE_ID", objHealthCampBillRequestBO.ITEM_PURPOSE_ID);
            cmd.Parameters.AddWithValue("NOS", objHealthCampBillRequestBO.NOS);
            cmd.Parameters.AddWithValue("CREATED_BY", userid);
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

    public string InsertHealthCampBillRequestDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        OleDbCommand cmd = null;
        string refNo = "";
        try
        {
            cmd = new OleDbCommand("USP_INSERT_HEALTHCAMP_BILLREQUEST", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", objHealthCampBillRequestBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHealthCampBillRequestBO.HID);
            cmd.Parameters.AddWithValue("@PROVIDER_FUNCTIONARIES_ID", objHealthCampBillRequestBO.PROVIDER_FUNCTIONARIES_ID);
            cmd.Parameters.AddWithValue("@SPECIALISTS_DETAILS_ID", objHealthCampBillRequestBO.SPECIALISTS_DETAILS_ID);
            cmd.Parameters.AddWithValue("@SPECIALIST_ID", objHealthCampBillRequestBO.SPECIALIST_ID);
            cmd.Parameters.AddWithValue("@SPECIALITY_ID", objHealthCampBillRequestBO.SPECIALITY_ID);
            cmd.Parameters.AddWithValue("@StaffID", objHealthCampBillRequestBO.StaffID);
            cmd.Parameters.AddWithValue("@ITEM_NAME_ID", objHealthCampBillRequestBO.ITEM_NAME_ID);
            cmd.Parameters.AddWithValue("@ITEM_PURPOSE_ID", objHealthCampBillRequestBO.ITEM_PURPOSE_ID);
            cmd.Parameters.AddWithValue("@NOS", objHealthCampBillRequestBO.NOS);
            cmd.Parameters.AddWithValue("@DRUG_LIST_MASTER_ID", objHealthCampBillRequestBO.DRUG_LIST_MASTER_ID);
            cmd.Parameters.AddWithValue("@STRENGTH", objHealthCampBillRequestBO.STRENGTH);
            cmd.Parameters.AddWithValue("@QUANTITY", objHealthCampBillRequestBO.QUANTITY);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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
        return refNo;
    }

    //Someone else
    public void InsertBillReq(string RefNo, int Hid, DataTable SpDt, string userid, string entitycode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@PAYER_CODE", entitycode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@HC_DRUG_LIST", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    //Rajesh A
    public void InsertBillRequestFunctionaryDetails(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_FunctionaryDetails", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@PAYER_CODE", EntityCode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@Functionary_Details_Type", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    public void InsertBillRequestHCSpecialities(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_Specialities", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@PAYER_CODE", EntityCode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@Speciality_Details_Type", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    public void InsertBillRequestHCSpecialist(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_SPECIALISTS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@PAYER_CODE", EntityCode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@HC_Specialist_Type", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    public void InsertBillRequestHCOtherStaffDetails(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_OTHERSTAFFDETAILS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            cmd.Parameters.AddWithValue("@PAYER_CODE", EntityCode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@HC_OTHERSTAFFDETAILS_TYPE", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    public void InsertBillRequestHCLabEquipment(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_LABEQUIPMENT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@HC_LAB_EQUIPMENT_TYPE", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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

    public void InsertPromotionalMaterials(string RefNo, int Hid, DataTable SpDt, string userid, string entitycode)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("HC_BILLREQUEST_PROMOTIONAL_MATERIALS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", RefNo);
            cmd.Parameters.AddWithValue("@HID", Hid);
            cmd.Parameters.AddWithValue("@CREATED_BY", userid);
            //cmd.Parameters.AddWithValue("@PAYER_CODE", entitycode);
            SqlParameter param1 = cmd.Parameters.AddWithValue("@HC_PROMOTIONAL_MATERIALS_TYPE", SqlDbType.Structured);
            param1.Value = SpDt;
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            Ex.ToString();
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
    #endregion

    #endregion
}
