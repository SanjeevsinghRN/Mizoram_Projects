using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Text;
//using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Expenditure_ExpenditureInbox : System.Web.UI.Page
{
    int CacheExp = 5;
    ZoneBAL objZoneBAL = new ZoneBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    MasterTypeBAL objMasterTypeBAL = null;
    ExpenditureBAL objExpenBAL = new ExpenditureBAL();
    //HighEndBAL objHighEndBAL = null;
    HelperBAL objHelperBAL = null;
    //string entitycode = string.Empty;
    string userid = string.Empty;
    //string entityType = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                message.Text = "";
                string entitycode = Session["entitycode"].ToString();
                
                string entityType = Session["entitytype"].ToString();

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ExpenditureInbox";
                dgrdsearch.DataSourceID = "ObjectDataSource1"; 
                string Cachekey = "ExpenditureInbox_" + Session.SessionID;
                if (!IsPostBack)
                {

                    //DateTime fromDates = DateTime.Now;
                    ////string fromDateyears = fromDates.AddYears(-1).ToString("dd/MM/yyyy");
                    //string fromDateyears = fromDates.AddYears(-1).ToString("dd/MM/yyyy");
                    //txtFromDate.Value = fromDateyears;
                    //string toDates = DateTime.Now.ToString("dd/MM/yyyy");
                    //txtToDate.Value = toDates;
                    string userRole = Session["userrole"].ToString().Trim();
                    if ( userRole.Equals("Expenditure Viewer DME"))
                    {
                        ddlService.SelectedValue = "DME";
                        ddlService.Enabled = false;
                    }
                    else if (userRole.Equals("Expenditure Viewer DMS"))
                    {
                        ddlService.SelectedValue = "DMS";
                        ddlService.Enabled = false;
                    }
                    else if (userRole.Equals("Expenditure Viewer DPH"))
                    {
                        ddlService.SelectedValue = "DPH";
                        ddlService.Enabled = false;
                    }
                    else if (userRole.Equals("Expenditure Viewer"))
                    {
                        ddlService.Enabled = true;
                    }

                    //FillZone();
                    //getTPAZOne();
                    
                    if (entityType.Equals("T"))
                    {
                        userid = Session["userid"].ToString();
                        string errorfind = FillZone(userid);
                        if (!errorfind.Equals("Error"))
                        {
                            FillAllTpa();
                            if (ddltpa.Items.FindByValue(entitycode) != null)
                            {
                                ddltpa.ClearSelection();
                                ddltpa.Items.FindByValue(entitycode).Selected = true;
                                ddltpa.Enabled = false;
                            }

                            //FillHospDdl("", "", "");
                            
                            //string service = "";
                            //if (!ddlService.SelectedItem.Text.ToString().Equals("Select"))
                            //{
                            //    service = ddlService.SelectedItem.Text.ToString().Trim();
                            //}
                            FillHospDdl(DDLtpaZone.SelectedItem.Text.ToString(), ddlService.SelectedValue, ddlMainHospital.SelectedValue);
                            FillMainHospDdl(ddlService.SelectedValue, DDLtpaZone.SelectedItem.Text.ToString());
                            
                            getHospDepartment();
                        }
                        else
                        {
                            ImageButton3.Enabled = false;
                            Expandmis.Enabled = false;
                            message.Text = "Please affilate the user for viewing the reports.";
                        }
                    }
                    else
                    {
                        FillZone("");
                        FillAllHosp();
                        if (ddlHospital.Items.FindByValue(entitycode) != null)
                        {
                            ddlHospital.ClearSelection();
                            ddlHospital.Items.FindByValue(entitycode).Selected = true;
                            ddlHospital.Enabled = false;                            
                        }
                        DDLtpaZone.Enabled = false;
                        ddlMainHospital.Enabled = false;
                        ddlService.Enabled = false;
                        FillAffilatedTPA();
                        FillHospitalDetails(entitycode);
                        FillMainHospDdl(ddlService.SelectedValue, DDLtpaZone.SelectedItem.Text.ToString());
                        getHospDepartment();
                    }
                    
                    objMasterTypeBAL = new MasterTypeBAL();
                    Err_Text = objMasterTypeBAL.GetMasterTypeDataSet("ERROR", "HSPRINT");

                    Page.Form.DefaultButton = ImageButton3.UniqueID;
                    //string entitycode = Session["entitycode"].ToString();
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
                    Cache.Remove(Cachekey);  
                    FillExpenditureGridView();
                    
                }
                else
                {
                    Session["msg"] = "";
                    LBLmsg.Text = "";
                }

                int pageIndex = 0;
                if (Session["Expenditure_PageIndex"] != null)
                {
                    pageIndex = Convert.ToInt32(Session["Expenditure_PageIndex"]);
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

    private void getHospDepartment()
    {
        DataTable dt = null;
        DataTable getAffDepartDT = null;
        //NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {

                string entitycode = "HSPRINT";
                string entityType = Session["entitytype"].ToString();
                string service = "";
                if (!ddlService.SelectedItem.Text.ToString().Equals("Select"))
                {
                    service = ddlService.SelectedItem.Text.ToString().Trim();
                }
                 
                //string keyEntityCodeCahe = entitycode + "_DepartAFF";

                //if (Cache[keyEntityCodeCahe] == null)
                //{
                getAffDepartDT = objExpenBAL.GetAffDepartment(entitycode, DDLtpaZone.SelectedItem.Text.ToString(), service, ddlMainHospital.SelectedValue, ddlHospital.SelectedValue.ToString()); 
                //    Cache.Insert(keyEntityCodeCahe, getAffDepartDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                //}
                //getAffDepartDT = (DataTable)Cache[keyEntityCodeCahe];
                ddlDepartment.Items.Clear(); 
                ddlDepartment.DataSource = getAffDepartDT;
                //ddlDepartment.DataTextField = Convert.ToString(getAffDepartDT.Columns[0]);
                //ddlDepartment.DataValueField = Convert.ToString(getAffDepartDT.Columns[0]);
                //getAffDepartDT.DefaultView.Sort = Convert.ToString(getAffDepartDT.Columns[0].ColumnName);

                //ddlPriority.DataSource = dt;
                ddlDepartment.DataTextField = Convert.ToString(getAffDepartDT.Columns["MASTER_TYPE_DATA"]);
                ddlDepartment.DataValueField = Convert.ToString(getAffDepartDT.Columns["MASTER_TYPE_DATA"]);
                ddlDepartment.DataBind();

                //if (getAffDepartDT.Rows.Count <= 1)
                //{
                //    ddlDepartment.ClearSelection();
                //    ddlDepartment.Enabled = false;
                //}
                //else
                //{
                //    ddlDepartment.ClearSelection();
                //    ddlDepartment.Items.Insert(0, "All");
                //    ddlDepartment.Enabled = true;
                //}

                if (getAffDepartDT.Rows.Count > 1)
                {
                    ddlDepartment.ClearSelection();
                    ddlDepartment.Items.Insert(0, "All");
                    ddlDepartment.Enabled = true;
                }
                else
                {
                    ddlDepartment.ClearSelection();
                    ddlDepartment.Enabled = false;
                }
                if (getAffDepartDT.Rows.Count == 0)
                {
                    ImageButton3.Enabled = false;
                    Expandmis.Enabled = false;
                    //ddlService.Enabled = false;
                    message.Text = "Please affilate Hospital/Institution and Department.";
                }
             
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffDepartDT != null)
                getAffDepartDT.Dispose();

            
        }
    }

    private void FillHospitalDetails(string hospcode)
    {
        DataTable dtHosp = objExpenBAL.getHospital(hospcode);
        if (dtHosp.Rows.Count > 0)
        {
            string entityType = Session["entitytype"].ToString();
            if (entityType == "H" || entityType == "HD")
            {
                //txtHospital.Text = dtHosp.Rows[0]["HOSPNAME"].ToString().Trim();
                Session["hospLoc"] = dtHosp.Rows[0]["LOC"].ToString().Trim();
                Session["hospService"] = dtHosp.Rows[0]["SERVICETYPE"].ToString().Trim();
                Session["hospDepartment"] = dtHosp.Rows[0]["DEPARTMENT"].ToString().Trim();

                Session["hospOwnertype"] = dtHosp.Rows[0]["OWNERTYPE"].ToString();             
                Session["hospGroupid"] = dtHosp.Rows[0]["GROUPID"].ToString();

                //txtHospital.Text = Session["entityname"].ToString();
                //txtDistrict.Text = Session["hospLoc"].ToString();
                //txtService.Text = Session["hospService"].ToString();
                //txtDepartment.Text = Session["hospDepartment"].ToString();

                if (DDLtpaZone.Items.FindByText(Session["hospLoc"].ToString().Trim()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(Session["hospLoc"].ToString().Trim()).Selected = true;
                    DDLtpaZone.Enabled = false;
                }

                if (Session["hospService"].ToString().Trim().Length > 0)
                {
                    if (ddlService.Items.FindByValue(Session["hospService"].ToString().Trim()) != null)
                    {
                        ddlService.ClearSelection();
                        ddlService.Items.FindByValue(Session["hospService"].ToString().Trim()).Selected = true;
                        ddlService.Enabled = false;
                    }
                }
                else
                {
                    ddlService.Enabled = false;
                    ImageButton3.Visible = false;
                    Expandmis.Visible = false;
                }

                if (Session["hospDepartment"].ToString().Trim().Length > 0)
                {

                    //ddlDepartment.ClearSelection();
                    //ddlDepartment.Items.Insert(0, Session["hospDepartment"].ToString().Trim());

                    if (ddlDepartment.Items.FindByValue(Session["hospDepartment"].ToString().Trim()) != null)
                    {
                        ddlDepartment.ClearSelection();
                        ddlDepartment.Items.FindByValue(Session["hospDepartment"].ToString().Trim()).Selected = true;
                        ddlDepartment.Enabled = false;
                    }
                }
                else
                {
                    //ddlDepartment.Items.Clear();
                    //ddlDepartment.Items.Insert(0, "All");
                    //ddlService.Enabled = false;
                    ImageButton3.Visible = false;
                    Expandmis.Visible = false;
                }
            }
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
            ddltpa.Items.Insert(0, "All");

        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    }


    private void FillAllHosp()
    {
        DataTable tempDt = null;
        try
        {

            tempDt = (DataTable)Application["AllHospitals"];
            ddlHospital.DataSource = tempDt;
            ddlHospital.DataTextField = Convert.ToString(tempDt.Columns[1]);
            ddlHospital.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            ddlHospital.DataBind();
            ddlHospital.Items.Insert(0, "All");
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    }

    private void FillAllMainHospital()
    {
        DataTable tempDt = null;
        try
        {

            tempDt = (DataTable)Application["AllHospitals"];
            ddlHospital.DataSource = tempDt;
            ddlHospital.DataTextField = Convert.ToString(tempDt.Columns[1]);
            ddlHospital.DataValueField = Convert.ToString(tempDt.Columns[0]);
            tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
            ddlHospital.DataBind();
            ddlHospital.Items.Insert(0, "All");
        }
        finally
        {
            if (tempDt != null)
                tempDt.Dispose();
        }
    } 

    private void FillAffilatedTPA()
    {
        string entitycode = Session["entitycode"].ToString(); //hospOdr["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffTPAdT = null;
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

    private void FillMainHospDdl(string service, string loc)
    {
        DataTable dt = null;
        DataTable getAffHospDT = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entityType = Session["entitytype"].ToString();        
        try
        {
            ddlMainHospital.Items.Clear();
            getAffHospDT = objExpenBAL.GetAffMainHospitals(entitycode, service, loc, entityType);
            if (getAffHospDT.Rows.Count > 0)
            {
                ddlMainHospital.DataSource = getAffHospDT;
                ddlMainHospital.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddlMainHospital.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
                ddlMainHospital.DataBind();
                //ddlMainHospital.Items.Insert(0, "All");
            }
            //else
            //{
            //    ddlMainHospital.Items.Clear();
            //    ddlMainHospital.Items.Insert(0, "All");
            //}

            //if (getAffHospDT.Rows.Count <= 1)
            //{
            //    ddlMainHospital.ClearSelection();
            //    ddlMainHospital.Enabled = false;
            //}
            //else
            //{
            //    ddlMainHospital.ClearSelection();
            //    ddlMainHospital.Items.Insert(0, "All");
            //    ddlMainHospital.Enabled = true;
            //}

            if (getAffHospDT.Rows.Count > 1)
            {
                ddlMainHospital.ClearSelection();
                ddlMainHospital.Items.Insert(0, "All");
                ddlMainHospital.Enabled = true;
            }
            else
            {
                ddlMainHospital.ClearSelection();
                ddlMainHospital.Enabled = false;
            }
            if (getAffHospDT.Rows.Count == 0)
            {
                ImageButton3.Enabled = false;
                Expandmis.Enabled = false;
                //ddlService.Enabled = false;
                message.Text = "Please affilate Hospital/Institution and Department.";
            }

            
        }
        catch { }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffHospDT != null)
                getAffHospDT.Dispose();

            //objNewEntityBAL = null;
        }
    }

    private void FillHospDdl(string loc, string service,string groupid)
    {
        DataTable dt = null;
        DataTable getAffHospDT = null;
        //NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        try
        {
            //string entityType = Session["entitytype"].ToString();
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (loc.Length == 0 && service.Length == 0 && groupid.Length == 0)
            {
                
                string keyEntityCodeCahe = entitycode + "_ExpenAFF";

                if (Cache[keyEntityCodeCahe] == null)
                {
                    getAffHospDT = objExpenBAL.GetAffHospitals(entitycode);
                    Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                }
                getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];

                ddlHospital.DataSource = getAffHospDT;
                ddlHospital.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                ddlHospital.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
                ddlHospital.DataBind();
                ddlHospital.Items.Insert(0, "All");
            }
            else
            {
                getAffHospDT = objExpenBAL.getHospitalByLoc(loc, service, entitycode, groupid);
                if (getAffHospDT.Rows.Count > 0)
                {
                    ddlHospital.DataSource = getAffHospDT;
                    ddlHospital.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
                    ddlHospital.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
                    getAffHospDT.DefaultView.Sort = Convert.ToString(getAffHospDT.Columns[1].ColumnName);
                    ddlHospital.DataBind();
                    ddlHospital.Items.Insert(0, "All");
                }
                else
                {
                    ddlHospital.Items.Clear();
                    ddlHospital.Items.Insert(0, "All");
                }
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (getAffHospDT != null)
                getAffHospDT.Dispose();

            //objNewEntityBAL = null;
        }
    }


    public string FillZone(string userid)
    {
        DataTable zonedt = null;
        try
        {
            //zonedt = (DataTable)Application["TPAZONE"];
            //DDLtpaZone.DataSource = zonedt;
            //DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            //zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            //DDLtpaZone.DataBind();
            //DDLtpaZone.Items.Insert(0, "All");

            DDLtpaZone.Items.Clear();
            string entitycode = Convert.ToString(Session["entitycode"]);
            //string keyEntityCodeCahe = entitycode + "_ExpenZoneAFF"; 
            //DataTable getAffHospDT = null;
            //if (Cache[keyEntityCodeCahe] == null)
            //{
            zonedt = objExpenBAL.GetHospitalZone(userid);
                //Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            //}
            //getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
            DDLtpaZone.DataBind();
            //if (zonedt.Rows.Count > 1)
            //{
            //    DDLtpaZone.Items.Insert(0, "All");
            //}
            //if (zonedt.Rows.Count == 0)
            //{
            //    return "Error";
            //}
            if (zonedt.Rows.Count > 1)
            {
                DDLtpaZone.ClearSelection();
                DDLtpaZone.Items.Insert(0, "All");
                DDLtpaZone.Enabled = true;
            }
            else
            {
                DDLtpaZone.ClearSelection();
                DDLtpaZone.Enabled = false;
            }
            if (zonedt.Rows.Count == 0)
            {
                ddlService.Enabled = false;
                return "Error";
            }
        }
        finally
        {

            //if (zonedt != null)
            //    zonedt.Dispose();
        }
        return "";
    }

    //public void getTPAZOne()
    //{
    //    DataTable zonedt = null;
    //    try
    //    {
    //        ZoneBAL objZone = new ZoneBAL();
    //        string entitycode = Session["entitycode"].ToString();
    //        if (Cache["AffZone"] == null)
    //        {
    //            objZone.GetAffZone();
    //        }
    //        zonedt = (DataTable)Cache["AffZone"];
    //        bool flag = false;
    //        int i = 0;
    //        if (entitycode.Contains("CGHS"))
    //        {
    //            DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
    //            DDLtpaZone.Items[i].Value = "0";
    //        }
    //        else if (entitycode.Contains("ECHS"))
    //        {
    //            DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
    //            DDLtpaZone.Items[i].Value = "0";
    //        }
    //        else
    //        {
    //            DDLtpaZone.Items.Insert(i, "All");
    //            DDLtpaZone.Items[i].Value = "0";
    //        }
    //        foreach (DataRow row in zonedt.Rows)
    //        {
    //            if (row["PAYERCODE"].ToString().Equals(entitycode))
    //            {
    //                flag = true;
    //                string[] Zonename = row["ZONENAME"].ToString().Split('|');
    //                for (i = 0; i < Zonename.Length; i++)
    //                {
    //                    DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
    //                    DDLtpaZone.Items[i + 1].Value = Zonename[i];
    //                }
    //                break;
    //            }
    //        }
    //        if (!flag)
    //        {
    //            if (Application["TPAZONE"] == null)
    //            {
    //                Application["TPAZONE"] = objZone.GetTPAZone();
    //            }
    //            zonedt = (DataTable)Application["TPAZONE"];
    //            DDLtpaZone.DataSource = zonedt;
    //            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
    //            zonedt.DefaultView.Sort = Convert.ToString(zonedt.Columns[0].ColumnName);
    //            DDLtpaZone.DataBind();
    //            DDLtpaZone.Items.Insert(0, "All");
    //        }
    //    }
    //    finally
    //    {

    //        if (zonedt != null)
    //            zonedt.Dispose();
    //    }
    //} 
    
    protected void dgrdsearch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "ExpenditureInbox_" + Session.SessionID;

            if (Cache[Cachekey] == null)
            {
                FillExpenditureGridView();
            }
            dgrdsearch.PageIndex = e.NewPageIndex;
            Session["Expenditure_PageIndex"] = dgrdsearch.PageIndex;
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
    Double[] TotalStats = new Double[24] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ,0};
    protected void dgrdsearch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            { 
                if (e.Row.RowType == DataControlRowType.Header)
                {

                    if (ddlreportType.SelectedValue.ToString().Trim().Equals("1"))
                    {
                        SortedList FormatCells = new SortedList();
                        FormatCells.Add("1", ",1,2");
                        FormatCells.Add("2", ",1,2");
                        FormatCells.Add("3", ",1,2");
                        FormatCells.Add("4", ",1,2");
                        FormatCells.Add("5", ",1,2");
                        FormatCells.Add("6", ",1,2");
                        FormatCells.Add("7", "Pre Auth,2,2");
                        FormatCells.Add("8", "Claim,2,2");
                        FormatCells.Add("9", "Total Approved Claims Amount,2,2");
                        FormatCells.Add("91", ",1,2");
                        FormatCells.Add("92", ",1,2");
                        FormatCells.Add("93", "Incentive (a),1,2");
                        FormatCells.Add("94", "Consumables,6,1");
                        FormatCells.Add("95", "Infrastructure,6,1");
                        FormatCells.Add("96", "Others Income (d),1,2");
                        FormatCells.Add("961", "Others Expense (e),1,2");
                        FormatCells.Add("97", "Bank Charges (f),1,2");

                        FormatCells.Add("98", "Fund Transferred (g),1,2");
                        FormatCells.Add("99", "Fund Received (h),1,2");
                        FormatCells.Add("991", "Interest Credited in Hospital Account (i),1,2");
                        FormatCells.Add("992", "Interest sent to TNHSP (j),1,2");
                        FormatCells.Add("993", "Balance Interest (k=(i-j)),1,2");

                        FormatCells.Add("994", "Total expenditure (y),1,2");
                        FormatCells.Add("995", "Balance,1,2");
                        FormatCells.Add("996", "Overall Balance From " + ddlOverReportStartFrom.SelectedItem.Text.ToString().Trim() + " to Till Date ,1,2");

                        SortedList FormatCells2 = new SortedList();
                        FormatCells2.Add("1", "Manpower,1,1");
                        FormatCells2.Add("2", "Drug,1,1");
                        FormatCells2.Add("3", "Implants,1,1");
                        FormatCells2.Add("4", "Proposals - TNMSC,1,1");
                        FormatCells2.Add("5", "Others,1,1");
                        FormatCells2.Add("6", "Total of Consumables (b),1,1");
                        FormatCells2.Add("7", "Manpower,1,1");
                        FormatCells2.Add("8", "Beds,1,1");
                        FormatCells2.Add("9", "Proposals - PWD,1,1");
                        FormatCells2.Add("91", "Proposals - TNMSC,1,1");
                        FormatCells2.Add("92", "Others,1,1");
                        FormatCells2.Add("93", "Total of Infrastructure (c),1,1");

                        GetMultiRowHeader(e, FormatCells2);
                        GetMultiRowHeader(e, FormatCells);
                        //int indexOfColumn = 4;
                        //if (e.Row.Cells.Count > indexOfColumn)
                        //{
                        //e.Row.Cells[29].Visible = false;
                        //}
                    }
                    else if (ddlreportType.SelectedValue.ToString().Trim().Equals("2"))
                    {
                        SortedList FormatCells = new SortedList();
                        FormatCells.Add("1", ",1,2");
                        FormatCells.Add("2", ",1,2");
                        FormatCells.Add("3", ",1,2");
                        FormatCells.Add("4", ",1,2");
                        FormatCells.Add("5", ",1,2");
                        FormatCells.Add("6", ",1,2");
                        FormatCells.Add("91", "Incentive (a),1,2");
                        FormatCells.Add("92", "Consumables,6,1");
                        FormatCells.Add("93", "Infrastructure,6,1");
                        FormatCells.Add("94", "Others Income (d),1,2");
                        FormatCells.Add("941", "Others Expense (e),1,2");
                        FormatCells.Add("95", "Bank Charges (f),1,2");

                        FormatCells.Add("98", "Fund Transferred (g),1,2");
                        FormatCells.Add("99", "Fund Received (h),1,2");
                        FormatCells.Add("991", "Interest Credited in Hospital Account (i),1,2");
                        FormatCells.Add("992", "Interes sent to TNHSP (j),1,2");
                        FormatCells.Add("993", "Balance Interest (k=(i-j)),1,2");

                        FormatCells.Add("994", "Total,1,2");
                        
                        SortedList FormatCells2 = new SortedList();
                        FormatCells2.Add("1", "Manpower,1,1");
                        FormatCells2.Add("2", "Drug,1,1");
                        FormatCells2.Add("3", "Implants,1,1");
                        FormatCells2.Add("4", "Proposals - TNMSC,1,1");
                        FormatCells2.Add("5", "Others,1,1");
                        FormatCells2.Add("6", "Total of Consumables (b),1,1");
                        FormatCells2.Add("7", "Manpower,1,1");
                        FormatCells2.Add("8", "Beds,1,1");
                        FormatCells2.Add("9", "Proposals - PWD,1,1");
                        FormatCells2.Add("91", "Proposals - TNMSC,1,1");
                        FormatCells2.Add("92", "Others,1,1");
                        FormatCells2.Add("93", "Total of Infrastructure (c),1,1");
                        GetMultiRowHeader_ConsolidatedReport(e, FormatCells2);
                        GetMultiRowHeader_ConsolidatedReport(e, FormatCells);

                        //int indexOfColumn = 4;
                        //if (e.Row.Cells.Count > indexOfColumn)
                        //{
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[11].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[13].Visible = false;
                        //e.Row.Cells[29].Visible = false;
                        e.Row.Cells[35].Visible = false;
                        e.Row.Cells[37].Visible = false;
                        //}

                        e.Row.Cells[36].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[36].HeaderText = "((a+b+c+e+f+g) - (d+h))";
                    }
                    else
                    {
                        SortedList FormatCells = new SortedList();
                        FormatCells.Add("1", ",1,1");
                        FormatCells.Add("2", ",1,1");
                        FormatCells.Add("3", ",1,1");
                        FormatCells.Add("4", ",1,1");
                        FormatCells.Add("5", ",1,1");
                        FormatCells.Add("6", ",1,1");
                        FormatCells.Add("7", "Pre Auth,2,1");
                        FormatCells.Add("8", "Claim,2,1");
                        //FormatCells.Add("9", "Total Approved ,1,1");
                        FormatCells.Add("9", "Total Approved Claims Amount,2,1");
                        FormatCells.Add("91", "Corpus Fund - 28%,1,1");
                        FormatCells.Add("92", "Actual Fund to ,1,1");
                        FormatCells.Add("93", "Others ,1,1");
                        FormatCells.Add("94", "Fund ,1,1");
                        FormatCells.Add("95", "Total Expenditure done,1,1");
                        FormatCells.Add("96", "Balance =,1,1");
                        FormatCells.Add("97", "Overall Balance From " + ddlOverReportStartFrom.SelectedItem.Text.ToString().Trim() + " to Till Date ,1,1");
                        GetMultiRowHeader_ClaimsReport(e, FormatCells);

                        //int indexOfColumn = 11;
                        //if (e.Row.Cells.Count > indexOfColumn)
                        //{
                        //e.Row.Cells[10].Visible = false;
                        //e.Row.Cells[13].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[18].Visible = false;
                        e.Row.Cells[19].Visible = false;
                        e.Row.Cells[20].Visible = false;
                        e.Row.Cells[21].Visible = false;
                        e.Row.Cells[22].Visible = false;
                        e.Row.Cells[23].Visible = false;
                        e.Row.Cells[24].Visible = false;
                        e.Row.Cells[25].Visible = false;
                        e.Row.Cells[26].Visible = false;
                        //e.Row.Cells[27].Visible = false;
                        e.Row.Cells[28].Visible = false;
                        e.Row.Cells[29].Visible = false;

                        e.Row.Cells[30].Visible = false;
                        //e.Row.Cells[31].Visible = false;
                        e.Row.Cells[32].Visible = false;
                        e.Row.Cells[33].Visible = false;
                        e.Row.Cells[34].Visible = false; 

                        dgrdsearch.Columns[11].HeaderText = "Amt";
                        //dgrdsearch.Columns[8].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[11].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[12].HeaderText = "of approved amount";
                        //dgrdsearch.Columns[8].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[12].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[13].HeaderText = "Hospital (X)";
                        //dgrdsearch.Columns[9].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[13].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[27].HeaderText = "Income (d)";
                        //dgrdsearch.Columns[9].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[27].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[31].HeaderText = "Received (h)";
                        //dgrdsearch.Columns[9].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[31].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[35].HeaderText = "by the dept./inst(y)";
                        //dgrdsearch.Columns[23].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[35].HorizontalAlign = HorizontalAlign.Center;
                        dgrdsearch.Columns[36].HeaderText = "((x+d+h)-y)";
                        //dgrdsearch.Columns[23].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[36].HorizontalAlign = HorizontalAlign.Center;
                        //e.Row.Cells[29].HorizontalAlign = HorizontalAlign.Center;
                        //if (e.Row.RowType == DataControlRowType.Header)
                        //    //{
                        //    //    for (int i = 0; i < e.Row.Cells.Count; i++)
                        //    //    {
                        //    //        e.Row.Cells[23].Text = e.Row.Cells[i].Text.Replace("+", "cc ");
                        //    //    }
                        //    //}

                        //}


                    }
                   
                    //for (int i = 5; i <= 27; i++)
                    //{
                    //    if (e.Row.RowType == DataControlRowType.Footer)
                    //    {
                    //        // If row type is footer, show calculated total value
                    //        e.Row.Cells[i].Text = String.Format("{0:0.##}", TotalStats[i - 4]);
                    //    }
                    //}

                }
                foreach (GridViewRow row in dgrdsearch.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        HyperLink grdviewLink = (HyperLink)row.Cells[3].Controls[0];
                        if (!(grdviewLink.NavigateUrl.Contains("FromDt")) && !(grdviewLink.NavigateUrl.Contains("ToDt")))
                        {
                            grdviewLink.NavigateUrl += "&FromDt=" + txtFromDate.Value.ToString().Trim();
                            grdviewLink.NavigateUrl += "&ToDt=" + txtToDate.Value.ToString().Trim();
                        }
                    }
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    

                    if (ddlreportType.SelectedValue.ToString().Trim().Equals("1"))
                    {
                        //e.Row.Cells[29].Visible = false;
                    }
                    else if (ddlreportType.SelectedValue.ToString().Trim().Equals("2"))
                    {
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[7].Visible = false;
                        e.Row.Cells[8].Visible = false;
                        e.Row.Cells[9].Visible = false;
                        e.Row.Cells[10].Visible = false;
                        e.Row.Cells[11].Visible = false;
                        e.Row.Cells[12].Visible = false;
                        e.Row.Cells[13].Visible = false;
                        //e.Row.Cells[29].Visible = false;
                        e.Row.Cells[35].Visible = false;
                        e.Row.Cells[37].Visible = false;
                    }
                    else
                    {
                        //e.Row.Cells[10].Visible = false;
                        //e.Row.Cells[13].Visible = false;
                        e.Row.Cells[14].Visible = false;
                        e.Row.Cells[15].Visible = false;
                        e.Row.Cells[16].Visible = false;
                        e.Row.Cells[17].Visible = false;
                        e.Row.Cells[18].Visible = false;
                        e.Row.Cells[19].Visible = false;
                        e.Row.Cells[20].Visible = false;
                        e.Row.Cells[21].Visible = false;
                        e.Row.Cells[22].Visible = false;
                        e.Row.Cells[23].Visible = false;
                        e.Row.Cells[24].Visible = false;
                        e.Row.Cells[25].Visible = false;
                        e.Row.Cells[26].Visible = false;
                        //e.Row.Cells[27].Visible = false;
                        e.Row.Cells[28].Visible = false;
                        e.Row.Cells[29].Visible = false;
                        e.Row.Cells[30].Visible = false;
                        //e.Row.Cells[31].Visible = false;
                        e.Row.Cells[32].Visible = false;
                        e.Row.Cells[33].Visible = false;
                        e.Row.Cells[34].Visible = false; 

                        //dgrdsearch.Columns[11].HeaderText = "Claims Amount";
                        //dgrdsearch.Columns[8].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[11].HorizontalAlign = HorizontalAlign.Center;
                        //dgrdsearch.Columns[12].HeaderText = "of approved amount";
                        //dgrdsearch.Columns[9].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[12].HorizontalAlign = HorizontalAlign.Center;
                        //dgrdsearch.Columns[27].HeaderText = "Hospital (X)";
                        //dgrdsearch.Columns[10].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[13].HorizontalAlign = HorizontalAlign.Center;
                        //dgrdsearch.Columns[28].HeaderText = "by the dept./inst(y)";
                        //dgrdsearch.Columns[23].ItemStyle.HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[31].HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[35].HorizontalAlign = HorizontalAlign.Center;
                        e.Row.Cells[36].HorizontalAlign = HorizontalAlign.Center;
                        //e.Row.Cells[37].HorizontalAlign = HorizontalAlign.Center;
                    }

                }
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
            finally
            {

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

    private void FillExpenditureGridView()
    {
        DataTable globalDataTable = null;
        try
        {          
            string Cachekey = "ExpenditureInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                string reportType = ddlOverReportStartFrom.SelectedItem.Text.ToString().Trim();
                string FromDate = string.Empty;
                string ToDate = string.Empty;
                string department = ddlDepartment.SelectedItem.Text.ToString().Trim();
                string service = ddlService.SelectedItem.Text.ToString().Trim();
                string district = DDLtpaZone.SelectedItem.Text.ToString().Trim();
                //string ff = txtFromDate1qqq.Value.Trim();
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FromDate = txtFromDate.Value.Trim();
                    ToDate = txtToDate.Value.Trim();
                }
                string entitycode = ddltpa.SelectedValue.ToString().Trim();
                string hospcode = ddlHospital.SelectedValue.ToString().Trim();
                string groupid = ddlMainHospital.SelectedValue.ToString().Trim();
                //FromDate = "27/11/2014";
                //ToDate = "27/11/2017";
                //string caseType = userrole.ToLower() == "viewer" ? "nothighend" : "all";
                string entityType = Session["entitytype"].ToString();
                if (entityType.Equals("T"))
                {
                    userid = Session["userid"].ToString();
                }
                globalDataTable = objExpenBAL.GetReportInbox(userid, entitycode, hospcode, reportType, FromDate, ToDate, department, service, district, groupid);
                Cache.Insert(Cachekey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                dgrdsearch.AllowSorting = true;
                //ViewState["Exceldt"] = globalDataTable;
               
                
                //for (int i = 5; i <= 27; i++)
                //{
                    //for (int k = 0; k < globalDataTable.Rows.Count; k++)
                    //{
                    //    TotalStats[i - 4] += Convert.ToDouble(globalDataTable.Rows[k][i].ToString());
                    //}

                    //// check row type
                    //if (e.Row.RowType == DataControlRowType.DataRow)
                    //// if row type is DataRow, add ...                
                    //{
                    //    TotalStats[i - 4] += Convert.ToDouble(e.Row.Cells[i].Text);
                    //}
                    //else if (e.Row.RowType == DataControlRowType.Footer)
                    //{
                    //    // If row type is footer, show calculated total value
                    //    if (i == 4 || i == 6)
                    //    {        
                    //        else
                    //        {
                    //            e.Row.Cells[i].Text = String.Format("{0:0.##}", TotalStats[i - 4]);
                    //        }
                    //    }
                    //    else
                    //    {          
                    //        else
                    //        {
                    //            e.Row.Cells[i].Text = String.Format("{0:0.00}", TotalStats[i - 4]);
                    //        }
                    //        //e.Row.Cells[i].Text = String.Format("{0:0.00}", TotalStats[i - 4]);
                    //    }
                    //}

                //} 
            }
            if (globalDataTable.Rows.Count < 1)
            {
                LBLmsg.Text = " There is no Item to Show !!";
            }

        }
        finally
        {
            if (globalDataTable != null) globalDataTable.Dispose();
        }
    }


    public void GetMultiRowHeader(GridViewRowEventArgs e, SortedList GetCels)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridViewRow row;
            IDictionaryEnumerator enumCels = GetCels.GetEnumerator();

            row = new GridViewRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal);
            while (enumCels.MoveNext())
            {

                string[] count = enumCels.Value.ToString().Split(Convert.ToChar(","));
                TableCell Cell;
                Cell = new TableCell();
                Cell.RowSpan = Convert.ToInt16(count[2].ToString());
                Cell.ColumnSpan = Convert.ToInt16(count[1].ToString());
                //Cell.ColumnSpan
                Cell.Controls.Add(new LiteralControl(count[0].ToString()));
                Cell.HorizontalAlign = HorizontalAlign.Center;
                Cell.ForeColor = System.Drawing.Color.Black;
                //dgrdsearch.Columns[1].HeaderStyle.BackColor = System.Drawing.Color.Black;
                row.Cells.Add(Cell);
            }


            e.Row.Parent.Controls.AddAt(0, row);

        }
    }
   
    protected void ClaimsReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            { 
                
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("ClaimsReport_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("ClaimsReport_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
            finally
            {
                if (ageDt != null) ageDt.Dispose();
            }
        }
    }
    public void GetMultiRowHeader_ClaimsReport(GridViewRowEventArgs e, SortedList GetCels)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridViewRow row;
            IDictionaryEnumerator enumCels = GetCels.GetEnumerator();

            row = new GridViewRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal);
            while (enumCels.MoveNext())
            {

                string[] count = enumCels.Value.ToString().Split(Convert.ToChar(","));
                TableCell Cell;
                Cell = new TableCell();
                Cell.RowSpan = Convert.ToInt16(count[2].ToString());
                Cell.ColumnSpan = Convert.ToInt16(count[1].ToString());
                Cell.Controls.Add(new LiteralControl(count[0].ToString()));
                Cell.HorizontalAlign = HorizontalAlign.Center;
                Cell.ForeColor = System.Drawing.Color.Black;
                row.Cells.Add(Cell);
            }


            e.Row.Parent.Controls.AddAt(0, row);

        }
    }

    
    protected void ConsolidatedReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                
            }
            catch (HttpException ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("ConsolidatedReport_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                LBLmsg.Text = Err_Text;
                appErr.Err_Log_Write("ConsolidatedReport_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
            finally
            {
                if (ageDt != null) ageDt.Dispose();
            }
        }
    }

    public void GetMultiRowHeader_ConsolidatedReport(GridViewRowEventArgs e, SortedList GetCels)
    {

        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridViewRow row;
            IDictionaryEnumerator enumCels = GetCels.GetEnumerator();

            row = new GridViewRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal);
            while (enumCels.MoveNext())
            {

                string[] count = enumCels.Value.ToString().Split(Convert.ToChar(","));
                TableCell Cell;
                Cell = new TableCell();
                Cell.RowSpan = Convert.ToInt16(count[2].ToString());
                Cell.ColumnSpan = Convert.ToInt16(count[1].ToString());
                //Cell.ColumnSpan
                Cell.Controls.Add(new LiteralControl(count[0].ToString()));
                Cell.HorizontalAlign = HorizontalAlign.Center;
                Cell.ForeColor = System.Drawing.Color.Black;
                //dgrdsearch.Columns[1].HeaderStyle.BackColor = System.Drawing.Color.Black;
                row.Cells.Add(Cell);
            }


            e.Row.Parent.Controls.AddAt(0, row);

        }
    }

    //protected void ddlHospital_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    dgrdsearch.Visible = false;
    //    ConsolidatedReport.Visible = false;
    //    ClaimsReport.Visible = false;
    //    string entityType = Session["entitytype"].ToString();
    //    if (entityType.Equals("T"))
    //    {
    //        FillHospitalDetails(ddlHospital.SelectedItem.Value.ToString());
    //    }
    //}

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entityType = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        ImageButton3.Enabled = true;
        Expandmis.Enabled = true;
        DataTable dt = new DataTable();
        string Cachekey = "ExpenditureInbox_" + Session.SessionID;
        Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        if (entityType.Equals("T"))
        {
            string service="";
            if (!ddlService.SelectedItem.Text.ToString().Equals("Select"))
            {
                service =ddlService.SelectedItem.Text.ToString().Trim();
            }
            FillHospDdl(DDLtpaZone.SelectedItem.Text.ToString(), service, ddlMainHospital.SelectedValue);
            FillMainHospDdl( service, DDLtpaZone.SelectedItem.Text.ToString());
            getHospDepartment();
        }
    }
    
    private bool FinalValidation()
    {
        string Cachekey = "ExpenditureInbox_" + Session.SessionID;
        Cache.Remove(Cachekey);

        if (txtFromDate.Value.Length != 10 && txtToDate.Value.Length != 10)
        {
            LBLmsg.Text = "Please Select the From Date and To Date";
            return false;
        }
        if (txtFromDate.Value.Trim().Length !=10)
        {
            LBLmsg.Text = "Enter From Date.";
            return false;
        }
        if (txtToDate.Value.Trim().Length != 10)
        {
            LBLmsg.Text = "Enter To Date.";
            return false;
        }

        DateTime fromDate;
        string dateFormat = "dd/MM/yyyy";
        if (DateTime.TryParseExact(txtFromDate.Value, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate))
        {
        }
        else
        {
            LBLmsg.Text = "From Date format is wrong.";
            return false;
        }

        DateTime toDate;
        if (DateTime.TryParseExact(txtToDate.Value, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate))
        {
        }
        else
        {
            LBLmsg.Text = "To Date format is wrong.";
            return false;
        }

        DateTime reportDate;
        if (DateTime.TryParseExact(ddlOverReportStartFrom.SelectedItem.Text.Trim(), dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out reportDate))
        {
        }
        else
        {
            LBLmsg.Text = "Report Date format is wrong.";
            return false;
        }

        if (fromDate < reportDate)
        {
            LBLmsg.Text = "From Date should be greater than or equal to " + ddlOverReportStartFrom.SelectedItem.Text.Trim();
            return false;
        }

        if (toDate < reportDate)
        {
            LBLmsg.Text = "To Date should be greater than or equal to " + ddlOverReportStartFrom.SelectedItem.Text.Trim();
            return false;
        }

        if (toDate < fromDate)
        {
            LBLmsg.Text = "To Date should be greater than or equal to From date.";
            return false;
        }

        return true;
    }
    protected void btnsearch_ServerClick(object sender, EventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        DataTable globalDataTable = null;
        try
        {

            if (FinalValidation())
            {
                this.dgrdsearch.DataSource = null;
                string Cachekey = "ExpenditureInbox_" + Session.SessionID;
                Cache.Remove(Cachekey);
                //ViewState["Exceldt"] = null; 
                if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
                {
                    FillExpenditureGridView();
                }
                else
                {
                    LBLmsg.Text = "Please Select the from date and to date";
                    //message.Text = "AASASA";
                }
            }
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
    protected void Expandmis_Click(object sender, EventArgs e)
    {        
        DataTable dt = null;
        DataTable soDt = null;
        DataTable oDt = null;
        string entitycode = Session["entitycode"].ToString();
        string entitytype = Session["entitytype"].ToString();
        //soDt = (DataTable)ViewState["Exceldt"];
        try
        {
            string Cachekey = "ExpenditureInbox_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                LBLmsg.Text = "Please generate the report and download";
                return;
            }
            else
            {
                soDt = (DataTable)Cache[Cachekey];
            } 
            oDt = new DataTable();
            //if (ViewState["Exceldt"] == null)
            //{
            //    LBLmsg.Text = "Please generate the report and download";
            //    return;
            //}
            oDt = soDt.Copy();
            if (oDt.Rows.Count <= 0)
            {
                LBLmsg.Text = "Please generate the report and download";
                return;
            }
            if (ddlreportType.SelectedValue.ToString().Trim().Equals("1"))
            {
                oDt.Columns["GROUPNAME"].ColumnName = "Hospital/Institution";
                oDt.Columns["Hosp_Name"].ColumnName = "Entity Name";                
                oDt.Columns["District"].ColumnName = "District";
                oDt.Columns["Department"].ColumnName = "Department";
                oDt.Columns["Directorate"].ColumnName = "Directorate";
                oDt.Columns["PreAuthCNT"].ColumnName = "PreAuth Count";
                oDt.Columns["PreAuthAMT"].ColumnName = "PreAuth Amount";
                oDt.Columns["ClaimCNT"].ColumnName = "Claim Count";
                oDt.Columns["ClaimAMT"].ColumnName = "Claim Amount";
                oDt.Columns["TotalAppClaimsCnt"].ColumnName = "Total Approved Claims Count";
                oDt.Columns["FundToBank"].ColumnName = "Total Approved Claims Amount";
                oDt.Columns["CorpusFUND"].ColumnName = "Corpus Fund - 28% of approved amount";
                oDt.Columns["AmountReceived"].ColumnName = "Actual Fund to Hospital (X)";
                oDt.Columns["15_approved_amount_Incentive"].ColumnName = "15% Incentive";
                oDt.Columns["45_Manpower"].ColumnName = "45% Manpower";
                oDt.Columns["45_Drugs"].ColumnName = "45% Drugs";
                oDt.Columns["45_Implants"].ColumnName = "45% Implants";
                oDt.Columns["45_Proposals_TNMSC"].ColumnName = "45% Proposals_TNMSC";
                oDt.Columns["45_Others"].ColumnName = "45% Others";
                oDt.Columns["Total45"].ColumnName = "45% Total";
                oDt.Columns["20_Manpower"].ColumnName = "20% Manpower";
                oDt.Columns["20_Beds"].ColumnName = "20% Beds";
                oDt.Columns["20_Proposals_PWD"].ColumnName = "20% Proposals_PWD";
                oDt.Columns["20_Proposals_TNMSC"].ColumnName = "20% Proposals_TNMSC";
                oDt.Columns["20_Others"].ColumnName = "20% Others";
                oDt.Columns["Total20"].ColumnName = "20% Total";
                oDt.Columns["Others_Income"].ColumnName = "Others Income";
                oDt.Columns["Others_Expense"].ColumnName = "Others Expense";
                oDt.Columns["BankCharges"].ColumnName = "Bank Charges";

                oDt.Columns["FundAmtTransfered"].ColumnName = "Fund Transferred ";
                oDt.Columns["FundAmtReceived"].ColumnName = "Fund Received";
                oDt.Columns["BankInterests_Hospital"].ColumnName = "Interest Credited in Hospital Account";
                oDt.Columns["BankInterests_TNHSP"].ColumnName = "Interest sent to TNHSP";
                oDt.Columns["balanceinterest"].ColumnName = "Balance Interest";

                oDt.Columns["expenditure"].ColumnName = "Expenditure";
                oDt.Columns["Balance"].ColumnName = "Balance";
                oDt.Columns["OverallBalance"].ColumnName = "Overall Balance";
                oDt.Columns["CREATEDDATE"].ColumnName = "Last Modified Date";
                oDt.Columns.Remove("hosp_Code");
                //oDt.Columns.Remove("ClaimsreportAmountReceived");
                 
            }
            else if (ddlreportType.SelectedValue.ToString().Trim().Equals("2"))
            {
                oDt.Columns["GROUPNAME"].ColumnName = "Hospital/Institution";
                oDt.Columns["Hosp_Name"].ColumnName = "Entity Name";
                oDt.Columns["District"].ColumnName = "District";
                oDt.Columns["Department"].ColumnName = "Department";
                oDt.Columns["Directorate"].ColumnName = "Directorate";
                ////oDt.Columns["PreAuthCNT"].ColumnName = "PreAuth Count";
                ////oDt.Columns["PreAuthAMT"].ColumnName = "PreAuth Amount";
                ////oDt.Columns["ClaimCNT"].ColumnName = "Claim Count";
                ////oDt.Columns["ClaimAMT"].ColumnName = "Claim Amount";
                ////oDt.Columns["AmountReceived"].ColumnName = "Actual Fund to Hospital (X)";
                ////oDt.Columns["CorpusFUND"].ColumnName = "Corpus Fund - 28% of approved amount";
                ////oDt.Columns["FundToBank"].ColumnName = "Fund to Bank";
                oDt.Columns.Remove("PreAuthCNT");
                oDt.Columns.Remove("PreAuthAMT");
                oDt.Columns.Remove("ClaimCNT");
                oDt.Columns.Remove("ClaimAMT");
                oDt.Columns.Remove("AmountReceived");
                oDt.Columns.Remove("CorpusFUND");
                oDt.Columns.Remove("TotalAppClaimsCnt");
                oDt.Columns.Remove("FundToBank");
                oDt.Columns["15_approved_amount_Incentive"].ColumnName = "15% Incentive";
                oDt.Columns["45_Manpower"].ColumnName = "45% Manpower";
                oDt.Columns["45_Drugs"].ColumnName = "45% Drugs";
                oDt.Columns["45_Implants"].ColumnName = "45% Implants";
                oDt.Columns["45_Proposals_TNMSC"].ColumnName = "45% Proposals_TNMSC";
                oDt.Columns["45_Others"].ColumnName = "45% Others";
                oDt.Columns["Total45"].ColumnName = "45% Total";
                oDt.Columns["20_Manpower"].ColumnName = "20% Manpower";
                oDt.Columns["20_Beds"].ColumnName = "20% Beds";
                oDt.Columns["20_Proposals_PWD"].ColumnName = "20% Proposals_PWD";
                oDt.Columns["20_Proposals_TNMSC"].ColumnName = "20% Proposals_TNMSC";
                oDt.Columns["20_Others"].ColumnName = "20% Others";
                oDt.Columns["Total20"].ColumnName = "20% Total";
                //oDt.Columns["Others"].ColumnName = "Others";
                oDt.Columns["Others_Income"].ColumnName = "Others Income";
                oDt.Columns["Others_Expense"].ColumnName = "Others Expense";
                oDt.Columns["BankCharges"].ColumnName = "Bank Charges";
                oDt.Columns["FundAmtTransfered"].ColumnName = "Fund Transferred ";
                oDt.Columns["FundAmtReceived"].ColumnName = "Fund Received";
                oDt.Columns["BankInterests_Hospital"].ColumnName = "Interest Credited in Hospital Account";
                oDt.Columns["BankInterests_TNHSP"].ColumnName = "Interest sent to TNHSP";
                oDt.Columns["balanceinterest"].ColumnName = "Balance Interest";
                //oDt.Columns["expenditure"].ColumnName = "Expenditure";
                oDt.Columns["Balance"].ColumnName = "Balance";
                oDt.Columns["CREATEDDATE"].ColumnName = "Last Modified Date";
                oDt.Columns.Remove("expenditure");
                oDt.Columns.Remove("OverallBalance");                
                oDt.Columns.Remove("hosp_Code");
                //oDt.Columns.Remove("ClaimsreportAmountReceived");


            }
            else
            {
                oDt.Columns["GROUPNAME"].ColumnName = "Hospital/Institution";
                oDt.Columns["Hosp_Name"].ColumnName = "Entity Name";
                oDt.Columns["District"].ColumnName = "District";
                oDt.Columns["Department"].ColumnName = "Department";
                oDt.Columns["Directorate"].ColumnName = "Directorate";
                oDt.Columns["PreAuthCNT"].ColumnName = "PreAuth Count";
                oDt.Columns["PreAuthAMT"].ColumnName = "PreAuth Amount";
                oDt.Columns["ClaimCNT"].ColumnName = "Claim Count";
                oDt.Columns["ClaimAMT"].ColumnName = "Claim Amount";
                oDt.Columns["TotalAppClaimsCnt"].ColumnName = "Total Approved Claims Count";
                oDt.Columns["FundToBank"].ColumnName = "Total Approved Claims Amount";
                oDt.Columns["CorpusFUND"].ColumnName = "Corpus Fund - 28% of approved amount";
                oDt.Columns["AmountReceived"].ColumnName = "Actual Fund to Hospital (X)";
                //oDt.Columns["15_approved_amount_Incentive"].ColumnName = "15% Incentive";
                //oDt.Columns["45_Drugs"].ColumnName = "45% Drugs";
                //oDt.Columns["45_Implants"].ColumnName = "45% Implants";
                //oDt.Columns["45_Proposals_TNMSC"].ColumnName = "45% Proposals_TNMSC";
                //oDt.Columns["45_Others"].ColumnName = "45% Others";
                //oDt.Columns["Total45"].ColumnName = "45% Total";
                //oDt.Columns["20_Manpower"].ColumnName = "20% Manpower";
                //oDt.Columns["20_Beds"].ColumnName = "20% Beds";
                //oDt.Columns["20_Proposals_PWD"].ColumnName = "20% Proposals_PWD";
                //oDt.Columns["20_Proposals_TNMSC"].ColumnName = "20% Proposals_TNMSC";
                //oDt.Columns["20_Others"].ColumnName = "20% Others";
                //oDt.Columns["Total20"].ColumnName = "20% Total";
                oDt.Columns.Remove("15_approved_amount_Incentive");
                oDt.Columns.Remove("45_Manpower");
                oDt.Columns.Remove("45_Drugs");
                oDt.Columns.Remove("45_Implants");
                oDt.Columns.Remove("45_Proposals_TNMSC");
                oDt.Columns.Remove("45_Others");
                oDt.Columns.Remove("Total45");
                oDt.Columns.Remove("20_Manpower");
                oDt.Columns.Remove("20_Beds");
                oDt.Columns.Remove("20_Proposals_PWD");
                oDt.Columns.Remove("20_Proposals_TNMSC");
                oDt.Columns.Remove("20_Others");
                oDt.Columns.Remove("Total20");
                //oDt.Columns.Remove("Others_Income");
                oDt.Columns["Others_Income"].ColumnName = "Others Income";
                oDt.Columns.Remove("Others_Expense");
                //oDt.Columns["FundAmtTransfered"].ColumnName = "Fund Transferred";
                oDt.Columns.Remove("FundAmtTransfered");
                //oDt.Columns.Remove("FundAmtReceived");
                oDt.Columns["FundAmtReceived"].ColumnName = "Fund Received";
                oDt.Columns.Remove("BankInterests_Hospital");
                oDt.Columns.Remove("BankInterests_TNHSP");
                oDt.Columns.Remove("balanceinterest");
                oDt.Columns["expenditure"].ColumnName = "Total Expenditure done";
                oDt.Columns["Balance"].ColumnName = "Balance =";               
                oDt.Columns["OverallBalance"].ColumnName = "Overall Balance";
                oDt.Columns["CREATEDDATE"].ColumnName = "Last Modified Date";
                oDt.Columns.Remove("hosp_Code");
                oDt.Columns.Remove("BankCharges");

                //oDt.Columns.Remove("AmountReceived");


            }
            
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
        if (ddlreportType.SelectedValue.ToString().Trim().Equals("1"))
        {
            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td colspan='7' align='left'>" + "Overall Report : From " + txtFromDate.Value.Trim() + "  To " + txtToDate.Value.Trim() + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' colspan='2' align='center'>" + "PreAuth" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2'  colspan='2' align='center'>" + "Claims" + "</td>");
            //sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2'  colspan='2' align='center'>" + "Total Approved Claims Amount" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Incentive (a)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='6' align='center'>" + "Consumables" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='6' align='center'>" + "Infrastructure" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Others Income (d)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Others Expense (e)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Bank Charges (f)" + "</td>");

            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Fund Transferred(g)" + " </td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Fund Received (h)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Interest Credited in Hospital Account (i)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Interest sent to TNHSP (j)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Balance Interest (k=(i-j))" + "</td>");

            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Total expenditure (y)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Balance" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Overall Balance From " + ddlOverReportStartFrom.SelectedItem.Text.ToString().Trim() + " to Till Date " + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Last Modified date" + "</td>");
            sb.Append("</tr>");
             

            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Manpower" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Drugs" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Implants" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - TNMSC" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Others" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total of Consumables (b)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Manpower" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Beds" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - PWD" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - TNMSC" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Others" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total of Infrastructure (c)" + "</td>");
            sb.Append("</tr>");


            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "District" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Hospital/Institution" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Entity Name" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Department	" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Directorate " + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            //sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Total Approved Claims Amount" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Corpus Fund - 28% of approved amount" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Actual Fund to Hospital (X)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");

            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");

           
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "(a+b+c+ e+f+g)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "((x+d+h)-y)" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "((x+d+h) - (a+b+c+e+f+g))" + "</td>");
            sb.Append("</tr>");
        }
        else if (ddlreportType.SelectedValue.ToString().Trim().Equals("2"))
        {
            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td colspan='7' align='left'>" + "Consolidated Expense Report : From " + txtFromDate.Value.Trim() + "  To " + txtToDate.Value.Trim() + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'></td>");
            //sb.Append("<td rowspan='2' colspan='2' align='center'>" + "PreAuth" + "</td>");
            //sb.Append("<td rowspan='2'  colspan='2' align='center'>" + "Claims" + "</td>");
            //sb.Append("<td rowspan='2' align='center'></td>");
            //sb.Append("<td rowspan='2' align='center'></td>");
            //sb.Append("<td rowspan='2' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Incentive (a)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='6' align='center'>" + "Consumables" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='6' align='center'>" + "Infrastructure" + "</td>");
            //sb.Append("<td bgcolor='#e8dbec' rowspan='2'  align='center'>" + "Others (d)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Others Income (d)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Others Expense (e)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Bank Charges (f)" + "</td>");

            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Fund Transferred(g)" + " </td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Fund Received (h)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Interest Credited in Hospital Account (i)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Interest sent to TNHSP (j)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Balance Interest (k=(i-j))" + "</td>");

            sb.Append("<td bgcolor='#e8dbec' rowspan='2' align='center'>" + "Total" + "</td>");
            //sb.Append("<td rowspan='2' align='center'>" + "Balance" + "</td>");
            sb.Append("</tr>");


            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Manpower" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Drug" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Implants" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - TNMSC" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Others" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total of Consumables (b)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Manpower" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Beds" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - PWD" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Proposals - TNMSC" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Others" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total of Infrastructure (c)" + "</td>");
            sb.Append("</tr>");


            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "District" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Hospital/Institution" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Entity Name" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Department	" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Directorate " + "</td>");
            //sb.Append("<td align='center'>" + "Count" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Count" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Actual Fund to Hospital (X)" + "</td>");
            //sb.Append("<td align='center'>" + "Corpus Fund - 28% of approved amount" + "</td>");
            //sb.Append("<td align='center'>" + "Fund To Bank" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
             

            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "((a+b+c+e+f+g) - (d+h))" + "</td>"); 
            //sb.Append("<td align='center'>" + "(x-y)" + "</td>");
            sb.Append("</tr>");
        }
        else
        {
            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td colspan='7' align='left'>" + "Claims Report : From " + txtFromDate.Value.Trim() + "  To " + txtToDate.Value.Trim() + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'></td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='2' align='center'>" + "PreAuth" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='2' align='center'>" + "Claims" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' colspan='2' align='center'>" + "Total Approved Claims Amount" + "</td>");
            //sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total Approved " + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Corpus Fund - 28%" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Actual Fund to " + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Others " + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Fund " + "</td>");
            //sb.Append("<td rowspan='2' align='center'>" + "15% of approved amount - Incentive (a)" + "</td>");
            //sb.Append("<td colspan='5' align='center'>" + "45% of approved amount - Consumables" + "</td>");
            //sb.Append("<td colspan='6' align='center'>" + "20% of approved amount - Infrastructure" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Total Expenditure done" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Balance" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Overall Balance From " + ddlOverReportStartFrom.SelectedItem.Text.ToString().Trim() + " to Till Date " + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Last Modified date" + "</td>");
            sb.Append("</tr>");


            //sb.Append("<tr style='font-weight:bold'>");
            //sb.Append("<td align='center'>" + "Drug" + "</td>");
            //sb.Append("<td align='center'>" + "Implants" + "</td>");
            //sb.Append("<td align='center'>" + "Proposals - TNMSC" + "</td>");
            //sb.Append("<td align='center'>" + "Others" + "</td>");
            //sb.Append("<td align='center'>" + "Total of 45% (b)" + "</td>");
            //sb.Append("<td align='center'>" + "Manpower" + "</td>");
            //sb.Append("<td align='center'>" + "Beds" + "</td>");
            //sb.Append("<td align='center'>" + "Proposals - PWD" + "</td>");
            //sb.Append("<td align='center'>" + "Proposals - TNMSC" + "</td>");
            //sb.Append("<td align='center'>" + "Others" + "</td>");
            //sb.Append("<td align='center'>" + "Total of 20% (c)" + "</td>");
            //sb.Append("</tr>");


            sb.Append("<tr style='font-weight:bold'>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "District" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Hospital/Institution" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Entity Name" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='left'>" + "Department	" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='left'>" + "Directorate " + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            //sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Claims Amount" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Count" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "Amt" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "of approved amount" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Hospital (X)" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Income (d)" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "Received (h)" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "Amt" + "</td>");
            //sb.Append("<td align='center'>" + "" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "by the dept./inst(y)" + "</td>");
            sb.Append("<td bgcolor='#e8dbec' align='center'>" + "((x+d+h)-y)" + "</td>");
            sb.Append("<td bgcolor='#a9c5e2' align='center'>" + "((x+d+h) - (a+b+c+e+f+g))" + "</td>");
            sb.Append("</tr>");
        }
        

        ////Header
        //sb.Append("<tr style='font-weight:bold'>");
        //for (int i = 0; i < oDt.Columns.Count; i++)
        //{
        //    sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        //}
        //sb.Append("</tr>");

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
                string backcolor = string.Empty;
                if (ddlreportType.SelectedValue.ToString().Trim().Equals("1"))
                {
                    if (i == 1 || i == 3 || i == 5 || i == 6 || i == 9 || i == 10 || i == 12 || i == 14 || i == 15 || i == 16 || i == 17 || i == 18 || i == 19 || i == 26 || i == 27 || i == 29 || i == 30 || i == 34 || i == 36)
                    {
                        backcolor = "#dae9f9";
                    }
                }
                else if (ddlreportType.SelectedValue.ToString().Trim().Equals("2"))
                {
                    if (i == 1 || i == 3 || i == 6 || i == 7 || i == 8 || i == 9 || i == 10 || i == 11 || i == 18 || i == 19 || i == 21 || i == 22 || i == 26)
                    {
                        backcolor = "#dae9f9";
                    }
                }
                else
                {
                    if (i == 1 || i == 3 || i == 5 || i == 6 || i == 9 || i == 10 || i == 12 || i == 13|| i == 14 || i == 15 || i == 17)
                    {
                        backcolor = "#dae9f9";
                    }
                }

                if (double.TryParse(oDt.Rows[x][i].ToString(), out number))
                {
                    //if (Convert.ToString(oDt.Rows[x][i]).Length > 10) //Why we are checking for length > 15//Beacuse after 15 digit xls Will Concate multiple '0'
                    //{
                    //    sb.Append("<td bgcolor=" + backcolor +" >" + "`" + oDt.Rows[x][i] + "</td>");//adding apostrophe to convert as string 
                    //}
                    //else
                    //{
                    //    sb.Append("<td bgcolor=" + backcolor +" >" + oDt.Rows[x][i] + "</td>");
                    //}
                    sb.Append("<td bgcolor=" + backcolor + " >" + oDt.Rows[x][i] + "</td>");
                }
                else
                {
                    sb.Append("<td bgcolor=" + backcolor + " >" + oDt.Rows[x][i] + "</td>");
                }
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    protected void ddlService_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entityType = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        string Cachekey = "ExpenditureInbox_" + Session.SessionID;
        ImageButton3.Enabled = true;
        Expandmis.Enabled = true;
        Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        if (entityType.Equals("T"))
        {
            string service = "";
            if (!ddlService.SelectedItem.Text.ToString().Equals("Select"))
            {
                service = ddlService.SelectedItem.Text.ToString().Trim();
            }
            FillHospDdl(DDLtpaZone.SelectedItem.Text.ToString(), service, ddlMainHospital.SelectedValue);
            FillMainHospDdl(service, DDLtpaZone.SelectedItem.Text.ToString());
            getHospDepartment();
        }
    }



    protected void ddlMainHospital_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entityType = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        string Cachekey = "ExpenditureInbox_" + Session.SessionID;
        Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        if (entityType.Equals("T"))
        {
            string service = "";
            if (!ddlService.SelectedItem.Text.ToString().Equals("Select"))
            {
                service = ddlService.SelectedItem.Text.ToString().Trim();
            }
            FillHospDdl(DDLtpaZone.SelectedItem.Text.ToString(), service, ddlMainHospital.SelectedValue);
            getHospDepartment();
            //FillMainHospDdl(service, DDLtpaZone.SelectedItem.Text.ToString());
        }
    }
    protected void ddlHospital_SelectedIndexChanged(object sender, EventArgs e)
    {
        getHospDepartment();
    }
}