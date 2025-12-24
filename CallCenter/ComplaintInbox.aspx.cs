using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CallCenter_ComplaintInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    Int16 noofdays = 60;
    HelperBAL objHelperBAL = null;
    CallCenterBAL cbal = new CallCenterBAL();
    //string payercode = "T_18193";
    string entitycode = string.Empty;
    string hospcode = string.Empty;
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        entitycode = Convert.ToString(Session["entitycode"]);
        string district= Convert.ToString(Session["District"]);
        ViewState["btnSearch"] = "N";
        if (Session["userRole"].ToString().Equals("Master Viewer"))
        {
            if (entitycode.Equals("T_18193"))
            {
                entitycode = "CC_22111";
            }
            else
            {
                entitycode = "CC_22111";
            }
        }

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
           
            if (!IsPostBack)
            {
                if (Request.QueryString["REFNO"] != null)
                {
                    hospcode = Request.QueryString["REFNO"].ToString().Trim();
                }

                lblUser.Text = "Welcome " + Session["userid"].ToString();
                ViewState["btnType"] = "all";
                FillCallCenterGridView(sender);
                int pageIndex = 0;
                if (Session["CallCenter_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["CallCenter_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
    }

    private void FillCallCenterGridView(object sender)
    {
        DataTable globalDataTable = new DataTable();
        string userrole = Session["userrole"].ToString(); string district = string.Empty;
        try
        {
            district = Session["District"].ToString();
        }
        catch (Exception ex)
        {

        }
        //string district = Session["District"].ToString();
        string btnType = ViewState["btnType"].ToString();
        string status = string.Empty;
        string FromDate = string.Empty;
        string ToDate = string.Empty;
        string moneycollect = string.Empty;
        DataTable CallCenterDt = null;
        string caseType = string.Empty;
        string EsclatedTo = string.Empty;
        try
        {

            string Cachekey = "CallCenterInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                string refno = txtComplainNo.Text.Trim();
                string comName = txtComplainName.Text.Trim();
                string mobileNo = txtMobile.Text.Trim();
                string priority = string.Empty;
                EsclatedTo = string.Empty;
                 string searchCC = ViewState["btnSearch"].ToString();
                if (ViewState["btnType"].ToString() == "unprocessed")
                {
                    caseType = "Escalated";
                }
                if (ViewState["btnType"].ToString() == "processed")
                {
                    caseType = "Resolved";
                }
                if (ViewState["btnType"].ToString() == "all")
                {
                    caseType = "Submitted";
                }
                if (hospcode.Length > 3)
                {
                    hospcode = Request.QueryString["REFNO"].ToString();                  
                    caseType = "all";
                }

                if (Request.QueryString["REFNO"] != null)
                {
                    if ((Request.QueryString["FromDt"].Length == 10) && (Request.QueryString["ToDt"].Length == 10))
                    {
                        FromDate = Request.QueryString["FromDt"].ToString().Trim();
                        ToDate = Request.QueryString["ToDt"].ToString().Trim();
                    }
                    if (Request.QueryString["Type"] != null)
                    {
                        if (Request.QueryString["Type"].ToString().Trim().Equals("Money"))
                        {
                            moneycollect = "Y";
                        }
                    }
                }


                string GetHisData = objModel_ComplaintDeatils.GetInboxData(noofdays, refno, comName, mobileNo, entitycode, status, EsclatedTo, userrole, hospcode, moneycollect, FromDate, ToDate, searchCC, caseType, district, out CallCenterDt);

                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                dgrdsearch.DataSource = CallCenterDt;
                dgrdsearch.DataBind();

            }
        }
        catch (Exception ex)
        {
            LblMsg.Text = " There is no Item to Show !!";
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        LblMsg.Text = "";
        try
        {
            if (!((txtComplainNo.Text.ToString().Length > 2) || (txtComplainName.Text.ToString().Length > 2) || (txtMobile.Text.ToString().Length > 2)))
            {
                LblMsg.Text = "Please enter search input with minimum 3 characters  !!!";
            }
            else
            {
                ViewState["btnSearch"] = "Y";
                ViewState["btnType"] = "all";
                FillCallCenterGridView(sender);
            }
        }
        catch (Exception ex)
        {
            LblMsg.Text = " There is no Item to Show !!";
        }

    }

    protected void dgrdsearch_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        string refno = string.Empty;
        string hid = string.Empty;
        string userrole = ViewState["userrole"].ToString();

        int indexOfColumn = 13;
        if (e.Row.Cells.Count > indexOfColumn)
        {
            e.Row.Cells[indexOfColumn].Visible = false;
        }
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string esclatedto = e.Row.Cells[10].Text.Trim();
            HyperLink Hlink = (HyperLink)e.Row.Cells[1].Controls[0];
            if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString() == "Open" || ((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString() == "ReOpen")
            {
                if (userrole.ToLower().Equals(esclatedto.ToLower()))
                {
                    refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString();
                    Hlink.NavigateUrl = "ComplaintNew.aspx?REFNO=" + refno;
                }
                else
                {
                    string dbuserrole = e.Row.Cells[13].Text.Trim().ToString();
                    if (dbuserrole.ToLower().Equals("callcenter executive") && dbuserrole.ToLower().Equals(userrole.ToLower()))
                    {
                        refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString();
                        Hlink.NavigateUrl = "ComplaintNew.aspx?REFNO=" + refno;
                    }
                    else
                    {
                        refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString();
                        Hlink.NavigateUrl = "ComplaintHistory.aspx?REFNO=" + refno;
                    }
                }



            }
            if (((GridView)sender).DataKeys[e.Row.RowIndex].Values[1].ToString() == "PreClosed" && userrole.ToLower().Equals("callcenter auditor"))
            {
                refno = ((GridView)sender).DataKeys[e.Row.RowIndex].Values[0].ToString();
                Hlink.NavigateUrl = "ComplaintNew.aspx?REFNO=" + refno;
            }


            // tat color
            Object ob_agevalue = DataBinder.Eval(e.Row.DataItem, "TOTAGING");
            double agevalue = 0;
            double.TryParse(Convert.ToString(ob_agevalue).Replace("&nbsp;", ""), out agevalue);
            string[] arrAgeing = ob_agevalue.ToString().Split(' ');
            if (arrAgeing.Length > 0)
            {
                int day;
                int.TryParse(Convert.ToString(arrAgeing[0]).Replace("&nbsp;", ""), out day);
                if (day > 7)
                {
                    e.Row.Cells[11].ForeColor = Color.FromArgb(255, 0, 0); //Red
                }
            }
        }
    }
    protected void btnUnprocessed_Click(object sender, EventArgs e)
    {
        ViewState["btnType"] = "unprocessed";
        FillCallCenterGridView(sender);
    }
    protected void btnProcessed_Click(object sender, EventArgs e)
    {
        ViewState["btnType"] = "processed";
        FillCallCenterGridView(sender);
    }
    protected void btnAll_Click(object sender, EventArgs e)
    {
        ViewState["btnType"] = "all";
        FillCallCenterGridView(sender);
    }

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            ViewState["btnType"] = "all";
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["CallCenter_PageIndex"] = dgrdsearch.PageIndex;
            FillCallCenterGridView(sender);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!";
        }
    }
}
