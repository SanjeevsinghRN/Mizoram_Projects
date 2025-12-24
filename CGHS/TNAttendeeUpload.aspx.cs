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
using System.IO;

public partial class CGHS_TNAttendeeUpload : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    TNAttendeeUploadBAL OBJTNAttendeeUploadBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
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
                if (!IsPostBack)
                {
                    string refno = "";
                    if (Request.QueryString["REFNO"] != null)
                    {
                        ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        fillGV(refno);
                    }
                    if (Convert.ToString(Session["userrole"]) == "CampCoordinator" || Convert.ToString(Session["userrole"]) == "PreAuthorizer")
                    {
                        BTNUpdate.Visible = false;
                    }
                    
                }
               if (userrole.Contains("CampViewer"))
                {
                    BTNUpdate.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
    }

    protected void BTNUpdate_CLick(object sender, EventArgs e)
    {
        string refno = "";
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);      
        string SaveLocationDir = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        string SaveLocation = "";
        string FileNameStr = "";
        OBJTNAttendeeUploadBAL = new TNAttendeeUploadBAL();
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            int totalAttendees=0;
            int totalAttendeesRef=0;
            int totalAttendeesNonRef=0;

            if (FinalValidation())
            {

                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                 totalAttendees=Convert.ToInt32(txtgreen.Text);
                 totalAttendeesRef = Convert.ToInt32(txtorange.Text);
                 totalAttendeesNonRef = Convert.ToInt32(txtpink.Text);
                 if (FileUpload1.PostedFile.FileName.Length > 3)
                 {
                     if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                     {
                         FileNameStr = FileUpload1.PostedFile.FileName;
                         FileNameStr = refno + "-" + FileNameStr;
                         SaveLocation = SaveLocationDir + FileNameStr;
                         FileUpload1.PostedFile.SaveAs(SaveLocation);
                         OBJTNAttendeeUploadBAL.InsertAttendeeBulkInfo(totalAttendees, totalAttendeesRef, totalAttendeesNonRef, FileNameStr, refno, userid);
                         Lblmsg.Text = "Attendee Bulk Upload has been updated sucessfully for the Refno " + refno;
                         fillGV(refno);
                     }
                     else
                     {
                         Lblmsg.Text = " File Cannot be Uploaded ... Size Should be Less Than 5MB.";
                     }
                 }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception." + ex.ToString();
        }
        finally
        {
            txtgreen.Text = "";
            txtorange.Text = "";
            txtpink.Text = "";
            OBJTNAttendeeUploadBAL = null;
        }
    }
  

    //protected void GVAttendee_SelectedIndexChanged(object sender, EventArgs e)
    //{
        

    //    try
    //    {
    //        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] + "\\";
    //        string buff = GVAttendee.SelectedRow.Cells[3].Text;
    //        //int buff1 = GV_Accreditation.SelectedIndex;
    //        string path = fixedpath + buff;
    //        System.IO.FileInfo file = new System.IO.FileInfo(path);

    //        if (file.Exists)
    //        {
    //            Response.Clear();
    //            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
    //            Response.AddHeader("Content-Length", file.Length.ToString());
    //            Response.ContentType = "application/octet-stream";
    //            Response.TransmitFile(file.FullName);
    //           // Response.Write(file.Name);
    //            Response.End();
    //        }
    //        else
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team." + ex.Message;
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
    //    }
    //}

    protected void GVAttendee_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //try
        //{
            if (e.CommandName == "Download")
            {
                ViewState["file"] = e.CommandArgument.ToString();
                Download_Click(e.CommandArgument.ToString());
            }
        //}
        //catch (HttpException ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        //}
        //catch (Exception ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        //}
    }
protected void Onclick_btnReferredAttendeeBulkUpload(object sender, EventArgs e)
    {
        try
        {
            string refno = string.Empty;
            if (!string.IsNullOrEmpty(Request.QueryString["REFNO"]))
            {
                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                string pageUrl = "ReferredAttendeeBulkUpload.aspx?ATTENDEEID="+refno;
                Response.Redirect(QueryStringModule.Encrypt(pageUrl),false);
            }
            else
            {
                Lblmsg.Text = "Attendee ID is not found.";
            }
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void fillGV(string refno)
    {
        OBJTNAttendeeUploadBAL = new TNAttendeeUploadBAL();
        DataTable dt1 = null;
        try
        {
            dt1 = new DataTable();
            dt1 = OBJTNAttendeeUploadBAL.LoadAttendeeDetails(refno);
            if (dt1.Rows.Count > 0 )
            {
                if (dt1.Rows[0][0].ToString() != "")
                {
                    GVAttendee.DataSource = dt1;
                    GVAttendee.DataBind();
                }
                else
                {
                    GVAttendee.Visible = false;
                }
            }
            else
            {               
                GVAttendee.Visible = false;
            }
        }
        finally
        {

        }
      
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        try
        {
            if (txtgreen.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Total No Of Attendees.";
                return false;
            }
            if (txtgreen.Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkNumeric(txtgreen.Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in Total No Of Attendees.";
                    return false;
                }
            }

            if (txtpink.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Total No Of Referred Attendees.";
                return false;
            }
            if (txtpink.Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkNumeric(txtpink.Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in Total No Of Referred Attendees.";
                    return false;
                }
            }

            if (txtorange.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter TOtal No Of Non Referred Attendees.";
                return false;
            }
            if (txtorange.Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkNumeric(txtorange.Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in Total No Of Non Referred Attendees.";
                    return false;
                }
            }

            if (FileUpload1.PostedFile.FileName.Length < 3)
            {
                Lblmsg.Text = "Please Upload Attendee Excel.";
                return false;            
            }

            int totalAttendees;
            if (!Int32.TryParse(txtgreen.Text.Trim(), out totalAttendees))
            {
                Lblmsg.Text = "Please Enter TOtal No Of Attendees in Numbers.";
                return false;
            }
            int totalAttendeesRef;
            if (!Int32.TryParse(txtpink.Text.Trim(), out totalAttendeesRef))
            {
                Lblmsg.Text = "Please Enter TOtal No Of Referred Attendees in Numbers.";
                return false;
            }
            int totalAttendeesNOnRef;
            if (!Int32.TryParse(txtorange.Text.Trim(), out totalAttendeesNOnRef))
            {
                Lblmsg.Text = "Please Enter TOtal No Of Non Referred Attendees in Numbers.";
                return false;
            }
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return true;
    }

    protected void Download_Click(string filename)
    {

        string fixedpath = ConfigurationManager.AppSettings["HCLocation"] ;
        string buff = ViewState["file"].ToString();
        //int buff1 = GV_Accreditation.SelectedIndex;
        string path = fixedpath + filename;
        System.IO.FileInfo file = new System.IO.FileInfo(path);
        if (file.Exists)
        {
            Response.Clear();
            Response.ClearContent();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            Response.AddHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/xml";
            Response.TransmitFile(file.FullName);
            Response.Flush();
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }
    #endregion

}
