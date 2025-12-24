using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;

public partial class Payer_PayerAgent : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL ObjHelperBAL = new HelperBAL();
    PayerNewAgentBAL ObjAgentBAL = new PayerNewAgentBAL();
    logindetails ObjLoginBO = new logindetails();
    NewUserBAL ObjUserBAL = new NewUserBAL();
    int CacheExp = 5;
    #endregion

    #region EVENT METHORDS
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerAgentInbox";
                GridAgent.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();

                    if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                    {
                        GridAgent.Columns[14].Visible = true;
                        GridAgent.Columns[15].Visible = true;
                    }

                    string sessmsg = Convert.ToString(Session["msg"]);
                    if (sessmsg.Length > 3)
                    {
                        Lblmsg.Text = sessmsg;
                    }
                    Session["msg"] = "";
                    // FillAgentDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string searchstr = Textsearch.Text.Trim();

            if (searchstr.Length > 2)
            {
                FillAgentDetails();
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridAgent_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob = DataBinder.Eval(e.Row.DataItem, "userexist");
                    Object statusOb = DataBinder.Eval(e.Row.DataItem, "ISUSERACTIVE");
                    string status = Convert.ToString(statusOb);
                    LinkButton link1 = (LinkButton)e.Row.Cells[14].Controls[0];
                    LinkButton link2 = (LinkButton)e.Row.Cells[15].Controls[0];

                    string userexist = Convert.ToString(ob);
                    if (userexist.Length > 3)
                    {
                        link1.Visible = false;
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
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridAgent_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string command = e.CommandName.ToString();

        if (command.Equals("Create"))
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string loginuserid = ((Label)GridAgent.Rows[index].FindControl("lblUserId")).Text.Trim();
            string loginusername = Convert.ToString(GridAgent.DataKeys[index].Values[0]);
            loginusername = loginusername.Trim();
            ObjLoginBO.USERID = loginuserid;
            ObjLoginBO.USERNAME = loginusername;
            ObjLoginBO.ENTITYTYPE =  Convert.ToString(Session["entitytype"]);
            ObjLoginBO.ENTITYCODE = entitycode;
            ObjLoginBO.CREATORID = Convert.ToString(Session["userid"]);
            ObjLoginBO.CREATORROLE = Convert.ToString(Session["userrole"]);
            if (loginuserid.Length > 3)
            {
                if (isuseravailable(loginuserid))
                {
                    ObjLoginBO.EMAIL = GridAgent.Rows[index].Cells[8].Text.Trim();
                    ObjLoginBO.PASSWORD = ObjHelperBAL.EncryptPassword("hsprint");
                    ObjLoginBO.USERROLE = "Agent";
                    bool emailsend = false;

                    try
                    {
                        ObjUserBAL.InsertAgentLoginDetailBal(ObjLoginBO);
                        emailsend = true;
                        Lblmsg.Text = "Userid: " + loginuserid + " for " + loginusername + " has Successfully Created";
                        // FillAgentDetails();
                        ObjAgentBAL.GetPayerPolicyAgents(entitycode);
                        string cachekey = "PayerAgent_" + Session.SessionID;
                        if (Cache[cachekey] != null)
                        {
                            Cache.Remove(cachekey);
                        }
                    }
                    catch (HttpException ex)
                    {
                        Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                    }
                    finally
                    {
                        if (emailsend)
                        {
                            try
                            {
                                string to = ObjLoginBO.EMAIL;
                                if (to.Length > 9)
                                {
                                    string subject = "";
                                    string message = "";
                                    string entityname = "";
                                    string passmsg = "";

                                    subject = "Your User Id for the Agent Role has been created";
                                    passmsg = "\n\t\tPassword: hsprint";

                                    string cc = "";
                                    string Role = "";
                                    message = "\n\t\tUser Id: " + loginuserid + passmsg +
                                    "\n\t\tRole: " + ObjLoginBO.USERROLE +
                                    "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                    "POWERED BY  www.remedinet.com .\n\n\n" +
                                    "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                                    ObjHelperBAL.EmailGenerator(to, cc, subject, message);
                                }
                            }
                            catch (Exception ex)
                            {
                                //Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
                            }
                        }
                    }
                }
                else
                {
                    Lblmsg.Text = "Userid: " + loginuserid + "for  " + loginusername + " Already Exist !!";
                }
            }
            else
            {
                Lblmsg.Text = "Invalid UserID " + loginuserid + " ... UserID Cannot be Created !!";
            }
        }
        else if ((command.Equals("Disable")) || (command.Equals("Enable")))
        {
            bool emailsend = false;
            string entitycode = Convert.ToString(Session["entitycode"]);
            int index = Convert.ToInt32(e.CommandArgument);
            string userid = GridAgent.Rows[index].Cells[13].Text.Trim();
            string username = Convert.ToString(GridAgent.DataKeys[index].Values[0]);
            char status = 'Y';
            String Astatus = "Active";
            Control ctrl = (Control)GridAgent.Rows[index].Cells[15].Controls[0];
            string isEnable = ((LinkButton)ctrl).Text.Trim();

            if (isEnable.Equals("Disable"))
            {
                status = 'N';
                Astatus = "InActive";
            }
            try
            {
                ObjAgentBAL.AgentActiveBal(userid, Astatus, status);
                Lblmsg.Text = "User Id: " + userid + " of " + username + " has Successfully " + isEnable + "d";
                string cachekey = "PayerAgent_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                ObjAgentBAL.GetPayerPolicyAgents(entitycode);
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            }
        }
    }

    protected void GridAgent_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "PayerAgent_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FillAgentDetails();
            }
            DataTable dt = (DataTable)Cache[cachekey];
            GridAgent.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool isuseravailable(string userid)
    {
        bool flag = true;
        flag = ObjUserBAL.IsUserAvailable(userid);
        return flag;
    }

    private void FillAgentDetails()
    {
        DataTable Agentdt = null;
        string searchstr = Textsearch.Text.Trim().ToUpper();
        try
        {
            Agentdt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            Agentdt = ObjAgentBAL.FillAgentDetailsBal(searchstr, entitycode);
            string cachekey = "PayerAgent_" + Session.SessionID;
            Cache.Insert(cachekey, Agentdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (Agentdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Item To Show !!";
            }
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            Textsearch.Text = "";
            if (Agentdt != null)
            {
                Agentdt.Dispose();
            }
        }
    }
    #endregion
}
