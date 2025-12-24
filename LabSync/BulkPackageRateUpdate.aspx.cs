using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_BulkPackageRateUpdate : System.Web.UI.Page
{
    #region PRIVATE VARIABLES

    NewEntityBAL objNewEntityBAL = null;
    PackageBAL objPackageBAL = null;
    PPNClaimResetTrailBO objPPNClaimResetTrailBO = new PPNClaimResetTrailBO();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region PRIVATE METHODS

    private void FillPayerList()
    {
        DataTable EntitynameDT = null;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            EntitynameDT = new DataTable();
            if (Application["AllTPA"] == null)
            {
                Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
            }
            EntitynameDT = (DataTable)Application["AllTPA"];
            if (EntitynameDT != null)
            {
                if (EntitynameDT.Rows.Count > 0)
                {
                    ddlTPA.DataSource = EntitynameDT;
                    ddlTPA.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                    ddlTPA.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                    ddlTPA.DataBind();
                }
            }
            ddlTPA.Items.Insert(0, "Select Payer");
            ddlTPA.Items[0].Value = "0";
            string userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("Hospital"))
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (ddlTPA.Items.FindByValue(entitycode) != null)
                {
                    ddlTPA.ClearSelection();
                    ddlTPA.Items.FindByValue(entitycode).Selected = true;
                }
                ddlTPA.Enabled = false;
                FillPackageProcs();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (EntitynameDT != null) EntitynameDT.Dispose();
        }
    }

    private void FillPackageProcs()
    {
        string conquery = "";
        string query_main = "";
        DataTable dt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            dt = new DataTable();

            if (ddlTPA.SelectedIndex > 0)
            {
                string entitycode = ddlTPA.SelectedValue;
                dt = objPackageBAL.FillPackageProcs(entitycode);
                if (dt.Rows.Count > 1)
                {
                    ddlPackage.DataSource = dt;
                    ddlPackage.DataTextField = Convert.ToString(dt.Columns[1]);
                    ddlPackage.DataValueField = Convert.ToString(dt.Columns[0]);
                    ddlPackage.DataBind();
                }
                else
                {
                    ddlPackage.Items.Clear();
                }
            }
            else
            {
                ddlPackage.Items.Clear();
            }
            ddlPackage.Items.Insert(0, "Select Package");
            ddlPackage.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private bool FinalValidation()
    {
        double result = 0;
        if (ddlTPA.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Payer.";
            return false;
        }
        else if (ddlPackage.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Package.";
            return false;
        }
        else if (TxtExistRate.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter Existing Rate.";
            return false;
        }
        else if (TxtNewRate.Text.Trim().Length < 1)
        {
            Lblmsg.Text = "Please Enter New Rate.";
            return false;
        }
        else if (!Double.TryParse(TxtExistRate.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter Existing Rate in Number.";
            return false;
        }
        else if (!Double.TryParse(TxtNewRate.Text.Trim(), out result))
        {
            Lblmsg.Text = "Please Enter New Rate in Number.";
            return false;
        }
        else if (TxtNewRate.Text.Trim().Equals(TxtExistRate.Text.Trim()))
        {
            Lblmsg.Text = "Existing Rate and New Rate should not be same.";
            return false;
        }
        else
        {
            string entitycode = ddlTPA.SelectedValue;
            string procedurecode = ddlPackage.SelectedValue;
            objPackageBAL = new PackageBAL();
            result = 0;
            result = objPackageBAL.GetPackageProviderCount(procedurecode, entitycode, TxtExistRate.Text.Trim());
            if (result > 0)
            {
                ViewState["UpdateCount"] = result;
                return true;
            }

            else
            {
                Lblmsg.Text = "There is No Provider having Existing Rate " + TxtExistRate.Text.Trim() + " for Procedure '" + ddlPackage.SelectedItem.Text + "'.";
                return false;
            }
        }
    }
    #endregion

    #region EVENT FUNCTIONS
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
                if (!IsPostBack)
                {
                    TxtExistRate.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                    TxtNewRate.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    bool flag = true;
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {

                    }
                    else if (userRole.Contains("Hospital Power User"))
                    {

                    }
                    else
                    {
                        flag = false;
                        Response.Redirect(logoutUrl);
                    }
                    if (flag)
                    {
                        FillPayerList();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                string entitycode = ddlTPA.SelectedValue;
                string procedurecode = ddlPackage.SelectedValue;
                string packagename = ddlPackage.SelectedItem.Text;
                string packagecode = "";

                if (packagename.Contains(":"))
                {
                    packagecode = packagename.Substring(0, packagename.IndexOf(":")).Trim();
                }

                string refno = packagecode + ":" + TxtExistRate.Text.Trim() + "-" + TxtNewRate.Text.Trim() + "[" + Convert.ToString(ViewState["UpdateCount"]) + "]";
                if (refno.Length > 30)
                {
                    refno = refno.Substring(0, 30);
                }

                objPPNClaimResetTrailBO.RefNo = refno;
                objPPNClaimResetTrailBO.EntityCode = Convert.ToString(Session["entitycode"]);
                objPPNClaimResetTrailBO.EntityName = Convert.ToString(Session["entityname"]);
                objPPNClaimResetTrailBO.UserId = Convert.ToString(Session["userid"]);
                objPPNClaimResetTrailBO.UserName = Convert.ToString(Session["username"]);
                objPPNClaimResetTrailBO.UserRole = Convert.ToString(Session["userrole"]);
                objPPNClaimResetTrailBO.ResetType = "PACKAGE RATE";
                objPackageBAL = new PackageBAL();
                objPackageBAL.SaveUpdatePackageRate(objPPNClaimResetTrailBO, ddlPackage.SelectedValue, TxtNewRate.Text.Trim(), ddlTPA.SelectedValue, TxtExistRate.Text.Trim());
                Lblmsg.Text = Convert.ToString(ViewState["UpdateCount"]) + " Provider's Package Rate for Procedure '" + packagename + "' has been Updated from Existing Rate " + TxtExistRate.Text.Trim() + " to New Rate " + TxtNewRate.Text.Trim();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void ddlTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillPackageProcs();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',300);", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    #endregion
}
