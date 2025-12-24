using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Encrypt;
using System.Configuration;

public partial class hConnect_DocUserIds : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    readonly DocUserIdsBAL ObjDocBAL = new DocUserIdsBAL();
    readonly logindetails ObjLoginBO = new logindetails();
    readonly HelperBAL ObjHealperBAL = new HelperBAL();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    readonly string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    readonly string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    readonly UserBAL objUserBAL = new UserBAL(); 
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
                LblMessage.Text = "";

                if (!IsPostBack)
                {
                    string userRole = Convert.ToString(Session["userrole"]).Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        GridViewDoctor.Columns[1].Visible = true;
                        FillConsultanData();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (Textsearch.Text.Trim().Length > 2)
            {
                FillConsultanData();
            }
            else
            {
                LblMessage.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridViewDoctor_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = Session.SessionID + "_DocUserIDs";
            if (Cache[cachkey] == null)
            {
                FillConsultanData();
            }
            DataTable dt = (DataTable)Cache[cachkey];

            GridViewDoctor.DataSource = dt;
            GridViewDoctor.PageIndex = e.NewPageIndex;
            GridViewDoctor.DataBind();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridViewDoctor_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob = DataBinder.Eval(e.Row.DataItem, "userexist");
                    Object statusOb = DataBinder.Eval(e.Row.DataItem, "ISUSERACTIVE");

                    LinkButton link1 = (LinkButton)e.Row.Cells[6].Controls[0];
                    LinkButton link2 = (LinkButton)e.Row.Cells[7].Controls[0];

                    string userexist = Convert.ToString(ob);
                    if (userexist.Length > 3)
                    {
                        link1.Visible = false;
                        string status = Convert.ToString(statusOb);
                        if (status.Equals("N"))
                        {
                            link2.Text = "Enable";
                        }
                        else
                        {
                            link2.Text = "Disable";
                        }
                    }
                    else
                    {
                        link2.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridViewDoctor_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridViewDoctor_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        string command = e.CommandName.ToString();
        Textsearch.Text = "";
        if (command.Equals("Create"))
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string userid = ((Label)GridViewDoctor.Rows[index].FindControl("lblUserId")).Text.Trim();
            string username = GridViewDoctor.Rows[index].Cells[0].Text.Trim();
            string entitycode = Convert.ToString(GridViewDoctor.DataKeys[index].Values[1]).Trim(); ;
            string entitytype = Convert.ToString(GridViewDoctor.DataKeys[index].Values[2]).Trim();
            string encriptpassword = ObjHealperBAL.EncryptPassword("hsprint");
            string creatorid = Convert.ToString(Session["userid"]).Trim();
            string creatorrole = Convert.ToString(Session["userid"]).Trim();
            string userrole = "Consultant";
            bool emailsend = false;

            if (userid.Length > 3)
            {
                if (IsUserAvailable(userid))
                {
                    ObjLoginBO.USERID = userid;
                    ObjLoginBO.USERNAME = username;
                    ObjLoginBO.PASSWORD = encriptpassword;
                    ObjLoginBO.EMAIL = ((Label)GridViewDoctor.Rows[index].FindControl("lblEmailId")).Text.Trim();
                    ObjLoginBO.ENTITYCODE = entitycode;
                    ObjLoginBO.ENTITYTYPE = entitytype;
                    ObjLoginBO.CREATORID = creatorid;
                    ObjLoginBO.CREATORROLE = creatorrole;
                    ObjLoginBO.USERROLE = userrole;

                    try
                    {
                        ObjDocBAL.CreateDocUserId(ObjLoginBO);
                        emailsend = true;
                        FillConsultanData();
                        LblMessage.Text = "Userid: " + userid + " for " + username + " has Successfully Created";
                    }
                    catch (Exception ex)
                    {
                        LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                    }
                    finally
                    {
                        if (emailsend)
                        {
                            string to = ObjLoginBO.EMAIL;
                            try
                            {
                                if (to.Length > 9)
                                {
                                    string subject = "";
                                    string message = "";
                                    //string entityname = "";
                                    string passmsg = "";

                                    subject = "Your User Id for the Consultant Role has been created";
                                    passmsg = "\n\t\tPassword: hsprint";

                                    string cc = "";
                                    //string Role = "";
                                    message = "\n\t\tUser Id: " + userid + passmsg +
                                    "\n\t\tRole: " + userrole +
                                    "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                    "POWERED BY  www.remedinet.com .\n\n\n" +
                                    "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                                    ObjHealperBAL.EmailGenerator(to, cc, subject, message);
                                }
                            }
                            catch (Exception ex)
                            {
                                LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                            }
                        }
                    }
                }
                else
                {
                    LblMessage.Text = "Userid: " + userid + "for  " + username + " Already Exist !!";
                }
            }
            else
            {
                LblMessage.Text = "Invalid UserID " + userid + " ... UserID Cannot be Created !!";
            }
        }
        else if ((command.Equals("Disable")) || (command.Equals("Enable")))
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string userid = GridViewDoctor.Rows[index].Cells[5].Text.Trim();
            string username = GridViewDoctor.Rows[index].Cells[0].Text.Trim();
            char status = 'Y';
            Control ctrl = (Control)GridViewDoctor.Rows[index].Cells[7].Controls[0];
            string isEnable = ((LinkButton)ctrl).Text.Trim();

            try
            {
                if (isEnable.Equals("Disable"))
                {
                    status = 'N';
                }
                ObjDocBAL.EnableDisableDocID(status, userid);
                LblMessage.Text = "User Id: " + userid + " of " + username + " has Successfully " + isEnable + "d";
                FillConsultanData();
            }
            catch (Exception ex)
            {
                LblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            }
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void FillConsultanData()
    {
        DataTable dt = new DataTable();
        try
        {
            string userRole = Convert.ToString(Session["userrole"]);
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string searchkey = Textsearch.Text.Trim().ToUpper();
            dt = ObjDocBAL.FillConsultanData(userRole, searchkey, entitycode);
            GridViewDoctor.DataSource = dt;
            GridViewDoctor.DataBind();
            if (dt.Rows.Count < 1)
            {
                LblMessage.Text = "There Is No Item To Show !!";
            }

            string cachkey = Session.SessionID + "_DocUserIDs";
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private bool IsUserAvailable(string userid)
    {
        bool isFlag;
        isFlag = ObjDocBAL.IsUserAvailable(userid);
        return isFlag;
    }

    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null;
        DataView dv = null; 
        try
        {
            string cachkey = Session.SessionID + "_DocUserIDs";
            if (Cache[cachkey] == null)
            {
                FillConsultanData();
            }
            dt = (DataTable)Cache[cachkey];
            dv = dt.DefaultView; //new DataView(dt);

            dv.Sort = sortExpression + direction;
            GridViewDoctor.DataSource = dv;
            GridViewDoctor.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }
    #endregion

}