/*'**************************************************************************************************
'   File Name			: PPNMISDataEmergency.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PPN Data MIS View
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 19/01/2018           Nithya                  Create Report
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Configuration;
public partial class OP_CGHS_OP_PPNMISDataEmergency : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int totalsize = 15;//default last 15 Days
    int CacheExp = 10;
    string policyid = "0";
    NewEntityBAL objNewEntity = new NewEntityBAL();
    HelperBAL objHelper = new HelperBAL();
    MasterVillageBAL objMasterVillage = new MasterVillageBAL();
    EntityMemberDistrictBAL objMemberDistrict = new EntityMemberDistrictBAL();
    MasterCardBAL objMasterCard = new MasterCardBAL();
    FamilyMasterBAL objFamily = new FamilyMasterBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidator = new EnablePayerValidatorRoleBAL();
    ZoneBAL objZone = new ZoneBAL();
    OPEmergencyPreauthDraftBAL objEmergencyDraft = new OPEmergencyPreauthDraftBAL();
    PayerNewAgentBAL objPayerNewAgent = new PayerNewAgentBAL();
    MISBAL objMISBAL = new MISBAL();
    PreAuthBAL objPreAuth = new PreAuthBAL();
    PenaltyMasterBAL objPenaltyMaster = new PenaltyMasterBAL();
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Server.ScriptTimeout = 200;
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PPNEmergencyMISDataOP";
                GridView1.DataSourceID = "ObjectDataSource1";

                string entitycode = Session["entitycode"].ToString();
                string entitytype = Convert.ToString(Session["entitytype"]);
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    FillHospDdl();
                    getTPAZOne();
                    SearchMISReport();
                }                    
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    } 

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            if (Session["Exceldt"] != null)
            {
                InsertMIS_DownoloadTrail();
                soDt = (DataTable)Session["Exceldt"];
                oDt = soDt.Copy();

                if (oDt.Columns.Contains("SUBMIT_DATE"))
                {
                    oDt.Columns.Remove("SUBMIT_DATE");
                }
                if (oDt.Columns.Contains("PROCESSED_TIME"))
                {
                    oDt.Columns.Remove("PROCESSED_TIME");
                }
                if (oDt.Columns.Contains("FirstPreAuthSubmit"))
                {
                    oDt.Columns.Remove("FirstPreAuthSubmit");
                }
                if (oDt.Columns.Contains("AUTHORIZEDTIME_NEW"))
                {
                    oDt.Columns.Remove("AUTHORIZEDTIME_NEW");
                }
                if (oDt.Columns.Contains("FirstClaimSubmit"))
                {
                    oDt.Columns.Remove("FirstClaimSubmit");
                }
                if (oDt.Columns.Contains("CLAIMSUBTIME"))
                {
                    oDt.Columns.Remove("CLAIMSUBTIME");
                }
                if (oDt.Columns.Contains("CLAIMPROTIME"))
                {
                    oDt.Columns.Remove("CLAIMPROTIME");
                }

                string strBody = objHelper.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            }
            else
            {
                Lblmsg.Text = "Please generate Report and proceed.";
            }
        }

        catch (HttpException ex)
        {

            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    } 

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        try
        {
            SearchMISReport();           
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNGenerateMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }       
    } 

    protected void GridView1_PageIndexChanging1(object sender, GridViewPageEventArgs e)
    {
        string Cachkey = "";
        string entitytype = Session["entitytype"].ToString();
        try
        {
            Cachkey = "EmergencyMISOP_" + Session.SessionID;
            if (Cache[Cachkey] == null)
            {
                SearchMISReport();
            }
            GridView1.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridView1_PageIndexChanging1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
   
    #endregion

    #region PRIVATE METHODS
    private void FillHospDdl()
    {
        DataTable dt = null;
        DataTable getAffHospDT = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_AFF";
            
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntity.GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            HospitalDDL.DataSource = getAffHospDT;
            HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");           
            
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffHospDT != null)
                getAffHospDT.Dispose();
         }
    } 
 
    private void FillAllHospTpa()
    {
        DataTable tempDt = null;
        try
        {
            tempDt = (DataTable)Application["AllHospitals"];
            HospitalDDL.DataSource = tempDt;
            HospitalDDL.DataTextField = Convert.ToString(tempDt.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "  All ");
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    } 
    
    private void SearchMISReport()
    {        
        DataTable globalDataTable = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string entitytype = Session["entitytype"].ToString();  
            string userrole = Convert.ToString(Session["userrole"]);

            string FromDate = string.Empty;
            string ToDate = string.Empty;

            string hospCode = HospitalDDL.SelectedIndex > 0 ? HospitalDDL.SelectedItem.Value.Trim() : string.Empty;
            string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Value.Trim() : string.Empty;
            string refno = txtRefNo.Value.Trim();
            string name = txtname.Value.Trim();
            string urnno = txtUrnNo.Value.Trim();
            string cardno = txtCardNo.Value.Trim();
            string emergencyStatus = ddlEmergencyStatus.SelectedIndex > 0 ? ddlEmergencyStatus.SelectedItem.Value.Trim() : string.Empty;
            string preauthStatus= string.Empty;
            string claimStatus = string.Empty;

            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate= txtFromDate.Value.Trim();
                ToDate= txtToDate.Value.Trim();
            }

            string Cachkey = "EmergencyMISOP_" + Session.SessionID;
            globalDataTable = objEmergencyDraft.EmergencyDraftMis(entitycode, hospCode, tpaZone, refno, name, urnno, cardno, emergencyStatus, preauthStatus, claimStatus, FromDate, ToDate);
            Cache.Insert(Cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
            Session["Exceldt"] = globalDataTable;
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose(); 
        }
    }
    
    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        try
        {
            string payer = "";
            string provider = "";
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            payer = Session["entityname"].ToString();
            provider = HospitalDDL.SelectedItem.Text;

            BO.PAYER = "";
            BO.PROVIDER = "";
            BO.ENTITYCODE = entitycode;
            BO.USERID = Convert.ToString(Session["userid"]);
            BO.USERNAME = Convert.ToString(Session["username"]);
            BO.USERROLE = Convert.ToString(Session["userrole"]);
            BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                BO.TIMEFROM = txtFromDate.Value.Trim().ToString();
                BO.TIMETO = txtToDate.Value.Trim().ToString();
            }
            else
            {
                BO.TIMETO = DateTime.Now.ToString("dd/MM/yyyy");
                BO.TIMEFROM = DateTime.Now.AddDays(-60).ToString("dd/MM/yyyy");
            }
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    } 

    public void getTPAZOne()
    {
        DataTable zonedt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZone.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZone.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {

            if (zonedt != null)
                zonedt.Dispose();
        }
    } 

    public void getHospZone()
    {
        DataTable zonedt = null;
        try
        {
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select Zone");
        }
        finally
        {

            if (zonedt != null)
                zonedt.Dispose();
        }
    }       
    #endregion
}