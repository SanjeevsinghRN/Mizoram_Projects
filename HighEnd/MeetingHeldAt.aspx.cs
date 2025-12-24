using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;

public partial class HighEnd_MeetingHeldAt : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    HighEndBAL objHighEndBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();       
        DataTable gdt = new DataTable();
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
                string userrole = Convert.ToString(Session["userRole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);

                if (!IsPostBack)
                {
                    TxtHospital.Text = Session["entityName"].ToString();

                    if (Request.QueryString["entitycode"] != null && Request.QueryString["meetingdate"] != null)
                    {
                        string tpaCode = Request.QueryString["entitycode"].ToString();
                        string meetingdate = Request.QueryString["meetingdate"].ToString();

                        txtDate.Enabled = false;

                        if (tpaCode.Length > 3 && meetingdate.Length == 10)
                        {
                            txtDate.Text = meetingdate.ToString();
                            fillMeeting_HeldAt(tpaCode, meetingdate);
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Parameters";
                        }
                    }
                    
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
           

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }


    private bool FinalValidation()
    {
        lblMessage.Text = "";

        if (Session["userrole"].ToString().ToLower() != "highend dmo")
        {
            lblMessage.Text = "Invalid login. Please logout and try again !";
            return false;
        }

        if (txtDate.Text.Length < 10)
        {
            lblMessage.Text = "Please Select Date !";
            return false;
        }

        if (txtHeldAt.Text.Length == 0)
        {
            lblMessage.Text = "Please Enter Meeting Held At !";
            return false;
        }

        //if (txtDate.Text.Length == 10)
        //{
        //    DateTime entryDate;
        //    string dformat = "dd/MM/yyyy";
        //    string ddDate = txtDate.Text.Trim();
        //    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out entryDate))
        //    {
        //    }

        //    DateTime curDate;
        //    string cDate = DateTime.Now.ToString(dformat);
        //    if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
        //    {
        //    }

        //    if (entryDate < curDate)
        //    {
        //       lblMessage.Text = "Date should be greater than current date !";
        //        return false;
        //    }
        //}

        return true;

    }

     protected void saveData()
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);

            if (FinalValidation())
            {

                string tpaCode = Session["entitycode"].ToString();

                string meetingdate = txtDate.Text.Trim();
                string submitBy = Session["userid"].ToString();
                string heldAt = txtHeldAt.Text.ToString().Trim();
                string MeetingHeldId = hidHeldAtId.Value.ToString().Trim();

                string mode = MeetingHeldId.Length>0 ? "update" : "add";

                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighEnd_Meeting_HeldAt(mode, MeetingHeldId, tpaCode, meetingdate, heldAt, submitBy);

                fillMeeting_HeldAt(tpaCode, meetingdate);
            }
            //Response.Redirect("CommitteeMeetingInbox.aspx");
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);

            saveData();       
           
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string tpaCode = Session["entitycode"].ToString();

            if (txtDate.Text.Length < 10)
            {
                lblMessage.Text = "Please Select Date !";
            }
            else if (txtDate.Text.Length != 10)
            {
                lblMessage.Text = "Invalid Date format !";
            }
            else
            {
                fillMeeting_HeldAt(tpaCode, txtDate.Text.Trim());
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    private void fillMeeting_HeldAt(string entityCode, string committeeDate)
    {
        txtHeldAt.Text = ""; hidHeldAtId.Value = "";
        btnSubmit.Text = "Submit";

        objHighEndBAL = new HighEndBAL();
        DataTable dt = objHighEndBAL.GetMeeting_HeldAt(entityCode, committeeDate);
        GVDisease.DataSource = dt;
        GVDisease.DataBind();
        //lblMessage.Text = dt.Rows.Count == 0 ? "There is no items to show" : string.Empty;
    }

    protected void GVDisease_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string heldAt = e.Row.Cells[0].Text.ToString();

                    LinkButton btn = (LinkButton)e.Row.Cells[2].Controls[0];
                    btn.Attributes.Add("onclick", "javascript:return confirm('Are You Sure to Delete " + heldAt  +"!!');");
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtDate_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GVDisease_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            btnSubmit.Text = "Update";

            string heldAtId = GVDisease.DataKeys[GVDisease.SelectedIndex].Values[0].ToString();
            string heldAt = GVDisease.SelectedRow.Cells[0].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
            txtHeldAt.Text = heldAt;
            hidHeldAtId.Value = heldAtId;
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVDisease_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string command = e.CommandName.ToString();
        int index = Convert.ToInt32(e.CommandArgument);
        try
        {
            string heldAtId = GVDisease.DataKeys[index].Values[0].ToString();
            string heldAt = GVDisease.DataKeys[index].Values[1].ToString();

            if (command.Equals("Delete"))
            {
                objHighEndBAL = new HighEndBAL();
                objHighEndBAL.SaveHighEnd_Meeting_HeldAt("delete", heldAtId, string.Empty, string.Empty, string.Empty, string.Empty);
            
                lblMessage.Text = "Specialist Info For :" + heldAt + " Has Deleted !! ";

                fillMeeting_HeldAt(Session["entitycode"].ToString(), txtDate.Text.ToString());
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lblMessage.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GVDisease_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }
}