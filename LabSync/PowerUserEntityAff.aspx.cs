using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Encrypt;
using System.Configuration;

public partial class LabSync_PowerUserEntityAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PowerUserEntityAffBAL ObjPUserAffBAL = new PowerUserEntityAffBAL();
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        fillPowerUserEntity();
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
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DDLEntitytype.SelectedIndex > 0)
            {
                FillEntityDetails();
            }
            else
            {
                Lblmsg.Text = "Please Select Power User - Entity Name";
                GridAff.DataSource = null;
                GridAff.DataBind();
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

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lb = (LinkButton)e.Row.Cells[2].Controls[0];
                    if (GridAff.DataKeys[e.Row.RowIndex].Values[0].ToString().Equals("0"))
                    {
                        lb.Text = "UnAffiliate";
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

    protected void GridAff_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitycode = GridAff.SelectedRow.Cells[1].Text;
        string affiliation = GridAff.SelectedDataKey.Values[0].ToString();
        string createdby = "";
        string msg = "";
        try
        {
            if (affiliation.Equals("0"))
            {
                createdby = "HSPRINT";
                msg = "Entity " + GridAff.SelectedRow.Cells[0].Text + " has been Un Affiliated from " + DDLEntitytype.SelectedItem.Text;
            }
            else
            {
                string entityrolecode = DDLEntitytype.SelectedValue;
                string[] RoleTypeCode = entityrolecode.Split('|');
                createdby = RoleTypeCode[2].Trim();
                msg = "Entity " + GridAff.SelectedRow.Cells[0].Text + " has been Affiliated to " + DDLEntitytype.SelectedItem.Text;
            }

            string entitytype = GridAff.SelectedDataKey.Values[1].ToString();
            ObjPUserAffBAL.AffiliatePUserAff(entitycode, createdby, entitytype);
            Lblmsg.Text = msg;
            FillEntityDetails();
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

    #region PRIVATE METHODS
    private void FillEntityDetails()
    {
        string entityrolecode = DDLEntitytype.SelectedValue;
        DataTable dt = new DataTable();
        try
        {
            string[] RoleTypeCode = entityrolecode.Split('|');
            string role = RoleTypeCode[0].Trim();
            string entitytype = RoleTypeCode[1].Trim();
            string entitycode = RoleTypeCode[2].Trim();
            dt = ObjPUserAffBAL.FillEntityDetails(role, entitycode);
            GridAff.DataSource = dt;
            GridAff.DataBind();

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item to Show.";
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

    private void fillPowerUserEntity()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPUserAffBAL.FillPowerUserEntity();
            DDLEntitytype.DataSource = dt;
            DDLEntitytype.DataTextField = Convert.ToString(dt.Columns["ENTITYROLE"]);
            DDLEntitytype.DataValueField = Convert.ToString(dt.Columns["ENTITYTYPECODE"]);
            DDLEntitytype.DataBind();

            DDLEntitytype.Items.Insert(0, "Select");
            DDLEntitytype.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

}
