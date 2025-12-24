
/*'**************************************************************************************************
'   File Name			: PayerMember.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Payer Member Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 01/02/2011           Bipin Kumar             Code quality; try catch finally & disposing of all objects; Fixed bug from "Select Zone" ddl; 
 *                                              Disabled active/inactive; Removed Active/InActive, Retail, Corporate, Government from search; 
 *                                              Removed bug from Policy No. search; Minimum SearchKey Length is increased to 4 (javascript & server side). 
 * 21/06/2011           Shyjith.KV            Migrated to SQL SERVER
' **************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Threading;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Text;
using RN.CLAIM_MODEL;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;
using System.Linq;

public partial class Payer_PayerMember : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    //MIZORAM - START
    string strLoginType = string.Empty;
    BIS_MemberRegistrationDetails objCommon_Member = new BIS_MemberRegistrationDetails();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    //MIZORAM - END

    MemberBAL objMemberBAL = new MemberBAL();
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    ZoneBAL objZoneBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region PRIVATE METHODS

    private void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Zone");
            DDLtpaZone.Items[i].Value = "0";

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
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }

                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Zone");
                DDLtpaZone.Items[0].Value = "0";
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void FillMemberDeatails()
    {
        string condquery = "";
        string btntype = "";
        string zone = "";
        long result;

        DataTable MembDt = null;

        try
        {
            btntype = Convert.ToString(ViewState["btntype"]);
            string searchkey = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);

            switch (btntype)
            {
                case "Search":
                    if (Int64.TryParse(searchkey, out result))
                    {
                        //condquery = " and ( UPPER(MEMBERID) like '%'+?+'%' OR MEMB_MOB like ?+'%' OR UPPER(POLICYNO) like ?+'%') ";
                        //condquery = " and ( MEMBERID=? OR cast(MEMB_MOB as varchar) =? OR POLICYNO =?) ";
                        condquery = " and ( cast(MEMB_MOB as varchar) =? OR POLICYNO =?) ";
                    }
                    else
                    {
                        //condquery = " and ( UPPER(MEMBERID) like '%'+?+'%' or UPPER(MEMBERNAME) like '%'+?+'%' OR UPPER(POLICYNO) like ?+'%' ) ";
                        //condquery = " and ( MEMBERID =?  OR POLICYNO =? ) ";
                        condquery = " and (  POLICYNO =? ) ";

                    }
                    break;
                default:
                    condquery = "";
                    break;
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                condquery = condquery + " and BRANCHZONE= ?";
            }



            if (!btntype.Equals("Search"))
            {
                if (btntype.Equals("premdue"))
                {
                    condquery += " and (CONVERT(datetime, NEXTPREMDATE,103)  between GETDATE()-15 and GETDATE()+15) ";
                }
                else
                {
                    condquery += " and (CONVERT(datetime, NEXTPREMDATE,103)  between GETDATE()-15 and GETDATE()+15 or NEXTPREMDATE is null) ";
                }
            }

            string entitytype = Convert.ToString(Session["entitytype"]);

            switch (entitytype)
            {
                case "I":
                    GridMember.Columns[4].Visible = false;
                    break;
                case "T":
                    GridMember.Columns[5].Visible = false;
                    break;
            }

            if (DDLtpaZone.SelectedIndex > 0)
            {
                zone = DDLtpaZone.SelectedValue.Trim();
            }
            string cachekey = "PayerMembIbx_" + Session.SessionID;
            MembDt = new DataTable();
            try
            {
                MembDt = objMemberBAL.selectMemberDetails(condquery, entitycode, entitytype, searchkey, zone);
                Cache.Insert(cachekey, MembDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                if (MembDt.Rows.Count < 1)
                {
                    Lblmsg.Text = "No Item To Show.";
                }
            }
            catch (Exception Ex)
            {
                Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString();
            }
            string cachekey1 = "PayerMembIbxAll_" + Session.SessionID;
            Cache.Remove(cachekey1);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }

    private void SMSReminderCache()
    {
        Payer_MembdemographicBO objPmBO = null;
        DataTable SMSDt = null;

        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            //PayerMemberBAL objPmBAL = new PayerMemberBAL();
            objPmBO = new Payer_MembdemographicBO();
            objPmBO.entitycode = entitycode;
            SMSDt = new DataTable();
            SMSDt = objMemberBAL.SMSReminderCache(entitycode);
            if (SMSDt.Rows.Count > 0)
            {
                DataRow drow = SMSDt.Rows[0];
                string cachekey = "PayerSMSDate_" + entitycode;
                Cache.Insert(cachekey, drow["SMSDATE"].ToString(), null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString();
        }
        finally
        {
            if (SMSDt != null) SMSDt.Dispose();
        }
    }

    private string IfMemeberselected()
    {
        string memberid = "";
        GridViewRow row = null;

        try
        {
            bool isChecked = false;

            for (int i = 0; i < GridMember.Rows.Count; i++)
            {
                row = GridMember.Rows[i];
                isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;

                if (isChecked)
                {
                    HyperLink hlink = (HyperLink)row.Cells[1].Controls[0];
                    memberid = hlink.Text;
                    ViewState["member"] = row.Cells[2].Text.Trim();
                    break;
                }
            }
        }
        finally
        {
            if (row != null) row.Dispose();
        }

        return memberid;
    }

    private bool IsValidDate(string strDate)
    {
        DateTime date;

        if (DateTime.TryParseExact(strDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool ValidateSearch()
    {
        bool result = true;
        try
        {
            string Searchkey = Textsearch.Text.Trim().ToLower();

            if (Searchkey.Length < 4)
            {
                result = false;
                Lblmsg.Text = "Please enter search input of atleast 4 characters.";
            }
            else
            {
                string[] InvalidKeys = { "active", "retail", "corporate", "government", "male", "female" };

                for (int i = 0; i < InvalidKeys.Length; i++)
                {
                    if (Searchkey.Contains(InvalidKeys[i]))
                    {
                        result = false;
                        Lblmsg.Text = "Key '" + InvalidKeys[i] + "' is not allowed. ";
                        break;
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return result;
    }

    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerMemberInbox";
                GridMember.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    Err_Text = new MasterTypeBAL().GetMasterTypeDataSet("ERROR", "HSPRINT");

                    //txtVillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    txtName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    txtPincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtURN.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //txtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    string sessmsg = Convert.ToString(Session["msg"]);
                    if (sessmsg.Length > 3)
                    {
                        Lblmsg.Text = sessmsg;
                    }

                    Session["msg"] = "";
                    //getTPAZOne();
                    ViewState["btntype"] = "";

                    string entitycode = Session["entitycode"].ToString();
                    string smscachekey = "PayerSMSDate_" + entitycode;
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    //FillDistrict(entitycode);
                    //FillTaluk(entitycode);

                    hidPayer.Value = entitycode;

                    if (Cache[smscachekey] != null)
                    {
                        string smsdate = Convert.ToString(Cache[smscachekey]);
                        CultureInfo culture = new CultureInfo("ru-RU");
                        TimeSpan difference = DateTime.Now.Subtract(Convert.ToDateTime(smsdate, culture));
                        double totalDays = difference.TotalDays;

                        if (totalDays >= 7)
                        {
                            BtnSMS.Enabled = true;
                        }
                        else
                        {
                            BtnSMS.Enabled = false;
                        }
                    }

                    BtnSMS.Enabled = false;

                    switch (entitytype)
                    {
                        case "I":
                            GridMember.Columns[6].Visible = false;
                            BtnNewMember.Visible = false;
                            BtnBulkUpload.Visible = false;
                            break;

                        case "T":
                            GridMember.Columns[5].Visible = false;
                            break;
                    }

                    PageControls_Decode();
                }
                if (!IsPostBack)
                {
                    BindAllDropDownDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            //objinput.Add(new InputData { Category = "BIS_BENEFICIARY" });
            //objinput.Add(new InputData { Category = "BANK" });
            //objinput.Add(new InputData { Category = "BIS_SOURCETYPE" });
            //objinput.Add(new InputData { Category = "BIS_RATIONCARDTYPE" });
            objinput.Add(new InputData { Category = "BIS_DISTRICT" });
            objinput.Add(new InputData { Category = "BIS_BLOCK" });
            objinput.Add(new InputData { Category = "BIS_VILLAGE" });
            objinput.Add(new InputData { Category = "GENDER" });
            //objinput.Add(new InputData { Category = "RELATION" });



            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);


            // Bind District DropDownList
            ddlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList(); ;
            ddlDistrict.DataTextField = "Text";
            ddlDistrict.DataValueField = "Value";
            ddlDistrict.DataBind();

            // Bind Block/Taluk DropDownList
            ddlTaluk.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList(); ;
            ddlTaluk.DataTextField = "Text";
            ddlTaluk.DataValueField = "Value";
            ddlTaluk.DataBind();

            // Bind Village DropDownList
            ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList(); ;
            ddlVillage.DataTextField = "Text";
            ddlVillage.DataValueField = "Value";
            ddlVillage.DataBind();

            // Bind Gender DropDownList
            ddlGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
            ddlGender.DataTextField = "Text";
            ddlGender.DataValueField = "Value";
            ddlGender.DataBind();

        }
        catch (Exception Ex)
        {

        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable gDt = null;

        try
        {
            string cachkey = "PayerMembIbxAll_" + Session.SessionID;
            string cachkey1 = "PayerMembIbx_" + Session.SessionID;

            if (Cache[cachkey] == null)
            {
                if (Cache[cachkey1] == null)
                {
                    FillMemberDeatails();
                }

                Cache[cachkey] = (DataTable)Cache[cachkey1];
            }

            dt = (DataTable)Cache[cachkey];

            if (dt.Rows.Count > 0)
            {
                if (DDLtpaZone.SelectedIndex > 0)
                {
                    string zone = DDLtpaZone.SelectedItem.Text.Trim();
                    gDt = new DataTable();
                    gDt = dt.Clone();
                    string strSearchkey = "branchzone='" + zone + "'";
                    DataRow[] dr = dt.Select(strSearchkey);

                    foreach (DataRow row in dr)
                    {
                        gDt.ImportRow(row);
                    }

                    Cache.Insert(cachkey1, gDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

                    if (gDt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "No Item To Show.";
                    }
                }
                else
                {
                    Cache.Insert(cachkey1, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                }
            }
            else
            {
                Lblmsg.Text = "No Item To Show.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (gDt != null) gDt.Dispose();
        }
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    protected void BtnNewMember_Click(object sender, EventArgs e)
    {
        try
        {
            //Server.Transfer("PayerNewMember.aspx",true);
            Response.Redirect("PayerNewMember.aspx", true);
            //Response.Redirect("PayerNewMember_New.aspx", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    protected void GridMember_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void BtnReNewMember_Click(object sender, EventArgs e)
    {
        try
        {
            string membid = IfMemeberselected();

            if (membid.Length > 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerMemberInfo.aspx?memberid=" + membid + "&view=premium','_parent','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "Please Select a Member.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    protected void BtnUpdateMember_Click(object sender, EventArgs e)
    {
        try
        {
            string membid = IfMemeberselected();
            if (membid.Length > 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('PayerMemberInfo.aspx?memberid=" + membid + "','_parent','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "Please Select a Member.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {

    }

    protected void BtnActive_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Active";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnInActive_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Inactive";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnRetail_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Retail";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnCorporate_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Corporate";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnGov_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Government";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnPrmdue_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "premdue";
            FillMemberDeatails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnSMS_Click(object sender, EventArgs e)
    {

        String entitycode = Convert.ToString(Session["entitycode"]);
        DataTable MobDt = objMemberBAL.selectMemberSMS(entitycode);
        CultureInfo culture = null;
        string sql = "";

        try
        {
            objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            culture = new CultureInfo("ru-RU");
            DateTime fromdate = DateTime.Now.AddDays(-30);
            DateTime todate = DateTime.Now.AddDays(15);

            string duedate;
            int paidcount = 0;

            string tomob = "";
            string smssender = "iInsurance";
            string smsmsg = "";

            foreach (DataRow mobrow in MobDt.Rows)
            {
                duedate = mobrow["NEXTDUEDATE"].ToString();

                if (duedate.Trim().Length == 10)
                {
                    if ((DateTime.Compare(Convert.ToDateTime(duedate.Trim(), culture), fromdate) >= 0) && (DateTime.Compare(Convert.ToDateTime(duedate.Trim(), culture), todate) <= 0))
                    {
                        Lblmsg.Text = Lblmsg.Text + duedate;
                        tomob = mobrow["MEMB_MOB"].ToString().Trim();

                        if (tomob.Length > 9)
                        {
                            smsmsg = "Your Premium of Amt." + mobrow["POLICYPREMIUM"].ToString() + " for Policy No. " + mobrow["POLICYNO"].ToString() + " is due on " + duedate + ". Please Pay before due date to avoid policy expiration";
                            objSMSEmailFooterMsgBAL.SMSGen(tomob, smsmsg, smssender);
                            Thread.Sleep(100);
                        }
                        break;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
        finally
        {
            culture = null;

        }

        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            objMemberBAL.selectMemberSMSReader(entitycode);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
        finally
        {
            //SMSReminderCache();
            Lblmsg.Text = "SMS Reminder has been Sent.";
            objSMSEmailFooterMsgBAL = null;
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["btntype"] = "Search";
            if (ValidateSearch())
            {
                FillMemberDeatails();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BtnBulkUpload_Click(object sender, EventArgs e)
    {
        Server.Transfer("UploadMemberExcel.aspx");
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        Payer_MembdemographicBO objPmgBO = null;
        //PayerMemberBAL objPmBAL = null;

        try
        {
            objPmgBO = new Payer_MembdemographicBO();
            //objPmBAL = new PayerMemberBAL();
            string membid = IfMemeberselected();

            if (membid.Length > 3)
            {
                string cancelrem = TxtCancelremarks.Text.Trim();
                if (cancelrem.Length > 500)
                {
                    cancelrem = cancelrem.Substring(0, 500);
                }
                objPmgBO.EN_DIS_REM = cancelrem;
                objPmgBO.EN_DIS_BY = Convert.ToString(Session["userid"]);
                objPmgBO.STATUS = "Inactive";
                objPmgBO.MEMBERID = membid;
                objMemberBAL.updateMembDismis(objPmgBO);
                Lblmsg.Text = "Membership of " + Convert.ToString(ViewState["member"]) + " is Cancelled.";
                ModalPopupExtender2.Hide();
                ViewState["btntype"] = "Search";
                FillMemberDeatails();
            }
            else
            {
                Lblmsg.Text = "Please Select a Member.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }

    }



    //private void FillDistrict(string entitycode)
    //{
    //    DataTable dt = null;
    //    EntityMemberDistrictBAL objDistrictBAL = null;
    //    try
    //    {
    //        string cachekey = "EntityDistrict_" + entitycode;
    //        objDistrictBAL = new EntityMemberDistrictBAL();
    //        if (Cache[cachekey] == null)
    //        {
    //            objDistrictBAL.GetEntityDistrict(entitycode);
    //        }
    //        dt = (DataTable)Cache[cachekey];
    //        ddlDistrict.Items.Clear();
    //        ddlDistrict.DataSource = dt;
    //        if (dt!=null)
    //        {
    //            ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
    //            ddlDistrict.DataValueField = Convert.ToString(dt.Columns[1]);
    //            ddlDistrict.DataBind();
    //        }
    //        ddlDistrict.Items.Insert(0, "Select District");
    //        ddlDistrict.Items[0].Value = "0";

    //        FillTaluk(entitycode, "0");
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (objDistrictBAL != null)
    //            objDistrictBAL = null;
    //        if (dt != null)
    //            dt.Dispose();
    //    }
    //}

    //private void FillTaluk(string entitycode, string DistrictCode)
    //{
    //    entityMemberTalukBAL objTalukBAL = null;
    //    DataTable dt = null;
    //    try
    //    {
    //        objTalukBAL = new entityMemberTalukBAL();
    //        string cachekey = entitycode + "_PayerTaluk_" + DistrictCode;
    //        if (Cache[cachekey] == null)
    //        {
    //            objTalukBAL.GetEntityTalukByDistrict(entitycode, DistrictCode);
    //        }
    //        dt = new DataTable();
    //        dt = (DataTable)Cache[cachekey];
    //        ddlTaluk.Items.Clear();
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                ddlTaluk.DataSource = dt;
    //                ddlTaluk.DataTextField = Convert.ToString(dt.Columns[0]);
    //                ddlTaluk.DataValueField = Convert.ToString(dt.Columns[1]);
    //                ddlTaluk.DataBind();
    //            }
    //        }
    //        ddlTaluk.Items.Insert(0, "Select Taluk");
    //        ddlTaluk.Items[0].Value = "0";

    //        FillVillage(entitycode,DistrictCode,"0");
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (objTalukBAL != null)
    //            objTalukBAL = null;
    //        if (dt != null)
    //            dt.Dispose();
    //    }
    //}

    private void FillAdvanceMemberDeatails()
    {
        string condquery = "";
        string btntype = "";
        string zone = "";
        string result;

        DataTable MembDt = null;

        try
        {
            btntype = Convert.ToString(ViewState["btntype"]);
            string searchkey = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);        
            string entitytype = Convert.ToString(Session["entitytype"]);
            string cachekey = "PayerMembIbx_" + Session.SessionID;
            MembDt = new DataTable();
            try
            {

                result = objModel_Member.BIS_Fetch_MembersVerification(entitycode, txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), out MembDt);
                //MembDt = objMemberBAL.FillAdvanceMemberDeatails(condquery, entitycode, txtURN.Text, txtRationCard.Text, txtName.Text, StrGender, txtMobile.Text, StrDistrict, strVillage , StrTaluk, txtPincode.Text);
                //Cache.Insert(cachekey, MembDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                if (MembDt!=null)
                {
                    if(MembDt.Rows.Count > 0)
                    {
                        DataTable fDT_Verified = MembDt.Clone();
                        var fRows_Verified = from row in MembDt.AsEnumerable() where row.Field<Int64>("IsVarifyied") == 1  select row;                        
                        foreach (var row in fRows_Verified)
                        {
                            fDT_Verified.ImportRow(row);
                        }
                        GV_VerifiedMembers.DataSource = fDT_Verified;
                        GV_VerifiedMembers.DataBind();

                        DataTable fDT_UnVerified = MembDt.Clone();
                        var fRows_UnVerified = from row in MembDt.AsEnumerable() where row.Field<Int64>("IsVarifyied") == 0 select row;
                        foreach (var row in fRows_UnVerified)
                        {
                            fDT_UnVerified.ImportRow(row);
                        }
                        GV_UnVerifiedMembers.DataSource = fDT_UnVerified;
                        GV_UnVerifiedMembers.DataBind();
                    }
                    else
                    {
                        Lblmsg.Text = "No Item To Show.";
                    }
                }
                else
                {
                    Lblmsg.Text = "No Item To Show.";
                }
            }
            catch (Exception Ex)
            {
                Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString();
            }
            string cachekey1 = "PayerMembIbxAll_" + Session.SessionID;
            Cache.Remove(cachekey1);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }
    #endregion


    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }

    private bool FinalValidation()
    {
        if (!(txtURN.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtName.Text.Trim().Length > 0 || ddlGender.SelectedIndex > 0 || txtMobile.Text.Trim().Length > 0 || ddlDistrict.SelectedIndex > 0 || ddlVillage.SelectedIndex > 0 || ddlTaluk.SelectedIndex > 0 || txtPincode.Text.Trim().Length > 0))
        {
            Lblmsg.Text = "Please Enter correct value for search";
            return false;
        }

        //if (txtURN.Text.Trim().Length > 0 && txtURN.Text.Trim().Length != 22)
        //{
        //    Lblmsg.Text = "URN should be 22 digit";
        //    return false;
        //}

        //if (txtURN.Text.Trim().Length == 22 && IsNumeric(txtURN.Text.Trim()) == false)
        //{
        //    Lblmsg.Text = "URN should be Integer";
        //    return false;
        //}

        if (txtMobile.Text.Trim().Length > 0 && txtMobile.Text.Trim().Length != 10)
        {
            Lblmsg.Text = "Mobile No should be 10 digit";
            return false;
        }

        if (txtMobile.Text.Trim().Length == 10 && IsNumeric(txtMobile.Text.Trim()) == false)
        {
            Lblmsg.Text = "Mobile No should be Integer";
            return false;
        }

        if (txtPincode.Text.Trim().Length > 0 && txtPincode.Text.Trim().Length != 6)
        {
            Lblmsg.Text = "Pincode should be 6 digit";
            return false;
        }

        if (txtPincode.Text.Trim().Length == 6 && IsNumeric(txtPincode.Text.Trim()) == false)
        {
            Lblmsg.Text = "Pincode should be Integer";
            return false;
        }


        return true;
    }

    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                FillAdvanceMemberDeatails();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string entitycode = Convert.ToString(Session["entitycode"]);
            //string DistrictCode = ddlDistrict.SelectedItem.Value;
            //FillTaluk(entitycode, DistrictCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void GridMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[1].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }


    public Dictionary<string, string> PageControls_Encode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                //    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    if (ctrl.ID != "txtURN")
                    {
                        ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                    }
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                //    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }

    protected void ddlTaluk_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string entitycode = Session["entitycode"].ToString();
            //string DistrictCode = ddlDistrict.SelectedItem.Value;
            //string talukCode = ddlTaluk.SelectedItem.Value;
            //FillVillage(entitycode, DistrictCode, talukCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    //private void FillVillage(string entitycode, string DistrictCode, string talukCode)
    //{
    //    MasterVillageBAL objVillageBAL = null;
    //    DataTable dt = null;
    //    try
    //    {
    //        objVillageBAL = new MasterVillageBAL();
    //        string cachekey = entitycode + "_PayerVillage_" + DistrictCode + "_" + talukCode;
    //        if (Cache[cachekey] == null)
    //        {
    //            objVillageBAL.GetPayerVillageByTaluk(entitycode, DistrictCode, talukCode);
    //        }
    //        dt = new DataTable();
    //        dt = (DataTable)Cache[cachekey];

    //        ddlVillage.Items.Clear();
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                ddlVillage.DataSource = dt;
    //                ddlVillage.DataTextField = Convert.ToString(dt.Columns[0]);
    //                ddlVillage.DataValueField = Convert.ToString(dt.Columns[1]);
    //                ddlVillage.DataBind();
    //            }
    //        }
    //        ddlVillage.Items.Insert(0, "Select Village");
    //        ddlVillage.Items[0].Value = "0";
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (objVillageBAL != null)
    //            objVillageBAL = null;
    //        if (dt != null)
    //            dt.Dispose();
    //    }
    //}

    protected void btnDataCollection_Click(object sender, EventArgs e)
    {
        string tpacode = Session["entitycode"].ToString();
        string policyno = !String.IsNullOrEmpty(txtURN.Text.Trim()) ? txtURN.Text.Trim() : string.Empty;
        string rationcardno = !String.IsNullOrEmpty(txtRationCard.Text.Trim()) ? txtRationCard.Text.Trim() : string.Empty;

        string memberName = !String.IsNullOrEmpty(txtName.Text.Trim()) ? txtName.Text.Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString() : string.Empty;
        string mobileNo = !String.IsNullOrEmpty(txtMobile.Text.Trim()) ? txtMobile.Text.Trim() : string.Empty;
        string district = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Value.ToString() : string.Empty;
        string village = ddlVillage.SelectedIndex > 0 ? ddlVillage.SelectedItem.Value.ToString() : string.Empty;
        string taluk = ddlTaluk.SelectedIndex > 0 ? ddlTaluk.SelectedItem.Value.Trim() : string.Empty;
        string pincode = !String.IsNullOrEmpty(txtPincode.Text.Trim()) ? txtPincode.Text.Trim() : string.Empty;
        string isPrimary = "Y";

        string pageUrl = QueryStringModule.Encrypt("DataCollectionPrint.aspx?payerCode=" + tpacode + "&district=" + district + "&taluk=" + taluk + "&village=" + village);

        StringBuilder sb = new StringBuilder();
        sb.Append("<script type = 'text/javascript'>");
        sb.Append("window.open('");
        sb.Append(pageUrl);
        sb.Append("');");
        sb.Append("</script>");

        ClientScript.RegisterStartupScript(this.GetType(), "script", sb.ToString());
    }
}
