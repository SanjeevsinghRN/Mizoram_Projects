using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;

public partial class LabSync_UsersMessagePublish : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    UserNewsPublishBAL objUserNewsPublishBAL = null;
    UserNewsPublishBO objUserNewsPublishBO = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            TxtNewsDuration.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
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
                ObjectDataSource1.TypeName = "UserMessagePublication";
                GV_Message.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    NewsGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team." + ex.Message;
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.Message;
        }
    }
    private bool FinalValidation()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();   
        string checkedhosptpa = "N";
        if (ddlMessage.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select News Type.";
            return false;            
        }
        if (ChboxNewsPublishTo.Items[0].Selected)
        {
            checkedhosptpa = "Y";
        }
        if (ChboxNewsPublishTo.Items[1].Selected)
        {
            checkedhosptpa = "Y";
        }

        if (checkedhosptpa.Equals("N"))
        {
            lblMsg.Text = "Please select One Item From News Published To.";
            return false;            
        }
        else if (TxtStartDate.Value.Length != 10 )
        {
            lblMsg.Text = "Please Select the News Start Date.";
            return false;
        }
        else if (TxtStartDate.Value.Length == 10 && !objHelperBAL.checkDate(TxtStartDate.Value.Trim()))
        {
            lblMsg.Text = "News Start Date format is wrong.";
            return false;
        }
        else if (TxtStartDate.Value.Length < 1)
        {
            lblMsg.Text = "Please Enter the News Duration.";
            return false;
        }
        else if (!objHelperBAL.checkNumeric(TxtNewsDuration.Text.Trim()))
        {
            lblMsg.Text = "Please Enter the News Duration in Numeric.";
            return false;
        }
        else if (Convert.ToInt32(TxtNewsDuration.Text.Trim()) <=0 )
        {
            lblMsg.Text = "Please Enter the News Duration should be greater than 0.";
            return false;
        }
        else if (TxtNewsHeading.Text.Trim().Length < 3)
        {
            lblMsg.Text = "Please Enter the News Headings minimum 3 characters.";
            return false;
        }
        if (TxtNewsHeading.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtNewsHeading.Text.Trim()))
        {
            lblMsg.Text = specialCharError + " in News Headings.";
            return false;
        }
        else if ( TxtNewsDetails.Text.Trim().Length < 3)
        {
            lblMsg.Text = "Please Enter the News Details minimum 3 characters.";
            return false;
        }
        if (TxtNewsDetails.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtNewsDetails.Text.Trim()))
        {
            lblMsg.Text = specialCharError + " in News Details.";
            return false;
        }

        return true;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        objUserNewsPublishBO = new UserNewsPublishBO();
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        HelperDateUI objHelperDate = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string publishedto = "";
        string msg = "";
        string acknowledgement = "";
        string is_active;
        string formattedStartDate = "";
        string formattedEndDate = "";
        string formattedPublishedDate = "";
        string strPublicatnTo = "";
        DataTable AffTpa = null;
        DataTable AffHosp = null;
        int days = 0;
        try
        {
            if (!FinalValidation())
            {
                return;
            }
            objHelperDate = new HelperDateUI();
            AffTpa = new DataTable();
            AffHosp = new DataTable();
            is_active = Convert.ToString(1);
            DateTime startdate = Convert.ToDateTime(objHelperDate.IndiaToUS(TxtStartDate.Value));
            DateTime enddate = startdate.AddDays(Convert.ToDouble(Convert.ToInt32(TxtNewsDuration.Text)));
            DateTime PublishedDate = Convert.ToDateTime(System.DateTime.Now.ToString());

            if (ChboxNewsPublishTo.Items[0].Selected)
            {
                strPublicatnTo = "Hospital";
            }
            if (ChboxNewsPublishTo.Items[1].Selected)
            {
                strPublicatnTo = "TPA";
            }

            if ((ChboxNewsPublishTo.Items[0].Selected) && (ChboxNewsPublishTo.Items[1].Selected))
            {
                strPublicatnTo = "Hospital|TPA";
            }

            if (RdAcknowledg.Text.Equals("Y"))
            {
                objUserNewsPublishBO.IS_ACKNOWLEDGE = Convert.ToString(1);
            }
            else if (RdAcknowledg.Text.Equals("N"))
            {
                objUserNewsPublishBO.IS_ACKNOWLEDGE = Convert.ToString(0);
            }
            objUserNewsPublishBO.ENTITYCODE = entitycode.Trim();
            objUserNewsPublishBO.NEWS_TYPE = ddlMessage.SelectedItem.ToString().Trim();
            objUserNewsPublishBO.START_DATE = Convert.ToString(startdate);
            objUserNewsPublishBO.NEWS_DURATION = TxtNewsDuration.Text.Trim();
            objUserNewsPublishBO.ENTITY_TYPE = entitytype.Trim();
            objUserNewsPublishBO.NEWS_HEADING = TxtNewsHeading.Text.Trim();
            objUserNewsPublishBO.NEWS_DETAILS = TxtNewsDetails.Text.Trim();
            objUserNewsPublishBO.PUBLISH_DATE = Convert.ToString(PublishedDate);
            objUserNewsPublishBO.PUBLISHED_BY = userid.Trim();
            objUserNewsPublishBO.IS_ACTIVE = is_active.ToString().Trim();
            objUserNewsPublishBO.PUBLISHEDTO = strPublicatnTo.Trim();
            objUserNewsPublishBO.ENDDATE = Convert.ToString(enddate);

            if (btnSave.Text.Equals("Submit"))
            {
                objUserNewsPublishBAL.SaveNews(objUserNewsPublishBO, btnSave.Text);
                lblMessage.Text = "News Saved Successfully.";
            }
            if (btnSave.Text.Equals("Update"))
            {
                objUserNewsPublishBO.NEWS_ID = GV_Message.SelectedDataKey["NEWS_ID"].ToString();
                objUserNewsPublishBAL.SaveNews(objUserNewsPublishBO, btnSave.Text);
                lblMessage.Text = "News Updated Successfully.";

            }
            string cachekey = "USERMESSAGEPUBLICATION_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            NewsGrid();
            ddlMessage.SelectedIndex = 0;
            RdAcknowledg.Text = "Y";
            ChboxNewsPublishTo.Items[0].Selected = false;
            ChboxNewsPublishTo.Items[1].Selected = false;
            TxtStartDate.Value = "";
            TxtNewsDuration.Text = "";
            TxtNewsHeading.Text = "";
            TxtNewsDetails.Text = "";
            btnSave.Text = "Submit";
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            btnSave.Text = "Submit";
            objUserNewsPublishBAL = null;
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            ddlMessage.SelectedIndex = 0;
            RdAcknowledg.Text = "Y";
            ChboxNewsPublishTo.Items[0].Selected = false;
            ChboxNewsPublishTo.Items[1].Selected = false;
            TxtStartDate.Value = "";
            TxtNewsDuration.Text = "";
            TxtNewsHeading.Text = "";
            TxtNewsDetails.Text = "";
            btnSave.Text = "Submit";
            lblMessage.Text = "";
            NewsGrid();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            objUserNewsPublishBAL = null;
        }
    }

    protected void GV_Message_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnSave.Text = "Update";
        objUserNewsPublishBO = new UserNewsPublishBO();
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        HelperDateUI objHelperDate = null;
        DataTable dt = null;
        string PUBLISH_DATE = "";
        string NEWS_HEADING = "";
        string acknowledge = "";
        string newsid = "";
        string postedto = "";
        try
        {
            objHelperDate = new HelperDateUI();
            dt = new DataTable();
            NEWS_HEADING = GV_Message.SelectedRow.Cells[1].Text;
            newsid = GV_Message.SelectedDataKey["NEWS_ID"].ToString();
            dt = objUserNewsPublishBAL.UpdateNews(newsid);

            if (dt.Rows.Count > 0)
            {
                ddlMessage.Text = dt.Rows[0]["NEWS_TYPE"].ToString();
                acknowledge = dt.Rows[0]["IS_ACKNOWLEDGE"].ToString();
                if (acknowledge.Equals("True"))
                {
                    RdAcknowledg.Text = "Y";
                }
                else if (acknowledge.Equals("False"))
                {
                    RdAcknowledg.Text = "N";
                }
                TxtStartDate.Value = dt.Rows[0]["STARTDATE"].ToString();
                TxtNewsDuration.Text = dt.Rows[0]["NEWS_DURATION"].ToString();
                TxtNewsHeading.Text = dt.Rows[0]["NEWS_HEADING"].ToString();
                TxtNewsDetails.Text = dt.Rows[0]["NEWS_DETAILS"].ToString();
                postedto = dt.Rows[0]["PUBLISHEDTO"].ToString();
                if (postedto.Equals("Hospital"))
                {
                    ChboxNewsPublishTo.Items[0].Selected = true;
                }
                else if (postedto.Equals("TPA"))
                {
                    ChboxNewsPublishTo.Items[1].Selected = true;
                }
                else if (postedto.Equals("Hospital|TPA"))
                {
                    ChboxNewsPublishTo.Items[0].Selected = true;
                    ChboxNewsPublishTo.Items[1].Selected = true;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objUserNewsPublishBAL = null;
        }
    }

    protected void GV_Message_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt = null;
        DataTable dt1 = null;
        string NEWS_HEADING = "";
        string activestatus = "";
        string publishedby = "";
        string news_id = "";
        string publishingto = "";
        int index = 0;
        try
        {
            if (e.CommandName == "Enable")
            {
                dt = new DataTable();
                objUserNewsPublishBAL = new UserNewsPublishBAL();
                string userid = Convert.ToString(Session["userid"]);
                index = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row = GV_Message.Rows[index];
                if (row.RowType == DataControlRowType.DataRow)
                {
                    news_id = GV_Message.DataKeys[index].Value.ToString();
                }
                NEWS_HEADING = row.Cells[1].Text.Trim();
                publishingto = row.Cells[6].Text.Trim();
                LinkButton link1 = (LinkButton)GV_Message.Rows[index].FindControl("lnkBtnEnable");
                dt = objUserNewsPublishBAL.GetStatus(news_id);
                activestatus = dt.Rows[0]["ISACTIVE"].ToString();
                publishedby = dt.Rows[0]["PUBLISHED_BY"].ToString();

                if (userid.Equals(publishedby))
                {

                    if (activestatus.Equals("True"))
                    {
                        activestatus = "False";
                        link1.Text = "Enable";
                    }
                    else if (activestatus.Equals("False"))
                    {
                        activestatus = "True";
                        link1.Text = "Disable";
                    }
                    objUserNewsPublishBAL.UpdateActiveStatus(activestatus, news_id, publishedby);
                }
            }
            else if (e.CommandName == "Publish")
            {
                objUserNewsPublishBAL = new UserNewsPublishBAL();
                news_id = Convert.ToString(e.CommandArgument);
                ViewState["news_id"] = news_id;
                publishingto = objUserNewsPublishBAL.GetPublishingTo(news_id);
                ViewState["publishing_to"] = publishingto;
            }
            string cachekey = "USERMESSAGEPUBLICATION_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            NewsGrid();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objUserNewsPublishBAL = null;
        }

    }

    protected void GV_Message_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton link1 = (LinkButton)e.Row.FindControl("lnkBtnEnable");
                link1.CommandArgument = e.Row.RowIndex.ToString();
                string newsid = GV_Message.DataKeys[e.Row.RowIndex].Values[0].ToString();

                string pub_to = e.Row.Cells[6].Text;
                HyperLink lnkBtnpublish = (HyperLink)e.Row.Cells[9].FindControl("lnkBtnpublish");
                //lnkBtnpublish.NavigateUrl = "javascript:loadOTNotePreauth('" + newsid + "','" + pub_to + "')";
                lnkBtnpublish.NavigateUrl = "javascript:loadOTNotePreauth('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("newsid", newsid)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("pub_to", pub_to)) + "')";

                string txt = link1.ToolTip.ToString();
                if (txt == "False")
                {
                    link1.Text = "Enable";
                }
                else if (txt == "True")
                {
                    link1.Text = "Disable";
                }
                if (e.Row.Cells[4].Text != userid)
                {
                    e.Row.Cells[7].Enabled = false;
                    e.Row.Cells[8].Enabled = false;
                    e.Row.Cells[9].Enabled = false;
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[8].Text = "";
                    e.Row.Cells[9].Text = "";
                }
                DateTime currentdate = Convert.ToDateTime(System.DateTime.Now.ToString());
                DateTime startdate = Convert.ToDateTime(e.Row.Cells[2].Text, culture);
                DateTime enddate = Convert.ToDateTime(e.Row.Cells[3].Text, culture);
                if (currentdate >startdate)
                {
                    string strDate = startdate.ToShortDateString();
                    string currDate = currentdate.ToShortDateString();

                    if (currDate == strDate)
                    {
                        e.Row.Cells[7].Enabled = true;
                    }
                    else
                    {
                        e.Row.Cells[7].Enabled = false;
                        e.Row.Cells[7].Text = "";
                    }
                    
                }
                else
                {
                    e.Row.Cells[7].Enabled = true;
                    e.Row.Cells[9].Enabled = true;
                }
                if (enddate > currentdate)
                {
                    e.Row.Cells[7].Enabled = true;
                    e.Row.Cells[8].Enabled = true;
                }
                else
                {
                    e.Row.Cells[7].Enabled = false;
                    e.Row.Cells[8].Enabled = false;
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[8].Text = "";
                }
                if (link1.Text == "Disable")
                {
                    e.Row.Cells[9].Enabled = true;
                }
                else
                {
                    e.Row.Cells[9].Enabled = false;
                }
            }
            string cachekey = "USERMESSAGEPUBLICATION_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            NewsGrid();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GV_Message_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "USERMESSAGEPUBLICATION_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                NewsGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GV_Message.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void NewsGrid()
    {
        objUserNewsPublishBAL = new UserNewsPublishBAL();
        DataTable dt = new DataTable();
        string msg = "";
        string activestatus = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = "USERMESSAGEPUBLICATION_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objUserNewsPublishBAL.FillNewsGrid(entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishBAL = null;
        }
    }

    #endregion
}
