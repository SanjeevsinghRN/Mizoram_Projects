using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
//using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class Expenditure_ExpensesInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    Err_Log appErr = new Err_Log();
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    //HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    ExpenditureBAL objExpenBAL = new ExpenditureBAL();
    //Int16 noofdays = 60;
    string hospcode = string.Empty;
    string entitycode = string.Empty;
    string userid = string.Empty;
    string servicetype = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //string FromDate = Request.Form["txtFromDate"];
        //txtFromDate.Text = FromDate;
        //string ToDate = Request.Form["txtToDate"];
        //txtToDate.Text = ToDate; 
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                string entityType = Session["entitytype"].ToString();
                //if (entityType != "H")
                //{
                //    Response.Redirect("~/hConnect/Logout.aspx");
                //}
                //if (entityType == "H")
                //{
                //    if (!(Session["hospOwnertype"].ToString().ToLower() == "government"))
                //    {
                //        Response.Redirect("~/hConnect/Logout.aspx");
                //    }
                //}
                //entitycode = "T_18193";
                message.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                //ObjectDataSource1.SelectMethod = "Delete";
                ObjectDataSource1.TypeName = "ExpensesInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1";
                string Cachekey = "ExpensesInbox_" + Session.SessionID;
                if (!IsPostBack)
                {

                    if (Request.QueryString["REF"] != null)
                    {

                        //DateTime fromDates = DateTime.Now;
                        //string fromDateyears = fromDates.AddDays(-15).ToString("dd/MM/yyyy");
                        //txtFromDate.Value = fromDateyears;
                        //string toDates = DateTime.Now.ToString("dd/MM/yyyy");
                        //txtToDate.Value = toDates;
                        txtFromDate.Value = Request.QueryString["FromDt"].ToString().Trim();
                        txtToDate.Value = Request.QueryString["ToDt"].ToString().Trim();
                    }

                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton2.UniqueID;
                    //hospcode = Session["entitycode"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);                    

                    if (Convert.ToString(Session["msg"]).Length < 3)
                    {
                        LBLmsg.Text = "";
                    }
                    else
                    {
                        LBLmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                        Cache.Remove(Cachekey);
                    }
                    if (entityType.Equals("T"))
                    {
                        FillAllTpa();
                        if (ddltpa.Items.FindByValue(Session["entitycode"].ToString()) != null)
                        {
                            ddltpa.ClearSelection();
                            ddltpa.Items.FindByValue(Session["entitycode"].ToString()).Selected = true;
                            ddltpa.Enabled = false;
                        }
                    }
                    else
                    {
                        getaffTPA(userid);
                    }
                    Cache.Remove(Cachekey);  
                    FillExpensesGridView();
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["Expenses_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["Expenses_PageIndex"]);
                }
                else
                {
                    pageIndex = 0;
                }
                dgrdsearch.PageIndex = pageIndex;
            }
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    private void FillAllTpa()
    {
        DataTable tempDt = null;
        try
        {
            tempDt = (DataTable)Application["AllTPA"];
            ddltpa.DataSource = tempDt;
            ddltpa.DataTextField = Convert.ToString(tempDt.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "  All ");

        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    }
    

    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "Expenses_Inbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillExpensesGridView();
            }

            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["Expenses_PageIndex"] = dgrdsearch.PageIndex;
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            string refno = string.Empty;
            string hid = string.Empty;
            int indexOfColumn = 7;
            if (e.Row.Cells.Count > indexOfColumn)
            {
                e.Row.Cells[indexOfColumn].Visible = false;
            }


            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink Hlink = (HyperLink)e.Row.Cells[9].Controls[0];
                string str_submitDate = e.Row.Cells[7].Text.Trim();
                DateTime submit_dt = DateTime.Parse(str_submitDate);
                DateTime btnEdit_Time = submit_dt.AddMinutes(120);
                if (btnEdit_Time < DateTime.Now)
                {
                    Hlink.Visible = false;
                    ////e.Row.Cells[9].Visible = false;
                    e.Row.Cells[10].Text = "";
                }
                else
                {
                    string entityType = Session["entitytype"].ToString();
                    if (entityType.Equals("T") || e.Row.Cells[2].Text.Trim().Equals("Funds Received"))
                    {
                        Hlink.Visible = false;
                        ////e.Row.Cells[9].Visible = false;
                        e.Row.Cells[10].Text = "";
                    }
                    //else if ((e.Row.RowState != DataControlRowState.Edit))
                    //{
                    //    LinkButton oButton = default(LinkButton);
                    //    oButton = (LinkButton)e.Row.Cells[10].Controls[0];
                    //    oButton.OnClientClick = "if (confirm(\"Are you sure you wish to Delete?\") == false) return;";

                    //    string buff = (string)DataBinder.Eval(e.Row.DataItem, "REFNO");
                    //    //((LinkButton)e.Row.FindControl("lblRemarks")).CommandArgument = buff;
                    //    ((LinkButton)e.Row.Cells[10].Controls[0]).CommandArgument = buff;
                    //}
                }  
            }
            
        }
    }

    protected void dgrdsearch_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string type = e.CommandName.ToString().Trim();
            
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("dgrdsearch_OnRowCommand ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    private void FillExpensesGridView()
    {
        DataTable globalDataTable = new DataTable();
        try
        {

            string Cachekey = "ExpensesInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                string category = string.Empty;
                string subcategory=string.Empty;
                //string subcategory1 = string.Empty;
                string FromDate = string.Empty;
                string ToDate = string.Empty;
                if (ddlCategory.SelectedIndex > 0)
                {
                    category= ddlCategory.SelectedItem.Text.Trim();
                }
                if (ddlSubCategory.SelectedIndex > 0)
                {
                    subcategory = ddlSubCategory.SelectedItem.Text.Trim();
                }
                if (ddlSubCategory1.SelectedIndex > 0)
                {
                    subcategory = ddlSubCategory1.SelectedItem.Text.Trim();
                }
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    ToDate = txtToDate.Value.Trim();
                }
                entitycode = ddltpa.SelectedValue.ToString().Trim();
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Equals("Expenditure Viewer DME"))
                {
                    servicetype = "DME";
                }
                else if (userRole.Equals("Expenditure Viewer DMS"))
                {
                    servicetype = "DMS";
                }
                else if (userRole.Equals("Expenditure Viewer DPH"))
                {
                    servicetype = "DPH";
                }
                else if (userRole.Equals("Expenditure Viewer") || userRole.Equals("Master Viewer"))
                {
                    servicetype = "All";
                }
                if (Request.QueryString["REF"] != null && servicetype.Length > 0)
                {
                    userid = string.Empty;
                    hospcode = Request.QueryString["REF"].ToString();
                }
                else
                {
                    //userid = Session["userid"].ToString();
                    userid = string.Empty;
                    hospcode = Session["entitycode"].ToString();
                }

                //string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                globalDataTable = objExpenBAL.GetExpensesInbox(userid, entitycode, hospcode, category, subcategory,  FromDate, ToDate, servicetype);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                ViewState["Exceldt"] = globalDataTable;
            }
            if (globalDataTable.Rows.Count < 1)
            {
                //LblMsg.Text = " There is no Item to Show !!";
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
    protected void dgrdsearch_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string userid = Session["userid"].ToString();
        try
        {
            if (e.CommandName == "Delete")
            {
                string categoryID = Convert.ToString(e.CommandArgument);
                objExpenBAL.DeleteExpenses(categoryID, userid);
                //FillExpensesGridView();
                Response.Redirect("ExpensesInbox.aspx");
            }

            ////if (e.CommandName == "Download")
            ////{
            ////    string filename = e.CommandArgument.ToString();
            ////    Download_Click(filename);
            ////}
        }
        catch (Exception ex)
        {
        }
 
    }
    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlSubCategory.SelectedIndex = 0;
        ddlSubCategory1.SelectedIndex = 0;
        if (ddlCategory.SelectedValue.ToString().Equals("0"))
        {
            //ddlSubCategory.Visible = false;
            //ddlSubCategory1.Visible = false;
            //LblSubCategory.Visible = false;
            ddlSubCategory.Visible = true;
            ddlSubCategory1.Visible = false;
            ddlSubCategory.Enabled = false;
            ddlSubCategory1.Visible = false;
            LblSubCategory.Visible = true;   
        }
        else if (ddlCategory.SelectedValue.ToString().Equals("1"))
        {
            //ddlSubCategory.Visible = false;
            //ddlSubCategory1.Visible = false;
            //LblSubCategory.Visible = false; 
            ddlSubCategory.Visible = true;
            ddlSubCategory1.Visible = false; 
            ddlSubCategory.Enabled = false;
            ddlSubCategory1.Visible = false;
            LblSubCategory.Visible = true;   
        }
        else if (ddlCategory.SelectedValue.ToString().Equals("2"))
        {
            ddlSubCategory.Visible = true;
            ddlSubCategory.Enabled = true;
            ddlSubCategory1.Visible = false;
            LblSubCategory.Visible = true;   
        }
        else if (ddlCategory.SelectedValue.ToString().Equals("3"))
        {
            ddlSubCategory.Visible = false;
            ddlSubCategory1.Visible = true;
            LblSubCategory.Visible = true;   
        }
        else
        {
            //ddlSubCategory.Visible = false;
            //ddlSubCategory1.Visible = false;
            //LblSubCategory.Visible = false; 
            ddlSubCategory.Visible = true;
            ddlSubCategory1.Visible = false;
            ddlSubCategory.Enabled = false;
            ddlSubCategory1.Visible = false;
            LblSubCategory.Visible = true; 
        }  
    }

    private void getaffTPA(string userid)
    {
        string entitycode = Session["entitycode"].ToString(); //hospOdr["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT = null;
        string selectQuery = "";
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {
            getAffTPAdT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode); //Helper.GetDataTableGiveSql(selectQuery);//new DataTable();
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(45));
            }
            else
            {
                getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            }
            ddltpa.DataSource = getAffTPAdT;
            ddltpa.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "All");
        }
        finally
        {
            if (getAffTPAdT != null) { getAffTPAdT.Dispose(); }
            objNewEntityBAL = null;
        }
    }
    //protected void dgrdsearch_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string filename = dgrdsearch.SelectedRow.Cells[0].Text;
    //        Download_Click(filename);
    //    }
         
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        //LblMsg.Text = Err_Text;
    //        appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        //LblMsg.Text = Err_Text;
    //        appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
    //    }
    //}

    protected void LblDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            Download_Click(filename);
        }
        catch (HttpException ex)
        {
            //LblInfrafacilities.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            //LblInfrafacilities.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("EXPENDITURE", filename);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }

    protected void dgrdsearch_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUpload = e.Row.Cells[8].FindControl("lnkDownload") as LinkButton;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
        }
    }


    protected void Expandmis_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        soDt = (DataTable)ViewState["Exceldt"];
        try
        {
            //soDt = searchResult("expandedMis");
            soDt = (DataTable)ViewState["Exceldt"];
            oDt = new DataTable();
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref No.";
            oDt.Columns["GH_SERVICE"].ColumnName = "Service";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital Name";
            oDt.Columns["HOSPITAL_ZONE"].ColumnName = "District";
            oDt.Columns["HOSPITAL_DEPARTMENT"].ColumnName = "Department";
            oDt.Columns["createdDATE"].ColumnName = "Entered Date";
            oDt.Columns["EXPENSECATEGORY"].ColumnName = "Category";
            oDt.Columns["SUBCATEGORY"].ColumnName = "Sub Category";            
            oDt.Columns["Dates"].ColumnName = "Cheque Date";
            oDt.Columns["CHEQUENO"].ColumnName = "Cheque No.";
            oDt.Columns["EXPENSEAMOUNT"].ColumnName = "Amount";
            oDt.Columns["ISSUEDTOWHOM"].ColumnName = "Issued to Whom";
            oDt.Columns["REMARKS"].ColumnName = "Remarks"; 
            oDt.Columns["NOOFBED"].ColumnName = "No of Beds";
            oDt.Columns["PRO_ITEM"].ColumnName = "Item";
            oDt.Columns["PRO_STATUS"].ColumnName = "Status";
            oDt.Columns["PRO_APP_FUNDSTRANSFER"].ColumnName = "Funds Transfer";
            oDt.Columns["PRO_APP_FTDATE"].ColumnName = "Funds Transfer Date";
            oDt.Columns["PRO_APP_TRANSFERBACK"].ColumnName = "Amount Transferred Back";
            oDt.Columns["PRO_APP_TBDATE"].ColumnName = "Transferred Back Date";
            oDt.Columns["PRO_DEN_DATE"].ColumnName = "Denied Date";
            oDt.Columns["PRO_DEN_REMARKS"].ColumnName = "Denied Remarks";
            oDt.Columns["CHEQUETYPE"].ColumnName = "Cheque Type";

            oDt.Columns["TransferDistrict"].ColumnName = "Transfer / Received District";
            oDt.Columns["TransferHospital"].ColumnName = "Transfer / Received Hospital";
            oDt.Columns["TransferDepartment"].ColumnName = "Transfer / Received Department";

            oDt.Columns["EXPENSES_FILE"].ColumnName = "	Upload Resolution file";

            oDt.Columns.Remove("DATES1");
            oDt.Columns.Remove("migrateddb");
            objHelperBAL = new HelperBAL();
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }
    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + oDt.TableName + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr style='font-weight:bold'>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        }
        sb.Append("</tr>");
        //Items 
        double number;
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                if (i == 7)
                {
                    if (double.TryParse(oDt.Rows[x][i].ToString(), out number))
                    {
                        if (Convert.ToString(oDt.Rows[x][i]).Length > 5) //Why we are checking for length > 15//Beacuse after 15 digit xls Will Concate multiple '0'
                        {
                            sb.Append("<td>" + "`" + oDt.Rows[x][i] + "</td>");//adding apostrophe to convert as string 
                        }
                        else
                        {
                            sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                        }
                    }
                    else
                    {
                        sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                    }
                }
                else if (double.TryParse(oDt.Rows[x][i].ToString(), out number))
                {
                    if (Convert.ToString(oDt.Rows[x][i]).Length > 10) //Why we are checking for length > 15//Beacuse after 15 digit xls Will Concate multiple '0'
                    {
                        sb.Append("<td>" + "`" + oDt.Rows[x][i] + "</td>");//adding apostrophe to convert as string 
                    }
                    else
                    {
                        sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                    }
                }
                else
                {
                    sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
                }
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }
    protected void btnsearch_ServerClick(object sender, EventArgs e)
    {
        if (txtFromDate.Value.Length == 0 && txtToDate.Value.Length == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the dates !!');", true);
            return;
        }
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {
            string Cachekey = "ExpensesInbox_" + Session.SessionID;
            Cache.Remove(Cachekey);
            FillExpensesGridView();
        }
        catch (HttpException ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LBLmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnsearch_ServerClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }
}