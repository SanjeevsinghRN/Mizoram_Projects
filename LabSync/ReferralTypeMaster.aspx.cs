using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ReferralTypeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
    NewEntityBAL EntityBAL = null;
    int CacheExp = 5;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHOD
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ReferralTypeMaster";
                GVReferralType.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    EntityBAL = new NewEntityBAL();
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        DataTable EntitynameDT = new DataTable();
                        if (Application["AllTPA"] == null)
                        {
                            Application["AllTPA"] = EntityBAL.GetALLTPA();
                        }
                        EntitynameDT = (DataTable)Application["AllTPA"];
                        if (EntitynameDT != null)
                        {
                            if (EntitynameDT.Rows.Count > 0)
                            {
                                ddlEntity.DataSource = EntitynameDT;
                                ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                                ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                                ddlEntity.DataBind();
                            }
                        }
                        ddlEntity.Items.Insert(0, "Select");
                        ddlEntity.Items[0].Value = "0";
                        FillReferralTypeDetails();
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
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void GVReferralType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            txtReferralType.Text = GVReferralType.SelectedRow.Cells[0].Text.Replace("&alt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            txtReferralType.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string ReferralTypeId = "";
        //string EntityCode = Convert.ToString(Session["entitycode"]);
        string EntityCode = ddlEntity.SelectedValue.ToString();
        try
        {
            string EntryBy = Convert.ToString(Session["userid"]);
            if (FinalValidation())
            {
                string ReferralType = txtReferralType.Text.Trim().ToUpper();
                string BtnText = BtnSaveUpdate.Text;
                bool ifExist = CheckIfExist(ReferralType);
                if (ifExist)
                {
                    Lblmsg.Text = "Referral Type " + txtReferralType.Text + " Already Exists.";
                    txtReferralType.Text = "";
                    BtnSaveUpdate.Text = "Save";
                }
                else
                {
                    objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
                    if (BtnText.Equals("Save"))
                    {
                        objReferralTypeMasterBAL.SaveUpdateItem(BtnText, ReferralTypeId, ReferralType, EntryBy, EntityCode);
                    }
                    else
                    {
                        ReferralTypeId = GVReferralType.SelectedDataKey.Values[0].ToString();
                        objReferralTypeMasterBAL.SaveUpdateItem(BtnText, ReferralTypeId, ReferralType, EntryBy, EntityCode);
                    }
                    string cachekey = "HCReferralTypeMaster_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        Cache.Remove(cachekey);
                    }
                    Lblmsg.Text = "Referral Type " + txtReferralType.Text +" "+BtnSaveUpdate.Text + "d.";
                    BtnSaveUpdate.Text = "Save";
                }
            }
            FillReferralTypeDetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            txtReferralType.Text = "";
            if (objReferralTypeMasterBAL != null) { objReferralTypeMasterBAL = null; }
        }
    }

    protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = ddlEntity.SelectedValue.ToString();
            string Cachekey = "HCReferralTypeMaster_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }

            FillReferralTypeDetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillReferralTypeDetails()
    {
        objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
        //string entitycode = Convert.ToString(Session["entitycode"]);
        string entitycode=ddlEntity.SelectedValue.ToString();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string cachekey = "HCReferralTypeMaster_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objReferralTypeMasterBAL.FillReferralTypeDetails(entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    public bool FinalValidation()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (ddlEntity.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entitytype.";
            return false;
        }
        else if (txtReferralType.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please EnterReferral Type.";
            return false;
        }
        else if (txtReferralType.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferralType.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Referral Type.";
            return false;
        }
        return true;
    }

    private bool CheckIfExist(string ReferralType)
    {
        bool isValid = false;
        //string entitycode = Convert.ToString(Session["entitycode"]);
        string entitycode = ddlEntity.SelectedItem.Value;
        objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
        try
        {
            isValid = objReferralTypeMasterBAL.CheckIfExists(entitycode, ReferralType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isValid;
    }
    #endregion

}
