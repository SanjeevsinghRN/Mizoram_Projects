using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Globalization;
using System.Threading;

public partial class LabSync_NewEntity : System.Web.UI.Page
{ 
    #region PRIVATE FIELD
    PowerEntityViewBO BO =null;
    NewEntityBAL BAL = null;
    HelperBAL HBAL =new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decentitycode = null;
    string decentitytype = null;
    string decHistoryId = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    int Uploadinmb = 0;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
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
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
                if (Request.QueryString["entitytype"] != null)
                {
                    decentitytype = QueryStringModule.DecryptParam("entitytype", Request.QueryString["entitytype"]);
                }                
                if (Request.QueryString["historyid"] != null)
                {
                    decHistoryId = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]);
                    BtnSaveEdit.Visible = false;
                    lblHistoryId.Text = "History ID : " + decHistoryId;
                }
                if (!IsPostBack)
                {

                    LinkButton lnkUpload = Page.FindControl("lnkHospEmpanelDocument") as LinkButton;
                    ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);

                    TxtMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    Txtpincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntitymobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPhone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtEntityphone.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtUserid.Attributes.Add("OnKeyPress", "javascript:return LoginIdValidate(event);");
                    TxtEntityfax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtUserFax.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtAltContactno.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    BtnSaveEdit.Attributes.Add("OnClick", "javascript:return ValidateFields();");
                    TxtMobile.Attributes.Add("OnPaste", "javascript:return false;");
                    Txtpincode.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtEntitymobile.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtPhone.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtEntityphone.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtEntityfax.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtUserFax.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtAltContactno.Attributes.Add("OnPaste", "javascript:return false;");
                    txtninId.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtninId.Attributes.Add("OnPaste", "javascript:return false;");
                    string userRole = Session["userrole"].ToString().Trim();
                    bool flag = true;
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Equals("Master Viewer"))
                    {
                        if (userRole.Contains("LabSync"))
                        {
                            DDLEntitytype.Items.AddRange(new HelperBAL().LabEntitySubType());
                        }
                        //else if (userRole.Contains("Power User"))
                        //{
                        //    if (userRole.Contains("Viewer"))
                        //    {
                        //        BtnSaveEdit.Visible = false;
                        //        checkbtn.Visible = false;
                        //    }
                        //    DDLEntitytype.Items.AddRange(new HelperBAL().LabEntitySubType());
                        //}
                        else
                        {
                            if (userRole.Contains("Power User") || userRole.Equals("Master Viewer"))
                            {
                                if (userRole.Contains("Viewer"))
                                {
                                    BtnSaveEdit.Visible = false;
                                    checkbtn.Visible = false;
                                }
                            }                             
                            if (Application["EntityNames"] == null)
                            {
                                Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
                            }
                            DataTable hospDT = (DataTable)Application["EntityNames"];
                            DDLEntitytype.DataSource = hospDT;
                            DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                            DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                            DDLEntitytype.DataBind();

                            DDLEntitytype.Items.Insert(0, "Select");
                            DDLEntitytype.Items[0].Value = "0";
                            hospDT.Dispose();

                            string entitytype = "";
                            bool isselected = true;
                            if (userRole.Equals("Power User"))
                            {
                                entitytype = "C";
                            }
                            else if (userRole.Contains("TPA"))
                            {
                                entitytype = "T";
                            }
                            else if (userRole.Contains("Hospital"))
                            {
                                entitytype = "H";
                            }
                            else
                            {
                                isselected = false;
                            }

                            if (isselected)
                            {
                                //if (DDLEntitytype.Items.FindByValue(entitytype) != null)
                                //{
                                //    DDLEntitytype.ClearSelection();
                                //    DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                                //}
                                //DDLEntitytype.Enabled = false;

                                if (entitytype != "H")
                                {
                                    DataView dv = new DataView(hospDT);
                                    dv.RowFilter = "entitytype ='" + entitytype + "'";

                                    DDLEntitytype.DataSource = dv.ToTable();
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    //DDLEntitytype.Items.Insert(0, "Select");
                                    //DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    if (DDLEntitytype.Items.FindByValue(entitytype) != null)
                                    {
                                        DDLEntitytype.ClearSelection();
                                        DDLEntitytype.Items.FindByValue(entitytype).Selected = true;
                                    }
                                    DDLEntitytype.Enabled = false;
                                }
                                else
                                {
                                    DataView dv = new DataView(hospDT);
                                    dv.RowFilter = "entitytype in ('H','AT','HD')";

                                    DDLEntitytype.DataSource = dv.ToTable();
                                    DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                    DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                    DDLEntitytype.DataBind();

                                    DDLEntitytype.Items.Insert(0, "Select");
                                    DDLEntitytype.Items[0].Value = "0";
                                    hospDT.Dispose();
                                    DDLEntitytype.Enabled = true;
                                }
                            }
                            else
                            {
                                DDLEntitytype.DataSource = hospDT;
                                DDLEntitytype.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
                                DDLEntitytype.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
                                DDLEntitytype.DataBind();

                                DDLEntitytype.Items.Insert(0, "Select");
                                DDLEntitytype.Items[0].Value = "0";
                                hospDT.Dispose();
                                DDLEntitytype.Enabled = true;
                            }
                        }
                    }
                    else
                    {
                        flag = false;
                        Response.Redirect(logoutUrl);
                    }

                    if (flag)
                    {
                        DdlCity.Items.AddRange(HBAL.GetCity());
                        DdlSecQuestion.Items.AddRange(new HelperBAL().GetSecurityQuestion());
                        DDLIndustry.Items.AddRange(HBAL.GetIndustry());
                        DDLIndustrySub.Items.Add(new ListItem("Select Sub Industry", "0"));

                        ddlHospEmpanelStatus.Items.AddRange(HBAL.GetEmpanelStatus());
                        ddlHospSpecialityType.Items.AddRange(HBAL.GetSpecialityType());
                        ddlHospSubType.Items.AddRange(HBAL.GetHospitalSubType());
                        ddlHospEmpanelReason.Items.Add(new ListItem("Select", "0"));

                        if ((decentitycode != null) && (decentitytype != null))
                        {
                            string entitycode = Convert.ToString(decentitycode);
                            string entitytype = Convert.ToString(decentitytype);
                            if ((entitycode.Length >= 3) && (entitycode.Length <= 30) && (entitytype.Length > 0) && (entitytype.Length < 5))
                            {
                                if ((HBAL.CheckBlackList(entitycode)) || (HBAL.CheckBlackList(entitytype)))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode !!');", true);
                                }
                                else
                                {
                                    fillentitydetails();
                                    FillHistoryGrid();
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entitycode !!');", true);
                            }
                        }
                    }

                }

            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }

    }


    private void FillHistoryGrid()
    {
        BAL = new NewEntityBAL();
        try
        {
            string entitycode = Convert.ToString(decentitycode);
            string entitytype = Convert.ToString(decentitytype);

            DataTable historyDataTable = new DataTable();
            historyDataTable = BAL.RetrivePowerEntityHistory(entitycode, entitytype);
            HistoryGridView.DataSource = historyDataTable;
            HistoryGridView.DataBind();

            if (decentitytype != "H")
            {
                HistoryGridView.Columns[2].Visible = false;
                HistoryGridView.Columns[3].Visible = false;
                HistoryGridView.Columns[4].Visible = false;
                HistoryGridView.Columns[5].Visible = false;
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("FillHistoryGrid ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("FillHistoryGrid ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
        finally
        {
            if (BAL != null) BAL = null;
        }
    }
    private string[] UploadDocument(FileUpload[] FileUploadDoc, string reffno)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[1];
        string strFilename = string.Empty;
        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("PROVIDER");
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);

                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                strDate = strDate.Replace(":", "_");
                strDate = strDate.Replace(" ", "_");
                //strFilename = reffno + "_" + strDate + "_" + "Empanel_Document";
                strFilename = reffno + "_" + "Empanel_Document" + "_" + strDate + ext;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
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
    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        string hosp_no = string.Empty;
        bool isupdate = false;
        string userRole = "";
        BO = new PowerEntityViewBO();
        try
        {
            if (FinalValidation())
            {
                BAL = new NewEntityBAL();
                HBAL = new HelperBAL();
                BO.ENTITYTYPE = "";
                BO.SUBENTITYTYPE = DDLEntitytype.SelectedValue;
                BO.ENTITYCODE = Convert.ToString(decentitycode);
                BO.ENTITYNAME = TxtEntityname.Text.Trim();
                BO.ADDRESS = TxtAddress.Text.Trim();
                BO.LOC = DdlCity.SelectedItem.Text;
                BO.PINCODE = Convert.ToInt64(Txtpincode.Text.Trim().ToString());
                BO.STATE = Txtstate.Text.Trim();
                BO.COUNTRY = Txtcountry.Text.Trim();
                BO.PHONE1 = TxtEntityphone.Text.Trim();
                BO.MOBILE = TxtEntitymobile.Text.Trim();
                BO.FAX = TxtEntityfax.Text.Trim();
                BO.EMAIL = TxtEntityemail.Text.Trim();
                BO.WEBADDRESS = TxtWeb.Text.Trim();
                BO.Createdby= Convert.ToString(Session["userid"]);
                BO.Creatorrole = Convert.ToString(Session["userrole"]);
                BO.Industry = "";
                if (DDLIndustry.SelectedIndex > 0)
                {
                    BO.Industry = DDLIndustry.SelectedItem.Text;
                }
                BO.SubIndustry = "";
                if (DDLIndustrySub.SelectedIndex > 0)
                {
                    BO.SubIndustry = DDLIndustrySub.SelectedItem.Text;
                }
                BO.ENTITYCREATEDBY = Convert.ToString(Session["entitycode"]);
                if (DdlProvOwnership.SelectedIndex > 0)
                {
                    BO.OWNERTYPE = DdlProvOwnership.SelectedItem.Text;
                }

                string defaultrole = "Admin";
                userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("LabSync Power User"))
                {
                    BO.ENTITYTYPE = Convert.ToString(Session["entitytype"]);
                    if (BO.SUBENTITYTYPE.Equals("L"))
                    {
                        defaultrole = "Lab Admin";
                    }
                    else if (BO.SUBENTITYTYPE.Equals("V"))
                    {
                        defaultrole = "Vendor Admin";
                    }
                }
                else
                {
                    BO.ENTITYTYPE = DDLEntitytype.SelectedValue;
                }
                BO.userrole = defaultrole;
                BO.TANNO = Txttan.Text.Trim();
                BO.PANNO = TxtPan.Text.Trim();
                BO.TAXREGNO = TxtServTax.Text.Trim();
                BO.ALTCONTACTNO = TxtAltContactno.Text.Trim();
                BO.ALTADDRESS = TxtAltAddress.Text.Trim();
                BO.ALTEMAILID = TxtAltEmail.Text.Trim();
                BO.SERVICETYPE = ddlDirectorate.SelectedIndex > 0 ? ddlDirectorate.SelectedItem.Text.ToString() : string.Empty;
                BO.DEPARTMENT = ddlDepartment.SelectedIndex > 0 ? ddlDepartment.SelectedItem.Text.ToString() : string.Empty;
                BO.BLOCK = ddlBlock.SelectedIndex > 0 ? ddlBlock.SelectedValue.ToString() : string.Empty;
                BO.DISTRICT = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedValue.ToString() : string.Empty;
                BO.GROUPID = ddlGroupName.SelectedIndex > 0 ? ddlGroupName.SelectedValue.ToString() : string.Empty;
                BO.ninID = txtninId.Text.Trim();
                BO.Latitude = txtLatitude.Text.Trim();
                BO.Longitude = txtLongitude.Text.Trim();
                BO.EmpanelRefNo = !String.IsNullOrEmpty(txtEmpanelRefNo.Text.Trim()) ? txtEmpanelRefNo.Text.Trim() : string.Empty;
                #region pmjay
                BO.hospDistrictCode = DdlCity.SelectedIndex > 0 ? DdlCity.SelectedItem.Value : string.Empty;
                BO.hospStatus = ddlHospEmpanelStatus.SelectedIndex > 0 ? ddlHospEmpanelStatus.SelectedItem.Text.ToString() : string.Empty;
                BO.hospEmpnlDate = txtHospEmpanelDate.Value;
                BO.hospStatusUpdtDate = txtHospEmpanelStatusUpdateDate.Value;
                BO.hospBlockUlbCode = "";
                BO.hospVillageCode = "";
                BO.hospSpecialityType = ddlHospSpecialityType.SelectedIndex > 0 ? ddlHospSpecialityType.SelectedItem.Text.ToString() : string.Empty;
                BO.hospEstablishmentYear = txthospEstablishmentYear.Text;
                BO.hospSubType = ddlHospSubType.SelectedIndex > 0 ? ddlHospSubType.SelectedItem.Value.ToString() : string.Empty;
                BO.pancardHolderName = txtpancardHolderName.Text;
                BO.hospLegalEntityName = txthospLegalEntityName.Text;
                BO.hospLegalEntityRegNo = txthospLegalEntityRegNo.Text;
                BO.hospLegalEntityRegDate = txtHospLegalEntityRegDate.Value;
                BO.hospHeadName = txthospHeadName.Text;
                BO.hospHeadIdProofNo = txthospHeadIdProofNo.Text;
                BO.hospHeadContactNo = txthospHeadContactNo.Text;
                BO.hospHeadEmail = txthospHeadEmail.Text;
                BO.hospSpocName = txthospSpocName.Text;
                BO.hospSpocIdProofNo = txthospSpocIdProofNo.Text;
                BO.hospSpocContactNo = txthospSpocContactNo.Text;
                BO.hospSpocEmail = txthospSpocEmail.Text;
                BO.nabhAccrediationNo = txtnabhAccrediationNo.Text;
                BO.nabhAccrediationValidUpto = txtnabhAccrediationValidUpto.Value;
                BO.rsbyRegNo = txtrsbyRegNo.Text;
                BO.esicRegNo = txtesicRegNo.Text;
                BO.cghsRegNo = txtcghsRegNo.Text;
                BO.totalBedStrength = txttotalBedStrength.Text.Trim().Length > 0 ? txttotalBedStrength.Text.Trim() : "0";
                BO.inPatientBeds = txtinPatientBeds.Text.Trim().Length > 0 ? txtinPatientBeds.Text.Trim() : "0";
                BO.generalWardBeds = txtgeneralWardBeds.Text.Trim().Length > 0 ? txtgeneralWardBeds.Text.Trim() : "0";

                BO.hospEmpanelReason = ddlHospEmpanelReason.SelectedIndex > 0 ? ddlHospEmpanelReason.SelectedItem.Text.ToString() : string.Empty;
                BO.hospEmpanelRemarks = txtHospEmpanelRemarks.Text;

                //if (FileHospEmpanelDocument.HasFile && FileHospEmpanelDocument.PostedFile.FileName.Length == 0 && lnkHospEmpanelDocument.Text.Length > 0)
                //    BO.hospEmpanelDocument = lnkHospEmpanelDocument.Text;
                //else
                //    BO.hospEmpanelDocument = string.Empty;

                //string[] ArrFileNames = new string[1];
                //FileUpload[] upfileControls = { FileHospEmpanelDocument };
                //ArrFileNames = UploadDocument(upfileControls, BO.ENTITYCODE);
                //string hospEmpanelDocument = string.Empty;
                //if (FileHospEmpanelDocument.HasFile && FileHospEmpanelDocument.PostedFile.FileName.Length > 1)
                //{
                //    BO.hospEmpanelDocument = ArrFileNames[0].ToString();
                //}
                //else
                //{
                //    BO.hospEmpanelDocument = lnkHospEmpanelDocument.Text;
                //}
                #endregion

                #region PmJay Transaction
                string jsonPmjay = string.Empty;
                PmJayHospitalBO PmJayHospBO = new PmJayHospitalBO();
                if (BO.ENTITYTYPE.ToString().Equals("H"))
                {
                    PmJayBAL ObjPmJayBAL = new PmJayBAL();                   
                    PmJayHospBO.stateLgdCode = PmJayBAL.stateLgdCode;

                    //Added by Nithya on 09/04/2020
                    string districtLgdCode = string.Empty;
                    if (DdlCity.SelectedIndex > 0)
                    {
                        DataTable dtLgd = BAL.getLgdDistrict(PmJayBAL.stateLgdCode, DdlCity.SelectedItem.Text);
                        if(dtLgd.Rows.Count > 0)
                        {
                            districtLgdCode = dtLgd.Rows[0]["District_Code"].ToString();
                        }
                    }
                    PmJayHospBO.districtLgdCode = districtLgdCode; //"510";
                    
                    PmJayHospBO.hospCode = !String.IsNullOrEmpty(BO.ENTITYCODE) ? BO.ENTITYCODE : "$HOSPCODE$";
                    PmJayHospBO.hospName = BO.ENTITYNAME;
                    PmJayHospBO.hospStatus = "EMPANELLED";

                    string format = "dd/MM/yyyy";
                    if (BO.hospEmpnlDate.Length == 10)
                    {
                        DateTime tDate;
                        string tddate = BO.hospEmpnlDate;
                        if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                        {
                        }
                        PmJayHospBO.hospEmpnlDate = tDate.ToString("yyyy-MM-dd hh:mm:ss");
                    }
                    else
                    {
                        PmJayHospBO.hospEmpnlDate = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss");
                    }

                    if (BO.hospStatusUpdtDate.Length == 10)
                    {
                        DateTime tDate;
                        string tddate = BO.hospStatusUpdtDate;
                        if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                        {
                        }
                        PmJayHospBO.hospStatusUpdtDate = tDate.ToString("yyyy-MM-dd hh:mm:ss");
                    }
                    else
                    {
                        PmJayHospBO.hospStatusUpdtDate = string.Empty;
                    }

                    PmJayHospBO.hospType = BO.OWNERTYPE;
                    PmJayHospBO.rohiniNinId = BO.ninID;
                    PmJayHospBO.hospAddressLine1 = BO.ADDRESS;
                    PmJayHospBO.hospBlockUlbCode = BO.hospBlockUlbCode;
                    PmJayHospBO.hospVillageCode = BO.hospVillageCode;
                    PmJayHospBO.pincode = BO.PINCODE.ToString();
                    PmJayHospBO.hospSpecialityType = BO.hospSpecialityType;
                    PmJayHospBO.hospEstablishmentYear = BO.hospEstablishmentYear;
                    PmJayHospBO.hospSubType = BO.hospSubType;
                    PmJayHospBO.pancardNo = BO.PANNO;
                    PmJayHospBO.pancardHolderName = BO.pancardHolderName;
                    PmJayHospBO.hospLegalEntityName = BO.hospLegalEntityName;
                    PmJayHospBO.hospLegalEntityRegNo = BO.hospLegalEntityRegNo;

                    if (BO.hospLegalEntityRegDate.Length == 10)
                    {
                        DateTime tDate;
                        string tddate = BO.hospLegalEntityRegDate;
                        if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                        {
                        }
                        PmJayHospBO.hospLegalEntityRegDate = tDate.ToString("yyyy-MM-dd hh:mm:ss");
                    }
                    else
                    {
                        PmJayHospBO.hospLegalEntityRegDate = string.Empty;
                    }

                    PmJayHospBO.hospOwnershipType = BO.OWNERTYPE;
                    PmJayHospBO.hospHeadName = BO.hospHeadName;
                    PmJayHospBO.hospHeadIdProofNo = BO.hospHeadIdProofNo;
                    PmJayHospBO.hospHeadContactNo = BO.hospHeadContactNo;
                    PmJayHospBO.hospHeadEmail = BO.hospHeadEmail;
                    PmJayHospBO.hospHeadContactNo = BO.MOBILE;
                    PmJayHospBO.hospHeadEmail = BO.EMAIL;
                    PmJayHospBO.hospSpocName = BO.hospSpocName;
                    PmJayHospBO.hospSpocIdProofNo = BO.hospSpocIdProofNo;
                    PmJayHospBO.hospSpocContactNo = BO.hospSpocContactNo;
                    PmJayHospBO.hospSpocEmail = BO.hospSpocEmail;
                    PmJayHospBO.nabhAccrediationNo = BO.nabhAccrediationNo;

                    if (BO.nabhAccrediationValidUpto.Length == 10)
                    {
                        DateTime tDate;
                        string tddate = BO.nabhAccrediationValidUpto;
                        if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                        {
                        }
                        PmJayHospBO.nabhAccrediationValidUpto = tDate.ToString("yyyy-MM-dd hh:mm:ss");
                    }
                    else
                    {
                        PmJayHospBO.nabhAccrediationValidUpto = string.Empty;
                    }

                    PmJayHospBO.rsbyRegNo = BO.rsbyRegNo;
                    PmJayHospBO.esicRegNo = BO.esicRegNo;
                    PmJayHospBO.cghsRegNo = BO.cghsRegNo;
                    PmJayHospBO.totalBedStrength = BO.totalBedStrength;
                    PmJayHospBO.inPatientBeds = BO.inPatientBeds;
                    PmJayHospBO.generalWardBeds = BO.generalWardBeds;

                    PmJayHospBO.tpaCode = BO.ENTITYCREATEDBY;
                    PmJayHospBO.userId = BO.Createdby;

                    jsonPmjay = ObjPmJayBAL.getHospitalJson(PmJayHospBO);
                    //ObjPmJayBAL.testHospitalService("HOSPITAL", PmJayHospBO);
                }
                #endregion

                if (BtnSaveEdit.Text.Equals("Save"))
                {
                    if (new NewUserBAL().IsUserAvailable(TxtUserid.Text.Trim()))
                    {
                        BO.username = TxtUsername.Text.Trim();
                        BO.Userid = TxtUserid.Text.Trim();
                        BO.SecQuestion = DdlSecQuestion.SelectedItem.Text;
                        BO.SecAnswer = TxtSecurityanswer.Text.Trim();
                        BO.usermobile = TxtMobile.Text.Trim();
                        BO.userPhone = TxtPhone.Text.Trim();
                        BO.userFax = TxtUserFax.Text.Trim();
                        BO.userEmail = TxtuserEmail.Text.Trim();
                        string DefaultPasswd = "hsprint";
                        BO.Password = HBAL.EncryptPassword(DefaultPasswd);
                        //BAL = new NewEntityBAL();
                        hosp_no = BAL.InsertPowerEntity(BO, PmJayHospBO, jsonPmjay);
                        string msg = DDLEntitytype.SelectedItem.ToString() + " " + BO.ENTITYNAME + " Has Been Created";
                        Session["msg"] = msg;
                        isupdate = true;
                    }
                    else
                    {
                        checkavl.Text = TxtUserid.Text + " is Not Available !!";
                    }
                }
                else
                {
                    hosp_no=BAL.UpdatePowerEntity(BO, PmJayHospBO, jsonPmjay);
                    string msg = DDLEntitytype.SelectedItem.ToString() + " " + BO.ENTITYNAME + " Has Been Updated !!";
                    Session["msg"] = msg;
                    isupdate = true;
                }

                if (hosp_no.Length > 0)
                {
                    string[] ArrFileNames = new string[1];
                    FileUpload[] upfileControls = { FileHospEmpanelDocument };
                    ArrFileNames = UploadDocument(upfileControls, hosp_no);
                    string hospEmpanelDocument = string.Empty;
                    if (FileHospEmpanelDocument.HasFile && FileHospEmpanelDocument.PostedFile.FileName.Length > 1)
                    {
                        hospEmpanelDocument = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        hospEmpanelDocument = lnkHospEmpanelDocument.Text;
                    }

                    if (hospEmpanelDocument.Length > 0)
                    {
                        BAL.UploadHosiptalEmpanelDocument(hosp_no, hospEmpanelDocument);
                    }
                }
            }

            if (isupdate)
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    switch (BO.SUBENTITYTYPE)
                    {
                        case "L":
                            BAL.GetALLLabsyncLabs();
                            break;
                        case "V":
                            BAL.GetALLLabsyncVendor();
                            break;
                    }
                }
                else
                {
                    switch (BO.ENTITYTYPE)
                    {
                        case "H":
                            Application["AllHospitals"] = BAL.GetALLHospitals();
                            break;
                        case "T":
                            Application["AllTPA"] = BAL.GetALLTPA();
                            break;
                        case "I":
                            Application["AllInsuranceCompany"] = BAL.GetALLInsuranceCompany();
                            break;
                        case "D":
                            Application["AllDCLabs"] = BAL.GetALLDCLabs();
                            break;
                        case "C":
                            Application["AllCorporate"] = BAL.GetALLCorporate();
                            break;
                        case "P":
                            Application["AllPHARMACY"] = BAL.GetALLPharmacy();
                            break;
                        case "B":
                            Application["AllBloodbank"] = BAL.GetALLBloodBank();
                            break;
                        case "CC":
                            Application["AllCallCenter"] = BAL.GetAllCallCenter();
                            break;
                        case "AT":
                            Application["AllAAT"] = BAL.GetAllAAT();
                            break;
                        case "HD":
                            Application["AllHospitalDean"] = BAL.GetAllHospitalDean();
                            break;
                    }
                }
                string cachkey = Session.SessionID + "_PowerEntityIbx";
                Cache.Remove(cachkey);
                Response.Redirect("ManageEntity.aspx");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveEdit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveEdit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }
    public void FillZone()
    {
        
        DataTable getAffAATdT = null;
        try
        {
            DDLtpaZone.Items.Clear();
            WellnessBAL objWellnessBAL = new WellnessBAL();
            if (Cache["AATAffZone"] == null)
            {
                objWellnessBAL.GetAATAffZone();
            }
            getAffAATdT = new DataTable();
            getAffAATdT = (DataTable)Cache["AATAffZone"];
            DDLtpaZone.DataSource = getAffAATdT;
            DDLtpaZone.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            DDLtpaZone.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select");
            DDLtpaZone.Items[0].Value = "0";
        }
        finally
        {

            if (getAffAATdT != null)
                getAffAATdT.Dispose();
        }
    }
    protected void checkbtn_Click(object sender, EventArgs e)
    {
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            BAL = new NewEntityBAL();
            if (TxtUserid.Text.Trim().Length > 2)
            {
                if (new NewUserBAL().IsUserAvailable(TxtUserid.Text.Trim()))
                {
                    checkavl.Text = TxtUserid.Text + " is Available !!";
                }
                else
                {
                    checkavl.Text = TxtUserid.Text + " is Not Available !!";
                }
            }
            else
            {
                checkavl.Text = "Please Enter User Id !!";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("checkbtn_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("checkbtn_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
        finally
        {
            if (BAL != null) BAL = null;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void  fillentitydetails()
    {
        BAL = new NewEntityBAL();     
        string entitycode = Convert.ToString(decentitycode);
        string entitytype = Convert.ToString(decentitytype);
       
        TRAdmin0.Visible = false;
        TRAdmin1.Visible = false;
        TRAdmin2.Visible = false;
        TRAdmin3.Visible = false;
        TRAdmin4.Visible = false;
        DDLEntitytype.Enabled = false;
        BtnSaveEdit.Text = "Update";
        BO = RetrivePowerEntity();
        if (BO!=null)
        {
            TxtEntityname.Text = BO.ENTITYNAME;
            TxtAddress.Text = BO.ADDRESS;
            if (DdlCity.Items.FindByText(BO.LOC.ToString()) != null)
            {
                DdlCity.Items.FindByText(BO.LOC.ToString()).Selected = true;
            }
            Txtpincode.Text = BO.PINCODE.ToString();
            Txtstate.Text = BO.STATE;
            Txtcountry.Text = BO.COUNTRY;
            TxtEntityphone.Text = BO.PHONE1;
            TxtEntitymobile.Text =BO.PHONE2;
            TxtEntityfax.Text =BO.FAX;
            TxtEntityemail.Text = BO.EMAIL;
            TxtWeb.Text = BO.WEBADDRESS;
            if (DDLIndustry.Items.FindByText(BO.Industry.ToString()) != null)
            {
                DDLIndustry.Items.FindByText(BO.Industry.ToString()).Selected = true;
            }
            if (DDLIndustrySub.Items.FindByText(BO.SubIndustry.ToString()) != null)
            {
                DDLIndustrySub.Items.FindByText(BO.SubIndustry.ToString()).Selected = true;
            }
            if (DdlProvOwnership.Items.FindByText(BO.OWNERTYPE.ToString()) != null)
            {
                DdlProvOwnership.Items.FindByText(BO.OWNERTYPE.ToString()).Selected = true;
            }
            string entitytype1 = "";

            string userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("LabSync Power User"))
            {
                entitytype1 = entitycode.Substring(0, 1);
            }
            else
            {
                entitytype1 = entitytype;
            }
            if (DDLEntitytype.Items.FindByValue(entitytype1) != null)
            {
                DDLEntitytype.ClearSelection();
                DDLEntitytype.Items.FindByValue(entitytype1).Selected = true;
            }                 
            TxtPan.Text = BO.PANNO;
            Txttan.Text = BO.TANNO;
            TxtServTax.Text = BO.TAXREGNO;
            TxtAltContactno.Text = BO.ALTCONTACTNO;
            TxtAltEmail.Text = BO.ALTEMAILID;
            TxtAltAddress.Text =BO.ALTADDRESS;

            tr_GroupName.Visible = false;
            ddlGroupName.Items.Clear();
            tr_HospEmpanel.Visible = false;
            if (entitytype1.Equals("HD"))
            {
                tr_GroupName.Visible = true;
                tr_HospEmpanel.Visible = false;
                txtninId.Text = BO.ninID.ToString();
                FillGroupName("H");
                if (ddlGroupName.Items.FindByValue(BO.GROUPID.ToString()) != null)
                {
                    ddlGroupName.ClearSelection();
                    ddlGroupName.Items.FindByValue(BO.GROUPID.ToString()).Selected = true;
                }

                txtLatitude.Text = BO.Latitude;
                txtLongitude.Text = BO.Longitude;
            }
            if (entitytype1.Equals("H"))
            {
                tr_GroupName.Visible = true;
                tr_HospEmpanel.Visible = true;
                txtninId.Text = BO.ninID.ToString();
                 FillGroupName(entitytype1);
                 if (ddlGroupName.Items.FindByValue(BO.GROUPID.ToString()) != null)
                 {
                     ddlGroupName.ClearSelection();
                     ddlGroupName.Items.FindByValue(BO.GROUPID.ToString()).Selected = true;
                 }

                txtLatitude.Text = BO.Latitude;
                txtLongitude.Text = BO.Longitude;
                txtEmpanelRefNo.Text = BO.EmpanelRefNo;
                #region pmjay columns
                if (DdlCity.Items.FindByValue(BO.hospDistrictCode.ToString()) != null)
                {
                    DdlCity.ClearSelection();
                    DdlCity.Items.FindByValue(BO.hospDistrictCode.ToString()).Selected = true;
                }
                if (ddlHospEmpanelStatus.Items.FindByValue(BO.hospStatus.ToString()) != null)
                {
                    ddlHospEmpanelStatus.ClearSelection();
                    ddlHospEmpanelStatus.Items.FindByValue(BO.hospStatus.ToString()).Selected = true;
                }
               
                txtHospEmpanelDate.Value = string.Empty;
                if (BO.hospEmpnlDate.Length > 0)
                {
                    txtHospEmpanelDate.Disabled = true;
                    txtHospEmpanelDate.Value = Convert.ToDateTime(BO.hospEmpnlDate).ToString("dd/MM/yyyy");
                }
                txtHospEmpanelStatusUpdateDate.Value = BO.hospStatusUpdtDate.Length > 0 ? Convert.ToDateTime(BO.hospStatusUpdtDate).ToString("dd/MM/yyyy") : string.Empty;
                               
                if (ddlHospSpecialityType.Items.FindByValue(BO.hospSpecialityType.ToString()) != null)
                {
                    ddlHospSpecialityType.ClearSelection();
                    ddlHospSpecialityType.Items.FindByValue(BO.hospSpecialityType.ToString()).Selected = true;
                }

                txthospEstablishmentYear.Text = BO.hospEstablishmentYear;
                if (ddlHospSubType.Items.FindByValue(BO.hospSubType.ToString()) != null)
                {
                    ddlHospSubType.ClearSelection();
                    ddlHospSubType.Items.FindByValue(BO.hospSubType.ToString()).Selected = true;
                }

                txtpancardHolderName.Text = BO.pancardHolderName;
                txthospLegalEntityName.Text = BO.hospLegalEntityName;
                txthospLegalEntityRegNo.Text = BO.hospLegalEntityRegNo;
                txtHospLegalEntityRegDate.Value = BO.hospLegalEntityRegDate.Length > 0 ? Convert.ToDateTime(BO.hospLegalEntityRegDate).ToString("dd/MM/yyyy") : string.Empty;
                
                txthospHeadName.Text = BO.hospHeadName;
                txthospHeadIdProofNo.Text = BO.hospHeadIdProofNo;
                txthospHeadContactNo.Text = BO.hospHeadContactNo;
                txthospHeadEmail.Text = BO.hospHeadEmail;
                txthospSpocName.Text = BO.hospSpocName;
                txthospSpocIdProofNo.Text = BO.hospSpocIdProofNo;
                txthospSpocContactNo.Text = BO.hospSpocContactNo;
                txthospSpocEmail.Text = BO.hospSpocEmail;
                txtnabhAccrediationNo.Text = BO.nabhAccrediationNo;
                txtnabhAccrediationValidUpto.Value = BO.nabhAccrediationValidUpto.Length > 0 ? Convert.ToDateTime(BO.nabhAccrediationValidUpto).ToString("dd/MM/yyyy") : string.Empty;

                txtrsbyRegNo.Text = BO.rsbyRegNo;
                txtesicRegNo.Text = BO.esicRegNo;
                txtcghsRegNo.Text = BO.cghsRegNo;
                txttotalBedStrength.Text = BO.totalBedStrength.ToString().Equals("0") ? string.Empty : BO.totalBedStrength;
                txtinPatientBeds.Text = BO.inPatientBeds.ToString().Equals("0") ? string.Empty : BO.inPatientBeds;
                txtgeneralWardBeds.Text = BO.generalWardBeds.ToString().Equals("0") ? string.Empty : BO.generalWardBeds;


                ddlHospEmpanelReason.Items.Clear();
                if (BO.hospStatus.ToUpper().Equals("DE-EMPANELLED"))
                {
                    ddlHospEmpanelReason.Items.AddRange(HBAL.GetDeEmpanelStatus());
                }
                else if(BO.hospStatus.ToUpper().Equals("SUSPENDED"))
                {
                    ddlHospEmpanelReason.Items.AddRange(HBAL.GetSuspendedStatus());
                }
                else
                {
                    ddlHospEmpanelReason.Items.Add(new ListItem("Select", "0"));
                }
                if (ddlHospEmpanelReason.Items.FindByValue(BO.hospEmpanelReason.ToString()) != null)
                {
                    ddlHospEmpanelReason.ClearSelection();
                    ddlHospEmpanelReason.Items.FindByValue(BO.hospEmpanelReason.ToString()).Selected = true;
                }
                txtHospEmpanelRemarks.Text = BO.hospEmpanelRemarks;
                lnkHospEmpanelDocument.Text = BO.hospEmpanelDocument;

                #endregion
            }

            tbl_HospDepart.Visible = false;
            lblDepart.Visible = false;
            lblDirectorate.Visible = false;
            lblDirectorateText.Visible = false;
            ddlDirectorate.Visible = false;
            ddlDirectorate.Items.Clear();
            ddlDepartment.Items.Clear();

            tbl_aat.Visible = false;
            DDLtpaZone.Items.Clear();
            ddlBlock.Items.Clear();           

            if (DDLEntitytype.SelectedIndex > 0 && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government"))
            {               
                if (entitytype1.Equals("H") || entitytype1.Equals("AT") || entitytype1.Equals("HD"))
                {
                    tbl_HospDepart.Visible = true;
                    lblDepart.Visible = true;
                    lblDirectorate.Visible = true;
                    lblDirectorateText.Visible = true;
                    ddlDirectorate.Visible = true;    

                    if (entitytype1.Equals("HD"))
                    {
                        fillDepartment("H");
                        fillService("H");
                    }
                    else
                    {
                        fillDepartment(entitytype);
                        fillService(entitytype);
                    }
                    if (ddlDirectorate.Items.FindByText(BO.SERVICETYPE) != null)
                    {
                        ddlDirectorate.ClearSelection();
                        ddlDirectorate.Items.FindByText(BO.SERVICETYPE).Selected = true;
                    }
                    if (ddlDepartment.Items.FindByText(BO.DEPARTMENT) != null)
                    {
                        ddlDepartment.ClearSelection();
                        ddlDepartment.Items.FindByText(BO.DEPARTMENT).Selected = true;
                    }
                }
               
                if (entitytype1.Equals("AT"))
                {
                    tbl_aat.Visible = true;
                   
                    FillZone();
                    if (DDLtpaZone.Items.FindByValue(BO.DISTRICT) != null)
                    {
                        DDLtpaZone.ClearSelection();
                        DDLtpaZone.Items.FindByValue(BO.DISTRICT).Selected = true;
                    }
                    
                    AATFillBlock(BO.DISTRICT);
                    if (ddlBlock.Items.FindByValue(BO.BLOCK) != null)
                    {
                        ddlBlock.ClearSelection();
                        ddlBlock.Items.FindByValue(BO.BLOCK).Selected = true;
                    }
                }
            }
            else if (DDLEntitytype.SelectedIndex > 0 && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Private Limited"))
            {
                if (entitytype1.Equals("H") || entitytype1.Equals("AT"))
                {
                    tbl_HospDepart.Visible = true;

                    fillDepartment(entitytype1);
                    if (ddlDepartment.Items.FindByText(BO.DEPARTMENT) != null)
                    {
                        ddlDepartment.ClearSelection();
                        ddlDepartment.Items.FindByText(BO.DEPARTMENT).Selected = true;
                    }

                }
            }
        }
    }

    private bool FinalValidation()
    {
        string specialCharError = "";
        specialCharError = HBAL.SpecialCharacterErrorMsg();

        if (DDLEntitytype.SelectedIndex < 1)
        {
            checkavl.Text = "Please Select Entitytype.";
            return false;
        }
        else if (TxtEntityname.Text.Trim().Length < 3)
        {
            checkavl.Text = "Please Enter Entityname.";
            return false;
        }
        else if (TxtEntityname.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtEntityname.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Entityname.";
            return false;
        }
        else if (TxtAddress.Text.Trim().Length < 3)
        {
            checkavl.Text = "Please Enter Address.";
            return false;
        }
        else if (TxtAddress.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtAddress.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Address.";
            return false;
        }
        else if (DdlCity.SelectedIndex < 1)
        {
            checkavl.Text = "Please Select City.";
            return false;
        }
        else if (Txtpincode.Text.Trim().Length < 6)
        {
            checkavl.Text = "Please Enter 6 Digit Pincode.";
            return false;
        }
        else if (Txtpincode.Text.Trim().Length == 6 && !HBAL.checkNumeric(Txtpincode.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (Txtstate.Text.Trim().Length > 0 && !HBAL.checkCharWithSpace(Txtstate.Text))
        {
            checkavl.Text = "Please Enter characters only in State.";
            return false;
        }
        if (Txtcountry.Text.Trim().Length > 0 && !HBAL.checkCharWithSpace(Txtcountry.Text))
        {
            checkavl.Text = "Please Enter characters only in Country.";
            return false;
        }
        else if (TxtEntityphone.Text.Trim().Length < 3)
        {
            checkavl.Text = "Please Enter Entity Phone.";
            return false;
        }
        else if (TxtEntityphone.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtEntityphone.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Entity Phone.";
            return false;
        }
        if (TxtEntitymobile.Text.Trim().Length > 0 && TxtEntitymobile.Text.Trim().Length < 10)
        {
            checkavl.Text = "Please Enter Valid 10 Digit Entity Mobile Number.";
            return false;
        }
        if (TxtEntitymobile.Text.Trim().Length == 10 && !HBAL.checkNumeric(TxtEntitymobile.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid Entity Mobile No [ in Numbers ].";
            return false;
        }
        if (TxtEntityfax.Text.Trim().Length > 0 && !HBAL.checkNumeric(TxtEntityfax.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid Entity Fax [ in Numbers ].";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length < 3)
        {
            checkavl.Text = "Please Enter Entity Email.";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length > 0 && !HBAL.IsEmail(TxtEntityemail.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid Email id.";
            return false;
        }
        else if (TxtEntityemail.Text.Trim().Length > 0 && HBAL.CheckBlackList(TxtEntityemail.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Email id.";
            return false;
        }
        else if (TxtWeb.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtWeb.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Web Address.";
            return false;
        }
        else if (DdlProvOwnership.SelectedIndex < 1)
        {
            checkavl.Text = "Please Select Ownership.";
            return false;
        }

        else if (TxtPan.Text.Trim().Length < 9)
        {
            checkavl.Text = "Please Enter Proper PAN No..";
            return false;
        }
        else if (TxtPan.Text.Trim().Length > 0 && !HBAL.checkPanCard(TxtPan.Text.Trim()))
        {
            checkavl.Text = "Invalid PAN No.";
            return false;
        }

        else if (TxtPan.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtPan.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in PAN No.";
            return false;
        }
        else if (Txttan.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(Txttan.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in TAN No.";
            return false;
        }
        else if (TxtServTax.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtServTax.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Service Tax Reg. No.";
            return false;
        }
        else if (TxtAltContactno.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtAltContactno.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Entity Alternate Contact No.";
            return false;
        }
        else if (TxtAltEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(TxtAltEmail.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid Alternate Email Id.";
            return false;
        }
        else if (TxtAltEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(TxtAltEmail.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Alternate Email Id.";
            return false;
        }
        else if (TxtAltAddress.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtAltAddress.Text.Trim()))
        {
            checkavl.Text = specialCharError + " in Alternate Address.";
            return false;
        }
        else if (txtninId.Text.Trim().Length == 10 && !HBAL.checkNumeric(txtninId.Text.Trim()))
        {
            checkavl.Text = "Please Enter Valid NinId [ in Numbers ].";
            return false;
        }
        string entitytype = DDLEntitytype.SelectedValue.ToString();
        if ((entitytype.Equals("H") || entitytype.Equals("HD")) && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government") && ddlDirectorate.SelectedIndex == 0)
        {
            checkavl.Text = "Please Select Directorate.";
            return false;
        }
        else if ((entitytype.Equals("H") || entitytype.Equals("HD")) && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government") && ddlDepartment.SelectedIndex == 0)
        {
            checkavl.Text = "Please Select Department.";
            return false;
        }
        else if (entitytype.Equals("AT") && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government") && ddlDirectorate.SelectedIndex == 0)
        {
            checkavl.Text = "Please Select Directorate.";
            return false;
        }

        if (entitytype.Equals("H"))
        {
            if (ddlHospEmpanelStatus.SelectedIndex < 1)
            {
                checkavl.Text = "Please Select Hospital Empanel Status.";
                return false;
            }
            else if (ddlHospSpecialityType.SelectedIndex < 1)
            {
                checkavl.Text = "Please Select Hospital Speciality Type.";
                return false;
            }
            else if (txtHospEmpanelStatusUpdateDate.Value.Length != 10)
            {
                checkavl.Text = "Please Enter Hospital Empanel Status Update Date.";
                return false;
            }
            else if (txtHospEmpanelStatusUpdateDate.Value.Length > 0 && !HBAL.checkDate(txtHospEmpanelStatusUpdateDate.Value.Trim()))
            {
                checkavl.Text = "Hospital Empanel Status Update Date [dd/mm/yyyy] Date format is wrong.";
                return false;
            }
            else if (txtHospEmpanelDate.Value.Length != 10)
            {
                checkavl.Text = "Please Enter Hospital Empanel Date.";
                return false;
            }
            else if (txtHospEmpanelDate.Value.Length > 0 && !HBAL.checkDate(txtHospEmpanelDate.Value.Trim()))
            {
                checkavl.Text = "Hospital Empanel Date [dd/mm/yyyy] format is wrong.";
                return false;
            }
            else if (txthospEstablishmentYear.Text.Trim().Length > 0 && !HBAL.checkNumeric(txthospEstablishmentYear.Text.Trim()))
            {
                checkavl.Text = "Please Enter Hospital Establishment Year [ in Numbers ].";
                return false;
            }
            else if (txtpancardHolderName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txtpancardHolderName.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Pancard Holder Name.";
                return false;
            }
            else if (txthospLegalEntityName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospLegalEntityName.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Legal Entity Name.";
                return false;
            }
            else if (txthospLegalEntityRegNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospLegalEntityRegNo.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Legal Entity RegNo.";
                return false;
            }
            else if (txtHospLegalEntityRegDate.Value.Length > 0 && !HBAL.checkDate(txtHospLegalEntityRegDate.Value.Trim()))
            {
                checkavl.Text = "Hospital Legal Entity Date [dd/mm/yyyy] format is wrong.";
                return false;
            }
            else if (txthospHeadName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospHeadName.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Head Name.";
                return false;
            }
            else if (txthospHeadIdProofNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospHeadIdProofNo.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Head IDProof No.";
                return false;
            }
            else if (txthospHeadContactNo.Text.Trim().Length > 0 && txthospHeadContactNo.Text.Trim().Length < 10)
            {
                checkavl.Text = "Please Enter Valid 10 Digit Hospital Head Contact Number.";
                return false;
            }
            else if (txthospHeadContactNo.Text.Trim().Length == 10 && !HBAL.checkNumeric(txthospHeadContactNo.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Hospital Head Contact No [ in Numbers ].";
                return false;
            }
            else if (txthospHeadEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(txthospHeadEmail.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Hospital Head Email Id.";
                return false;
            }
            else if (txthospHeadEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(txthospHeadEmail.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Head Email Id.";
                return false;
            }
            else if (txthospSpocName.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospSpocName.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Spoc Name.";
                return false;
            }
            else if (txthospSpocIdProofNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txthospSpocIdProofNo.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Spoc IDProof No.";
                return false;
            }
            else if (txthospSpocContactNo.Text.Trim().Length > 0 && txthospSpocContactNo.Text.Trim().Length < 10)
            {
                checkavl.Text = "Please Enter Valid 10 Digit Hospital Spoc Contact Number.";
                return false;
            }
            else if (txthospSpocContactNo.Text.Trim().Length == 10 && !HBAL.checkNumeric(txthospSpocContactNo.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Hospital Spoc Contact No [ in Numbers ].";
                return false;
            }
            else if (txthospSpocEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(txthospSpocEmail.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Hospital Spoc Email Id.";
                return false;
            }
            else if (txthospSpocEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(txthospSpocEmail.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Hospital Spoc Email Id.";
                return false;
            }
            else if (txtnabhAccrediationNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txtnabhAccrediationNo.Text))
            {
                checkavl.Text = specialCharError + " in nabh Accrediation No.";
                return false;
            }
            else if (txtnabhAccrediationValidUpto.Value.Length > 0 && !HBAL.checkDate(txtnabhAccrediationValidUpto.Value.Trim()))
            {
                checkavl.Text = "nabh Accrediation Date [dd/mm/yyyy] format is wrong.";
                return false;
            }
            else if (txtrsbyRegNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txtrsbyRegNo.Text))
            {
                checkavl.Text = specialCharError + " in rsby RegNo.";
                return false;
            }
            else if (txtesicRegNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txtesicRegNo.Text))
            {
                checkavl.Text = specialCharError + " in esic RegNo.";
                return false;
            }
            else if (txtcghsRegNo.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(txtcghsRegNo.Text))
            {
                checkavl.Text = specialCharError + " in cghs RegNo.";
                return false;
            }
            else if (txttotalBedStrength.Text.Trim().Length == 10 && !HBAL.checkNumeric(txttotalBedStrength.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Total Bed Strength [ in Numbers ].";
                return false;
            }
            else if (txtinPatientBeds.Text.Trim().Length == 10 && !HBAL.checkNumeric(txtinPatientBeds.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid InPatient Beds [ in Numbers ].";
                return false;
            }
            else if (txtgeneralWardBeds.Text.Trim().Length == 10 && !HBAL.checkNumeric(txtgeneralWardBeds.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid General Ward Beds [ in Numbers ].";
                return false;
            }

            if (txtHospEmpanelStatusUpdateDate.Value.Length == 10)
            {
                DateTime updateDate;
                string dformat = "dd/MM/yyyy";
                string surDateFormated = txtHospEmpanelStatusUpdateDate.Value.Trim();
                if (DateTime.TryParseExact(surDateFormated, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out updateDate))
                {
                }
                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }

                if (updateDate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Hospital Empanelment Status Update Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            if (txtHospEmpanelDate.Value.Length == 10)
            {
                DateTime updateDate;
                string dformat = "dd/MM/yyyy";
                string surDateFormated = txtHospEmpanelDate.Value.Trim();
                if (DateTime.TryParseExact(surDateFormated, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out updateDate))
                {
                }
                DateTime curDate;
                string cDate = DateTime.Now.ToString(dformat);
                if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
                {
                }

                if (updateDate > curDate)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Hospital Empanelment Date should be less than or equal to current date.');", true);
                    return false;
                }
            }

            string SaveLocation = fBAL.getUploadPath("PROVIDER");
            FileUpload[] upfileControls = { FileHospEmpanelDocument };
            string chkname = "";
            for (int i = 0; i < upfileControls.Length; i++)
            {
                if (upfileControls[i].PostedFile != null)
                {
                    chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                    if (chkname != "")
                    {
                        if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                            return false;
                        }
                        if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ". ');", true);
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
        }

        if (BtnSaveEdit.Text.Equals("Save"))
        {
            if (TxtUsername.Text.Length < 3)
            {
                checkavl.Text = "Please Enter Admin User Name.";
                return false;
            }
            else if (TxtUsername.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUsername.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Admin User Name.";
                return false;
            }
            if (TxtUserid.Text.Length < 3)
            {
                checkavl.Text = "Please Enter Admin User Id.";
                return false;
            }
            else if (TxtUserid.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtUserid.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Admin User Id.";
                return false;
            }            
            else if (DdlSecQuestion.SelectedIndex < 1)
            {
                checkavl.Text = "Please Select Security Question.";
                return false;
            }
            else if (TxtSecurityanswer.Text.Length < 3)
            {
                checkavl.Text = "Please Enter Security Answer.";
                return false;
            }
            else if (TxtSecurityanswer.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtSecurityanswer.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Security Answer.";
                return false;
            }
            else if (TxtPhone.Text.Trim().Length > 0 && !HBAL.checkSpecialChar(TxtPhone.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Admin Telephone.";
                return false;
            }
            else if (TxtMobile.Text.Trim().Length > 0 && TxtMobile.Text.Trim().Length < 10)
            {
                checkavl.Text = "Please Enter Valid 10 Digit Admin Mobile Number.";
                return false;
            }
            else if (TxtMobile.Text.Trim().Length == 10 && !HBAL.checkNumeric(TxtMobile.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Admin Mobile No [ in Numbers ].";
                return false;
            }
            else if (TxtUserFax.Text.Trim().Length > 0 && !HBAL.checkNumeric(TxtUserFax.Text.Trim()))
            {
                checkavl.Text = "Please Enter Valid Admin Fax [ in Numbers ].";
                return false;
            }
            else if (TxtuserEmail.Text.Trim().Length < 3)
            {
                checkavl.Text = "Please Enter Admin Email.";
                return false;
            }
            else if (TxtuserEmail.Text.Trim().Length > 0 && !HBAL.IsEmail(TxtuserEmail.Text.Trim()))
            {
                checkavl.Text = "Please Enter Admin Email id.";
                return false;
            }
            else if (TxtuserEmail.Text.Trim().Length > 0 && HBAL.CheckBlackList(TxtuserEmail.Text.Trim()))
            {
                checkavl.Text = specialCharError + " in Admin Email id.";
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

    private PowerEntityViewBO RetrivePowerEntity()
    {
        BAL = new NewEntityBAL();
        BO = new PowerEntityViewBO();
        try
        {
            string entitycode = Convert.ToString(decentitycode);
            string entitytype = Convert.ToString(decentitytype);
            string historyid = Convert.ToString(decHistoryId);
            BO =BAL.RetrivePowerEntity(entitycode, entitytype, historyid);
        }
        finally
        {
            if (BAL != null) BAL = null;
        }
        return BO;
    }
    #endregion
    protected void DDLEntitytype_SelectedIndexChanged(object sender, EventArgs e)
    {
        tbl_HospDepart.Visible = false;
        tbl_aat.Visible = false;
        DdlProvOwnership.ClearSelection();
        DdlProvOwnership.SelectedIndex = 0;

        tr_GroupName.Visible = false;
        tr_HospEmpanel.Visible = false;
        ddlGroupName.Items.Clear();
        txtninId.Text = "";
        if (DDLEntitytype.SelectedItem.Value.Equals("H"))
        {
            tr_GroupName.Visible = true;
            tr_HospEmpanel.Visible = true;
            FillGroupName(DDLEntitytype.SelectedItem.Value.Trim());
        }
        if (DDLEntitytype.SelectedItem.Value.Equals("HD"))
        {
            tr_GroupName.Visible = true;
            tr_HospEmpanel.Visible = false;
            FillGroupName("H");
        }

        ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "parent.resizeCaller();", true);
    }

    private void fillDepartment(string entityType)
    {
        try
        {
            string entitycode = "HSPRINT";

            DataTable hospDT = (new HelperBAL()).getMasterTypeDate(entitycode, entityType, "HDP");
            ddlDepartment.DataSource = hospDT;

            ddlDepartment.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlDepartment.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlDepartment.DataBind();

            ddlDepartment.ClearSelection();
            ddlDepartment.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    private void fillService(string entityType)
    {
        try
        {
            string entitycode = "HSPRINT";
            DataTable hospDT = (new HelperBAL()).getMasterTypeDate(entitycode, entityType, "HSR");
            ddlDirectorate.DataSource = hospDT;

            ddlDirectorate.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlDirectorate.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
            ddlDirectorate.DataBind();

            ddlDirectorate.ClearSelection();
            ddlDirectorate.Items.Insert(0, new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        AATFillBlock(DDLtpaZone.SelectedValue.ToString().Trim());
    }

    private void AATFillBlock(string dist_code)
    {
        DataTable getAffBlockdT = null;
        try
        {
            ddlBlock.Items.Clear();
            WellnessBAL objWellnessBAL = new WellnessBAL();
            getAffBlockdT = objWellnessBAL.GetAATAffBlock(dist_code);
            ddlBlock.DataSource = getAffBlockdT;
            ddlBlock.DataTextField = Convert.ToString(getAffBlockdT.Columns[1]);
            ddlBlock.DataValueField = Convert.ToString(getAffBlockdT.Columns[0]);
            ddlBlock.DataBind();
            ddlBlock.Items.Insert(0, "Select");
            ddlBlock.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void DdlProvOwnership_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            tbl_HospDepart.Visible = false;
            tbl_aat.Visible = false;
            lblDepart.Visible = false;
            lblDirectorate.Visible = false;
            lblDirectorateText.Visible = false;
            ddlDirectorate.Visible = false;

            
            ddlDirectorate.Items.Clear();
            ddlDepartment.Items.Clear();
            DDLtpaZone.Items.Clear();
            ddlBlock.Items.Clear();

            string entitytype = DDLEntitytype.SelectedValue.ToString();
            if (DDLEntitytype.SelectedIndex > 0 && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government"))
            {
                if (entitytype.Equals("H") || entitytype.Equals("AT") || entitytype.Equals("HD"))
                {
                    tbl_HospDepart.Visible = true;
                    lblDepart.Visible = true;
                    lblDirectorate.Visible = true;
                    lblDirectorateText.Visible = true;
                    ddlDirectorate.Visible = true;

                    if (entitytype.Equals("HD"))
                    {
                        fillDepartment("H");
                        fillService("H");
                    }
                    else
                    {
                        fillDepartment(entitytype);
                        fillService(entitytype);
                    }
                    
                   
                }
                if (entitytype.Equals("AT"))
                {
                    tbl_aat.Visible = true;

                    DDLtpaZone.ClearSelection();
                    FillZone();
                }
            }
            else if (DDLEntitytype.SelectedIndex > 0 && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Private Limited"))
            {
                if (entitytype.Equals("H") || entitytype.Equals("AT"))
                {
                    tbl_HospDepart.Visible = true;  
                    fillDepartment(entitytype);
                }
            }
            else
            {
                TxtEntityname.Text = "";
                tbl_HospDepart.Visible = false;
                tbl_aat.Visible = false;
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvOwnership_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvOwnership_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
        //lblDirectorate.Visible = false;
        //lblDepart.Visible = false;
        //lblDirectorateText.Visible = false;
        //ddlDirectorate.Visible = false;
        //if (DDLEntitytype.SelectedIndex > 0 && DdlProvOwnership.SelectedItem.Text.Trim().Equals("Government") )
        //{
        //    string entitytype = DDLEntitytype.SelectedValue.ToString();
        //    if (entitytype.Equals("H") || entitytype.Equals("AT"))
        //    {
        //        tbl_HospDepart.Visible = true;
        //        lblDirectorate.Visible = true;
        //        lblDirectorateText.Visible = true;
        //        ddlDirectorate.Visible = true;
        //        lblDepart.Visible = true;
        //    }
        //    if (entitytype.Equals("AT"))
        //    {
        //        tbl_aat.Visible = true;
        //        tbl_HospDepart.Visible = true;
        //        lblDirectorate.Visible = true;
        //        lblDirectorateText.Visible = true;
        //        ddlDirectorate.Visible = true;
        //        lblDepart.Visible = false;
        //    }
        //}
    }

    private void FillGroupName(string entityType)
    {
        DataTable dt = null;
        try
        {
            ddlGroupName.Items.Clear();
            BAL = new NewEntityBAL();
            dt = BAL.GetGroupName(entityType);
            ddlGroupName.DataSource = dt;
            ddlGroupName.DataTextField = Convert.ToString(dt.Columns["GROUPNAME"]);
            ddlGroupName.DataValueField = Convert.ToString(dt.Columns["GROUPID"]);
            ddlGroupName.DataBind();
            ddlGroupName.Items.Insert(0, "Select");
            ddlGroupName.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void ddlHospEmpanelStatus_SelectedIndexChanged(object sender, EventArgs e)
    {        
        //ddlHospEmpanelReason.ClearSelection();
        //ddlHospEmpanelReason.SelectedIndex = 0;
        ddlHospEmpanelReason.Items.Clear();
        string hospStatus = ddlHospEmpanelStatus.SelectedItem.Text;
        if (hospStatus.ToUpper().Equals("DE-EMPANELLED"))
        {
            ddlHospEmpanelReason.Items.AddRange(HBAL.GetDeEmpanelStatus());
        }
        else if (hospStatus.ToUpper().Equals("SUSPENDED"))
        {
            ddlHospEmpanelReason.Items.AddRange(HBAL.GetSuspendedStatus());
        }
        else
        {
            ddlHospEmpanelReason.Items.Add(new ListItem("Select", "0"));
        }
    }

    protected void lnkHospEmpanelDocument_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("lnkHospEmpanelDocument_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            checkavl.Text = Err_Text;
            appErr.Err_Log_Write("lnkHospEmpanelDocument_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PROVIDER", Filename);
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                checkavl.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                checkavl.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }
}
