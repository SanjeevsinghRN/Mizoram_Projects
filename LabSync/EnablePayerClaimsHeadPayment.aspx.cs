using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_EnablePayerValidatorRole : System.Web.UI.Page

{
    #region PRIVATE  FIELEDS
    EnablePayerClaimsHeadPaymentBAL BAL = null;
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
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        display();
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
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Object ob = DataBinder.Eval(e.Row.DataItem, "VSTATUS");
                string status = ob.ToString();
                LinkButton link1 = (LinkButton)e.Row.Cells[3].Controls[0];
                if (status.Equals("N"))
                {
                    link1.Text = "Enable";
                }
                else
                {
                    link1.Text = "Disable";
                }
            }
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

    protected void GridAff_SelectedIndexChanged(object sender, EventArgs e)
    {
        Label lstatus = (Label)GridAff.SelectedRow.FindControl("Lblstatus");
        string entitycode = GridAff.SelectedRow.Cells[1].Text.Trim();
        string entityname = GridAff.SelectedRow.Cells[0].Text.Trim();
        string message = "";
        string flag = "";
        try
        {
            BAL = new EnablePayerClaimsHeadPaymentBAL();
            if (lstatus.Text.Equals("Y"))
            {
                flag = "N";
                BAL.UpdateInsertEnablePayerClaimsHeadPay(entitycode, entityname, flag);
                message = "Claims Head Role has been Disabled for " + entityname;

            }
            else if (lstatus.Text.Equals("N"))
            {
                flag = "Y";
                BAL.UpdateInsertEnablePayerClaimsHeadPay(entitycode, entityname, flag);
                message = "Claims Head Role has been Enabled for " + entityname;
            }
            else
            {
                BAL.UpdateInsertEnablePayerClaimsHeadPay(entitycode, entityname, flag);
                message = "Claims Head Role has been Enabled for " + entityname;
            }

            Lblmsg.Text = message;
            new EnablePayerClaimsHeadPaymentBAL().ClaimsheadroleEnable_Entity(entitycode);
            display();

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
    private void display()
    {
        DataTable dt = null;
        try
        {
            BAL = new EnablePayerClaimsHeadPaymentBAL();
            dt = BAL.display();
            GridAff.DataSource = dt;
            GridAff.DataBind();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}
