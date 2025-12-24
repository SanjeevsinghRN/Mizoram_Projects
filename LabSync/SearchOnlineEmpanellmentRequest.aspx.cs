using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using RN.CLAIM_MODEL;

public partial class LabSync_SearchOnlineEmpanellmentRequest : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HEM_Model objSearchEmpanelmentDetails = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["msg"] != null)
                {
                    Lblmsg.Text = Session["msg"].ToString();
                    BtnShow.Visible = false;
                    BtnAddHos.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void BtnShow_Click(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            SearchEmpanelmentdata();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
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
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void GV_EmpanelmentSearch_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        string refno = string.Empty;
        string hid = string.Empty;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label lblStatus = (Label)e.Row.FindControl("lblRegistrationStatus");
            bool isApproved = DataBinder.Eval(e.Row.DataItem, "IsRegistrationApproved") != DBNull.Value && Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsRegistrationApproved"));
            bool isRejected = DataBinder.Eval(e.Row.DataItem, "IsRegistrationRejected") != DBNull.Value && Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsRegistrationRejected"));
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
            LinkButton LBApprovalLetter = (LinkButton)e.Row.FindControl("LBApprovalLetter");
            LBApprovalLetter.CommandArgument = e.Row.RowIndex.ToString();
          
            HyperLink Hlink = (HyperLink)e.Row.Cells[0].Controls[0];
            //if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString() == "DRAFT")
            //{
                refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[2].ToString();
                hid = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString();
            //ViewState["refno1"] = refno;
            //Hlink.NavigateUrl = "HospitalEmpanelmentReq.aspx?refno=" + refno + "&HID=" + hid + "&Userid='Hospital'";
            //Hlink.NavigateUrl = "~/HospEmpanel/Stage1.aspx?refno=" + refno + "&HID=" + hid;

            if (isRejected || isPending)
            {
                Hlink.NavigateUrl = "~/HospEmpanel/HEM_RegistrationDetails.aspx?refno=" + refno + "&HID=" + hid;
            }
            else
            {
                Hlink.NavigateUrl = "~/HospEmpanel/Stage1.aspx?refno=" + refno + "&HID=" + hid;
            }
            //}
            string status = e.Row.Cells[2].Text;

            if (status.Equals("NEED MORE INFO") || status.Equals("DENIED") || status.Equals("APPROVED") || status.Equals("CANCELLED") || status.Equals("VALIDATED"))
            {
                LBApprovalLetter.Visible = true;
            }

            Hlink.NavigateUrl = QueryStringModule.Encrypt(Hlink.NavigateUrl);
          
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
                string status = GV_EmpanelmentSearch.Rows[index].Cells[2].Text ;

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
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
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
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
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
                BtnShow.Visible = true;
                Btn_OTP.Visible = false;
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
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
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    #endregion 


    #region PRIVATE METHODS

    private void Download_Click()
    {
        //System.IO.FileInfo returnFile = fBAL.downloadFiles("PREAUTH", GV_EmpanelmentSearch.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = GV_EmpanelmentSearch.SelectedRow.Cells[0].Text;
        //  int buff1 = GridViewShowUploadedFiles.SelectedIndex;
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

    public void SearchEmpanelmentdata()
    {
        DataTable dt = null;
        objSearchEmpanelmentDetails = new HEM_Model();
        try
        {
            if (finalvalidation())
            {
                dt = new DataTable();
                string Refno = TxtApptId.Text.Trim();
                string CEOMobile = TxtMobile.Text.Trim();
                string CEOEmail = TxtCEOemail.Text.Trim();
                string EntityREGNo = "";//TxtEntityRegNo.Text.Trim();
                string EntityPANNo= string.Empty;
                dt = objSearchEmpanelmentDetails.SearchEmpanelmentdata(Refno, CEOMobile, CEOEmail, EntityPANNo, EntityREGNo);
                if (dt.Rows.Count > 0)
                {
                    BtnAddHos.Visible = true;
                    GV_EmpanelmentSearch.DataSource = dt;
                    GV_EmpanelmentSearch.DataBind();

                    string reg_ref_no = dt.Rows[0]["refno"].ToString();
                    if (string.IsNullOrEmpty(reg_ref_no))
                    {
                        Lblmsg.Text = "Invalid Details...!";
                    }
                    if (reg_ref_no != Refno)
                    {
                        Lblmsg.Text = "Invalid Reference Number.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    public bool finalvalidation()
    {
        long num;
        if (TxtMobile.Text.Trim().Length > 0)
        {
            if ((TxtMobile.Text.Trim().Length > 0) && (!Int64.TryParse(TxtMobile.Text.Trim(), out num)))
            {
                Lblmsg.Text = "Please Enter Mobile No. In Number.";
                return false;
            }
            else if (TxtMobile.Text.Trim().Length > 0 && TxtMobile.Text.Trim().Length < 10)
            {
                Lblmsg.Text = "Please Enter Mobile No.(10 digit).";
                return false;
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter Mobile No.";
            return false;
        }
        if (TxtCEOemail.Text.Length == 0)
        {
            Lblmsg.Text = "Please Enter Employee Email ID.";
            return false;
        }
        else
        {
            var email = TxtCEOemail.Text.Trim();
            var emailRegex = new System.Text.RegularExpressions.Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

            if (!emailRegex.IsMatch(email))
            {
                Lblmsg.Text = "Please Enter a Valid Email ID.";
                return false;
            }
        }
        if (TxtApptId.Text.Trim().Length > 0)
        {
            if (TxtApptId.Text.Trim().Length < 5)
            {
                Lblmsg.Text = "Please Enter Empanellment Request Ref.Id.";
                return false;
            }
        }
        //if (TxtEntityRegNo.Text.Trim().Length > 0)
        //{
        //    if (TxtEntityRegNo.Text.Trim().Length < 5)
        //    {
        //        Lblmsg.Text = "Please Enter Entity Registration No.";
        //        return false;
        //    }
        //}
        return true;
    }


    //public bool finalvalidation()
    //{
    //    int count = 0;
    //    long num;
    //    if (TxtMobile.Text.Trim().Length > 0)
    //    {
    //        count = count + 1;
    //    }
    //    if (TxtCEOemail.Text.Trim().Length > 0)
    //    {
    //        count = count + 1;
    //    }
    //    //if (TxtEntityPAN.Text.Trim().Length > 0)
    //    //{
    //    //    count = count + 1;
    //    //}
    //    if (TxtEntityRegNo.Text.Trim().Length > 0)
    //    {
    //        count = count + 1;
    //    }

    //    if (TxtApptId.Text.Trim().Length < 5)
    //    {
    //        Lblmsg.Text = "Please Enter Empanellment Request Ref.Id.";
    //        return false;
    //    }

    //    else if (count < 2)
    //    {
    //        Lblmsg.Text = "Please Enter at least Two More fields Data.";
    //        return false;
    //    }
    //    else if ((TxtMobile.Text.Trim().Length > 0) && (!Int64.TryParse(TxtMobile.Text.Trim(), out num)))
    //    {
    //        Lblmsg.Text = "Please Enter Mobile No. In Number.";
    //        return false;
    //    }
    //    else if (TxtMobile.Text.Trim().Length > 0 && TxtMobile.Text.Trim().Length < 10)
    //    {
    //        Lblmsg.Text = "Please Enter Mobile No.(10 digit).";
    //        return false;
    //    }
    //    else
    //    {
    //        return true;
    //    }
    //}

    //private void GetNewsFromDB()
    //{

    //    //DataTable HospNewsDT = (DataTable)Application["NewsHospital"];
    //    //string strScrolling = "";
    //    //HtmlTableCell cellScrolling = new HtmlTableCell();
    //    //strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='up'  align='center' scrollamount='1'  width='99%' height='50px'>";

    //    //if (HospNewsDT != null)
    //    //{
    //    //    foreach (DataRow dr in HospNewsDT.Rows)
    //    //    {
    //    //        strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font><br><br>";
    //    //    }

    //    //    strScrolling = strScrolling + "</Marquee>";
    //    //    cellScrolling.InnerHtml = strScrolling;
    //    //    rowScrolling.Cells.Add(cellScrolling);
    //    //}

    //    string etype = "";
    //    DataTable HospNewsDT = null;
    //    DataTable ImportantNews = null;
    //    DataTable RegularNews = null;
    //    try
    //    {
    //        string entitytype = Convert.ToString(Session["entitytype"]);
    //        string userrole = Convert.ToString(Session["userRole"]);
    //        string userid = Convert.ToString(Session["userid"]);
    //        string entitycode = Convert.ToString(Session["entitycode"]);
    //        if (entitytype.Equals("T"))
    //        {
    //            etype = "TPA";
    //        }
    //        else if (entitytype.Equals("H"))
    //        {
    //            etype = "HOSPITAL";
    //        }
    //        if (Application["NewsHospital"] == null)
    //        {
    //            Application["NewsHospital"] = objPreAuth.GetNewsForTPA();
    //        }
    //        if (Session["ImportantNews"] == null)
    //        {
    //            Session["ImportantNews"] = objUserNewsPublishBAL.GetImportantNews(etype, userrole, entitycode);
    //        }
    //        if (Session["RegularNews"] == null)
    //        {
    //            Session["RegularNews"] = objUserNewsPublishBAL.GetRegularNews(etype, userrole, entitycode);
    //        }
    //        HospNewsDT = (DataTable)Application["NewsHospital"];
    //        ImportantNews = (DataTable)Session["ImportantNews"];
    //        RegularNews = (DataTable)Session["RegularNews"];
    //        string strScrolling = "";
    //        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
    //        foreach (DataRow dr in HospNewsDT.Rows)
    //        {
    //            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font>";
    //        }
    //        strScrolling = strScrolling + "</Marquee>";
    //        cellScrolling.InnerHtml = strScrolling;

    //        strScrolling = "";
    //        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
    //        if (ImportantNews.Rows.Count == 0)
    //        {
    //            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "" + "</a>&nbsp;&nbsp;</font>";
    //        }
    //        else
    //        {
    //            foreach (DataRow dr in ImportantNews.Rows)
    //            {
    //                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
    //            }
    //        }
    //        strScrolling = strScrolling + "</Marquee>";
    //        cellScrollImp.InnerHtml = strScrolling;

    //        strScrolling = "";
    //        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
    //        if (RegularNews.Rows.Count == 0)
    //        {
    //            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='white'>" + "" + "</a>&nbsp;&nbsp;</font>";
    //        }
    //        else
    //        {
    //            foreach (DataRow dr in RegularNews.Rows)
    //            {
    //                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='red'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
    //            }
    //        }
    //        strScrolling = strScrolling + "</Marquee>";
    //        cellScrollReg.InnerHtml = strScrolling;

    //        strScrolling = "";
    //        int intImpNews = objUserNewsPublishBAL.GetNumberOfImportantNews(etype, userrole, userid, entitycode);
    //        int intReg = objUserNewsPublishBAL.GetNumberOfRegularNews(etype, userrole, userid, entitycode);
    //        strScrolling = "Unread News </br></br>Important= " + intImpNews + "</br></br> Regular =" + intReg;
    //        td_NewsPneding.InnerHtml = strScrolling;

    //        strScrolling = "";
    //        string strScroll = "Important News </br></br> Regular News</br></br> HS News";
    //        strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2px' color='#1b6599'>" + strScroll + "</a>&nbsp;&nbsp;</font>";
    //        td_News.InnerHtml = strScrolling;
    //    }
    //    finally
    //    {
    //        if (HospNewsDT != null) HospNewsDT.Dispose();
    //        if (ImportantNews != null) ImportantNews.Dispose();
    //        if (RegularNews != null) RegularNews.Dispose();
    //    }
    //}

    #endregion

}