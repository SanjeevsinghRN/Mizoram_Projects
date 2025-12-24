using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_AutoMisEmailAffilation : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    AutoEmailMisAffBAL objAutoEmailMisAffBAL = null;
    AutoEmailAffBO objAutoEmailAffBO = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                //TxtMailId1.Text = "onlineremedinet@remedinet.com";
                //TxtMailId2.Text = "onlineremedinet@remedinet.com";

                //TxtMailId1.Attributes.Add("onfocus", "clearText('TxtMailId1')");
                // TxtMailId1.Attributes.Add("onblur", "resetText('TxtMailId1')");
                // TxtMailId2.Attributes.Add("onfocus", "clearText('TxtMailId2')");
                // TxtMailId2.Attributes.Add("onblur", "resetText('TxtMailId2')"); 
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "AutoMisEmailAff";
                GVItem.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    FillGridView();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem. "+ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnItemUpdate_click(object sender, EventArgs e)
    {
        objAutoEmailAffBO=new AutoEmailAffBO();
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        string entitycode=Convert.ToString(Session["entitycode"]);
        string userid=Convert.ToString(Session["userid"]);
        string Type = "";
        string entityname=txtPayerName.Text.Trim();
        string Schemename=TxtPayerScheme.Text.Trim();
        string RowID="";
        try
        {
            if (Finalfieldvalidation())
            {
                if(BtnItemUpdate.Text.Equals("Update"))
                {
                 RowID=Convert.ToString(ViewState["RowId"]);
                }
                string reportType = ddlReportType.SelectedIndex > 0 ? ddlReportType.SelectedItem.Text : string.Empty;
                objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
                if (!objAutoEmailMisAffBAL.AutoEmailaffDataExist(HidPayerCode.Value.Trim(), hidpayerscheme.Value.Trim(), RowID, BtnItemUpdate.Text, reportType))
                {
                    objAutoEmailAffBO.PayerCode = HidPayerCode.Value.Trim();
                    objAutoEmailAffBO.SchemeCode = hidpayerscheme.Value.Trim();
                    objAutoEmailAffBO.UiicEmail = TxtUiicEmails.Text.Trim();
                    objAutoEmailAffBO.GovEmail = TxtGovemails.Text.Trim();
                    objAutoEmailAffBO.UpdatedBy = userid.Trim();
                    objAutoEmailAffBO.FromEmail = TxtMailId1.Text.Trim();
                    objAutoEmailAffBO.ToEmail = TxtMailId2.Text.Trim();
                    if (ChkEnable.Checked)
                    {
                        objAutoEmailAffBO.AutoEmail = true;
                    }
                    else
                    {
                        objAutoEmailAffBO.AutoEmail = false;
                    }
                    objAutoEmailAffBO.ReportType = reportType;
                    Type = BtnItemUpdate.Text.Trim();                    
                    objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();//need to creat once ...
                    objAutoEmailMisAffBAL.SaveUpdateAutoEmailInfo(objAutoEmailAffBO, Type, RowID);
                    Lblmsg.Text = "Auto Mis Email Information " + Type + "d For Entity Name :" + entityname + " and Scheme :" + Schemename;
                    objAutoEmailMisAffBAL.FillGridView();
                    BtnItemUpdate.Text = "Save";
                    FillGridView();
                    Clearfields();
                }
                else
                {
                    Lblmsg.Text = "Auto Mis Email Information For Entity Name :" + entityname + " and Scheme :" + Schemename +" Already Exist";
                }
            }
        }
        catch(HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnCancel_click(object sender, EventArgs e)
    {
        try
        {
            Clearfields();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GVItem_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            BtnItemUpdate.Text = "Update";
            HidPayerCode.Value = GVItem.SelectedDataKey.Values["payercode"].ToString();
            hidpayerscheme.Value = GVItem.SelectedDataKey.Values["shemecode"].ToString();
            ViewState["RowId"] = GVItem.SelectedDataKey.Values["AUTO_MIS_EMAIL_ID"].ToString();
            txtPayerName.Text = GVItem.SelectedRow.Cells[0].Text.Trim();
            TxtPayerScheme.Text = GVItem.SelectedRow.Cells[1].Text.Trim();
            TxtMailId1.Text = GVItem.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "");
            TxtMailId2.Text = GVItem.SelectedRow.Cells[3].Text.Trim().Replace("&nbsp;", "");
            TxtGovemails.Text = GVItem.SelectedRow.Cells[4].Text.Trim();
            TxtUiicEmails.Text = GVItem.SelectedRow.Cells[5].Text.Trim();
            if(GVItem.SelectedRow.Cells[6].Text.Trim().Equals("YES"))
            {
                ChkEnable.Checked = true;
            }
            else
            {
                ChkEnable.Checked = false;
            }
            if (ddlReportType.Items.FindByText(GVItem.SelectedRow.Cells[9].Text.Trim()) != null)
            {
                ddlReportType.ClearSelection();
                ddlReportType.Items.FindByText(GVItem.SelectedRow.Cells[9].Text.Trim()).Selected = true;
            }
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GVItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "AutoMisEmailAffilictionCache";
            if (Cache[Cachekey] == null)
            {
                objAutoEmailMisAffBAL.FillGridView();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GVItem.PageIndex = e.NewPageIndex;
            //GVItem.DataSource = dt;
           // GVItem.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillGridView()
    {
        DataTable dt = null;
        objAutoEmailMisAffBAL=new AutoEmailMisAffBAL();
        try
        {
             string cachekay = "AutoMisEmailAffilictionCache";
             if (Cache[cachekay] == null)
             {
                 objAutoEmailMisAffBAL.FillGridView();
             }
             dt = (DataTable)Cache[cachekay];
             if (dt.Rows.Count < 1)
             {
                 Lblmsg.Text = "There Is Not Item To show.";
             }
        }
        finally
        {
            objAutoEmailMisAffBAL = null;
        }
    }

    public bool validatetpaname()
    {
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        string strtpa = txtPayerName.Text;
        bool tpa = false;
        try
        {
            tpa = objAutoEmailMisAffBAL.validatetpaname(strtpa);
        }
        finally
        {
            objAutoEmailMisAffBAL = null;
        } 
        return tpa;
    }

    public bool validatetpanameScheme()
    {
        objAutoEmailMisAffBAL = new AutoEmailMisAffBAL();
        string strtpa = TxtPayerScheme.Text;
        bool tpa = false;
        try
        {
            tpa = objAutoEmailMisAffBAL.validatetpanameScheme(strtpa);
        }
        finally
        {
            objAutoEmailMisAffBAL = null;
        }
        return tpa;
    }

    private bool Finalfieldvalidation()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (txtPayerName.Text.Length < 3)
        {
            Lblmsg.Text="Please Enter Entity Name.";
            return false ;
        }
        else if (!validatetpaname())
        {
            Lblmsg.Text="Please Enter Valid Entity Name.";
            return false ;
        }
        else if (txtPayerName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPayerName.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Entity Name.";
            return false;
        }
        else if(TxtPayerScheme.Text.Length<3)
        {
            Lblmsg.Text = "Please Enter Valid Scheme Name.";
            return false;
        }
        else if (!validatetpanameScheme())
        {
            Lblmsg.Text = "Please Enter Valid Scheme Name.";
            return false;
        }
        else if (TxtPayerScheme.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPayerScheme.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Scheme Name.";
            return false;
        }
        if (TxtMailId1.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtMailId1.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid From Email Id .";
            return false;
        }
        if (TxtMailId2.Text.Trim().Length > 0 && !objHelperBAL.IsEmail(TxtMailId2.Text.Trim()))
        {
            Lblmsg.Text = "Please Enter Valid To Email Id .";
            return false;
        }
        else if(TxtGovemails.Text.Length<3)
        {
            Lblmsg.Text = "Please Enter Goverment Emails.";
            return false;
        }
        else if (TxtGovemails.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtGovemails.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Goverment Emails.";
            return false;
        }
        else if(TxtUiicEmails.Text.Length<3)
        {
            Lblmsg.Text = "Please Enter Uiic Emails.";
            return false;
        }
        else if (TxtUiicEmails.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtUiicEmails.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Uiic Emails.";
            return false;
        }
        else if (ddlReportType.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Selecct Report Type.";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void Clearfields()
    {
        txtPayerName.Text = "";
        TxtPayerScheme.Text = "";
        TxtMailId1.Text = "";
        TxtMailId2.Text = "";
        TxtGovemails.Text = "";
        TxtUiicEmails.Text = "";
        ChkEnable.Checked = false;
        BtnItemUpdate.Text = "Save";
        HidPayerCode.Value = "";
        hidpayerscheme.Value = "";
        ddlReportType.SelectedIndex = 0;
    }
    #endregion
}
