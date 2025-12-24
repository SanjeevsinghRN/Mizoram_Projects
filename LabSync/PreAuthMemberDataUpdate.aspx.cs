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
using Oracle.ManagedDataAccess.Client;
using System.Data.OleDb;
using System.IO;
public partial class LabSync_PreAuthMemberDataUpdate : System.Web.UI.Page
{
    string starpayercode = "T_10120"; //"STAR01";//  
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    UnZipFile objUnZipFile = new UnZipFile();
    int Uploadinmb = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            Lblmsg.Text = "";
            Label1.Text = "";
            if (!IsPostBack)
            {
                bool flag = true;
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {

                }
                else if (userRole.Contains("Admin") || userRole.Contains("Manager") || userRole.Contains("CMO") || userRole.Contains("Head"))
                {

                }
                else
                {
                    flag = false;
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }

                if (flag)
                {
                    LblEmail.Visible = false;
                    txtmail.Visible = false;
                    TR_empid.Visible = false;
                    BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
                    txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");

                    string entitycode = Session["entitycode"].ToString();

                    DdlRelation.Items.AddRange(Helper.GetRelation());
                    DdlMembCategory.Items.AddRange(HRM.GetCaste());
                    DataTable EntitynameDT = new DataTable();
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = Helper.GetALLTPA();
                    }
                    EntitynameDT = (DataTable)Application["AllTPA"];
                    if (EntitynameDT != null)
                    {
                        if (EntitynameDT.Rows.Count > 0)
                        {
                            DdlPayer.DataSource = EntitynameDT;
                            DdlPayer.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                            DdlPayer.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                            DdlPayer.DataBind();
                        }
                    }
                    DdlPayer.Items.Insert(0, "Select");
                    DdlPayer.Items[0].Value = "0";
                }

            }
        }

    }

    private bool FinalValidation()
    {
        long result;
        bool isempid = false;
        if (txtpname.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Patient Name !!";
            return false;
        }
        else if (txtage.Value.Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Age !!";
            return false;
        }
        else if (DDLtpaZone.SelectedIndex < 1)
        {
            MessageLBL.Text = "Please Select Payer Zone !!";
            return false;
        }
        else
        {
            if (txttpaid.Value.Trim().Length < 1)
            {
                if (txtpolno.Value.Trim().Length < 1)
                {
                    MessageLBL.Text = "Please Enter Payer ID or Policy No. !!";
                    return false;
                }
                else
                {
                    return true;
                }

            }
            else
            {
                return true;
            }
        }
    }

    private void FillBoardAndDistrict()
    {
        string payercode = DdlPayer.SelectedValue;
        string Cachekey = "PayerWelfareBoard_" + payercode;
        if (Cache[Cachekey] == null)
        {
            PowerUser.GetPayerWelfareBoard(payercode);
        }
        DataTable BoardDt = (DataTable)Cache[Cachekey];
        if (BoardDt != null)
        {
            DdlWelfareboard.DataSource = BoardDt;
            DdlWelfareboard.DataTextField = BoardDt.Columns[0].ToString();
            DdlWelfareboard.DataValueField = BoardDt.Columns[0].ToString();
            DdlWelfareboard.DataBind();
        }
        DdlWelfareboard.Items.Insert(0, "Select Board Name");
        DdlWelfareboard.Items[0].Value = "0";
        int itemcnt = DdlWelfareboard.Items.Count;
        DdlWelfareboard.Items.Insert(itemcnt, "Others");
        DdlWelfareboard.Items[itemcnt].Value = "Others";

        Cachekey = "EntityDistrict_" + payercode;
        if (Cache[Cachekey] == null)
        {
            PowerUser.GetEntityDistrict(payercode);
        }
        BoardDt = (DataTable)Cache[Cachekey];
        if (BoardDt != null)
        {
            DdlDistrict.DataSource = BoardDt;
            DdlDistrict.DataTextField = BoardDt.Columns[0].ToString();
            DdlDistrict.DataValueField = BoardDt.Columns[0].ToString();
            DdlDistrict.DataBind();
        }
        DdlDistrict.Items.Insert(0, "Select District");
        DdlDistrict.Items[0].Value = "0";
    }

    private void fillZone()
    {
        DDLtpaZone.Items.Clear();
        bool isfound = false;
        string payercode = DdlPayer.SelectedValue;
        if (Cache["AffZone"] == null)
        {
            Helper.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        if (DdlPayer.SelectedIndex > 0)
        {
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Contains(payercode))
                {
                    isfound = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (int j = 0; j < Zonename.Length; j++)
                    {
                        DDLtpaZone.Items.Insert(j, Zonename[j]);
                        DDLtpaZone.Items[j].Value = Zonename[j];
                    }
                    break;
                }
            }
        }
        if (!isfound)
        {
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = Helper.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = zonedt.Columns[0].ToString();
            DDLtpaZone.DataValueField = zonedt.Columns[0].ToString();
            DDLtpaZone.DataBind();
        }
        DDLtpaZone.Items.Insert(0, "Select Payer Zone");
        DDLtpaZone.Items[0].Value = "0";
        if (DDLtpaZone.Items.FindByValue("CHENNAI") != null)
        {
            DDLtpaZone.Items.FindByValue("CHENNAI").Selected = true;
        }

    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            try
            {
                string sql1 = "UPDATE PATIENTINFODETAILS set PR_NAME=:vPR_NAME,PR_SEX=:vPR_SEX,PR_CORP=:vPR_CORP,PR_CORPID=:vPR_CORPID,PR_TPAID=:vPR_TPAID,PR_MOBILE=:vPR_MOBILE,PR_POLTYPE=:vPR_POLTYPE,PR_POLNO=:vPR_POLNO,PR_ADD=:vPR_ADD,PR_MAILID=:vPR_MAILID,EMPLOYEENAME=:vEMPLOYEENAME,RELATION=:vRELATION,PR_AGE=:vPR_AGE,CITY=:vCITY,COUNTRY=:vCOUNTRY,POSTCODE=:vPOSTCODE,TPAZONE=:vTPAZONE,PR_INSCOMP=:vPR_INSCOMP,TOKEN_VAL=:vTOKEN_VAL where REFNO=:vREFNO";
                string sql2 = "UPDATE PPN_PATADDINFO SET MEMBCATEGORY=:vMEMBCATEGORY,EMPCATEGORY=:vEMPCATEGORY,DISTRICT=:vDISTRICT,STATE=:vSTATE,REFERRER_TYPE=:vREFERRER_TYPE,REFERRER_REM=:vREFERRER_REM where REFNO=:vREFNO";

                string sql3 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";
                OracleCommand InsCmd = new OracleCommand(sql1, conn);
                OracleCommand InsCmd1 = new OracleCommand(sql2, conn);                
                OracleCommand cmd3 = new OracleCommand(sql3, conn);

                bool emailSend = false;
                string tpaname = DdlPayer.SelectedItem.Text;
                string TPACode = DdlPayer.SelectedValue;
                string pname = txtpname.Value.Trim();
                string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
                string to = txtmail.Value.Trim();
                string tomobile = txtmobile.Value.Trim();
                string address = txtaddr.Value.Trim();
                if (address.Length > 75)
                {
                    address = address.Substring(0, 75);
                }
                string boardname = "";
                if (DdlWelfareboard.SelectedIndex > 0)
                {
                    boardname = DdlWelfareboard.SelectedItem.Text;
                }
                string relation = "";
                if (DdlRelation.SelectedIndex > 0)
                {
                    relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
                }
                string district = "";
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.SelectedItem.Text;
                }

                # region Parameters

                InsCmd.Parameters.Add("vPR_NAME", pname);
                InsCmd.Parameters.Add("vPR_SEX", ddlsex.SelectedItem.Text);
                InsCmd.Parameters.Add("vPR_CORP", txtcorporate.Value.Trim());
                InsCmd.Parameters.Add("vPR_CORPID", txtEmpID.Value.Trim());
                InsCmd.Parameters.Add("vPR_TPAID", txttpaid.Value.Trim());
                InsCmd.Parameters.Add("vPR_MOBILE", txtmobile.Value.Trim());
                InsCmd.Parameters.Add("vPR_POLTYPE", boardname);
                InsCmd.Parameters.Add("vPR_POLNO", txtpolno.Value.Trim());
                InsCmd.Parameters.Add("vPR_ADD", address);
                InsCmd.Parameters.Add("vPR_MAILID", to);
                InsCmd.Parameters.Add("vEMPLOYEENAME", txtEmpName.Value.Trim());
                InsCmd.Parameters.Add("vRELATION", relation);
                InsCmd.Parameters.Add("vPR_AGE", txtage.Value.Trim() + " " + DDlage.SelectedItem.Text);
                InsCmd.Parameters.Add("vCITY", CityTB.Text.Trim());
                InsCmd.Parameters.Add("vCOUNTRY", CountryTB.Text.Trim());
                InsCmd.Parameters.Add("vPOSTCODE", PostalCodeTB.Text.Trim());
                InsCmd.Parameters.Add("vTPAZONE", DDLtpaZone.SelectedItem.Text);
                InsCmd.Parameters.Add("vINSCOMP", "");
                InsCmd.Parameters.Add("vTOKEN_VAL", TxtCGHSCardValidity.Text.Trim());
                InsCmd.Parameters.Add("vREFNO", Convert.ToString(ViewState["REFNO"]));

                InsCmd1.Parameters.Add("vMEMBCATEGORY", DdlMembCategory.SelectedItem.Text);
                InsCmd1.Parameters.Add("vEMPCATEGORY", TxtEmpcategory.Value.Trim());
                InsCmd1.Parameters.Add("vDISTRICT", district);
                InsCmd1.Parameters.Add("vSTATE", TxtState.Text.Trim());
                InsCmd1.Parameters.Add("vreferertype", RadRef.SelectedItem.Text);
                InsCmd1.Parameters.Add("vRefererrem", TxtRefRem.Value.Trim());
                InsCmd1.Parameters.Add("vREFNO", Convert.ToString(ViewState["REFNO"]));

                cmd3.Parameters.Add("@vREFNO", Convert.ToString(ViewState["REFNO"]));
                cmd3.Parameters.Add("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                cmd3.Parameters.Add("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                cmd3.Parameters.Add("@vUSERID", Convert.ToString(Session["userid"]));
                cmd3.Parameters.Add("@vUSERNAME", Convert.ToString(Session["username"]));
                cmd3.Parameters.Add("@vUSERROLE", Convert.ToString(Session["userrole"]));
                cmd3.Parameters.Add("@vRESETTYPE", "MEMBER DATA");

                # endregion

                conn.Open();
                InsCmd.ExecuteNonQuery();
                InsCmd1.ExecuteNonQuery();
                cmd3.ExecuteNonQuery();
                
                conn.Close();
                InsCmd.Dispose();
                InsCmd1.Dispose();
                cmd3.Dispose();
               

                Lblmsg.Text = "Patient " + txtpname.Value + "'s Details has been Updated !!";
                ResetFields();
                Tab_MemData.Visible = false;
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "document.getElementById('<%=Textsearch.ClientID%>').value='';", true);
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception...Patient Details cannot be Updated !!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }
    }

    private void ResetFields()
    {
        txtpname.Value = "";
        txtmobile.Value = "";
        ddlsex.ClearSelection();
        txtcorporate.Value = "";
        txtEmpID.Value = "";
        txttpaid.Value = "";

        txtmobile.Value = "";
        // txtcardtype.Text = "";
        DdlWelfareboard.ClearSelection();
        txtpolno.Value = "";
        txtaddr.Value = "";
        txtmail.Value = "";
        txtEmpName.Value = "";
        DdlRelation.ClearSelection();
        txtage.Value = "";
        CityTB.Text = "";
        CountryTB.Text = "";
        PostalCodeTB.Text = "";

        TxtEmpcategory.Value = "";
        DdlMembCategory.ClearSelection();
        // TxtDistrict.Text = "";
        DdlDistrict.ClearSelection();
        TxtState.Text = "";
        TxtRefRem.Value = "";
        TxtCGHSCardValidity.Text = "";
        DdlDistrict.Enabled = true;
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string refno = Textsearch.Text.Trim();
        if (refno.Length > 2)
        {
            string sql = "SELECT a.REFNO,PR_NAME,PR_SEX,PR_CORP,PR_CORPID,PR_TPA,PR_TPAID,PR_MOBILE ,PR_POLTYPE,PR_POLNO,PR_ADD,PR_MAILID,EMPLOYEENAME,RELATION,TPACODE,PR_AGE,TPAZONE ,b.MEMBCATEGORY,EMPCATEGORY,DISTRICT,STATE,CITY,POSTCODE,TOKEN_VAL,REFERRER_TYPE,REFERRER_REM  FROM patientinfodetails a LEFT OUTER JOIN PPN_PATADDINFO b ON(a.refno=b.refno) WHERE a.refno=:vrefno ";

            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype != "HS")
            {
                sql += " AND TPACODE=:vTPACODE";
            }
            OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.Parameters.Add("@vrefno", refno);
            if (entitytype != "HS")
            {
                string payercode = Convert.ToString(Session["entitycode"]);
                cmd.Parameters.Add("@vTPACODE", payercode);
            }
            OracleDataAdapter adpt = new OracleDataAdapter(cmd);
            DataTable dt = new DataTable();
            try
            {
                adpt.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Tab_MemData.Visible = true;
                    DataRow drow = dt.Rows[0];
                    txtpname.Value = drow["PR_NAME"].ToString();
                    txtmobile.Value = drow["PR_MOBILE"].ToString();
                    string[] age = Convert.ToString(drow["PR_AGE"]).Split(' ');
                    if (age.Length == 2)
                    {
                        txtage.Value = age[0];
                        if (DDlage.Items.FindByText(age[1]) != null)
                        {
                            DDlage.ClearSelection();
                            DDlage.Items.FindByText(age[1]).Selected = true;
                        }
                    }
                    else
                    {
                        txtage.Value = age[0];
                    }

                    if (ddlsex.Items.FindByText(drow["PR_SEX"].ToString().Trim()) != null)
                    {
                        ddlsex.ClearSelection();
                        ddlsex.Items.FindByText(drow["PR_SEX"].ToString().Trim()).Selected = true;
                    }

                    CityTB.Text = drow["CITY"].ToString();
                    txtaddr.Value = drow["PR_ADD"].ToString();
                    TxtState.Text = drow["STATE"].ToString();
                    txtmail.Value = drow["PR_MAILID"].ToString();
                    PostalCodeTB.Text = drow["POSTCODE"].ToString();
                    txtpolno.Value = drow["PR_POLNO"].ToString();

                    txttpaid.Value = drow["PR_TPAID"].ToString();
                    txtEmpName.Value = drow["EMPLOYEENAME"].ToString();
                    txtEmpID.Value = drow["PR_CORPID"].ToString();
                    txtcorporate.Value = drow["PR_CORP"].ToString();
                    TxtCGHSCardValidity.Text = drow["TOKEN_VAL"].ToString();
                    if (DdlPayer.Items.FindByValue(drow["TPACODE"].ToString().Trim()) != null)
                    {
                        DdlPayer.ClearSelection();
                        DdlPayer.Items.FindByValue(drow["TPACODE"].ToString().Trim()).Selected = true;
                        DdlPayer.Enabled = false;
                    }
                    fillZone();
                    FillBoardAndDistrict();
                    if (DDLtpaZone.Items.FindByValue(drow["TPAZONE"].ToString()) != null)
                    {
                        DDLtpaZone.ClearSelection();
                        DDLtpaZone.Items.FindByValue(drow["TPAZONE"].ToString()).Selected = true;
                    }
                    if (DdlWelfareboard.Items.FindByText(drow["PR_POLTYPE"].ToString().ToUpper()) != null)
                    {
                        DdlWelfareboard.ClearSelection();
                        DdlWelfareboard.Items.FindByText(drow["PR_POLTYPE"].ToString().ToUpper()).Selected = true;
                    }

                    string[] Relation = drow["RELATION"].ToString().Split('|');
                    if (Relation.Length == 2)
                    {
                        if (DdlRelation.Items.FindByValue(Relation[0]) != null)
                        {
                            DdlRelation.ClearSelection();
                            DdlRelation.Items.FindByValue(Relation[0]).Selected = true;
                        }
                    }

                    TxtEmpcategory.Value = drow["EMPCATEGORY"].ToString();
                    if (DdlMembCategory.Items.FindByText(drow["MEMBCATEGORY"].ToString()) != null)
                    {
                        DdlMembCategory.ClearSelection();
                        DdlMembCategory.Items.FindByText(drow["MEMBCATEGORY"].ToString()).Selected = true;
                    }
                    if (DdlDistrict.Items.FindByText(drow["DISTRICT"].ToString().ToUpper()) != null)
                    {
                        DdlDistrict.ClearSelection();
                        DdlDistrict.Items.FindByText(drow["DISTRICT"].ToString().ToUpper()).Selected = true;
                    }


                    if (RadRef.Items.FindByText(drow["REFERRER_TYPE"].ToString()) != null)
                    {
                        RadRef.ClearSelection();
                        RadRef.Items.FindByText(drow["REFERRER_TYPE"].ToString()).Selected = true;
                    }
                    TxtRefRem.Value = drow["REFERRER_REM"].ToString();
                    Lblmsg.Text = "Patient Name: " + drow["PR_NAME"].ToString() + "; Ref No: " + drow["REFNO"].ToString();
                    ViewState["REFNO"] = drow["REFNO"].ToString();
                    dt.Dispose();
                    cmd.Dispose();
                    adpt.Dispose();
                }
                else
                {
                    Tab_MemData.Visible = false;
                    Lblmsg.Text = "Invalid Refno !!";
                }
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception!!";
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
                dt.Dispose();
                cmd.Dispose();
                adpt.Dispose();
            }


        }
        else
        {
            Lblmsg.Text = "Please Enter a Valid Ref No";
        }

    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        if (FileUpload1.HasFile)
        {
            if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
            {
                string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (extension.ToLower().Equals(".xls") || (extension.ToLower().Equals(".csv")))
                {
                    string entitycode = Session["entitycode"].ToString();
                    string SaveLocation = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
                    string filename = entitycode + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                    filename = objUnZipFile.ReplaceSpecialCharacters(filename);
                    
                    SaveLocation = SaveLocation + filename;
                    FileUpload1.PostedFile.SaveAs(SaveLocation);

                    //string connectionString1 = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 8.0;";
                    string connectionString1 = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties ='Excel 8.0;IMEX=1;'";
                    string excelSheetName = "";
                    if (File.Exists(SaveLocation))
                    {
                        Excel.Application exclApp = new Excel.ApplicationClass();
                        Excel.Workbook workBook = exclApp.Workbooks.Open(SaveLocation, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                        Excel.Sheets sheets = exclApp.Worksheets;
                        foreach (Excel.Worksheet sheet in sheets)
                        {
                            excelSheetName = sheet.Name;
                            break;
                        }
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(sheets);
                        sheets = null;
                        workBook.Close(false, false, false);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(workBook);
                        workBook = null;
                        exclApp.Workbooks.Close();
                        exclApp.Application.Quit();
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(exclApp);
                        exclApp = null;

                        try
                        {
                            string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
                            OleDbDataAdapter dataAdapter = new OleDbDataAdapter(excelCommandString, connectionString1);
                            System.Data.DataTable ExcelDt = new System.Data.DataTable();
                            dataAdapter.Fill(ExcelDt);

                            int totalcnt = ExcelDt.Rows.Count;
                            if (totalcnt > 0)
                            {
                                string[] refnos = new string[totalcnt];
                                string[] patientName = new string[totalcnt];
                                string[] Age = new string[totalcnt];
                                string[] Sex = new string[totalcnt];
                                string[] Address = new string[totalcnt];
                                string[] District = new string[totalcnt];
                                int i = 0;

                                bool isValidExcel = true;
                                string[] columHeader = new string[] { "SI NO", "CLAIM NO", "PATIENT NAME", "AGE", "SEX", "ADDRESS", "DISTRICT" };
                                if (ExcelDt.Columns.Count >= columHeader.Length)
                                {                                   
                                    for (int j = 0; j < columHeader.Length; j++)
                                    {                                        
                                        if (!ExcelDt.Columns[j].ColumnName.Trim().Equals(columHeader[j]))
                                        {
                                            isValidExcel = false;
                                            break;
                                        }                                            
                                    }
                                }
                                else
                                {
                                    isValidExcel = false;
                                }
        
                                if (isValidExcel)
                                {
                                    DataTable Dbtable = new DataTable();
                                    DataTable InvalidDt = new DataTable();
                                    InvalidDt.Columns.Add("REFNO");
                                    InvalidDt.Columns.Add("PNAME");
                                    InvalidDt.Columns.Add("AGE");
                                    InvalidDt.Columns.Add("SEX");
                                    InvalidDt.Columns.Add("ADDRESS");
                                    InvalidDt.Columns.Add("DISTRICT");

                                    bool isrefnofound = false;
                                    int succescnt = 0;
                                    int failurecnt = 0;

                                    string patsex = "";
                                    string patage = "";
                                    int outage = 0;
                                    string[] PatientAge = new string[2];

                                    string entitytype = Convert.ToString(Session["entitytype"]);
                                    if (entitytype != "HS")
                                    {
                                        string sql = "SELECT REFNO from PATIENTINFODETAILS where TPACODE=:vTPACODE";
                                        OracleCommand cmd1 = new OracleCommand(sql, conn);
                                        cmd1.Parameters.Add("vTPACODE", entitycode);
                                        OracleDataAdapter adpt = new OracleDataAdapter(cmd1);
                                        adpt.Fill(Dbtable);
                                        
                                        foreach (DataRow grow in ExcelDt.Rows)
                                        {
                                            isrefnofound = false;
                                            patsex = grow[4].ToString().Trim().ToUpper();

                                            if ((grow[1].ToString().Trim().Length > 2) && (grow[2].ToString().Trim().Length > 2) && (grow[3].ToString().Trim().Length > 0) && (grow[4].ToString().Trim().Length > 2) && (grow[5].ToString().Trim().Length > 5) && (grow[6].ToString().Trim().Length > 2))
                                            {
                                                if (patsex.Equals("MALE") || patsex.Equals("FEMALE"))
                                                {
                                                    patage = grow[3].ToString().Trim();
                                                    PatientAge = patage.Split(' ');
                                                    if (Int32.TryParse(PatientAge[0], out outage))
                                                    {
                                                        foreach (DataRow dbrow in Dbtable.Rows)
                                                        {
                                                            if (dbrow["REFNO"].ToString().Equals(grow[1].ToString()))
                                                            {
                                                                isrefnofound = true;
                                                                refnos[i] = grow[1].ToString();

                                                                if (grow[2].ToString().Trim().Length > 30)
                                                                {
                                                                    patientName[i] = grow[2].ToString().Trim().ToUpper().Substring(0, 30);
                                                                }
                                                                else
                                                                {
                                                                    patientName[i] = grow[2].ToString().Trim().ToUpper();
                                                                }

                                                                if (grow[3].ToString().Trim().Length > 3)
                                                                {
                                                                    if (grow[3].ToString().ToUpper().Contains("MON"))
                                                                    {
                                                                        Age[i] = outage.ToString().Trim() + " Months";
                                                                    }
                                                                    else
                                                                    {
                                                                        Age[i] = grow[3].ToString().Trim();
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    Age[i] = outage.ToString().Trim() + " Years";
                                                                }
                                                                if (patsex.Equals("MALE"))
                                                                {
                                                                    Sex[i] = "Male";
                                                                }
                                                                else if (patsex.Equals("FEMALE"))
                                                                {
                                                                    Sex[i] = "Female";
                                                                }

                                                                if (grow[5].ToString().Trim().Length > 75)
                                                                {
                                                                    Address[i] = grow[5].ToString().Trim().ToUpper().Substring(0, 75);
                                                                }
                                                                else
                                                                {
                                                                    Address[i] = grow[5].ToString().Trim().ToUpper();
                                                                }
                                                                if (grow[6].ToString().Trim().Length > 100)
                                                                {
                                                                    District[i] = grow[6].ToString().Trim().ToUpper().Substring(0, 100);
                                                                }
                                                                else
                                                                {
                                                                    District[i] = grow[6].ToString().Trim().ToUpper();
                                                                }

                                                                i++;
                                                                succescnt++;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            if (!isrefnofound)
                                            {
                                                if (grow[1].ToString().Length > 3)
                                                {
                                                    failurecnt++;
                                                    DataRow invalidRow = InvalidDt.NewRow();
                                                    invalidRow["REFNO"] = grow[1].ToString();
                                                    invalidRow["PNAME"] = grow[2].ToString();
                                                    invalidRow["AGE"] = grow[3].ToString();
                                                    invalidRow["SEX"] = grow[4].ToString();
                                                    invalidRow["ADDRESS"] = grow[5].ToString();
                                                    invalidRow["DISTRICT"] = grow[6].ToString();
                                                    InvalidDt.Rows.Add(invalidRow);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        foreach (DataRow grow in ExcelDt.Rows)
                                        {
                                            isrefnofound = false;
                                            patsex = grow[4].ToString().Trim().ToUpper();
                                            if ((grow[1].ToString().Trim().Length > 2) && (grow[2].ToString().Trim().Length > 2) && (grow[3].ToString().Trim().Length > 0) && (grow[4].ToString().Trim().Length > 2) && (grow[5].ToString().Trim().Length > 5) && (grow[6].ToString().Trim().Length > 2))
                                            {
                                                if (patsex.Equals("MALE") || patsex.Equals("FEMALE"))
                                                {
                                                    patage = grow[3].ToString().Trim();
                                                    PatientAge = patage.Split(' ');
                                                    if (Int32.TryParse(PatientAge[0], out outage))
                                                    {
                                                        isrefnofound = true;
                                                        refnos[i] = grow[1].ToString();
                                                        if (grow[2].ToString().Trim().Length > 30)
                                                        {
                                                            patientName[i] = grow[2].ToString().Trim().ToUpper().Substring(0, 30);
                                                        }
                                                        else
                                                        {
                                                            patientName[i] = grow[2].ToString().Trim().ToUpper();
                                                        }

                                                        if (grow[3].ToString().Trim().Length > 3)
                                                        {                                                           
                                                            if (grow[3].ToString().ToUpper().Contains("MON"))
                                                            {
                                                                Age[i] = outage.ToString().Trim() + " Months";
                                                            }
                                                            else
                                                            {
                                                                Age[i] = grow[3].ToString().Trim();
                                                            }
                                                        }
                                                        else
                                                        {
                                                            Age[i] = outage.ToString().Trim() + " Years";
                                                        }

                                                        if (patsex.Equals("MALE"))
                                                        {
                                                            Sex[i] = "Male";
                                                        }
                                                        else if (patsex.Equals("FEMALE"))
                                                        {
                                                            Sex[i] = "Female";
                                                        }


                                                        if (grow[5].ToString().Trim().Length > 75)
                                                        {
                                                            Address[i] = grow[5].ToString().Trim().ToUpper().Substring(0, 75);
                                                        }
                                                        else
                                                        {
                                                            Address[i] = grow[5].ToString().Trim().ToUpper();
                                                        }
                                                        if (grow[6].ToString().Trim().Length > 100)
                                                        {
                                                            District[i] = grow[6].ToString().Trim().ToUpper().Substring(0, 100);
                                                        }
                                                        else
                                                        {
                                                            District[i] = grow[6].ToString().Trim().ToUpper();
                                                        }

                                                        i++;
                                                        succescnt++;
                                                    }
                                                }
                                            }

                                            if (!isrefnofound)
                                            {
                                                if (grow[1].ToString().Length > 3)
                                                {
                                                    failurecnt++;
                                                    DataRow invalidRow = InvalidDt.NewRow();
                                                    invalidRow["REFNO"] = grow[1].ToString();
                                                    invalidRow["PNAME"] = grow[2].ToString();
                                                    invalidRow["AGE"] = grow[3].ToString();
                                                    invalidRow["SEX"] = grow[4].ToString();
                                                    invalidRow["ADDRESS"] = grow[5].ToString();
                                                    invalidRow["DISTRICT"] = grow[6].ToString();
                                                    InvalidDt.Rows.Add(invalidRow);
                                                }
                                            }
                                            
                                        }
                                    }

                                    OracleCommand cmd = conn.CreateCommand();
                                    cmd.CommandText = "CLAIMDEMOGRAPHICUPDATE_STAR.Ppn_Claimdataupdate";
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    OracleParameter ReffnoArr = new OracleParameter();
                                    ReffnoArr.OracleDbType = OracleDbType.Varchar2;
                                    ReffnoArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    ReffnoArr.Value = refnos;
                                    ReffnoArr.Size = totalcnt;
                                    OracleParameter PnameArr = new OracleParameter();
                                    PnameArr.OracleDbType = OracleDbType.Varchar2;
                                    PnameArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    PnameArr.Value = patientName;
                                    PnameArr.Size = totalcnt;
                                    OracleParameter AgeArr = new OracleParameter();
                                    AgeArr.OracleDbType = OracleDbType.Varchar2;
                                    AgeArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    AgeArr.Value = Age;
                                    AgeArr.Size = totalcnt;

                                    OracleParameter SexArr = new OracleParameter();
                                    SexArr.OracleDbType = OracleDbType.Varchar2;
                                    SexArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    SexArr.Value = Sex;
                                    SexArr.Size = totalcnt;
                                    OracleParameter AddressArr = new OracleParameter();
                                    AddressArr.OracleDbType = OracleDbType.Varchar2;
                                    AddressArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    AddressArr.Value = Address;
                                    AddressArr.Size = totalcnt;
                                    OracleParameter DistrictArr = new OracleParameter();
                                    DistrictArr.OracleDbType = OracleDbType.Varchar2;
                                    DistrictArr.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                                    DistrictArr.Value = District;
                                    DistrictArr.Size = totalcnt;


                                    cmd.Parameters.Add(ReffnoArr);
                                    cmd.Parameters.Add(PnameArr);
                                    cmd.Parameters.Add(AgeArr);
                                    cmd.Parameters.Add(SexArr);
                                    cmd.Parameters.Add(AddressArr);
                                    cmd.Parameters.Add(DistrictArr);

                                    conn.Open();
                                    cmd.ExecuteNonQuery();

                                    string sql3 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";                                
                                    OracleCommand cmd3 = new OracleCommand(sql3, conn);
                                    if(filename.Length>30)
                                    {
                                        filename = filename.Substring(0, 30);
                                    }
                                    cmd3.Parameters.Add("@vREFNO", filename);
                                    cmd3.Parameters.Add("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                                    cmd3.Parameters.Add("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                                    cmd3.Parameters.Add("@vUSERID", Convert.ToString(Session["userid"]));
                                    cmd3.Parameters.Add("@vUSERNAME", Convert.ToString(Session["username"]));
                                    cmd3.Parameters.Add("@vUSERROLE", Convert.ToString(Session["userrole"]));
                                    cmd3.Parameters.Add("@vRESETTYPE", "MEMBER DATA");
                                    cmd3.ExecuteNonQuery();
                                    conn.Close();

                                    Dbtable.Dispose();
                                    InvalidDt.Dispose();
                                    string msg = succescnt.ToString() + " Patient's Demographic Details has been Updated !!";
                                    if (failurecnt > 0)
                                    {
                                        msg += "<br>Following " + failurecnt.ToString() + " Patients Details cannot be Updated as either Ref No is not Valid or some Mandatory fields are Missing !!";
                                        GridInvalid.DataSource = InvalidDt;
                                        GridInvalid.DataBind();
                                    }
                                    else
                                    {
                                        GridInvalid.DataSource = null;
                                        GridInvalid.DataBind();
                                    }
                                    Label1.Text = msg;
                                }
                                else
                                {
                                    Label1.Text = "Invalid Excel File Format!!";
                                }
                            }
                            else
                            {
                                Label1.Text = "Excel File does not have the Data !!";
                            }

                        }
                        catch (Exception ex)
                        {
                            Label1.Text = "Not a Valid Excel File !!";
                        }
                    }
                    else
                    {
                        Label1.Text = "Excel File Does not Exist!!";
                    }
                }
                else
                {
                    Label1.Text = "Only .xls and .csv files are Allowed !!";
                }
            }
            else
            {
                Label1.Text = "Excel File size is too large...Upload a File of size less than " + Uploadinmb + " MB !!";
            }
        }
    }
}

