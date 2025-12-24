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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            string Strsql = "SELECT HFD.REFNO,HFD.HID,HFD.PROVIDER_FUNCTIONARIES_ID,HEPF.FUNCTIONARY,HEPF.MOBILE,HEPF.FAX,HEPF.EMAIL,c.MASTER_TYPE_DATA  FROM HC_FUNCTIONARY_DETAILS HFD LEFT OUTER JOIN  HOSP_EMPANEL_PROVIDER_FUNCTIONARIES HEPF ON HFD.PROVIDER_FUNCTIONARIES_ID=HEPF.PROVIDER_FUNCTIONARIES_ID left outer join MASTER_TYPE_DATABASE c on HEPF.FUNCTIONARY_TYPE_ID=c.MASTER_TYPE_DATA_ID WHERE HFD.REFNO=? AND HFD.HID=?";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            string Strsql = "SELECT HSSA.SCHEDULE_SPECIALITY_AFF_ID,HSSA.REFNO,HSSA.HID,MS.SPECIALITYNAME  from HC_SCHEDULE_SPECIALITY_AFF HSSA LEFT OUTER JOIN MEDICALSPECIALITY MS ON HSSA.SPECIALITY_ID=MS.SPECIALITYID WHERE HSSA.REFNO=? AND HSSA.HID=(select max(hid) hid from HC_SCHEDULE_SPECIALITY_AFF where refno=?)";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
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
            string Strsql = "SELECT HCBD.BILLING_DETAILS_ID ,HCBD.REFNO ,HCBD.HID ,HCBD.CHARGE_TYPE_ID ,HCBD.DETAILS ,floor(HCBD.BILL_AMOUNT)BILL_AMOUNT,(case when floor(HCBD.AMOUNT_PAYABLE)=0 then null else floor(HCBD.AMOUNT_PAYABLE) end)AMOUNT_PAYABLE ,(case when floor(HCBD.AMOUNT_NOT_PAYABLE)=0 then null else floor(HCBD.AMOUNT_NOT_PAYABLE)end)AMOUNT_NOT_PAYABLE  ," +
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            string Strsql = "SELECT FB.*,PM.PACKAGE_NAME FROM (SELECT PA.PACKAGE_ID,sum(PA.AMOUNT)AMOUNT ,PA.isenable FROM HC_PACKAGE_AFFILIATE PA WHERE PA.REFNO=? and hid=(select max(hid) from HC_PACKAGE_AFFILIATE  where REFNO =?) group by PA.PACKAGE_ID ,pa.isenable )FB LEFT OUTER JOIN HC_PACKAGE_MASTER PM ON FB.PACKAGE_ID=PM.PACKAGE_ID";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MaxHid;
    }

    public void ApproverHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, double TotalPkgRate, double ApproveAmt, double TotalApprovepaybal, string ApproveAmtword, string ApproveBy)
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
            cmd.Parameters.AddWithValue("@TOTAL_AMOUNT_PAYABLE", TotalApprovepaybal);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void BillingApprovePkgid(string refno, string hid_pkgds)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string strsql = "";
        string strsql2 = "";
        try
        {
            strsql = "UPDATE HC_PACKAGE_AFFILIATE SET isenable ='1' WHERE REFNO=? AND HID=(select MAX(hid) hid from HC_PACKAGE_AFFILIATE where REFNO=?) and PACKAGE_ID IN(" + hid_pkgds + ")";
            strsql2 = "UPDATE HC_PACKAGE_AFFILIATE SET isenable ='0' WHERE REFNO=? AND HID=(select MAX(hid) hid from HC_PACKAGE_AFFILIATE where REFNO=?) and PACKAGE_ID not in (" + hid_pkgds + ")";

            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@vrefno", refno);
            cmd.Parameters.AddWithValue("@vrefno", refno);

            cmd1 = new OleDbCommand(strsql2, conn);
            cmd1.Parameters.AddWithValue("@vrefno", refno);
            cmd1.Parameters.AddWithValue("@vrefno", refno);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (FROMDATE.Length > 0 && TODATE.Length > 0)
            {
                StrCondition += " AND CONVERT(DATETIME,HCBF.SUBMIT_TIME,103)+1 BETWEEN CONVERT(DATETIME,?,103) AND CONVERT(DATETIME,?,103)+1";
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
            QuriesStr = "select * from(SELECT HCB.PAYER_CODE,HCB.REFNO,HCB.HID,HCB.HOSPITAL_CODE,(convert(varchar,HCB.SUBMIT_TIME,103) +' '+ RIGHT(convert(varchar, HCB.SUBMIT_TIME,100),7))SUBMIT_TIME1,HCB.SUBMIT_TIME,(convert(varchar,HCB.APPROVE_TIME,103) +' '+ RIGHT(convert(varchar, HCB.APPROVE_TIME,100),7))APPROVE_TIME1,HCB.APPROVE_TIME,HCB.TOTAL_BILL_AMOUNT,HCB.APPROVED_AMOUNT ,HCB.SUBMIT_BY ,HCB.APPROVE_BY,(CONVERT(VARCHAR, DATEPART(DAY, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)))TAT,HCB.CURRENT_STATUS FROM HC_BILL HCB where HCB.hid=(select MAX(hid) from HC_BILL where REFNO=hcb.REFNO))HCBF left outer join MASTERHOSPITAL MH ON HCBF.HOSPITAL_CODE=MH.HOSPCODE" +
                       " LEFT OUTER JOIN (select * from(SELECT HCS.PAYER_CODE,HCS.REFNO,HCS.HID,HCS.HOSPITAL_ZONE,HCS.PAYER_SCHEME_CODE,HCS.HC_DISTRICT,HCS.HC_TALUK ,HCS.HC_VILLAGE,convert(varchar,HCS.HC_DATE_FROM,103)HC_DATE_FROM1,HCS.HC_DATE_FROM,convert(varchar,HCS.HC_DATE_TO,103)HC_DATE_TO1,HCS.HC_DATE_TO,DATEDIFF(DAY,HCS.HC_DATE_FROM,HCS.HC_DATE_TO)+1 DURATION,HCS.SUBMIT_BY,HCS.APPROVE_BY FROM HC_SCHEDULE HCS where HCS.HID=(SELECT MAX(HID)HID FROM HC_SCHEDULE  WHERE REFNO =HCS.REFNO))HCS left outer join PAYER_HEALTHSCHEME PHS on HCS.PAYER_SCHEME_CODE=phs.SCHEMEID)HCSF on HCBF.REFNO=HCSF.REFNO  where HCBF.PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by HCBF.SUBMIT_TIME DESC";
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
            if (FROMDATE.Length > 0 && TODATE.Length > 0)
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            string selectQuery = "select floor(HCB.APPROVED_AMOUNT)APPROVED_AMOUNT,HCB.APPROVED_AMOUNT_IN_WORDS,HCB.APPROVE_STATUS,HCB.APPROVE_TIME,HCB.PAYER_REMARKS,HCB.PROVIDER_REMARKS,HCB.REFNO,HCB.HID,HCB.TOTAL_BILL_AMOUNT,HCB.TOTAL_AMOUNT_PAYABLE,hcb.TOTAL_PACKAGE_RATE_APP  from HC_BILL HCB where HCB.REFNO=? AND HCB.HID=? ";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion

    #region Hospital Bill inbox
    public DataTable FillHealthCampHospitalBillInboxGV(string Payercode, string Scheme, string zone, string Status, string SerachQuries, string entitycode, string BillDate, string condition1, string btntype)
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
                condquery += " AND (UPPER(HCU.REFNO) LIKE  '%'+?+'%' OR UPPER(HCU.HC_TALUK) LIKE  '%'+?+'%' OR UPPER(HCU.HC_VILLAGE) LIKE  '%'+?+'%' ) ";
            }
            if (Payercode.Length > 0)
            {
                StrCondition += " AND HCU.PAYER_CODE=? ";
            }
            if (Scheme.Length > 0)
            {
                StrCondition += " AND HCU.PAYER_SCHEME_CODE=? ";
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
                if (BillDate.Length > 0 && (btntype.Equals("unprocessed") || btntype.Equals("all")))
                {
                    StrCondition += " AND CONVERT(varchar,HCU.SUBMIT_TIME,103)=? ";
                }
                else if (BillDate.Length > 0 && btntype.Equals("processed"))
                {
                    StrCondition += " AND CONVERT(varchar,HCU.APPROVE_TIME,103)=? ";
                }
                else
                {
                    StrCondition += " AND HCU.SUBMIT_TIME >GETDATE() -" + DateInterval;
                }
                QuriesStr = "select hcu.PAYER_CODE,hcu.REFNO,hcu.HEALTHSCHEME,hcu.HOSPITAL_ZONE,hcu.HC_DISTRICT,hcu.HC_TALUK,hcu.HC_VILLAGE,hcu.HC_DATE_FROM,hcu.HC_DATE_FROM1,hcu.HC_DATE_TO,hcu.HC_DATE_TO1,hcu.DURATION,hcu.TAT,hcu.APPROVE_BY,hcu.SUBMIT_TIME1,HCU.SUBMIT_TIME,HCU.APPROVE_TIME, hcu.APPROVE_TIME1,hcu.CURRENT_STATUS,HCU.PAYER_SCHEME_CODE,hcu.TOTAL_BILL_AMOUNT,hcu.APPROVED_AMOUNT,MT.TPANAME FROM(SELECT HCBF.PAYER_CODE,HCBF.REFNO,HCSF.HID,HCSF.HEALTHSCHEME,HCSF.HOSPITAL_ZONE,HCSF.HC_TALUK,HCBF.HOSPITAL_CODE,HCSF.HC_DISTRICT,HCSF.HC_VILLAGE,HCSF.HC_DATE_FROM1,HCSF.HC_DATE_FROM,HCSF.HC_DATE_TO1,HCSF.HC_DATE_TO,HCSF.DURATION,(convert(varchar,HCBF.SUBMIT_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.SUBMIT_TIME,100),7))SUBMIT_TIME1 ,HCBF.SUBMIT_TIME,(convert(varchar,HCBF.APPROVE_TIME,103) +' '+ RIGHT(convert(varchar, HCBF.APPROVE_TIME,100),7))APPROVE_TIME1,HCBF.APPROVE_TIME,HCBF.TAT,HCBF.CURRENT_STATUS,floor(HCBF.TOTAL_BILL_AMOUNT)TOTAL_BILL_AMOUNT,floor(HCBF.APPROVED_AMOUNT)APPROVED_AMOUNT,HCBF.SUBMIT_BY,HCBF.APPROVE_BY,HCSF.PAYER_SCHEME_CODE FROM " +
                            "(SELECT HCB.PAYER_CODE,HCB.REFNO,HCB.HID,HCB.HOSPITAL_CODE,HCB.SUBMIT_TIME,HCB.APPROVE_TIME,HCB.TOTAL_BILL_AMOUNT,  HCB.APPROVED_AMOUNT ,HCB.SUBMIT_BY ,HCB.APPROVE_BY,(CONVERT(VARCHAR, DATEPART(DAY,HCB.APPROVE_TIME-HCB.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HCB.APPROVE_TIME-HCB.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HCB.APPROVE_TIME-HCB.SUBMIT_TIME)))TAT,HCB.CURRENT_STATUS FROM HC_BILL HCB where HCB.HID=(select MAX(HID) from HC_BILL where REFNO=HCB.REFNO))HCBF LEFT OUTER JOIN (select HCS.*,phs.HEALTHSCHEME from(SELECT HCS.PAYER_CODE,HCS.REFNO,HCS.HID,HCS.HOSPITAL_ZONE,HCS.PAYER_SCHEME_CODE,HCS.HC_DISTRICT,HCS.HC_TALUK ,HCS.HC_VILLAGE,convert(varchar,HCS.HC_DATE_FROM,103)HC_DATE_FROM1,HCS.HC_DATE_FROM,convert(varchar,HCS.HC_DATE_TO,103)HC_DATE_TO1,HCS.HC_DATE_TO,DATEDIFF(DAY,HCS.HC_DATE_FROM,HCS.HC_DATE_TO)+1 DURATION,HCS.SUBMIT_BY,HCS.APPROVE_BY FROM HC_SCHEDULE HCS" +
                            " where HCS.HID=(SELECT MAX(HID) FROM HC_SCHEDULE  WHERE REFNO =HCS.REFNO))HCS left outer join PAYER_HEALTHSCHEME PHS on hcs.PAYER_SCHEME_CODE=phs.SCHEMEID)HCSF ON HCSF.REFNO=HCBF.REFNO)HCU left outer join MASTERTPA MT on hcu.PAYER_CODE=mt.TPACODE where HCU.HOSPITAL_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by HCU.SUBMIT_TIME desc";
            }
            else
            {
                QuriesStr = "SELECT HCU.*,PHS.HEALTHSCHEME,MT.TPANAME FROM (SELECT  HS.REFNO,HS.HID,HS.HOSPITAL_CODE,HS.CURRENT_STATUS, HS.PAYER_CODE,HS.HC_DATE_FROM,HS.HC_DATE_TO,CONVERT(VARCHAR,HS.HC_DATE_FROM,103)HC_DATE_FROM1,CONVERT(VARCHAR,HS.HC_DATE_TO,103)HC_DATE_TO1,DATEDIFF(DAY,HS.HC_DATE_FROM,HS.HC_DATE_TO)+1 DURATION,HS.HC_DISTRICT,HS.HC_TALUK,HS.HC_VILLAGE,HS.HOSPITAL_ZONE,HS.PAYER_SCHEME_CODE,HS.SUBMIT_BY,(CONVERT(VARCHAR,HS.SUBMIT_TIME,103) +' '+ RIGHT(CONVERT(VARCHAR, HS.SUBMIT_TIME,100),7))SUBMIT_TIME,(CONVERT(VARCHAR,HS.APPROVE_TIME,103) +' '+ RIGHT(CONVERT(VARCHAR, HS.APPROVE_TIME,100),7))APPROVE_TIME,(CONVERT(VARCHAR, DATEPART(DAY, HS.APPROVE_TIME-HS.SUBMIT_TIME)-1) +' '+ CONVERT(VARCHAR,DATEPART(HOUR, HS.APPROVE_TIME-HS.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(MINUTE, HS.APPROVE_TIME-HS.SUBMIT_TIME))+ ':'+ CONVERT(VARCHAR,DATEPART(SECOND, HS.APPROVE_TIME-HS.SUBMIT_TIME)))TAT,HS.IS_INDENT FROM HC_SCHEDULE HS WHERE REFNO NOT IN (SELECT REFNO FROM HC_BILL GROUP BY REFNO) AND HS.APPROVE_STATUS='ACCEPT')HCU LEFT OUTER JOIN PAYER_HEALTHSCHEME PHS ON (HCU.PAYER_SCHEME_CODE=PHS.SCHEMEID) left outer join MASTERTPA MT on (hcu.PAYER_CODE=mt.TPACODE) WHERE HCU.HOSPITAL_CODE=? " + condquery + " " + StrCondition + " ORDER BY HCU.REFNO ASC ";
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
                if (BillDate.Length > 0)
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public Int64 CountAttendes(string refno)
    {
        Int64 count = 0;
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT COUNT(ATTENDEE_ID)ATTENDEE_ID from HC_ATTENDEE_CAMP_AFFILIATE where REFNO=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", refno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            count = Convert.ToInt64(dt.Rows[0]["ATTENDEE_ID"]);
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
        return count;
    }
    #endregion

    #region  Bill Request
    public DataTable GetFunctionaryDetails(string ProviderCode, string refno, string hid)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            //string sql = "SELECT  a.*,b.* FROM HOSP_EMPANEL_PROVIDER_FUNCTIONARIES a,Hosp_Empanel_Master_Data_Ref b where a.REFNO = b.REFNO AND a.HID = b.HID";
            string sql = " select EF.* ,HF.FUNCTIONARY_DETAILS_ID from(SELECT a.PROVIDER_FUNCTIONARIES_ID,a.FUNCTIONARY,a.MOBILE,a.FAX,a.EMAIL,c.MASTER_TYPE_DATA FROM HOSP_EMPANEL_PROVIDER_FUNCTIONARIES a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE = ? left outer join MASTER_TYPE_DATABASE c on a.FUNCTIONARY_TYPE_ID=c.MASTER_TYPE_DATA_ID)EF left outer join (SELECT PROVIDER_FUNCTIONARIES_ID,FUNCTIONARY_DETAILS_ID,REFNO,HID from HC_FUNCTIONARY_DETAILS where REFNO=? AND HID=? )HF on EF.PROVIDER_FUNCTIONARIES_ID=HF.PROVIDER_FUNCTIONARIES_ID ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("PROVIDER_CODE", ProviderCode);
            cmd.Parameters.AddWithValue("REFNO", refno);
            cmd.Parameters.AddWithValue("HID", hid);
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

    public DataTable GetHospSpeciality(string Refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            //sql = "SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SD ON HE.REFNO=SD.REFNO INNER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE HE.REFNO = SD.REFNO AND HE.HID = SD.HID AND HE.PROVIDER_CODE=? GROUP BY HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME";
            sql = "SELECT SD.SPECIALITY_ID,SD.REFNO,SD.HID,MS.SPECIALITYNAME FROM HC_SCHEDULE_SPECIALITY_AFF SD INNER JOIN MEDICALSPECIALITY MS   ON SD.SPECIALITY_ID=MS.SPECIALITYID WHERE SD.REFNO=? AND SD.HID=(SELECT MAX(HID)HID FROM HC_SCHEDULE_SPECIALITY_AFF WHERE REFNO=?)";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@vRefno", Refno);
            cmd.Parameters.AddWithValue("@vRefno", Refno);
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

    public DataTable FillEmpStaffInfoGrid(string PROVIDER_CODE, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string strsql = "";
        try
        {
            if (entitytype.Equals("H"))
            {
                strsql = "select ES.* ,HS.SPECIALISTS_DETAILS_ID  from(SELECT a.*,c.SPECIALITYNAME FROM HOSP_EMPANEL_SPECIALISTS_DETAIL a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE =? left outer join MEDICALSPECIALITY c on a.SPECIALITY_ID=c.SPECIALITYID)ES left outer join (select SPECIALISTS_DETAILS_ID,SPECIALIST_ID ,REFNO,HID from HC_SPECIALISTS_DETAILS where REFNO=? AND HID=?)HS on es.SPECIALIST_ID=hs.SPECIALIST_ID";
            }
            else
            {
                strsql = "select ES.* ,HS.SPECIALISTS_DETAILS_ID  from(select SPECIALISTS_DETAILS_ID,SPECIALIST_ID ,REFNO,HID from HC_SPECIALISTS_DETAILS where REFNO=? AND HID=?)HS inner join (SELECT a.*,c.SPECIALITYNAME FROM HOSP_EMPANEL_SPECIALISTS_DETAIL a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on a.REFNO = b.REFNO AND a.HID = b.HID AND b.PROVIDER_CODE =? left outer join MEDICALSPECIALITY c on a.SPECIALITY_ID=c.SPECIALITYID)ES on es.SPECIALIST_ID=hs.SPECIALIST_ID";
            }
            cmd = new OleDbCommand(strsql, conn);
            if (entitytype.Equals("H"))
            {
                cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
                cmd.Parameters.AddWithValue("REFNO", refno);
                cmd.Parameters.AddWithValue("HID", hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("REFNO", refno);
                cmd.Parameters.AddWithValue("HID", hid);
                cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
            }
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillOtherStaffDetails(string PROVIDER_CODE, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string strsql = "";
        try
        {
            if (entitytype.Equals("H"))
            {
                strsql = "select EOS.*,HOS.OTHER_STAFF_DETAILS_ID from(SELECT a.* FROM HOSP_EMPANEL_OTHER_STAFF_DETAILS a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on  a.REFNO = b.REFNO AND a.HID = b.HID AND  b.PROVIDER_CODE =?)EOS left outer join (select OTHER_STAFF_DETAILS_ID,STAFFID,REFNO,HID from HC_OTHER_STAFF_DETAILS where REFNO=? AND HID=?)HOS on EOS.STAFFID=HOS.STAFFID";
            }
            else
            {
                strsql = "select EOS.*,HOS.OTHER_STAFF_DETAILS_ID from(select OTHER_STAFF_DETAILS_ID,STAFFID,REFNO,HID from HC_OTHER_STAFF_DETAILS where REFNO=? AND HID=?)HOS inner join (SELECT a.* FROM HOSP_EMPANEL_OTHER_STAFF_DETAILS a INNER JOIN HOSP_EMPANEL_MASTER_DATA_REF b on  a.REFNO = b.REFNO AND a.HID = b.HID AND  b.PROVIDER_CODE =?)EOS on EOS.STAFFID=HOS.STAFFID";
            }
            cmd = new OleDbCommand(strsql, conn);
            if (entitytype.Equals("H"))
            {
                cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
                cmd.Parameters.AddWithValue("REFNO", refno);
                cmd.Parameters.AddWithValue("HID", hid);
            }
            else
            {
                cmd.Parameters.AddWithValue("REFNO", refno);
                cmd.Parameters.AddWithValue("HID", hid);
                cmd.Parameters.AddWithValue("PROVIDER_CODE", PROVIDER_CODE);
            }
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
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

    public DataTable GetHCBillingDetails(string refno, string hid, string entitycode, string entitytype)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string strsql = "";
        try
        {
            if (entitytype.Equals("H"))
            {
              strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HCBD.BILLING_DETAILS_ID ,HCBD.REFNO ,HCBD.HID,floor(HCBD.BILL_AMOUNT)BILL_AMOUNT,HCBD.IS_PART_OF_PACKAGE,hcbd.DETAILS from HC_CHARGE_TYPE_MASTER CTM left outer join HC_HEALTH_CAMP_BILLING_DETAILS HCBD on ctm.CHARGE_TYPE_ID=hcbd.CHARGE_TYPE_ID and hcbd.REFNO=? and hcbd.HID=?)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=?  group by PAYER_CODE)";
            }
            else
            {
                strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HCBD.BILLING_DETAILS_ID ,HCBD.REFNO ,HCBD.HID,floor(HCBD.BILL_AMOUNT)BILL_AMOUNT,HCBD.IS_PART_OF_PACKAGE,hcbd.DETAILS from  HC_HEALTH_CAMP_BILLING_DETAILS HCBD left outer join  HC_CHARGE_TYPE_MASTER CTM on ctm.CHARGE_TYPE_ID=hcbd.CHARGE_TYPE_ID and hcbd.REFNO=? and hcbd.HID=?)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
            }
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception EX)
        {
            throw EX;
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHCBillingDetails1(string refno, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HCBD.BILLING_DETAILS_ID ,HCBD.REFNO ,HCBD.HID,floor(HCBD.BILL_AMOUNT)BILL_AMOUNT,HCBD.IS_PART_OF_PACKAGE,hcbd.DETAILS from HC_CHARGE_TYPE_MASTER CTM left outer join HC_HEALTH_CAMP_BILLING_DETAILS HCBD on ctm.CHARGE_TYPE_ID=hcbd.CHARGE_TYPE_ID and hcbd.REFNO=? and hcbd.HID=(select MAX(hid)from HC_HEALTH_CAMP_BILLING_DETAILS where REFNO=?))aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=?  group by PAYER_CODE)";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception EX)
        {
            throw EX;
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHCBillingUploadFilesDetail(string refno, string hid, string entitycode, string entitytype)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string strsql = "";
        try
        {
            if (entitytype.Equals("H"))
            {
                strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HBRUD.REFNO ,HBRUD.HID,HBRUD.UPLOAD_DOC_ID ,HBRUD.UPLOAD_DOC,HBRUD.REMARKS from HC_CHARGE_TYPE_MASTER CTM left outer join HC_BILL_REQUEST_UPLOAD_DOC HBRUD on ctm.CHARGE_TYPE_ID=HBRUD.CHARGE_TYPE_ID and HBRUD.REFNO=? and HBRUD.HID=?)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
            }
            else
            {
                strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HBRUD.REFNO ,HBRUD.HID,HBRUD.UPLOAD_DOC_ID ,HBRUD.UPLOAD_DOC,HBRUD.REMARKS from  HC_BILL_REQUEST_UPLOAD_DOC HBRUD left outer join HC_CHARGE_TYPE_MASTER CTM   on ctm.CHARGE_TYPE_ID=HBRUD.CHARGE_TYPE_ID and HBRUD.REFNO=? and HBRUD.HID=?)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
            }
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception EX)
        {
            throw EX;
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHCBillingUploadFilesDetail1(string refno, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select aa.* from (select ctm.CHARGE_TYPE_ID,ctm.ENTITY_CODE, CTM.BILL_CHARGE_TYPE,HBRUD.REFNO ,HBRUD.HID,HBRUD.UPLOAD_DOC_ID ,HBRUD.UPLOAD_DOC,HBRUD.REMARKS from HC_CHARGE_TYPE_MASTER CTM left outer join HC_BILL_REQUEST_UPLOAD_DOC HBRUD on ctm.CHARGE_TYPE_ID=HBRUD.CHARGE_TYPE_ID and HBRUD.REFNO=? and HBRUD.HID=(select MAX(hid)from HC_HEALTH_CAMP_BILLING_DETAILS where REFNO=?))aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("vrefno", refno);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        catch (Exception EX)
        {
            throw EX;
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataSet GetHCIndentBillINfo(string Reffno, string providercode)
    {
        DataSet HealthCamphData = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            HealthCamphData = new DataSet();
            cmd = new SqlCommand("UDP_HC_INDENT_BILLDETAIL", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", Reffno);
            cmd.Parameters.AddWithValue("@VPROVIDERCODE", providercode);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return HealthCamphData;
    }

    public DataSet GetHCIndentBillINfo1(string Reffno, String hid)
    {
        DataSet HealthCamphData = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        try
        {
            HealthCamphData = new DataSet();
            cmd = new SqlCommand("UDP_HC_INDENT_BILLDETAIL1", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vREFNO", Reffno);
            cmd.Parameters.AddWithValue("@HID", hid);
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return HealthCamphData;
    }

    public DataTable FillGenericDDL(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            //string strsql = " SELECT DRUG_LIST_ID,GENERIC_NAME FROM HC_DRUG_LIST_MASTER  WHERE ENTITY_CODE=?";
            string strsql = "select aa.* from(SELECT DRUG_LIST_ID,BRAND_NAME,ENTITY_CODE FROM HC_DRUG_LIST_MASTER)aa where aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillBrandDDL(string druglistid, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select aa.* from(SELECT DRUG_LIST_ID,GENERIC_NAME,CLASS,ENTITY_CODE FROM HC_DRUG_LIST_MASTER)aa where aa.DRUG_LIST_ID=? AND aa.ENTITY_CODE=(select PAYER_CODE from HC_SCHEDULE where HOSPITAL_CODE=? group by PAYER_CODE)";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("@DRUG_LIST_ID", druglistid);
            cmd.Parameters.AddWithValue("@HOSPCODE", entitycode);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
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
    public void InsertHcBillRequest(DataTable dtFunctionary, DataTable dtSpecialist, DataTable dtOtherStaff, DataTable dtLabEquipmentId, DataTable dtDrugListId, DataTable dtPromotionalId, DataTable dtGenAdministrativeId, DataTable dtHcBillDetails, DataTable dtUpoadDoc, HCBillDetailBO objHCBillDetailBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_HC_INSERT_BILL_REQUEST", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VREFNO", objHCBillDetailBO.REFNO);
            cmd.Parameters.AddWithValue("@VENTITYCODE", objHCBillDetailBO.HOSP_CODE);
            cmd.Parameters.AddWithValue("@VSUBMIT_STATUS", objHCBillDetailBO.SUMBIT_STATUS);
            cmd.Parameters.AddWithValue("@VSUBMIT_BY", objHCBillDetailBO.SUMBIT_BY);

            cmd.Parameters.AddWithValue("@VPROVIDER_REMARKS", objHCBillDetailBO.PROVIDER_REMARKS);
            cmd.Parameters.AddWithValue("@VTOTAL_BILL_AMOUNT", objHCBillDetailBO.TOTAL_BILL_AMOUNT);

            SqlParameter param = cmd.Parameters.AddWithValue("@FUNCTIONARY_DETAILS", SqlDbType.Structured);
            param.Value = dtFunctionary;

            SqlParameter param1 = cmd.Parameters.AddWithValue("@SPECIALISTS_DETAILS", SqlDbType.Structured);
            param1.Value = dtSpecialist;

            SqlParameter param2 = cmd.Parameters.AddWithValue("@OTHER_STAFF_DETAILS", SqlDbType.Structured);
            param2.Value = dtOtherStaff;

            SqlParameter param3 = cmd.Parameters.AddWithValue("@LAB_EQUIPMENT", SqlDbType.Structured);
            param3.Value = dtLabEquipmentId;

            SqlParameter param4 = cmd.Parameters.AddWithValue("@DRUG_LIST", SqlDbType.Structured);
            param4.Value = dtDrugListId;

            SqlParameter param5 = cmd.Parameters.AddWithValue("@PROMOTIONAL_MATERIALS", SqlDbType.Structured);
            param5.Value = dtPromotionalId;

            SqlParameter param6 = cmd.Parameters.AddWithValue("@GENERAL_AND_ADMIN_MATERIALS", SqlDbType.Structured);
            param6.Value = dtGenAdministrativeId;

            SqlParameter param7 = cmd.Parameters.AddWithValue("@HEALTH_CAMP_BILLING_DETAILS", SqlDbType.Structured);
            param7.Value = dtHcBillDetails;

            SqlParameter param8 = cmd.Parameters.AddWithValue("@REQUEST_UPLOAD_DOC", SqlDbType.Structured);
            param8.Value = dtUpoadDoc;

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    public void InsertHcBillIndentRequest(DataTable dtFunctionary, DataTable dtSpecialist, DataTable dtOtherStaff, DataTable dtLabEquipmentId, DataTable dtDrugListId, DataTable dtPromotionalId, DataTable dtGenAdministrativeId, DataTable dtHcBillDetails, DataTable dtUpoadDoc, HCBillDetailBO objHCBillDetailBO, string btntext)
    {
        SqlCommand cmd = null;
        try
        {
            if (btntext.Equals("Save"))
            {
                cmd = new SqlCommand("USP_HC_INSERT_BILL_INDENT_REQUEST", conn1);
            }
            else
            {
                cmd = new SqlCommand("Update_Indent", conn1);
            }
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@VREFNO", objHCBillDetailBO.REFNO);
            if (btntext.Equals("UpDate"))
            {
                cmd.Parameters.AddWithValue("@HID", objHCBillDetailBO.HID);
            }
            // cmd.Parameters.AddWithValue("@VENTITYCODE", objHCBillDetailBO.HOSP_CODE);
            // cmd.Parameters.AddWithValue("@VSUBMIT_STATUS", objHCBillDetailBO.SUMBIT_STATUS);
            cmd.Parameters.AddWithValue("@VSUBMIT_BY", objHCBillDetailBO.SUMBIT_BY);

            // cmd.Parameters.AddWithValue("@VPROVIDER_REMARKS", objHCBillDetailBO.PROVIDER_REMARKS);
            cmd.Parameters.AddWithValue("@VTOTAL_BILL_AMOUNT", objHCBillDetailBO.TOTAL_BILL_AMOUNT);
            cmd.Parameters.AddWithValue("@VTOTAL_BILL_AMOUNT_word", objHCBillDetailBO.APPROVED_AMOUNT_IN_WORDS);

            SqlParameter param = cmd.Parameters.AddWithValue("@FUNCTIONARY_DETAILS", SqlDbType.Structured);
            param.Value = dtFunctionary;

            SqlParameter param1 = cmd.Parameters.AddWithValue("@SPECIALISTS_DETAILS", SqlDbType.Structured);
            param1.Value = dtSpecialist;

            SqlParameter param2 = cmd.Parameters.AddWithValue("@OTHER_STAFF_DETAILS", SqlDbType.Structured);
            param2.Value = dtOtherStaff;

            SqlParameter param3 = cmd.Parameters.AddWithValue("@LAB_EQUIPMENT", SqlDbType.Structured);
            param3.Value = dtLabEquipmentId;

            SqlParameter param4 = cmd.Parameters.AddWithValue("@DRUG_LIST", SqlDbType.Structured);
            param4.Value = dtDrugListId;

            SqlParameter param5 = cmd.Parameters.AddWithValue("@PROMOTIONAL_MATERIALS", SqlDbType.Structured);
            param5.Value = dtPromotionalId;

            SqlParameter param6 = cmd.Parameters.AddWithValue("@GENERAL_AND_ADMIN_MATERIALS", SqlDbType.Structured);
            param6.Value = dtGenAdministrativeId;

            SqlParameter param7 = cmd.Parameters.AddWithValue("@HEALTH_CAMP_BILLING_DETAILS", SqlDbType.Structured);
            param7.Value = dtHcBillDetails;

            SqlParameter param8 = cmd.Parameters.AddWithValue("@REQUEST_UPLOAD_DOC", SqlDbType.Structured);
            param8.Value = dtUpoadDoc;

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }


    #endregion

    #region Indent
    public bool IsinIndenttable(string Hid, string Refno)
    {
        bool isindent = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string Sqlquery = "select hid from HC_INDENTINFO where REFNO=? AND HID=?";
            cmd = new OleDbCommand(Sqlquery, conn);
            cmd.Parameters.AddWithValue("@vRefno", Refno);
            cmd.Parameters.AddWithValue("@vHid", Hid);

            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
                isindent = true;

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
            odr.Close();
            odr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isindent;
    }

    public string GetmaxIndentId(string reffno)
    {
        string maxhid = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT MAX(HID) HID FROM HC_INDENTINFO WHERE REFNO =?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            if (dt.Rows[0]["HID"].ToString() != "")
            {
                maxhid = Convert.ToString(dt.Rows[0]["HID"]);
            }
            else
            {
                maxhid = "0";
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
        return maxhid;
    }

    public string Getststuswithreff(string reffno, string hid)
    {
        string maxhid = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT SCHU_STATUS FROM HC_INDENTINFO WHERE REFNO =? and HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", reffno);
            cmd.Parameters.AddWithValue("@HID", hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            if (dt.Rows.Count > 0)
                maxhid = Convert.ToString(dt.Rows[0]["SCHU_STATUS"]);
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
        return maxhid;
    }
    public DataTable FillIndentHistoryGV(string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT REFNO,HID,BILL_AMOUNT,UPDATEDBY,UPDATETIME,(convert(varchar,UPDATETIME,103) +' '+ RIGHT(convert(varchar,UPDATETIME,100),7))UPDATETIME1 FROM HC_INDENTINFO where REFNO=?";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vREFNO", refno);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getcampdetail(string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "SELECT HC.REFNO,HID,HC.HC_DISTRICT ,HC.HC_TALUK ,CONVERT(VARCHAR,HC.HC_DATE_FROM,103)HC_DATE_FROM ,CONVERT(VARCHAR,HC.HC_DATE_TO,103)HC_DATE_TO,HC.HC_TIME ,HC.HEALTH_CAMP_TYPE ,HC.CONTACT_NO ,HC.CAMP_DR_ID ,HC.HC_ADDRESS,DATEDIFF(DAY,HC_DATE_FROM,HC_DATE_TO+1)DURATION,MF.DOCNAME,MH.HOSPNAME,HC.PAYER_SCHEME_CODE,HC.HOSPITAL_ZONE,HC.HC_VILLAGE,HC.HC_ENDTIME,PHS.HEALTHSCHEME FROM HC_SCHEDULE HC INNER JOIN MASTER_FIELDDOCTOR MF ON HC.CAMP_DR_ID=MF.FIELDDOCID LEFT OUTER JOIN MASTERHOSPITAL MH ON HC.HOSPITAL_CODE=MH.HOSPCODE LEFT OUTER JOIN  PAYER_HEALTHSCHEME PHS on HC.PAYER_SCHEME_CODE=PHS.SCHEMEID where REFNO =? and hid=(select max(hid) from HC_SCHEDULE  where REFNO =?)";

            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("vREFNO", refno);
            cmd.Parameters.AddWithValue("vREFNO", refno);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string GetHospcode(string refno, string entitycode)
    {
        string hospcode = "";
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string strsql = "select HOSPITAL_CODE from HC_SCHEDULE where PAYER_CODE=? and REFNO=? group by HOSPITAL_CODE";
            cmd = new OleDbCommand(strsql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vREFNO", refno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                hospcode = Convert.ToString(dt.Rows[0]["HOSPITAL_CODE"]);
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return hospcode;
    }
    #endregion

    #endregion
}
