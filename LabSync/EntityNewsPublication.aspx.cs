using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;

public partial class LabSync_EntityNewsPublication : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    UserNewsPublishBAL objUserNewsPublishBAL = null;
    UserNewsPublishBO objUserNewsPublishBO = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decnewsid = null;
    
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string news_id = "";
        string publishingTo = "";
        string affiliation = "";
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
                if (Request.QueryString["newsid"] != null)
                {
                    decnewsid = QueryStringModule.DecryptParam("newsid", Request.QueryString["newsid"]);
                }

                CultureInfo culture = new CultureInfo("ru-RU");
                objUserNewsPublishBAL = new UserNewsPublishBAL();
                news_id = Convert.ToString(decnewsid);
                DataTable dt = new DataTable();
                dt = objUserNewsPublishBAL.GetPublishingToAndStartDate(news_id);
                DateTime currentdate = Convert.ToDateTime(System.DateTime.Now.ToString());
                DateTime startdate = Convert.ToDateTime(dt.Rows[0]["STARTDATE"].ToString(), culture);
                if (currentdate > startdate)
                {
                    string strDate = startdate.ToShortDateString();
                    string currDate = currentdate.ToShortDateString();
                    if (strDate == currDate)
                    {
                        btnSave.Visible = true;
                    }
                    else
                    {
                        btnSave.Visible = false;
                    }
                }
                if (!IsPostBack)
                {
                    string tpaRole = "";
                    string hospRole = "";
                    news_id = Convert.ToString(decnewsid);
                    publishingTo = objUserNewsPublishBAL.GetPublishingTo(news_id);
                    GetTPARoles("T");
                    GetHospitalRoles("H");
                    if (publishingTo.Equals("Hospital|TPA"))
                    {
                        BindCheckToHospitalGrid(news_id, publishingTo);
                        BindCheckToTpaGrid(news_id, publishingTo);
                    }
                    else if (publishingTo.Equals("Hospital"))
                    {
                        BindCheckToHospitalGrid(news_id, publishingTo);
                    }
                    else if (publishingTo.Equals("TPA"))
                    {
                        BindCheckToTpaGrid(news_id, publishingTo);
                    }
                }
                if (publishingTo.Equals("Hospital"))
                {
                    GV_TpaRole.Visible = false;
                }
                else if (publishingTo.Equals("TPA"))
                {
                    GV_HospitalRoles.Visible = false;
                }
                else if (publishingTo.Equals("Hospital|TPA"))
                {
                    GV_HospitalRoles.Visible = true;
                    GV_TpaRole.Visible = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        objUserNewsPublishBO = new UserNewsPublishBO();
        string tparole = "";
        string mergetparole = "";
        string hospitalrole = "";
        string mergehospitalrole = "";
        string entity_type = "";
        string strPublicatnTo = "";
        string news_id = "";
        string publishingTo = "";
        string published_type = "";
        DataTable dtTable = null;
        try
        {
            news_id = Convert.ToString(decnewsid);
            publishingTo = objUserNewsPublishBAL.GetPublishingTo(news_id);
            if (publishingTo.Equals("Hospital"))
            {
                published_type = "Hospital";
                SubmitNewsRole(GV_HospitalRoles, news_id, published_type);
            }
            else if (publishingTo.Equals("TPA"))
            {
                
                published_type = "TPA";
                SubmitNewsRole(GV_TpaRole, news_id, published_type);
               
            }
            else if (publishingTo.Equals("Hospital|TPA"))
            {
                published_type = "Hospital";
                SubmitNewsRole(GV_HospitalRoles, news_id, published_type);
                published_type = "TPA";
                SubmitNewsRole(GV_TpaRole, news_id, published_type);
                
            }
            lblMessage.Text = "News published successfully !!!";
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objUserNewsPublishBAL = null;
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void BindCheckToTpaGrid(string news_id, string publishingto)
    {
        string tpaaffiliation = "";
        string hospitalaffiliation = "";
        string gridtparole = "";
        int i = 0;
        string strRole = "";
        string published_type = "";
        try
        {
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            published_type = "TPA";
            tpaaffiliation = objUserNewsPublishBAL.GetAffiliationRoles(news_id, published_type);
            string[] affiliation = tpaaffiliation.ToString().Split(("|").ToCharArray());
            for (i = 0; i < affiliation.Length; i++)
            {
                gridtparole = affiliation[i].ToString();
                foreach (GridViewRow row in GV_TpaRole.Rows)
                {
                    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect1");
                    strRole = row.Cells[1].Text.Trim();
                    if (strRole == gridtparole)
                    {
                        chk.Checked = true;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    private void BindCheckToHospitalGrid(string newsid, string publishingto)
    {
        string hospitalaffiliation = "";
        string grihospitalrole = "";
        string tpaaffiliation = "";
        int i = 0;
        string strRole = "";
        string published_type = "";
        try
        {
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            published_type = "Hospital";
            hospitalaffiliation = objUserNewsPublishBAL.GetAffiliationRoles(newsid, published_type);
            string[] affiliation = hospitalaffiliation.ToString().Split(("|").ToCharArray());
            for (i = 0; i < affiliation.Length; i++)
            {
                grihospitalrole = affiliation[i].ToString();
                foreach (GridViewRow row in GV_HospitalRoles.Rows)
                {
                    CheckBox chk = (CheckBox)row.Cells[0].FindControl("chkSelect1");
                    strRole = row.Cells[1].Text.Trim();
                    if (strRole == grihospitalrole)
                    {
                        chk.Checked = true;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    private void GetTPARoles(string ENTITYTYPE)
    {
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishBAL.GetTPARoles(ENTITYTYPE);
            GV_TpaRole.DataSource = dt;
            GV_TpaRole.DataBind();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objUserNewsPublishBAL = null;
        }
    }

    private void GetHospitalRoles(string ENTITYTYPE)
    {
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objUserNewsPublishBAL.GetHospitalRoles(ENTITYTYPE);
            GV_HospitalRoles.DataSource = dt;
            GV_HospitalRoles.DataBind();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            objUserNewsPublishBAL = null;
        }
    }

    private void SubmitNewsRole(GridView gdv, string newsId, string publishing_type)
    {
        try
        {
            DataTable dtNewsRole = new DataTable();
            dtNewsRole.Columns.Add("IsChecked");
            dtNewsRole.Columns.Add("Role");
            foreach (GridViewRow gRow in gdv.Rows)
            {
                CheckBox chkRole = (CheckBox)gRow.Cells[0].FindControl("chkSelect1");
                DataRow dr = dtNewsRole.NewRow();
                if (chkRole.Checked == true)
                {
                    dr["IsChecked"] = 1;
                    dr["Role"] = gRow.Cells[1].Text.Trim().ToString();
                }
                else
                {
                    dr["IsChecked"] = 0;
                    dr["Role"] = gRow.Cells[1].Text.Trim().ToString();
                }
                dtNewsRole.Rows.Add(dr);
            }
            objUserNewsPublishBAL.SaveUserRoles(newsId, publishing_type, dtNewsRole);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #endregion
}

