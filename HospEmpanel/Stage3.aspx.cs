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
using System.Text;
using RN.CLAIM_MODEL;
using System.Collections.Generic;

public partial class HospEmpanel_Stage3 : BasePage
{
    #region PRIVATE FIELDS
    HelperDateUI objHelperDateUI = null;
    BanksBAL objBanksBAL = null;
    PackageBAL objPackageBAL = null;
    HEM_Model objSpecialityDetails = null;
    Err_Log appErr = new Err_Log();
    int cachexp = 5;
    string userRole = string.Empty;
    string Hosp_Type = string.Empty;
    string status = string.Empty;

    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    objSpecialityDetails = new HEM_Model();

                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    string strHid = string.Empty;
                    if (objSpecialityDetails.CheckBlackList(strRefno) != true)
                    {
                        userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                        if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                        {
                            DdlSpeciality.Enabled = false;
                        }
                        else
                        {
                            DdlSpeciality.Enabled = true;
                        }

                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                        }
                        else
                        {
                            strHid = objSpecialityDetails.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('"');
                        }
                        ViewState["HID"] = Convert.ToString(strHid);
                        DDlContractType.Items.AddRange(objSpecialityDetails.GetEmployeeType());
                        GetEmpanelmentData(strRefno, strHid);
                        DataTable dt1 = objSpecialityDetails.SelectMedicalSpeciality(Convert.ToString(ViewState["PROVIDER_TYPE"]));
                        if (dt1.Rows.Count > 0)
                        {
                            DdlSpeciality.DataSource = dt1;
                            DdlSpeciality.DataTextField = Convert.ToString(dt1.Columns["SPECIALITYNAME"]);
                            DdlSpeciality.DataValueField = Convert.ToString(dt1.Columns["SPECIALITYID"]);
                            DdlSpeciality.DataBind();
                        }
                        DdlSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));

                        FillEmpSpecialistInfoGrid(strRefno, strHid);
                        SetInitialRow_Unit();
                        SetInitialRow_ICU();
                        BindGridViewData();
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        //LblSpecialityDetails.Text = "Invalid Ref Id.";
                        ShowMessage_DOM("", "", "Invalid Ref Id.","");
                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }
        }
        catch(Exception ex)
        {
            //LblSpecialityDetails.Text = "An error occurred while loading the page.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-Page_Load Error -> " + ex.ToString());
        }
    }
    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        try
        {
            DataTable dtTable = null;
            objSpecialityDetails = new HEM_Model();
            dtTable = new DataTable();
            dtTable = objSpecialityDetails.GetEmpanelmentData(strRefId, strHid);
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                refno.InnerText = strRefId;

                ViewState["REFNO"] = Convert.ToString(strRefId);
                ViewState["HID"] = Convert.ToString(strHid);
                ViewState["HOSP_SPECIALITY"] = dr["HOSP_SPECIALITY"].ToString();

                ViewState["PAYER_CODE"] = dr["PAYER_CODE"].ToString();
                ViewState["HOSP_TYPE"] = dr["HOSP_TYPE"].ToString();
                Hosp_Type = dr["HOSP_TYPE"].ToString();

                if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "HOSPITAL")
                {
                    ViewState["PROVIDER_TYPE"] = "H";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "DIAGNOSTIC CENTER")
                {
                    ViewState["PROVIDER_TYPE"] = "D";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "AUTISM TREATING CENTER")
                {
                    ViewState["PROVIDER_TYPE"] = "A";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper().Trim() == "EAELY INTERVENTION CENTRE/DAY" || dr["PROVIDER_TYPE"].ToString().ToUpper().Trim() == "EAELY INTERVENTION CENTRE/DAY CARE CENTRE/SPECIAL SCHOOLS/REHABILITATION HOMES/OTHERS" || dr["PROVIDER_TYPE"].ToString().ToUpper().Trim() == "EAELY INTERVENTION CENTRE/DAY CARE")
                {
                    ViewState["PROVIDER_TYPE"] = "R";
                }

                if (ViewState["HOSP_TYPE"].ToString().ToLower() == "medical college hospital")
                {
                    ViewState["DESG_TYPE"] = "UMD";
                    tblHOD.Visible = true;
                }
                else
                {
                    ViewState["DESG_TYPE"] = "UOD";
                    tblHOD.Visible = false;
                }
                status = dr["CURRENT_STATUS"].ToString().Trim();
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
                ConfigureGridColumns();
            }
        }
        catch(Exception ex)
        {
            //LblSpecialityDetails.Text = "An error occurred while fetching the Data.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GetEmpanelmentData Error -> " + ex.ToString());

        }
    }
    protected void DdlSpeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dtTable = null;
            DataTable dtTable1 = null;
            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
            try
            {
                dtTable = new DataTable();
                objSpecialityDetails = new HEM_Model();
                dtTable1 = new DataTable();
                dtTable1 = objSpecialityDetails.GetSpecialityDetail(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
                if (dtTable1.Rows.Count > 0)
                {
                    DataRow dr = dtTable1.Rows[0];
                    lblFileUpload1.Text = dr["DOCUEMNT1"].ToString();
                    txtFileUpload1.Text = dr["DOCUEMNT1_REMARKS"].ToString();

                    lblFileUpload2.Text = dr["DOCUEMNT2"].ToString();
                    txtFileUpload2.Text = dr["DOCUEMNT2_REMARKS"].ToString();

                    lblFileUpload3.Text = dr["DOCUEMNT3"].ToString();
                    txtFileUpload3.Text = dr["DOCUEMNT3_REMARKS"].ToString();

                    lblFileUpload4.Text = dr["DOCUEMNT4"].ToString();
                    txtFileUpload4.Text = dr["DOCUEMNT4_REMARKS"].ToString();

                    lblFileUpload5.Text = dr["DOCUEMNT5"].ToString();
                    txtFileUpload5.Text = dr["DOCUEMNT5_REMARKS"].ToString();
                }
                else
                {
                    lblFileUpload1.Text = "";
                    txtFileUpload1.Text = "";
                    lblFileUpload2.Text = "";
                    txtFileUpload2.Text = "";
                    lblFileUpload3.Text = "";
                    txtFileUpload3.Text = "";
                    lblFileUpload4.Text = "";
                    txtFileUpload4.Text = "";
                    lblFileUpload5.Text = "";
                    txtFileUpload5.Text = "";
                }
                dtTable = objSpecialityDetails.GetSpecialityCriteria(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
                GV_SpecialityCriteria.DataSource = dtTable;
                GV_SpecialityCriteria.DataBind();
                UpdatePanel18.Update();
                lblSpecialityCriteria.Text = "";
                if (dtTable.Rows.Count == 0)
                {
                    lblSpecialityCriteria.Text = "Thers is no Speciality Criteria";
                }
                dtTable = new DataTable();
                dtTable = objSpecialityDetails.GetSpecialityProcedure(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
                GV_SpecialityProc.DataSource = dtTable;
                GV_SpecialityProc.DataBind();
                lblSpecialityProc.Text = "";
                if (dtTable.Rows.Count == 0)
                {
                    lblSpecialityProc.Text = "Thers is no Speciality Procedure";
                }
                UpdatePanel20.Update();
                LoadUnitGrid("Unit1", GridView1);
                LoadUnitGrid("Unit2", GridView2);
                LoadUnitGrid("Unit3", GridView3);
                LoadUnitGrid("Unit4", GridView4);
                LoadUnitGrid("Unit5", GridView5);
                LoadUnitGrid("Unit6", GridView6);
                LoadUnitGrid("Unit7", GridView7);
                //Fill ICU Details
                DataTable dt = new DataTable();
                SetInitialRow_ICU();
                dt = new DataTable();
                dt = objSpecialityDetails.GetSpecialityICU(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "ICU", "ICU - Intensivist");
                if (dt.Rows.Count > 0)
                {
                    string CommandName = "ICU1";
                    ViewState["CurrentTable_" + CommandName] = dt;
                    GV_ICU1.DataSource = dt;
                    GV_ICU1.DataBind();
                    SetPreviousData_ICU(CommandName, GV_ICU1);
                }
                dt = objSpecialityDetails.GetSpecialityICU(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "ICU", "ICU - Staff");
                if (dt.Rows.Count > 0)
                {
                    string CommandName = "ICU2";
                    ViewState["CurrentTable_" + CommandName] = dt;
                    GV_ICU2.DataSource = dt;
                    GV_ICU2.DataBind();
                    SetPreviousData_ICU(CommandName, GV_ICU2);
                }
            }
            finally
            {
                if (dtTable != null) dtTable.Dispose();
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an HttpException. Please inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
            appErr.Err_Log_Write("Stage3-DdlSpeciality_SelectedIndexChanged Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
            appErr.Err_Log_Write("Stage3-DdlSpeciality_SelectedIndexChanged Error -> " + ex.ToString());
        }
        finally
        {
            if (objSpecialityDetails != null) objSpecialityDetails = null;
        }
    }

    private void LoadUnitGrid(string unitName, GridView gridView)
    {
        try
        {

            string refNo = Convert.ToString(ViewState["REFNO"]);
            string hid = Convert.ToString(ViewState["HID"]);
            string specialityId = DdlSpeciality.SelectedValue.ToString();

            DataTable dt = objSpecialityDetails.GetSpecilityUnits(refNo, hid, specialityId, unitName);

            if (dt == null || dt.Rows.Count == 0)
            {
                dt = new DataTable();
                dt.Columns.Add("RowNumber");
                dt.Columns.Add("Column1");
                dt.Columns.Add("Column2");
                dt.Columns.Add("Column3");
                dt.Columns.Add("Column4");
                dt.Columns.Add("Column5");
                dt.Columns.Add("Column6");
                DataRow dr = dt.NewRow();
                dr["RowNumber"] = 1;
                dt.Rows.Add(dr);
            }
            else
            {
                if (!dt.Columns.Contains("RowNumber"))
                    dt.Columns.Add("RowNumber");
                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["RowNumber"] = i + 1;
            }

            ViewState["CurrentTable_" + unitName] = dt;
            gridView.DataSource = dt;
            gridView.DataBind();

            SetPreviousData_Unit(unitName, gridView);
        }
        catch(Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-LoadUnitGrid Error -> " + ex.ToString());
        }
    }


    protected void btnNext_Click(object sender, EventArgs e)
    {
        try
        {
            if (GV_SpecialityList.Rows.Count == 0)
            {
                //LblSpecialityDetails.Text = "Please Enter atleast one Speciality.";
                ShowMessage_DOM("", "", "Please Enter atleast one Speciality.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
            }

            if (GV_SpecialityList.Rows.Count > 0 && ViewState["REFNO"] != null)
            {
                string url = "Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString();
                string encryptedUrl = QueryStringModule.Encrypt(url);
                encryptedUrl = encryptedUrl + "&page=4";
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&HID=" + ViewState["HID"] + "&page=4") + "'; </script>");
            }
        }
        catch(Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-btnNext_Click Error -> " + ex.ToString());
        }

    }

    protected void GV_Unit_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Button btnUpload = e.Row.Cells[0].FindControl("ButtonAdd") as Button;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(btnUpload);
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkUpload = e.Row.Cells[6].FindControl("lblDocument1") as LinkButton;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_Unit_RowCreated Error -> " + ex.ToString());
        }
    }

    protected void GV_ICU1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {


            if (e.Row.RowType == DataControlRowType.Footer)
            {
                Button btnUpload = e.Row.Cells[0].FindControl("ButtonAdd") as Button;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(btnUpload);
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkUpload = e.Row.Cells[6].FindControl("lblDocument1") as LinkButton;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_ICU1_RowCreated Error -> " + ex.ToString());
        }
    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string CommandName = btn.CommandName;

            if (CommandName == "Unit1")
                AddNewRowToGrid_Unit(CommandName, GridView1);
            else if (CommandName == "Unit2")
                AddNewRowToGrid_Unit(CommandName, GridView2);
            else if (CommandName == "Unit3")
                AddNewRowToGrid_Unit(CommandName, GridView3);
            else if (CommandName == "Unit4")
                AddNewRowToGrid_Unit(CommandName, GridView4);
            else if (CommandName == "Unit5")
                AddNewRowToGrid_Unit(CommandName, GridView5);
            else if (CommandName == "Unit6")
                AddNewRowToGrid_Unit(CommandName, GridView6);
            else if (CommandName == "Unit7")
                AddNewRowToGrid_Unit(CommandName, GridView7);
            else if (CommandName == "ICU1")
                AddNewRowToGrid_ICU(CommandName, GV_ICU1);
            else if (CommandName == "ICU2")
                AddNewRowToGrid_ICU(CommandName, GV_ICU2);
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-ButtonAdd_Click Error -> " + ex.ToString());
        }
    }

    private void SetInitialRow_ICU()
    {
        try
        {


            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dt.Rows.Add(dr);

            //Store the DataTable in ViewState 
            ViewState["CurrentTable_ICU1"] = dt;
            GV_ICU1.DataSource = dt;
            GV_ICU1.DataBind();

            ViewState["CurrentTable_ICU2"] = dt;
            GV_ICU2.DataSource = dt;
            GV_ICU2.DataBind();
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetInitialRow_ICU Error -> " + ex.ToString());
        }
    }

    private void AddNewRowToGrid_ICU(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values 
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;

                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];

                        string filename = "";
                        if (CommandName == "ICU1")
                            filename = "ICUIntensive";
                        else if (CommandName == "ICU2")
                            filename = "ICUStaff";

                        ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + filename + "_" + (rowIndex + 1);

                        LinkButton lblfile = ((LinkButton)gv.Rows[rowIndex].FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)gv.Rows[rowIndex].FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        if (ValidateGridViewFiles("ESICF", gv) == true)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                dtCurrentTable.Rows[i - 1]["Column5"] = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                dtCurrentTable.Rows[i - 1]["Column5"] = lblfile.Text;
                            }
                        }
                        else
                        {
                            dtCurrentTable.Rows[i - 1]["Column5"] = lblfile.Text;
                        }
                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;

                    gv.DataSource = dtCurrentTable;
                    gv.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
            SetPreviousData_ICU(CommandName, gv);
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-AddNewRowToGrid_ICU Error -> " + ex.ToString());
        }
    }

    private void SetPreviousData_ICU(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        LinkButton box5 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        box1.Text = dt.Rows[i]["Column1"].ToString();
                        box2.Text = dt.Rows[i]["Column2"].ToString();
                        box3.Text = dt.Rows[i]["Column3"].ToString();
                        box4.Text = dt.Rows[i]["Column4"].ToString();
                        box5.Text = dt.Rows[i]["Column5"].ToString();
                        box5.CommandName = "Download";
                        box5.CommandArgument = dt.Rows[i]["Column5"].ToString();
                        box5.EnableViewState = true;

                        gv.Rows[rowIndex].Cells[0].Text = (rowIndex + 1).ToString();

                        rowIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetPreviousData_ICU Error -> " + ex.ToString());
        }
    }

    private void SetRowData_ICU(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        LinkButton box5 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;

                        rowIndex++;
                    }

                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetRowData_ICU Error -> " + ex.ToString());
        }
    }


    protected void GV_ICU1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "ICU1";
            GridView gv = GV_ICU1;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();

                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_ICU1_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GV_ICU2_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "ICU2";
            GridView gv = GV_ICU2;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();

                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_ICU2_RowDeleting Error -> " + ex.ToString());
        }
    }



    private void SetInitialRow_Unit()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));
            dt.Columns.Add(new DataColumn("Column6", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dt.Rows.Add(dr);

            //Store the DataTable in ViewState 
            ViewState["CurrentTable_Unit1"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            //GridView2
            ViewState["CurrentTable_Unit2"] = dt;
            GridView2.DataSource = dt;
            GridView2.DataBind();

            //GridView3
            ViewState["CurrentTable_Unit3"] = dt;
            GridView3.DataSource = dt;
            GridView3.DataBind();

            //GridView4
            ViewState["CurrentTable_Unit4"] = dt;
            GridView4.DataSource = dt;
            GridView4.DataBind();

            //GridView5
            ViewState["CurrentTable_Unit5"] = dt;
            GridView5.DataSource = dt;
            GridView5.DataBind();

            //GridView6
            ViewState["CurrentTable_Unit6"] = dt;
            GridView6.DataSource = dt;
            GridView6.DataBind();

            //GridView7
            ViewState["CurrentTable_Unit7"] = dt;
            GridView7.DataSource = dt;
            GridView7.DataBind();

            //Designation
            DropDownList U1_design = (DropDownList)GridView1.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U2_design = (DropDownList)GridView2.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U3_design = (DropDownList)GridView3.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U4_design = (DropDownList)GridView4.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U5_design = (DropDownList)GridView5.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U6_design = (DropDownList)GridView6.Rows[0].Cells[1].FindControl("ddlDesignation");
            DropDownList U7_design = (DropDownList)GridView7.Rows[0].Cells[1].FindControl("ddlDesignation");

            objSpecialityDetails = new HEM_Model();
            DataTable dt1 = objSpecialityDetails.GetMasterTypeDate(Convert.ToString(ViewState["PAYER_CODE"]), Convert.ToString(ViewState["PROVIDER_TYPE"]), Convert.ToString(ViewState["DESG_TYPE"]));
            if (dt1.Rows.Count > 0)
            {
                U1_design.DataSource = dt1;
                U1_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U1_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U1_design.DataBind();

                U2_design.DataSource = dt1;
                U2_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U2_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U2_design.DataBind();

                U3_design.DataSource = dt1;
                U3_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U3_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U3_design.DataBind();

                U4_design.DataSource = dt1;
                U4_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U4_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U4_design.DataBind();

                U5_design.DataSource = dt1;
                U5_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U5_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U5_design.DataBind();

                U6_design.DataSource = dt1;
                U6_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U6_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U6_design.DataBind();

                U7_design.DataSource = dt1;
                U7_design.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                U7_design.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                U7_design.DataBind();
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetInitialRow_Unit Error -> " + ex.ToString());
        }
    }

    private void AddNewRowToGrid_Unit(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values 
                        DropDownList box1 = (DropDownList)gv.Rows[rowIndex].Cells[1].FindControl("ddlDesignation");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;

                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + CommandName + "_" + (rowIndex + 1);

                        LinkButton lblfile = ((LinkButton)gv.Rows[rowIndex].FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)gv.Rows[rowIndex].FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };


                        if (ValidateGridViewFiles("ESUNF", gv) == true)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                dtCurrentTable.Rows[i - 1]["Column6"] = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                dtCurrentTable.Rows[i - 1]["Column6"] = lblfile.Text;
                            }
                        }
                        else
                        {
                            dtCurrentTable.Rows[i - 1]["Column6"] = lblfile.Text;
                        }
                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;

                    gv.DataSource = dtCurrentTable;
                    gv.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks 
            SetPreviousData_Unit(CommandName, gv);
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-AddNewRowToGrid_Unit Error -> " + ex.ToString());
        }
    }

    private void SetPreviousData_Unit(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropDownList box1 = (DropDownList)gv.Rows[rowIndex].Cells[1].FindControl("ddlDesignation");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        LinkButton box6 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        objSpecialityDetails = new HEM_Model();
                        DataTable dt1 = objSpecialityDetails.GetMasterTypeDate(Convert.ToString(ViewState["PAYER_CODE"]), Convert.ToString(ViewState["PROVIDER_TYPE"]), Convert.ToString(ViewState["DESG_TYPE"]));
                        if (dt1.Rows.Count > 0)
                        {
                            box1.DataSource = dt1;
                            box1.DataTextField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA"]);
                            box1.DataValueField = Convert.ToString(dt1.Columns["MASTER_TYPE_DATA_ID"]);
                            box1.DataBind();
                        }
                        //--------------------------

                        if (box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()) != null)
                        {
                            box1.ClearSelection();
                            box1.Items.FindByValue(dt.Rows[i]["Column1"].ToString()).Selected = true;
                        }

                        box2.Text = dt.Rows[i]["Column2"].ToString();
                        box3.Text = dt.Rows[i]["Column3"].ToString();
                        box4.Text = dt.Rows[i]["Column4"].ToString();
                        box5.Text = dt.Rows[i]["Column5"].ToString();
                        box6.Text = dt.Rows[i]["Column6"].ToString();
                        box6.CommandName = "Download";
                        box6.CommandArgument = dt.Rows[i]["Column6"].ToString();
                        box6.EnableViewState = true;

                        gv.Rows[rowIndex].Cells[0].Text = (rowIndex + 1).ToString();

                        rowIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetPreviousData_Unit Error -> " + ex.ToString());
        }
    }


    private void SetRowData_Unit(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        DropDownList box1 = (DropDownList)gv.Rows[rowIndex].Cells[1].FindControl("ddlDesignation");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        LinkButton box6 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        dtCurrentTable.Rows[i - 1]["Column6"] = box6.Text;
                        rowIndex++;
                    }

                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-SetRowData_Unit Error -> " + ex.ToString());
        }
    }



    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit1";
            GridView gv = GridView1;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView1_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GridView2_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit2";
            GridView gv = GridView2;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView2_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GridView3_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit3";
            GridView gv = GridView3;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView3_RowDeleting Error -> " + ex.ToString());
        }
    }



    protected void GridView4_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit4";
            GridView gv = GridView4;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView4_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GridView5_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit5";
            GridView gv = GridView5;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView5_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GridView6_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            string CommandName = "Unit6";
            GridView gv = GridView6;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView6_RowDeleting Error -> " + ex.ToString());
        }
    }

    protected void GridView7_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {

            string CommandName = "Unit7";
            GridView gv = GridView7;
            SetRowData_Unit(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                int rowIndex = Convert.ToInt32(e.RowIndex);
                if (dt.Rows.Count > 1)
                {
                    dt.Rows.Remove(dt.Rows[rowIndex]);
                    drCurrentRow = dt.NewRow();
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();

                    SetPreviousData_Unit(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView7_RowDeleting Error -> " + ex.ToString());
        }
    }

    private void ClearSpecialistInfoFields()
    {
        DdlSpeciality.Enabled = true;
        DdlSpeciality.SelectedIndex = 0;
        TxtSpecialistName.Text = "";
        TxtSpecialistRegNo.Text = "";
        TxtSpecialistQualification.Text = "";
        DDlContractType.SelectedIndex = 0;
        TxtSpecialistMobile.Text = "";
        TxtSpecialistYears.Text = "";
        TxtSpecialistNoCases.Text = "";
        txtSpecialistRemarks.Text = "";
        txtSpecialistOtherPracticingHospitals.Text = "";
        lblSpecialityCriteria.Text = "";
        LblSpecialistCertificate.Text = "";
        lblFileUpload1.Text = "";
        lblFileUpload2.Text = "";
        lblFileUpload3.Text = "";
        lblFileUpload4.Text = "";
        lblFileUpload5.Text = "";
        txtFileUpload1.Text = "";
        txtFileUpload2.Text = "";
        txtFileUpload3.Text = "";
        txtFileUpload4.Text = "";
        txtFileUpload5.Text = "";

        DataTable ds = new DataTable();
        ds = null;
        GV_SpecialityCriteria.DataSource = ds;
        GV_SpecialityCriteria.DataBind();

        GV_SpecialityProc.DataSource = ds;
        GV_SpecialityProc.DataBind();

        SetInitialRow_Unit();
        SetInitialRow_ICU();

    }

    private void FillEmpSpecialistInfoGrid(string Reffno, string Hid)
    {
        DataTable dt = null;
        objSpecialityDetails = new HEM_Model();
        try
        {
            dt = new DataTable();
            dt = objSpecialityDetails.FillEmpSpecialistInfoGrid(Reffno, Hid);
            GV_SpecialityList.DataSource = dt;
            GV_SpecialityList.DataBind();
            ViewState["SpecialistInfo"] = dt;
            hidSecDetail.Value = dt.Rows.Count > 0 ? Reffno : string.Empty;
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-FillEmpSpecialistInfoGrid Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    protected void GV_SpecialityList_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveSpecialist.Text = "Update Specialist Info";
            string Speciality = GV_SpecialityList.SelectedRow.Cells[1].Text.Replace("&nbsp;", "").Replace("&amp;", "&");
            string Qualification = GV_SpecialityList.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            string ContractType = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[5].Text.Replace("&nbsp;", ""));

            TxtSpecialistName.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[0].Text.Replace("&nbsp;", ""));
            if (DdlSpeciality.Items.FindByText(Speciality) != null)
            {
                DdlSpeciality.ClearSelection();
                DdlSpeciality.Items.FindByText(Speciality).Selected = true;
            }

            TxtSpecialistRegNo.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[3].Text.Replace("&nbsp;", ""));

            TxtSpecialistQualification.Text = Qualification.ToString();

            TxtSpecialistYears.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[4].Text.Replace("&nbsp;", ""));
            TxtSpecialistNoCases.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[6].Text.Replace("&nbsp;", ""));
            if (DDlContractType.Items.FindByText(ContractType) != null)
            {
                DDlContractType.ClearSelection();
                DDlContractType.Items.FindByText(ContractType).Selected = true;
            }
            TxtSpecialistMobile.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[7].Text.Replace("&nbsp;", ""));

            LblSpecialistCertificate.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[8].Text.Replace("&nbsp;", ""));

            txtSpecialistRemarks.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[9].Text.Replace("&nbsp;", ""));

            txtSpecialistOtherPracticingHospitals.Text = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[10].Text.Replace("&nbsp;", ""));


            string icu = Convert.ToString(GV_SpecialityList.SelectedRow.Cells[11].Text.Replace("&nbsp;", ""));
            if (icu == "1")
                chkICU.Checked = true;
            else
                chkICU.Checked = false;


            DataTable dtTable = new DataTable();
            objSpecialityDetails = new HEM_Model();
            dtTable = objSpecialityDetails.GetSpecialityDetail(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                lblFileUpload1.Text = dr["DOCUEMNT1"].ToString();
                txtFileUpload1.Text = dr["DOCUEMNT1_REMARKS"].ToString();

                lblFileUpload2.Text = dr["DOCUEMNT2"].ToString();
                txtFileUpload2.Text = dr["DOCUEMNT2_REMARKS"].ToString();

                lblFileUpload3.Text = dr["DOCUEMNT3"].ToString();
                txtFileUpload3.Text = dr["DOCUEMNT3_REMARKS"].ToString();

                lblFileUpload4.Text = dr["DOCUEMNT4"].ToString();
                txtFileUpload4.Text = dr["DOCUEMNT4_REMARKS"].ToString();

                lblFileUpload5.Text = dr["DOCUEMNT5"].ToString();
                txtFileUpload5.Text = dr["DOCUEMNT5_REMARKS"].ToString();
            }

            dtTable = objSpecialityDetails.GetSpecialityCriteria(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
            GV_SpecialityCriteria.DataSource = dtTable;
            GV_SpecialityCriteria.DataBind();
            lblSpecialityCriteria.Text = "";
            if (dtTable.Rows.Count == 0)
            {
                lblSpecialityCriteria.Text = "Thers is no Speciality Criteria";
            }

            dtTable = new DataTable();
            objSpecialityDetails = new HEM_Model();
            dtTable = objSpecialityDetails.GetSpecialityProcedure(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString());
            GV_SpecialityProc.DataSource = dtTable;
            GV_SpecialityProc.DataBind();
            lblSpecialityProc.Text = "";
            if (dtTable.Rows.Count == 0)
            {
                lblSpecialityProc.Text = "Thers is no Speciality Criteria";
            }

            //Fill Unit Details
            SetInitialRow_Unit();
            DataTable dt = new DataTable();
            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit1");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit1";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView1.DataSource = dt;
                GridView1.DataBind();
                SetPreviousData_Unit(CommandName, GridView1);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit2");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit2";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView2.DataSource = dt;
                GridView2.DataBind();
                SetPreviousData_Unit(CommandName, GridView2);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit3");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit3";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView3.DataSource = dt;
                GridView3.DataBind();
                SetPreviousData_Unit(CommandName, GridView3);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit4");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit4";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView4.DataSource = dt;
                GridView4.DataBind();
                SetPreviousData_Unit(CommandName, GridView4);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit5");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit5";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView5.DataSource = dt;
                GridView5.DataBind();
                SetPreviousData_Unit(CommandName, GridView5);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit6");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit6";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView6.DataSource = dt;
                GridView6.DataBind();
                SetPreviousData_Unit(CommandName, GridView6);
            }

            dt = objSpecialityDetails.GetSpecilityUnits(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "Unit7");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Unit7";
                ViewState["CurrentTable_" + CommandName] = dt;
                GridView7.DataSource = dt;
                GridView7.DataBind();
                SetPreviousData_Unit(CommandName, GridView7);
            }

            //Fill ICU Details
            SetInitialRow_ICU();
            dt = new DataTable();
            dt = objSpecialityDetails.GetSpecialityICU(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "ICU", "ICU - Intensivist");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "ICU1";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_ICU1.DataSource = dt;
                GV_ICU1.DataBind();
                SetPreviousData_ICU(CommandName, GV_ICU1);
            }

            dt = objSpecialityDetails.GetSpecialityICU(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]), DdlSpeciality.SelectedValue.ToString(), "ICU", "ICU - Staff");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "ICU2";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_ICU2.DataSource = dt;
                GV_ICU2.DataBind();
                SetPreviousData_ICU(CommandName, GV_ICU2);
            }
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_SelectedIndexChanged Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_SelectedIndexChanged Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void GV_SpecialityCriteria_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    RadioButtonList optCriteria = e.Row.FindControl("optCriteria") as RadioButtonList;
                    if (optCriteria != null)
                    {
                        object rawValue = DataBinder.Eval(e.Row.DataItem, "AVAILABLE");
                        string criteriaValue = (rawValue != null) ? rawValue.ToString().Trim() : string.Empty;

                        if (!string.IsNullOrEmpty(criteriaValue))
                        {
                            optCriteria.ClearSelection();
                            ListItem selectedItem = optCriteria.Items.FindByValue(criteriaValue);
                            if (selectedItem != null)
                            {
                                selectedItem.Selected = true;
                            }
                        }

                        optCriteria.Enabled = true;
                    }

                    TextBox txtRemarks = (TextBox)e.Row.FindControl("txtCriteriaNumber");
                    if (txtRemarks != null)
                    {
                        object remarkValue = DataBinder.Eval(e.Row.DataItem, "REMARKS");
                        txtRemarks.Text = remarkValue != null ? remarkValue.ToString() : string.Empty;

                        txtRemarks.ReadOnly = false;
                        txtRemarks.Enabled = true;
                    }
                }

                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                {
                    ControlHelper.DisableGridViewControls(GV_SpecialityCriteria);
                }
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableGridViewControls(GV_SpecialityCriteria);
                }
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-GV_SpecialityCriteria_RowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_SpecialityCriteria_RowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void GV_SpecialityProc_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkProc");
                    if (chkProc != null)
                    {
                        object rawValue = DataBinder.Eval(e.Row.DataItem, "AVAILABLE");
                        string value = rawValue != null ? rawValue.ToString().Trim().ToUpper() : "";

                        chkProc.Checked = (value == "YES");
                    }
                    else
                    {
                        chkProc.Checked = false;
                        chkProc.Enabled = true;
                    }
                }

                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                {
                    ControlHelper.DisableGridViewControls(GV_SpecialityProc);
                }
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableGridViewControls(GV_SpecialityProc);
                }
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-GV_SpecialityProc_RowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_SpecialityProc_RowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void GV_SpecialityList_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string specialistname = e.Row.Cells[0].Text.ToString();
                    string speciality = e.Row.Cells[1].Text.ToString();
                    LinkButton btn = (LinkButton)e.Row.Cells[13].Controls[0];
                    if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                    {
                        btn.Enabled = false;
                        LinkButton btnUpdate = (LinkButton)e.Row.Cells[12].Controls[0];
                        btnUpdate.Enabled = false;
                        e.Row.ForeColor = System.Drawing.Color.Gray;
                    }
                    if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                    {
                        if (userRole.ToUpper() == "HOSPITAL EMPANELMENT OFFICER")
                        {
                            btn.Attributes.Add("onclick", "javascript:return confirm('Are You Sure to Delete Specialist Name " + specialistname + " for " + speciality + " Speciality.');");
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_OnRowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_OnRowDataBound Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void GV_SpecialityList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string command = e.CommandName.ToString();
        int index = Convert.ToInt32(e.CommandArgument);
        try
        {
            objSpecialityDetails = new HEM_Model();
            int SpecialistId = Convert.ToInt32(GV_SpecialityList.DataKeys[index].Values[0]);
            string Specialistname = Convert.ToString(GV_SpecialityList.DataKeys[index].Values[1]);
            string specialityid = GV_SpecialityList.DataKeys[index].Values[2].ToString();
            string REFNO = Convert.ToString(ViewState["REFNO"]).Trim();
            string strHid = Convert.ToString(ViewState["HID"]);

            if (command.Equals("Delete"))
            {
                objSpecialityDetails.DeleteSpecistDetailsBasedOnType("", "", SpecialistId.ToString(), "SPECIALITSTINFO");
                objSpecialityDetails.DeleteSpecistDetailsBasedOnType(REFNO, strHid, specialityid, "CRITERIA");
                objSpecialityDetails.DeleteSpecistDetailsBasedOnType(REFNO, strHid, specialityid, "PROCEDURE");
                objSpecialityDetails.DeleteSpecistDetailsBasedOnType(REFNO, strHid, specialityid, "UNIT");
                objSpecialityDetails.DeleteSpecistDetailsBasedOnType(REFNO, strHid, specialityid, "ICU");
                FillEmpSpecialistInfoGrid(REFNO, strHid);
                ClearSpecialistInfoFields();
                BtnSaveSpecialist.Text = "Add/Save Specialist Info";
                //LblSpecialityDetails.Text = "Specialist Info For :" + Specialistname + " Has Deleted.";
                ShowMessage_DOM("", "", "Specialist Info For :" + Specialistname + " Has Deleted.", "");
                //divmessage.Attributes.Add("class", "alert alert-success fade_alert in");
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_RowCommand Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_SpecialityList_RowCommand Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void GV_SpecialityList_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }

    private bool validateBtnSpecialistInfo()
    {
        try
        {
            //divmessage.Attributes.Remove("class");
            //LblSpecialityDetails.Text = "";

            objSpecialityDetails = new HEM_Model();
            string specialCharError = objSpecialityDetails.SpecialCharacterErrorMsg();

            long num;

            if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
            {
               // LblSpecialityDetails.Text = "Please Insert Hospital Empanelment Request First.";
                ShowMessage_DOM("", "", "Please Insert Hospital Empanelment Request First.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return false;
            }

            if (DdlSpeciality.SelectedIndex < 1)
            {
                //LblSpecialityDetails.Text = "Please Select Speciality.";
                ShowMessage_DOM("", "", "Please Select Speciality.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return false;
            }


            if (BtnSaveSpecialist.Text.Equals("Add/Save Specialist Info"))
            {
                bool specialityFlag = true;

                if (GV_SpecialityList != null && GV_SpecialityList.Rows.Count > 0)
                {
                    foreach (GridViewRow row in GV_SpecialityList.Rows)
                    {
                        string specialityname = row.Cells[1].Text;

                        if (DdlSpeciality.SelectedItem.Text.Trim() == specialityname.Trim())
                        {
                            specialityFlag = false;
                            break;
                        }
                    }
                }
                if (specialityFlag == false)
                {
                    //LblSpecialityDetails.Text = "Speciality is Already Exists.";
                    ShowMessage_DOM("", "", "Speciality is Already Exists.", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    return false;
                }
            }


            bool CriteriaFlag = false;

            // Check if GridView is not null and has rows
            if (GV_SpecialityCriteria != null && GV_SpecialityCriteria.Rows.Count > 0)
            {
                foreach (GridViewRow row in GV_SpecialityCriteria.Rows)
                {
                    RadioButtonList chkCriteria = row.FindControl("optCriteria") as RadioButtonList;

                    // Proceed only if RadioButtonList is found
                    if (chkCriteria != null)
                    {
                        if ((chkCriteria.Items.Count > 0 && chkCriteria.Items[0].Selected) ||
                            (chkCriteria.Items.Count > 1 && chkCriteria.Items[1].Selected))
                        {
                            CriteriaFlag = true;
                            break;
                        }
                    }
                }
            }

            if (!CriteriaFlag)
            {
               // LblSpecialityDetails.Text = "Please Enter Minimum One Criteria Details.";
                ShowMessage_DOM("", "", "Please Enter Minimum One Criteria Details.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return false;
            }


            int SpecialityCriteriaRow = 1;
            foreach (GridViewRow row in GV_SpecialityCriteria.Rows)
            {
                TextBox TxtRem = ((TextBox)row.FindControl("txtCriteriaNumber"));
                if (TxtRem.Text.Trim().Length > 0)
                {
                    if (!objSpecialityDetails.checkSpecialChar(TxtRem.Text.Trim()))
                    {
                       // LblSpecialityDetails.Text = specialCharError + " in Criteria Remarks " + SpecialityCriteriaRow + ".";
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        ShowMessage_DOM("", "", specialCharError + " in Criteria Remarks " + SpecialityCriteriaRow + ".", "");
                        return false;
                    }
                }
                SpecialityCriteriaRow++;
            }

            bool unitFlag = false;
            GridView[] gViews = new GridView[] { GridView1, GridView2, GridView3, GridView4, GridView5, GridView6, GridView7 };

            for (int i = 0; i < gViews.Length; i++)
            {
                foreach (GridViewRow row in gViews[i].Rows)
                {
                    TextBox TxtName = (TextBox)row.FindControl("txtName");
                    if (TxtName != null && TxtName.Text.Trim().Length > 0)
                    {
                        unitFlag = true;
                        break;
                    }
                }
                if (unitFlag) break;
            }

            if (!unitFlag)
            {
                //LblSpecialityDetails.Text = "Please Enter Minimum One Unit Details.";
                ShowMessage_DOM("", "", "Please Enter Minimum One Unit Details.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return false;
            }

            for (int i = 0; i < gViews.Length; i++)
            {
                int rowIndex = 1;
                foreach (GridViewRow row in gViews[i].Rows)
                {
                    DropDownList txtDesg = (DropDownList)row.FindControl("ddlDesignation");
                    TextBox TxtName = (TextBox)row.FindControl("txtName");
                    TextBox TxtRegNo = (TextBox)row.FindControl("txtRegNo");
                    TextBox TxtQuali = (TextBox)row.FindControl("txtQualification");
                    TextBox TxtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");

                    // Only validate if at least one field in the row has data
                    bool hasAnyInput =
          (TxtName != null && TxtName.Text.Trim().Length > 0) ||
          (TxtRegNo != null && TxtRegNo.Text.Trim().Length > 0) ||
          (TxtQuali != null && TxtQuali.Text.Trim().Length > 0) ||
          (TxtOtherHosp != null && TxtOtherHosp.Text.Trim().Length > 0);

                    if (TxtName != null && TxtName.Text.Trim().Length > 0)
                    {
                        if (txtDesg != null && txtDesg.SelectedIndex == 0)
                        {
                            //LblSpecialityDetails.Text = "Please Select Designation " + rowIndex + " Unit-" + (i + 1) + ".";
                            ShowMessage_DOM("", "", "Please Select Designation " + rowIndex + " Unit-" + (i + 1) + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }

                        if (!objSpecialityDetails.checkSpecialChar(TxtName.Text.Trim()))
                        {
                           // LblSpecialityDetails.Text = specialCharError + " in Name " + rowIndex + " Unit-" + (i + 1) + ".";
                            ShowMessage_DOM("", "", specialCharError + " in Name " + rowIndex + " Unit-" + (i + 1) + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtRegNo != null && TxtRegNo.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtRegNo.Text.Trim()))
                        {
                            //LblSpecialityDetails.Text = specialCharError + " in RegNo " + rowIndex + " Unit-" + (i + 1) + ".";
                            ShowMessage_DOM("", "", specialCharError + " in RegNo " + rowIndex + " Unit-" + (i + 1) + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtQuali != null && TxtQuali.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtQuali.Text.Trim()))
                        {
                            //LblSpecialityDetails.Text = specialCharError + " in Qualification " + rowIndex + " Unit-" + (i + 1) + ".";
                            ShowMessage_DOM("", "", specialCharError + " in Qualification " + rowIndex + " Unit-" + (i + 1) + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtOtherHosp != null && TxtOtherHosp.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtOtherHosp.Text.Trim()))
                        {
                           // LblSpecialityDetails.Text = specialCharError + " in other practicing hospitals " + rowIndex + " Unit-" + (i + 1) + ".";
                            ShowMessage_DOM("", "", specialCharError + " in other practicing hospitals " + rowIndex + " Unit-" + (i + 1) + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    rowIndex++;
                }
            }

            bool procFlag = false;
            foreach (GridViewRow row in GV_SpecialityProc.Rows)
            {
                CheckBox chkProc = ((CheckBox)row.FindControl("checkProc"));
                if (chkProc.Checked == true)
                {
                    procFlag = true;
                    break;
                }
            }
            if (procFlag == false)
            {
                //LblSpecialityDetails.Text = "Please Enter Minimum One Procedure Details.";
                ShowMessage_DOM("", "", "Please Enter Minimum One Procedure Details.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return false;
            }

            if (chkICU.Checked == true)
            {
                bool icuFlag = false;
                foreach (GridViewRow row in GV_ICU1.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    if (TxtName.Text.Trim().Length > 0)
                    {
                        icuFlag = true;
                        break;
                    }
                }
                if (icuFlag == false)
                {
                   // LblSpecialityDetails.Text = "Please Enter Minimum One ICU Details.";
                    ShowMessage_DOM("", "", "Please Enter Minimum One ICU Details.", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    return false;
                }
            }

            GridView[] icuViews = new GridView[] { GV_ICU1, GV_ICU2 };
            string[] icuViewsText = new string[] { " ICU - Intensivist", " ICU - Staff (Nurses, Paramedics, Technicians)" };
            for (int i = 0; i < icuViews.Length; i++)
            {
                int icuViewsRow = 1;
                foreach (GridViewRow row in icuViews[i].Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                    if (TxtName.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtName.Text.Trim()))
                        {
                           // LblSpecialityDetails.Text = specialCharError + " in Name" + icuViewsRow + icuViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in Name" + icuViewsRow + icuViewsText[i] + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtRegNo.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtRegNo.Text.Trim()))
                        {
                            //LblSpecialityDetails.Text = specialCharError + " in RegNo" + icuViewsRow + icuViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in RegNo" + icuViewsRow + icuViewsText[i] + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtQuali.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtQuali.Text.Trim()))
                        {
                           // LblSpecialityDetails.Text = specialCharError + " in Qualification" + icuViewsRow + icuViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in Qualification" + icuViewsRow + icuViewsText[i] + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    if (TxtOtherHosp.Text.Trim().Length > 0)
                    {
                        if (!objSpecialityDetails.checkSpecialChar(TxtOtherHosp.Text.Trim()))
                        {
                            //LblSpecialityDetails.Text = specialCharError + " in other practicing hospitals" + icuViewsRow + icuViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in other practicing hospitals" + icuViewsRow + icuViewsText[i] + ".", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }

                    icuViewsRow++;
                }
            }

            if (ViewState["HOSP_TYPE"].ToString().ToLower() == "medical college hospital")
            {
                if (TxtSpecialistName.Text.Trim().Length < 3)
                {
                    //LblSpecialityDetails.Text = "Please Enter Specialist Name.";
                    ShowMessage_DOM("", "", "Please Enter Specialist Name.", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    TxtSpecialistName.Focus();
                    return false;
                }

                if (TxtSpecialistName.Text.Trim().Length > 0)
                {
                    if (!objSpecialityDetails.checkSpecialChar(TxtSpecialistName.Text.Trim()))
                    {
                        //LblSpecialityDetails.Text = specialCharError + " in Specialist Name.";
                        ShowMessage_DOM("", "", specialCharError + " in Specialist Name.", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                }

                if ((TxtSpecialistYears.Text.Trim().Length > 0) && (!Int64.TryParse(TxtSpecialistYears.Text.Trim(), out num)))
                {
                   // LblSpecialityDetails.Text = "Please Enter Specialist Years Exp.(in Number).";
                    ShowMessage_DOM("", "", "Please Enter Specialist Years Exp.(in Number).", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    TxtSpecialistYears.Focus();
                    return false;
                }
                if ((TxtSpecialistNoCases.Text.Trim().Length > 0) && (!Int64.TryParse(TxtSpecialistNoCases.Text.Trim(), out num)))
                {
                    //LblSpecialityDetails.Text = "Please Enter Specialist No. of Cases.(in Number).";
                    ShowMessage_DOM("", "", "Please Enter Specialist No. of Cases.(in Number).", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    TxtSpecialistNoCases.Focus();
                    return false;
                }
                if ((TxtSpecialistMobile.Text.Trim().Length >= 0) && (TxtSpecialistMobile.Text.Trim().Length < 10))
                {
                    //LblSpecialityDetails.Text = "Please Enter Specialist Mobile No.";
                    ShowMessage_DOM("", "", "Please Enter Specialist Mobile No.", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    TxtSpecialistMobile.Focus();
                    return false;
                }
                if ((TxtSpecialistMobile.Text.Trim().Length > 0) && (!Int64.TryParse(TxtSpecialistMobile.Text.Trim(), out num)))
                {
                    //LblSpecialityDetails.Text = "Please Enter Specialist Mobile No.(in Number).";
                    ShowMessage_DOM("", "", "Please Enter Specialist Mobile No.(in Number).", "");
                    TxtSpecialistMobile.Focus();
                    return false;
                }

                if ((SpecialistCertificate.PostedFile != null && SpecialistCertificate.PostedFile.FileName.Length == 0) && LblSpecialistCertificate.Text == "")
                {
                   // LblSpecialityDetails.Text = "Please Upload Specialist Certificate.";
                    ShowMessage_DOM("", "", "Please Upload Specialist Certificate.", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                    SpecialistCertificate.Focus();
                    return false;
                }
            }

            TextBox[] spRemarks = new TextBox[] { txtFileUpload1, txtFileUpload2, txtFileUpload3, txtFileUpload4, txtFileUpload5 };
            string[] spRemarksText = new string[] { "Document1 - Remarks", "Document2 - Remarks", "Document3 - Remarks", "Document4 - Remarks", "Document5 - Remarks", };
            for (int i = 0; i < spRemarks.Length; i++)
            {
                if (spRemarks[i].Text.Trim().Length > 0)
                {
                    if (!objSpecialityDetails.checkSpecialChar(spRemarks[i].Text.Trim()))
                    {
                        //LblSpecialityDetails.Text = specialCharError + " in " + spRemarksText[i] + ".";
                        ShowMessage_DOM("", "", specialCharError + " in " + spRemarksText[i] + ".", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                }
            }

            //Specialist Certificate File Validation

            UnZipFile objUnZipFile = new UnZipFile();
            int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
            int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
            int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

            string mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
            string mastertypecode = "ESRCF";
            DataTable dt = objSpecialityDetails.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            }

            FileUpload[] FileMedicalDoc = new FileUpload[1] { SpecialistCertificate };
            foreach (FileUpload File in FileMedicalDoc)
            {
                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                {
                    if (File.PostedFile.FileName.Length > upload_filelength)
                    {
                        //LblSpecialityDetails.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                        ShowMessage_DOM("", "", "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                    if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(File) == false)
                        {
                            //LblSpecialityDetails.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                            ShowMessage_DOM("", "", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }
                    else
                    {
                       // LblSpecialityDetails.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                        ShowMessage_DOM("", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                }
            }

            if (ValidateGridViewFiles("ESUNF", GridView1) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView2) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView3) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView4) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView5) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView6) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESUNF", GridView7) == false)
            {
                return false;
            }

            if (ValidateGridViewFiles("ESICF", GV_ICU1) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ESICF", GV_ICU2) == false)
            {
                return false;
            }


            //Speciality Documents File Validation
            upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
            UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

            mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
            mastertypecode = "ESADF";
            dt = objSpecialityDetails.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            }

            FileMedicalDoc = new FileUpload[5] { FileUpload1, FileUpload2, FileUpload3, FileUpload4, FileUpload5 };
            foreach (FileUpload File in FileMedicalDoc)
            {
                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                {
                    if (File.PostedFile.FileName.Length > upload_filelength)
                    {
                        //LblSpecialityDetails.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                        ShowMessage_DOM("", "", "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                    if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(File) == false)
                        {
                            //LblSpecialityDetails.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                            ShowMessage_DOM("", "", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "");

                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }
                    else
                    {
                        //LblSpecialityDetails.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                        ShowMessage_DOM("", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.", "");
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                        return false;
                    }
                }
            }
        }
        catch(Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            return true;           
        }
        return true;
    }

    public bool ValidateGridViewFiles(string mastertypecode, GridView gv)
    {
        try
        {
            //File Validation
            objSpecialityDetails = new HEM_Model();
            UnZipFile objUnZipFile = new UnZipFile();
            int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
            int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
            int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

            string mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
            DataTable dt = objSpecialityDetails.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            }

            foreach (GridViewRow row in gv.Rows)
            {
                FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
                FileUpload[] FileMedicalDoc = new FileUpload[1] { fileDoc };

                foreach (FileUpload File in FileMedicalDoc)
                {
                    if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                    {
                        if (File.PostedFile.FileName.Length > upload_filelength)
                        {
                           // LblSpecialityDetails.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                            ShowMessage_DOM("", "", "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                        if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                            if (objUnZipFile.CheckFileExtension(File) == false)
                            {
                                //LblSpecialityDetails.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                                ShowMessage_DOM("", "", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "");
                                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                                return false;
                            }
                        }
                        else
                        {
                            //LblSpecialityDetails.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                            ShowMessage_DOM("", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                            return false;
                        }
                    }
                }
            }
        }
        catch(Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

        return true;
    }

    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty(DdlSpeciality.SelectedValue))
            {
                //LblSpecialityDetails.Text = "Please Select Speciality for Downloading Documents based on Speciality.";
                ShowMessage_DOM("", "Please Select Speciality for Downloading Documents based on Speciality.", "", "");
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                return;
            }
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-LbDocumentDownload_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-LbDocumentDownload_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
            string buff = Filename.ToString();
            string path = fixedpath + buff;
            System.IO.FileInfo file = new System.IO.FileInfo(path);

            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-LinkDownload_Click Error -> " + ex.ToString());
        }
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        objSpecialityDetails = new HEM_Model();
        try
        {
            objSpecialityDetails.GetCurrentStatus(strRefId, strHid);

        }
        catch (Exception Ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + Ex.Message);
            appErr.Err_Log_Write("Stage3-GetCurrentStatus Error -> " + Ex.ToString());
        }
    }


    private string[] ValidateMedicalCareEstablishmentRegistrationDocs(FileUpload[] FileMedicalDoc, string[] ArrLabelNames, string Refno, string Hid)
    {
            int TotlalFiles;
            string[] ArrFileNames;
            string strFilename = string.Empty;
            string strFileId = "";
            string SaveLocationDir = "";
            int count = 0;
            string FileExt = "";

            TotlalFiles = FileMedicalDoc.Length;
            ArrFileNames = new string[TotlalFiles];
            foreach (FileUpload File in FileMedicalDoc)
            {
                strFileId = Refno + "_" + Hid + "_";
                SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                {
                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    strFileId = strFileId + strDate + "_" + ArrLabelNames[count];
                    strFilename = strFileId;
                    if (strFilename.Length > 200)
                    {
                        strFilename = strFilename.Substring(0, 196);
                        strFilename = strFilename + "...";
                    }
                    FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                    SaveLocationDir = SaveLocationDir + strFilename + FileExt;
                    File.SaveAs(SaveLocationDir);
                    ArrFileNames[count] = strFilename + FileExt;

                    strFilename = "";
                    strFileId = "";
                }
                else
                {
                    ArrFileNames[count] = "";
                }
                count++;
            }
            return ArrFileNames;
    }

    protected void BtnSpecialistInfo_Click(object sender, EventArgs e)
    {

        HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO = new HospEmpanelSpecialistsDetailBO();
        objSpecialityDetails = new HEM_Model();
        int SpecialistId = 0;

        string Specialistname = "";
        string strCurrentStatus = string.Empty;
        string ReffNo = string.Empty;
        string strHid = string.Empty;
        string flagdataview = "";
        DataTable dt = (DataTable)ViewState["SpecialistInfo"];
        string Flag = BtnSaveSpecialist.Text;
        Flag = BtnSaveSpecialist.Text.Replace("Add/", "");

        string[] ArrFileNames = new string[4];
        string[] ArrLabelNames = new string[4];
        FileUpload[] FileDoc = new FileUpload[1] { SpecialistCertificate };

        try
        {
            if (BtnSaveSpecialist.Text.Equals("Update Specialist Info"))
            {
                SpecialistId = Convert.ToInt32(GV_SpecialityList.SelectedDataKey.Values[0]);
            }
            ReffNo = Convert.ToString(ViewState["REFNO"]);
            strHid = Convert.ToString(ViewState["HID"]);

            if (validateBtnSpecialistInfo())
            {
                if (flagdataview == "")
                {
                    string cachkey = "EmpanelProviderStatus_" + ReffNo + "_" + strHid;
                    if (Cache[cachkey] == null)
                    {
                        GetCurrentStatus(ReffNo, strHid);
                    }

                    strCurrentStatus = (String)Cache[cachkey];
                    strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');

                    objEmpanelSpecialistsDetailBO.REFNO = Convert.ToString(ViewState["REFNO"]).Trim();
                    objEmpanelSpecialistsDetailBO.HID = ViewState["HID"].ToString();
                    objEmpanelSpecialistsDetailBO.SPECIALIST_ID = Convert.ToInt64(SpecialistId);
                    objEmpanelSpecialistsDetailBO.SPECIALITY = DdlSpeciality.SelectedItem.Value;
                    objEmpanelSpecialistsDetailBO.SPECIALIST_NAME = TxtSpecialistName.Text.Trim();
                    objEmpanelSpecialistsDetailBO.MOBILE_NO = TxtSpecialistMobile.Text.Trim().Replace("&nbsp;", "");
                    if (TxtSpecialistNoCases.Text.Length == 0)
                        objEmpanelSpecialistsDetailBO.NO_CASES_HANDLED = 0;
                    else
                        objEmpanelSpecialistsDetailBO.NO_CASES_HANDLED = Convert.ToDouble(TxtSpecialistNoCases.Text.Trim());

                    objEmpanelSpecialistsDetailBO.QUALIFICATION = TxtSpecialistQualification.Text.Trim();

                    objEmpanelSpecialistsDetailBO.REGISTRATION_NO = TxtSpecialistRegNo.Text.Trim().Replace("&nbsp;", "");
                    if (TxtSpecialistYears.Text.Length == 0)
                    {
                        objEmpanelSpecialistsDetailBO.EXPERIENCE = 0;
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.EXPERIENCE = Convert.ToInt32(TxtSpecialistYears.Text.Trim().ToString());
                    }
                    if (ViewState["HOSP_TYPE"].ToString().ToLower() == "medical college hospital")
                    {
                        objEmpanelSpecialistsDetailBO.CONTRACT_TYPE = DDlContractType.SelectedItem.Text;
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.CONTRACT_TYPE = "";
                    }
                    objEmpanelSpecialistsDetailBO.CREATED_BY = "";

                    ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "SpecialistCertificate";
                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(FileDoc, ArrLabelNames, ReffNo, strHid);
                    if (SpecialistCertificate.PostedFile != null && ArrFileNames[0].ToString().Length > 3)
                    {
                        objEmpanelSpecialistsDetailBO.SPECIALIST_CERTIFICATE = ArrFileNames[0].ToString();
                        LblSpecialistCertificate.Text = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.SPECIALIST_CERTIFICATE = LblSpecialistCertificate.Text;
                    }

                    objEmpanelSpecialistsDetailBO.SPECIALIST_REMARKS = txtSpecialistRemarks.Text.Trim();
                    objEmpanelSpecialistsDetailBO.SPECIALIST_OTHER_PRACTICING_HOSPITALS = txtSpecialistOtherPracticingHospitals.Text.Trim();

                    objEmpanelSpecialistsDetailBO.ICU = chkICU.Checked == true ? "1" : "0";

                    FileUpload[] fileApp = new FileUpload[5] { FileUpload1, FileUpload2, FileUpload3, FileUpload4, FileUpload5 };
                    string[] strArr = new string[5];
                    strArr[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "DOCUMENT1";
                    strArr[1] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "DOCUMENT2";
                    strArr[2] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "DOCUMENT3";
                    strArr[3] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "DOCUMENT4";
                    strArr[4] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "DOCUMENT5";

                    strArr = ValidateMedicalCareEstablishmentRegistrationDocs(fileApp, strArr, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                    if (FileUpload1.PostedFile.FileName.Length > 1)
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT1 = strArr[0].ToString();
                        lblFileUpload1.Text = strArr[0].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT1 = lblFileUpload1.Text;
                    }

                    if (FileUpload2.PostedFile.FileName.Length > 1)
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT2 = strArr[1].ToString();
                        lblFileUpload2.Text = strArr[1].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT2 = lblFileUpload2.Text;
                    }

                    if (FileUpload3.PostedFile.FileName.Length > 1)
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT3 = strArr[2].ToString();
                        lblFileUpload3.Text = strArr[2].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT3 = lblFileUpload3.Text;
                    }

                    if (FileUpload4.PostedFile.FileName.Length > 1)
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT4 = strArr[3].ToString();
                        lblFileUpload4.Text = strArr[3].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT4 = lblFileUpload4.Text;
                    }

                    if (FileUpload5.PostedFile.FileName.Length > 1)
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT5 = strArr[4].ToString();
                        lblFileUpload5.Text = strArr[4].ToString();
                    }
                    else
                    {
                        objEmpanelSpecialistsDetailBO.DOCUEMNT5 = lblFileUpload5.Text;
                    }

                    string remarks = "";
                    remarks = txtFileUpload1.Text.ToString().Trim();
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objEmpanelSpecialistsDetailBO.DOCUEMNT1_REMARKS = remarks;

                    remarks = "";
                    remarks = txtFileUpload2.Text.ToString().Trim();
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objEmpanelSpecialistsDetailBO.DOCUEMNT2_REMARKS = remarks;

                    remarks = "";
                    remarks = txtFileUpload3.Text.ToString().Trim();
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objEmpanelSpecialistsDetailBO.DOCUEMNT3_REMARKS = remarks;

                    remarks = "";
                    remarks = txtFileUpload4.Text.ToString().Trim();
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objEmpanelSpecialistsDetailBO.DOCUEMNT4_REMARKS = remarks;

                    remarks = "";
                    remarks = txtFileUpload5.Text.ToString().Trim();
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objEmpanelSpecialistsDetailBO.DOCUEMNT5_REMARKS = remarks;

                    //-----------------------------CRITERIA--------------------
                    DataTable dtCriteria = new DataTable();
                    List<CriteriaAndProcedure> lstCriteria = new List<CriteriaAndProcedure>();
                    foreach (GridViewRow row in GV_SpecialityCriteria.Rows)
                    {
                        RadioButtonList OptCriteria = ((RadioButtonList)row.FindControl("optCriteria"));
                        TextBox TxtRem = ((TextBox)row.FindControl("txtCriteriaNumber"));
                        CriteriaAndProcedure criteria = new CriteriaAndProcedure();
                        criteria.CriteriaId = GV_SpecialityCriteria.DataKeys[row.RowIndex].Value.ToString();
                        criteria.Available = OptCriteria.SelectedValue.ToString();
                        criteria.Remark = TxtRem.Text.Trim();
                        lstCriteria.Add(criteria);

                    }


                    //-----------------------------Procedure--------------------
                    DataTable dtProc = new DataTable();
                    List<CriteriaAndProcedure> lstProc = new List<CriteriaAndProcedure>();

                    foreach (GridViewRow row in GV_SpecialityProc.Rows)
                    {
                        CheckBox chkAvail = ((CheckBox)row.FindControl("checkProc"));
                        CriteriaAndProcedure proc = new CriteriaAndProcedure();
                        proc.CriteriaId = GV_SpecialityProc.DataKeys[row.RowIndex].Value.ToString();
                        if (chkAvail.Checked == true)
                            proc.Available = "Yes";
                        else
                            proc.Available = "No";
                        proc.Remark = " ";
                        lstProc.Add(proc);

                    }
                    //-----------------------------Unit--------------------
                    DataTable dtUnit = new DataTable();
                    List<UnitsAndIcu> lstUnits = new List<UnitsAndIcu>();

                    foreach (GridViewRow row in GridView1.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit1";
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.RegNo = TxtRegNo.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit1" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }
                            lstUnits.Add(units);
                        }
                    }

                    foreach (GridViewRow row in GridView2.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit2";
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.RegNo = TxtRegNo.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;
                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit2" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }
                            lstUnits.Add(units);
                        }
                    }

                    foreach (GridViewRow row in GridView3.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit3";
                            units.RegNo = TxtRegNo.Text;
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit3" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }
                            lstUnits.Add(units);
                        }
                    }

                    foreach (GridViewRow row in GridView4.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit4";
                            units.RegNo = TxtRegNo.Text;
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit4" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }
                            lstUnits.Add(units);
                        }
                    }


                    foreach (GridViewRow row in GridView5.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit5";
                            units.RegNo = TxtRegNo.Text;
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit5" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }
                            lstUnits.Add(units);
                        }
                    }

                    foreach (GridViewRow row in GridView6.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit6";
                            units.RegNo = TxtRegNo.Text;
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit6" + "_" + (row.RowIndex + 1);
                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };

                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }

                            lstUnits.Add(units);
                        }
                    }

                    foreach (GridViewRow row in GridView7.Rows)
                    {
                        DropDownList txtDesg = ((DropDownList)row.FindControl("ddlDesignation"));
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu units = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            units.Unit = "Unit7";
                            units.RegNo = TxtRegNo.Text;
                            units.Designation = txtDesg.SelectedValue;
                            units.Name = TxtName.Text;
                            units.Qualification = TxtQuali.Text;
                            units.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "Unit7" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                units.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                units.Document = lblfile.Text;
                            }

                            lstUnits.Add(units);
                        }
                    }
                    //-----------------------------ICU--------------------
                    DataTable dtICU = new DataTable();
                    List<UnitsAndIcu> lstICU = new List<UnitsAndIcu>();

                    foreach (GridViewRow row in GV_ICU1.Rows)
                    {
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                        UnitsAndIcu icu = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            icu.Unit = "ICU";
                            icu.Designation = "ICU - Intensivist";
                            icu.Name = TxtName.Text;
                            icu.RegNo = TxtRegNo.Text;
                            icu.Qualification = TxtQuali.Text;
                            icu.Other_practicing_hospitals = TxtOtherHosp.Text;
                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "ICUIntensivist" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                icu.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                icu.Document = lblfile.Text;
                            }
                            lstICU.Add(icu);
                        }
                    }

                    foreach (GridViewRow row in GV_ICU2.Rows)
                    {
                        TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                        TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                        TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                        TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                        UnitsAndIcu icu = new UnitsAndIcu();
                        if (TxtName.Text.Trim().Length > 0)
                        {
                            icu.Unit = "ICU";
                            icu.Designation = "ICU - Staff";
                            icu.Name = TxtName.Text;
                            icu.RegNo = TxtRegNo.Text;
                            icu.Qualification = TxtQuali.Text;
                            icu.Other_practicing_hospitals = TxtOtherHosp.Text;

                            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                            FileUpload[] files = new FileUpload[1] { file };
                            ArrLabelNames[0] = DdlSpeciality.SelectedItem.Text.Trim().Replace(" ", "_") + "_" + "ICUStaff" + "_" + (row.RowIndex + 1);
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]).Trim(), Convert.ToString(ViewState["HID"]).Trim());
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                icu.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                icu.Document = lblfile.Text;
                            }
                            lstICU.Add(icu);
                        }
                    }

                    /////////////////////////////////////
                    HospitalSpecialistInfo hospitalSpecialistInfo = new HospitalSpecialistInfo();
                    hospitalSpecialistInfo.lstCriteria = lstCriteria;
                    hospitalSpecialistInfo.lstProc = lstProc;
                    hospitalSpecialistInfo.lstUnits = lstUnits;
                    hospitalSpecialistInfo.lstICU = lstICU;
                    hospitalSpecialistInfo.hospEmpanelSpecialistsDetailBO = objEmpanelSpecialistsDetailBO;
                    hospitalSpecialistInfo.HidFlag = Flag;

                    string empanelmentcachkey = "EmpanelData_" + ReffNo + "_" + strHid;
                    string approverstatus = string.Empty;
                    string verifierstatus = string.Empty;
                    string validatorstatus = string.Empty;
                    if (HttpRuntime.Cache[empanelmentcachkey] != null)
                    {
                        dynamic cachedData = HttpRuntime.Cache[empanelmentcachkey];

                        if (cachedData != null)
                        {
                            var columnValues = cachedData.GetType().GetProperty("columnValues").GetValue(cachedData, null);

                            List<Dictionary<string, string>> columnValuesList = columnValues as List<Dictionary<string, string>>;

                            if (columnValuesList != null)
                            {
                                foreach (var rowValues in columnValuesList)
                                {
                                    approverstatus = rowValues["APPROVE_STATUS"];
                                    verifierstatus = rowValues["VERIFIER_STATUS"];
                                    validatorstatus = rowValues["VALIDATOR_STATUS"];
                                }
                            }
                        }

                    }

                    if (strCurrentStatus.Equals("NEED MORE INFO") || strCurrentStatus.Equals("DENIED") || (strCurrentStatus.Equals("APPROVED") && approverstatus.Equals("APPROVED") && verifierstatus.Equals("VERIFIED")) || (validatorstatus.Equals("VALIDATED") || string.IsNullOrEmpty(validatorstatus)))
                    {
                        if (!strCurrentStatus.Equals("DRAFT"))
                        {
                            DataTable dtTableMed = new DataTable();
                            DataTable dtTableFunct = new DataTable();
                            DataTable dtTableSpec = new DataTable();
                            DataTable dtCategories = new DataTable();
                            DataTable dtCritical = new DataTable();
                            DataTable dtEquipment = new DataTable();
                            DataTable dtTablePast = new DataTable();
                            DataTable dtSpecialists = new DataTable();
                            DataTable dtOtStaff = new DataTable();
                            NewHistoryDetails newHistoryDetails = new NewHistoryDetails();
                            newHistoryDetails.specialistInfo = hospitalSpecialistInfo;
                            objSpecialityDetails.InsertUpdateHospitalSpecialistInfo(hospitalSpecialistInfo);
                            hidSecDetail.Value = Convert.ToString(ViewState["REFNO"]).Trim();
                            //LblSpecialityDetails.Text = "Specialist Info Have " + BtnSaveSpecialist.Text.Remove(BtnSaveSpecialist.Text.Length - 16, 16) + "d For :" + DdlSpeciality.SelectedItem.Text;
                            ShowMessage_DOM("Specialist Info Have " + BtnSaveSpecialist.Text.Remove(BtnSaveSpecialist.Text.Length - 16, 16) + "d For :" + DdlSpeciality.SelectedItem.Text, "", "", "");
                            //divmessage.Attributes.Add("class", "alert alert-success fade_alert in");
                            ClearSpecialistInfoFields();
                            FillEmpSpecialistInfoGrid(objEmpanelSpecialistsDetailBO.REFNO, objEmpanelSpecialistsDetailBO.HID.ToString());
                            BtnSaveSpecialist.Text = "Add/Save Specialist Info";
                            // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=4") + "'; </script>");

                            string url = "Stage1.aspx?refno=" + objEmpanelSpecialistsDetailBO.REFNO + "&HID=" + objEmpanelSpecialistsDetailBO.HID;
                            string encryptedUrl = QueryStringModule.Encrypt(url);
                            encryptedUrl = encryptedUrl + "&page=4";
                            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                        }
                        else
                        {
                            objSpecialityDetails.InsertUpdateHospitalSpecialistInfo(hospitalSpecialistInfo);
                            hidSecDetail.Value = Convert.ToString(ViewState["REFNO"]).Trim();
                           //LblSpecialityDetails.Text = "Specialist Info Have " + BtnSaveSpecialist.Text.Remove(BtnSaveSpecialist.Text.Length - 16, 16) + "d For :" + DdlSpeciality.SelectedItem.Text;
                            ShowMessage_DOM("Specialist Info Have " + BtnSaveSpecialist.Text.Remove(BtnSaveSpecialist.Text.Length - 16, 16) + "d For :" + DdlSpeciality.SelectedItem.Text, "", "", "");
                            //divmessage.Attributes.Add("class", "alert alert-success fade_alert in");
                            ClearSpecialistInfoFields();
                            FillEmpSpecialistInfoGrid(objEmpanelSpecialistsDetailBO.REFNO, objEmpanelSpecialistsDetailBO.HID.ToString());
                            BtnSaveSpecialist.Text = "Add/Save Specialist Info";

                        }
                    }
                }
                else
                {
                    TxtSpecialistMobile.Text = "";
                    TxtSpecialistMobile.Focus();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Related Empanelment Specialist:" + TxtSpecialistName.Text + " is  Already Exist.');", true);
                   // LblSpecialityDetails.Text = "Related Empanelment Specialist:" + TxtSpecialistName.Text + " is  Already Exist.";
                    ShowMessage_DOM("Related Empanelment Specialist:" + TxtSpecialistName.Text + " is  Already Exist.", "", "", "");
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
                }
            }
        }
        catch (HttpException ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-BtnSpecialistInfo_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-BtnSpecialistInfo_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        try
        {
            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=2") + "'; </script>");

        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&HID=" + ViewState["HID"] + "&page=2") + "'; </script>");
    }

    private void ConfigureGridColumns()
    {
        bool isMedicalCollege = Hosp_Type == "Medical College Hospital";

        int[] columnsToHide = new int[] {
        0, // SPECIALIST_NAME
        2, // QUALIFICATION
        3, // REGISTRATION_NO
        4, // EXPERIENCE
        5, // CONTRACT_TYPE
        6, // NO_CASES_HANDLED
        7, // MOBILE_NO
        8, // SPECIALIST_CERTIFICATE
        9, // SPECIALIST_REMARKS
        10 // SPECIALIST_OTHER_PRACTICING_HOSPITALS
    };

        foreach (int colIndex in columnsToHide)
        {
            GV_SpecialityList.Columns[colIndex].Visible = isMedicalCollege;
        }
    }

    private void BindGridViewData()
    {
        try
        {
            try
            {
                objSpecialityDetails = new HEM_Model();
                DataSet ds = objSpecialityDetails.GetSpecialityData(Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables.Contains("Table3") && ds.Tables["Table3"].Rows.Count > 0)
                    {
                        DataTable dtdoc = ds.Tables["Table3"];
                        if (dtdoc.Rows.Count > 0)
                        {
                            List<string> docNames1 = new List<string>();
                            List<string> docRemarks1 = new List<string>();

                            List<string> docNames2 = new List<string>();
                            List<string> docRemarks2 = new List<string>();

                            List<string> docNames3 = new List<string>();
                            List<string> docRemarks3 = new List<string>();

                            List<string> docNames4 = new List<string>();
                            List<string> docRemarks4 = new List<string>();

                            List<string> docNames5 = new List<string>();
                            List<string> docRemarks5 = new List<string>();

                            foreach (DataRow rr in dtdoc.Rows)
                            {
                                string val;

                                val = rr["DOCUEMNT1"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docNames1.Add(val);

                                val = rr["DOCUEMNT1_REMARKS"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docRemarks1.Add(val);

                                val = rr["DOCUEMNT2"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docNames2.Add(val);

                                val = rr["DOCUEMNT2_REMARKS"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docRemarks2.Add(val);

                                val = rr["DOCUEMNT3"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docNames3.Add(val);

                                val = rr["DOCUEMNT3_REMARKS"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docRemarks3.Add(val);

                                val = rr["DOCUEMNT4"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docNames4.Add(val);

                                val = rr["DOCUEMNT4_REMARKS"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docRemarks4.Add(val);

                                val = rr["DOCUEMNT5"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docNames5.Add(val);

                                val = rr["DOCUEMNT5_REMARKS"].ToString().Trim();
                                if (!string.IsNullOrEmpty(val)) docRemarks5.Add(val);
                            }

                            lblFileUpload1.Text = string.Join(",<br/>", docNames1);
                            txtFileUpload1.Text = string.Join(", ", docRemarks1);

                            lblFileUpload2.Text = string.Join(",<br/> ", docNames2);
                            txtFileUpload2.Text = string.Join(", ", docRemarks2);

                            lblFileUpload3.Text = string.Join(",<br/> ", docNames3);
                            txtFileUpload3.Text = string.Join(", ", docRemarks3);

                            lblFileUpload4.Text = string.Join(",<br/> ", docNames4);
                            txtFileUpload4.Text = string.Join(", ", docRemarks4);

                            lblFileUpload5.Text = string.Join(",<br/> ", docNames5);
                            txtFileUpload5.Text = string.Join(", ", docRemarks5);
                        }
                    }
                    if (ds.Tables.Contains("Table0"))
                    {
                        GV_SpecialityCriteria.DataSource = ds.Tables["Table0"];
                        GV_SpecialityCriteria.DataBind();
                    }

                    if (ds.Tables.Contains("Table1"))
                    {
                        GV_SpecialityProc.DataSource = ds.Tables["Table1"];
                        GV_SpecialityProc.DataBind();
                    }

                    if (ds.Tables.Contains("Table2"))
                    {
                        DataTable dt = ds.Tables["Table2"];

                        if (dt.Rows.Count > 0)
                        {
                            // Unit1
                            var rowsUnit1 = dt.Select("UNIT = 'Unit1'");
                            if (rowsUnit1.Length > 0)
                            {
                                GridView1.DataSource = rowsUnit1.CopyToDataTable();
                                GridView1.DataBind();
                            }

                            // Unit2
                            var rowsUnit2 = dt.Select("UNIT = 'Unit2'");
                            if (rowsUnit2.Length > 0)
                            {
                                GridView2.DataSource = rowsUnit2.CopyToDataTable();
                                GridView2.DataBind();
                            }

                            // Unit3
                            var rowsUnit3 = dt.Select("UNIT = 'Unit3'");
                            if (rowsUnit3.Length > 0)
                            {
                                GridView3.DataSource = rowsUnit3.CopyToDataTable();
                                GridView3.DataBind();
                            }

                            // Unit4
                            var rowsUnit4 = dt.Select("UNIT = 'Unit4'");
                            if (rowsUnit4.Length > 0)
                            {
                                GridView4.DataSource = rowsUnit4.CopyToDataTable();
                                GridView4.DataBind();
                            }

                            // Unit5
                            var rowsUnit5 = dt.Select("UNIT = 'Unit5'");
                            if (rowsUnit5.Length > 0)
                            {
                                GridView5.DataSource = rowsUnit5.CopyToDataTable();
                                GridView5.DataBind();
                            }

                            // Unit6
                            var rowsUnit6 = dt.Select("UNIT = 'Unit6'");
                            if (rowsUnit6.Length > 0)
                            {
                                GridView6.DataSource = rowsUnit6.CopyToDataTable();
                                GridView6.DataBind();
                            }

                            // Unit7
                            var rowsUnit7 = dt.Select("UNIT = 'Unit7'");
                            if (rowsUnit7.Length > 0)
                            {
                                GridView7.DataSource = rowsUnit7.CopyToDataTable();
                                GridView7.DataBind();
                            }

                        }
                    }

                    if (ds.Tables.Contains("Table4"))
                    {
                        DataTable dt = ds.Tables["Table4"];
                        if (dt.Rows.Count > 0)
                        {
                            // ICU1
                            var rowsUnit1 = dt.Select("DESIGNATION = 'ICU - Intensivist'");
                            if (rowsUnit1.Length > 0)
                            {
                                GV_ICU1.DataSource = rowsUnit1.CopyToDataTable();
                                GV_ICU1.DataBind();
                            }

                            // ICU2
                            var rowsUnit2 = dt.Select("DESIGNATION = 'ICU - Staff'");
                            if (rowsUnit2.Length > 0)
                            {
                                GV_ICU2.DataSource = rowsUnit2.CopyToDataTable();
                                GV_ICU2.DataBind();
                            }
                        }
                    }
                }
            }
            finally
            {

            }
        }
        catch (HttpException ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage3-BindGridViewData Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-BindGridViewData Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade_alert in");
        }
        finally
        {
            if (objSpecialityDetails != null) objSpecialityDetails = null;
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

            GridView grid = (GridView)sender;
            if (!string.IsNullOrEmpty(status) || !status.Equals("DRAFT", StringComparison.OrdinalIgnoreCase))
            {
                if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[7].Visible = false;
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlDesignation = (DropDownList)e.Row.FindControl("ddlDesignation");
                if (ddlDesignation != null)
                {
                    DataRowView drv = e.Row.DataItem as DataRowView;
                    if (drv != null && drv.DataView.Table.Columns.Contains("DESIGNATION_NAME"))
                    {
                        object savedValue = drv["DESIGNATION_NAME"];
                        if (savedValue != null)
                        {
                            string savedValueStr = savedValue.ToString();
                            ListItem item = ddlDesignation.Items.FindByValue(savedValueStr);

                            if (item != null)
                            {
                                ddlDesignation.SelectedValue = savedValueStr;
                            }
                            else
                            {
                                ddlDesignation.Items.Add(new ListItem(savedValueStr, savedValueStr));
                                ddlDesignation.SelectedValue = savedValueStr;
                            }
                        }
                    }
                }

                TextBox txtName = (TextBox)e.Row.FindControl("txtName");
                if (txtName != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column2");
                    txtName.Text = data != null ? data.ToString() : "";
                    txtName.ReadOnly = false;
                    txtName.Enabled = true;
                }

                TextBox txtRegNo = (TextBox)e.Row.FindControl("txtRegNo");
                if (txtRegNo != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column3");
                    txtRegNo.Text = data != null ? data.ToString() : "";
                    txtRegNo.ReadOnly = false;
                    txtRegNo.Enabled = true;
                }

                TextBox txtQualification = (TextBox)e.Row.FindControl("txtQualification");
                if (txtQualification != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column4");
                    txtQualification.Text = data != null ? data.ToString() : "";
                    txtQualification.ReadOnly = false;
                    txtQualification.Enabled = true;
                }

                TextBox txtOtherHosp = (TextBox)e.Row.FindControl("txtOtherHosp");
                if (txtOtherHosp != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column5");
                    txtOtherHosp.Text = data != null ? data.ToString() : "";
                    txtOtherHosp.ReadOnly = false;
                    txtOtherHosp.Enabled = true;
                }

                FileUpload fbDocument1 = (FileUpload)e.Row.FindControl("fbDocument1");
                if (fbDocument1 != null)
                {
                    fbDocument1.Enabled = false;
                }

                LinkButton lblDocument1 = (LinkButton)e.Row.FindControl("lblDocument1");
                if (lblDocument1 != null)
                {
                    object docName = DataBinder.Eval(e.Row.DataItem, "Column6");
                    string docText = docName != null ? docName.ToString() : "";
                    lblDocument1.Text = docText;
                    lblDocument1.CommandArgument = docText;
                    if (docText != "" || docText != null)
                    {
                        fbDocument1.Enabled = true;
                    }
                }

            }

            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Button btnAdd0 = (Button)e.Row.FindControl("ButtonAdd");
                    if (btnAdd0 != null)
                    {
                        btnAdd0.Visible = false;
                    }
                }
            }

            if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
            {
                ControlHelper.DisableGridViewControls(grid);
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableGridViewControls(grid);
            }
        }
        catch(Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GridView1_RowDataBound Error -> " + ex.ToString());
        }
    }
    protected void GV_ICU1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {

            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

            GridView grid = (GridView)sender;
            if (!string.IsNullOrEmpty(status) || !status.Equals("DRAFT", StringComparison.OrdinalIgnoreCase))
            {
                if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[6].Visible = false;
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox txtName = (TextBox)e.Row.FindControl("txtName");
                if (txtName != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column1");
                    txtName.Text = data != null ? data.ToString() : "";
                    txtName.ReadOnly = false;
                }

                TextBox txtRegNo = (TextBox)e.Row.FindControl("txtRegNo");
                if (txtRegNo != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column2");
                    txtRegNo.Text = data != null ? data.ToString() : "";
                    txtRegNo.ReadOnly = false;
                }

                TextBox txtQualification = (TextBox)e.Row.FindControl("txtQualification");
                if (txtQualification != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column3");
                    txtQualification.Text = data != null ? data.ToString() : "";
                    txtQualification.ReadOnly = false;
                }

                TextBox txtOtherHosp = (TextBox)e.Row.FindControl("txtOtherHosp");
                if (txtOtherHosp != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column4");
                    txtOtherHosp.Text = data != null ? data.ToString() : "";
                    txtOtherHosp.ReadOnly = false;
                }

                FileUpload fbDocument1 = (FileUpload)e.Row.FindControl("fbDocument1");
                if (fbDocument1 != null)
                {
                    fbDocument1.Enabled = false;
                }

                LinkButton lblDocument1 = (LinkButton)e.Row.FindControl("lblDocument1");
                if (lblDocument1 != null)
                {
                    object docName = DataBinder.Eval(e.Row.DataItem, "Column5");
                    string docText = docName != null ? docName.ToString() : "";
                    lblDocument1.Text = docText;
                    lblDocument1.CommandArgument = docText;
                    if (docText != "" || docText != null)
                    {
                        fbDocument1.Enabled = true;
                    }
                }
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Button btnAdd = (Button)e.Row.FindControl("ButtonAdd");
                    if (btnAdd != null)
                    {
                        btnAdd.Visible = false;
                    }
                }
            }
            if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
            {
                ControlHelper.DisableGridViewControls(grid);
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableGridViewControls(grid);
            }
        }
        catch(Exception ex)
        {
           // LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_ICU1_RowDataBound Error -> " + ex.ToString());
        }
    }

    protected void GV_ICU2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {


            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;

            GridView grid = (GridView)sender;
            if (!string.IsNullOrEmpty(status) || !status.Equals("DRAFT", StringComparison.OrdinalIgnoreCase))
            {
                if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.Footer)
                {
                    e.Row.Cells[0].Visible = false;
                    e.Row.Cells[6].Visible = false;
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox txtName = (TextBox)e.Row.FindControl("txtName");
                if (txtName != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column1");
                    txtName.Text = data != null ? data.ToString() : "";
                    txtName.ReadOnly = false;
                }

                TextBox txtRegNo = (TextBox)e.Row.FindControl("txtRegNo");
                if (txtRegNo != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column2");
                    txtRegNo.Text = data != null ? data.ToString() : "";
                    txtRegNo.ReadOnly = false;
                }

                TextBox txtQualification = (TextBox)e.Row.FindControl("txtQualification");
                if (txtQualification != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column3");
                    txtQualification.Text = data != null ? data.ToString() : "";
                    txtQualification.ReadOnly = false;
                }

                TextBox txtOtherHosp = (TextBox)e.Row.FindControl("txtOtherHosp");
                if (txtOtherHosp != null)
                {
                    object data = DataBinder.Eval(e.Row.DataItem, "Column4");
                    txtOtherHosp.Text = data != null ? data.ToString() : "";
                    txtOtherHosp.ReadOnly = false;
                }

                FileUpload fbDocument1 = (FileUpload)e.Row.FindControl("fbDocument1");
                if (fbDocument1 != null)
                {
                    fbDocument1.Enabled = false;
                }

                LinkButton lblDocument1 = (LinkButton)e.Row.FindControl("lblDocument1");
                if (lblDocument1 != null)
                {
                    object docName = DataBinder.Eval(e.Row.DataItem, "Column5");
                    string docText = docName != null ? docName.ToString() : "";
                    lblDocument1.Text = docText;
                    lblDocument1.CommandArgument = docText;
                    if (docText != "" || docText != null)
                    {
                        fbDocument1.Enabled = true;
                    }
                }
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    Button btnAdd1 = (Button)e.Row.FindControl("ButtonAdd");
                    if (btnAdd1 != null)
                    {
                        btnAdd1.Visible = false;
                    }
                }
            }
            if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
            {
                ControlHelper.DisableGridViewControls(grid);
            }
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableGridViewControls(grid);
            }
        }
        catch (Exception ex)
        {
            //LblSpecialityDetails.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage3-GV_ICU2_RowDataBound Error -> " + ex.ToString());
        }
    }
}

