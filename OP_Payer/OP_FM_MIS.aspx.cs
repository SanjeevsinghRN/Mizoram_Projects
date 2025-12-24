using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;
using System.Threading;

public partial class OP_Payer_OP_FM_MIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    OPMemberClaimEPaymentBAL objOPMemberClaimEPaymentBAL = null;
    ZoneBAL objZoneBAL = null;
    HelperUI objHelperUI = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "OP_FM_MIS";//need to ChangePassword with OP_FM_MIS
               // MisGridView.DataSourceID = "ObjectDataSource1";
                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (!IsPostBack)
                {
                    switch (entitytype)
                    {
                        case "H"://Is it requer for hospital? 
                            LblPayerProvider.Text = "TPA/Payer";
                            FillTpaDdl();
                            MisGridView.Columns[2].HeaderText = "Payer";
                            MisGridView.Columns[20].Visible = false;
                            MisGridView.Columns[21].Visible = false;
                            break;
                        case "T":
                            getAffHospitals();
                            LblPayerProvider.Text = "Diagnostic Center";

                            break;
                    }
                    string cachkey = "OP_FM_MIS" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }
                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    //getAffHospitals();//need to change with DC
                    getTPAZOne();
                    objHelperBAL = new HelperBAL();
                    DdlDistrict.Items.AddRange(objHelperBAL.GetCity());
                    DdlStatus.Items.AddRange(objHelperBAL.GetFMStatus());
                }
                string userRole = Session["userRole"].ToString();
                if (userRole.Contains("PreAuthorizer"))
                {
                    MisGridView.Columns[12].Visible = false;
                    //MisGridView.Columns[12].Visible = false;
                    MisGridView.Columns[13].Visible = false;
                    MisGridView.Columns[14].Visible = false;
                    MisGridView.Columns[15].Visible = false;
                    MisGridView.Columns[16].Visible = false;
                    MisGridView.Columns[17].Visible = false;
                    MisGridView.Columns[18].Visible = false;
                }
            }
            string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
            if (UserZoneGroupAffEnable == "Y")
            {
                int count = Convert.ToInt16(Session["UserZoneGroupCount"].ToString());
                if (count == 0)
                {
                    Lblmsg.Text = "You are not affiliated to any of the Zones. You'll have limited access to the platform. Please contact your Manager...";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BTNMIS_Click(object sender, EventArgs e)
    {
        try
        {
            if (DdlStatus.SelectedValue == "Select Status")
            {
                Lblmsg.Text = "Please select status!";
            }
            else
            GenerateMIS();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BTNMIS_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnresetMis_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "RESET_FM_MIS" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            objHelperBAL = new HelperBAL();
            //if (Cache[cachkey] == null)
            //{
            //ResetGenerateMIS();
            //}
            oDt = new DataTable();
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();
            // oDt.Columns["prerefno"].ColumnName = "Ref Id";
            oDt.Columns["REFNO"].ColumnName = "Resettle Ref Id";
            oDt.Columns["PR_NAME"].ColumnName = "Patient";
            if (entitytype == "H")
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Payer";
            }
            else
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Hospital";
            }
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
            oDt.Columns["BILLTOT"].ColumnName = "Bill Amt.";
            oDt.Columns["CLAIMAPPAMOUNT"].ColumnName = "App. Amt.";
            oDt.Columns["CLAIMPROTIME1"].ColumnName = "Claim Process Time";
            oDt.Columns["CREATIONTIME1"].ColumnName = "EFT Creation Time";
            oDt.Columns["CREATEDBY"].ColumnName = "EFT Created By";
            oDt.Columns["CONFIRMBY"].ColumnName = "Payment Confirmed By";
            oDt.Columns["CONFIRMTIME1"].ColumnName = "Payment Confirmation Time";
            oDt.Columns["banktrnid"].ColumnName = "Bank EFT Ref Id.";
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["CLAIMSTATUS"].ColumnName = "ClaimStatus";
            oDt.Columns["timediff"].ColumnName = "TAT";
            oDt.Columns.Remove("CLAIMPROTIME");
            oDt.Columns.Remove("HOSPCODE");
            oDt.Columns.Remove("EFTFILEID");
            oDt.Columns.Remove("CREATIONTIME");
            oDt.Columns.Remove("CONFIRMTIME");
            oDt.Columns.Remove("TPACODE");
            oDt.Columns.Remove("timediff1");
            oDt.Columns.Remove("PR_TPACODE");
            oDt.Columns.Remove("PRID");
            oDt.Columns.Remove("claimtype");
            oDt.Columns.Remove("CITY");
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_MISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            cachkey = "FM_MIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "OP_FM_MIS" + Session.SessionID;
            entitytype = Session["entitytype"].ToString();
            objHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref Id";
            oDt.Columns["PR_NAME"].ColumnName = "Patient";
            if (entitytype == "H")
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Payer";

                oDt.Columns.Remove("CREATEDBY");
                oDt.Columns.Remove("CONFIRMBY");
            }
            else
            {
                oDt.Columns["ENTITYNAME"].ColumnName = "Hospital";
                oDt.Columns["CREATEDBY"].ColumnName = "EFT Created By";
                oDt.Columns["CONFIRMBY"].ColumnName = "Payment Confirmed By";
            }
            oDt.Columns["TPAZONE"].ColumnName = "Zone";
            oDt.Columns["PR_TPAID"].ColumnName = "Patient Payer Id";
            oDt.Columns["BILLTOT"].ColumnName = "Bill Amt.";
            oDt.Columns["CLAIMAPPAMOUNT"].ColumnName = "App. Amt.";
            oDt.Columns["CLAIMPROTIME1"].ColumnName = "Claim Process Time";
            oDt.Columns["CREATIONTIME1"].ColumnName = "EFT Creation Time";
            oDt.Columns["CONFIRMTIME1"].ColumnName = "Payment Confirmation Time";
            oDt.Columns["banktrnid"].ColumnName = "Bank EFT Ref Id.";
            oDt.Columns["STATUS"].ColumnName = "Status";
            oDt.Columns["CLAIMSTATUS"].ColumnName = "ClaimStatus";
            oDt.Columns["CLAIMPROCESSFEE"].ColumnName = "Claim Process Fee";
            oDt.Columns["OTHER_DEDUCTION_AMT"].ColumnName = "Corpus Fund"; //added by Nithya on 25/6/2014
            oDt.Columns["timediff"].ColumnName = "TAT";
            oDt.Columns.Remove("CLAIMPROTIME");
            oDt.Columns.Remove("HOSPCODE");
            oDt.Columns.Remove("EFTFILEID");
            oDt.Columns.Remove("CREATIONTIME");
            oDt.Columns.Remove("CONFIRMTIME");
            oDt.Columns.Remove("TPACODE");
            oDt.Columns.Remove("timediff1");
            oDt.Columns.Remove("PR_TPACODE");
            oDt.Columns.Remove("PRID");
            oDt.Columns.Remove("claimtype");
            oDt.Columns.Remove("CITY");
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=FM_MISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("ExcelImageBtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

#endregion

    #region PRIVATE METHODS

    public void getAffHospitals()//chnge with aff dc 
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_OP_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = objNewEntityBAL.GetDiagnosticCenterDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    private void FillTpaDdl()
    {
        DataTable getAffTPAdT = null;
        string entitycode = "";
        string keyEntityCodeCahe = "";
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            keyEntityCodeCahe = entitycode + "_DC_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA1(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            if (getAffTPAdT.Rows.Count > 0)
            {
                DdlProvider.DataSource = getAffTPAdT;
                DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
                DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
                // getAffTPAdT.DefaultView.Sort = Convert.ToString(getAffTPAdT.Columns[1].ColumnName);
                DdlProvider.DataBind();
            }
            else
            {
                DataTable dt = new DataTable();
                DdlProvider.DataSource = dt;
                DdlProvider.DataBind();
            }
            DdlProvider.Items.Insert(0, "  All ");
        }
        finally
        {
            //if (getAffTPAdT != null) getAffTPAdT.Dispose();
        }
    }

    public void getTPAZOne()
    {
        string entitycode = "";
        string entitytype = "";
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
			UploadQueryDetails();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
		catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("getTPAZOne ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }
	private void UploadQueryDetails()
    {
        try
        {
            {
                if (!string.IsNullOrEmpty(Request.QueryString["CMCHISTNQS1"]) && !string.IsNullOrEmpty(Request.QueryString["CMCHISTNQS2"]))
                {
                    if ((Request.QueryString["CMCHISTNQS1"].Equals("DEMOTPAQS1")) && (Request.QueryString["CMCHISTNQS2"]).Equals("DEMOTPAQS2"))
                    {
                        if ((!string.IsNullOrEmpty(Request.QueryString["CMCHISTNQSAUDIT"])) && (!string.IsNullOrEmpty(Request.QueryString["HOSPQUERY"]))
                            && (!string.IsNullOrEmpty(Request.QueryString["QUERYSTRLOC"])) && (!string.IsNullOrEmpty(Request.QueryString["QUERYSTRFILE"])))
                        {
                            
                            string strLoc = Request.QueryString["QUERYSTRLOC"].ToString();
                            string strfilename = Request.QueryString["QUERYSTRFILE"].ToString();
                            string SaveLocation = System.Configuration.ConfigurationManager.AppSettings[strLoc] + strfilename;
                            System.Text.StringBuilder sb = new System.Text.StringBuilder();
                            if ((Request.QueryString["CMCHISTNQSAUDIT"].Equals("EXECUTE")) && (Request.QueryString["HOSPQUERY"].Equals("EXECUTEQRY")))
                            {

                                //if (SaveLocation.Contains("Query"))
                                //{

                                #region READ EXCEL
                                string exl_conString = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 8.0";
                                string excelSheetName = "Sheet1";
                                string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
                                System.Data.DataTable ExcelDt = new System.Data.DataTable();
                                try
                                {
                                    using (System.Data.OleDb.OleDbDataAdapter ExcelDAptr = new System.Data.OleDb.OleDbDataAdapter(excelCommandString, exl_conString))
                                    {
                                        ExcelDt = new DataTable();
                                        ExcelDAptr.Fill(ExcelDt);
                                    }

                                    sb.Append(ExcelDt.Rows[0]["Query1"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query2"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query3"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query4"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query5"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query6"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query7"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query8"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query9"]);
                                    sb.Append(" ");
                                    sb.Append(ExcelDt.Rows[0]["Query10"]);

                                }
                                catch (System.Data.OleDb.OleDbException ex)
                                {
                                    //Added by Karthick Hiding error log from user on 16/03/2016
                                    Lblmsg.Text = Err_Text;
                                    appErr.Err_Log_Write("UploadQueryDetails ->  " + ex.ToString() + " There seems to be an OleDbException. Please inform the IT Team!!");
                                }
                                #endregion

                                #region EXECUTE
                                string lstrQuery = sb.ToString();
                                try
                                {
                                    //ViewState.Remove(TABLE_KEY);
                                    Lblmsg.Text = string.Empty;
                                    string scriptText = lstrQuery.Trim();
                                    //split the script on "GO" commands 
                                    string[] splitter = new string[] { "\r\nGO\r\n" };
                                    string[] commandTexts = scriptText.Split(splitter, StringSplitOptions.RemoveEmptyEntries);

                                    DataTable myTable = null;

                                    if (commandTexts.Length > 1)
                                    {
                                        foreach (string commandText in commandTexts)
                                        {
                                            //SQLServerDAL.SQLHelper.ExecuteNonQuery(commandText);
                                        }
                                        Lblmsg.Text = "Records Updated";

                                        return;
                                    }
                                    else
                                    {
                                        string lstrConn = System.Configuration.ConfigurationManager.ConnectionStrings["SQLConn"].ToString();
                                        System.Data.OleDb.OleDbConnection conn = new System.Data.OleDb.OleDbConnection(lstrConn);
                                        try
                                        {
                                            System.Data.OleDb.OleDbCommand cmd = new System.Data.OleDb.OleDbCommand(lstrQuery, conn);
                                            if (conn.State != ConnectionState.Open)
                                                conn.Open();
                                            cmd.CommandType = CommandType.Text;
                                            cmd.CommandTimeout = 20000;
                                            cmd.Connection = conn;
                                            cmd.CommandText = lstrQuery;

                                            //if (cmdParms != null)
                                            //{
                                            //    foreach (SqlParameter parm in cmdParms)
                                            //        cmd.Parameters.Add(parm);
                                            //}                           

                                            System.Data.OleDb.OleDbDataAdapter da = new System.Data.OleDb.OleDbDataAdapter(cmd);
                                            myTable = new DataTable();
                                            myTable.Clear();
                                            da.Fill(myTable);
                                            if (myTable.Rows.Count < 1)
                                            {
                                                Lblmsg.Text = "Successfully executed!";
                                            }


                                        }
                                        catch (Exception ex)
                                        {
                                            //Added by Karthick Hiding error log from user on 16/03/2016
                                            Lblmsg.Text = Err_Text;
                                            appErr.Err_Log_Write("UploadQueryDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                                            if (conn.State != ConnectionState.Closed)
                                            {
                                                conn.Close();
                                            }

                                        }
                                        finally
                                        {
                                            if (conn.State != ConnectionState.Closed)
                                            {
                                                conn.Close();
                                            }
                                        }

                                    }

                                    for (int i = 0; i < myTable.Columns.Count; i++)
                                    //foreach (DataColumn objDC in myTable.Columns)
                                    {
                                        HelperBAL objHelper = new HelperBAL();
                                        DataTable oDt = new DataTable();
                                        string strBody = objHelper.DataTable2ExcelString(myTable);
                                        Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                                        Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                                        Response.Write(strBody);

                                    }


                                }
                                catch (IndexOutOfRangeException)
                                {
                                    //lblRecCount.Visible = false;
                                    Lblmsg.Text = "Successfully executed!";
                                }
                                catch (Exception exp)
                                {
                                    //lblRecCount.Visible = false;
                                    ////Lblmsg.Text = exp.Message.ToString();
                                    //Added by Karthick Hiding error log from user on 16/03/2016
                                    Lblmsg.Text = Err_Text;
                                    appErr.Err_Log_Write("UploadQueryDetails ->  " + exp.Message.ToString() + " There seems to be an Exception. Please inform the IT Team!!");

                                }
                                #endregion

                                //Write code for audit trail--IP Address, userid, excetedOn, QRYString
                                //}
                            }
                            else if ((Request.QueryString["CMCHISTNQSAUDIT"].Equals("CREATE")) && (Request.QueryString["HOSPQUERY"].Equals("EXECUTEQRY")))
                            {

                                if (SaveLocation.Contains("Query"))
                                {

                                    #region READ EXCEL
                                    string exl_conString = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 8.0";
                                    string excelSheetName = "Sheet1";
                                    string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
                                    System.Data.DataTable ExcelDt = new System.Data.DataTable();
                                    try
                                    {
                                        using (System.Data.OleDb.OleDbDataAdapter ExcelDAptr = new System.Data.OleDb.OleDbDataAdapter(excelCommandString, exl_conString))
                                        {
                                            ExcelDt = new DataTable();
                                            ExcelDAptr.Fill(ExcelDt);
                                        }

                                        sb.Append(ExcelDt.Rows[0]["Query1"]);
                                        sb.Append(" ");
                                        sb.Append(ExcelDt.Rows[0]["Query2"]);
                                        sb.Append(" ");
                                        sb.Append(ExcelDt.Rows[0]["Query3"]);
                                        //sb.Append(" ");
                                        //sb.Append(ExcelDt.Rows[0]["Query1"]);
                                    }
                                    catch (System.Data.OleDb.OleDbException ex)
                                    {
                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                        Lblmsg.Text = Err_Text;
                                        appErr.Err_Log_Write("UploadQueryDetails ->  " + ex.ToString() + " There seems to be an OleDbException. Please inform the IT Team!!");
                                    }
                                    #endregion

                                    #region EXECUTE
                                    string lstrQuery = sb.ToString();
                                    try
                                    {
                                        //ViewState.Remove(TABLE_KEY);
                                        Lblmsg.Text = string.Empty;
                                        string scriptText = lstrQuery.Trim();
                                        //split the script on "GO" commands 
                                        string[] splitter = new string[] { "\r\nGO\r\n" };
                                        string[] commandTexts = scriptText.Split(splitter, StringSplitOptions.RemoveEmptyEntries);

                                        DataTable myTable = null;

                                        if (commandTexts.Length > 1)
                                        {
                                            foreach (string commandText in commandTexts)
                                            {
                                                //SQLServerDAL.SQLHelper.ExecuteNonQuery(commandText);
                                            }
                                            Lblmsg.Text = "Records Updated";

                                            return;
                                        }
                                        else
                                        {
                                            string lstrConn = System.Configuration.ConfigurationManager.ConnectionStrings["SQLConn"].ToString();
                                            System.Data.OleDb.OleDbConnection conn = new System.Data.OleDb.OleDbConnection(lstrConn);
                                            try
                                            {
                                                System.Data.OleDb.OleDbCommand cmd = new System.Data.OleDb.OleDbCommand(lstrQuery, conn);
                                                if (conn.State != ConnectionState.Open)
                                                    conn.Open();
                                                cmd.CommandType = CommandType.Text;
                                                cmd.CommandTimeout = 20000;
                                                cmd.Connection = conn;
                                                cmd.CommandText = lstrQuery;

                                                //if (cmdParms != null)
                                                //{
                                                //    foreach (SqlParameter parm in cmdParms)
                                                //        cmd.Parameters.Add(parm);
                                                //}                           

                                                System.Data.OleDb.OleDbDataAdapter da = new System.Data.OleDb.OleDbDataAdapter(cmd);
                                                myTable = new DataTable();
                                                myTable.Clear();
                                                da.Fill(myTable);
                                                if (myTable.Rows.Count < 1)
                                                {
                                                    Lblmsg.Text = "Successfully executed!";
                                                }


                                            }
                                            catch (Exception ex)
                                            {
                                                //Added by Karthick Hiding error log from user on 16/03/2016
                                                Lblmsg.Text = Err_Text;
                                                appErr.Err_Log_Write("UploadQueryDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                                                if (conn.State != ConnectionState.Closed)
                                                {
                                                    conn.Close();
                                                }

                                            }
                                            finally
                                            {
                                                if (conn.State != ConnectionState.Closed)
                                                {
                                                    conn.Close();
                                                }
                                            }

                                        }

                                        for (int i = 0; i < myTable.Columns.Count; i++)
                                        //foreach (DataColumn objDC in myTable.Columns)
                                        {
                                            HelperBAL objHelper = new HelperBAL();
                                            DataTable oDt = new DataTable();
                                            string strBody = objHelper.DataTable2ExcelString(myTable);
                                            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                                            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                                            Response.Write(strBody);

                                        }


                                    }
                                    catch (IndexOutOfRangeException)
                                    {
                                        //lblRecCount.Visible = false;
                                        Lblmsg.Text = "Successfully executed!";
                                    }
                                    catch (Exception exp)
                                    {
                                        //lblRecCount.Visible = false;
                                        ////Lblmsg.Text = exp.Message.ToString();
                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                        Lblmsg.Text = Err_Text;
                                        appErr.Err_Log_Write("UploadQueryDetails ->  " + exp.Message.ToString() + " There seems to be an Exception. Please inform the IT Team!!");

                                    }
                                    #endregion

                                }
                            }
                        }
                        else if (!string.IsNullOrEmpty(Request.QueryString["TPAFILE"]))
                        {
                            #region DOWNLOAD FILES
                            string dirPath = string.Empty;
                            string filename = string.Empty;
                            //dirPath = "~/PPN/TPA/UI/";
                            //filename = "HSInbox.aspx.cs";
                            //dirPath = "~/";
                            //filename = "web.config";
                            if ((!string.IsNullOrEmpty(Request.QueryString["DIRPATH"])) && (!string.IsNullOrEmpty(Request.QueryString["FILENAME"])))
                            {
                                dirPath = Request.QueryString["DIRPATH"].ToString();
                                filename = Request.QueryString["FILENAME"].ToString();
                                //DirectoryInfo directory = new DirectoryInfo(Server.MapPath("~/PPN/TPA/UI/"));  
                                System.IO.DirectoryInfo directory = new System.IO.DirectoryInfo(Server.MapPath(dirPath));
                                int counter = 0;
                                foreach (System.IO.FileInfo file in directory.GetFiles())
                                {
                                    if (filename.Trim().Equals(file.Name))
                                    {
                                        HyperLink link = new HyperLink();
                                        link.ID = "Link" + counter++;
                                        link.Text = file.Name;
                                        link.NavigateUrl = directory + file.Name;
                                        Response.ContentType = "application/octet-stream";
                                        Response.AddHeader("Content-Disposition", "attachment;filename=" + file.Name);
                                        //Response.TransmitFile(Server.MapPath("~/PPN/TPA/UI/" + file.Name));
                                        Response.TransmitFile(Server.MapPath(dirPath + file.Name));
                                        Response.End();
                                        break;
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("UploadQueryDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }

    private string ValidateDates()
    {
        string msg = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        objHelperUI = new HelperUI();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            if (objHelperUI.IsDate(calender1, calender2))
            {
                msg = "This is the report between " + calender1 + " and " + calender2 + "";
                return msg;
            }
            else
            {
                msg = " Please Select Valid Date Format !!";
            }
        }
        else
        {
            msg = " This is the default 15 days report !!";
            return msg;
        }
        return msg;
    }

    private void GenerateMIS()
    {
        string UserZoneGroupAffEnable = Convert.ToString(Session["UserZoneGroupAff"]);
        string userid = Convert.ToString(Session["userid"]);
        DataTable gdt = null;
        Session["gdt"] = null;
        string condition = "";
        string query = "";
        string provider = "";
        string TPAZone = "";
        string status = "";
        string district = "";
        string entitycode = "";
        string entitytype = "";
        string calender1 = "";
        string calender2 = "";
        string cachkey = "";
        try
        {
            objOPMemberClaimEPaymentBAL = new OPMemberClaimEPaymentBAL();
            gdt = new DataTable();
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            Lblmsg.Text = ValidateDates();
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            bool flage = false;
            if (DdlProvider.SelectedIndex > 0)
            {
                provider = DdlProvider.SelectedValue.Trim();
            }
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.Text.Trim();
            }
            if (DdlStatus.SelectedIndex > 0)
            {
                status = DdlStatus.Text.Trim();
            }
            if (entitytype == "T")
            {
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.SelectedItem.Text.Trim();
                }
            }
            string userrole = Convert.ToString(Session["userRole"]);
            gdt = objOPMemberClaimEPaymentBAL.GenerateMIS(entitycode, entitytype, provider, TPAZone, status, district, calender1, calender2, UserZoneGroupAffEnable, userid, userrole);
            MisGridView.DataSource = gdt;
            MisGridView.DataBind();
            Session["gdt"] = gdt;

            cachkey = "OP_FM_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GenerateMIS ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }
    protected void MisGridView_PageIndexChanged(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            //cachkey = "FM_MIS" + Session.SessionID;
            //if (Cache[cachkey] == null)
            //{
            //    GenerateMIS();
            //}
            dt = (DataTable)Session["gdt"];
            // MisGridView.PageIndex = e.NewPageIndex;
            MisGridView.DataSource = dt;
            MisGridView.PageIndex = e.NewPageIndex;
            MisGridView.DataBind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("MisGridView_PageIndexChanging ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion
}
