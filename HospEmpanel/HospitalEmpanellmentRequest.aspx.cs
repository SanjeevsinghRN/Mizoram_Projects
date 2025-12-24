using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospEmpanel_HospitalEmpanellmentRequest : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    HEM_Model objSearchEmpanelmentDetails = null;
    readonly UserBAL objuser = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["userid"] == null)
                {
                    Lblmsg.Text = "Session expired. Please log in again.";
                    Response.Redirect("Login.aspx");
                    return;
                }
                logindetails objlogin = new logindetails();
                string userId = Session["userid"].ToString();

                if (objuser != null)
                {
                    objlogin = objuser.GetUserInfo(userId);

                    if (objlogin != null)
                    {
                        SearchEmpanelmentdata(objlogin.MOBILE, objlogin.EMAIL);
                    }
                    else
                    {
                        Lblmsg.Text = "User details not found.";
                    }
                }
                else
                {
                    Lblmsg.Text = "User service is unavailable.";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnShow_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnShow_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.";
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnShow_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GV_EmpanelmentSearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Download_Click();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." ;
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void GV_EmpanelmentSearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblStatus = (Label)e.Row.FindControl("lblRegistrationStatus");

                bool isApproved = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsRegistrationApproved"));
                bool isRejected = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsRegistrationRejected"));
                bool isPending = !isApproved && !isRejected;

                if (isApproved)
                {
                    lblStatus.Text = "Registration Approved";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                }
                else if (isRejected)
                {
                    lblStatus.Text = "Registration Rejected";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblStatus.Text = "Yet to be Approved";
                    lblStatus.ForeColor = System.Drawing.Color.Orange;
                }
                string refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[2].ToString();
                string hid = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString();
                HyperLink Hlink = (HyperLink)e.Row.Cells[0].Controls[0];

                string rawUrl = string.Empty;

                if (isRejected || isPending)
                {
                    rawUrl = string.Format("~/HospEmpanel/HEM_RegistrationDetails.aspx?refno={0}&HID={1}", refno, hid);
                }
                else
                {
                    rawUrl = string.Format("~/HospEmpanel/Stage1.aspx?refno={0}&HID={1}", refno, hid);
                }

                Hlink.NavigateUrl = QueryStringModule.Encrypt(rawUrl);

                // Approval Letter Button
                LinkButton LBApprovalLetter = (LinkButton)e.Row.FindControl("LBApprovalLetter");
                string status = e.Row.Cells[2].Text;
                if (status.Equals("NEED MORE INFO") || status.Equals("DENIED") || status.Equals("APPROVED") ||
                    status.Equals("CANCELLED") || status.Equals("VALIDATED"))
                {
                    LBApprovalLetter.Visible = true;
                }

                string encryptedUrl = QueryStringModule.Encrypt(rawUrl);

                // Resolve the virtual path to a usable URL
                string finalUrl = ResolveUrl(encryptedUrl);

                // Now use the resolved URL for row click
                e.Row.Attributes["onclick"] = "window.location.href='" + finalUrl + "';";
                e.Row.Style["cursor"] = "pointer";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "An error occurred while processing row data.";
            appErr.Err_Log_Write("HEM_EmpanelmentSearch-RowDataBound Error -> " + ex.ToString());
        }
    }

    protected void GV_EmpanelmentSearch_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName.ToString().Equals("Download"))
            {
                string historyId = GV_EmpanelmentSearch.DataKeys[index].Values["HID"].ToString();
                string status = GV_EmpanelmentSearch.Rows[index].Cells[2].Text;

                string refno = GV_EmpanelmentSearch.DataKeys[index].Values["REFNO"].ToString();

                if (status.Equals("NEED MORE INFO") || status.Equals("DENIED") || status.Equals("APPROVED") || status.Equals("CANCELLED") || status.Equals("VALIDATED"))
                {
                    string TPAResponseLetter = "ProviderLetter.aspx";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + TPAResponseLetter + "?refno=" + refno + "&HID=" + historyId + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet.')", true);
                }
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-GV_EmpanelmentSearch_RowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-GV_EmpanelmentSearch_RowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion

    #region  Request for OTP

    protected void BtnOTP_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            ModalPopupSaveOTP.Show();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnOTP_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnOTP_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveOTP_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            if (TxtOTP.Text == "0")
            {
                Lblmsg.Text = "Please Enter OTP.";
            }
            if (TxtOTP.Text == "650650")
            {
                Lblmsg.Text = "OTP Successfully Submitted.";
                ModalPopupSaveOTP.Hide();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnSaveOTP_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnSaveOTP_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnAddHos_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("../HospEmpanel/Stage1.aspx", false);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnAddHos_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-BtnAddHos_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    #endregion 


    #region PRIVATE METHODS

    private void Download_Click()
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = GV_EmpanelmentSearch.SelectedRow.Cells[0].Text;
        string path = fixedpath + buff;
        System.IO.FileInfo outFile = new System.IO.FileInfo(path);

        if (outFile.Exists)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile.Name);
            Response.AddHeader("Content-Length", outFile.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(outFile.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    public void SearchEmpanelmentdata(string CEOMobile ,string CEOEmail)
    {
        DataTable dt = null;
        objSearchEmpanelmentDetails = new HEM_Model();
        try
        {
                dt = new DataTable();
                string Refno = "";
                string EntityREGNo = "";
                string EntityPANNo = string.Empty;
                dt = objSearchEmpanelmentDetails.SearchEmpanelmentdata(Refno, CEOMobile, CEOEmail, EntityPANNo, EntityREGNo);
                if (dt.Rows.Count > 0)
                {
                    GV_EmpanelmentSearch.DataSource = dt;
                    GV_EmpanelmentSearch.DataBind();
                }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            appErr.Err_Log_Write("HospitalEmpanellmentRequest-Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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