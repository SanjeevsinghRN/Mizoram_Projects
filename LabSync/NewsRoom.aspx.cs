using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

public partial class LabSync_NewsRoom : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    UserNewsPublishBAL objUserNewsPublishBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "TPANewsRoom";
                GV_News.DataSourceID = "ObjectDataSource1";
                string newsid = Convert.ToString(Request.QueryString["NewsId"]);
                if (!IsPostBack)
                {
                    //BtnAcknowledge.Visible = true;
                    if (newsid != null)
                    {
                        BindIndividualNewsGrid(newsid);
                    }
                    else
                    {
                        BindNewsGrid();
                    }
                    string userrole = Convert.ToString(Session["userRole"]);
                }
                string entitytype = Convert.ToString(Session["entitytype"]);
                string role = Convert.ToString(Session["userRole"]);
                if (entitytype.Equals("T"))
                {
                    GV_News.Columns[0].Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GV_News_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = 0;
        string news_id = "";
        bool IS_ACKNOWLEDGE = false;
        bool isread = false;
        bool Acknowledgement_required = false;
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string role = Convert.ToString(Session["userRole"]);
            string userid = Convert.ToString(Session["userid"]);
            if (e.CommandName == "News")
            {
                objUserNewsPublishBAL = new UserNewsPublishBAL();
                index = Convert.ToInt32(e.CommandArgument.ToString());
                GridViewRow row = GV_News.Rows[index];
                if (row.RowType == DataControlRowType.DataRow)
                {
                    news_id = GV_News.DataKeys[index].Value.ToString();
                    ViewState["NEWSID"] = news_id;
                    LblNewsDetails.Text = objUserNewsPublishBAL.ShowNewsDetails(news_id);
                    LinkButton newsheading = (LinkButton)GV_News.Rows[index].FindControl("NEWS_HEADING");
                    Acknowledgement_required = objUserNewsPublishBAL.GetAcknowledgement(news_id);
                    if (Acknowledgement_required == true)
                    {
                        IS_ACKNOWLEDGE = objUserNewsPublishBAL.IsNewsAcknowledged(news_id, userid);

                        if (IS_ACKNOWLEDGE == true)
                        {
                            BtnAcknowledge.Visible = false;
                            GV_News.Rows[index].Cells[1].Font.Bold = false;
                            GV_News.Rows[index].Cells[2].Font.Bold = false;
                        }
                        else
                        {
                            BtnAcknowledge.Visible = true;
                            GV_News.Rows[index].Cells[1].Font.Bold = true;
                            GV_News.Rows[index].Cells[2].Font.Bold = true;
                        }
                    }
                    else
                    {
                        BtnAcknowledge.Visible = false;
                        bool isnewsread = objUserNewsPublishBAL.IsNewsRead(news_id, userid);
                        if (isnewsread == true)
                        {
                            GV_News.Rows[index].Cells[1].Font.Bold = false;
                            GV_News.Rows[index].Cells[2].Font.Bold = false;
                        }
                        else
                        {
                            isread = true;
                            objUserNewsPublishBAL.SaveREadNews(news_id, userid, entitytype, isread);
                            GV_News.Rows[index].Cells[1].Font.Bold = false;
                            GV_News.Rows[index].Cells[2].Font.Bold = false;
                        }
                    }
                    GV_News.Rows[index].Cells[1].ForeColor = System.Drawing.Color.Blue;
                    ModalPopupExtender1.Show();

                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GV_News_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        CultureInfo culture = new CultureInfo("ru-RU");
        string sdate = "";
        string edate = "";
        string acknowledgement_required = "";
        bool IS_ACKNOWLEDGE = false;
        bool isnewsread = false;
        try
        {
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            string userid = Convert.ToString(Session["userid"]);
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string newsid = GV_News.DataKeys[e.Row.RowIndex].Values[0].ToString();
                acknowledgement_required = GV_News.DataKeys[e.Row.RowIndex].Values[1].ToString();
                IS_ACKNOWLEDGE = objUserNewsPublishBAL.IsNewsAcknowledged(newsid, userid);
                //if (acknowledgement_required.Equals("True"))
                //{
                //    if (IS_ACKNOWLEDGE == true)
                //    {
                //        BtnAcknowledge.Visible = false;
                //        e.Row.Cells[1].Font.Bold = false;
                //        //e.Row.Cells[2].Font.Bold = false;
                //        e.Row.Cells[1].Font.Size = 8;
                //        //e.Row.Cells[2].Font.Size = 8;
                //    }
                //    else
                //    {
                //        BtnAcknowledge.Visible = true;
                //        e.Row.Cells[1].Font.Bold = true;
                //        //e.Row.Cells[2].Font.Bold = true;
                //        e.Row.Cells[1].Font.Size = 10;
                //        //e.Row.Cells[2].Font.Size = 10;
                //    }
                //}
                //else
                //{
                //    BtnAcknowledge.Visible = false;
                //}
                isnewsread = objUserNewsPublishBAL.IsNewsRead(newsid, userid);
                if (isnewsread == true)
                {
                    e.Row.Cells[1].Font.Bold = false;
                    e.Row.Cells[1].Font.Size = 8;
                    e.Row.Cells[2].Font.Bold = false;
                    e.Row.Cells[2].Font.Size = 8;
                }
                else
                {
                    e.Row.Cells[1].Font.Bold = true;
                    e.Row.Cells[1].Font.Size = 10;
                    e.Row.Cells[2].Font.Bold = true;
                    e.Row.Cells[2].Font.Size = 10;
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void BtnAcknowledge_Click(object sender, EventArgs e)
    {
        string newsid = "";
        string redirecturl = "";
        bool isread = false;
        try
        {
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            string userid = Convert.ToString(Session["userid"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            DateTime AcknowledgeDate = Convert.ToDateTime(System.DateTime.Now.ToString());
            newsid = Convert.ToString(ViewState["NEWSID"]);
            isread = true;
            objUserNewsPublishBAL.SaveUserNewsAcknowledgement(newsid, entitytype, userid, Convert.ToString(AcknowledgeDate), isread);

        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    protected void GV_News_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "NEWSROOM_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                BindNewsGrid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GV_News.PageIndex = e.NewPageIndex;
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

    private void BindNewsGrid()
    {
        string etype = "";
        DataTable dt = null;
        try
        {
            string cachekey = "TPANEWSROOM_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            string userid = Convert.ToString(Session["userid"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string role = Convert.ToString(Session["userRole"]);
            string ENTITYCODE = Convert.ToString(Session["entitycode"]);
            if (entitytype.Equals("T"))
            {
                etype = "TPA";
            }
            else if (entitytype.Equals("H"))
            {
                etype = "HOSPITAL";
            }
            dt = new DataTable();
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            //dt = objUserNewsPublishBAL.GetNewsToDisplay(role, etype, userid, ENTITYCODE);
            cachekey = "TPANEWSROOM_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objUserNewsPublishBAL.GetNewsToDisplay(role, etype, userid, ENTITYCODE);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            //GV_News.DataSource = dt;
            //GV_News.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    private void BindIndividualNewsGrid(string newsid)
    {
        string etype = "";
        DataTable dt = null;
        try
        {
            string cachekey = "TPANEWSROOM_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            string userid = Convert.ToString(Session["userid"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string role = Convert.ToString(Session["userRole"]);
            string ENTITYCODE = Convert.ToString(Session["entitycode"]);
            if (entitytype.Equals("T"))
            {
                etype = "TPA";
            }
            else if (entitytype.Equals("H"))
            {
                etype = "HOSPITAL";
            }
            dt = new DataTable();
            objUserNewsPublishBAL = new UserNewsPublishBAL();
            //dt = objUserNewsPublishBAL.GetIndividualNewsToDisplay(role, etype, userid, ENTITYCODE,newsid);
            cachekey = "TPANEWSROOM_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                dt = objUserNewsPublishBAL.GetIndividualNewsToDisplay(role, etype, userid, ENTITYCODE, newsid);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            //GV_News.DataSource = dt;
            //GV_News.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objUserNewsPublishBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    #endregion
}
