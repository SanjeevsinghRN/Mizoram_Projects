/*'**************************************************************************************************
'   File Name			: PAN_TAN_ServiceTaxHospital.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PAN_TAN_ServiceTaxHospital Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
* 15/10/2012           Shyjith KV               Page design and technical design
* 03/10/2012           Santhosh                 Added new fields Zone Group, TDS Exemption Limit, TDS% to design.
* 16/10/2012           Raj Kumar Sharma         Added Audit Trail for PAN_TAN_ServiceTaxHospital    
* 29/10/2012           Santhosh                 Checking weather zone group exists for particular hospital,
 *                                              If exists then update or else insert the value.
* ' **************************************************************************************************/
using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class Payer_PAN_TAN_ServiceTaxHospital : System.Web.UI.Page
{
    #region PRIVATE FIELD
    ProviderPanEPaymentBAL ObjpanTaxHosBAL = new ProviderPanEPaymentBAL();
    LABSYNC_ENTITIESBO ObjLabEntitBO = new LABSYNC_ENTITIESBO();
    PayerTaxExemptBO ObjPayertaxBO = new PayerTaxExemptBO();
    ZoneGroupBAL objZoneGroupBAL = new ZoneGroupBAL();
    LABSYNC_ENTITIESBO TempObjLabEntitBO = null;
    PayerTaxExemptBO TempObjPayertaxBO = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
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
                TxtPan.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtTan.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtServiceNo.Attributes.Add("OnKeyPress", "javascript:return txtvalidate(event);");
                TxtTDS.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                TxtTDS.Attributes.Add("onpaste", "JavaScript:return false;");
                txtExempLimit.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                txtExempLimit.Attributes.Add("onpaste", "JavaScript:return false;");
                RdTaxExempt.Attributes.Add("OnClick", "javascript:return ShowHideTds();");
                txtExempLimit.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                
                if (!IsPostBack)
                {
                    string reqtype = "";
		    ViewState["RequestType"] = reqtype;
                    btnAuditTrail.Visible = false;
                    string userRole = Convert.ToString(Session["userrole"]);
                    //if (userRole.Contains("Claims"))
                    //{
                    //    //GVFillProviderPan.Columns[11].Visible = false;
                    //    GVFillProviderPan.Columns[14].Visible = false;
                    //}
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Finance") || userRole.Equals("Viewer"))
                    {
                        if (Request.QueryString["reqtype"] != null)
                        {
                            reqtype = Convert.ToString(Request.QueryString["reqtype"]);
                            ViewState["RequestType"] = reqtype;
                        }
                        FillProviderPanTanNo(reqtype);

                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string Cachekey = entitycode + "ZoneGroupMaster";
                        //if (Cache[Cachekey] == null)
                        //{
                        objZoneGroupBAL.LoadZoneGroup(entitycode);
                        //}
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
                        //if (userRole.Equals("Viewer"))
                        //{
                        //    GVFillProviderPan.Columns[12].Visible = false;
                        //    GVFillProviderPan.Columns[13].Visible = false;
                        //    GVFillProviderPan.Columns[14].Visible = false;
                        //}
                        //Added by Nithya on 8-8-2019
                        if (userRole.Equals("Payer FinanceManager"))
                        {
                            GVFillProviderPan.Columns[12].Visible = true;
                            GVFillProviderPan.Columns[13].Visible = true;
                            GVFillProviderPan.Columns[14].Visible = true;
                        }
                        else
                        {
                            GVFillProviderPan.Columns[12].Visible = false;
                            GVFillProviderPan.Columns[13].Visible = false;
                            GVFillProviderPan.Columns[14].Visible = false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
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
    }
   
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        Lblmsg.Text = "";
        try
        {
            TabProviderAcc.Visible = false;
            btnAuditTrail.Visible = false;
            ClearFields();

            if (txtSearch.Text.Length < 3)
            {
                Lblmsg.Text = "Please enter search input with minimum 3 characters .";
            }
            else if (txtSearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Search Text.";
            }
            else
            {
                string reqtype = Request.QueryString["reqtype"] != null ? Convert.ToString(Request.QueryString["reqtype"]) : string.Empty;
                FillProviderPanTanNo(reqtype);
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string requesttype = "";

        try
        {
            string userid = Convert.ToString(Session["userid"]);
            if (FinalValidation())
            {
                requesttype = Convert.ToString(ViewState["RequestType"]);
                string insert_update = Convert.ToString(ViewState["insert_update"]);
                string insertupdateexempt = Convert.ToString(ViewState["insertupdateexempt"]);
                string sql = "";
                string sqlexempt = "";
                string message = "";
                bool isZoneGroupExists = false;
                string entitycode = Convert.ToString(Session["entitycode"]);
                string provider = Convert.ToString(ViewState["providerid"]);
                ObjLabEntitBO.Tanno = TxtTan.Text.Trim();
                ObjLabEntitBO.PanNo = TxtPan.Text.Trim();
                ObjLabEntitBO.TaxRegNo = TxtServiceNo.Text.Trim();
                ObjLabEntitBO.RegNoFrom = TxtSTFrom.Value.Trim();
                ObjLabEntitBO.RegNoTo = TxtSTTo.Value.Trim();
                ObjLabEntitBO.EntityCode = Convert.ToString(ViewState["providerid"]);
                ObjPayertaxBO.PayerCode = Convert.ToString(Session["entitycode"]);
                ObjPayertaxBO.ProviderCode = Convert.ToString(ViewState["providerid"]);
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

                if (insert_update.Equals("insert"))
                {
                    sql = "INSERT INTO LABSYNC_ENTITIES(panno,tanno,taxregno,REGNO_FROM,REGNO_TO,entitycode) VALUES (upper(?),upper(?),upper(?),convert(datetime,?,103),convert(datetime,?,103),?) ";
                    message = "Provider PAN/TAN/Service Tax Reg. No. details has been Saved !!!";
                }
                else
                {
                    sql = "UPDATE LABSYNC_ENTITIES SET panno=upper(?),tanno=upper(?),taxregno=upper(?),REGNO_FROM=convert(datetime,?,103),REGNO_TO=convert(datetime,?,103) WHERE entitycode=? ";
                    message = "Provider PAN/TAN/Service Tax Reg. No. details has been Updated !!!";
                }
                isZoneGroupExists = ObjpanTaxHosBAL.IsZoneGroupExists(entitycode, provider, ddlZoneGroup.SelectedItem.Value,requesttype);
                if (requesttype.Equals("op"))
                {
                    if (insertupdateexempt.Equals("insert"))
                    {
                        sqlexempt = "INSERT INTO OP_PAYER_TAXEXEMPT(taxexempt,taxexemptreason,fromdate,todate,TDSPERCENT,Updatedby,ExemptLimit,ExemptedAmount,ZoneGroupID,payercode,providercode,updatedtime) VALUES (?,?,convert(datetime,?,103),convert(datetime,?,103),?,?,?,?,?,?,?,sysdatetime()) ";
                    }
                    else
                    {
                        //isZoneGroupExists = ObjpanTaxHosBAL.IsZoneGroupExists(entitycode, provider, ddlZoneGroup.SelectedItem.Value);
                        if (isZoneGroupExists.Equals(true))
                        {
                            sqlexempt = "UPDATE OP_PAYER_TAXEXEMPT SET taxexempt=?,taxexemptreason=?,fromdate=convert(datetime,?,103),todate=convert(datetime,?,103),TDSPERCENT=?,Updatedby=?,updatedtime=sysdatetime(),ExemptLimit=?,ExemptedAmount=?,ZoneGroupID=? WHERE payercode=? and providercode=? and ZoneGroupID=?";
                        }
                        else
                        {
                            sqlexempt = "INSERT INTO OP_PAYER_TAXEXEMPT(taxexempt,taxexemptreason,fromdate,todate,TDSPERCENT,Updatedby,ExemptLimit,ExemptedAmount,ZoneGroupID,payercode,providercode,updatedtime) VALUES (?,?,convert(datetime,?,103),convert(datetime,?,103),?,?,?,?,?,?,?,sysdatetime()) ";
                        }
                    }
                }
                else
                {
                    if (insertupdateexempt.Equals("insert"))
                    {
                        sqlexempt = "INSERT INTO PAYER_TAXEXEMPT(taxexempt,taxexemptreason,fromdate,todate,TDSPERCENT,Updatedby,ExemptLimit,ExemptedAmount,ZoneGroupID,payercode,providercode,updatedtime) VALUES (?,?,convert(datetime,?,103),convert(datetime,?,103),?,?,?,?,?,?,?,sysdatetime()) ";
                    }
                    else
                    {
                        //isZoneGroupExists = ObjpanTaxHosBAL.IsZoneGroupExists(entitycode, provider, ddlZoneGroup.SelectedItem.Value);
                        if (isZoneGroupExists.Equals(true))
                        {
                            sqlexempt = "UPDATE PAYER_TAXEXEMPT SET taxexempt=?,taxexemptreason=?,fromdate=convert(datetime,?,103),todate=convert(datetime,?,103),TDSPERCENT=?,Updatedby=?,updatedtime=sysdatetime(),ExemptLimit=?,ExemptedAmount=?,ZoneGroupID=? WHERE payercode=? and providercode=? and ZoneGroupID=?";
                        }
                        else
                        {
                            sqlexempt = "INSERT INTO PAYER_TAXEXEMPT(taxexempt,taxexemptreason,fromdate,todate,TDSPERCENT,Updatedby,ExemptLimit,ExemptedAmount,ZoneGroupID,payercode,providercode,updatedtime) VALUES (?,?,convert(datetime,?,103),convert(datetime,?,103),?,?,?,?,?,?,?,sysdatetime()) ";
                        }
                    }
                }
                TempObjLabEntitBO = (LABSYNC_ENTITIESBO)ViewState["vTempObjLabEntitBO"];
                TempObjPayertaxBO = (PayerTaxExemptBO)ViewState["vTempObjPayertaxBO"];
                if (TempObjLabEntitBO != null && TempObjPayertaxBO != null)
                {
                    ObjpanTaxHosBAL.InsertAuditTrail(TempObjLabEntitBO, TempObjPayertaxBO,requesttype);
                }
                ObjpanTaxHosBAL.BtnUpdateTanPan(sql, sqlexempt, ObjLabEntitBO, ObjPayertaxBO, isZoneGroupExists);

                ViewState["insert_update"] = "update";
                Lblmsg.Text = message;
                ClearFields();
                FillProviderPanTanNo(Convert.ToString(ViewState["RequestType"]));
                TabProviderAcc.Visible = false;
                btnAuditTrail.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

        finally
        {
            ViewState.Remove("vTempObjLabEntitBO");
            ViewState.Remove("vTempObjPayertaxBO");
            TempObjLabEntitBO = null;
            TempObjPayertaxBO = null;
        }
    }

    protected void GVFillProviderPan_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
           
            ClearFields();
            TabProviderAcc.Visible = true;
            string Cachekey = "ProviderPanTanNo_" + Session.SessionID;
            string providercode = "";
            string payercode = Convert.ToString(Session["entitycode"]);
            if (Cache[Cachekey] == null)
            {
                FillProviderPanTanNo(Convert.ToString(ViewState["RequestType"]));
            }
            LblHospital.Text = GVFillProviderPan.SelectedRow.Cells[0].Text;
            TxtPan.Text = GVFillProviderPan.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            TxtTan.Text = GVFillProviderPan.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            TxtServiceNo.Text = GVFillProviderPan.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            if (RdTaxExempt.Items.FindByValue(GVFillProviderPan.SelectedRow.Cells[5].Text) != null)
            {
                RdTaxExempt.ClearSelection();
                RdTaxExempt.Items.FindByValue(GVFillProviderPan.SelectedRow.Cells[5].Text).Selected = true;
            }
            TxtTDS.Text = GVFillProviderPan.SelectedRow.Cells[6].Text.Replace("&nbsp;", "");
            txtFromDate.Value = GVFillProviderPan.SelectedDataKey.Values[3].ToString().Trim().Replace("&nbsp;", "");
            txtToDate.Value = GVFillProviderPan.SelectedDataKey.Values[4].ToString().Trim().Replace("&nbsp;", "");
            TxtSTFrom.Value = GVFillProviderPan.SelectedDataKey.Values[5].ToString().Trim().Replace("&nbsp;", "");
            TxtSTTo.Value = GVFillProviderPan.SelectedDataKey.Values[6].ToString().Trim().Replace("&nbsp;", "");
            TxtRemExempt.Text = GVFillProviderPan.SelectedRow.Cells[8].Text.Replace("&nbsp;", "");
            ViewState["providerid"] = GVFillProviderPan.SelectedDataKey.Values[0].ToString().Trim();
            ViewState["flag"] = GVFillProviderPan.SelectedDataKey.Values[1].ToString().Trim();
            ViewState["flagexempt"] = GVFillProviderPan.SelectedDataKey.Values[2].ToString().Trim();
            txtExempLimit.Text = GVFillProviderPan.SelectedDataKey.Values[7].ToString().Trim();
            string groupid = GVFillProviderPan.SelectedDataKey.Values[8].ToString().Trim();
            if (ddlZoneGroup.Items.FindByValue(groupid) != null)
            {
                ddlZoneGroup.ClearSelection();
                ddlZoneGroup.Items.FindByValue(groupid).Selected = true;
            }
            if (ViewState["flag"].ToString() == "1")
            {
                ViewState["insert_update"] = "update";
            }
            else
            {
                ViewState["insert_update"] = "insert";
            }
            if (ViewState["flagexempt"].ToString() == "1")
            {
                ViewState["insertupdateexempt"] = "update";
            }
            else
            {
                ViewState["insertupdateexempt"] = "insert";
            }
            btnAuditTrail.Visible = true;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ShowHideTds();", true);
            providercode = Convert.ToString(ViewState["providerid"]);
            iFrame_LDC.Visible = true;
            //iFrame_LDC.Attributes.Add("src", "LDCDetailsView.aspx?providercode=" + providercode + "&payercode=" + payercode + "&requesttype=" + Convert.ToString(ViewState["RequestType"]));
            string iframePath = QueryStringModule.Encrypt("LDCDetailsView.aspx?providercode=" + providercode + "&payercode=" + payercode + "&requesttype=" + Convert.ToString(ViewState["RequestType"]));
            iFrame_LDC.Attributes.Add("src", iframePath);
            iFrame_LDC.Attributes.Add("border-width", "0");
            
            string pan = GVFillProviderPan.SelectedRow.Cells[1].Text.Replace("&nbsp;", "").Trim(); 
            if((pan != "")&& (pan.Length >5))
            {
                FillAuditTrail(out TempObjLabEntitBO, out TempObjPayertaxBO);
                ViewState["vTempObjLabEntitBO"] = TempObjLabEntitBO;
                ViewState["vTempObjPayertaxBO"] = TempObjPayertaxBO;
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GVFillProviderPan_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GVFillProviderPan_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GridPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "ProviderPanTanNo_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillProviderPanTanNo(Convert.ToString(ViewState["RequestType"]));
            }
            dt = (DataTable)Cache[Cachekey];
            GVFillProviderPan.PageIndex = e.NewPageIndex;
            GVFillProviderPan.DataSource = dt;
            GVFillProviderPan.DataBind();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridPageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridPageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    
    protected void AuditTrail_Click(object sender, EventArgs e)
    {
        try
        {
            Session["providercode"] = Convert.ToString(ViewState["providerid"]);
            Response.Redirect("ProviderPanAuditTrail.aspx?requesttype="+ Convert.ToString(ViewState["RequestType"]));
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("AuditTrail_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("AuditTrail_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void ddlZoneGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        string zonegroupid = "";
        string payercode = "";
        string providercode = "";
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            providercode = Convert.ToString(ViewState["providerid"]);
            payercode = Convert.ToString(Session["entitycode"]);
            zonegroupid = ddlZoneGroup.SelectedItem.Value;
            dt = ObjpanTaxHosBAL.FillZoneGroupDetails(payercode, providercode, zonegroupid,Convert.ToString(ViewState["RequestType"]));
            if (dt.Rows.Count > 0)
            {
                txtExempLimit.Text = dt.Rows[0]["ExemptLimit"].ToString();
                TxtTDS.Text = dt.Rows[0]["TDSPERCENT"].ToString();
                txtFromDate.Value = dt.Rows[0]["fromdate"].ToString();
                txtToDate.Value = dt.Rows[0]["todate"].ToString();
                TxtRemExempt.Text = dt.Rows[0]["taxexemptreason"].ToString();
            }
            else
            {
                txtExempLimit.Text = "";
                TxtTDS.Text = "";
                txtFromDate.Value = "";
                txtToDate.Value = "";
                TxtRemExempt.Text = "";
            }

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlZoneGroup_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ddlZoneGroup_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void ClearFields()
    {
        TxtPan.Text = "";
        TxtServiceNo.Text = "";
        RdTaxExempt.ClearSelection();
        TxtTan.Text = "";
        txtToDate.Value = "";
        txtFromDate.Value = "";
        TxtTDS.Text = "";
        TxtSTFrom.Value = "";
        TxtSTTo.Value = "";
    }

    private bool FinalValidation()
    {
        double result = 0;
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (TxtPan.Text.Trim().Length < 9)
        {
            Lblmsg.Text = "Please Enter Proper PAN No. !!";
            return false;
        }

        if (TxtPan.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtPan.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in PAN No.";
                return false;
            }
        }

        if (TxtTan.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtTan.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in TAN Number.";
                return false;
            }
        }

        if (TxtServiceNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtServiceNo.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Service Tax Registration Number.";
                return false;
            }
        }

        //else if(ddlZoneGroup.SelectedIndex < 1)
        //{
        //    Lblmsg.Text = "Please select Zone Group !!";
        //    return false;
        //}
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
        if (TxtServiceNo.Text.Trim().Length > 3)
        {
            if ((TxtSTFrom.Value.Trim().Length < 10) || (TxtSTTo.Value.Trim().Length < 10))
            {
                Lblmsg.Text = "Please Enter Valid  Service Tax Reg. Validity Date!!";
                return false;
            }
            if ((TxtSTFrom.Value.Trim().Length == 10) || (TxtSTTo.Value.Trim().Length == 10))
            {
                if (!DateTime.TryParse(TxtSTFrom.Value.Trim(), culture, DateTimeStyles.None, out dt1))
                {
                    Lblmsg.Text = "Please Enter Valid  Service Tax Reg. Validity date Formate !!";
                    return false;
                }
                if (!DateTime.TryParse(TxtSTTo.Value.Trim(), culture, DateTimeStyles.None, out dt1))
                {
                    Lblmsg.Text = "Please Enter Valid  Service Tax Reg. Validity  date Formate !!";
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
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            string userRole = Convert.ToString(Session["userrole"]);
            dt = new DataTable();
            dt = ObjpanTaxHosBAL.FillProviderPanTanNo(entitycode, userid, userRole,reqtype, txtSearch.Text);
            string Cachekey = "ProviderPanTanNo_" + Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GVFillProviderPan.DataSource = dt;
            GVFillProviderPan.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!!";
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

    private void FillAuditTrail(out LABSYNC_ENTITIESBO TempObjLabEntitBO, out PayerTaxExemptBO TempObjPayertaxBO)
    {

        try
        {
            string userid = Convert.ToString(Session["userid"]);
            TempObjLabEntitBO = new LABSYNC_ENTITIESBO();
            TempObjPayertaxBO = new PayerTaxExemptBO();

            TempObjPayertaxBO.PayerCode = Convert.ToString(Session["entitycode"]);
            TempObjPayertaxBO.ProviderCode = GVFillProviderPan.SelectedDataKey.Values[0].ToString().Trim(); 
            if (GVFillProviderPan.SelectedRow.Cells[1].Text.Replace("&nbsp;", "") != "")
                TempObjLabEntitBO.PanNo = GVFillProviderPan.SelectedRow.Cells[1].Text.Replace("&nbsp;", "").Trim();
            else
                TempObjLabEntitBO.PanNo = "";
            if (GVFillProviderPan.SelectedRow.Cells[2].Text.Replace("&nbsp;", "") != "")
                TempObjLabEntitBO.Tanno = GVFillProviderPan.SelectedRow.Cells[2].Text.Replace("&nbsp;", "").Trim();
            else
                TempObjLabEntitBO.Tanno = "";
            if (GVFillProviderPan.SelectedRow.Cells[3].Text.Replace("&nbsp;", "") != "")
                TempObjLabEntitBO.TaxRegNo = GVFillProviderPan.SelectedRow.Cells[3].Text.Replace("&nbsp;", "").Trim();
            else
                TempObjLabEntitBO.TaxRegNo = "";
            if (GVFillProviderPan.SelectedRow.Cells[5].Text.Replace("&nbsp;", "") != "")
            {
                TempObjPayertaxBO.TatExempt = GVFillProviderPan.SelectedRow.Cells[5].Text.Replace("&nbsp;", "").Trim();
            }
            else
                TempObjPayertaxBO.TatExempt = "N";

            string tds = GVFillProviderPan.SelectedRow.Cells[6].Text.Replace("&nbsp;", "").Trim();
            if ((tds != "") && (tds.Length >0))
                TempObjPayertaxBO.TdsPersent = Convert.ToDouble(tds);
            else
                TempObjPayertaxBO.TdsPersent = 0;
            TempObjPayertaxBO.FromDate = GVFillProviderPan.SelectedDataKey.Values[3].ToString().Trim().Replace("&nbsp;", "").Trim();
            TempObjPayertaxBO.Todate = GVFillProviderPan.SelectedDataKey.Values[4].ToString().Trim().Replace("&nbsp;", "").Trim();
            TempObjLabEntitBO.RegNoFrom = GVFillProviderPan.SelectedDataKey.Values[5].ToString().Trim().Replace("&nbsp;", "").Trim();
            TempObjLabEntitBO.RegNoTo = GVFillProviderPan.SelectedDataKey.Values[6].ToString().Trim().Replace("&nbsp;", "").Trim();
            TempObjPayertaxBO.TaxExemptreason = GVFillProviderPan.SelectedRow.Cells[8].Text.Replace("&nbsp;", "").Trim();
            string exemptlimit = GVFillProviderPan.SelectedDataKey.Values[7].ToString().Trim();
            if ((exemptlimit != "") && (exemptlimit.Length >0))
                TempObjPayertaxBO.ExemptLimit = Convert.ToDouble(exemptlimit);
            else
                TempObjPayertaxBO.ExemptLimit = 0;

            string zoneGroupId = GVFillProviderPan.SelectedDataKey.Values[8].ToString().Replace("&nbsp;", "").Trim();
            if ((zoneGroupId.Length > 3) && ( Convert.ToString(zoneGroupId) !=""))
                TempObjPayertaxBO.ZoneGroupID = GVFillProviderPan.SelectedDataKey.Values[8].ToString().Trim().Replace("&nbsp;", "");
            else
                TempObjPayertaxBO.ZoneGroupID = "0";
            TempObjPayertaxBO.UpdatedBy = userid;
            if(ObjpanTaxHosBAL.getExemptedAmount(TempObjPayertaxBO.PayerCode, TempObjPayertaxBO.ProviderCode, TempObjPayertaxBO.ZoneGroupID, TempObjPayertaxBO.FromDate, TempObjPayertaxBO.Todate) > 0)
            TempObjPayertaxBO.ExemptedAmount = ObjpanTaxHosBAL.getExemptedAmount(TempObjPayertaxBO.PayerCode, TempObjPayertaxBO.ProviderCode, TempObjPayertaxBO.ZoneGroupID, TempObjPayertaxBO.FromDate, TempObjPayertaxBO.Todate);
            else
            TempObjPayertaxBO.ExemptedAmount =0;

        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string Cachekey = "";
        string strBody = "";
        try
        {
            Cachekey = "ProviderPanTanNo_" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();

            if (Cache[Cachekey] == null)
            {
                string reqtype = Request.QueryString["reqtype"] != null ? Convert.ToString(Request.QueryString["reqtype"]) : string.Empty;
                FillProviderPanTanNo(reqtype);
            }
            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("hospcode"))
                oDt.Columns.Remove("hospcode");
            if (oDt.Columns.Contains("regsdate"))
                oDt.Columns.Remove("regsdate");
            if (oDt.Columns.Contains("exmptduration"))
                oDt.Columns.Remove("exmptduration");
            if (oDt.Columns.Contains("compare"))
                oDt.Columns.Remove("compare");
            if (oDt.Columns.Contains("FLAGEXEMPT"))
                oDt.Columns.Remove("FLAGEXEMPT");
            if (oDt.Columns.Contains("ZoneGroupID"))
                oDt.Columns.Remove("ZoneGroupID");

            if (oDt.Columns.Contains("HOSPNAME"))
                oDt.Columns["HOSPNAME"].ColumnName = "Provider";
            if (oDt.Columns.Contains("panno"))
                oDt.Columns["panno"].ColumnName = "PAN";
            if (oDt.Columns.Contains("tanno"))
                oDt.Columns["tanno"].ColumnName = "TAN";
            if (oDt.Columns.Contains("REGNO_FROM"))
                oDt.Columns["REGNO_FROM"].ColumnName = "Service Tax Reg. Validity From";
            if (oDt.Columns.Contains("REGNO_TO"))
                oDt.Columns["REGNO_TO"].ColumnName = "Service Tax Reg. Validity To";
            if (oDt.Columns.Contains("taxregno"))
                oDt.Columns["taxregno"].ColumnName = "Service Tax Reg. No.";
            if (oDt.Columns.Contains("FROMDATE"))
                oDt.Columns["FROMDATE"].ColumnName = "Tax Exempt Period From";
            if (oDt.Columns.Contains("TODATE"))
                oDt.Columns["TODATE"].ColumnName = "Tax Exempt Period To";
            if (oDt.Columns.Contains("TAXEXEMPT"))
                oDt.Columns["TAXEXEMPT"].ColumnName = "Tax Exempt";
            if (oDt.Columns.Contains("TDSPERCENT"))
                oDt.Columns["TDSPERCENT"].ColumnName = "TDS %";
            if (oDt.Columns.Contains("TAXEXEMPTREASON"))
                oDt.Columns["TAXEXEMPTREASON"].ColumnName = "Tax Exempt Reason";
            if (oDt.Columns.Contains("ExemptLimit"))
                oDt.Columns["ExemptLimit"].ColumnName = "Tds Exemption Limit";
            if (oDt.Columns.Contains("tdsexemptbalamt"))
                oDt.Columns["tdsexemptbalamt"].ColumnName = "Tds Exemption Balance Amount";
            if (oDt.Columns.Contains("ZONEGROUPNAME"))
                oDt.Columns["ZONEGROUPNAME"].ColumnName = "Zone Group";
            if (oDt.Columns.Contains("Updatedby"))
                oDt.Columns["Updatedby"].ColumnName = "Updated By";
            if (oDt.Columns.Contains("updatedtime1"))
                oDt.Columns["updatedtime1"].ColumnName = "Updated Time";

            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ProviderPAN.xls");
            Response.Write(strBody);
            Response.End();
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
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
    #endregion

}
