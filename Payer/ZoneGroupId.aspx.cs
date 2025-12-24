using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class Payer_ZoneGroupId : System.Web.UI.Page
{
    #region PRIVATE FIELD
    ZoneGroupBAL objZoneGroupBAL = null;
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

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ZoneGroupDt";
                GridView1.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    string entitytype = Session["entitytype"].ToString();

                    if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                    {
                        ZoneGroupDetails();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        bool flag = false;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            string Zone = TxtZone.Text.Trim().ToUpper();
            if (Zone.Length >= 2)
            {
                string specialCharError = "";
                HelperBAL objHelperBAL = new HelperBAL();
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (Zone.Length > 0 && !objHelperBAL.checkSpecialChar(Zone))
                {
                    Lblmsg.Text = specialCharError + " in ZoneGroup.";
                    return;
                }

                bool isValid = CheckData(Zone);
                if (isValid)
                {
                    Lblmsg.Text = "ZoneGroup Already Exists.";
                }
                else
                {
                    if (BtnSave.Text == "Save")
                    {
                        objZoneGroupBAL.SaveZone("Insert", Zone, entitycode,userid,"");
                    }
                    else
                    {
                       string  ZoneGroupId= GridView1.SelectedDataKey.Values[0].ToString();
                        objZoneGroupBAL.SaveZone("Update", Zone, entitycode, userid, ZoneGroupId);
                    }
                    flag = true;
                    string Cachekey = entitycode + "ZoneGroupMaster";
                    if (Cache[Cachekey] != null)
                    {
                        Cache.Remove(Cachekey);
                    }
                    Lblmsg.Text = "ZoneGroup "+ TxtZone.Text+" has been " +BtnSave.Text+"d.";
                    BtnSave.Text = "Save";
                    ZoneGroupDetails();
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Valid ZoneGroup.";
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            TxtZone.Text = "";          
        }

    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {         
           TxtZone.Text=GridView1.SelectedRow.Cells[1].Text;
           BtnSave.Text = "Update";
        }
       
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
       
    }
    #endregion

    #region PRIVATE METHODS

    private bool CheckData(string txtValue)
    {
        bool isValid = false;
        for (int i = 0; i < GridView1.Rows.Count; i++)
        {
            if (GridView1.Rows[i].Cells[1].Text == txtValue)
            {
                isValid = true;
            }
        }
        return isValid;
    }

    private void ZoneGroupDetails()
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable dt = null;
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entityCode + "ZoneGroupMaster";
            if (Cache[Cachekey] == null)
            {
                objZoneGroupBAL.LoadZoneGroup(entityCode);
            }
            dt = (DataTable)Cache[Cachekey];
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            if (dt.Rows.Count < 0)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }

        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }
    #endregion
}
