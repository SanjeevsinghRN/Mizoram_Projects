using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class Payer_PAN_TAN_ServiceTaxHospitalBulk : System.Web.UI.Page
{
    #region PRIVATE FIELD
    ProviderPanEPaymentBAL ObjpanTaxHosBAL = new ProviderPanEPaymentBAL();
    LABSYNC_ENTITIESBO ObjLabEntitBO = new LABSYNC_ENTITIESBO();
    PayerTaxExemptBO ObjPayertaxBO = new PayerTaxExemptBO();
    ZoneGroupBAL objZoneGroupBAL = new ZoneGroupBAL();
    LABSYNC_ENTITIESBO TempObjLabEntitBO = null;
    PayerTaxExemptBO TempObjPayertaxBO = null;
    
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = new HelperBAL();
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
                Lblmsg.Text = "";                
                TxtTDS.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                TxtTDS.Attributes.Add("onpaste", "JavaScript:return false;");
                txtExempLimit.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                txtExempLimit.Attributes.Add("onpaste", "JavaScript:return false;");
                RdTaxExempt.Attributes.Add("OnClick", "javascript:return ShowHideTds();");
                txtExempLimit.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                
                if (!IsPostBack)
                {               
                    string userRole = Convert.ToString(Session["userrole"]);
                    BtnUpdate.Visible = false;
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Finance") || userRole.Equals("Viewer"))
                    {                        
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string Cachekey = entitycode + "ZoneGroupMaster";                       
                        objZoneGroupBAL.LoadZoneGroup(entitycode);
                       
                        DataTable DtZoneGroup = (DataTable)Cache[Cachekey];
                        if (DtZoneGroup.Rows.Count > 0)
                        {
                            ddlZoneGroup.DataSource = DtZoneGroup;
                            ddlZoneGroup.DataTextField = DtZoneGroup.Columns["ZONEGROUPNAME"].ToString();
                            ddlZoneGroup.DataValueField = DtZoneGroup.Columns["ZONEGROUPID"].ToString();
                            ddlZoneGroup.DataBind();
                        }
                        ddlZoneGroup.Items.Insert(0, "Select Zone Group");
                        ddlZoneGroup.Items[0].Value = "0";

                        if (userRole.Contains("Finance"))
                        {
                            BtnUpdate.Visible = true;
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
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
    }
   
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string reqtype = string.Empty;
            if (Request.QueryString["reqtype"] != null)
            {
                reqtype = Convert.ToString(Request.QueryString["reqtype"]);
            }
            string userid = Convert.ToString(Session["userid"]);
            string userrole = Convert.ToString(Session["userrole"]);
            if (FinalValidation())
            {

                string entitycode = Convert.ToString(Session["entitycode"]);
                string provider = Convert.ToString(ViewState["providerid"]);
                
                ObjPayertaxBO.PayerCode = Convert.ToString(Session["entitycode"]);
                ObjPayertaxBO.TatExempt = RdTaxExempt.SelectedValue.Trim();
                ObjPayertaxBO.TaxExemptreason = TxtRemExempt.Text.Trim();
                ObjPayertaxBO.FromDate = txtFromDate.Value.Trim();
                ObjPayertaxBO.Todate = txtToDate.Value.Trim();
                ObjPayertaxBO.UpdatedBy = userid;
                string tds = TxtTDS.Text.Trim();
                if (RdTaxExempt.SelectedValue == "N")
                {
                    tds = "0";
                }
                ObjPayertaxBO.TdsPersent = Convert.ToDouble(tds);
                ObjPayertaxBO.ZoneGroupID = ddlZoneGroup.SelectedItem.Value;
                if (txtExempLimit.Text.Length > 0)
                {
                    ObjPayertaxBO.ExemptLimit = Convert.ToDouble(txtExempLimit.Text.Trim());
                }
                double ExemptedAmount = 0;
                ObjPayertaxBO.ExemptedAmount = ExemptedAmount;

                DataTable dtHosp = new DataTable();
                dtHosp.Columns.Add("HOSPCODE");
                dtHosp.Columns.Add("PANNO");
                dtHosp.Columns.Add("TANNO");
                dtHosp.Columns.Add("TAXREGNO");
                dtHosp.Columns.Add("REGNO_FROM");
                dtHosp.Columns.Add("REGNO_TO");

                foreach (GridViewRow row in GVFillProviderPan.Rows)
                {
                    bool isChecked = ((CheckBox)row.FindControl("chkSelect")).Checked;
                    if (isChecked)
                    {
                        string hospcode = GVFillProviderPan.DataKeys[row.RowIndex].Values[0].ToString();
                        DataRow dr = dtHosp.NewRow();
                        dr["HOSPCODE"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[0].ToString();
                        dr["PANNO"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[2].ToString();
                        dr["TANNO"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[3].ToString();
                        dr["TAXREGNO"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[4].ToString();
                        dr["REGNO_FROM"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[5].ToString();
                        dr["REGNO_TO"] = GVFillProviderPan.DataKeys[row.RowIndex].Values[6].ToString();

                        dtHosp.Rows.Add(dr);
                    }
                }

                string result = ObjpanTaxHosBAL.SaveProviderPan_Affilated(reqtype, userrole, dtHosp, ObjLabEntitBO, ObjPayertaxBO);

                if(!String.IsNullOrEmpty(result))
                {
                    Lblmsg.Text = result;
                }
                else
                {
                    Lblmsg.Text = "Not Updated. Please check data and try again.";
                }
                

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

        finally
        {

        }
    } 

    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        RdTaxExempt.ClearSelection();
        txtToDate.Value = "";   
        txtFromDate.Value = "";
        TxtTDS.Text = "";
        txtExempLimit.Text = "";
        TxtRemExempt.Text = "";
    }

    private bool FinalValidation()
    {
        double result = 0;
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (DdlProvOwnership.SelectedIndex == 0)
        {
            Lblmsg.Text = "Select Ownership and proceed.";
            return false;
        }
        else if (ddlZoneGroup.SelectedIndex == 0)
        {
            Lblmsg.Text = "Select zone group and proceed.";
            return false;
        }

        if (RdTaxExempt.SelectedValue == "Y")
        {
            if (ddlZoneGroup.SelectedIndex < 1)
            {
                Lblmsg.Text = "Please select Zone Group !!";
                return false;
            }
            if (txtExempLimit.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter TDS Exemption Limit !!";
                return false;
            }
            else
            {
                if (!Double.TryParse(txtExempLimit.Text.Trim(), out result))
                {
                    Lblmsg.Text = "Please Enter TDS Exemption Limit In Numbers !!";
                    return false;
                }
            }
            if (TxtTDS.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter TDS % !!";
                return false;
            }
            else
            {
                if (!Double.TryParse(TxtTDS.Text.Trim(), out result))
                {
                    Lblmsg.Text = "Please Enter TDS % In Numbers !!";
                    return false;
                }
            }
            if ((calender1.Length != 10) || (calender2.Length != 10))
            {
                Lblmsg.Text = "Please Enter Tax Exempt Date !!";
                return false;
            }
            if ((calender1.Length == 10) || (calender2.Length == 10))
            {
                if (!DateTime.TryParse(calender1, culture, DateTimeStyles.None, out dt1))
                {
                    Lblmsg.Text = "Please Enter Valid  Tax Exempt Date Formate !!";
                    return false;
                }
                if (!DateTime.TryParse(calender2, culture, DateTimeStyles.None, out dt1))
                {
                    Lblmsg.Text = "Please Enter Valid  Tax Exempt Date Formate !!";
                    return false;
                }
            }
        }        
        if (TxtRemExempt.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtRemExempt.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Tax Exempt Reason.";
                return false;
            }
        }
        return true;
    }

    private void FillProviderPanTanNo(string reqtype)
    {
        DataTable dt = null;
        try
        {
            ClearFields();
            if (FinalValidation())
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                string userRole = Convert.ToString(Session["userrole"]);
                string ownertype = DdlProvOwnership.SelectedIndex > 0 ? DdlProvOwnership.SelectedItem.Text : string.Empty;
                string zoneGroupId = ddlZoneGroup.SelectedIndex > 0 ? ddlZoneGroup.SelectedItem.Value : string.Empty;

                dt = new DataTable();
                dt = ObjpanTaxHosBAL.FillProviderPan_Affilated(reqtype, entitycode, userRole, userid, ownertype, zoneGroupId);
                string Cachekey = "ProviderPanTanNo_" + Session.SessionID;
                HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
                GVFillProviderPan.DataSource = dt;
                GVFillProviderPan.DataBind();
                if (dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no Item to Show !!!";
                }
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    protected void GVFillProviderPan_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (GVFillProviderPan.DataKeys[e.Row.RowIndex].Values[1].ToString().Equals("1"))
                {
                    CheckBox chkbox = (CheckBox)e.Row.Cells[0].Controls[1];
                    chkbox.Checked = true;
                } 
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion


    protected void ddlZoneGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string reqtype = "ip";
            if (Request.QueryString["reqtype"] != null)
            {
                reqtype = Convert.ToString(Request.QueryString["reqtype"]);
            }

            FillProviderPanTanNo(reqtype);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
}
