using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;


public partial class CallCenter_ComplaintInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    Int16 noofdays = 60;
    HelperBAL objHelperBAL = null;
    
    CallCenterBAL cbal = new CallCenterBAL();
    //string payercode = "T_18193";
    string entitycode = string.Empty;
    string hospcode = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        entitycode = Convert.ToString(Session["entitycode"]);
        ViewState["btnSearch"] = "N";
        if (Session["userRole"].ToString().Equals("Master Viewer"))
        {
            if (entitycode.Equals("T_18193"))
            {
                entitycode = "CC_22110";
            }
            else
            {
                entitycode = "CC_22111";
            }
        }
        ObjectDataSource1.SelectMethod = "Select";
        ObjectDataSource1.TypeName = "CallCenterInbox";
        dgrdsearch.DataSourceID = "ObjectDataSource1";
        string Cachekey = "CallCenterInbox_" + Session.SessionID;

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!(Session["userRole"].ToString().Contains("CallCenter") || Session["userRole"].ToString().Equals("Master Viewer")))
            {
                Response.Redirect("~/UserManagement/Logout.aspx");
            }
            if (Session["userRole"].ToString().Contains("CallCenter Executive"))
            {
                //lnk_NewComplaint.Visible = true;
            }
            else
            {
                //lnk_NewComplaint.Visible = false;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["REFNO"] != null)
                {
                    hospcode = Request.QueryString["REFNO"].ToString().Trim();
                }
                ComplaintType();
                txtMobile.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                ViewState["userrole"] = Session["userRole"].ToString();
                if (Session["msg"] == null)
                {
                    Session["msg"] = "";
                }
                if (Session["msg"].ToString().Length < 3)
                {
                    LblMsg.Text = "";
                }
                else
                {
                    LblMsg.Text = Session["msg"].ToString();
                    Session["msg"] = "";
                }


                lblUser.Text = "Welcome " + Session["userid"].ToString();
                ViewState["btnType"] = "unprocessed";
                FillCallCenterGridView();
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

    private void ComplaintType()
    {
        //ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataTable dtall = new DataTable();
        try
        {
            objHelperBAL = new HelperBAL();
            dt1 = objHelperBAL.getMasterTypeDate(entitycode, "H", "CCT");
            dt2 = objHelperBAL.getMasterTypeDate(entitycode, "H", "CET");
            dtall = dt1.Copy();
            dtall.Merge(dt2);
            ddlComplainType.Items.Clear();
            objHelperBAL = new HelperBAL();
            ddlComplainType.DataSource = dtall;
            ddlComplainType.DataTextField = Convert.ToString(dtall.Columns["MASTER_TYPE_DATA"]);
            ddlComplainType.DataValueField = Convert.ToString(dtall.Columns["MASTER_TYPE_DATA"]);
            ddlComplainType.DataBind();           
                
            // dropdown remove duplicate
                for (int i = 0; i < ddlComplainType.Items.Count; i++)
                {
                    ddlComplainType.SelectedIndex = i;
                    string str = ddlComplainType.SelectedItem.ToString();
                    for (int counter = i + 1; counter < ddlComplainType.Items.Count; counter++)
                    {
                        ddlComplainType.SelectedIndex = counter;
                        string compareStr = ddlComplainType.SelectedItem.ToString();
                        if (str == compareStr)
                        {
                            ddlComplainType.Items.RemoveAt(counter);
                            counter = counter - 1;
                        }
                    }
                }
                ddlComplainType.ClearSelection();
                ddlComplainType.Items.Insert(0, new ListItem("all", "0"));
                
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    private void FillCallCenterGridView()
    {
        DataTable globalDataTable = new DataTable();
        try
        {

            string Cachekey = "CallCenterInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                //string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";

                string refno = txtComplainNo.Text.Trim() ;
                string comName = txtComplainName.Text.Trim();
                string mobileNo = txtMobile.Text.Trim();
                string priority= string.Empty;
                string patName = txtPatientName.Text.Trim();
                //string status = ddlStatus.SelectedItem.Value.ToString().ToLower();
                string EsclatedTo = ddlEsclatedto.SelectedItem.Value.ToLower();
                string SourceComplaint = ddlSourceComplaint.SelectedItem.Value.ToLower();
                string complaintType = ddlComplainType.SelectedItem.Text.ToLower();

                string status = string.Empty;
                string userrole = string.Empty;
                //string hospcode = string.Empty;
                if (ViewState["btnType"].ToString() == "unprocessed")
                {
                    userrole = Session["userrole"].ToString();
                    status = "open";
                }
                if (ViewState["btnType"].ToString() == "processed")
                {
                    userrole = Session["userrole"].ToString();
                    status = "closed";
                }
                if (ViewState["btnType"].ToString() == "all")
                {
                    userrole = string.Empty;
                    status = "all";
                }
                if (hospcode.Length>3)
                {
                    //hospcode = Request.QueryString["REFNO"].ToString(); Type=Money
                    userrole = string.Empty;
                    status = "all";
                }
                string FromDate = string.Empty;
                string ToDate = string.Empty;
                string moneycollect = string.Empty;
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
                string searchCC = ViewState["btnSearch"].ToString();
                
                //LblMsg.Text = "";
                globalDataTable = cbal.GetCallcenterInbox(noofdays, refno, comName, mobileNo, patName, entitycode, status, EsclatedTo, SourceComplaint, complaintType, userrole, hospcode, moneycollect, FromDate, ToDate, searchCC);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                
            }
            if (globalDataTable.Rows.Count < 1)
                {
                    LblMsg.Text = " There is no Item to Show !!";
                }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
   


    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        LblMsg.Text = "";
        if ( !( (txtComplainNo.Text.ToString().Length > 2) || (txtComplainName.Text.ToString().Length > 2) || (txtMobile.Text.ToString().Length > 2) || (txtPatientName.Text.ToString().Length > 2) || (ddlEsclatedto.SelectedIndex ==0) || (ddlSourceComplaint.SelectedIndex == 0) || (ddlComplainType.SelectedIndex == 0)))
        {
            LblMsg.Text = "Please enter search input with minimum 3 characters  !!!";
        }
        else
        {
            ViewState["btnSearch"] = "Y";
            ViewState["btnType"] = "all";
            FillCallCenterGridView();
        }
    }
    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "CallCenterInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillCallCenterGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["CallCenter_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LblMsg.Text ="dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {            
            LblMsg.Text = "dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!";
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
        LblMsg.Text = "";
        ViewState["btnType"]="unprocessed";
        FillCallCenterGridView();
    }
    protected void btnProcessed_Click(object sender, EventArgs e)
    {
        LblMsg.Text = "";
        ViewState["btnType"] = "processed";
        FillCallCenterGridView();
    }
    protected void btnAll_Click(object sender, EventArgs e)
    {
        LblMsg.Text = "";
        ViewState["btnType"] = "all";
        FillCallCenterGridView();
    }
}
