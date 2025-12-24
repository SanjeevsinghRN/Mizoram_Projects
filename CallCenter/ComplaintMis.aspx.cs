using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CallCenter_ComplaintMis : System.Web.UI.Page
{
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    string payercode = "T_18193";
    string entitycode = string.Empty;
    Err_Log appErr = new Err_Log();
    CallCenterBAL cbal = new CallCenterBAL();
    Int32 NoofDays = 15;
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    Common_Model objModel_Common = new Common_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            entitycode = Convert.ToString(Session["entitycode"]);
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
            if (!(Session["userRole"].ToString().Contains("CallCenter") || Session["userRole"].ToString().Equals("Master Viewer")))
            {
                Response.Redirect("~/UserManagement/Logout.aspx");
            }
            if (Session["userRole"].ToString().Contains("CallCenter Executive"))
            {
                lnk_NewComplaint.Visible = true;
            }
            else
            {
                lnk_NewComplaint.Visible = false;
            }
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "CallCenter_Mis";
            MisGridView.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                lblUser.Text = "Welcome " + Session["userid"].ToString();
                FillZone();
                Master_Data();
            }
        }
    }
    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        try
        {
            ddlDistrict.Items.Clear();
            //ddlPatDistrict.Items.Clear();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            ddlDistrict.Items.Insert(i, "Select District");
            ddlDistrict.Items[i].Value = "0";
            //ddlPatDistrict.Items.Insert(i, "Select District");
           // ddlPatDistrict.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrict.Items[i + 1].Value = Zonename[i];
                        //ddlPatDistrict.Items.Insert(i + 1, Zonename[i]);
                        //ddlPatDistrict.Items[i + 1].Value = Zonename[i];
                    }
                    ddlDistrict.Items.Insert(i + 1, "OTHERS");
                    ddlDistrict.Items[i + 1].Value = "33";
                    //ddlPatDistrict.Items.Insert(i + 1, "OTHERS");
                   // ddlPatDistrict.Items[i + 1].Value = "33";
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    //private void ComplaintType()
    //{
    //    //ZoneBAL objZoneBAL = new ZoneBAL();
    //    DataTable dt1 = new DataTable();
    //    DataTable dt2 = new DataTable();
    //    DataTable dtall = new DataTable();
    //    try
    //    {
    //        objHelperBAL = new HelperBAL();
    //        dt1 = objHelperBAL.getMasterTypeDate(entitycode, "H", "CCT");
    //        dt2 = objHelperBAL.getMasterTypeDate(entitycode, "H", "CET");
    //        dtall = dt1.Copy();
    //        dtall.Merge(dt2);
    //        ddlComplainType.Items.Clear();
    //        objHelperBAL = new HelperBAL();
    //        ddlComplainType.DataSource = dtall;
    //        ddlComplainType.DataTextField = Convert.ToString(dtall.Columns["MASTER_TYPE_DATA"]);
    //        ddlComplainType.DataValueField = Convert.ToString(dtall.Columns["MASTER_TYPE_DATA"]);
    //        ddlComplainType.DataBind();

    //        // dropdown remove duplicate
    //        for (int i = 0; i < ddlComplainType.Items.Count; i++)
    //        {
    //            ddlComplainType.SelectedIndex = i;
    //            string str = ddlComplainType.SelectedItem.ToString();
    //            for (int counter = i + 1; counter < ddlComplainType.Items.Count; counter++)
    //            {
    //                ddlComplainType.SelectedIndex = counter;
    //                string compareStr = ddlComplainType.SelectedItem.ToString();
    //                if (str == compareStr)
    //                {
    //                    ddlComplainType.Items.RemoveAt(counter);
    //                    counter = counter - 1;
    //                }
    //            }
    //        }
    //        ddlComplainType.ClearSelection();
    //        ddlComplainType.Items.Insert(0, new ListItem("Select Complaint Type", "0"));

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}
    protected void BTNMIS_Click(object sender, EventArgs e)
    {
        try
        {
            GenerateMIS();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        //    DataTable soDt = null;
        //    DataTable oDt = null;
        //    //string Cachkey = "";
        //    string entitytype = Session["entitytype"].ToString();
        //    string entitycode = Session["entitycode"].ToString();

        //    try
        //    {
        //        soDt = (DataTable)ViewState["Exceldt"];
        //        oDt = soDt.Copy();
        //        oDt.Columns["REFNO"].ColumnName = "Ref No.";
        //        oDt.Columns["Call_regarding"].ColumnName = "Call Regarding";
        //        oDt.Columns["FirstComplaintDate"].ColumnName = "Complaint Date";
        //        oDt.Columns["Complainant_Name"].ColumnName = "Complainant Name";
        //        oDt.Columns["Mobileno"].ColumnName = "Mobile No.";
        //        oDt.Columns["Complaint_Type"].ColumnName = "Complaint Type";
        //        oDt.Columns["IssueDetails"].ColumnName = "Issue Details";
        //        oDt.Columns["PRIORITY"].ColumnName = "Priority";
        //        oDt.Columns["Patient_Name"].ColumnName = "Patient Name";
        //        oDt.Columns["Preauth_refno"].ColumnName = "Patient Refno.";
        //        oDt.Columns["ESCALATED_TO"].ColumnName = "Escalated To";
        //        oDt.Columns["COMPLAIN_STATUS"].ColumnName = "Status";
        //        oDt.Columns["ACTION_TAKEN"].ColumnName = "Action Taken";
        //        oDt.Columns["Comments"].ColumnName = "Comments";
        //        oDt.Columns["ProcessedTime"].ColumnName = "Last Processed Time";
        //        objHelperBAL = new HelperBAL();
        //        string strBody = objHelperBAL.DataTable2ExcelString(oDt);
        //        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
        //        Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
        //        Response.Write(strBody);
        //    }
        //    catch (HttpException ex)
        //    {
        //        //Added by Karthick Hiding error log from user on 16/03/2016
        //        LblMsg.Text = Err_Text;
        //        appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        //    }
        //    catch (Exception ex)
        //    {
        //        //Added by Karthick Hiding error log from user on 16/03/2016
        //        LblMsg.Text = Err_Text;
        //        appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        //    }
        //    finally
        //    {
        //        if (oDt != null)
        //            oDt.Dispose();
        //        if (soDt != null)
        //            soDt.Dispose();
        //    }
    }
    protected void Expandmis_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        if (Session["userRole"].ToString().Equals("Master Viewer"))
        {
            if (entitycode.Equals("T_18193"))
            {
                entitytype = "CC";
                entitycode = "CC_22110";
            }
            else
            {
                entitytype = "CC";
                entitycode = "CC_22111";
            }
        }
        try
        {
            soDt = searchResult("expandedMis");
            oDt = new DataTable();
            oDt = soDt.Copy();
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref No.";
            oDt.Columns["Call_regarding"].ColumnName = "Call Regarding";
            oDt.Columns["FirstComplaintDate"].ColumnName = "Complaint Date";
            oDt.Columns["Complainant_Name"].ColumnName = "Complainant Name";
            oDt.Columns["Mobileno"].ColumnName = "Mobile No.";
            oDt.Columns["Complaint_Type"].ColumnName = "Complaint Type";
            oDt.Columns["IssueDetails"].ColumnName = "Issue Details";
            oDt.Columns["PRIORITY"].ColumnName = "Priority";
            oDt.Columns["Patient_Name"].ColumnName = "Patient Name";
            oDt.Columns["Preauth_refno"].ColumnName = "Patient Refno.";
            oDt.Columns["ESCALATED_TO"].ColumnName = "Escalated To";
            oDt.Columns["COMPLAIN_STATUS"].ColumnName = "Status";
            oDt.Columns["ACTION_TAKEN"].ColumnName = "Action Taken";
            oDt.Columns["Comments"].ColumnName = "Comments";
            oDt.Columns["ProcessedTime"].ColumnName = "Last Processed Time";
            oDt.Columns["HOSP_ZONE_OTHERS"].ColumnName = "Hospital Other District";
            oDt.Columns["PATIENT_ZONE_OTHERS"].ColumnName = "Patient Other District";
            oDt.Columns["userid"].ColumnName = "Complaint Created By";
            oDt.Columns.Remove("COMPLAINT_DATE");
            oDt.Columns.Remove("userrole");
            //oDt.Columns.Remove("userid");
            oDt.Columns.Remove("AADHAARNO");
            oDt.Columns.Remove("FirstComplaintDate_dt");
            oDt.Columns.Remove("ProcessedTime_dt");

            objHelperBAL = new HelperBAL();
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);

        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Expandmis_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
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
    private void GenerateMIS()
    {
        DataTable gdt = null;
        try
        {
            string Cachekey = "CallCenter_Mis" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            gdt = searchResult("generateMis");
            Cache.Insert(Cachekey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                LblMsg.Text = "There is no data to display !!"; ;
            }
            ViewState["Exceldt"] = gdt;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }

    protected DataTable searchResult(string reportType)
    {
        DataTable globalDataTable = null;
        try
        {
            string viewname = Session["getview"].ToString();
            string entitycode = Session["entitycode"].ToString();
            //string entitytype = Session["entitytype"].ToString(); 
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
            string FromDate = string.Empty;
            string ToDate = string.Empty;
            string status = ddlStatus.SelectedIndex > 0 ? ddlStatus.SelectedItem.Text.Trim() : string.Empty;
            string escalateto = ddlEscalated.SelectedIndex > 0 ? ddlEscalated.SelectedItem.Text : string.Empty;
            string hosptype = ddlHospType.SelectedIndex > 0 ? ddlHospType.SelectedItem.Text : string.Empty;
            string hospzone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text : string.Empty;
            string patzone = string.Empty;//ddlPatDistrict.SelectedIndex > 0 ? ddlPatDistrict.SelectedItem.Text : string.Empty;
            string ownertype = ddlOwnership.SelectedIndex > 0 ? ddlOwnership.SelectedItem.Text : string.Empty;
            string callregarding = ddlCallRegarding.SelectedIndex > 0 ? ddlCallRegarding.SelectedItem.Text : string.Empty;
            string sourcecomplaint = string.Empty;
            string complaintType = ddlGrievanceAgainst.SelectedIndex > 0 ? ddlGrievanceAgainst.SelectedItem.Text : string.Empty;
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                FromDate = txtFromDate.Value.Trim();
                ToDate = txtToDate.Value.Trim();
            }

            globalDataTable = cbal.SearchMISReport(entitycode, status, escalateto, hosptype, hospzone, patzone, ownertype, callregarding, sourcecomplaint, complaintType, FromDate, ToDate);
          
        }

        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("searchResult ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        return globalDataTable;
    }
    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string Cachekey = "";
        try
        {
            Cachekey = "CallCenter_Mis" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[Cachekey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    private void Master_Data()
    {

        DataSet ds = new DataSet();
        DataTable dt = objModel_ComplaintDeatils.GetMasterData();
        int filterTypeId = 0;
        DataTable filteredTable = null;
        try
        {                     
            filterTypeId = 2;
            DataTable filteredTable1 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlGrievanceAgainst.Items.Clear();
            ddlGrievanceAgainst.DataSource = filteredTable1;
            ddlGrievanceAgainst.DataTextField = Convert.ToString(filteredTable1.Columns["VALUE_DESC"]);
            ddlGrievanceAgainst.DataValueField = Convert.ToString(filteredTable1.Columns["DISPLAY_ORDER"]);
            ddlGrievanceAgainst.DataBind();
            ddlGrievanceAgainst.ClearSelection();
            ddlGrievanceAgainst.Items.Insert(0, new ListItem("Select Grievance Against", "0"));          
            ////------------------- ddlEscalated----------------------//
            filterTypeId = 4;
            DataTable filteredTable4 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlEscalated.Items.Clear();
            ddlEscalated.DataSource = filteredTable4;
            ddlEscalated.DataTextField = Convert.ToString(filteredTable4.Columns["VALUE_DESC"]);
            ddlEscalated.DataValueField = Convert.ToString(filteredTable4.Columns["DISPLAY_ORDER"]);
            ddlEscalated.DataBind();
            ddlEscalated.ClearSelection();
            ddlEscalated.Items.Insert(0, new ListItem("Select Escalated", "0"));           
            //------------------- ddlDistrict----------------------//                    
            DataTable Dt_LGD_Districts = new DataTable();
            objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
            if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
            {
                var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                   select row;
                DataTable filteredDataTable = filteredRows.CopyToDataTable();
                ddlDistrict.DataSource = filteredDataTable;
                ddlDistrict.DataTextField = "districtNameEnglish";
                ddlDistrict.DataValueField = "districtCode";
                ddlDistrict.DataBind();
                ddlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                ddlDistrict.SelectedValue = "0";


                ViewState["BIS_DISTRICT"] = filteredDataTable;
            }
            else
            {
                ddlDistrict.DataSource = null;
                ddlDistrict.DataTextField = "Text";
                ddlDistrict.DataValueField = "Value";
                ddlDistrict.DataBind();

            }
            //------------------- ddlStatus----------------------//                    
            filterTypeId = 6;
            DataTable filteredTable6 = FilterDataTable(dt, "type_id = " + filterTypeId);
            ddlStatus.Items.Clear();
            ddlStatus.DataSource = filteredTable6;
            ddlStatus.DataTextField = Convert.ToString(filteredTable6.Columns["VALUE_DESC"]);
            ddlStatus.DataValueField = Convert.ToString(filteredTable6.Columns["DISPLAY_ORDER"]);
            ddlStatus.DataBind();
            ddlStatus.ClearSelection();
            ddlStatus.Items.Insert(0, new ListItem("Select Status", "0"));            
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
    }
    static DataTable FilterDataTable(DataTable table, string filterExpression)
    {       
        DataRow[] filteredRows = table.Select(filterExpression);
        DataTable filteredTable = table.Clone();
        foreach (DataRow row in filteredRows)
        {
            filteredTable.ImportRow(row);
        }
        return filteredTable;
    }
}