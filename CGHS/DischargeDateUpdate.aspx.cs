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
using System.Globalization;

public partial class CGHS_DischargeDateUpdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
     HelperBAL objhelperBAL = null;
     PreAuthBAL objPreAuthBAL = null;

     int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
     string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
     string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
     UserBAL objUserBAL = new UserBAL();
     string decrefno = null;
     string decPatientname = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objhelperBAL = new HelperBAL();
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
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["Patientname"] != null)
                {
                    decPatientname = QueryStringModule.DecryptParam("Patientname", Request.QueryString["Patientname"]);
                }
                string refno = "";
                if (!IsPostBack)
                {
                    objPreAuthBAL = new PreAuthBAL();
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);
                    refno = Convert.ToString(decrefno);
                    if (entitytype.Equals("H"))
                    {
                        if (userRole.Equals("PreAuthorizer") || userRole.Equals("Manager")  || userRole.ToLower().Equals("payercoordinator"))
                        {
                            tr_DDate.Visible = true;
                        }
                        else
                        {
                            tr_DDate.Visible = false;
                        }
                    }
                    else
                    {
                        tr_DDate.Visible = false;
                    }
                    dt = objPreAuthBAL.checkOTNotesUploadStatus(refno);
                    string claimstatus = "";
                    if (dt.Rows.Count > 0)
                    {
                        claimstatus = dt.Rows[0][0].ToString().Trim();
                    }
                    if (!claimstatus.Equals("UNSUBMITTED"))
                    {
                        tr_DDate.Visible = false;
			lblMsg.Text = "Claims has been submitted. You can not update the discharge date.";
                    }
                    dt.Clear();
                    if (decrefno != null)
                    {
                       
                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HospitalPreauthInbox.aspx", false);
                            }
                            else
                            {
                                LBLRefId.Text = refno;
                                if (decPatientname != null)
                                {
                                    LBLPatientName.Text = Convert.ToString(decPatientname);
                                }

                                dt = objPreAuthBAL.FillPreauthFinalDDateGrid(refno);
                                if (dt.Rows.Count > 0)
                                {
                                    GV_Updatedate.DataSource = dt;
                                    GV_Updatedate.DataBind();
                                }
                                //else
                                //{
                                //    lblMsg.Text = "There is no data to show.";
                                //}


                            }
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objPreAuthBAL != null) objPreAuthBAL = null;
        }
    }

    protected void BtnUpdateDate_update(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string refno = Convert.ToString(decrefno);
            string entitytype = Convert.ToString(Session["entitytype"]);
            objPreAuthBAL = new PreAuthBAL();
            if (entitytype.Equals("H"))
            {
                if (validation())
                {
                    string DDate = txtDischargeDate.Value.Trim();
                    string CreatedBy = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userrole"]);
                    objPreAuthBAL.InsertPreauthFinalDischargeDate(refno, DDate, CreatedBy, userrole);
                    lblMsg.Text = "The Discharge Date is Updated.";
                }
            }

            dt = objPreAuthBAL.FillPreauthFinalDDateGrid(refno);
            GV_Updatedate.DataSource = dt;
            GV_Updatedate.DataBind();
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if(dt != null) dt.Dispose();
        }

    }
    #endregion

    #region PRIVATE Methods
    private bool validation()
    {
        string calender1 = txtDischargeDate.Value.Trim();
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        HelperBAL objHelperBAL = new HelperBAL();

        if (txtDischargeDate.Value.Trim().Length < 10)
        {
             lblMsg.Text = "Please Enter Discharge Date(10 digit).";
             return false;
        }
        if (txtDischargeDate.Value.Trim().Length == 10) 
        {
            if (!DateTime.TryParse(txtDischargeDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
            {
                lblMsg.Text = "Please Enter Valid Discharge Date.";
                return false;
            }
        }
        if (txtDischargeDate.Value.Length > 0 && !objHelperBAL.checkDate(txtDischargeDate.Value.Trim()))
        {
            lblMsg.Text = "Discharge Date Date format is wrong.";
            return false;
        }
        else
        {
            return true;
        }
    }

    #endregion
}
