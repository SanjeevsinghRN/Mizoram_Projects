using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ControlIDMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double cacheExp = 5;
    ControlIDMasterBAL ObjControlBAL = new ControlIDMasterBAL();
    MASTER_WEBFORMBO objWebFromBO = new MASTER_WEBFORMBO();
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ControlIDMaster";
                GVControl.DataSourceID = "ObjectDataSource1";

                LblCategory.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        FillGrid();
                        FillWebForm();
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
            LblCategory.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be an Exception.";
        }

    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {
        bool emailSend = false;
        DataTable dt = null;
        try
        {
            if (FinalValidation())
            {

                objWebFromBO.ControlRolId = TxtControlID.Text.Trim();
                objWebFromBO.ControlType = DdlControlType.SelectedItem.Text;
                objWebFromBO.WebControlId = DdlWebform.SelectedItem.Value;
                objWebFromBO.DefaultControlValue = Txtdefault.Text.Trim();
                string BtnTxt = BtnUpdate.Text.Trim();
                string userid = Convert.ToString(Session["userid"]);
                string ViewId = Convert.ToString(ViewState["ConID"]);
                string CacheKey = "HSPPN_WebControlIds";
                if (Cache[CacheKey] == null)
                {
                    ObjControlBAL.CreateControlIdCache();
                }
                dt = (DataTable)Cache[CacheKey];
                if (ExistsData(dt, objWebFromBO))
                {
                    ObjControlBAL.InsertUpdateContrilId(BtnTxt, objWebFromBO, userid, ViewId);
                    emailSend = true;
                    LblCategory.Text = "Web Control ID " + objWebFromBO.ControlRolId + " has been " + BtnTxt + "d.";
                    if (emailSend)
                    {
                        ObjControlBAL.CreateControlIdCache();
                        string CacheKey1 = "HSPPN_RoleBasedAuthorization";
                        Cache.Remove(CacheKey1);
                        BtnUpdate.Text = "Save";
                        FillGrid();
                        ClearControls();
                    }
                }
                else
                {
                    LblCategory.Text = "Control ID " + objWebFromBO.ControlRolId + " Already Exists.";
                }
            }
        }
        catch (HttpException ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void GVControl_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string CacheKey = "HSPPN_WebControlIds";

            if (Cache[CacheKey] == null)
            {
                ObjControlBAL.CreateControlIdCache();
            }

            DataTable dt = (DataTable)Cache[CacheKey];
            //GVControl.DataSource = dt;
            GVControl.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be an Exception.";
        }
        //GVControl.DataBind();
    }

    protected void GVControl_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TxtControlID.Text = GVControl.SelectedRow.Cells[0].Text.Replace("&nbsp;", "");
            Txtdefault.Text = GVControl.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            if (DdlControlType.Items.FindByText(Convert.ToString(GVControl.SelectedRow.Cells[1].Text.Replace("&nbsp;", ""))) != null)
            {
                DdlControlType.ClearSelection();
                DdlControlType.Items.FindByText(Convert.ToString(GVControl.SelectedRow.Cells[1].Text.Replace("&nbsp;", ""))).Selected = true;
            }
            if (DdlWebform.Items.FindByValue(Convert.ToString(GVControl.SelectedDataKey.Values[1])) != null)
            {
                DdlWebform.ClearSelection();
                DdlWebform.Items.FindByValue(Convert.ToString(GVControl.SelectedDataKey.Values[1])).Selected = true;
            }
            ViewState["ConID"] = GVControl.SelectedDataKey.Values[0];
            BtnUpdate.Text = "Update";
            hidSave.Value = "Update";
        }
        catch (HttpException ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblCategory.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillWebForm()
    {
        DataTable dt = null;
        try
        {

            string CacheKey = "HSPPN_WebForms";
            if (Cache[CacheKey] == null)
            {
                ObjControlBAL.CreateWebFormsCache();
            }
            dt = (DataTable)Cache[CacheKey];

            if (dt.Rows.Count > 0)
            {
                DdlWebform.DataSource = dt;
                DdlWebform.DataValueField = Convert.ToString(dt.Columns["FORMID"]);
                DdlWebform.DataTextField = Convert.ToString(dt.Columns["FORMNAME"]);
                DdlWebform.DataBind();
            }
            DdlWebform.Items.Insert(0, "Select WebForm");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void FillGrid()
    {
        string CacheKey = "HSPPN_WebControlIds";

        if (Cache[CacheKey] == null)
        {
            ObjControlBAL.CreateControlIdCache();
        }
        DataTable dt = (DataTable)Cache[CacheKey];
        if (dt.Rows.Count < 1)
        {
            LblCategory.Text = "There Is No Item To Show.";
        }
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (TxtControlID.Text.Trim().Length < 2)
        {
            LblCategory.Text = "Please Enter Control Id.";
            return false;
        }
        else if (TxtControlID.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtControlID.Text.Trim()))
        {
            LblCategory.Text = specialCharError + " in Control Id.";
            return false;
        }
        else if (DdlWebform.SelectedIndex < 1)
        {
            LblCategory.Text = "Please Select Web Form.";
            return false;
        }
        else if (Txtdefault.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Txtdefault.Text.Trim()))
        {
            LblCategory.Text = specialCharError + " in Control Default Value.";
            return false;
        }
        else
        {
            return true;
        }
    }

    private void ClearControls()
    {
        TxtControlID.Text = "";
        DdlControlType.SelectedValue = "B-H";
        DdlWebform.ClearSelection();
    }

    private bool ExistsData(DataTable dt, MASTER_WEBFORMBO objWebFromBO)
    {
        bool valid = true;
        try
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ConID = Convert.ToString(dt.Rows[i].ItemArray.GetValue(2)).ToLower();
                string ConType = Convert.ToString(dt.Rows[i].ItemArray.GetValue(3));
                string WebID = Convert.ToString(dt.Rows[i].ItemArray.GetValue(4));

                if (BtnUpdate.Text.Equals("Update"))
                {
                    if (ConID.Equals(objWebFromBO.ControlRolId.ToLower()) && WebID.Equals(objWebFromBO.WebControlId) && (!Convert.ToString(dt.Rows[i].ItemArray.GetValue(1)).Equals(Convert.ToString(ViewState["ConID"]))))
                    {
                        valid = false;
                        break;
                    }
                }
                else
                {
                    if (ConID.Equals(objWebFromBO.ControlRolId.ToLower()) && WebID.Equals(objWebFromBO.WebControlId))
                    {
                        valid = false;
                        break;
                    }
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
        return valid;
    }
    #endregion
}