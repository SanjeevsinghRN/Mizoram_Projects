using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_EnablePayerValidatorRole : System.Web.UI.Page
{
    #region PRIVTE FIELDS
    EnablePayerValidatorRoleBAL BAL=null;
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
                LinkButton link2 = (LinkButton)e.Row.FindControl("Lblbillstatus");
                LinkButton link3 = (LinkButton)e.Row.FindControl("LblUserZoneAffiliation");
                Label lblbillstatus = e.Row.FindControl("Lblstatus1") as Label;
                Label lblUserZonestatus = e.Row.FindControl("Lblstatus2") as Label;
                string billstatus = lblbillstatus.Text;
                string UserZonestatus = lblUserZonestatus.Text;
                link2.CommandArgument = e.Row.RowIndex.ToString();
                link3.CommandArgument = e.Row.RowIndex.ToString();
                if (status.Equals("N"))
                {
                    link1.Text = "Enable";
                }
                else
                {
                    link1.Text = "Disable";
                }

                if (billstatus.Equals("N"))
                {
                    link2.Text = "Enable";
                }
                else
                {
                    link2.Text = "Disable";
                }

                if (UserZonestatus.Equals("N"))
                {
                    link3.Text = "Enable";
                }
                else
                {
                    link3.Text = "Disable";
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
        string flag="";
        try
        {
            BAL=new EnablePayerValidatorRoleBAL();
            if (lstatus.Text.Equals("Y"))
            { 
                flag = "N";
                BAL.UpdateInsertEnablePayerRole(entitycode,entityname,flag);
                message = "Validator Role has been Disabled for " + entityname;
               
            }
            else if (lstatus.Text.Equals("N"))
            {   
                flag = "Y";
                BAL.UpdateInsertEnablePayerRole(entitycode,entityname,flag);
                message = "Validator Role has been Enabled for " + entityname;
            }
            else
            { 
                BAL.UpdateInsertEnablePayerRole(entitycode,entityname,flag);
                message = "Validator Role has been Enabled for " + entityname;
            }

              Lblmsg.Text = message;
              new EnablePayerValidatorRoleBAL().isvroleEnable_Entity(entitycode);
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

    protected void GridAff_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        BAL = new EnablePayerValidatorRoleBAL();
        string message = "";
        string flag = "";
        bool emailsend = false;
        int index = Convert.ToInt32(e.CommandArgument);
        string entitycode = GridAff.Rows[index].Cells[1].Text.Trim();
        string entityname = GridAff.Rows[index].Cells[0].Text.Trim();
        //LinkButton billstatus = (LinkButton)GridAff.Rows[index].FindControl("Lblstatus1");
        //LinkButton UserZonestatus = (LinkButton)GridAff.Rows[index].FindControl("Lblstatus2");
        Label billstatus = GridAff.Rows[index].FindControl("Lblstatus1") as Label;
        Label UserZonestatus = GridAff.Rows[index].FindControl("Lblstatus2") as Label;
        if (e.CommandName == "Bill_Enable")
        {
            if (billstatus.Text.Equals("Y"))
            {
                flag = "N";
                BAL.UpdateInsertBillEnable(entitycode, entityname, flag);
                message = "Claims Billing Validation Mandatory has been Disabled for  " + entityname;

            }
            else if (billstatus.Text.Equals("N"))
            {
                flag = "Y";
                BAL.UpdateInsertBillEnable(entitycode, entityname, flag);
                message = "Claims Billing Fields Mandatory has been Enabled for " + entityname;
            }
            else
            {
                BAL.UpdateInsertBillEnable(entitycode, entityname, flag);
                message = "Claims Billing Fields Mandatory has been Enabled for " + entityname;
            }

            Lblmsg.Text = message;
            new EnablePayerValidatorRoleBAL().isvroleEnable_Entity(entitycode);
           
        }

        if (e.CommandName == "UserZone_Enable")
        {
            if (UserZonestatus.Text.Equals("Y"))
            {
                flag = "N";
                BAL.UpdateInsertUserZoneEnable(entitycode, entityname, flag);
                message = "User Zone Affiliation has been Disabled for  " + entityname;

            }
            else if (UserZonestatus.Text.Equals("N"))
            {
                flag = "Y";
                BAL.UpdateInsertUserZoneEnable(entitycode, entityname, flag);
                message = "User Zone Affiliation  has been Enabled for " + entityname;
            }
            else
            {
                BAL.UpdateInsertUserZoneEnable(entitycode, entityname, flag);
                message = "User Zone Affiliation  has been Enabled for " + entityname;
            }

            Lblmsg.Text = message;
            new EnablePayerValidatorRoleBAL().isvroleEnable_Entity(entitycode);
        }
        display();
    }
    #endregion

    #region PRIVATE METHODS

    private void display()
    {
        try
        {
            BAL = new EnablePayerValidatorRoleBAL();
            DataTable dt = BAL.display();
            GridAff.DataSource = dt;
            GridAff.DataBind();
        }
        finally
        {
            if (BAL != null) BAL = null;
        }
    }

    #endregion
}
