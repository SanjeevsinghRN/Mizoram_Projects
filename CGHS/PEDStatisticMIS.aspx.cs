using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
public partial class CGHS_PEDStatisticMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS   
    int totalsize = 30;//default last 30 Days
    int CacheExp = 10;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = null;
    PEDMasterBAL objPEDMasterBAL = null;
    MemberBAL objMemberBAL = null;
    MISBAL objMISBAL = null;
    MISDownloadTrailBO objMISDownloadTrailBO = null;
    HelperBAL objHelperBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL=new HelperBAL();
        objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
        try
        {
        
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PEDStatMIS";
                GVPEDPatientMIS.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    switch (entitytype)
                    {
                        case "T":
                            string cachekey1 = "PISEnable_" + entitycode;
                            if (Cache[cachekey1] == null)
                            {
                                objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                            }
                            bool isPISEnable = (bool)Cache[cachekey1];
                            if (isPISEnable)
                            {
                                BtnPEDMemberMIS.Visible = true;
                            }

                            break;
                    }
                    
                    DDLAgeGroup.Items.AddRange(objHelperBAL. GetAgeGroup());
                    string cachkey = "PEDStat_MIS" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            objEnablePayerValidatorRoleBAL=null;
            objHelperBAL=null;
        }
    }
   
    protected void BtnPEDPatientMIS_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Patient";
            GeneratePEDMIS();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPEDPatientMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPEDPatientMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnPEDMemberMIS_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Member";
            GeneratePEDMemberMIS();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPEDMemberMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnPEDMemberMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }    
    
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        try
        {
            InsertMIS_DownoloadTrail();
            string btntype = Convert.ToString(ViewState["btntype"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string cachkey = "PEDStat_MIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GeneratePEDMIS();
            }
            if (Cache[cachkey] != null)
            {
                DataTable soDt = (DataTable)Cache[cachkey];

                DataTable oDt = soDt.Copy();
                oDt.Columns["diseasetype"].ColumnName = "PED";
                oDt.Columns["TOTAL"].ColumnName = "#Total";
                if (DDLGender.SelectedIndex > 0)
                {
                    if (DDLGender.SelectedItem.Text.Equals("Male"))
                    {
                        oDt.Columns["Male"].ColumnName = "#Male";
                        oDt.Columns.Remove("Female");
                    }
                    else if (DDLGender.SelectedItem.Text.Equals("Female"))
                    {
                        oDt.Columns["Female"].ColumnName = "#Female";
                        oDt.Columns.Remove("Male");
                    }
                }
                else
                {
                    oDt.Columns["Male"].ColumnName = "#Male";
                    oDt.Columns["Female"].ColumnName = "#Female";
                }


                if (btntype.Equals("Patient"))
                {
                    oDt.Columns["Billamt"].ColumnName = "Bill Amt.";
                    oDt.Columns["Appamt"].ColumnName = "App. Amt.";
                }
                if (btntype.Equals("Member"))
                {
                    oDt.Columns["Billamt"].ColumnName = "Premium Amt.";
                    oDt.Columns["Appamt"].ColumnName = "Claim Amt.";
                }
                oDt.Columns.Remove("AGE1");
                oDt.Columns.Remove("AGE2");
                oDt.Columns.Remove("fromdate");
                oDt.Columns.Remove("todate");
                oDt.Columns.Remove("pedname");
                oDt.Columns.Remove("BTNTYPE");
                oDt.Columns.Remove("GENDER");

                string strBody = DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=PEDMISReport.xls");
                Response.Write(strBody);
                oDt.Dispose();
                soDt.Dispose();
                Response.End();
            }
            else
            {
                Lblmsg.Text = "There Is no Data to Download";
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        string SSxml = "";
        try
        {
            StringBuilder sbTop = new StringBuilder();
            sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
            sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
            sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
            sbTop.Append("<![endif]--></head><body><table>");
            string bottom = "</table></body></html>";
            StringBuilder sb = new StringBuilder();
            //Header
            sb.Append("<tr>");
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                sb.Append("<td><b>" + oDt.Columns[i].ColumnName + "</b></td>");
            }
            sb.Append("</tr>");
            //Items
            for (int x = 0; x < oDt.Rows.Count; x++)
            {
                if (x % 2 == 0)
                {
                    sb.Append("<tr style='background-color:#e0e4ee'>");
                }
                else
                {
                    sb.Append("<tr>");
                }
                for (int i = 0; i < oDt.Columns.Count; i++)
                {
                    sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                }
                sb.Append("</tr>");
            }

             SSxml = sbTop.ToString() + sb.ToString() + bottom;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("DataTable2ExcelString ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("DataTable2ExcelString ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

        return SSxml;
    }
    #endregion

    #region PRIVATE METHODS
    private void InsertMIS_DownoloadTrail()
    {
        objMISBAL = new MISBAL();
        objMISDownloadTrailBO=new MISDownloadTrailBO();
        string fromdate = "";
        string todate = "";
        try
        {
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                fromdate = txtFromDate.Value.Trim();
                todate = txtToDate.Value.Trim();
            }
            else
            {
                todate = DateTime.Now.ToString("dd/MM/yyyy");
                fromdate = DateTime.Now.AddDays(-30).ToString("dd/MM/yyyy");
            }

             objMISDownloadTrailBO.ENTITYCODE=Convert.ToString(Session["entitytype"]);
             objMISDownloadTrailBO.ENTITYNAME= Convert.ToString(Session["entityname"]);
             objMISDownloadTrailBO.USERID=Convert.ToString(Session["userid"]);
             objMISDownloadTrailBO.USERNAME=Convert.ToString(Session["username"]);
             objMISDownloadTrailBO.USERROLE=Convert.ToString(Session["userrole"]);
             objMISDownloadTrailBO.TIMEFROM = fromdate;
             objMISDownloadTrailBO.TIMETO = todate;
             objMISDownloadTrailBO.PAYER="";
             objMISDownloadTrailBO.PROVIDER="";
             objMISDownloadTrailBO.ReqType="";
             objMISDownloadTrailBO.STATUS="";
             objMISBAL.InsertMISDownloadTrail(objMISDownloadTrailBO);
        }
        finally
        {
            objMISDownloadTrailBO = null;
             objMISBAL = null;
        }
    }

    private string ValidateDates()
    {
        string dateQuery = "";
        string btnmsg = "";
        btnmsg = Convert.ToString(ViewState["abc"]);
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            dateQuery = @" and CAST(datetime1 as DATETIME) between CONVERT(datetime,?,103) and CONVERT(datetime,?,103)+1 ";
            Lblmsg.Text = "PED wise number of cases  between " + calender1 + " and " + calender2 + "";
            return dateQuery;
        }
        else
        {
            dateQuery = "  and CAST(datetime1 as DATETIME) >GETDATE()- " + totalsize + " ";
            Lblmsg.Text = "PED wise number of cases for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }

    private void GeneratePEDMemberMIS()
    {
        objPEDMasterBAL = new PEDMasterBAL();  
        try
        {
            GVPEDPatientMIS.Columns[4].HeaderText = "Premium Amt.";
            GVPEDPatientMIS.Columns[5].HeaderText = "Claim Amt.";
            string entitytype = Convert.ToString(Session["entitytype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string dateQuery = MemberValidateDates();
            string condition = "";
            string condition1 = "";
            string masterpedsql = "";
            string pedname = "";
            string pedclaimfield = "";
            string sql = "";
            string sqlmain = "";
            DataTable dt = new DataTable();
            string age1 = "";
            string age2 = "";

            if (DDLAgeGroup.SelectedIndex > 0 && !DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }
            else if (DDLAgeGroup.SelectedIndex > 0 && DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString().Substring(0, 2);
                    age2 = arInfo[0].ToString().Substring(0, 2);
                    int age11 = int.Parse(age1);
                    int age12 = int.Parse(age2) + 100;
                    age1 = age11.ToString();
                    age2 = age12.ToString();
                }
            }
            if (DDLGender.SelectedIndex > 0)
            {
                condition += " AND GENDER =? ";
                if (DDLGender.SelectedItem.Text.Equals("Male"))
                {
                    GVPEDPatientMIS.Columns[2].Visible = true;
                    GVPEDPatientMIS.Columns[3].Visible = false;
                }
                else if (DDLGender.SelectedItem.Text.Equals("Female"))
                {
                    GVPEDPatientMIS.Columns[2].Visible = false;
                    GVPEDPatientMIS.Columns[3].Visible = true;
                }
            }
            else
            {
                GVPEDPatientMIS.Columns[2].Visible = true;
                GVPEDPatientMIS.Columns[3].Visible = true;
            }
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                condition1 += " AND agegroup between ''+?+'' and ''+?+'' ";
            }


            string cachkey1 = "ENABLEPEDMASTER_";
            if (Cache[cachkey1] == null)
            {
                objPEDMasterBAL.GetPEDMASTER();
            }
            if (Convert.ToString(Cache[cachkey1]) == "Y")
            {
                cachkey1 = "PEDMASTER_";
                dt = (DataTable)Cache[cachkey1];


               // OleDbCommand cmd1 = null;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (Convert.ToString(dr["MEMBERSHIPPED"]).Length > 1)
                        {
                            pedname = Convert.ToString(dr["PED"]);
                            pedclaimfield = Convert.ToString(dr["MEMBERSHIPPED"]);
                            sql += "SELECT '" + pedname + "' diseasetype,'" + pedclaimfield + "' as pedname,a.* FROM(SELECT ab.MEMBERID,ab.entitycode,ab.GENDER,ab.Male,ab.Female,ab.POLICYPREMIUM,ab.agegroup,bc.claimamount FROM(SELECT a.MEMBERID,a.entitycode,GENDER,(CASE GENDER WHEN 'Male'THEN 1 ELSE 0 END)Male,(CASE GENDER WHEN 'Female' THEN 1 ELSE 0 END)Female,POLICYPREMIUM,(CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END)agegroup FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b,PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + " " + dateQuery + " )ab LEFT OUTER JOIN(SELECT PR_TPAID,ISNULL(SUM(claimamount),0)claimamount,MAX(tpacode) tpacode FROM(SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=?  GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)ec GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)) a LEFT OUTER JOIN PAYER_MEMBMEDICAL b ON(a.MEMBERID=b.MEMBERID) WHERE  '" + pedclaimfield + "' IS NOT NULL AND SUBSTRING(" + pedclaimfield + ",1,3) IN ('yes','Yes') " + condition1 + " ";
                            sql += " UNION ALL ";
                        }
                    }
                    sql = sql.Remove(sql.Length - 10);
                    string Gender = DDLGender.SelectedItem.Text.Trim();
                    int ddlGenderIndex = DDLGender.SelectedIndex;
                    int ddlAgeIndex = DDLAgeGroup.SelectedIndex;
                    string FromDate = txtFromDate.Value;
                    string ToDate = txtToDate.Value;
                    sqlmain = "SELECT diseasetype,(Male + Female) TOTAL,Male,Female,Billamt,Appamt,'" + FromDate + "' as fromdate,'" + ToDate + "' as todate,'" + age1 + "' as age1,'" + age2 + "' as age2,'M' as btntype,pedname,'" + Gender + "' as gender FROM(SELECT diseasetype,SUM(Male) Male,SUM(Female) Female,SUM(ISNULL(POLICYPREMIUM,0)) Billamt,SUM(ISNULL(claimamount,0)) Appamt,max(pedname) as pedname FROM ( " + sql + " ) ad GROUP BY diseasetype) bc order by bc.diseasetype";                 
                    objMemberBAL = new MemberBAL();
                    DataTable dt1 = new DataTable();
                    dt1 = objMemberBAL.GeneratePEDMemberMIS(sqlmain, entitycode, Gender, FromDate, ToDate, age1, age2, ddlGenderIndex, ddlAgeIndex);           
                    string cachkey = "PEDStat_MIS" + Session.SessionID;
                    Cache.Insert(cachkey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                  
                    if (dt1.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Data to Show !!";
                    }
                }
                else
                {
                    Lblmsg.Text = "There is no Data to Show !!";
                }
            }
            else
            {
                Lblmsg.Text = "PED Master is Not Available...Please Create the PED Master First !!";
            }
            
            dt.Dispose();
        }
        catch (System.Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GeneratePEDMemberMIS ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }

    private void GeneratePEDMIS()
    {
        objPEDMasterBAL = new PEDMasterBAL();
        try
        {
            GVPEDPatientMIS.Columns[4].HeaderText = "Bill Amt.";
            GVPEDPatientMIS.Columns[5].HeaderText = "App. Amt.";

            string entitytype = Convert.ToString(Session["entitytype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string dateQuery = ValidateDates();
            string condition = "";
            string condition1 = "";

            string age1 = "";
            string age2 = "";
            switch (entitytype)
            {
                case "H":
                    condition += " AND hospcode=? ";
                    break;
                case "T":
                    condition += " AND a.tpacode=? ";
                    break;
            }
            if (DDLGender.SelectedIndex > 0)
            {
                condition += " AND pr_sex =? ";
                if (DDLGender.SelectedItem.Text.Equals("Male"))
                {
                    GVPEDPatientMIS.Columns[2].Visible = true;
                    GVPEDPatientMIS.Columns[3].Visible = false;
                }
                else if (DDLGender.SelectedItem.Text.Equals("Female"))
                {
                    GVPEDPatientMIS.Columns[2].Visible = false;
                    GVPEDPatientMIS.Columns[3].Visible = true;
                }
            }
            else
            {
                GVPEDPatientMIS.Columns[2].Visible = true;
                GVPEDPatientMIS.Columns[3].Visible = true;
            }
            if (DDLAgeGroup.SelectedIndex > 0 && !DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString();
                    age2 = arInfo[1].ToString();
                }
            }
            else if (DDLAgeGroup.SelectedIndex > 0 && DDLAgeGroup.SelectedItem.Text.Contains("+"))
            {
                string agebetween = DDLAgeGroup.SelectedValue.Trim();
                char[] splitter = { '-' };
                string[] arInfo = agebetween.Split(splitter);
                for (int x = 0; x < arInfo.Length; x++)
                {
                    age1 = arInfo[0].ToString().Substring(0,2);
                    age2 = arInfo[0].ToString().Substring(0,2);
                    int age11 = int.Parse(age1);
                    int age12 = int.Parse(age2)+100;
                    age1 = age11.ToString();
                    age2 = age12.ToString();
                  
                }
            }
            if (DDLAgeGroup.SelectedIndex > 0)
            {
                condition1 += " AND agegroup between ''+?+'' and ''+?+'' ";
            }
            
            string masterpedsql = "";
            string pedname = "";
            string pedclaimfield = "";
            string sql = "";
            string sqlmain = "";
            DataTable dt = new DataTable();

            string cachkey1 = "ENABLEPEDMASTER_";
            if (Cache[cachkey1] == null)
            {
                objPEDMasterBAL.GetPEDMASTER();
            }
            if (Convert.ToString(Cache[cachkey1]) == "Y")
            {
                cachkey1 = "PEDMASTER_";
                dt = (DataTable)Cache[cachkey1];

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (Convert.ToString(dr["CLAIMSPED"]).Length > 1)
                        {
                            pedname = Convert.ToString(dr["PED"]);
                            pedclaimfield = Convert.ToString(dr["CLAIMSPED"]);
                            sql += "SELECT '" + pedname + "' diseasetype,'" + pedclaimfield + "' as pedname,pr_sex,treatmentcost reqamt,TOTALAPPAMOUNT appamt,(CASE WHEN CHARINDEX('Years',pr_age)='4' THEN REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(PR_AGE,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',pr_age)='0' THEN '0' END END END) agegroup FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c,PATIENTMEDIDETAIL d WHERE a.refno=b.refno AND a.refno=c.refno AND a.refno=d.refno " + condition + " " + dateQuery + " AND '" + pedclaimfield + "' IS NOT NULL AND SUBSTRING(" + pedclaimfield + ",1,3) IN ('yes','Yes') ";
                            sql += " UNION ALL ";
                        }
                    }
                    sql = sql.Remove(sql.Length - 10);
                    string Gender1 = DDLGender.SelectedItem.Text.Trim();
                    int ddlGenderIndex1 = DDLGender.SelectedIndex;
                    int ddlAgeIndex1 = DDLAgeGroup.SelectedIndex;
                    string FromDate1 = txtFromDate.Value;
                    string ToDate1 = txtToDate.Value;
                    sqlmain = "SELECT diseasetype,(Male+Female) TOTAL,Male,Female,Billamt,Appamt,'" + FromDate1 + "' as fromdate,'" + ToDate1 + "' as todate,'" + age1 + "' as age1,'" + age2 + "' as age2,'P' as btntype,pedname,'" + Gender1 + "' as gender FROM(SELECT diseasetype,SUM(Male) Male,SUM(Female) Female,SUM(CAST(Billamt as int)) Billamt,SUM(CAST(Appamt as int)) Appamt,max(pedname) pedname FROM(SELECT diseasetype,(CASE pr_sex WHEN 'Male' THEN 1 ELSE 0 END) Male,(CASE pr_sex WHEN 'Female' THEN 1 ELSE 0 END) Female,ISNULL(reqamt,0) Billamt,ISNULL(appamt,0) Appamt,agegroup,pedname FROM ( " + " " + sql + " " + " )df where diseasetype is not null " + condition1 + " )cx GROUP BY diseasetype)ds ORDER BY ds.diseasetype ";
                    DataTable dt1 = new DataTable();
                    objMemberBAL = new MemberBAL();
                    dt1 = objMemberBAL.GeneratePEDPatientMIS(sqlmain, entitytype, entitycode, Gender1, FromDate1, ToDate1, age1, age2, ddlGenderIndex1, ddlAgeIndex1);

                    string cachkey = "PEDStat_MIS" + Session.SessionID;
                    Cache.Insert(cachkey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));

                    if (dt1.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Data to Show !!";
                    }
                }
                else
                {
                    Lblmsg.Text = "There is no Data to Show !!";
                }
            }
            else
            {
                Lblmsg.Text = "PED Master is Not Available...Please Create the PED Master First !!";
            }
        }
        catch (System.Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GeneratePEDMIS ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    private string MemberValidateDates()
    {
        string dateQuery = "";
        string btnmsg = "";
        btnmsg = Convert.ToString(ViewState["abc"]);
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            dateQuery = @" and CAST(b.POLICY_SDATE AS DATETIME) between CONVERT(DATETIME,?,103) and  CONVERT(DATETIME,?,103)+ 1  ";
            Lblmsg.Text = "PED wise number of cases  between " + calender1 + " and " + calender2 + "";

            return dateQuery;
        }
        else
        {
            dateQuery = @" and CAST(b.POLICY_SDATE AS DATETIME) >=GETDATE()-" + totalsize + "";

            Lblmsg.Text = "PED wise number of cases for last " + totalsize + "  days!!";
            return dateQuery;
        }
    }
    #endregion
}
