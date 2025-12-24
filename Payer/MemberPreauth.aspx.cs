using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_MemberPreauth : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = new HelperBAL();
    PreAuthBAL objPreauthBAL = null;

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
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    if (Request.QueryString["memberid"] != null)
                    {
                        string memberid = Convert.ToString(Request.QueryString["memberid"]);
                        if (objHelperBAL.CheckBlackList(memberid))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid MemberID !!');", true);
                        }
                        else
                        {
                            FillPreAuth("Processed");
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Invalid Member ID !!";
                    }
                }
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    
    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            FillPreAuth("Processed");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    
    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
         try
        {
            FillPreAuth("UnProcessed");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }
    
    protected void GVPreAuth_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString().Length < 3)
                {
                    ((HyperLink)e.Row.FindControl("linknewleav")).Visible = false;
                }
                HyperLink Hlink = (HyperLink)e.Row.Cells[12].Controls[0];
                if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString() == "UNSUBMITTED")
                {
                    if (e.Row.Cells[9].Text.Replace("&nbsp;", "").Length < 3)
                    {
                        Hlink.Visible = false;
                    }
                }
                else
                {
                    Hlink.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillPreAuth(string status)
    {
        
        DataTable dt =null;
        try
        {
            objPreauthBAL = new PreAuthBAL();
            string memberid = Convert.ToString(Request.QueryString["memberid"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string claimsubmit = "~/CGHS/ClaimSubmit.aspx?refno=";
            string claimhistory = "~/CGHS/ClaimHistory.aspx?refno=";
            if (memberid != null)
            {
                if (memberid.Length > 2 && memberid.Length < 50)
                {
                    dt = new DataTable();
                    dt = objPreauthBAL.FillPreAuth(memberid, entitycode, status, claimsubmit, claimhistory);
                    if (dt.Rows.Count > 0)
                    {
                        GVPreAuth.DataSource = dt;
                        GVPreAuth.DataBind();
                    }
                    else
                    {
                        GVPreAuth.DataSource = "";
                        GVPreAuth.DataBind();
                    }
                    if (dt.Rows.Count < 1)
                    {
                        Lblmsg.Text = "There is no Item to Show !!";
                    }
                }
                else
                {
                    Lblmsg.Text = "Invalid Member ID !!";
                }
            }
            else
            {
                Lblmsg.Text = "Invalid Member ID !!";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}
