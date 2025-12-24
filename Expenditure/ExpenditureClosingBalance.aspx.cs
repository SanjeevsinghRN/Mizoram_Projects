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
using System.Globalization;
using System.Threading;

public partial class Expenditure_ExpenditureClosingBalance : System.Web.UI.Page
{
    #region PRIVATE FIELDS
     HelperBAL objhelperBAL = null;
     ExpenditureBAL objExpenBAL = null;
     MasterTypeBAL objMasterTypeBAL = null;

    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    int Uploadinmb = 0;

     string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
     string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    UserBAL objUserBAL = new UserBAL();
    string specialCharError = "";

    BanksBAL GetBankBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objhelperBAL = new HelperBAL();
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
                    txtClosingBalanceAmount.Attributes.Add("onkeypress", "javascript:return false;");

                    objhelperBAL = new HelperBAL();
                    specialCharError = objhelperBAL.SpecialCharacterErrorMsg();

                    string strRefno = "";
                    string strHid = "0";

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);
                    string hospcode = Convert.ToString(Session["entitycode"]);

                    if (entitytype != "H")
                    {
                        Response.Redirect(logoutUrl);
                    }
                    if (entitytype == "H")
                    {
                        if (!(Session["hospOwnertype"].ToString().ToLower() == "government"))
                        {
                            Response.Redirect(logoutUrl);
                        }
                    }

                    GetAffiliatedProvider();

                    if (DdlProvider.SelectedIndex > 0)
                    {
                        string entitycode = DdlProvider.SelectedValue.ToString().Trim();
                        objExpenBAL = new ExpenditureBAL();
                        dt = objExpenBAL.FillExpenditureClosingBalanceGrid(entitycode, hospcode);
                        if (dt.Rows.Count > 0 && Request.QueryString["refno"] == null)
                        {
                            GV_Updatedate.DataSource = dt;
                            GV_Updatedate.DataBind();

                            tblEntry.Visible = false;
                            tblGrid.Visible = true;
                        }
                        else
                        {

                            tblEntry.Visible = true;
                            tblGrid.Visible = false;

                            //Fill Bank                    
                            GetBankBAL = new BanksBAL();
                            if (Application["AllBank"] == null)
                            {
                                Application["AllBank"] = GetBankBAL.GetALLBank();
                            }
                            DataTable hospDT = (DataTable)Application["AllBank"];
                            DropDownList[] BankDdls = new DropDownList[] { DdlBank1, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
                            DropDownList[] AccTypes = new DropDownList[] { DdlAcctype1, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
                            DropDownList[] purposes = new DropDownList[] { ddlAccPurpose1, ddlAccPurpose2, ddlAccPurpose3, ddlAccPurpose4, ddlAccPurpose5 };
                            TextBox[] AccBalances = new TextBox[] { txtAccBalance1, txtAccBalance2, txtAccBalance3, txtAccBalance4, txtAccBalance5 };

                            for (int i = 0; i < BankDdls.Length; i++)
                            {

                                BankDdls[i].DataSource = hospDT;
                                BankDdls[i].DataTextField = Convert.ToString(hospDT.Columns["ENTITYNAME"]);
                                BankDdls[i].DataValueField = Convert.ToString(hospDT.Columns["ENTITYCODE"]);
                                BankDdls[i].DataBind();

                                BankDdls[i].Items.Insert(0, "Select Bank");
                                BankDdls[i].Items[0].Value = "0";

                                AccTypes[i].Items.AddRange(objhelperBAL.GetAccType());
                                purposes[i].Items.AddRange(objhelperBAL.GetExpenditureClosingBalancePurpose());

                                AccBalances[i].Attributes.Add("OnKeyPress", "javascript:return isNumberKey(event);");
                            }
                            //End Fill Bank      

                            if (Request.QueryString["refno"] != null)
                            {
                                strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                                if (objhelperBAL.CheckBlackList(strRefno) != true)
                                {
                                    lblRefno.Text = strRefno;
                                    if (Request.QueryString["hid"] != null)
                                    {
                                        strHid = QueryStringModule.DecryptParam("hid", Request.QueryString["hid"].ToString());
                                        lblHistoryId.Text = Convert.ToString(strHid);
                                        BtnUpdateDate.Visible = false;
                                    }

                                    display(strRefno, strHid);
                                }
                                else
                                {
                                    lblMsg.Text = "Invalid Ref Id.";
                                }
                            }
                            else
                            {
                                txtClosingBalanceDate.Value = "10/01/2020";
                                txtHospital.Text = Session["entityname"].ToString();
                                txtDistrict.Text = Session["hospLoc"].ToString();
                                txtService.Text = Session["hospService"].ToString();
                                txtDepartment.Text = Session["hospDepartment"].ToString();

                                CreateAccoutRows();                                
                            }
                        }
                    }         
                    
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objExpenBAL != null) objExpenBAL = null;
        }
    }


    protected void ddlNoofAccounts_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CreateAccoutRows();
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
        finally
        {
           
        }
    }
    
    private void CreateAccoutRows()
    {
        HtmlTableRow[] rows = new HtmlTableRow[] { tr_account1, tr_account2, tr_account3, tr_account4, tr_account5 };
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].Visible = false;
        }

        if (ddlNoofAccounts.SelectedIndex > 0)
        {
            int totalAccounts = Convert.ToInt32(ddlNoofAccounts.SelectedItem.Value);
            for (int i = 0; i < totalAccounts; i++)
            {
                rows[i].Visible = true;
            }
        }
    }

    public void display(string refno, string hid)
    {
        objExpenBAL = new ExpenditureBAL();
        DataSet ds = null;
        DataTable dt = null;
        try
        {
            ds = new DataSet(); 
            ds = objExpenBAL.FillExpenditureClosingBalance(refno, hid);
            dt = ds.Tables[0];
            if (dt.Rows.Count > 0)
            {
                DataRow Expenseinfo = dt.Rows[0];
                txtService.Text = Expenseinfo["GH_SERVICE"].ToString();
                txtDistrict.Text = Expenseinfo["HOSPITAL_ZONE"].ToString();
                txtHospital.Text = Expenseinfo["HOSPNAME"].ToString();
                txtDepartment.Text = Expenseinfo["HOSPITAL_DEPARTMENT"].ToString();

                lblHistoryId.Text = Expenseinfo["HID"].ToString();
                txtClosingBalanceDate.Value = Expenseinfo["CLOSINGBALANCE_DATE1"].ToString();
                txtClosingBalanceAmount.Text = Expenseinfo["CLOSINGBALANCE_AMOUNT"].ToString();
                txtClosingBalanceRemarks.Text = Expenseinfo["CLOSINGBALANCE_REMARKS"].ToString();

                if (ddlNoofAccounts.Items.FindByValue(dt.Rows[0]["CLOSINGBALANCE_NO_OF_ACCOUNT"].ToString().ToUpper()) != null)
                {
                    ddlNoofAccounts.ClearSelection();
                    ddlNoofAccounts.Items.FindByValue(dt.Rows[0]["CLOSINGBALANCE_NO_OF_ACCOUNT"].ToString().ToUpper()).Selected = true;
                }

                HtmlTableRow[] rows = new HtmlTableRow[] { tr_account1, tr_account2, tr_account3, tr_account4, tr_account5 };
                Label[] rowNos = new Label[] { lblRowNo1, lblRowNo2, lblRowNo3, lblRowNo4, lblRowNo5 };
                DropDownList[] BankDdls = new DropDownList[] { DdlBank1, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
                TextBox[] IfscCodes = new TextBox[] { TxtIFSC1, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
                DropDownList[] AccTypes = new DropDownList[] { DdlAcctype1, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
                TextBox[] AccNos = new TextBox[] { TxtAcNo1, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
                TextBox[] TxtBeneficiaries = new TextBox[] { TxtBeneficiary1, TxtBeneficiary2, TxtBeneficiary3, TxtBeneficiary4, TxtBeneficiary5 };
                DropDownList[] purposes = new DropDownList[] { ddlAccPurpose1, ddlAccPurpose2, ddlAccPurpose3, ddlAccPurpose4, ddlAccPurpose5 };
                TextBox[] AccBalances = new TextBox[] { txtAccBalance1, txtAccBalance2, txtAccBalance3, txtAccBalance4, txtAccBalance5 };
                LinkButton[] lnkFiles = { linkButton1, linkButton2, linkButton3, linkButton4, linkButton5 };

                for (int i = 0; i < rows.Length; i++)
                {
                    rows[i].Visible = false;
                }

                DataTable dtAcc = ds.Tables[1];
                int totalAccounts = Convert.ToInt32(dtAcc.Rows.Count);
                for (int i = 0; i < totalAccounts; i++)
                {
                    DataRow dr = dtAcc.Rows[i];

                    rows[i].Visible = true;

                    rowNos[i].Text = dr["ROWNO"].ToString();

                    if (BankDdls[i].Items.FindByValue(dr["BANKCODE"].ToString()) != null)
                    {
                        BankDdls[i].ClearSelection();
                        BankDdls[i].Items.FindByValue(dr["BANKCODE"].ToString()).Selected = true;
                    }

                    IfscCodes[i].Text = dr["IFSCCODE"].ToString();

                    if (AccTypes[i].Items.FindByValue(dr["ACCTYPE"].ToString()) != null)
                    {
                        AccTypes[i].ClearSelection();
                        AccTypes[i].Items.FindByValue(dr["ACCTYPE"].ToString()).Selected = true;
                    }

                    AccNos[i].Text = dr["ACCNO"].ToString();
                    TxtBeneficiaries[i].Text = dr["ACCHOLDERNAME"].ToString();

                    if (purposes[i].Items.FindByValue(dr["PURPOSE"].ToString()) != null)
                    {
                        purposes[i].ClearSelection();
                        purposes[i].Items.FindByValue(dr["PURPOSE"].ToString()).Selected = true;
                    }

                    //dr["OTHERS"] = "";

                    AccBalances[i].Text = dr["BANKBALANCE"].ToString();

                    lnkFiles[i].Text = !String.IsNullOrEmpty(dr["OPENBALANCE_FILE1"].ToString()) ? dr["OPENBALANCE_FILE1"].ToString() : string.Empty;
                    

                }



            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (ds != null) ds.Dispose();
            if (objExpenBAL != null) objExpenBAL = null;
        }
    }

    protected void BtnUpdateDate_update(object sender, EventArgs e)
    {
        objExpenBAL = new ExpenditureBAL();
        DataTable dt = null;
        try
        {
            string[] strValue = new string[3];
            string ReffNo = string.Empty;
            string strHid = string.Empty;
            string strClosingDate = string.Empty;
            string refno = !String.IsNullOrEmpty(lblRefno.Text) ? lblRefno.Text.ToString() : string.Empty;

            
            string entitytype = Convert.ToString(Session["entitytype"]);
            string userrole = Convert.ToString(Session["userrole"]);
            string userid = Convert.ToString(Session["userid"]);
            string hospcode = Convert.ToString(Session["entitycode"]);
            string entitycode = DdlProvider.SelectedValue.ToString().Trim();


            Label[] rowNos = new Label[] { lblRowNo1, lblRowNo2, lblRowNo3, lblRowNo4, lblRowNo5 };
            DropDownList[] BankDdls = new DropDownList[] { DdlBank1, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
            TextBox[] IfscCodes = new TextBox[] { TxtIFSC1, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
            DropDownList[] AccTypes = new DropDownList[] { DdlAcctype1, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
            TextBox[] AccNos = new TextBox[] { TxtAcNo1, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
            TextBox[] TxtBeneficiaries = new TextBox[] { TxtBeneficiary1, TxtBeneficiary2, TxtBeneficiary3, TxtBeneficiary4, TxtBeneficiary5 };
            DropDownList[] purposes = new DropDownList[] { ddlAccPurpose1, ddlAccPurpose2, ddlAccPurpose3, ddlAccPurpose4, ddlAccPurpose5 };
            TextBox[] AccBalances = new TextBox[] { txtAccBalance1, txtAccBalance2, txtAccBalance3, txtAccBalance4, txtAccBalance5 };
            FileUpload[] files = { FileUpload1, FileUpload2, FileUpload3, FileUpload4, FileUpload5 };
            LinkButton[] lnkFiles = { linkButton1, linkButton2, linkButton3, linkButton4, linkButton5 };
            string[] ArrFileNames = new string[5];

            int totalAccounts = Convert.ToInt32(ddlNoofAccounts.SelectedItem.Value);           

            if (entitytype.Equals("H"))
            {
                if (validation())
                {
                    ExpenditureClosingBalanceBO BO = new ExpenditureClosingBalanceBO();
                    BO.REFNO = refno;
                    BO.ENTITYCODE = entitycode;
                    BO.SERVICE = txtService.Text.Trim();
                    BO.DISTRICT = txtDistrict.Text.Trim();
                    BO.HOSPCODE = hospcode;
                    BO.DEPARTMENT = txtDepartment.Text.Trim();

                    BO.CREATED_BY = Session["userid"].ToString();
                    BO.CREATED_ON = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    BO.CLOSINGBALANCE_DATE = txtClosingBalanceDate.Value.Trim();

                    double dblTotal = 0;
                    for (int i = 0; i < totalAccounts; i++)
                    {
                        double dblAppAmount = 0;
                        dblAppAmount = Double.TryParse(AccBalances[i].Text.Trim(), out dblAppAmount) ? Convert.ToDouble(AccBalances[i].Text.Trim()) : 0;
                        dblTotal += dblAppAmount;
                    }
                    BO.CLOSINGBALANCE_AMOUNT = dblTotal.ToString();

                    BO.CLOSINGBALANCE_NO_OF_ACCOUNT = ddlNoofAccounts.SelectedIndex > 0 ? ddlNoofAccounts.SelectedItem.Value : "0";
                    BO.CLOSINGBALANCE_REMARKS = txtClosingBalanceRemarks.Text.Trim();
                    
                    //-----------------------------Account Details--------------------
                    DataTable dtEmp = new DataTable();
                    dtEmp.Columns.Add("ROWNO");
                    dtEmp.Columns.Add("BANKCODE");
                    dtEmp.Columns.Add("IFSCCODE");
                    dtEmp.Columns.Add("ACCTYPE");
                    dtEmp.Columns.Add("ACCNO");
                    dtEmp.Columns.Add("ACCHOLDERNAME");
                    dtEmp.Columns.Add("PURPOSE");
                    dtEmp.Columns.Add("OTHERS");
                    dtEmp.Columns.Add("BANKBALANCE");
                    dtEmp.Columns.Add("OPENBALANCE_FILE1");
                    dtEmp.Columns.Add("OPENBALANCE_FILE2");                    

                    //save
                    strValue = objExpenBAL.InsertExpenditureClosingBalance(BO, userrole);

                    if (strValue!=null && strValue[2].Length > 0)
                    {
                        //upload files
                        ArrFileNames = UploadDocument(files, strValue[0].ToString(), strValue[1].ToString());
                       
                        for (int i = 0; i < totalAccounts; i++)
                        {
                            if (BankDdls[i].SelectedIndex > 0)
                            {
                                DataRow dr = dtEmp.NewRow();

                                dr["ROWNO"] = rowNos[i].Text;
                                dr["BANKCODE"] = BankDdls[i].SelectedItem.Value;
                                dr["IFSCCODE"] = IfscCodes[i].Text;
                                dr["ACCTYPE"] = AccTypes[i].SelectedItem.Value;
                                dr["ACCNO"] = AccNos[i].Text;
                                dr["ACCHOLDERNAME"] = TxtBeneficiaries[i].Text;
                                dr["PURPOSE"] = purposes[i].SelectedItem.Value;
                                dr["OTHERS"] = "";
                                dr["BANKBALANCE"] = AccBalances[i].Text;

                                if (files[i].PostedFile.FileName.Length > 1)
                                {
                                    dr["OPENBALANCE_FILE1"] = ArrFileNames[i].ToString();
                                }
                                else
                                {
                                    dr["OPENBALANCE_FILE1"] = lnkFiles[i].Text;
                                }

                                dr["OPENBALANCE_FILE2"] = string.Empty;

                                dtEmp.Rows.Add(dr);
                            }
                        }

                        string[] strSave = new string[1];
                        strSave = objExpenBAL.InsertExpenditureClosingBalanceAccount(dtEmp, strValue[0], strValue[1]);

                        if (strSave.Length > 0)
                        {                            
                            lblMsg.Text = strSave[0] + " Expenditure Closing Balance entry is Updated.";
                            tblEntry.Visible = false;
                            tblGrid.Visible = true;
                        }
                        else
                        {
                            lblMsg.Text = "The Expenditure Closing Balance entry is not Updated.";
                        }
                    }
                    else
                    {
                        lblMsg.Text = "The Expenditure Closing Balance entry is not Updated.";
                    }
                }
            }

            dt = objExpenBAL.FillExpenditureClosingBalanceGrid(entitycode, hospcode);
            GV_Updatedate.DataSource = dt;
            GV_Updatedate.DataBind();
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objExpenBAL != null) objExpenBAL = null;
        }

    }

    private string[] UploadDocument(FileUpload[] FileUploadDoc, string reffno, string hid)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("EXPENDITURE");
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
               
                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                strDate = strDate.Replace(":", "_");
                strDate = strDate.Replace(" ", "_");
                //reffno = strDate;
                
                strFilename = "ClosingBalance_" + reffno + "_" + hid + "_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 150);
                   }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }
    #endregion

    #region PRIVATE Methods


    protected void GV_Updatedate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            DataTable ageDt = null;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object ob_reffno = DataBinder.Eval(e.Row.DataItem, "refno");
                    Object ob_hid = DataBinder.Eval(e.Row.DataItem, "hid");
                    string reffno = ob_reffno.ToString();
                    String hid = ob_hid.ToString();

                    //HyperLink hypreffno = (HyperLink)e.Row.Cells[0].Controls[0];
                    //hypreffno.NavigateUrl = "ExpenditureClosingBalance.aspx?refno=" + reffno;
                    //hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);

                    //HyperLink hypHid = (HyperLink)e.Row.Cells[1].Controls[0];
                    //hypHid.NavigateUrl = "ExpenditureClosingBalance.aspx?refno=" + reffno + "&hid=" + hid;
                    //hypHid.NavigateUrl = QueryStringModule.Encrypt(hypHid.NavigateUrl);

                    HyperLink hypCdate = (HyperLink)e.Row.Cells[0].Controls[0];
                    hypCdate.NavigateUrl = "ExpenditureClosingBalance.aspx?refno=" + reffno;
                    hypCdate.NavigateUrl = QueryStringModule.Encrypt(hypCdate.NavigateUrl);

                }
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
            }
        }
    }

    protected void GV_Updatedate_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                Download_Click(Filename);
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("EXPENDITURE", filename);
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    private bool validation()
    {
        string calender1 = txtClosingBalanceDate.Value.Trim();
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        HelperBAL objHelperBAL = new HelperBAL();

        if (txtClosingBalanceDate.Value.Trim().Length < 10)
        {
             lblMsg.Text = "Please Enter Closing Balance Date.";
             return false;
        }
        if (txtClosingBalanceDate.Value.Trim().Length == 10) 
        {
            if (!DateTime.TryParse(txtClosingBalanceDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
            {
                lblMsg.Text = "Please Enter Valid Closing Balance Date.";
                return false;
            }
        }
        if (txtClosingBalanceDate.Value.Length > 0 && !objHelperBAL.checkDate(txtClosingBalanceDate.Value.Trim()))
        {
            lblMsg.Text = "Closing Balance Date format is wrong.";
            return false;
        }

        if (txtClosingBalanceAmount.Text.Length < 0)
        {
            lblMsg.Text = "Please Enter Closing Balance Amount";
            return false;
        }

        if (txtClosingBalanceAmount.Text.Trim().Length > 0 && !objHelperBAL.checkFloat(txtClosingBalanceAmount.Text.Trim()))
        {
            lblMsg.Text = "Please Enter Closing Balance Amount in Numeric with 2 decimals.";
            return false;
        }

        //if (txtClosingBalanceRemarks.Text.Trim().Length == 0)
        //{
        //    lblMsg.Text = "Please Enter Closing Balance Remarks";
        //    return false;
        //}

        if (txtClosingBalanceRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtClosingBalanceRemarks.Text.Trim()))
        {
            lblMsg.Text = specialCharError + " in Closing Balance Remarks.";
            return false;
        }



        DropDownList[] BankDdls = new DropDownList[] { DdlBank1, DdlBank2, DdlBank3, DdlBank4, DdlBank5 };
        TextBox[] IfscCodes = new TextBox[] { TxtIFSC1, TxtIFSC2, TxtIFSC3, TxtIFSC4, TxtIFSC5 };
        DropDownList[] AccTypes = new DropDownList[] { DdlAcctype1, DdlAcctype2, DdlAcctype3, DdlAcctype4, DdlAcctype5 };
        TextBox[] AccNos = new TextBox[] { TxtAcNo1, TxtAcNo2, TxtAcNo3, TxtAcNo4, TxtAcNo5 };
        TextBox[] TxtBeneficiaries = new TextBox[] { TxtBeneficiary1, TxtBeneficiary2, TxtBeneficiary3, TxtBeneficiary4, TxtBeneficiary5 };
        DropDownList[] purposes = new DropDownList[] { ddlAccPurpose1, ddlAccPurpose2, ddlAccPurpose3, ddlAccPurpose4, ddlAccPurpose5 };
        TextBox[] AccBalances = new TextBox[] { txtAccBalance1, txtAccBalance2, txtAccBalance3, txtAccBalance4, txtAccBalance5 };

        int totalAccounts = Convert.ToInt32(ddlNoofAccounts.SelectedItem.Value);
        for (int i = 0; i < totalAccounts; i++)
        {

            if (BankDdls[i].SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select Bank in RowNo " + (i+1);
                return false;
            }

            if (IfscCodes[i].Text.Trim().Length == 0)
            {
                lblMsg.Text = "Please Enter IFSC Code in RowNo " + (i + 1);
                return false;
            }

            if (AccTypes[i].SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select Account Type in RowNo " + (i + 1);
                return false;
            }

            if (AccNos[i].Text.Trim().Length == 0)
            {
                lblMsg.Text = "Please Enter Account Number in RowNo " + (i + 1);
                return false;
            }

            if (AccNos[i].Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(AccNos[i].Text.Trim()))
            {
                lblMsg.Text = "Account Number should be Numberic in RowNo " + (i + 1);
                return false;
            }

            if (TxtBeneficiaries[i].Text.Trim().Length == 0)
            {
                lblMsg.Text = "Please Enter Account Holder Name in RowNo " + (i + 1);
                return false;
            }

            if (TxtBeneficiaries[i].Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(AccBalances[i].Text.Trim()))
            {
                lblMsg.Text = specialCharError + " Account Holder Name in RowNo " + (i + 1);
                return false;
            }

            if (purposes[i].SelectedIndex == 0)
            {
                lblMsg.Text = "Please Select Purpose in RowNo " + (i + 1);
                return false;
            }            
            
            if (AccBalances[i].Text.Trim().Length == 0)
            {
                lblMsg.Text = "Please Enter Account Balance in RowNo " + (i + 1);
                return false;
            }

            if (AccBalances[i].Text.Trim().Length > 0 && !objHelperBAL.checkFloat(AccBalances[i].Text.Trim()))
            {
                lblMsg.Text = "Account Balance should be Numberic with 2 decimals RowNo " + (i + 1);
                return false;
            }
          
            //if (FileUpload1.PostedFile.FileName == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
            //    return false;
            //}

        }


        FileUpload[] upfileControls = { FileUpload1,FileUpload2,FileUpload3,FileUpload4,FileUpload5 };
        string chkname = "";
        string refno = string.Empty;
        
        for (int i = 0; i < upfileControls.Length; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    for (int k = 0; k < upfileControls.Length; k++)
                    {
                        if (i != k && upfileControls[k].PostedFile != null)
                        {
                            if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte...');", true);
                                return false;
                            }
                        }
                    }
                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                        return false;
                    }

                    if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB ');", true);
                        return false;
                    }
                }
            }

        }
        //END
        return true;
    }

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        NewEntityBAL objNewEntityBAL = new NewEntityBAL();
        string TPACodeY = "";
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
            if (DdlProvider.Items.Count == 1)
            {
                ViewState["TPAPAYER"] = "Y";
            }

        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DdlProvider.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the TPA/Payer.');", true);
            txtClosingBalanceAmount.Text = string.Empty;
            txtClosingBalanceRemarks.Text = string.Empty;
        }
        else
        {
            string entitycode = DdlProvider.SelectedValue.ToString().Trim();
            string hospcode = Session["entitycode"].ToString();
            objExpenBAL = new ExpenditureBAL();
            DataTable dt = objExpenBAL.FillExpenditureClosingBalanceGrid(entitycode, hospcode);
            if (dt.Rows.Count > 0)
            {
                GV_Updatedate.DataSource = dt;
                GV_Updatedate.DataBind();
            }
        }
       
    }
    #endregion
}
