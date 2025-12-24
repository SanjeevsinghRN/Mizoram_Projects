using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
//using SpecialMISService;

public partial class CGHS_SpecialMIS : System.Web.UI.Page
{

    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    ZoneBAL objZoneBAL = null;
    HelperUI objHelperUI = null;

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {                
                Lblmsg.Text = "";
              
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (!IsPostBack)
                {
                    ViewState["MISType"] = "";
                    GVHospDetails.Visible = true;
                    GVZone.Visible = false;
                    GVPackage.Visible = false;
                    GVConsolidated.Visible = false;
                    
                    getAffHospitals();
                    FillZone();

                    objHelperBAL = new HelperBAL();
                    DdlCity.Items.AddRange(objHelperBAL.GetCity());
                    ddlMISType.Items.AddRange(objHelperBAL. GetSpecialMISType());                
                }
                else if (ddlMISType.SelectedItem.Text == "Hospital & Location MIS")
                {
                    ObjectDataSource1.SelectMethod = "Select";
                    ObjectDataSource1.TypeName = "SPMISHospWiseDt";
                    GVHospDetails.DataSourceID = "ObjectDataSource1";
                }
                else if (ddlMISType.SelectedItem.Text == "Zone MIS")
                {
                    ObjectDataSource2.SelectMethod = "Select";
                    ObjectDataSource2.TypeName = "SPZoneDt";
                    GVZone.DataSourceID = "ObjectDataSource2";
                }
                else if (ddlMISType.SelectedItem.Text == "Package MIS")
                {
                    ObjectDataSource3.SelectMethod = "Select";
                    ObjectDataSource3.TypeName = "SPPackageMISDt";
                    GVPackage.DataSourceID = "ObjectDataSource3";
                }
                
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
          
        }
    }
 
    protected void BtnGovtMIS_Click(object sender, EventArgs e)
    {
        try 
        {
            if (ddlMISType.SelectedItem.Text == "Hospital & Location MIS")
            {
                HospDeatilsMIS();
                GVZone.Visible = false;
                GVPackage.Visible = false;
                GVHospDetails.Visible = true;
                GVConsolidated.Visible = false;
            }
            else if (ddlMISType.SelectedItem.Text == "Zone MIS")
            {
                ZoneMIS();
                GVZone.Visible = true;
                GVHospDetails.Visible = false;
                GVPackage.Visible = false;
                GVConsolidated.Visible = false;
                
            }
            else if (ddlMISType.SelectedItem.Text == "Package MIS")
            {
                GetPackageMIS();
                GVPackage.Visible = true;
                GVHospDetails.Visible = false;
                GVZone.Visible = false;
                GVConsolidated.Visible = false;
                
            }
            else if (ddlMISType.SelectedItem.Text == "Consolidated MIS")
            {
                GVConsolidated.Visible = true;
                GVPackage.Visible = false;
                GVHospDetails.Visible = false;
                GVZone.Visible = false;
                string Cachekey = "SPConsolidatedMIS_" + Session.SessionID;
                if (Cache[Cachekey] == null)
                {
                    ConsolidatedMIS();
                }
                DataTable dt = (DataTable)Cache[Cachekey];
                GVConsolidated.DataSource = dt;
                GVConsolidated.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }  
    }

    protected void BtnInsMIS_Click(object sender, EventArgs e)
    {
       
        try
        {
            if (ddlMISType.SelectedItem.Text == "Hospital & Location MIS")
            {
                GVZone.Visible = false;
                GVPackage.Visible = false;
                GVHospDetails.Visible = true;
                GVConsolidated.Visible = false;
                HospDeatilsMIS();
            }
            else if (ddlMISType.SelectedItem.Text == "Zone MIS")
            {
                GVZone.Visible = true;
                GVHospDetails.Visible = false;
                GVPackage.Visible = false;
                GVConsolidated.Visible = false;
                ZoneMIS();
            }
            else if (ddlMISType.SelectedItem.Text == "Package MIS")
            {
                GVPackage.Visible = true;
                GVHospDetails.Visible = false;
                GVZone.Visible = false;
                GVConsolidated.Visible = false;
                GetPackageMIS();
            }
            else if (ddlMISType.SelectedItem.Text == "Consolidated MIS")
            {
                GVPackage.Visible = false; ;
                GVHospDetails.Visible = false;
                GVZone.Visible = false;
                GVConsolidated.Visible = true;
                string Cachekey = "SPConsolidatedMIS_" + Session.SessionID;
                if (Cache[Cachekey] == null)
                {
                    ConsolidatedMIS();
                }
                DataTable dt = (DataTable)Cache[Cachekey];
                GVConsolidated.DataSource = dt;
                GVConsolidated.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnDownload_Click(object sender, EventArgs e)
    {
        DataTable soDt =new DataTable();
        DataTable oDt = new DataTable();
        try
        {
            string SPMISType = Convert.ToString(ViewState["MISType"]);
            if (SPMISType == "Hospital & Location MIS")
            {
                string cachekey = "SPHospDetailMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    HospDeatilsMIS();
                }
                soDt = (DataTable)Cache[cachekey];
                oDt = soDt.Copy();
                oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
                oDt.Columns["LOC"].ColumnName = "Location";
                oDt.Columns["totalpreauth"].ColumnName = "Total No Of PreAuths";
                oDt.Columns["totalpreauthAPP"].ColumnName = "Total No Of PreAuths Approved";
                oDt.Columns["totalsubmmitclaim"].ColumnName = "Total No Of Claims";
                oDt.Columns["totalCLAIMAPP"].ColumnName = "Total No Of Claims Approved";

            }
            else if (SPMISType == "Zone MIS")
            {
                string cachekey = "SPZONEMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    ZoneMIS();
                }
                soDt = (DataTable)Cache[cachekey];
                oDt = soDt.Copy();
                oDt.Columns["TPAZONE1"].ColumnName = "Zone";             
                oDt.Columns["totalpreauth"].ColumnName = "Total No Of PreAuths";
                oDt.Columns["totalpreauthAPP"].ColumnName = "Total No Of PreAuths Approved";
                oDt.Columns["totalsubmmitclaim"].ColumnName = "Total No Of Claims";
                oDt.Columns["totalCLAIMAPP"].ColumnName = "Total No Of Claims Approved";
                oDt.Columns["totalCLAIMAPPAMT"].ColumnName = "Total No Of Claims Approved Amount";
            }

            else if (SPMISType == "Package MIS")
            {
                string cachekey = "SPPACKAGEMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    GetPackageMIS();
                }
                soDt = (DataTable)Cache[cachekey];
                oDt = soDt.Copy();
                oDt.Columns["Procedure_description"].ColumnName = "Package Name";
                oDt.Columns["totalpreauth"].ColumnName = "Total No Of PreAuths";
                oDt.Columns["totalpreauthAPP"].ColumnName = "Total No Of PreAuths Approved";
                oDt.Columns["totalsubmmitclaim"].ColumnName = "Total No Of Claims";
                oDt.Columns["totalCLAIMAPP"].ColumnName = "Total No Of Claims Approved";
            }
            else if (SPMISType == "Consolidated MIS")
            {
                string cachekey = "SPConsolidatedMIS_" + Session.SessionID;
                if (Cache[cachekey] == null)
                {
                    ConsolidatedMIS();
                }
                soDt = (DataTable)Cache[cachekey];
                if (soDt.Rows.Count > 0)
                {
                    oDt = soDt.Copy();
                    //oDt.Columns["DATE"].ColumnName = "DATE";
                    //oDt.Columns["totalpreauth"].ColumnName = "Total No Of PreAuths";
                    //oDt.Columns["totalpreauthAPP"].ColumnName = "Total No Of PreAuths Approved";
                    //oDt.Columns["TOTALPREAUTHAPPAMOUNT"].ColumnName = "Total No Of PreAuths Approved Amount";
                    //oDt.Columns["totalCLAIM"].ColumnName = "Total No Of Claims";
                    //oDt.Columns["totalCLAIMAPP"].ColumnName = "Total No Of Claims Approved";
                    //oDt.Columns["totalCLAIMAPPAMT"].ColumnName = "Total No Of Claims Approved Amount";
                    //oDt.Columns["totalpaymentstatus"].ColumnName = "Total No Of Paid Claims ";
                    //oDt.Columns["totalnetpaybleAmt"].ColumnName = "Total No Of Paid Amount";

                    oDt.Columns["DATE"].ColumnName = "DATE";
                    oDt.Columns["refno"].ColumnName = "Total No Of PreAuths";
                    oDt.Columns["approvereffno"].ColumnName = "Total No Of PreAuths Approved";
                    oDt.Columns["totalappamount"].ColumnName = "Total No Of PreAuths Approved Amount";
                    oDt.Columns["claimtotalclaim"].ColumnName = "Total No Of Claims";
                    oDt.Columns["claimapprovreffno"].ColumnName = "Total No Of Claims Approved";
                    oDt.Columns["TOTALclaimAPPAMOUNT"].ColumnName = "Total No Of Claims Approved Amount";
                    oDt.Columns["totalpaymentstatus"].ColumnName = "Total No Of Paid Claims ";
                    oDt.Columns["totalnetpaybleamt"].ColumnName = "Total No Of Paid Amount";

                }
                
            }
            //if (GVHospDetails.Visible == true)
            //{
            
            //}

            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=SpecialMISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            soDt.Dispose();
            oDt.Dispose();
        }
    }

    protected void ddlMISType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlMISType.SelectedItem.Text == "Hospital & Location MIS")
            {
                Ddlhosp.Enabled = true;
                DdlCity.Enabled = true;
                ddlZone.Enabled = false;
                txtFromDate.Disabled = false;
                txtToDate.Disabled = false;
                
            }
            else if (ddlMISType.SelectedItem.Text == "Zone MIS")
            {
                Ddlhosp.Enabled = false;
                DdlCity.Enabled = false;
                ddlZone.Enabled = true;
                txtFromDate.Disabled = false;
                txtToDate.Disabled = false;
                
            }
            else if (ddlMISType.SelectedItem.Text == "Package MIS")
            {
                Ddlhosp.Enabled = false;
                DdlCity.Enabled = false;
                ddlZone.Enabled = false;
                txtFromDate.Disabled = false;
                txtToDate.Disabled = false;
               
            }
            else if (ddlMISType.SelectedItem.Text == "Consolidated MIS")
            {
                Ddlhosp.Enabled = false;
                DdlCity.Enabled = false;
                ddlZone.Enabled = false;
                txtFromDate.Disabled = true;
                txtToDate.Disabled = true;
            }

        }

        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS

    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            Ddlhosp.DataSource = getAffHospDT;
            Ddlhosp.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            Ddlhosp.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            Ddlhosp.DataBind();
            Ddlhosp.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void FillZone()
    {
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            ddlZone.Items.Insert(i, "Select Zone");
            ddlZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlZone.Items.Insert(i + 1, Zonename[i]);
                        ddlZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                ddlZone.DataSource = zonedt;
                ddlZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                ddlZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                ddlZone.DataBind();
                ddlZone.Items.Insert(0, "Select Zone");
                ddlZone.Items[0].Value = "0";
            }
        }
        finally
        {
            objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }
   
    private void HospDeatilsMIS()
    {
        Service objService = new Service();
      //  SpecialMISService.Service obj = new Service();
        DataTable Gdt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        StringBuilder StrQuery = new StringBuilder();
        string MISType = ddlMISType.SelectedItem.Text.ToString();
        string filepath = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string qry5 = "";
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            qry1 = " AND cast(DATETIME1 as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            //qry1 = " AND cast(PD.datetime1 as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry2 = " AND cast(TD.AUTHORIZEDTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry3 = "AND  cast(ch.CLAIMSUBTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            //qry3 = "AND  cast(HD.CLAIMSUBTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry4 = "AND  cast(TD.CLAIMPROTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
        }
        else
        {
            qry1 = " AND convert(VARCHAR,cast(DATETIME1 as datetime),103)=convert(VARCHAR,getdate(),103) ";
            //qry1 = " AND convert(VARCHAR,cast(PD.datetime1 as datetime),103)=convert(VARCHAR,getdate(),103) ";
            qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
            qry3 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
            //qry3 = " AND convert(VARCHAR,cast(HD.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
            qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate(),103) ";
        }

        if (Ddlhosp.SelectedIndex > 0)
        {
            string hospcode = Ddlhosp.SelectedValue.ToString();
            StrQuery.Append("AND ABC.HOSPCODE='" + hospcode + "'");
        }
        if (DdlCity.SelectedIndex > 0)
        {
            string City = DdlCity.SelectedValue.ToString();
            StrQuery.Append("AND ABC.LOC= '" + City + "'");
        }
        string HospLoc = " WHERE ";
        if (StrQuery.Length > 3)
        {             
             HospLoc = StrQuery.ToString().Remove(0, 3);
             if (HospLoc.ToString().Trim().Equals("WHERE"))
             {
                 HospLoc = "";
             }
        }
        if (HospLoc.ToString().Trim().Equals("WHERE"))
        {
            HospLoc = "";
        }
        string strorder = "  order by UPPER(HOSPNAME) ASC  ";

       // string str = "SELECT * FROM ( SELECT a.*,b.USERNAME DMO FROM(SELECT HOSPCODE,HOSPNAME,LOC FROM MASTERHOSPITAL a,LOGINDETAILS b WHERE a.hospcode=b.entitycode  AND b.userrole='Admin' group by HOSPCODE,HOSPNAME,LOC) a LEFT OUTER JOIN (SELECT ENTITYCODE,(CASE WHEN MAX(USERNAME)=MIN(USERNAME) THEN MAX(USERNAME) ELSE MAX(USERNAME)+', '+MIN(USERNAME) END) USERNAME   FROM LOGINDETAILS WHERE USERROLE='PreAuthorizer' AND ACTIVE='Y' GROUP BY ENTITYCODE) b ON(a.HOSPCODE=b.entitycode)) ABC inner join (select HOSPCODE,COUNT(refno) PREAUTHCNT,SUM(APPROVED) APPROVERDPREAUTH,SUM(INFOSUBMITTED) INFOSUBMITTEDPREAUTH,SUM(ENHANCED) ENHANCEDPREAUTH,SUM(ENHANCE) ENHANCEPREAUTH,SUM(RECONSIDER) RECONSIDERPREAUTH,SUM(DENIED) DENIEDPREAUTH,SUM(NEEDMOREINFO) NEEDMOREINFOPREAUTH,SUM(CANCELLED) CANCELLEDPREAUTH,SUM(TOTALAPPAMOUNT) TOTALPREAUTHAPPAMOUNT,SUM(CLAIMCOUNT) CLAIMCOUNT,SUM(APPROVED)-SUM(CLAIMCOUNT) UNSUBMITTEDCLAIMS,SUM(APPROVEDCLAIM) APPROVERDCLAIM,SUM(DENIEDCLAIM) DENIEDCLAIM,SUM(NEEDMOREINFOCLAIM) NEEDMOREINFOCLAIM,SUM(CANCELLEDCLAIM) CANCELLEDCLAIM,SUM(RECONSIDERCLAIMS) RECONSIDERCLAIMS ,SUM(INFOSUBMITTEDCLAIMS) INFOSUBMITTEDCLAIMS,SUM(SURGEORYDONE) SURGEORYDONE,SUM(EXPIRED) EXPIRED,SUM(CLAIMAPPAMOUNT) TOTALCLAIMAPPAMOUNT,SUM(PAIDCLAIMS) PAIDCLAIMS,ROUND(SUM(NETPAYBLE),0) PAIDAMOUNT  from (SELECT a.*,(case when b.SURGEORYDATE IS null then 0 else 1 end)SURGEORYDONE,(case when b.EXPIRYDATE IS null then 0 else 1 end)EXPIRED FROM (SELECT a.refno,a.DATETIME1 ,HOSPCODE,(case when TOTALAPPAMOUNT=0 then 0 when TOTALAPPAMOUNT is null then 0 else 1 end)APPROVED,(case when PREAUTHSTATUS='ENHANCED' then 1 when PREAUTHSTATUS ='ENHANCED-CMO' then 1 else 0 end)ENHANCED,(case when PREAUTHSTATUS='RECONSIDER' then 1 else 0 end)RECONSIDER,(case when PREAUTHSTATUS='ENHANCE' then 1 else 0 end)ENHANCE,(case when PREAUTHSTATUS='INFO SUBMITTED' then 1 else 0 end)INFOSUBMITTED,(CASE WHEN (case when PREAUTHSTATUS='DENIED' then 1 when PREAUTHSTATUS='DENIED-CMO' then 1 else 0 end)=1 THEN CASE WHEN TOTALAPPAMOUNT=0 THEN 1 ELSE 0 END ELSE 0 END) DENIED,(case when PREAUTHSTATUS='NEED MORE INFO' then 1 when PREAUTHSTATUS='NEED MORE INFO-CMO' then 1 else 0 end)NEEDMOREINFO,(CASE WHEN PREAUTHSTATUS='CANCELLED' THEN 1 when PREAUTHSTATUS='CANCELLED-CMO' then 1 else 0 end) CANCELLED,TOTALAPPAMOUNT,(CASE WHEN CLAIMSTATUS='UNSUBMITTED' THEN 0 else 1 end) CLAIMCOUNT,(CASE WHEN CLAIMSTATUS='APPROVED' THEN 1 else 0 end) APPROVEDCLAIM,(case when CLAIMSTATUS='DENIED' then 1 when CLAIMSTATUS='DENIED-CMO' then 1 when CLAIMSTATUS='DENIED-CLAIMS HEAD' then 1 else 0 end)DENIEDCLAIM,(case when CLAIMSTATUS='NEED MORE INFO' then 1 when CLAIMSTATUS='NEED MORE INFO-CMO' then 1 when CLAIMSTATUS='NEED MORE INFO-CLAIMS HEAD' then 1 else 0 end)NEEDMOREINFOCLAIM,(CASE WHEN CLAIMSTATUS='RECONSIDER' THEN 1 else 0 end) RECONSIDERCLAIMS,(CASE WHEN CLAIMSTATUS='INFO SUBMITTED' THEN 1 else 0 end) INFOSUBMITTEDCLAIMS,(case when CLAIMSTATUS='CANCELLED' then 1 when CLAIMSTATUS='CANCELLED-CMO' then 1 when CLAIMSTATUS='CANCELLED-CLAIMS HEAD' then 1 else 0 end)CANCELLEDCLAIM,(CASE WHEN CLAIMSTATUS='APPROVED' THEN CLAIMAPPAMOUNT else 0 end) CLAIMAPPAMOUNT,(CASE WHEN PAYMENTSTATUS='PAID' THEN 1 else 0 end)PAIDCLAIMS,(CASE WHEN PAYMENTSTATUS='PAID' THEN NETPAYBLE else 0 end) NETPAYBLE FROM PATIENTINFODETAILS a,TPADETAILS b left outer JOIN PAYER_EFTDATA c ON (b.refno=c.refno AND PAYMENTSTATUS='PAID') WHERE a.refno=b.refno AND tpacode=? " + qry + " )a LEFT OUTER JOIN PPN_PREAUTH_ADDINFO b ON(a.refno=b.refno) )g GROUP BY HOSPCODE)xyz on (ABC.HOSPCODE=xyz.HOSPCODE) WHERE " + HospLoc + "";
       // string str="SELECT HOSPNAME,abc.HOSPCODE,TP.totalpreauth,TA.totalpreauthAPP,TC.totalCLAIM,TCA.totalCLAIMAPP,ABC.LOC FROM  ( select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?) ABC left outer join (SELECT COUNT(TD.REFNO) totalpreauth,TD.HOSPCODE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  WHERE PD.TPACODE=?                                                                           " + qry1 + "  GROUP BY TD.HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + " GROUP BY TD.HOSPCODE)TA ON ABC.HOSPCODE=TA.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.REFNO) totalCLAIM ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  LEFT OUTER JOIN HOSPDETAILS HD ON TD.REFNO=HD.REFNO WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " GROUP BY TD.HOSPCODE)TC ON ABC.HOSPCODE=TC.HOSPCODE LEFT OUTER JOIN (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?                                                       " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON ABC.HOSPCODE=TCA.HOSPCODE WHERE " + HospLoc ;
        string str = "SELECT HOSPNAME ,abc.HOSPCODE,isnull(TP.totalpreauth,0)totalpreauth,ABC.LOC,isnull(ta.totalpreauthAPP,0)totalpreauthAPP,isnull(tc.totalsubmmitclaim,0)totalsubmmitclaim,isnull(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM(select HOSPNAME,LOC,mh.HOSPCODE from MASTERHOSPITAL mh inner join AFFILIATION af  on mh.HOSPCODE=af.HOSPCODE where TPACODE=?)abc left outer join (SELECT COUNT(refno)totalpreauth,MAX(DATETIME1) fstsubtime,HOSPCODE FROM HISTORYTABLE WHERE historyid='1' and TPACODE =? " + qry1 + " GROUP BY HOSPCODE)TP ON ABC.HOSPCODE=TP.HOSPCODE left outer join  (SELECT COUNT(TD.PREAUTHSTATUS) totalpreauthAPP,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry2 + "  GROUP BY TD.HOSPCODE)TA on (ABC.HOSPCODE=TA.HOSPCODE) left outer join (select count(ch.refno)totalsubmmitclaim,td.HOSPCODE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join tpadetails td on (ch.REFNO=td.REFNO) left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? GROUP BY TD.HOSPCODE)TC on(abc.HOSPCODE=tc.HOSPCODE) left outer join (SELECT COUNT(TD.CLAIMSTATUS) totalCLAIMAPP ,TD.HOSPCODE FROM TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " GROUP BY TD.HOSPCODE)TCA ON (ABC.HOSPCODE=TCA.HOSPCODE) WHERE " + HospLoc;

        if (str.Trim().EndsWith("WHERE"))
        {
            str = str.Remove(str.Length - 6, 5);
        }
        str = str + strorder;
        DataSet ds = new DataSet();
        if (ddlMISType.SelectedItem.Text == "Hospital & Location MIS")
        {
            ds = objService.GetHospStatisticDetailsFillMIS(entitycode,"",filepath, str);
            string Cachekey = "SPHospDetailMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, ds.Tables[0], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (ds.Tables[0].Rows.Count <1)
            {
                Lblmsg.Text = "There is no item to show";
            }
            ViewState["MISType"]="Hospital & Location MIS";
            ViewState["HospExcelDt"] = ds.Tables[0];
        }
    }

    private void ZoneMIS()
    {
        Service objService = new Service();
        //SpecialMISService.Service obj = new Service();
        DataTable Gdt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        StringBuilder StrQuery = new StringBuilder();
        string MISType = ddlMISType.SelectedItem.Text.ToString();
        string filepath = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string qry5 = "";
       
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
           qry1=" AND cast(datetime1 as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
           qry2 = " AND cast(AUTHORIZEDTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
           qry3 = "AND  cast(ch.CLAIMSUBTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
           //qry3 = " AND  cast(CLAIMSUBTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
           qry4 = " AND  cast(CLAIMPROTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
        }
        else
        {
            qry1 = " AND  convert(VARCHAR,cast(datetime1 as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry2 = " AND  convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry3 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
           // qry3 = " AND convert(VARCHAR,cast(CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry4 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate(),103)";   
        }
       
        if (ddlZone.SelectedIndex > 0)
        {
            string Zone = ddlZone.SelectedValue.ToString();
           qry5= " AND TPAZONE= '" + Zone + "'";
        }
        //string str = "SELECT TP.TPAZONE,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP, ISNULL(TC.totalCLAIM,0)totalCLAIM, ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP, ISNULL(TCAM.totalCLAIMAPPAMT,0)totalCLAIMAPPAMT FROM (SELECT  COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry + qry3 + " group by TPAZONE )TP LEFT OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry + qry3 + " group by TPAZONE) TA ON TP.TPAZONE=TA.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO  where CLAIMSTATUS<>'UNSUBMITTED'  AND TPACODE=? " + qry1 + qry3 + " group by TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry1 + qry3 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE LEFT OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry1 + qry3 + "  group by TPAZONE)TCAM ON TP.TPAZONE=TCAM.TPAZONE ORDER BY TPAZONE";
        //string str = "SELECT TP.TPAZONE,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP, ISNULL(TC.totalCLAIM,0)totalCLAIM, ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP, ISNULL(TCAM.totalCLAIMAPPAMT,0)totalCLAIMAPPAMT FROM (SELECT  COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry1 + qry5 + " group by TPAZONE )TP LEFT OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + qry5 + " group by TPAZONE) TA ON TP.TPAZONE=TA.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where CLAIMSTATUS<>'UNSUBMITTED'  AND TPACODE=? " + qry3 + qry5 + " group by TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE LEFT OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE LEFT OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + "  group by TPAZONE)TCAM ON TP.TPAZONE=TCAM.TPAZONE ORDER BY TPAZONE";
     // string str = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,    ISNULL(sum(TC.totalCLAIM),0)totalCLAIM,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM(SELECT  COUNT(TD.REFNO) totalpreauth,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE TPACODE=? " + qry1 + qry5 + " group by TPAZONE )TP  full OUTER JOIN (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + qry5 + " group by TPAZONE ) TA  ON TP.TPAZONE=TA.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.REFNO) totalCLAIM,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO  where CLAIMSTATUS<>'UNSUBMITTED'  AND TPACODE=? " + qry3 + qry5 + "  group by TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + "   group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1";
        string str = "SELECT coalesce(TP.TPAZONE,TA.TPAZONE,TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE) as TPAZONE1 ,ISNULL(sum(TP.totalpreauth),0)totalpreauth,ISNULL(sum(TA.totalpreauthAPP),0)totalpreauthAPP,ISNULL(sum(TC.totalsubmmitclaim),0)totalsubmmitclaim,ISNULL(sum(TCA.totalCLAIMAPP),0)totalCLAIMAPP, ISNULL(sum(TCAM.totalCLAIMAPPAMT),0)totalCLAIMAPPAMT FROM(SELECT COUNT(refno)totalpreauth,hs.TPAZONE FROM HISTORYTABLE hs WHERE historyid='1' and TPACODE =? " + qry1 + qry5 + " group by TPAZONE )TP full outer join (SELECT  COUNT(td.PREAUTHSTATUS) totalpreauthAPP,TPAZONE  FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO where PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry2 + qry5 + " group by TPAZONE ) TA on(tp.TPAZONE=ta.TPAZONE) full outer join (select count(ch.refno)totalsubmmitclaim,a.TPAZONE from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) WHERE a.TPACODE=? " + qry5 + " GROUP BY a.TPAZONE)TC ON TP.TPAZONE=TC.TPAZONE full OUTER JOIN (SELECT  COUNT(TD.CLAIMSTATUS) totalCLAIMAPP,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + " group by TPAZONE)TCA ON TP.TPAZONE=TCA.TPAZONE full OUTER JOIN (SELECT  SUM(TD.CLAIMAPPAMOUNT) totalCLAIMAPPAMT,TPAZONE FROM  TPADETAILS TD LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO LEFT OUTER JOIN HOSPDETAILS HD on TD.REFNO=HD.REFNO where  claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND TPACODE=? " + qry4 + qry5 + "  group by TPAZONE) TCAM ON TP.TPAZONE=TCAM.TPAZONE Group by coalesce(TP.TPAZONE,TA.TPAZONE, TC.TPAZONE, TCA.TPAZONE,TCAM.TPAZONE)ORDER BY 1";
        DataSet ds = new DataSet();
        if (ddlMISType.SelectedItem.Text == "Zone MIS")
        {
            ds = objService.GetZoneMIS(entitycode, "", filepath, str);
            string Cachekey = "SPZONEMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, ds.Tables[0], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (ds.Tables[0].Rows.Count < 1)
            {
                Lblmsg.Text = "There is no item to show";
            }
            ViewState["MISType"] = "Zone MIS";
            ViewState["ZOneExcelDt"] = ds.Tables[0];
        }
      
    }

    private void GetPackageMIS()
    {
        Service objService = new Service();
       // SpecialMISService.Service obj = new Service();
        DataTable Gdt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        StringBuilder StrQuery = new StringBuilder();
        string MISType = ddlMISType.SelectedItem.Text.ToString();
        string filepath = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            qry1 = " AND cast(DATETIME1 as datetime) between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry2 = " AND  cast(TD.AUTHORIZEDTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry3 = " AND  cast(ch.CLAIMSUBTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
            qry4 = " AND  cast(TD.CLAIMPROTIME as datetime)  between convert(datetime,'" + calender1 + "',103) and convert(datetime,'" + calender2 + "',103)+1";
        }
        else
        {
            qry1 = " AND  convert(VARCHAR,cast(DATETIME1 as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry2 = " AND convert(VARCHAR,cast(TD.AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry3 = " AND  convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
            qry4 = " AND convert(VARCHAR,cast(TD.CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate(),103)";
        }

       // string str = "SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry + " group by PACKAGE_PRO)TP LEFT OUTER JOIN  (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? AND TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') " + qry + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO    WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry1 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry1 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO ORDER BY PACKAGE_PRO ";
       // String str = "SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN  (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? AND TD.PREAUTHSTATUS in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO    WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=? " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO ORDER BY PACKAGE_PRO ";
       //   String str = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalCLAIM,0)totalCLAIM,              ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalCLAIM,0)totalCLAIM,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP                FROM(SELECT  PACKAGE_PRO,COUNT(TD.REFNO) totalpreauth  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=?  " + qry1 + " group by PACKAGE_PRO)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.REFNO) totalCLAIM  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON HD.REFNO=TD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO    WHERE CLAIMSTATUS<>'UNSUBMITTED' AND PD.TPACODE=?  " + qry3 + " group by PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO                                                  LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM  HOSPDETAILS HD LEFT OUTER JOIN TPADETAILS TD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
       // string str = "SELECT mt.PROCEDURE_DESCRIPTION,ISNULL(st.totalpreauth,0)totalpreauth,ISNULL(st.totalpreauthAPP,0)totalpreauthAPP,ISNULL(st.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(st.totalCLAIMAPP,0)totalCLAIMAPP  FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join(SELECT TP.PACKAGE_PRO,ISNULL(TP.totalpreauth,0)totalpreauth,ISNULL(TA.totalpreauthAPP,0)totalpreauthAPP,ISNULL(TC.totalsubmmitclaim,0)totalsubmmitclaim,ISNULL(TCA.totalCLAIMAPP,0)totalCLAIMAPP FROM (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP LEFT OUTER JOIN (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA ON TP.PACKAGE_PRO=TA.PACKAGE_PRO LEFT OUTER JOIN (select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC ON TP.PACKAGE_PRO=TC.PACKAGE_PRO LEFT OUTER JOIN(SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=?  " + qry4 + " group by PACKAGE_PRO)TCA ON TP.PACKAGE_PRO=TCA.PACKAGE_PRO )st on mt.PROCEDURE_DESCRIPTION=st.PACKAGE_PRO ORDER BY MT.PROCEDURECODE ASC";
          string str=  "SELECT mt.*,isnull(tp.totalpreauth,0)totalpreauth,ISNULL(ta.totalpreauthAPP,0)totalpreauthAPP,ISNULL(tc.totalsubmmitclaim,0)totalsubmmitclaim ,ISNULL(tca.totalCLAIMAPP,0)totalCLAIMAPP FROM (SELECT PACKAGEDESCRIPTION.PROCEDURECODE, PACKAGEDESCRIPTION.PROCEDURE_DESCRIPTION FROM dbo.PACKAGEDESCRIPTION WHERE PACKAGEDESCRIPTION.PAYERCODE = ?)MT left outer join (select COUNT(refno)totalpreauth,package_pro from HISTORYTABLE where historyid='1' and TPACODE =? " + qry1 + " group by package_pro)TP on (mt.PROCEDURE_DESCRIPTION=tp.PACKAGE_PRO) left outer join (SELECT  PACKAGE_PRO, COUNT(td.PREAUTHSTATUS) totalpreauthAPP  FROM  TPADETAILS TD  LEFT OUTER JOIN HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE PD.TPACODE=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') group by PACKAGE_PRO)TA on (mt.PROCEDURE_DESCRIPTION=ta.PACKAGE_PRO )left outer join(select count(ch.refno)totalsubmmitclaim,h.PACKAGE_PRO from(select refno from CLAIMSHISTORYTABLE ch where ch.HOSPCLAIMREQ='SUBMITTED' and HISTORYID='1' " + qry3 + ")ch left outer join patientinfodetails a on(ch.REFNO=a.REFNO) left outer join HOSPDETAILS h on(ch.refno=h.refno)  WHERE a.TPACODE=? GROUP BY h.PACKAGE_PRO)TC on mt.PROCEDURE_DESCRIPTION=tc.PACKAGE_PRO left outer join (SELECT  PACKAGE_PRO, COUNT(TD.CLAIMSTATUS) totalCLAIMAPP  FROM TPADETAILS TD LEFT OUTER JOIN   HOSPDETAILS HD  ON TD.REFNO=HD.REFNO LEFT OUTER JOIN PATIENTINFODETAILS PD ON TD.REFNO=PD.REFNO WHERE claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') AND PD.TPACODE=? " + qry4 + " group by PACKAGE_PRO)TCA on (mt.PROCEDURE_DESCRIPTION=tca.PACKAGE_PRO) ORDER BY MT.PROCEDURECODE ASC";
        DataSet ds = new DataSet();
        if (ddlMISType.SelectedItem.Text == "Package MIS")
        {
            ds = objService.GetPackageMIS(entitycode, "", filepath, str);
            string Cachekey = "SPPACKAGEMIS_" + Session.SessionID;
            Cache.Insert(Cachekey, ds.Tables[0], null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (ds.Tables[0].Rows.Count < 1)
            {
                Lblmsg.Text = "There is no item to show";
            }
            ViewState["MISType"] = "Package MIS";
            ViewState["PkgExcelDt"] = ds.Tables[0];
        }
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr style='font-weight:bold'>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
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
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    private void ConsolidatedMIS()
    {
        Service objService = new Service();
        //SpecialMISService.Service obj = new Service();
        DataTable Gdt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        StringBuilder StrQuery = new StringBuilder();
        string MISType = ddlMISType.SelectedItem.Text.ToString();
        string filepath = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        string qry1 = "";
        string qry2 = "";
        string qry3 = "";
        string qry4 = "";
        string qry5 = "";
        string qry6 = "";
        string qry7 = "";
        string qry8 = "";
        string qry9 = "";
        string qry10 = "";
        string qry11= "";
        string qry12 = "";
        string qry13 = "";
        string qry14 = "";
        string qry15 = "";
        DataTable dt =null;
        try
        {

            qry1 = " AND cast(fstsubtime as datetime)<CONVERT(DATE,GETDATE()-1,103)";
            qry2 = " AND cast(AUTHORIZEDTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)";
            qry3 = " AND  cast(ch.CLAIMSUBTIME as datetime)<CONVERT(DATE,GETDATE()-1,103)";
            qry4 = " AND  cast(CLAIMPROTIME as datetime) < CONVERT(DATE,GETDATE()-1,103)";
            qry5 = " AND  cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime) <  CONVERT(DATE,GETDATE()-1,103) ";

            qry6 = " AND convert(VARCHAR,cast(fstsubtime as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            qry7 = " AND convert(VARCHAR,cast(AUTHORIZEDTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            qry8 = " AND convert(VARCHAR,cast(ch.CLAIMSUBTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            qry9 = " AND convert(VARCHAR,cast(CLAIMPROTIME as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            qry10 = " AND convert(VARCHAR,cast((case when CONFIRMTIME IS NULL  then GETDATE()-2 else CONFIRMTIME end) as datetime),103)=convert(VARCHAR,getdate()-1,103) ";
            //string str = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry1 + " union (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry2 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED')union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(a.refno) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + qry3 + " union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + " union select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a ";
            string str = "select 'Total Previous Till'+' '+Convert(varchar,GETDATE()-2,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry1 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry2 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry3 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry4 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry5 + "))a";
            string str1 = "select Convert(varchar,GETDATE()-1,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from  patientinfodetails a left outer join tpadetails b on (a.REFNO=b.REFNO) left outer join hospdetails c on(a.REFNO=c.REFNO) left outer join (SELECT refno, DATETIME1 fstsubtime FROM HISTORYTABLE WHERE historyid='1' and TPACODE =?)d on(a.REFNO=d.REFNO)  where  tpacode=? " + qry6 + "  union  (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a left outer join tpadetails b on(a.REFNO=b.REFNO)left outer join  hospdetails c on(a.refno=c.REFNO) left outer join PPN_PATADDINFO x on(c.refno=x.refno) where  tpacode=? and PREAUTHSTATUS in('APPROVED','ENHANCED') " + qry7 + ")union ( SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(ch.REFNO) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM CLAIMSHISTORYTABLE ch left outer join patientinfodetails a on(a.REFNO=ch.REFNO and HISTORYID='1') left outer join tpadetails e on (ch.REFNO=e.REFNO) left outer join hospdetails c on(ch.REFNO=c.REFNO) left outer join TPACLAIMSINFO b on(ch.REFNO=b.REFNO) WHERE tpacode=? and ch.HOSPCLAIMREQ='SUBMITTED' " + qry8 + ")  union (SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + ")  union (select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a";
           // string str1 = "select Convert(varchar,GETDATE()-1,103)DATE,SUM(a.refno)refno,SUM(a.approvereffno)approvereffno,SUM(a.TOTALAPPAMOUNT)TOTALAPPAMOUNT,SUM(a.claimtotalclaim)claimtotalclaim,SUM(claimapprovreffno)claimapprovreffno,SUM(a.TOTALclaimAPPAMOUNT)TOTALclaimAPPAMOUNT,SUM(a.totalpaymentstatus)totalpaymentstatus,SUM(a.totalnetpaybleAmt)totalnetpaybleAmt from (SELECT count(a.refno) refno, null approvereffno,null TOTALAPPAMOUNT ,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry6 + " union (SELECT null refno, count(a.refno) approvereffno,sum(TOTALAPPAMOUNT) TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt from patientinfodetails a,tpadetails b,hospdetails c left outer join PPN_PATADDINFO x on(c.refno=x.refno) where a.refno=b.refno and a.refno=c.refno and tpacode=? " + qry7 + " and PREAUTHSTATUS in ('APPROVED','ENHANCED')union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,count(a.refno) claimtotalclaim,null claimapprovreffno,null TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and CLAIMSTATUS<>'UNSUBMITTED' and tpacode=? " + qry8 + " union SELECT null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim,count(a.refno)claimapprovreffno,sum(CLAIMAPPAMOUNT) TOTALclaimAPPAMOUNT,null totalpaymentstatus,null totalnetpaybleAmt FROM patientinfodetails a,tpadetails e,hospdetails c, TPACLAIMSINFO b left outer join PPN_PATADDINFO x on(b.refno=x.refno) WHERE a.refno=b.refno and a.refno=c.refno  and a.refno=e.refno and claimstatus in('APPROVED','ENHANCED','APPROVED-CLAIMS HEAD','APPROVED-CMO') and tpacode=? " + qry9 + " union select null refno,null approvereffno,null TOTALAPPAMOUNT,null claimtotalclaim ,null claimapprovreffno,null TOTALclaimAPPAMOUNT,COUNT(paymentstatus)totalpaymentstatus,SUM(netpayble)totalnetpaybleAmt from PAYER_EFTDATA PE LEFT OUTER JOIN PATIENTINFODETAILS PD ON PE.REFNO=PD.REFNO   LEFT OUTER JOIN HOSPDETAILS HD ON PE.REFNO=HD.REFNO WHERE  PAYMENTSTATUS='paid' AND PD.TPACODE=? " + qry10 + "))a ";
            //if (ddlMISType.SelectedItem.Text == "Consolidated MIS")
            //{
            //    dt = objService.GetConsolidatedMIS(entitycode, "", filepath, str, str1);
            //    string Cachekey = "SPConsolidatedMIS_" + Session.SessionID;
            //    Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            //    if (dt.Rows.Count < 1)
            //    {
            //        Lblmsg.Text = "There is no item to show";
            //    }
            //    ViewState["MISType"] = "Consolidated MIS";
            //    ViewState["ConsolidatedExcelDt"] = dt;
            //}
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }
    #endregion
}
