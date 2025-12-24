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
using System.Threading;

public partial class PPN_TPA_UI_CaseWithHeld : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    PreAuthBAL objPreAuthBAL = null;  
    int CacheExp = 5;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion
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

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "CaseWithHeldDt";
                GVLock.DataSourceID = "ObjectDataSource1";

                string userRole = Convert.ToString(Session["userRole"]);
                message.Text = "";
                if (!IsPostBack)
                {
                    if (Session["msg"]!= null && Session["msg"].ToString().Length > 3)
                    {
                        string Cachekey = "CaseWithHeld_" + Session.SessionID;
                        if (Cache[Cachekey] != null)
                        {
                            Cache.Remove(Cachekey);
                        }
                        message.Text = Session["msg"].ToString();

                    }
                    FillPreAuthGridView("");

                }
                if (userRole.Equals("Viewer"))
                {
                    btnNewCaseWithHold.Visible = false;
                    GVLock.Columns[8].Visible = false;

                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            Session["msg"] = "";
        }

    }

    protected void GVLock_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnk = e.Row.FindControl("lnkbtnLock") as LinkButton;
                LinkButton lnkrefno = e.Row.FindControl("lnkbtnRefNO") as LinkButton;
                lnk.CommandArgument = e.Row.RowIndex.ToString();
                lnkrefno.CommandArgument = e.Row.RowIndex.ToString();
                if (lnk.ToolTip.ToString() == "Y")
                {
                    lnk.Text = "Release";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("GVLock_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("GVLock_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GVLock_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string refno = "";
        try
        {          
            if (e.CommandName == "Unlock")
            {
                int index = Convert.ToInt16(e.CommandArgument.ToString());
                LinkButton lnkunlock = GVLock.Rows[index].FindControl("lnkbtnRefNO") as LinkButton;
                refno = lnkunlock.Text;                
                ViewState["Index"] = refno;
                ModalPopupExtender3.Show();
            }
            if (e.CommandName == "RefID")
            {
                int refindex = Convert.ToInt16(e.CommandArgument.ToString());

                LinkButton lnk = GVLock.Rows[refindex].FindControl("lnkbtnRefNO") as LinkButton;
                refno = lnk.Text;
                ViewState["Index"] = refno;
                string urlpath = QueryStringModule.Encrypt("CaseWithHeldHistory.aspx?REFNO=" + refno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + urlpath + "');", true);
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("GVLock_RowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("GVLock_RowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            HelperBAL objhelperBAL = new HelperBAL();
            string specialCharError = objhelperBAL.SpecialCharacterErrorMsg();
            if (Textsearch.Text.Length <= 2)
            {
                message.Text = "Please Enter minimum 3 characters to Serach";
            }
            if (Textsearch.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                message.Text = specialCharError + " in Search input.";
                return;
            }
            else
            {
                FillPreAuthGridView("");
            }

            //if (Textsearch.Text.Length > 2)
            //{
            //    FillPreAuthGridView("");
            //}
            //else
            //{
            //    message.Text = "Please Enter minimum 3 characters to Serach";
            //}
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("Btnsearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnNewCaseWithHold_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("NewCaseWithHold.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnNewCaseWithHold_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnNewCaseWithHold_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnAuditTrail_Click(object sender, EventArgs e)
    {
        try
        {
            GVLock.Columns[5].Visible=true;
            GVLock.Columns[6].Visible=true;
            GVLock.Columns[7].Visible = true;
            GVLock.Columns[8].Visible = false;
            FillPreAuthGridView("Audit Trail");
            message.Text = "Case Withheld Audit Trail";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnAuditTrail_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("btnAuditTrail_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnCancelPreauth1_Click(object sender, EventArgs e)
    {
        objPreAuthBAL = new PreAuthBAL();
        string userid = Convert.ToString(Session["userid"]);
        string refno = "";
        string UnlockedRemarks="";
        try
        {

            HelperBAL objhelperBAL = new HelperBAL();
            string specialCharError = objhelperBAL.SpecialCharacterErrorMsg();
            if (TxtCancelRemarks.Text.Length <= 2)
            {
                message.Text = "Please Enter minimum 3 characters in remarks";
            }
            if (TxtCancelRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtCancelRemarks.Text.Trim()))
            {
                message.Text = specialCharError + " in Remarks.";
                return;
            }
            else
            {
                if (ViewState["Index"].ToString() != "")
                {
                    refno = Convert.ToString(ViewState["Index"]);
                    UnlockedRemarks = TxtCancelRemarks.Text;
                    objPreAuthBAL.upadteLockDetails(refno, userid, UnlockedRemarks);
                    message.Text = "Case " + refno + " has been Relaesed by " + userid;
                    FillPreAuthGridView("");
                }
            }

            
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelPreauth1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            message.Text = Err_Text;
            appErr.Err_Log_Write("BtnCancelPreauth1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally 
        {
            ViewState["Index"] = "";
            TxtCancelRemarks.Text = "";
        }
    }

  #region PRIVATE METHODS

    private void FillPreAuthGridView(string type)
    {
        string Entitycode = Session["entitycode"].ToString();
        objPreAuthBAL = new PreAuthBAL();
        DataTable globalDataTable = null;
        try
        {
            string strSrch = Textsearch.Text.Trim();
            globalDataTable = objPreAuthBAL.CheckLock(Entitycode, strSrch, type);
            string Cachekey = "CaseWithHeld_" + Session.SessionID;
            Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            //oDt = (DataTable)ViewState["Exceldt"];
            string cachkey = "CaseWithHeld_" + Session.SessionID;
            soDt = (DataTable)Cache[cachkey];
            if (soDt == null)
            {
                return;
            }
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("REFNO1"))
            {
                oDt.Columns.Remove("REFNO1");
            }
            if (oDt.Columns.Contains("LOCKHID1"))
            {
                oDt.Columns.Remove("LOCKHID1");
            }
            if (oDt.Columns.Contains("LOCKHID"))
            {
                oDt.Columns.Remove("LOCKHID");
            }
            if (oDt.Columns.Contains("ENTITYCODE"))
            {
                oDt.Columns.Remove("ENTITYCODE");
            }
            if (oDt.Columns.Contains("LOCKENABLE"))
            {
                oDt.Columns.Remove("LOCKENABLE");
            }
            if (oDt.Columns.Contains("LOCKEDTIME"))
            {
                oDt.Columns.Remove("LOCKEDTIME");
            }
            if (oDt.Columns.Contains("UNLOCKEDTIME"))
            {
                oDt.Columns.Remove("UNLOCKEDTIME");
            }
            if (oDt.Columns.Contains("CASETYPE1"))
            {
                oDt.Columns.Remove("CASETYPE1");
            }

            if (oDt.Columns.Contains("LOCKEDBY"))
            {
                oDt.Columns["LOCKEDBY"].ColumnName = "Withheld By";
            }
            if (oDt.Columns.Contains("LOCKEDREMARKS"))
            {
                oDt.Columns["LOCKEDREMARKS"].ColumnName = "Withheld Remarks";
            }
            if (oDt.Columns.Contains("LOCKEDTIME1"))
            {
                oDt.Columns["LOCKEDTIME1"].ColumnName = "Withheld Time";
            }
            if (oDt.Columns.Contains("LOCKEDBY"))
            {
                oDt.Columns["LOCKEDBY"].ColumnName = "Withheld By";
            }
            if (oDt.Columns.Contains("LOCKEDREMARKS"))
            {
                oDt.Columns["LOCKEDREMARKS"].ColumnName = "Withheld Remarks";
            }
            if (oDt.Columns.Contains("UNLOCKEDTIME1"))
            {
                oDt.Columns["UNLOCKEDTIME1"].ColumnName = "Released Time";
            }
            if (oDt.Columns.Contains("UNLOCKEDBY"))
            {
                oDt.Columns["UNLOCKEDBY"].ColumnName = "Released By";
            }
            if (oDt.Columns.Contains("UNLOCKEDREMARKS"))
            {
                oDt.Columns["UNLOCKEDREMARKS"].ColumnName = "Released Remarks";
            }
            if (oDt.Columns.Contains("CASETYPE"))
            {
                oDt.Columns["CASETYPE"].ColumnName = "Case Type";
            }
            if (oDt.Columns.Contains("REFNO"))
            {
                oDt.Columns["REFNO"].ColumnName = "Ref ID";
            }

            HelperBAL objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            message.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    #endregion

}
