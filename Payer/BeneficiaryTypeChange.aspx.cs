using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Text;
using System.Net;
using System.IO;
using System.Collections.Generic;
using System.Threading;
//using System.Data.OleDb;

using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using Newtonsoft.Json;
using System.Xml;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Web.Script.Serialization;
using System.Data.SqlClient;
public partial class Payer_BeneficiaryTypeChange : BasePage
{
    #region PRIVATE FIELDS
    //MIZORAM - START
    string strTranType = string.Empty;
    string strBindMode = string.Empty;
    BIS_MemberRegistrationDetails objCommon_Member = new BIS_MemberRegistrationDetails();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    string uploadFolder = ConfigurationManager.AppSettings["MemberPhotoUploadPath"];

    //private Dictionary<string, MemberAttachmentDetails> _attachmentTable = new Dictionary<string, MemberAttachmentDetails>();
    private Dictionary<string, MemberAttachmentDetails> _attachmentTable
    {
        get
        {
            // Check if the dictionary exists in Session, if not, create a new one
            if (Session["MemberAttachment"] == null)
            {
                Session["MemberAttachment"] = new Dictionary<string, MemberAttachmentDetails>();
            }
            return (Dictionary<string, MemberAttachmentDetails>)Session["MemberAttachment"];
        }
        set
        {
            // Set the dictionary in Session
            Session["MemberAttachment"] = value;
        }
    }
    //MIZORAM - END


    int w0 = 125;
    HelperBAL objHelperBAL = null;
    MemberBAL objMembBAL = null;
    //ZoneBAL objZoneBAL = null;
    //MasterVillageBAL objVillageBAL = null;
    //EntityMemberDistrictBAL objDistrictBAL = null;
    //NewEntityBAL objEntityBAL = null;
    //PolicyBAL objPolicyBAL = null;
    //PayerBranchBAL objBranchBAL = null;
    //PayerNewAgentBAL objAgentBAL = null;
    //CorporateNewBAL objCorporateNewBAL = null;
    //entityMemberTalukBAL objTalukBAL = new entityMemberTalukBAL();
    //BoardBAL objBoardBAL = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    //UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    private void EnableDisableControls()
    {
        try
        {
            Div_MemberSearch.Visible = false;
            Div_MemberVerify.Visible = true;
            Rbl_RationCardHolder.Enabled = false;
            if (Session["BISLoginType"].ToString() == "B")
            {
                //Vignesh -- {Implement Logic} Gov / Muster/ Contributory Login
                string strUserID = Session["userid"].ToString(); //942710
                DataTable DtResponse = new DataTable();
                string strResponse = objModel_Member.BIS_FetchBeneficiaryCategoryType(strUserID, out DtResponse);
                if (strResponse.ToLower() == "success")
                {
                    if (DtResponse.Rows.Count > 0)
                    {
                        if (DtResponse.Rows[0][0].ToString() == "2")
                        {
                            Ddl_Category.Enabled = false;
                            Ddl_Category.ClearSelection();
                            Ddl_Category.Items.FindByValue("2").Selected = true;
                            Div_BIS2_Enroll.Visible = true;
                        }
                        else if (DtResponse.Rows[0][0].ToString() == "3")
                        {
                            Ddl_Category.Enabled = false;
                            Ddl_Category.ClearSelection();
                            Ddl_Category.Items.FindByValue("3").Selected = true;
                            Div_BIS3_Enroll.Visible = true;
                        }
                        else if (DtResponse.Rows[0][0].ToString() == "5")
                        {
                            Ddl_Category.Enabled = false;
                            Ddl_Category.ClearSelection();
                            Ddl_Category.Items.FindByValue("5").Selected = true;
                            Div_BIS5_Enroll.Visible = true;
                        }
                    }
                }
                else
                {
                    if (Ddl_Category.Items.FindByValue("5") != null)
                    {
                        Ddl_Category.Enabled = false;
                        Ddl_Category.ClearSelection();
                        Ddl_Category.Items.FindByValue("5").Selected = true;
                        Div_BIS5_Enroll.Visible = true;
                    }
                }
                //Rbl_Type.Visible = false;
                //Lbl_Type.Visible = false;
                //Tbl_Type.Visible = false;
            }
            else if (Session["BISLoginType"].ToString() == "O")
            {
                //SHA DEO Logic
                if (Session["userRole"].ToString().Trim() == "SHA DEO")
                {
                    //Lbl_Type.Visible = false;
                    //Rbl_Type.Visible = false;
                    //Tbl_Type.Visible = false;
                    Ddl_Category.ClearSelection();
                    Ddl_Category.Items.FindByValue("1").Enabled = false;
                    Ddl_Category.Items.FindByValue("2").Enabled = false;
                    Ddl_Category.Items.FindByValue("3").Enabled = false;
                    Ddl_Category.Items.FindByValue("4").Enabled = false;
                    //Ddl_Category.Items.FindByValue("5").Enabled = true;
                    Ddl_Category.Items.FindByValue("6").Enabled = false;
                    //Ddl_Category.Items.FindByValue("7").Enabled = true;
                    //Ddl_Category.Enabled = false;
                    //Div_BIS5_Enroll.Visible = true;
                    //Div_OfflineEnrollID.Visible = true;

                }
                else
                {
                    //Rbl_Type.Visible = true;
                    //Lbl_Type.Visible = true;
                    //Tbl_Type.Visible = true;
                    Ddl_Category.ClearSelection();
                    //Ddl_Category.Items.FindByValue("1").Enabled = true;
                    //Ddl_Category.Items.FindByValue("2").Enabled = true;
                    //Ddl_Category.Items.FindByValue("3").Enabled = true;
                    //Ddl_Category.Items.FindByValue("4").Enabled = true;
                    //Ddl_Category.Items.FindByValue("5").Enabled = true;
                    //Ddl_Category.Items.FindByValue("6").Enabled = true;
                    //Ddl_Category.Items.FindByValue("7").Enabled = true;
                    //Ddl_Category.Enabled = false;
                    //Div_BIS5_Enroll.Visible = true;
                    //Div_OfflineEnrollID.Visible = true;
                    //Div_MemberSearch.Visible = true;
                }
                Upl_Member.Update();
            }
            // Div_MemberSearch.Visible = true;
        }
        catch (Exception Ex)
        {

        }
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "BIS_CATEGORY" });
            //objinput.Add(new InputData { Category = "BIS_SOURCETYPE" });
            objinput.Add(new InputData { Category = "FAMILY_TYPE" });
            //objinput.Add(new InputData { Category = "DISTRICT" });
            //objinput.Add(new InputData { Category = "BLOCK" });
            //objinput.Add(new InputData { Category = "VILLAGE" });
            objinput.Add(new InputData { Category = "GENDER" });
            objinput.Add(new InputData { Category = "RELATION_TYPE" });
            objinput.Add(new InputData { Category = "BIS_SEARCHBY" });

            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
            // Bind Category DropDownList
            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();
            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
            Ddl_VCategory.SelectedValue = "";
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("2"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("3"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("4"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("5"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("6"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("7"));

            // Bind Category DropDownList
            Ddl_Category.DataSource = objTwoFields.Where(c => c.Type == "BIS_CATEGORY").ToList();
            Ddl_Category.DataTextField = "Text";
            Ddl_Category.DataValueField = "Value";
            Ddl_Category.DataBind();
            Ddl_Category.Items.Insert(0, new ListItem("Select", ""));
            Ddl_Category.SelectedValue = "";

            // Bind Source Type DropDownList
            //Ddl_SourceType.DataSource = objTwoFields.Where(c => c.Type == "BIS_SOURCETYPE").ToList();
            //Ddl_SourceType.DataTextField = "Text";
            //Ddl_SourceType.DataValueField = "Value";
            //Ddl_SourceType.DataBind();

            // Bind Ration Card Type DropDownList
            Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "FAMILY_TYPE").ToList();
            Ddl_RationCardType.DataTextField = "Text";
            Ddl_RationCardType.DataValueField = "Value";
            Ddl_RationCardType.DataBind();


            // Commented By Vignesh - Logic Changed As per LGD Api logic change.

            /*
            // Bind District DropDownList
            try
            {
                DataTable Dt_LGD_Districts = new DataTable();
                objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
                if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
                {
                    ViewState["BIS_DISTRICT"] = Dt_LGD_Districts;
                    var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
                                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    DdlDistrict.DataSource = filteredDataTable;
                    DdlDistrict.DataTextField = "districtNameEnglish";
                    DdlDistrict.DataValueField = "districtCode";
                    DdlDistrict.DataBind();
                    DdlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlDistrict.SelectedValue = "0";

                    //Ddl_vDistrict.DataSource = filteredDataTable;
                    //Ddl_vDistrict.DataTextField = "districtNameEnglish";
                    //Ddl_vDistrict.DataValueField = "districtCode";
                    //Ddl_vDistrict.DataBind();
                    //Ddl_vDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    //Ddl_vDistrict.SelectedValue = "0";
                }
                else
                {
                    DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                    DdlDistrict.DataTextField = "Text";
                    DdlDistrict.DataValueField = "Value";
                    DdlDistrict.DataBind();
                    //Ddl_vDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                    //Ddl_vDistrict.DataTextField = "Text";
                    //Ddl_vDistrict.DataValueField = "Value";
                    //Ddl_vDistrict.DataBind();
                }
            }
            catch (Exception Ex)
            {
                DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                DdlDistrict.DataTextField = "Text";
                DdlDistrict.DataValueField = "Value";
                DdlDistrict.DataBind();
                //Ddl_vDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
                //Ddl_vDistrict.DataTextField = "Text";
                //Ddl_vDistrict.DataValueField = "Value";
                //Ddl_vDistrict.DataBind();
            }
            // Bind SubDistrict DropDownList
            try
            {
                DataTable Dt_LGD_SubDistricts = new DataTable();
                objModel_Common.Common_FetchAllSubDistricts(15, out Dt_LGD_SubDistricts);
                if (Dt_LGD_SubDistricts != null && Dt_LGD_SubDistricts.Rows.Count > 0)
                {
                    ViewState["BIS_SUBDISTRICT"] = Dt_LGD_SubDistricts;
                    var filteredRows = from row in Dt_LGD_SubDistricts.AsEnumerable()
                                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    DdlSubDistrict.DataSource = filteredDataTable;
                    DdlSubDistrict.DataTextField = "subdistrictNameEnglish";
                    DdlSubDistrict.DataValueField = "subdistrictCode";
                    DdlSubDistrict.DataBind();
                    DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlSubDistrict.SelectedValue = "0";

                    //Ddl_vSubDistrict.DataSource = filteredDataTable;
                    //Ddl_vSubDistrict.DataTextField = "subdistrictNameEnglish";
                    //Ddl_vSubDistrict.DataValueField = "subdistrictCode";
                    //Ddl_vSubDistrict.DataBind();
                    //Ddl_vSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    //Ddl_vSubDistrict.SelectedValue = "0";
                }
                else
                {
                }
            }
            catch (Exception Ex)
            {
            }
            // Bind Block/Taluk DropDownList
            try
            {
                DataTable Dt_LGD_Blocks = new DataTable();
                objModel_Common.Common_FetchAllBlocks(15, out Dt_LGD_Blocks);
                if (Dt_LGD_Blocks != null && Dt_LGD_Blocks.Rows.Count > 0)
                {
                    ViewState["BIS_BLOCKS"] = Dt_LGD_Blocks;
                    var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
                                       where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
                                       group row by new
                                       {
                                           BlockNameEnglish = row.Field<string>("blockNameEnglish"),
                                           BlockCode = row.Field<string>("blockCode")
                                       } into grouped
                                       select grouped.First();
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    DdlBlock.DataSource = filteredDataTable;
                    DdlBlock.DataTextField = "blockNameEnglish";
                    DdlBlock.DataValueField = "blockCode";
                    DdlBlock.DataBind();
                    DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
                    DdlBlock.SelectedValue = "0";

                    //Ddl_vBlock.DataSource = filteredDataTable;
                    //Ddl_vBlock.DataTextField = "blockNameEnglish";
                    //Ddl_vBlock.DataValueField = "blockCode";
                    //Ddl_vBlock.DataBind();
                    //Ddl_vBlock.Items.Insert(0, new ListItem("Select", "0"));
                    //Ddl_vBlock.SelectedValue = "0";

                }
                else
                {
                    DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
                    DdlBlock.DataTextField = "Text";
                    DdlBlock.DataValueField = "Value";
                    DdlBlock.DataBind();
                    //Ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
                    //Ddl_vBlock.DataTextField = "Text";
                    //Ddl_vBlock.DataValueField = "Value";
                    //Ddl_vBlock.DataBind();
                }
            }
            catch (Exception Ex)
            {
                DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
                DdlBlock.DataTextField = "Text";
                DdlBlock.DataValueField = "Value";
                DdlBlock.DataBind();
                //Ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
                //Ddl_vBlock.DataTextField = "Text";
                //Ddl_vBlock.DataValueField = "Value";
                //Ddl_vBlock.DataBind();
            }
            // Bind Village DropDownList
            try
            {
                DataTable Dt_LGD_Villages = new DataTable();
                objModel_Common.Common_FetchAllVillages(15, out Dt_LGD_Villages);
                if (Dt_LGD_Villages != null && Dt_LGD_Villages.Rows.Count > 0)
                {
                    ViewState["BIS_VILLAGES"] = Dt_LGD_Villages;
                    var filteredRows = from row in Dt_LGD_Villages.AsEnumerable()
                                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    ddlVillage.DataSource = filteredDataTable;
                    ddlVillage.DataTextField = "villageNameEnglish";
                    ddlVillage.DataValueField = "villageCode";
                    ddlVillage.DataBind();
                    ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
                    ddlVillage.SelectedValue = "0";

                    //Ddl_vVillage.DataSource = filteredDataTable;
                    //Ddl_vVillage.DataTextField = "villageNameEnglish";
                    //Ddl_vVillage.DataValueField = "villageCode";
                    //Ddl_vVillage.DataBind();
                    //Ddl_vVillage.Items.Insert(0, new ListItem("Select", "0"));
                    //Ddl_vVillage.SelectedValue = "0";

                }
                else
                {
                    ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
                    ddlVillage.DataTextField = "Text";
                    ddlVillage.DataValueField = "Value";
                    ddlVillage.DataBind();
                    //Ddl_vVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
                    //Ddl_vVillage.DataTextField = "Text";
                    //Ddl_vVillage.DataValueField = "Value";
                    //Ddl_vVillage.DataBind();
                }
            }
            catch (Exception Ex)
            {
                ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
                ddlVillage.DataTextField = "Text";
                ddlVillage.DataValueField = "Value";
                ddlVillage.DataBind();
                ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
                ddlVillage.SelectedValue = "0";
                //Ddl_vVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
                //Ddl_vVillage.DataTextField = "Text";
                //Ddl_vVillage.DataValueField = "Value";
                //Ddl_vVillage.DataBind();
                //Ddl_vVillage.Items.Insert(0, new ListItem("Select", "0"));
                //Ddl_vVillage.SelectedValue = "0";
            }
            */
            // Bind Gender DropDownList
            Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
            Ddl_Gender.DataTextField = "Text";
            Ddl_Gender.DataValueField = "Value";
            Ddl_Gender.DataBind();
            //Ddl_Gender.Items.Insert(0, new ListItem("Select", "0"));
            //Ddl_Gender.SelectedValue = "0";
            //Ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
            //Ddl_vGender.DataTextField = "Text";
            //Ddl_vGender.DataValueField = "Value";
            //Ddl_vGender.DataBind();
            //Ddl_vGender.Items.Insert(0, new ListItem("Select", "0"));
            //Ddl_vGender.SelectedValue = "0";

            // Bind Relation DropDownList
            Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
            Ddl_Relation.DataTextField = "Text";
            Ddl_Relation.DataValueField = "Value";
            Ddl_Relation.DataBind();
            //Ddl_Relation.Items.Insert(0, new ListItem("Select", "0"));
            //Ddl_Relation.SelectedValue = "0";

            DataTable DtResponse_District = new DataTable();
            string strResponse_District = objModel_Common.GetAllDistrict("15", out DtResponse_District);
            if (strResponse_District.ToLower() == "success")
            {
                if (DtResponse_District.Rows.Count > 0)
                {
                    ViewState["BIS_DISTRICT"] = DtResponse_District;
                    DdlDistrict.DataSource = DtResponse_District;
                    DdlDistrict.DataTextField = "DISTRICT_NAME";
                    DdlDistrict.DataValueField = "DISTRICT_CODE";
                    DdlDistrict.DataBind();
                    DdlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlDistrict.SelectedValue = "0";
                }
            }

            DataTable DtResponse_SubDistrict = new DataTable();
            string strResponse_SubDistrict = objModel_Common.GetAllSubDistrict("", out DtResponse_SubDistrict);
            if (strResponse_SubDistrict.ToLower() == "success")
            {
                if (DtResponse_SubDistrict.Rows.Count > 0)
                {
                    ViewState["BIS_SUBDISTRICT"] = DtResponse_SubDistrict;
                    DdlSubDistrict.DataSource = DtResponse_SubDistrict;
                    DdlSubDistrict.DataTextField = "SUBDISTRICT_NAME";
                    DdlSubDistrict.DataValueField = "SUBDISTRICT_CODE";
                    DdlSubDistrict.DataBind();
                    DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlSubDistrict.SelectedValue = "0";
                }
            }

            DataTable DtResponse_Block = new DataTable();
            string strResponse_Block = objModel_Common.GetAllBlock("", out DtResponse_Block);
            if (strResponse_Block.ToLower() == "success")
            {
                if (DtResponse_Block.Rows.Count > 0)
                {
                    ViewState["BIS_BLOCKS"] = DtResponse_Block;
                    DdlBlock.DataSource = DtResponse_Block;
                    DdlBlock.DataTextField = "BLOCK_NAME";
                    DdlBlock.DataValueField = "BLOCK_CODE";
                    DdlBlock.DataBind();
                    DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
                    DdlBlock.SelectedValue = "0";
                }
            }

            DataTable DtResponse_Village = new DataTable();
            string strResponse_Village = objModel_Common.GetAllVillage("", out DtResponse_Village);
            if (strResponse_Village.ToLower() == "success")
            {
                if (DtResponse_Village.Rows.Count > 0)
                {
                    ViewState["BIS_VILLAGES"] = DtResponse_Village;
                    ddlVillage.DataSource = DtResponse_Village;
                    ddlVillage.DataTextField = "VILLAGE_NAME";
                    ddlVillage.DataValueField = "VILLAGE_CODE";
                    ddlVillage.DataBind();
                    ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
                    ddlVillage.SelectedValue = "0";
                }
            }
        }
        catch (Exception Ex)
        {

        }
    }
    //private void BindAllDropDownDetails()
    //{
    //    try
    //    {
    //        List<InputData> objinput = new List<InputData>();
    //        objinput.Add(new InputData { Category = "BIS_CATEGORY" });
    //        //objinput.Add(new InputData { Category = "BIS_SOURCETYPE" });
    //        objinput.Add(new InputData { Category = "FAMILY_TYPE" });
    //        objinput.Add(new InputData { Category = "DISTRICT" });
    //        objinput.Add(new InputData { Category = "BLOCK" });
    //        objinput.Add(new InputData { Category = "VILLAGE" });
    //        objinput.Add(new InputData { Category = "GENDER" });
    //        objinput.Add(new InputData { Category = "RELATION_TYPE" });
    //        objinput.Add(new InputData { Category = "BIS_SEARCHBY" });

    //        string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
    //        List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
    //        // Bind Category DropDownList
    //        Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY").ToList();
    //        Ddl_VCategory.DataTextField = "Text";
    //        Ddl_VCategory.DataValueField = "Value";
    //        Ddl_VCategory.DataBind();
    //        Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
    //        Ddl_VCategory.SelectedValue = "";
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("2"));
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("3"));
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("4"));
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("5"));
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("6"));
    //        Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("7"));

    //        // Bind Category DropDownList
    //        Ddl_Category.DataSource = objTwoFields.Where(c => c.Type == "BIS_CATEGORY").ToList();
    //        Ddl_Category.DataTextField = "Text";
    //        Ddl_Category.DataValueField = "Value";
    //        Ddl_Category.DataBind();
    //        Ddl_Category.Items.Insert(0, new ListItem("Select", ""));
    //        Ddl_Category.SelectedValue = "";



    //        // Bind Source Type DropDownList
    //        //Ddl_SourceType.DataSource = objTwoFields.Where(c => c.Type == "BIS_SOURCETYPE").ToList();
    //        //Ddl_SourceType.DataTextField = "Text";
    //        //Ddl_SourceType.DataValueField = "Value";
    //        //Ddl_SourceType.DataBind();

    //        // Bind Ration Card Type DropDownList
    //        Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "FAMILY_TYPE").ToList();
    //        Ddl_RationCardType.DataTextField = "Text";
    //        Ddl_RationCardType.DataValueField = "Value";
    //        Ddl_RationCardType.DataBind();
    //        // Bind District DropDownList
    //        try
    //        {
    //            DataTable Dt_LGD_Districts = new DataTable();
    //            objModel_Common.Common_FetchAllDistricts(15, out Dt_LGD_Districts);
    //            if (Dt_LGD_Districts != null && Dt_LGD_Districts.Rows.Count > 0)
    //            {
    //                ViewState["BIS_DISTRICT"] = Dt_LGD_Districts;
    //                var filteredRows = from row in Dt_LGD_Districts.AsEnumerable()
    //                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                DdlDistrict.DataSource = filteredDataTable;
    //                DdlDistrict.DataTextField = "districtNameEnglish";
    //                DdlDistrict.DataValueField = "districtCode";
    //                DdlDistrict.DataBind();
    //                DdlDistrict.Items.Insert(0, new ListItem("Select", "0"));
    //                DdlDistrict.SelectedValue = "0";

    //                //Ddl_vDistrict.DataSource = filteredDataTable;
    //                //Ddl_vDistrict.DataTextField = "districtNameEnglish";
    //                //Ddl_vDistrict.DataValueField = "districtCode";
    //                //Ddl_vDistrict.DataBind();
    //                //Ddl_vDistrict.Items.Insert(0, new ListItem("Select", "0"));
    //                //Ddl_vDistrict.SelectedValue = "0";
    //            }
    //            else
    //            {
    //                DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //                DdlDistrict.DataTextField = "Text";
    //                DdlDistrict.DataValueField = "Value";
    //                DdlDistrict.DataBind();
    //                //Ddl_vDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //                //Ddl_vDistrict.DataTextField = "Text";
    //                //Ddl_vDistrict.DataValueField = "Value";
    //                //Ddl_vDistrict.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //            DdlDistrict.DataTextField = "Text";
    //            DdlDistrict.DataValueField = "Value";
    //            DdlDistrict.DataBind();
    //            //Ddl_vDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //            //Ddl_vDistrict.DataTextField = "Text";
    //            //Ddl_vDistrict.DataValueField = "Value";
    //            //Ddl_vDistrict.DataBind();
    //        }
    //        // Bind SubDistrict DropDownList
    //        try
    //        {
    //            DataTable Dt_LGD_SubDistricts = new DataTable();
    //            objModel_Common.Common_FetchAllSubDistricts(15, out Dt_LGD_SubDistricts);
    //            if (Dt_LGD_SubDistricts != null && Dt_LGD_SubDistricts.Rows.Count > 0)
    //            {
    //                ViewState["BIS_SUBDISTRICT"] = Dt_LGD_SubDistricts;
    //                var filteredRows = from row in Dt_LGD_SubDistricts.AsEnumerable()
    //                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                DdlSubDistrict.DataSource = filteredDataTable;
    //                DdlSubDistrict.DataTextField = "subdistrictNameEnglish";
    //                DdlSubDistrict.DataValueField = "subdistrictCode";
    //                DdlSubDistrict.DataBind();
    //                DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
    //                DdlSubDistrict.SelectedValue = "0";

    //                //Ddl_vSubDistrict.DataSource = filteredDataTable;
    //                //Ddl_vSubDistrict.DataTextField = "subdistrictNameEnglish";
    //                //Ddl_vSubDistrict.DataValueField = "subdistrictCode";
    //                //Ddl_vSubDistrict.DataBind();
    //                //Ddl_vSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
    //                //Ddl_vSubDistrict.SelectedValue = "0";
    //            }
    //            else
    //            {
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //        }
    //        // Bind Block/Taluk DropDownList
    //        try
    //        {
    //            DataTable Dt_LGD_Blocks = new DataTable();
    //            objModel_Common.Common_FetchAllBlocks(15, out Dt_LGD_Blocks);
    //            if (Dt_LGD_Blocks != null && Dt_LGD_Blocks.Rows.Count > 0)
    //            {
    //                ViewState["BIS_BLOCKS"] = Dt_LGD_Blocks;
    //                var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
    //                                   where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
    //                                   group row by new
    //                                   {
    //                                       BlockNameEnglish = row.Field<string>("blockNameEnglish"),
    //                                       BlockCode = row.Field<string>("blockCode")
    //                                   } into grouped
    //                                   select grouped.First();
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                DdlBlock.DataSource = filteredDataTable;
    //                DdlBlock.DataTextField = "blockNameEnglish";
    //                DdlBlock.DataValueField = "blockCode";
    //                DdlBlock.DataBind();
    //                DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
    //                DdlBlock.SelectedValue = "0";

    //                //Ddl_vBlock.DataSource = filteredDataTable;
    //                //Ddl_vBlock.DataTextField = "blockNameEnglish";
    //                //Ddl_vBlock.DataValueField = "blockCode";
    //                //Ddl_vBlock.DataBind();
    //                //Ddl_vBlock.Items.Insert(0, new ListItem("Select", "0"));
    //                //Ddl_vBlock.SelectedValue = "0";

    //            }
    //            else
    //            {
    //                DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                DdlBlock.DataTextField = "Text";
    //                DdlBlock.DataValueField = "Value";
    //                DdlBlock.DataBind();
    //                //Ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                //Ddl_vBlock.DataTextField = "Text";
    //                //Ddl_vBlock.DataValueField = "Value";
    //                //Ddl_vBlock.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            DdlBlock.DataTextField = "Text";
    //            DdlBlock.DataValueField = "Value";
    //            DdlBlock.DataBind();
    //            //Ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            //Ddl_vBlock.DataTextField = "Text";
    //            //Ddl_vBlock.DataValueField = "Value";
    //            //Ddl_vBlock.DataBind();
    //        }
    //        // Bind Village DropDownList
    //        try
    //        {
    //            DataTable Dt_LGD_Villages = new DataTable();
    //            objModel_Common.Common_FetchAllVillages(15, out Dt_LGD_Villages);
    //            if (Dt_LGD_Villages != null && Dt_LGD_Villages.Rows.Count > 0)
    //            {
    //                ViewState["BIS_VILLAGES"] = Dt_LGD_Villages;
    //                var filteredRows = from row in Dt_LGD_Villages.AsEnumerable()
    //                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                ddlVillage.DataSource = filteredDataTable;
    //                ddlVillage.DataTextField = "villageNameEnglish";
    //                ddlVillage.DataValueField = "villageCode";
    //                ddlVillage.DataBind();
    //                ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
    //                ddlVillage.SelectedValue = "0";

    //                //Ddl_vVillage.DataSource = filteredDataTable;
    //                //Ddl_vVillage.DataTextField = "villageNameEnglish";
    //                //Ddl_vVillage.DataValueField = "villageCode";
    //                //Ddl_vVillage.DataBind();
    //                //Ddl_vVillage.Items.Insert(0, new ListItem("Select", "0"));
    //                //Ddl_vVillage.SelectedValue = "0";

    //            }
    //            else
    //            {
    //                ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //                ddlVillage.DataTextField = "Text";
    //                ddlVillage.DataValueField = "Value";
    //                ddlVillage.DataBind();
    //                //Ddl_vVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //                //Ddl_vVillage.DataTextField = "Text";
    //                //Ddl_vVillage.DataValueField = "Value";
    //                //Ddl_vVillage.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //            ddlVillage.DataTextField = "Text";
    //            ddlVillage.DataValueField = "Value";
    //            ddlVillage.DataBind();
    //            ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
    //            ddlVillage.SelectedValue = "0";
    //            //Ddl_vVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //            //Ddl_vVillage.DataTextField = "Text";
    //            //Ddl_vVillage.DataValueField = "Value";
    //            //Ddl_vVillage.DataBind();
    //            //Ddl_vVillage.Items.Insert(0, new ListItem("Select", "0"));
    //            //Ddl_vVillage.SelectedValue = "0";
    //        }

    //        // Bind Gender DropDownList
    //        Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
    //        Ddl_Gender.DataTextField = "Text";
    //        Ddl_Gender.DataValueField = "Value";
    //        Ddl_Gender.DataBind();
    //        //Ddl_Gender.Items.Insert(0, new ListItem("Select", "0"));
    //        //Ddl_Gender.SelectedValue = "0";
    //        //Ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
    //        //Ddl_vGender.DataTextField = "Text";
    //        //Ddl_vGender.DataValueField = "Value";
    //        //Ddl_vGender.DataBind();
    //        //Ddl_vGender.Items.Insert(0, new ListItem("Select", "0"));
    //        //Ddl_vGender.SelectedValue = "0";

    //        // Bind Relation DropDownList
    //        Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
    //        Ddl_Relation.DataTextField = "Text";
    //        Ddl_Relation.DataValueField = "Value";
    //        Ddl_Relation.DataBind();
    //        //Ddl_Relation.Items.Insert(0, new ListItem("Select", "0"));
    //        //Ddl_Relation.SelectedValue = "0";
    //    }
    //    catch (Exception Ex)
    //    {

    //    }
    //}
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            //ImageButton BtnHome = (ImageButton)Master.FindControl("ButtonHome");
            //BtnHome.Visible = false;
            //ImageButton btnUserdetails = (ImageButton)Master.FindControl("userdetails1");
            //btnUserdetails.Visible = false;
            //((HtmlControl)Master.FindControl("sidebar")).Visible = false;
            if (Request.QueryString["type"] == null || Session["BISLoginType"] == null || Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else
            {

                if (Request.QueryString["type"] != null)
                {
                    strTranType = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["type"]));
                    // string str = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["enrollid"]));
                }

                if (!IsPostBack)
                {
                    #region Manage-ViewStates                
                    ViewState["MemberDetails"] = null;
                    ViewState["NewEnrollmentID"] = "";
                    #endregion
                    BindAllDropDownDetails();
                    EnableDisableControls();
                    PageControls_Decode();
                    strBindMode = "B";
                    _attachmentTable = new Dictionary<string, MemberAttachmentDetails>();
                    #region JavaScriptMethods
                    TxtSumAssured.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    RbHT.Attributes.Add("onclick", "javascript:RdoCliked('0');");
                    RbDiabetic.Attributes.Add("onclick", "javascript:RdoCliked('1');");
                    RbHeart.Attributes.Add("onclick", "javascript:RdoCliked('2');");
                    RbCOPD.Attributes.Add("onclick", "javascript:RdoCliked('3');");
                    RbSTD.Attributes.Add("onclick", "javascript:RdoCliked('4');");
                    RbAsthama.Attributes.Add("onclick", "javascript:RdoCliked('5');");
                    RadEpilepsy.Attributes.Add("onclick", "javascript:RdoCliked('6');");
                    RadCancer.Attributes.Add("onclick", "javascript:RdoCliked('7');");
                    RadArthritis.Attributes.Add("onclick", "javascript:RdoCliked('8');");
                    RbDiseases.Attributes.Add("onclick", "javascript:RdoCliked('9');");
                    RbDrugsIntox.Attributes.Add("onclick", "javascript:RdoCliked('10');");
                    RdoSmoking.Attributes.Add("onclick", "javascript:RdoCliked('11');");
                    TextBox[] TxtPEDS = new TextBox[] { txtHTYEAR, txtHTMONTH, txtDiabeticYEAR, txtDiabeticMONTH, txtHEARTYEAR, txtHEARTMONTH, txtCOPDYEAR, txtCOPDMONTH, txtHIVYEAR, txtHIVMONTH, txtASThYEAR, txtASThMONTH, txtEpiYEAR, txtEpiMONTH, txtCanYEAR, txtCanMONTH, txtArtYEAR, txtArtMONTH, txtothYEAR, txtothMONTH, txtalcYEAR, txtalcMONTH, txtsmoYEAR, txtsmoMONTH };
                    for (int i = 0; i < TxtPEDS.Length; i++)
                    {
                        TxtPEDS[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        TxtPEDS[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    }
                    #endregion
                    if (strTranType == "V")
                    {
                        Div_MemberSearch.Visible = false;
                        if (Request.QueryString["enrollid"] == null)
                        {
                            //ViewState["NewEnrollmentID"] = QueryStringModule.DecryptParam("enrollid", Convert.ToString(Request.QueryString["enrollid"]));
                            if (ViewState["NewEnrollmentID"].ToString() != "")
                            {
                                FillMemberDeatails("load");
                                Div_MemberDetails.Visible = true;
                            }
                        }
                        else if (Session["BISLoginType"].ToString() == "B")
                        {
                            FillMemberDeatails("load");
                            Div_MemberDetails.Visible = true;
                        }
                    }
                    Upl_Member.Update();
                }
                ViewState["PaymentRefID"] = "";
                ViewState["upload_size"] = UploadFileMaxSize.ToString();
                ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
                ViewState["upload_filelength"] = upload_filelength.ToString();
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
                VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
                lblupl_1.Text = "Format : pdf/jpeg/jpg & Maximum Size : " + Uploadinmb + " MB";

            }
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objHelperBAL = null;
        }
    }

    private void clearDependentFields()
    {
        //TxtMemName.Text = "";
        //txtNameTamil.Text = "";
        //Txt_MobileNo.Text = "";
        //Txt_FatherSpouse.Text = "";
        //TxtMemAge.Text = "";
        //TxtDob.Value = "";
        //DdlSex.ClearSelection();
        //txtAadharNo.Text = "";
        ViewState["AADHAR_CARD_NO"] = "";
        //txtEid.Text = "";
        //txtOtherId.Text = "";
        //DdlMarital.ClearSelection();

        FileUpload1.Visible = false;
        //DdlphotoID.Enabled = false;
        //TxtPhotoID.Enabled = false;
        ListItem relation = new ListItem("Self/Employee", "M");
        //DdlRelationEmp.Items.Remove(relation);

        //TxtAddress.Enabled = false;
        //TxtAddressTamil.Enabled = false;
        //DdlDistrict.Enabled = false;
        //ddlTaluk.Enabled = false;
        //TxtVillage.Enabled = false;
        //ddlBoardName.Enabled = false;
        //TxtCity.Enabled = false;
        //TxtPin.Enabled = false;
        //TxtState.Enabled = false;
        //TxtCountry.Enabled = false;
        //TxtPhone.Enabled = false;
        //TxtFax.Enabled = false;
        //TxtEmail.Enabled = false;
        //ddlIsSpecial.Enabled = false;
        //txtSpecifySppecial.Enabled = false;

    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        BIS_MemberDetails_Model objModel_MemberDtls = new BIS_MemberDetails_Model();
        string strResponse = string.Empty;
        try
        {
            if (FinalValidation_Create())
            {
                PageControls_Encode();
                if (GrdShowDetails.Rows.Count > 0)
                {
                    List<BIS_MemberRegistrationDetails> objListMemberDtls = new List<BIS_MemberRegistrationDetails>();


                    foreach (GridViewRow row in GrdShowDetails.Rows)
                    {
                        BIS_MemberRegistrationDetails objMemberDtls = new BIS_MemberRegistrationDetails(); objMemberDtls.Enrollment_Id = GridView1.DataKeys[row.RowIndex].Values["ENROLLMENT_ID"].ToString() ?? null;
                        objMemberDtls.Offline_Enrollment_Id = GridView1.DataKeys[row.RowIndex].Values["OFF_ENROLLMENT_ID"].ToString() ?? null;
                        objMemberDtls.Member_Registration_no = GridView1.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString() ?? null;
                        objMemberDtls.Member_Name = GridView1.DataKeys[row.RowIndex].Values["MEMBER_NAME"].ToString() ?? null;
                        objMemberDtls.FatherSpouse_Name = GridView1.DataKeys[row.RowIndex].Values["FATHER_NAME"].ToString() ?? null;
                        objMemberDtls.Gender = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["GENDER_CODE"].ToString() ?? null);
                        objMemberDtls.Relation = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["RELATION_CODE"].ToString() ?? null);
                        objMemberDtls.Mother_Name = GridView1.DataKeys[row.RowIndex].Values["MOTHER_NAME"].ToString() ?? null;
                        //objMemberDtls.DateOfBirth = Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values["DOB"].ToString() ?? null);
                        DateTime FormattedDOB; int FormattedAge = 0;
                        if (DateTime.TryParseExact(GridView1.DataKeys[row.RowIndex].Values["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                        {
                            objMemberDtls.DateOfBirth = FormattedDOB;
                            FormattedAge = DateTime.Now.Year - FormattedDOB.Year;
                        }
                        else
                        {
                            objMemberDtls.DateOfBirth = null;
                        }
                        objMemberDtls.Age = FormattedAge;// Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Mobile_no = GridView1.DataKeys[row.RowIndex].Values["MOBILE_NO"].ToString() ?? null;
                        objMemberDtls.Aadhar_no = GridView1.DataKeys[row.RowIndex].Values["AADHAAR_NO"].ToString() ?? null;
                        objMemberDtls.Family_ID = GridView1.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString() ?? null;
                        objMemberDtls.Ration_Card_Type = null;// GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Beneficiary_Type = Session["BISLoginType"].ToString() == "O" ? 2 : 1;//Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Source_Type = GridView1.DataKeys[row.RowIndex].Values["SOURCE_TYPE"].ToString() ?? null;
                        objMemberDtls.Source_ID = GridView1.DataKeys[row.RowIndex].Values["SOURCE_ID"].ToString() ?? null;
                        objMemberDtls.State_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["STATE_CODE"].ToString() ?? null);
                        objMemberDtls.District_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["DISTRICT_CODE"].ToString() ?? null);
                        objMemberDtls.SubDistrict = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["SUBDISTRICT_CODE"].ToString() ?? null);
                        objMemberDtls.Block_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["BLOCK_CODE"].ToString() ?? null);
                        objMemberDtls.Village_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["VILLAGE_CODE"].ToString() ?? null);
                        objMemberDtls.Member_Address = GridView1.DataKeys[row.RowIndex].Values["ADDRESS"].ToString() ?? null;
                        objMemberDtls.Member_Address1 = "";// GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Member_Address2 = "";// GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.PinCode = GridView1.DataKeys[row.RowIndex].Values["PINCODE"].ToString() ?? null;
                        objMemberDtls.Verification_Date = null;// Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Expiry_Dates = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Verification_Mode = null;//Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        if (Lbl_PaymentAmount.Text.Trim() == "")
                        {
                            objMemberDtls.Premium_Paid = Convert.ToDecimal("0.00");
                        }
                        else
                        {
                            objMemberDtls.Premium_Paid = Convert.ToDecimal(Lbl_PaymentAmount.Text.Trim() ?? "0.00");//Convert.ToDecimal(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        }
                        objMemberDtls.Designation = null;// Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Date_of_Appointment = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Pay_Level = null;//Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Payment_RefId = ViewState["PaymentRefID"].ToString();
                        objMemberDtls.Insurance_wallet = null;//Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Approved_By_Self = null;//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Approved_Date_Self = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Approved_By_ISA = null;//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Approved_Date_ISA = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Approved_By_SHA = null;//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Approved_Date_SHA = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.IPNO = Lbl_AT_IPAddress.Text.Trim();//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Enrollment_Status = "1";// GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_STATUS"].ToString() ?? null;
                        objMemberDtls.Is_Blocklist = "N";// GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_BLOCKED"].ToString() ?? null;
                        objMemberDtls.Enrollment_From = null;//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Enrollment_To = null;//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Created_by = Convert.ToString(Session["userid"]);//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Created_Date = DateTime.Parse(DateTime.Now.ToString());// GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.IsVarifyied = 0;//Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.Verified_by = null;// GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                        objMemberDtls.Verified_Date = null;//Convert.ToDateTime(GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null);
                        objMemberDtls.PMJAY_ID = GridView1.DataKeys[row.RowIndex].Values["PMJAY_ID"].ToString() ?? null;
                        objMemberDtls.ABHA_ID = GridView1.DataKeys[row.RowIndex].Values["ABHA_ID"].ToString() ?? null;
                        objMemberDtls.MUHCS_ID = GridView1.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString() ?? null;
                        objMemberDtls.actiontype = "insert";
                        objMemberDtls.Scheme_ID = null;
                        objMemberDtls.Policy_Code = null;
                        objMemberDtls.Enrollment_Type = "2";
                        objMemberDtls.Reference_MUHCS_ID = GrdShowDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString() ?? null;
                        objMemberDtls.Ration_Card_Number = null;
                        objMemberDtls.Old_Family_ID = GrdShowDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString() ?? null;
                        objMemberDtls.Attachments = _attachmentTable
                            .Where(kvp => kvp.Value.FamilyID == GridView1.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString()
                            && kvp.Value.MemberID == GridView1.DataKeys[row.RowIndex].Values["SOURCE_ID"].ToString())
                            .Select(kvp => new BIS_MemberAttachmentDetails
                            {
                                Category_Type = kvp.Value.CategoryType,
                                Member_FileType = kvp.Value.FileType,
                                Member_Filename = kvp.Value.FileName,
                                Member_FilePath = kvp.Value.FilePath,
                                Member_FileStatus = kvp.Value.FileStatus,
                                Member_Comments = kvp.Value.FileComments
                            })
                            .ToList();
                        objListMemberDtls.Add(objMemberDtls);
                    }
                    DataTable Dt_EnrollResponse = new DataTable();
                    strResponse = objModel_MemberDtls.InsertBISBeneficiaryTypeChange(objListMemberDtls, out Dt_EnrollResponse);
                    if (strResponse.ToLower() == "success")
                    {
                        string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                        string TempSaveLocation = SaveLocation + @"TEMP\";
                        foreach (BIS_MemberRegistrationDetails objMemberDtls in objListMemberDtls)
                        {
                            if (objMemberDtls.Attachments.Count > 0)
                            {
                                foreach (BIS_MemberAttachmentDetails objMemberAttachment in objMemberDtls.Attachments)
                                {
                                    string strCurFileName = objMemberAttachment.Member_Filename;
                                    if (File.Exists(TempSaveLocation + strCurFileName))
                                    {
                                        File.Move(TempSaveLocation + strCurFileName, SaveLocation + strCurFileName);
                                    }

                                }
                            }
                        }
                        if (Dt_EnrollResponse.Rows.Count > 0)
                        {
                            DataView dataView = Dt_EnrollResponse.DefaultView;
                            Dt_EnrollResponse.Columns.Add("ResourceName");
                            Dt_EnrollResponse.Columns.Add("RelationName");
                            foreach (DataRow row in Dt_EnrollResponse.Rows)
                            {
                                ViewState["NewEnrollmentID"] = row["Member_EnrollmentID"].ToString();
                                row["ResourceName"] = Ddl_Category.Items.FindByValue(row["ResourceType"].ToString()).Text.ToString();
                                row["RelationName"] = Ddl_Relation.Items.FindByValue(row["Relation"].ToString()).Text.Trim();
                            }
                            Grd_EnrollRespose.DataSource = Dt_EnrollResponse;
                            Grd_EnrollRespose.DataBind();
                            if (Session["userRole"].ToString() == "SHA DEO")
                            {
                                Ddl_Plan.Enabled = false;
                                Rbl_PaymentMode.Enabled = false;
                                Btn_PayPremium.Visible = false;
                                string script = "ShowHide_EnrollResponsePopup('S');";
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                                Upl_EnrollResponse.Update();
                            }
                            else
                            {
                                Btn_SendVerification_Click(sender, e);
                            }
                            BtnSave.Visible = false;
                            return;
                        }
                    }
                    else
                    {
                        ShowMessage("", "", "", "Beneficiary registration failed, Comments : " + strResponse);
                    }
                }
                Upl_Member.Update();
            }
            else
            {
                ShowMessage("", "Fill all required member details.~Prior to enrollment, payment must be completed.", "", "Error while submit.");

            }
        }

        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        Payer_MembdemographicBO objPmBO = null;
        MemberDetailsBo objMemberDetailsBo = new MemberDetailsBo();
        string memberid = QueryStringModule.DecryptParam("memberid", Convert.ToString(Request.QueryString["memberid"]));
        string village = "";
        string district = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        bool isSave = false;
        try
        {
            objPmBO = new Payer_MembdemographicBO();
            if (FinalValidation_Verify())
            {


                objPmBO.MEMBERID = memberid;
                //objPmBO.MemberName = Txt_MemberName.Text.Trim();
                objPmBO.entitycode = entitycode;
                //objPmBO.BranchCode = DdlBranch.SelectedValue.Trim();

                //objPmBO.BranchName = DdlBranch.SelectedItem.Text.Trim();
                //objPmBO.BranchZone = DDLtpaZone.SelectedItem.Text.Trim();

                objPmBO.AgentCode = Ddlagent.SelectedValue.Trim();
                if (objPmBO.AgentCode.Length > 20)
                {
                    objPmBO.AgentCode = objPmBO.AgentCode.Substring(0, 19).ToString();
                }
                objPmBO.AgentName = Ddlagent.SelectedItem.Text.Trim();
                objPmBO.AgentMob = (TxtAgentMob.Text.Trim() == "" ? 0 : Convert.ToInt64(TxtAgentMob.Text.Trim()));
                //objPmBO.MembMob = (Txt_MobileNo.Text.Trim() == "" ? 0 : Convert.ToInt64(Txt_MobileNo.Text.Trim()));
                //objPmBO.Age = TxtMemAge.Text.Trim() + " " + DdlAge.SelectedItem.Text.Trim();
                //objPmBO.Age = TxtMemAge.Text.Trim() + " " + DdlAge.Text.Trim();

                //objPmBO.Dob = TxtDob.Value.Trim();

                //objPmBO.Gender = DdlSex.SelectedItem.Text.Trim();
                //objPmBO.IdCardType = DdlphotoID.SelectedItem.Text.Trim();
                //objPmBO.IdCardNo = TxtPhotoID.Text.Trim();
                //objPmBO.MaritalStatus = DdlMarital.SelectedItem.Text.Trim();

                objPmBO.Address = TxtAddress.Text.Trim();
                //objPmBO.City = TxtCity.Text.Trim();
                //if (IsInteger(TxtPin.Text.Trim()))
                //{
                //    objPmBO.Pincode = Convert.ToInt64(TxtPin.Text.Trim());
                //}
                //else
                //{
                //    objPmBO.Pincode = 0;
                //}
                //objPmBO.State = TxtState.Text.Trim();

                //objPmBO.Country = TxtCountry.Text.Trim();
                //objPmBO.Phone = TxtPhone.Text.Trim();
                //objPmBO.Fax = TxtFax.Text.Trim();
                //objPmBO.Email = TxtEmail.Text.Trim();

                objPmBO.WebSite = TxtWeb.Text.Trim();
                objPmBO.CreatedBy = Convert.ToString(Session["userid"]);
                objPmBO.Father = Txt_FatherSpouse.Text.Trim();

                village = ddlVillage.SelectedItem.Text;
                if (DdlDistrict.SelectedIndex > 0)
                {
                    district = DdlDistrict.SelectedItem.Text;
                }
                objPmBO.Village = village;
                objPmBO.District = district;

                if (!String.IsNullOrEmpty(Request.Form["txtAadharNo"]) && Request.Form["txtAadharNo"].ToString().Length == 12)
                {
                    objMemberDetailsBo.AADHARNO = Request.Form["txtAadharNo"].ToString();
                }
                else
                {
                    objMemberDetailsBo.AADHARNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                }

                //objMemberDetailsBo.BOARDNAME = ddlBoardName.SelectedIndex > 0 ? ddlBoardName.SelectedItem.Text : string.Empty;
                //objMemberDetailsBo.TALUK = ddlTaluk.SelectedItem.Text;
                //objMemberDetailsBo.IS_VALIDATED_AADHAR = Convert.ToInt32(hidIsAadhaarValidated.Value);

                //objMemberDetailsBo.APPLICANTNAME_V = txtNameTamil.Text.Trim();
                //objMemberDetailsBo.ADDRESS1_V = TxtAddressTamil.Text;
                //objMemberDetailsBo.EID = txtEid.Text;
                //objMemberDetailsBo.OTHERS = txtOtherId.Text;
                //objMemberDetailsBo.IS_SPECIAL = Convert.ToInt32(ddlIsSpecial.SelectedValue);

                string relationcode = "";// DdlRelationEmp.SelectedValue.Trim();
                objPmBO.RELATIONID_EMP = relationcode;
                //objPmBO.RELATION_EMP = DdlRelationEmp.SelectedItem.Text.Trim();
                objPmBO.ISPRIMARY = relationcode == "M" ? "Y" : "N";

                objMemberDetailsBo.District_Code = DdlDistrict.SelectedItem.Value;
                //objMemberDetailsBo.TALUK_Code = ddlTaluk.SelectedItem.Value;
                objMemberDetailsBo.Village_Code = ddlVillage.SelectedItem.Value;
                //objMemberDetailsBo.BOARD_CODE = ddlBoardName.SelectedIndex > 0 ? ddlBoardName.SelectedItem.Value : string.Empty;

                objMembBAL = new MemberBAL();
                objMembBAL.memberDemogrphicUpdate(objPmBO, objMemberDetailsBo);


                string SaveLocation = fBAL.getUploadPath("ENROLLMENT");
                if (memberid.Length > 3)
                {

                    bool isupload = false;
                    string fext = String.Empty;
                    try
                    {
                        if (FileUpload1.HasFile)
                        {
                            string Photo_URL = "";
                            if (FileUpload1.PostedFile.ContentLength > 0 && FileUpload1.PostedFile.ContentLength < UploadFileMaxSize)
                            {
                                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                                strDate = strDate.Replace(":", "_");
                                strDate = strDate.Replace(" ", "_");
                                strDate = strDate.Replace("-", "_");
                                fext = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                                Photo_URL = memberid + "_" + strDate + "_Photo" + fext;
                                string SaveLocationPhoto = SaveLocation + Photo_URL;
                                FileUpload1.PostedFile.SaveAs(SaveLocationPhoto);
                                isupload = true;
                            }
                            else
                            {
                                isupload = false;
                                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                                ShowMessage("", "", "", "File size is too large .");
                            }

                            if (isupload)
                            {
                                objMembBAL = new MemberBAL();
                                objMembBAL.updateMemberPhoto(memberid, Photo_URL);
                                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text =  "Your Image has been Uploaded .";
                            }
                        }
                        else
                        {
                            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                            ShowMessage("", "", "", "Please select one image file.");
                        }

                    }
                    catch (HttpException ex)
                    {
                        ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                        ShowMessage("", "", "", "There seems to be network exception. please inform the it team.");
                    }
                    catch (Exception ex)
                    {
                        ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                        ShowMessage("", "", "", "There seems to be an exception. please inform the it team." + ex.Message);
                    }
                }


                //if (memberid.Length > 3)
                //{
                //    FileUpload[] FileCtrl = new FileUpload[4] { File1, File2, File3, File4 };
                //    TextBox[] RemarkCtrl = new TextBox[4] { TxtRemark1, TxtRemark2, TxtRemark3, TxtRemark4 };
                //    LinkButton[] lnkCtrl = new LinkButton[4] { lbFile1, lbFile2, lbFile3, lbFile4 };
                //    //TextBox[] RemarkCtrl = new TextBox[4] { TxtRemark1, TxtRemark2, TxtRemark3, TxtRemark4 };
                //    string FileNameStr = "";
                //    string RemarkStr = "";
                //    string filenames = "";
                //    string ext = string.Empty;
                //    try
                //    {
                //        for (int i = 0; i < 4; i++)
                //        {
                //            if (FileCtrl[i].HasFile)
                //            {
                //                ext = System.IO.Path.GetExtension(FileCtrl[i].PostedFile.FileName);
                //                filenames = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                //                filenames = objUnZipFile.ReplaceSpecialCharacters(filenames);

                //                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                //                strDate = strDate.Replace(":", "_");
                //                strDate = strDate.Replace(" ", "_");
                //                strDate = strDate.Replace("-", "_");
                //                filenames = memberid + "_" + strDate + "_" + filenames;
                //                if (filenames.Length > 200)
                //                {
                //                    filenames = filenames.Substring(0, 196);
                //                    filenames = filenames + "...";
                //                }
                //                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                //                {
                //                    string SaveLocationFile = SaveLocation + filenames;
                //                    FileCtrl[i].PostedFile.SaveAs(SaveLocationFile);
                //                    FileNameStr = FileNameStr + "|" + filenames;
                //                    RemarkStr = RemarkStr + "|" + RemarkCtrl[i].Text.Trim();
                //                }
                //                else
                //                {
                //                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); ShowMessage("","",""," File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded ... Size Should be Less Than " + UploadFileMaxSize + "MB .");
                //                }
                //            }
                //            else
                //            {
                //                if (lnkCtrl[i].Text.Length > 3)
                //                {
                //                    FileNameStr = FileNameStr + "|" + lnkCtrl[i].Text.Trim();
                //                    RemarkStr = RemarkStr + "|" + RemarkCtrl[i].Text.Trim();
                //                }
                //            }
                //        }

                //        if (FileNameStr.Length > 0)
                //        {
                //            FileNameStr = FileNameStr.TrimStart('|');
                //            RemarkStr = RemarkStr.Remove(0, 1);
                //        }

                //        if (FileNameStr.Length > 3)
                //        {
                //            PayerMembMedicalBO objMedicalBO = new PayerMembMedicalBO();
                //            objMedicalBO.MEMBERID = memberid;
                //            objMedicalBO.REPORTFILE = FileNameStr;
                //            objMedicalBO.FILEREM = RemarkStr;
                //            objMembBAL.PayerMemberMedicalUpdates(objMedicalBO);
                //        }
                //    }
                //    finally
                //    {

                //    }
                //}

                string cachkey = entitycode + "_PayerAllMember";
                Cache.Remove(cachkey);
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                ShowMessage("", "", "", "Member demographic information is updated .");
                isSave = true;
            }
        }
        catch (Exception Ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception. please inform the it team. " + Ex.ToString());
        }
        finally
        {
            objPmBO = null;
            if (isSave == true)
            {
                ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                //Session["msg"] = Lblmsg.Text;
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + Lblmsg.Text + "');", true);
                string url = QueryStringModule.Encrypt("BeneficiaryTypeChange.aspx?memberid=" + memberid);
                Response.Redirect(url);

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('BeneficiaryTypeChange.aspx?memberid=" + memberid + "','_parent','menubar=1,scrollbars=1,resizable=1');", true);
            }
        }
    }
    protected void DdlBranchZone_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillBranch();
            // FillPolicy();
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be network exception. please inform the it team.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception." + ex.Message);
        }
    }

    protected void DdlBranch_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            FillAgent();
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be network exception. please inform the it team.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception." + ex.Message);
        }
    }

    protected void DdlInscomp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlInscomp.SelectedIndex != null)
            {
                FillPolicyProduct();
            }
        }
        catch (Exception Ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception." + Ex.Message);
        }

    }

    protected void BtnValidateAadhaar_Click(object sender, EventArgs e)
    {

        //if (txtAadharNo.Text.Trim().Length > 3)
        //{
        //    AadhaarIntegrationBO objAadhaarIntegrationBO = new AadhaarIntegrationBO();
        //    AadhaarIntegration objAadhaarIntegration = new AadhaarIntegration();

        //    objAadhaarIntegrationBO.AadhaarId = txtAadharNo.Text;
        //    objAadhaarIntegrationBO.Name = TxtMemName.Text;
        //    objAadhaarIntegrationBO.DOB = TxtDob.Value;
        //    objAadhaarIntegrationBO.MobileNo = Txt_MobileNo.Text;
        //    objAadhaarIntegrationBO.Email = TxtEmail.Text;
        //    objAadhaarIntegrationBO.BiomaticName = "Mantra";
        //    objAadhaarIntegrationBO.Serial = "Mantra";
        //    objAadhaarIntegrationBO.Model = "MFS100";
        //    objAadhaarIntegrationBO.FingureDetail = ddlFingure.SelectedItem.Text;
        //    objAadhaarIntegrationBO.FingureCode = txtIsoTemplate.Value;
        //    objAadhaarIntegrationBO.Flag = "AUTH";
        //    objAadhaarIntegrationBO.OTP = "";
        //    objAadhaarIntegrationBO.PIN = "";
        //    objAadhaarIntegrationBO.DEPT = "TNSRDH";
        //    objAadhaarIntegrationBO.VendorId = "100";

        //    StringBuilder xmlString = objAadhaarIntegration.GetXML(objAadhaarIntegrationBO);

        //    string P_URL = Convert.ToString(ConfigurationManager.AppSettings["AadhaarWebService"]);
        //    P_URL = P_URL + "?reqXml=" + xmlString.ToString();

        //    byte[] data = Encoding.UTF8.GetBytes(xmlString.ToString());
        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(P_URL);
        //    request.Method = "POST";
        //    request.ContentType = "application/x-www-form-urlencoded";
        //    // request.ContentLength = xmlString.ToString().Length;
        //    request.ContentLength = xmlString.ToString().Length;
        //    Stream dataStream = request.GetRequestStream();
        //    dataStream.Write(data, 0, data.Length);
        //    dataStream.Close();
        //    WebResponse response = null;
        //    try
        //    {

        //        response = request.GetResponse();
        //        string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();

        //        XmlReader xReader = XmlReader.Create(new StringReader(responseData));
        //        while (xReader.Read())
        //        {
        //            if (xReader.Name == "Status")
        //            {
        //                string Value = xReader.ReadString();
        //                if (Value.ToUpper().Equals("NO"))
        //                    hidIsAadhaarValidated.Value = "0";
        //                else if (Value.ToUpper().Equals("YES"))
        //                    hidIsAadhaarValidated.Value = "1";

        //                break;
        //            }
        //        }
        //        if (hidIsAadhaarValidated.Value == "0")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful');", true);
        //        }
        //        else if (hidIsAadhaarValidated.Value == "1")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number is successfully verified');", true);
        //        }
        //    }
        //    catch (Exception EX)
        //    {
        //        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text =  EX.ToString();
        //    }
        //}
        //else
        //{
        //    hidIsAadhaarValidated.Value = "0";
        //}
    }


    #endregion

    #region PRIVATE METHODS
    private void FillInscompByPolicy()
    {
        DataTable branchdt = null;

        try
        {
            //objPolicyBAL = new PolicyBAL();
            string policyid = DdlPolicyType.SelectedValue;
            string inscompcode = "";
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerPolicy";
            if (Cache[cachekey] == null)
            {
                //objPolicyBAL.GetPayerPolicy();
            }

            branchdt = new DataTable();
            branchdt = (DataTable)Cache[cachekey];
            if (branchdt != null)
            {
                foreach (DataRow row in branchdt.Rows)
                {
                    if (Convert.ToString(row["POLICYID"]).Equals(policyid))
                    {
                        inscompcode = Convert.ToString(row["INSCOMP_CODE"]);
                        if (DdlInscomp.Items.FindByValue(inscompcode) != null)
                        {
                            DdlInscomp.ClearSelection();
                            DdlInscomp.Items.FindByValue(inscompcode).Selected = true;
                            DdlInscomp.Enabled = false;
                        }
                        break;
                    }
                }
            }
        }
        finally
        {
            if (branchdt != null) branchdt.Dispose();
            //objPolicyBAL = null;
        }
    }

    protected void FillGroupMemData(string memberid, string zone)
    {
        DataTable dt = null;


        try
        {

            //if (memberid.Length > 2 && zone.Length > 2 && memberid.Length < 50 && zone.Length < 50)
            if (memberid.Length > 2 && memberid.Length < 50)
            {
                if (DdlBranchZone.Items.FindByText(zone) != null)
                {
                    DdlBranchZone.ClearSelection();
                    DdlBranchZone.Items.FindByText(zone).Selected = true;
                    FillBranch();
                }
                //objPolicyBAL = new PolicyBAL();
                dt = new DataTable();
                //dt = objPolicyBAL.FillGroupMemberPolicyData(memberid);
                if (dt.Rows.Count > 0)
                {
                    ViewState["MEMBERID"] = memberid;

                    DataRow dr = dt.Rows[0];
                    //TxtAppNo.Text = Convert.ToString(dr["APPNO"]);
                    //TxtAppDate.Value = Convert.ToString(dr["APPDATE"]);
                    //TxtPolNo.Text = Convert.ToString(dr["POLICYNO"]);
                    //TxtPremium.Text = Convert.ToString(dr["POLICYPREMIUM"]);

                    Int32 result = 0;
                    Int32.TryParse(dr["DEPENDANTS_NO"].ToString(), out result);
                    //txtNoOfDependant.Text = result.ToString();

                    //txtNoOfDependant.Enabled = false;
                    string poltype = Convert.ToString(dr["POLICYTYPE"]);
                    string corp = Convert.ToString(dr["CORPORATE"]);
                    if (DdlCorporate.Items.FindByValue(corp) != null)
                    {
                        DdlCorporate.ClearSelection();
                        DdlCorporate.Items.FindByValue(corp).Selected = true;
                    }

                    corp = Convert.ToString(dr["INSCOMPCODE"]);
                    if (DdlInscomp.Items.FindByValue(corp) != null)
                    {
                        DdlInscomp.ClearSelection();
                        DdlInscomp.Items.FindByValue(corp).Selected = true;
                        DdlInscomp.Enabled = false;
                    }
                    else
                    {
                        FillInscompByPolicy();
                    }
                    FillPolicyProduct();
                    if (DdlPolicyType.Items.FindByValue(poltype) != null)
                    {
                        DdlPolicyType.ClearSelection();
                        DdlPolicyType.Items.FindByValue(poltype).Selected = true;
                        DdlPolicyType.Enabled = false;
                    }
                    TxtSumAssured.Text = Convert.ToString(dr["POLSUM_ASSURED"]);

                    string memtype = Convert.ToString(dr["MEMBTYPE"]);
                    if (RblMemType.Items.FindByText(memtype) != null)
                    {
                        RblMemType.ClearSelection();
                        RblMemType.Items.FindByText(memtype).Selected = true;
                    }



                    TxtEmpNo.Text = Convert.ToString(dr["EMP_NO"]);


                    txtFromDate.Value = Convert.ToString(dr["POLICY_SDATE"]);
                    txtToDate.Value = Convert.ToString(dr["POLICY_CLOSEDATE"]);
                    TxtPaidDate.Value = Convert.ToString(dr["FIRST_PREMDATE"]);

                    string frequency = Convert.ToString(dr["PREM_FREQUENCY"]);
                    if (DdlFrequency.Items.FindByText(frequency) != null)
                    {
                        DdlFrequency.ClearSelection();
                        DdlFrequency.Items.FindByText(frequency).Selected = true;
                    }

                    TxtPolRemark.Text = Convert.ToString(dr["POLICY_REMARKS"]);

                    string branch = Convert.ToString(dr["BRANCHCODE"]);
                    if (DdlBranch.Items.FindByValue(branch) != null)
                    {
                        DdlBranch.Items.FindByValue(branch).Selected = true;
                        FillAgent();
                    }

                    string agent = Convert.ToString(dr["AGENTCODE"]);
                    if (Ddlagent.Items.FindByValue(agent) != null)
                    {
                        Ddlagent.Items.FindByValue(agent).Selected = true;
                    }
                    if (Ddlagent.Items.Count > 0)
                    {
                        TxtAgentMob.Text = Convert.ToString(dr["AGENT_MOB"]);
                    }

                    txtFromDate.Disabled = true;
                    txtToDate.Disabled = true;
                    //TxtPolNo.Enabled = false;
                    //TxtPremium.Enabled = false;
                    TxtSumAssured.Enabled = false;
                    TxtEmpNo.Enabled = false;
                    TxtPaidDate.Disabled = true;
                    DdlFrequency.Enabled = false;
                    RblMemType.Enabled = false;
                    DdlCorporate.Enabled = false;

                    bool isPhoto = false;
                    if (dr["MEMB_PHOTO"].ToString().Length > 3)
                    {
                        lblPhoto.Text = dr["MEMB_PHOTO"].ToString();

                        byte[] returnFile = fBAL.downloadFiles("ENROLLMENT", dr["MEMB_PHOTO"].ToString());
                        if (returnFile != null)
                        {
                            string base64 = Convert.ToBase64String(returnFile);
                            string imgSrc = String.Format("data:image/gif;base64,{0}", base64);
                            //userimage.Src = imgSrc;
                            isPhoto = true;
                        }
                    }
                    if (isPhoto == false)
                    {
                        //string isPhotoExist = getPhoto(TxtPolNo.Text);
                        //if (isPhotoExist.Length > 2)
                        //    userimage.Src = QueryStringModule.Encrypt("MemberImage.ashx?URN=" + TxtPolNo.Text);
                        //else
                        //    userimage.Visible = false;
                    }
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillZone()
    {
        DataTable zonedt = null;
        try
        {
            //objZoneBAL = new ZoneBAL();
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                //objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DdlBranchZone.Items.Insert(i, "Select Branch Zone");
            DdlBranchZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DdlBranchZone.Items.Insert(i + 1, Zonename[i]);
                        DdlBranchZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = "";// objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DdlBranchZone.DataSource = zonedt;
                DdlBranchZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DdlBranchZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DdlBranchZone.DataBind();
                DdlBranchZone.Items.Insert(0, "Select Branch Zone");
                DdlBranchZone.Items[0].Value = "0";
            }
        }
        finally
        {
            //objZoneBAL = null;
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private void FillBranch()
    {
        DataTable branchdt = null;
        DataTable newdt = null;
        try
        {
            //objBranchBAL = new PayerBranchBAL();
            DdlBranch.Items.Clear();
            string branchzone = DdlBranchZone.SelectedItem.Text;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = entitycode + "_PayerBranches";
            if (Cache[cachekey] == null)
            {
                //objBranchBAL.GetPayerBranches(entitycode);
            }
            branchdt = (DataTable)Cache[cachekey];
            if (branchdt != null)
            {
                DataRow[] newrow = branchdt.Select("BRANCH_ZONE='" + branchzone + "'");
                newdt = branchdt.Clone();
                foreach (DataRow row in newrow)
                {
                    newdt.ImportRow(row);
                }
                if (newdt.Rows.Count > 0)
                {
                    DdlBranch.DataSource = newdt;
                    DdlBranch.DataTextField = Convert.ToString(newdt.Columns["BRANCHNAME"]);
                    DdlBranch.DataValueField = Convert.ToString(newdt.Columns["BRANCHCODE"]);
                    DdlBranch.DataBind();
                }
            }
            DdlBranch.Items.Insert(0, "Select Branch");
            DdlBranch.Items[0].Value = "0";
        }
        finally
        {
            //objBranchBAL = null;
            if (branchdt != null) branchdt.Dispose();
            if (newdt != null) newdt.Dispose();
        }
    }

    private void FillAgent()
    {
        //objAgentBAL = new PayerNewAgentBAL();
        DataTable dt = null;
        try
        {
            string branchcode = DdlBranch.SelectedValue.Trim();
            dt = new DataTable();
            //dt = objAgentBAL.FillAgent(branchcode);

            Ddlagent.DataSource = dt;
            Ddlagent.DataValueField = dt.Columns[0].ToString();
            Ddlagent.DataTextField = dt.Columns[1].ToString();
            Ddlagent.DataBind();

            Ddlagent.Items.Insert(0, "DIRECT");
            Ddlagent.Items[0].Value = "DIRECT";
        }
        finally
        {
            //objAgentBAL = null;
            if (dt != null) dt.Dispose();
        }
    }

    private void FillPolicyProduct()
    {
        /* This Method is Used to Get Insurance Company Based Policy Product and Bind in to Policy Product DropDown List. */
        //objPolicyBAL = new PolicyBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string InsComp = "";
        string condQuery = "";
        DataTable poldt = null;
        try
        {
            if (DdlInscomp.SelectedIndex > 0)
            {
                condQuery = " AND INSCOMP_CODE=? ";

                InsComp = DdlInscomp.SelectedValue;
                poldt = new DataTable();
                //poldt = objPolicyBAL.FillPolicyProduct(entitycode, InsComp, condQuery);
                DdlPolicyType.Items.Clear();
                DdlPolicyType.DataSource = poldt;
                DdlPolicyType.DataTextField = poldt.Columns[1].ToString();
                DdlPolicyType.DataValueField = poldt.Columns[0].ToString();
                DdlPolicyType.DataBind();
                DdlPolicyType.Items.Insert(0, "Select Policy");
                DdlPolicyType.Items[0].Value = "0";
            }
            else
            {
                DdlPolicyType.Items.Clear();
                DdlPolicyType.Items.Insert(0, new ListItem("Select Policy", "0"));
            }
        }
        finally
        {
            //objPolicyBAL = null;
        }
    }


    private string GetPremiumDueDates()
    {
        string frequency = DdlFrequency.SelectedItem.Text.Trim();
        string result = txtFromDate.Value.Trim();
        CultureInfo culture = new CultureInfo("ru-RU");
        int cnt = 0;

        if (frequency.Equals("One Time"))
        {
            return result;
        }
        else if (frequency.Equals("Yearly"))
        {
            cnt = 12;
        }
        else if (frequency.Equals("Half Yearly"))
        {
            cnt = 6;
        }
        else if (frequency.Equals("Quarterly"))
        {
            cnt = 3;
        }
        else if (frequency.Equals("Monthly"))
        {
            cnt = 1;
        }
        string startdate = txtFromDate.Value.Trim();
        string enddate = txtToDate.Value.Trim();

        DateTime sdate = Convert.ToDateTime(startdate, culture);
        DateTime edate = Convert.ToDateTime(enddate, culture);
        DateTime duedate;

        for (int i = 0; i < 400; i++)
        {
            duedate = sdate.AddMonths(cnt);
            sdate = duedate;

            if (DateTime.Compare(duedate, edate) <= 0)
            {
                result = result + "|" + duedate.ToString("dd/MM/yyyy");
            }
            else
            {
                break;
            }
        }

        if (result.Length > 4000)
        {
            result = result.Substring(0, 4000);
        }
        return result;
    }

    private bool FinalValidation_Create()
    {
        bool objResponse = false;
        try
        {
            BIS_MemberDetails_Model objModel_MemberDtls = new BIS_MemberDetails_Model();
            string strResponse = string.Empty;
            if (GridView1.Rows.Count > 0)
            {
                List<BIS_MemberRegistrationDetails> objListMemberDtls = new List<BIS_MemberRegistrationDetails>();
                foreach (GridViewRow row in GridView1.Rows)
                {
                    BIS_MemberRegistrationDetails objMemberDtls = new BIS_MemberRegistrationDetails();
                    //objMemberDtls.Member_Seq_ID = GV_MemberDetails.DataKeys[row.RowIndex].Values["Family_ID"].ToString() ?? null;
                    objMemberDtls.Member_Registration_no = GridView1.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString() ?? null;
                    objMemberDtls.Member_Name = GridView1.DataKeys[row.RowIndex].Values["MEMBER_NAME"].ToString() ?? null;
                    objMemberDtls.FatherSpouse_Name = GridView1.DataKeys[row.RowIndex].Values["FATHER_NAME"].ToString() ?? null;
                    objMemberDtls.Source_Type = GridView1.DataKeys[row.RowIndex].Values["SOURCE_TYPE"].ToString() ?? null;
                    objMemberDtls.Source_ID = GridView1.DataKeys[row.RowIndex].Values["SOURCE_ID"].ToString() ?? null;
                    objMemberDtls.Ration_Card_Type = null;// Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values["Ration_Card_Type"] ?? null);
                    objMemberDtls.Family_ID = GridView1.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString() ?? null;
                    objMemberDtls.Mother_Name = GridView1.DataKeys[row.RowIndex].Values["MOTHER_NAME"].ToString() ?? null;
                    DateTime FormattedDOB; int FormattedAge = 0;
                    if (DateTime.TryParseExact(GridView1.DataKeys[row.RowIndex].Values["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                    {
                        objMemberDtls.DateOfBirth = FormattedDOB;
                        FormattedAge = DateTime.Now.Year - FormattedDOB.Year;
                    }
                    else
                    {
                        objMemberDtls.DateOfBirth = null;
                    }
                    objMemberDtls.Age = FormattedAge;// Convert.ToInt32(GV_MemberDetails.DataKeys[row.RowIndex].Values["Age"] ?? null);
                    objMemberDtls.District_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["DISTRICT_CODE"] ?? null);
                    objMemberDtls.Village_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["VILLAGE_CODE"] ?? null);
                    objMemberDtls.Member_Address = GridView1.DataKeys[row.RowIndex].Values["ADDRESS"].ToString() ?? null;
                    objMemberDtls.Gender = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["GENDER_CODE"] ?? null);
                    objMemberDtls.Relation = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["RELATION_CODE"] ?? null);
                    objMemberDtls.Mobile_no = GridView1.DataKeys[row.RowIndex].Values["MOBILE_NO"].ToString() ?? null;
                    objMemberDtls.Aadhar_no = GridView1.DataKeys[row.RowIndex].Values["AADHAAR_NO"].ToString() ?? null;
                    objMemberDtls.Member_Address1 = "";// GV_MemberDetails.DataKeys[row.RowIndex].Values["Member_Address1"].ToString() ?? null;
                    objMemberDtls.Member_Address2 = "";//GV_MemberDetails.DataKeys[row.RowIndex].Values["Member_Address2"].ToString() ?? null;
                    objMemberDtls.Block_ID = Convert.ToInt32(GridView1.DataKeys[row.RowIndex].Values["BLOCK_CODE"] ?? null);
                    objMemberDtls.PinCode = GridView1.DataKeys[row.RowIndex].Values["PINCODE"].ToString() ?? null;
                    //Other Fields
                    //objMemberDtls.Source_Type = null;
                    objMemberDtls.State_ID = Convert.ToInt32(32);
                    objMemberDtls.Verification_Date = null;
                    objMemberDtls.Expiry_Dates = null;
                    objMemberDtls.Verification_Mode = Convert.ToInt32(0);
                    objMemberDtls.PMJAY_ID = null;
                    objMemberDtls.ABHA_ID = null;
                    objMemberDtls.MUHCS_ID = null;
                    objMemberDtls.Premium_Paid = 1000;
                    objMemberDtls.Designation = 1;
                    objMemberDtls.Date_of_Appointment = null;
                    objMemberDtls.Pay_Level = 1;
                    objMemberDtls.Insurance_wallet = 1000;
                    objMemberDtls.Approved_By_ISA = null;
                    objMemberDtls.Approved_Date_ISA = null;
                    objMemberDtls.Approved_By_SHA = null;
                    objMemberDtls.Approved_Date_SHA = null;
                    objMemberDtls.IPNO = Lbl_AT_IPAddress.Text.Trim();//GV_MemberDetails.DataKeys[row.RowIndex].Values[""].ToString() ?? null;
                    objMemberDtls.Created_by = Convert.ToString(Session["userid"]);
                    objMemberDtls.Created_Date = DateTime.Parse(DateTime.Now.ToString());
                    objMemberDtls.IsVarifyied = 0;
                    objMemberDtls.Verified_by = null;
                    objMemberDtls.Verified_Date = null;
                    objMemberDtls.actiontype = "insert";
                    // Assuming objMemberDtls.Attachments is of type List<BIS_MemberAttachmentDetails>
                    objMemberDtls.Attachments = _attachmentTable
                        .Where(kvp => kvp.Value.FamilyID == GridView1.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString()
                        && kvp.Value.MemberID == GridView1.DataKeys[row.RowIndex].Values["SOURCE_ID"].ToString())
                        .Select(kvp => new BIS_MemberAttachmentDetails
                        {
                            Category_Type = kvp.Value.CategoryType,
                            Member_FileType = kvp.Value.FileType,
                            Member_Filename = kvp.Value.FileName,
                            Member_FilePath = kvp.Value.FilePath,
                            Member_FileStatus = kvp.Value.FileStatus,
                            Member_Comments = kvp.Value.FileComments
                        })
                        .ToList();
                    objListMemberDtls.Add(objMemberDtls);
                    //dynamic objResponse = JsonConvert.DeserializeObject(strResponse);
                    //JObject objResponse = JObject.Parse(strResponse);
                    //string responseCode = objResponse["ResponseCode"].ToString();
                    //if (responseCode == "OK")
                    //{
                    //    ShowMessage("","","","Beneficiary Registration Completed Successfully";
                    //}
                }
                strResponse = objModel_MemberDtls.BIS_ValidateMemberDetails_Create(objListMemberDtls);
                if (strResponse.ToLower().Contains("success"))
                {
                    if (Ddl_Category.SelectedValue == "5")
                    {
                        objResponse = true;
                        //if (Lbl_UTRNumber.Text.Trim() == "")
                        //{
                        //    objResponse = false;
                        //}
                        //else
                        //{
                        //    objResponse = true;
                        //}
                    }
                    else
                    {
                        objResponse = true;
                    }
                }
                else
                {
                    //Lblmsg.Text = strResponse;
                    objResponse = false;
                }
            }
            else
            {
                if (Ddl_Category.SelectedValue == "")
                {
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    ShowMessage("", "", "", "Please select category");
                    objResponse = false;
                }
                else if (GV_MemberDetails.Rows.Count == 0)
                {
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    ShowMessage("", "", "", "Member details should not be empty");
                    objResponse = false;
                }

            }
        }
        catch (Exception Ex)
        {

        }
        return objResponse;
    }
    private bool FinalValidation_Verify()
    {
        bool objResponse = false;
        BIS_MemberRegistrationDetails objMemberDtls = new BIS_MemberRegistrationDetails();
        BIS_MemberDetails_Model objModel_MemberDtls = new BIS_MemberDetails_Model();
        string strResponse = string.Empty;
        if (GV_MemberDetails.Rows.Count > 0)
        {
            foreach (GridViewRow row in GV_MemberDetails.Rows)
            {
                objMemberDtls.Member_Seq_ID = row.Cells[1].Text.Trim() ?? string.Empty;
                objMemberDtls.Member_Registration_no = row.Cells[2].Text.Trim() ?? string.Empty;
                objMemberDtls.Member_Name = row.Cells[3].Text.Trim() ?? string.Empty;
                objMemberDtls.FatherSpouse_Name = row.Cells[4].Text.Trim().Replace("&nbsp;", "") ?? string.Empty;
                //objMemberDtls.Gender = row.Cells[16].Text.Trim() ?? string.Empty;
                //objMemberDtls.Relation = row.Cells[17].Text.Trim() ?? string.Empty;
                objMemberDtls.Mobile_no = row.Cells[18].Text.Trim() ?? string.Empty;
                objMemberDtls.Aadhar_no = row.Cells[19].Text.Trim() ?? string.Empty;
                objMemberDtls.Family_ID = row.Cells[1].Text.Trim() ?? string.Empty;
                //objMemberDtls.Ration_Card_Type = row.Cells[6].Text.Trim() ?? string.Empty;
                //objMemberDtls.Source_Type = "1";
                //objMemberDtls.Source_Type = row.Cells[5].Text.Trim() ?? string.Empty;
                //objMemberDtls.State_ID = "32";
                //objMemberDtls.District_ID = row.Cells[11].Text.Trim() ?? string.Empty;
                //objMemberDtls.Block_ID = row.Cells[22].Text.Trim() ?? string.Empty;
                //objMemberDtls.Village_ID = row.Cells[12].Text.Trim() ?? string.Empty;
                objMemberDtls.Member_Address = row.Cells[13].Text.Trim() ?? string.Empty;
                objMemberDtls.Member_Address1 = row.Cells[20].Text.Trim() ?? string.Empty;
                objMemberDtls.Member_Address2 = row.Cells[21].Text.Trim() ?? string.Empty;
                objMemberDtls.PinCode = row.Cells[23].Text.Trim() ?? string.Empty;
                objMemberDtls.Verification_Date = DateTime.Parse(DateTime.Now.ToString());
                objMemberDtls.Expiry_Dates = DateTime.Parse(DateTime.Now.ToString());
                //objMemberDtls.Verification_Mode = "1";
                objMemberDtls.PMJAY_ID = "";
                objMemberDtls.ABHA_ID = "";
                objMemberDtls.MUHCS_ID = "";
                //objMemberDtls.Premium_Paid = "2500.00";
                //objMemberDtls.Designation = "1";
                objMemberDtls.Date_of_Appointment = DateTime.Parse(DateTime.Now.ToString());
                //objMemberDtls.Pay_Level = "1";
                //objMemberDtls.Insurance_wallet = "0.00";
                objMemberDtls.Approved_By_ISA = "";
                objMemberDtls.Approved_Date_ISA = DateTime.Parse(DateTime.Now.ToString());
                objMemberDtls.Approved_By_SHA = "";
                objMemberDtls.Approved_Date_SHA = DateTime.Parse(DateTime.Now.ToString());
                objMemberDtls.IPNO = "192.1.1.0";
                objMemberDtls.Created_by = "";
                objMemberDtls.Created_Date = DateTime.Parse(DateTime.Now.ToString());
                //objMemberDtls.IsVarifyied = "0";

                //strResponse = objModel_MemberDtls.BIS_ValidateMemberDetails_Create(objMemberDtls);
                if (strResponse.ToLower().Contains("success"))
                {
                    objResponse = true;
                }
                else
                {
                    //Lblmsg.Text = strResponse;
                    objResponse = false;
                }
            }
        }
        return objResponse;
    }
    //private bool FinalValidation_VerifySearch()
    //{


    //    if (!(txtEnrollmentID.Text.Trim().Length > 0 || txtURN.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtName.Text.Trim().Length > 0 || Ddl_vGender.SelectedIndex > 0 || txtMobile.Text.Trim().Length > 0 || Ddl_vDistrict.SelectedIndex > 0 || Ddl_vVillage.SelectedIndex > 0 || Ddl_vBlock.SelectedIndex > 0))
    //    {
    //        ShowMessage("", "", "For the search, please enter at least one value.", "");
    //        return false;
    //    }

    //    //if (txtURN.Text.Trim().Length > 0 && txtURN.Text.Trim().Length != 22)
    //    //{
    //    //    ShowMessage("","","","URN should be 22 digit";
    //    //    return false;
    //    //}

    //    //if (txtURN.Text.Trim().Length == 22 && IsNumeric(txtURN.Text.Trim()) == false)
    //    //{
    //    //    ShowMessage("","","","URN should be Integer";
    //    //    return false;
    //    //}

    //    if (txtMobile.Text.Trim().Length > 0 && txtMobile.Text.Trim().Length != 10)
    //    {
    //        ShowMessage("", "", "", "Mobile no should be 10 digit");
    //        return false;
    //    }

    //    if (txtMobile.Text.Trim().Length == 10 && IsNumeric(txtMobile.Text.Trim()) == false)
    //    {
    //        ShowMessage("", "", "", "Mobile no should be integer");
    //        return false;
    //    }


    //    return true;
    //}
    private bool Validation_VerifySearch()
    {
        if (Ddl_VCategory.SelectedValue.Trim() == "")
        {
            ShowMessage("", "", "Please select search by.", "");
            return false;
        }
        if (Txt_VRefID.Text.Trim().Length >= 0 && Txt_VRefID.Text.Trim().Length < 3)
        {
            ShowMessage("", "", "Search by value should be greater then or equal to 3 digit.", "");
            return false;
        }
        return true;
    }

    private bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    private void fillpolicyenddate()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string policy_enddate = "";
        string policy_startdateval = "";
        string policy_enddateval = "";
        ViewState["policystart"] = "";
        string mempol_sdate = txtFromDate.Value.ToString();
        string mempol_edate = txtToDate.Value.ToString();
        DateTime startdate = new DateTime();
        DateTime enddateval = new DateTime();
        DataTable dt = null;
        try
        {
            //objPolicyBAL = new PolicyBAL();

            if (mempol_sdate != "")
            {
                startdate = DateTime.ParseExact(mempol_sdate, "dd/MM/yyyy", null);
            }
            if (mempol_edate != "")
            {
                enddateval = DateTime.ParseExact(mempol_edate, "dd/MM/yyyy", null);
            }


            string policy_no = DdlPolicyType.SelectedValue.ToString();

            dt = new DataTable();
            //dt = objPolicyBAL.fillpolicyenddate(entitycode, policy_no);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                policy_enddateval = dr["POLICY_EDATE"].ToString();
                policy_startdateval = dr["POLICY_SDATE"].ToString();
                txtexpired.Value = policy_enddateval;



                DateTime policy_startdate = DateTime.ParseExact(policy_startdateval, "dd/MM/yyyy", null);
                DateTime policy_enddate1 = DateTime.ParseExact(policy_enddateval, "dd/MM/yyyy", null);


                if (startdate < policy_startdate || startdate > policy_enddate1)
                {
                    ViewState["policystart"] = "fail";
                }
            }
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception ." + ex.ToString());
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    //private void mainmemberpolicydate(string mempol_sdate, string mempol_edate)
    //{
    //    string entitycode = Convert.ToString(Session["entitycode"]);
    //    string policy_startdateval = "";
    //    string policy_enddateval = "";
    //    ViewState["mainmemb_policydate"] = "";
    //    DateTime startdate = new DateTime();
    //    DateTime enddateval = new DateTime();
    //    DataTable dt = null;

    //    if (mempol_sdate != "")
    //    {
    //        startdate = DateTime.ParseExact(mempol_sdate, "dd/MM/yyyy", null);
    //    }
    //    if (mempol_edate != "")
    //    {
    //        enddateval = DateTime.ParseExact(mempol_edate, "dd/MM/yyyy", null);
    //    }
    //    string policy_no = TxtPolNo.Text.ToString();

    //    dt = new DataTable();
    //    dt = objPolicyBAL.mainmemberpolicydate(entitycode, policy_no);
    //    if (dt.Rows.Count > 0)
    //    {
    //        DataRow dr = dt.Rows[0];
    //        policy_enddateval = dr["POLICY_CLOSEDATE1"].ToString();
    //        policy_startdateval = dr["POLICY_SDATE1"].ToString();
    //        txtexpired.Value = policy_enddateval;



    //        DateTime policy_startdate = DateTime.ParseExact(policy_startdateval, "dd/MM/yyyy", null);
    //        DateTime policy_enddate1 = DateTime.ParseExact(policy_enddateval, "dd/MM/yyyy", null);


    //        if (startdate < policy_startdate || startdate > policy_enddate1 || enddateval > policy_enddate1)
    //        {
    //            ViewState["mainmemb_policydate"] = "fail";
    //        }
    //    }
    //}

    private void DisplayEkycValues(string XmlData)
    {
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(XmlData);

        XmlElement root = doc.DocumentElement;
        string name = root.Attributes["Name"].InnerText;
        string DOB = root.Attributes["DOB"].InnerText;
        string Gender = root.Attributes["Gender"].InnerText;
        string Phone = root.Attributes["Phone"].InnerText;
        string Email = root.Attributes["Email"].InnerText;
        string CO = root.Attributes["CO"].InnerText;
        string Houseno = root.Attributes["Houseno"].InnerText;
        string Street = root.Attributes["Street"].InnerText;
        string Landmark = root.Attributes["Landmark"].InnerText;
        string Locality = root.Attributes["Locality"].InnerText;
        string Village = root.Attributes["Village"].InnerText;
        string Post = root.Attributes["Post"].InnerText;
        string Distict = root.Attributes["Distict"].InnerText;
        string Subdistict = root.Attributes["Subdistict"].InnerText;
        string State = root.Attributes["State"].InnerText;
        string PinCode = root.Attributes["PinCode"].InnerText;
        //string Photo = root.Attributes["Photo"].InnerText;
        //string Pdf = root.Attributes["Pdf"].InnerText;

        //TxtMemName.Text = name;
        //TxtDob.Value = DOB;
        //Txt_MobileNo.Text = Phone;
        //TxtEmail.Text = Email;

        //TxtPin.Text = PinCode;
    }
    #endregion   

    public Dictionary<string, string> PageControls_Encode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                //    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                //    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }

    private void FillMemberDeatails(string strType)
    {
        string result = string.Empty;
        DataTable MembDt = new DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string cachekey = "PayerMembIbx_" + Session.SessionID;
            string flage = string.Empty;
            if (strType.ToLower() == "load")
            {
                result = objModel_Member.BIS_Fetch_MembersVerification(entitycode, ViewState["NewEnrollmentID"].ToString(), "", "", "", 0, "", 0, 0, 0, "", "Y", Session["BISLoginType"].ToString(), Session["userid"].ToString(), "", "", out MembDt);
                flage = "C";

            }
            else
            {
                result = objModel_Member.BIS_Fetch_MembersVerification(entitycode, "", "", "", "", 0, "", 0, 0, 0, "", "", Session["BISLoginType"].ToString(), Session["userid"].ToString(), Ddl_VCategory.SelectedValue, Txt_VRefID.Text.ToString(), out MembDt);
                flage = "V";
            }
            if (MembDt != null)
            {
                if (flage == "C")
                {
                    if (MembDt.Rows.Count > 0)
                    {
                        ViewState["MemberDetails"] = MembDt;
                        GV_MemberDetails_BindData("C");
                        //Vignesh {Bind Payment Part after Enrollment Submit}
                        if (strType.ToLower() == "load")
                        {
                            DataTable DtPayment = new DataTable();
                            string strResponse = objModel_Member.BIS_FetchMemberPaymentDetails(MembDt.Rows[0]["Payment_Refid"].ToString(), "", "", out DtPayment);
                            if (strResponse.ToLower() == "success")
                            {
                                if (DtPayment.Rows.Count > 0)
                                {
                                    Lbl_UTRNumber.Text = DtPayment.Rows[0]["PAYMENT_REF_NUMBER"].ToString();
                                    Lbl_PaymentDate.Text = Convert.ToDateTime(DtPayment.Rows[0]["PAYMENT_DATETIME"].ToString()).ToString("dd/MM/yyyy HH:mm");
                                    Lbl_PaymentAmount.Text = DtPayment.Rows[0]["PAYMENT_AMOUNT"].ToString();
                                    try
                                    {
                                        if (Rbl_PaymentMode.Items.FindByValue(DtPayment.Rows[0]["PAYMENT_TYPE"].ToString()) != null)
                                        {
                                            Lbl_DebitedFrom.Text = Rbl_PaymentMode.Items.FindByValue(DtPayment.Rows[0]["PAYMENT_TYPE"].ToString()).Text.Trim();
                                        }
                                        else
                                        {
                                            Lbl_DebitedFrom.Text = DtPayment.Rows[0]["PAYMENT_TYPE"].ToString();
                                        }
                                    }
                                    catch
                                    {

                                    }
                                    Lbl_AT_UserID.Text = DtPayment.Rows[0]["USERID"].ToString();
                                    Lbl_AT_TimeStamp.Text = Convert.ToDateTime(DtPayment.Rows[0]["PAYMENT_DATETIME"].ToString()).ToString("dd/MM/yyyy HH:mm");
                                    Lbl_AT_IPAddress.Text = DtPayment.Rows[0]["IP_ADDRESS"].ToString();
                                    Lbl_PlanSelected.Text = DtPayment.Rows[0]["PLAN_DESCRIPTION"].ToString();
                                    //Div_PaymentDetails.Visible = true;
                                    Div_Plan.Visible = false;
                                    Div_PaymentDetails.Style.Remove("display");
                                    Div_PaymentDetails.Visible = true;
                                    Div_AuditTrial.Style.Remove("display");
                                    Div_AuditTrial.Visible = true;
                                }
                            }
                        }
                        else
                        {
                            Div_Plan.Visible = false;
                            Div_PaymentDetails.Visible = false;
                            Div_AuditTrial.Visible = false;
                        }
                    }
                    else
                    {
                        ViewState["MemberDetails"] = null;
                        GV_MemberDetails_BindData("C");
                        ShowMessage("", "There are no records to display.", "", "");
                    }
                }
                else
                {
                    if (MembDt.Rows.Count > 0)
                    {
                        ViewState["MemberDetails"] = MembDt;
                        GV_MemberDetails_BindData("V");
                        //Vignesh {Bind Payment Part after Enrollment Submit}
                        if (strType.ToLower() == "load")
                        {
                            DataTable DtPayment = new DataTable();
                            string strResponse = objModel_Member.BIS_FetchMemberPaymentDetails(MembDt.Rows[0]["Payment_Refid"].ToString(), "", "", out DtPayment);
                            if (strResponse.ToLower() == "success")
                            {
                                if (DtPayment.Rows.Count > 0)
                                {
                                    Lbl_UTRNumber.Text = DtPayment.Rows[0]["PAYMENT_REF_NUMBER"].ToString();
                                    Lbl_PaymentDate.Text = Convert.ToDateTime(DtPayment.Rows[0]["PAYMENT_DATETIME"].ToString()).ToString("dd/MM/yyyy HH:mm");
                                    Lbl_PaymentAmount.Text = DtPayment.Rows[0]["PAYMENT_AMOUNT"].ToString();
                                    try
                                    {
                                        if (Rbl_PaymentMode.Items.FindByValue(DtPayment.Rows[0]["PAYMENT_TYPE"].ToString()) != null)
                                        {
                                            Lbl_DebitedFrom.Text = Rbl_PaymentMode.Items.FindByValue(DtPayment.Rows[0]["PAYMENT_TYPE"].ToString()).Text.Trim();
                                        }
                                        else
                                        {
                                            Lbl_DebitedFrom.Text = DtPayment.Rows[0]["PAYMENT_TYPE"].ToString();
                                        }
                                    }
                                    catch
                                    {

                                    }
                                    Lbl_AT_UserID.Text = DtPayment.Rows[0]["USERID"].ToString();
                                    Lbl_AT_TimeStamp.Text = Convert.ToDateTime(DtPayment.Rows[0]["PAYMENT_DATETIME"].ToString()).ToString("dd/MM/yyyy HH:mm");
                                    Lbl_AT_IPAddress.Text = DtPayment.Rows[0]["IP_ADDRESS"].ToString();
                                    Lbl_PlanSelected.Text = DtPayment.Rows[0]["PLAN_DESCRIPTION"].ToString();
                                    //Div_PaymentDetails.Visible = true;
                                    Div_Plan.Visible = false;
                                    Div_PaymentDetails.Style.Remove("display");
                                    Div_PaymentDetails.Visible = true;
                                    Div_AuditTrial.Style.Remove("display");
                                    Div_AuditTrial.Visible = true;
                                }
                            }
                        }
                        else
                        {
                            Div_Plan.Visible = false;
                            Div_PaymentDetails.Visible = false;
                            Div_AuditTrial.Visible = false;
                        }
                    }
                    else
                    {
                        ViewState["MemberDetails"] = null;
                        GV_MemberDetails_BindData("V");
                        ShowMessage("", "There are no records to display.", "", "");
                    }
                }
               
            }
            else
            {
                ViewState["MemberDetails"] = null;
                GV_MemberDetails_BindData("V");
                ShowMessage("", "There are no records to display.", "", "");
            }
            Upl_Member.Update();
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "It seems there is an exception. please notify the it team." + Ex.ToString());
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }
    protected void GridMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[1].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
            catch (HttpException ex)
            {
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
            finally
            {
            }
        }
    }

    protected void BtnAdd_Click(object sender, EventArgs e)
    {
        string memberid = QueryStringModule.DecryptParam("memberid", Convert.ToString(Request.QueryString["memberid"]));
        string zone = DdlBranchZone.SelectedIndex > 0 ? DdlBranchZone.SelectedItem.Text.Trim() : string.Empty;
        try
        {
            string url = QueryStringModule.Encrypt("BeneficiaryTypeChange.aspx?memberid=" + memberid + "&zone=" + zone);
            Response.Redirect(url);
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be network exception. please inform the it team.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception. please inform the it team." + ex.Message);
        }
    }



    private bool IsInteger(String text)
    {
        Int32 result;
        return (Int32.TryParse(text, out result));
    }

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }

    protected void lbFile1_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton b = (LinkButton)sender;
            string filename = b.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lbFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); Lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("lbFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("ENROLLMENT", filename);
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                ShowMessage("", "", "", "The server is busy. please download the file after sometime.");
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
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "This file does not exist.");
        }
    }

    //private string getPhoto(string urn)
    //{
    //    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    //    string ImageData = null;
    //    OleDbCommand cmd = new OleDbCommand("USP_memberPhotograph", conn);
    //    cmd.CommandType = System.Data.CommandType.StoredProcedure;
    //    cmd.Parameters.AddWithValue("@urn", urn);
    //    conn.Open();
    //    OleDbDataReader odr = cmd.ExecuteReader();
    //    if (odr.Read())
    //    {
    //        ImageData = Convert.ToString(odr["familyphotograph"]);
    //    }
    //    odr.Close();
    //    cmd.Dispose();
    //    conn.Close();
    //    conn.Dispose();
    //    return ImageData;
    //}

    protected void ddlTaluk_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Session["entitycode"].ToString();
            string DistrictCode = DdlDistrict.SelectedItem.Value;
            string talukCode = "";// ddlTaluk.SelectedItem.Value;
            FillVillage(entitycode, DistrictCode, talukCode);
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be problem in network connectivity. please try again.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
            ShowMessage("", "", "", "There seems to be an exception. please inform the it team." + ex.Message);
        }
    }

    private void FillVillage(string entitycode, string DistrictCode, string talukCode)
    {
        MasterVillageBAL objVillageBAL = null;
        DataTable dt = null;
        try
        {
            objVillageBAL = new MasterVillageBAL();
            string cachekey = entitycode + "_PayerVillage_" + DistrictCode + "_" + talukCode;
            if (Cache[cachekey] == null)
            {
                objVillageBAL.GetPayerVillageByTaluk(entitycode, DistrictCode, talukCode);
            }
            dt = new DataTable();
            dt = (DataTable)Cache[cachekey];

            ddlVillage.Items.Clear();
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlVillage.DataSource = dt;
                    ddlVillage.DataTextField = Convert.ToString(dt.Columns[0]);
                    ddlVillage.DataValueField = Convert.ToString(dt.Columns[1]);
                    ddlVillage.DataBind();
                }
            }
            ddlVillage.Items.Insert(0, "Select Village");
            ddlVillage.Items[0].Value = "0";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objVillageBAL != null)
                objVillageBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void Txt_AadhaarNo_BIS5_TextChanged(object sender, EventArgs e)
    {
        bool objIsPMJAYBeneficiary = false;
        bool objIsEnrolled_AA = false;
        DataTable DtResponse = new DataTable();
        objIsPMJAYBeneficiary = IsPMJAY_Details(string.Empty, Txt_AadhaarNo_BIS5.Text.Trim(), out DtResponse);
        objIsEnrolled_AA = IsPMUHCS_Details(Txt_AadhaarNo_BIS5.Text.Trim(), "Aadhar");
        if (objIsPMJAYBeneficiary)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Existing pmjay beneficiaries, can not be enrolled under contributory.");
        }
        else if (objIsEnrolled_AA)
        {
            //Display Enrollment ID & Member Details
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Enrollment process completed for this aadhaar number.");
        }
        else
        {
            Txt_AadhaarNo_BIS5.Enabled = false;
            Btn_Aadhaar_Search_BIS5.Enabled = false;
            Rbl_RationCardHolder.SelectedValue = "Y";
            Rbl_RationCardHolder.Enabled = false;
            Txt_RationCardNo_BIS5.Enabled = true;
            ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
            ShowMessage("", "Please enter rationcard number to fetch details from nfsa/non-nfsa.", "", "");
        }
    }

    private bool IsPMJAY_Details(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        //Need to Implement the logic for Check PMJAY Beneficiary
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "PMJAY", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }

    private bool IsPMUHCS_Details(string strCardID, string strCardType)
    {
        //Need to Implement the logic for Check PMJAY Beneficiary
        bool bRsaponse = objModel_Member.BIS_CheckRationCardInMUCHS(strCardID, strCardType);
        return bRsaponse;
    }
    private bool IsEnrolled_Details(string strMobileNo, string strCardType)
    {
        //Need to Implement the logic for Check PMJAY Beneficiary
        bool bRsaponse = objModel_Member.BIS_CheckRationCardInMUCHS(strMobileNo, strCardType);
        return bRsaponse;
    }

    private bool Fetch_NFSA_NonNFSA_Details(string strRationCardNumber, string strAadhaarNumber, out DataTable DtResponse)
    {
        //Need to Implement the logic for Check Ration Card Already Exists in "Member_Registration_Details"
        DtResponse = new DataTable();
        string strRsaponse = objModel_Member.BIS_Get_MemberRationCard_Details(strRationCardNumber, strAadhaarNumber, out DtResponse);
        if (strRsaponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    private bool Fetch_Government_Regular_Details(string strGovernmentID, string strAadhaarNumber, out DataTable DtResponse)
    {
        //Need to Implement the logic for Check Ration Card Already Exists in "Member_Registration_Details"
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_Government_Regular_DataAPI(strGovernmentID, strAadhaarNumber, out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    private bool Fetch_Government_ProTemp_Details(string strGovernmentID, string strAadhaarNumber, out DataTable DtResponse)
    {
        //Need to Implement the logic for Check Ration Card Already Exists in "Member_Registration_Details"
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_Government_ProTemp_DataAPI(strGovernmentID, strAadhaarNumber, out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    private bool Fetch_Government_Pensioner_Details(string strGovernmentID, string strAadhaarNumber, out DataTable DtResponse)
    {
        //Need to Implement the logic for Check Ration Card Already Exists in "Member_Registration_Details"
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_Pensioner_DataAPI(strGovernmentID, strAadhaarNumber, out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }

    protected void Btn_AddMember_Click(object sender, EventArgs e)
    {
        //string script = "ShowHide_MemberPopup('H');";
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPopupScript", script, true);
        //ScriptManager.RegisterStartupScript(this,this.GetType(), "closeModal", "$('#Model_AddMember').modal('hide');", true);
        bool bIsSelf = false;
        if (GV_MemberDetails.Rows.Count > 0 && Ddl_Relation.SelectedValue == "1")
        {
            bIsSelf = true;
        }
        //foreach (GridViewRow row in GV_MemberDetails.Rows)
        //{
        //    if(row.RowIndex>0 && GV_MemberDetails.DataKeys[row.RowIndex].Values["RELATION_CODE"].ToString()=="1")
        //    {
        //        bIsSelf = true;
        //        break;
        //    }
        //}

        if (bIsSelf)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Member with Relation (SELF) is already created.');", true);
            MPE_NewMember.Show();
        }
        else
        {
            SaveValuesToHashtable("Add");
            ClearMemberPopupFields();
            Upl_MemberModel.Update();
            //ViewState["MemberMode"] = "M";
            string script = "onUpdated();";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPopupScript", script, true);
            MPE_NewMember.Hide();
        }
    }
    protected void Btn_UpdateMember_Click(object sender, EventArgs e)
    {
        bool bIsSelf = false;
        if (GV_MemberDetails.Rows.Count > 0)
        {
            foreach (GridViewRow row in GV_MemberDetails.Rows)
            {
                if (Txt_MemberName_Add.Text.Trim() != GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_NAME"].ToString().Trim())
                {
                    if (Ddl_Relation.SelectedValue == "1")
                    {
                        bIsSelf = true;
                    }
                }
            }
        }
        if (bIsSelf)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Member with Relation (SELF) is already created.');", true);
            MPE_NewMember.Show();
        }
        else
        {
            //string script = "ShowHide_MemberPopup('H');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPopupScript", script, true);
            //ScriptManager.RegisterStartupScript(this,this.GetType(), "closeModal", "$('#Model_AddMember').modal('hide');", true);
            SaveValuesToHashtable("Update");
            ClearMemberPopupFields();
            Upl_MemberModel.Update();
            //ViewState["MemberMode"] = "M";
            string script = "onUpdated();";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPopupScript", script, true);
            MPE_NewMember.Hide();
        }
    }

    protected void ClearMemberPopupFields()
    {
        Txt_MemberName_Add.Text = "";
        Txt_FatherSpouse.Text = "";
        Ddl_Gender.SelectedValue = "0";
        Ddl_Relation.SelectedValue = "0";
        Txt_MobileNumber.Text = "";
        Txt_AadhaarNumber_Add.Text = "";
        Txt_MotherName.Text = "";
        Txt_DOB.Text = "";
        Txt_Age.Text = "";
        Txt_AttachmentRemarks.Text = "";
    }

    protected void Btn_CloseMemberPopup_Click(object sender, EventArgs e)
    {
        MPE_NewMember.Hide();
        string script = "onUpdated();";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPopupScript", script, true);
        //Div_MemberDetails.Focus();
        Upl_MemberModel.Update();
        Upl_Member.Update();

    }

    protected void SaveValuesToHashtable(string strType)
    {
        DataTable Dt_NewMember = new DataTable();
        if (ViewState["MemberDetails"] != null)
        {
            Dt_NewMember = (DataTable)ViewState["MemberDetails"];
        }
        if (Dt_NewMember.Columns.Count == 0)
        {
            Dt_NewMember.Columns.Add("ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("OFF_ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("FATHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("GENDER_CODE", typeof(int));
            Dt_NewMember.Columns.Add("GENDER", typeof(string));
            Dt_NewMember.Columns.Add("RELATION_CODE", typeof(int));
            Dt_NewMember.Columns.Add("RELATION", typeof(string));
            Dt_NewMember.Columns.Add("MOTHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("DOB", typeof(string));
            Dt_NewMember.Columns.Add("MOBILE_NO", typeof(string));
            Dt_NewMember.Columns.Add("AADHAAR_NO", typeof(string));
            Dt_NewMember.Columns.Add("FAMILY_ID", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_TYPE", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_ID", typeof(string));
            Dt_NewMember.Columns.Add("STATE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("DISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("SUBDISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("BLOCK_CODE", typeof(int));
            Dt_NewMember.Columns.Add("VILLAGE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("ADDRESS", typeof(string));
            Dt_NewMember.Columns.Add("PINCODE", typeof(int));
            Dt_NewMember.Columns.Add("Photo", typeof(byte[]));
            Dt_NewMember.Columns.Add("EKYC_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("MUCHS_ID", typeof(string));
            Dt_NewMember.Columns.Add("ABHA_ID", typeof(string));
            Dt_NewMember.Columns.Add("PMJAY_ID", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_BLOCKED", typeof(string));
        }
        if (!string.IsNullOrEmpty(Txt_FamilyID.Text.Trim()) && !string.IsNullOrEmpty(Txt_MemberID.Text.Trim()))
        {
            if (strType == "Add")
            {
                if (Dt_NewMember.Rows.Count > 0)
                {
                    bool bIsMember = false;
                    foreach (DataRow row in Dt_NewMember.Rows)
                    {
                        if (row["FAMILY_ID"].ToString().Trim() == Txt_FamilyID.Text.Trim() && row["MEMBER_ID"].ToString().Trim() == Txt_MemberID.Text.Trim())
                        {
                            bIsMember = true;
                            ShowMessage("", "", "", "Member details already exists.");
                            break;
                        }
                    }
                    if (bIsMember == false)
                    {
                        Dt_NewMember.Rows.Add("", "", Txt_MemberID.Text.Trim(), Txt_MemberName_Add.Text.Trim(), Txt_FatherSpouse.Text.Trim(), Ddl_Gender.SelectedValue,
                        Ddl_Gender.SelectedItem.Text, Ddl_Relation.SelectedValue, Ddl_Relation.SelectedItem.Text, Txt_MotherName.Text.Trim(), Txt_DOB.Text.Trim(),
                        Txt_MobileNumber.Text.Trim(), Txt_AadhaarNumber_Add.Text.Trim(), Txt_FamilyID.Text.Trim(), Ddl_Category.SelectedValue.Trim(), Txt_MemberID.Text.Trim(),
                        "15", DdlDistrict.SelectedValue.Trim(), DdlSubDistrict.SelectedValue.Trim(), DdlBlock.SelectedValue.Trim(), ddlVillage.SelectedValue.Trim(), TxtAddress.Text.Trim(), Txt_PINCode.Text.Trim(), null,
                        "Pending", null, null, null, "A", "N");
                    }
                }
                else
                {
                    Dt_NewMember.Rows.Add("", "", Txt_MemberID.Text.Trim(), Txt_MemberName_Add.Text.Trim(), Txt_FatherSpouse.Text.Trim(), Ddl_Gender.SelectedValue,
                        Ddl_Gender.SelectedItem.Text, Ddl_Relation.SelectedValue, Ddl_Relation.SelectedItem.Text, Txt_MotherName.Text.Trim(), Txt_DOB.Text.Trim(),
                        Txt_MobileNumber.Text.Trim(), Txt_AadhaarNumber_Add.Text.Trim(), Txt_FamilyID.Text.Trim(), Ddl_Category.SelectedValue.Trim(), Txt_MemberID.Text.Trim(),
                        "15", DdlDistrict.SelectedValue.Trim(), DdlSubDistrict.SelectedValue.Trim(), DdlBlock.SelectedValue.Trim(), ddlVillage.SelectedValue.Trim(), TxtAddress.Text.Trim(), Txt_PINCode.Text.Trim(), null,
                        "Pending", null, null, null, "A", "N");
                }
            }
            else if (strType == "Update")
            {
                foreach (DataRow row in Dt_NewMember.Rows)
                {
                    if (row["FAMILY_ID"].ToString().Trim() == Txt_FamilyID.Text.Trim() && row["SOURCE_ID"].ToString().Trim() == Txt_MemberID.Text.Trim())
                    {
                        row.Delete();
                        break;
                    }
                }
                Dt_NewMember.AcceptChanges();
                Dt_NewMember.Rows.Add("", "", Txt_MemberID.Text.Trim(), Txt_MemberName_Add.Text.Trim(), Txt_FatherSpouse.Text.Trim(), Ddl_Gender.SelectedValue,
                        Ddl_Gender.SelectedItem.Text, Ddl_Relation.SelectedValue, Ddl_Relation.SelectedItem.Text, Txt_MotherName.Text.Trim(), Txt_DOB.Text.Trim(),
                        Txt_MobileNumber.Text.Trim(), Txt_AadhaarNumber_Add.Text.Trim(), Txt_FamilyID.Text.Trim(), Ddl_Category.SelectedValue.Trim(), Txt_MemberID.Text.Trim(),
                        "15", DdlDistrict.SelectedValue.Trim(), DdlSubDistrict.SelectedValue.Trim(), DdlBlock.SelectedValue.Trim(), ddlVillage.SelectedValue.Trim(), TxtAddress.Text.Trim(), Txt_PINCode.Text.Trim(), null,
                        "Pending", null, null, null, "A", "N");
            }
            ViewState["MemberDetails"] = Dt_NewMember;
            GV_MemberDetails_BindData("V");
            //BindMemberDetails();
        }
        else
        {
            ShowMessage("", "", "", "Please enter family details & member details.");
        }
    }
    protected void SaveValuesToHashtable_FromNFSA(DataTable DtMember_NFSA)
    {
        DataTable Dt_NewMember = new DataTable();
        if (ViewState["MemberDetails"] != null)
        {
            Dt_NewMember = (DataTable)ViewState["MemberDetails"];
        }
        if (Dt_NewMember.Columns.Count == 0)
        {
            Dt_NewMember.Columns.Add("ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("OFF_ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("FATHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("GENDER_CODE", typeof(int));
            Dt_NewMember.Columns.Add("GENDER", typeof(string));
            Dt_NewMember.Columns.Add("RELATION_CODE", typeof(int));
            Dt_NewMember.Columns.Add("RELATION", typeof(string));
            Dt_NewMember.Columns.Add("MOTHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("DOB", typeof(string));
            Dt_NewMember.Columns.Add("MOBILE_NO", typeof(string));
            Dt_NewMember.Columns.Add("AADHAAR_NO", typeof(string));
            Dt_NewMember.Columns.Add("FAMILY_ID", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_TYPE", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_ID", typeof(string));
            Dt_NewMember.Columns.Add("STATE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("DISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("SUBDISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("BLOCK_CODE", typeof(int));
            Dt_NewMember.Columns.Add("VILLAGE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("ADDRESS", typeof(string));
            Dt_NewMember.Columns.Add("PINCODE", typeof(int));
            Dt_NewMember.Columns.Add("Photo", typeof(byte[]));
            Dt_NewMember.Columns.Add("EKYC_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("MUCHS_ID", typeof(string));
            Dt_NewMember.Columns.Add("ABHA_ID", typeof(string));
            Dt_NewMember.Columns.Add("PMJAY_ID", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_BLOCKED", typeof(string));
        }
        bool IsValidData = true;
        foreach (DataRow Dr_NFSA in DtMember_NFSA.Rows)
        {
            if (!string.IsNullOrEmpty(Dr_NFSA["SOURCE_ID"].ToString()) && !string.IsNullOrEmpty(Dr_NFSA["MEMBER_NAME"].ToString()))
            {
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParseExact(Dr_NFSA["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                Dt_NewMember.Rows.Add(
                    null                                        //ENROLLMENT_ID
                    , null                                      //OFF_ENROLLMENT_ID
                    , null                                      //MEMBER_ID                   
                    , Dr_NFSA["MEMBER_NAME"].ToString()         //MEMBER_NAME
                    , Dr_NFSA["FATHER_NAME"].ToString()         //FATHER_NAME
                    , Dr_NFSA["GENDER_CODE"].ToString()         //GENDER_CODE
                    , Dr_NFSA["GENDER"].ToString()              //GENDER
                    , Dr_NFSA["RELATION_CODE"].ToString()       //RELATION_CODE
                    , Dr_NFSA["RELATION"].ToString()            //RELATION
                    , Dr_NFSA["MOTHER_NAME"].ToString()         //MOTHER_NAME
                    , formattedDOB                              //Dr_NFSA["DOB"].ToString()//DOB
                    , Dr_NFSA["MOBILE_NO"].ToString()           //MOBILE_NO
                    , Dr_NFSA["AADHAAR_NO"].ToString()          //AADHAAR_NO
                    , Dr_NFSA["FAMILY_ID"].ToString()           //FAMILY_ID
                    , Ddl_Category.SelectedValue                //Dr_NFSA["SOURCE_TYPE"].ToString()//SOURCE_TYPE
                    , Dr_NFSA["SOURCE_ID"].ToString()           //SOURCE_ID
                    , Dr_NFSA["STATE_CODE"].ToString()          //STATE_CODE
                    , Dr_NFSA["DISTRICT_CODE"].ToString()       //DISTRICT_CODE
                    , Dr_NFSA["SUBDISTRICT_CODE"].ToString()    //SUBDISTRICT_CODE
                    , Dr_NFSA["BLOCK_CODE"].ToString()          //BLOCK_CODE
                    , Dr_NFSA["VILLAGE_CODE"].ToString()        //VILLAGE_CODE
                    , Dr_NFSA["ADDRESS"].ToString()             //ADDRESS
                    , Dr_NFSA["PINCODE"].ToString()             //PINCODE
                    , null                                      //Photo
                    , ""                                        //Dr_NFSA["EKYC_STATUS"].ToString()//EKYC_STATUS
                    , ""                                        //Dr_NFSA["MUCHS_ID"].ToString()//MUCHS_ID
                    , ""                                        //Dr_NFSA["ABHA_ID"].ToString()//ABHA_ID
                    , ""                                        //Dr_NFSA["PMJAY_ID"].ToString()//PMJAY_ID
                    , "A"                                       //Dr_NFSA["ENROLLMENT_STATUS"].ToString()//ENROLLMENT_STATUS
                    , "N"                                       //Dr_NFSA["ENROLLMENT_BLOCKED"].ToString()//ENROLLMENT_BLOCKED
                    );
            }
            else
            {
                IsValidData = false;
            }
        }
        if (IsValidData)
        {
            ViewState["MemberDetails"] = Dt_NewMember;
            GV_MemberDetails_BindData("V");
            //BindMemberDetails();
        }
        else
        {
            ShowMessage("", "", "", "Data was discovered in an improper format; please contact the administrator.");
        }
    }
    protected void SaveValuesToHashtable_FromGovtRegular(DataTable DtMember_GovReg)
    {
        DataTable Dt_NewMember = new DataTable();
        if (Dt_NewMember.Columns.Count == 0)
        {
            Dt_NewMember.Columns.Add("ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("OFF_ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("FATHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("GENDER_CODE", typeof(int));
            Dt_NewMember.Columns.Add("GENDER", typeof(string));
            Dt_NewMember.Columns.Add("RELATION_CODE", typeof(int));
            Dt_NewMember.Columns.Add("RELATION", typeof(string));
            Dt_NewMember.Columns.Add("MOTHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("DOB", typeof(string));
            Dt_NewMember.Columns.Add("MOBILE_NO", typeof(string));
            Dt_NewMember.Columns.Add("AADHAAR_NO", typeof(string));
            Dt_NewMember.Columns.Add("FAMILY_ID", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_TYPE", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_ID", typeof(string));
            Dt_NewMember.Columns.Add("STATE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("DISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("SUBDISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("BLOCK_CODE", typeof(int));
            Dt_NewMember.Columns.Add("VILLAGE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("ADDRESS", typeof(string));
            Dt_NewMember.Columns.Add("PINCODE", typeof(int));
            Dt_NewMember.Columns.Add("Photo", typeof(byte[]));
            Dt_NewMember.Columns.Add("EKYC_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("MUCHS_ID", typeof(string));
            Dt_NewMember.Columns.Add("ABHA_ID", typeof(string));
            Dt_NewMember.Columns.Add("PMJAY_ID", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_BLOCKED", typeof(string));
        }
        foreach (DataRow Dr_GovReg in DtMember_GovReg.Rows)
        {
            if (!string.IsNullOrEmpty(Dr_GovReg["SOURCE_ID"].ToString()) && !string.IsNullOrEmpty(Dr_GovReg["MEMBER_NAME"].ToString()))
            {
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParseExact(Dr_GovReg["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                Dt_NewMember.Rows.Add(
                    null                                        //ENROLLMENT_ID
                    , null                                      //OFF_ENROLLMENT_ID
                    , null                                      //MEMBER_ID
                    , Dr_GovReg["MEMBER_NAME"].ToString()       //MEMBER_NAME
                    , Dr_GovReg["FATHER_NAME"].ToString()       //FATHER_NAME
                    , Dr_GovReg["GENDER_CODE"].ToString()       //GENDER_CODE
                    , Dr_GovReg["GENDER"].ToString()            //GENDER
                    , Dr_GovReg["RELATION_CODE"].ToString()     //RELATION_CODE
                    , Dr_GovReg["RELATION"].ToString()          //RELATION
                    , Dr_GovReg["MOTHER_NAME"].ToString()       //MOTHER_NAME
                    , formattedDOB                              //Dr_GovReg["DOB"].ToString()//DOB
                    , Dr_GovReg["MOBILE_NO"].ToString()         //
                    , Dr_GovReg["AADHAAR_NO"].ToString()        //
                    , Dr_GovReg["FAMILY_ID"].ToString()         //
                    , "2"                                    //Dr_GovReg["SOURCE_TYPE"].ToString()//
                    , Dr_GovReg["SOURCE_ID"].ToString()         //
                    , Dr_GovReg["STATE_CODE"].ToString()        //
                    , Dr_GovReg["DISTRICT_CODE"].ToString()     //
                    , Dr_GovReg["SUBDISTRICT_CODE"].ToString()  //
                    , Dr_GovReg["BLOCK_CODE"].ToString()        //
                    , Dr_GovReg["VILLAGE_CODE"].ToString()      //
                    , Dr_GovReg["ADDRESS"].ToString()           //
                    , Dr_GovReg["PINCODE"].ToString()           //
                    , null
                    , "Pending"                                 //Dr_GovReg["EKYC_STATUS"].ToString()//
                    , ""                                        //Dr_GovReg["MUCHS_ID"].ToString()//
                    , ""                                        //Dr_GovReg["ABHA_ID"].ToString()//
                    , ""                                        //Dr_GovReg["PMJAY_ID"].ToString()//
                    , "A"                                       //Dr_GovReg["ENROLLMENT_STATUS"].ToString()//
                    , "N"                                       //Dr_GovReg["ENROLLMENT_BLOCKED"].ToString()//
                    );
            }
        }
        ViewState["MemberDetails"] = Dt_NewMember;
        GV_MemberDetails_BindData("C");
       }
    protected void SaveValuesToHashtable_FromGovtProTemp(DataTable DtMember_GovTemp)
    {
        DataTable Dt_NewMember = new DataTable();
        if (Dt_NewMember.Columns.Count == 0)
        {
            Dt_NewMember.Columns.Add("ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("OFF_ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("FATHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("GENDER_CODE", typeof(int));
            Dt_NewMember.Columns.Add("GENDER", typeof(string));
            Dt_NewMember.Columns.Add("RELATION_CODE", typeof(int));
            Dt_NewMember.Columns.Add("RELATION", typeof(string));
            Dt_NewMember.Columns.Add("MOTHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("DOB", typeof(string));
            Dt_NewMember.Columns.Add("MOBILE_NO", typeof(string));
            Dt_NewMember.Columns.Add("AADHAAR_NO", typeof(string));
            Dt_NewMember.Columns.Add("FAMILY_ID", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_TYPE", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_ID", typeof(string));
            Dt_NewMember.Columns.Add("STATE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("DISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("SUBDISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("BLOCK_CODE", typeof(int));
            Dt_NewMember.Columns.Add("VILLAGE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("ADDRESS", typeof(string));
            Dt_NewMember.Columns.Add("PINCODE", typeof(int));
            Dt_NewMember.Columns.Add("Photo", typeof(byte[]));
            Dt_NewMember.Columns.Add("EKYC_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("MUCHS_ID", typeof(string));
            Dt_NewMember.Columns.Add("ABHA_ID", typeof(string));
            Dt_NewMember.Columns.Add("PMJAY_ID", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_BLOCKED", typeof(string));
        }
        foreach (DataRow Dr_NFSA in DtMember_GovTemp.Rows)
        {
            if (!string.IsNullOrEmpty(Dr_NFSA["SOURCE_ID"].ToString()) && !string.IsNullOrEmpty(Dr_NFSA["MEMBER_NAME"].ToString()))
            {
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParseExact(Dr_NFSA["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                Dt_NewMember.Rows.Add(
                    null                                        //ENROLLMENT_ID
                    , null                                      //OFF_ENROLLMENT_ID
                    , null                                      //MEMBER_ID
                    , Dr_NFSA["MEMBER_NAME"].ToString()         //MEMBER_NAME
                    , Dr_NFSA["FATHER_NAME"].ToString()         //FATHER_NAME
                    , Dr_NFSA["GENDER_CODE"].ToString()         //GENDER_CODE
                    , Dr_NFSA["GENDER"].ToString()              //GENDER
                    , Dr_NFSA["RELATION_CODE"].ToString()       //RELATION_CODE
                    , Dr_NFSA["RELATION"].ToString()            //RELATION
                    , Dr_NFSA["MOTHER_NAME"].ToString()         //MOTHER_NAME
                    , formattedDOB                              //Dr_NFSA["DOB"].ToString()//DOB
                    , Dr_NFSA["MOBILE_NO"].ToString()           //
                    , Dr_NFSA["AADHAAR_NO"].ToString()          //
                    , Dr_NFSA["FAMILY_ID"].ToString()           //
                    , "3"                                    //Dr_NFSA["SOURCE_TYPE"].ToString()//
                    , Dr_NFSA["SOURCE_ID"].ToString()           //
                    , Dr_NFSA["STATE_CODE"].ToString()          //
                    , Dr_NFSA["DISTRICT_CODE"].ToString()       //
                    , Dr_NFSA["SUBDISTRICT_CODE"].ToString()    //
                    , Dr_NFSA["BLOCK_CODE"].ToString()          //
                    , Dr_NFSA["VILLAGE_CODE"].ToString()        //
                    , Dr_NFSA["ADDRESS"].ToString()             //
                    , Dr_NFSA["PINCODE"].ToString()             //
                    , null
                    , "Pending"                                 //Dr_NFSA["EKYC_STATUS"].ToString()//
                    , ""                                        //Dr_NFSA["MUCHS_ID"].ToString()//
                    , ""                                        //Dr_NFSA["ABHA_ID"].ToString()//
                    , ""                                        //Dr_NFSA["PMJAY_ID"].ToString()//
                    , "A"                                       //Dr_NFSA["ENROLLMENT_STATUS"].ToString()//
                    , "N"                                       //Dr_NFSA["ENROLLMENT_BLOCKED"].ToString()//
                    );
            }
        }
        ViewState["MemberDetails"] = Dt_NewMember;
        GV_MemberDetails_BindData("v");
        //BindMemberDetails();
    }
    protected void SaveValuesToHashtable_FromPensioner(DataTable DtMember_Pensioner)
    {
        DataTable Dt_NewMember = new DataTable();
        if (Dt_NewMember.Columns.Count == 0)
        {
            Dt_NewMember.Columns.Add("ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("OFF_ENROLLMENT_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_ID", typeof(string));
            Dt_NewMember.Columns.Add("MEMBER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("FATHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("GENDER_CODE", typeof(int));
            Dt_NewMember.Columns.Add("GENDER", typeof(string));
            Dt_NewMember.Columns.Add("RELATION_CODE", typeof(int));
            Dt_NewMember.Columns.Add("RELATION", typeof(string));
            Dt_NewMember.Columns.Add("MOTHER_NAME", typeof(string));
            Dt_NewMember.Columns.Add("DOB", typeof(string));
            Dt_NewMember.Columns.Add("MOBILE_NO", typeof(string));
            Dt_NewMember.Columns.Add("AADHAAR_NO", typeof(string));
            Dt_NewMember.Columns.Add("FAMILY_ID", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_TYPE", typeof(string));
            Dt_NewMember.Columns.Add("SOURCE_ID", typeof(string));
            Dt_NewMember.Columns.Add("STATE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("DISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("SUBDISTRICT_CODE", typeof(int));
            Dt_NewMember.Columns.Add("BLOCK_CODE", typeof(int));
            Dt_NewMember.Columns.Add("VILLAGE_CODE", typeof(int));
            Dt_NewMember.Columns.Add("ADDRESS", typeof(string));
            Dt_NewMember.Columns.Add("PINCODE", typeof(int));
            Dt_NewMember.Columns.Add("Photo", typeof(byte[]));
            Dt_NewMember.Columns.Add("EKYC_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("MUCHS_ID", typeof(string));
            Dt_NewMember.Columns.Add("ABHA_ID", typeof(string));
            Dt_NewMember.Columns.Add("PMJAY_ID", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_STATUS", typeof(string));
            Dt_NewMember.Columns.Add("ENROLLMENT_BLOCKED", typeof(string));
        }
        bool IsValidData = true;
        foreach (DataRow Dr_NFSA in DtMember_Pensioner.Rows)
        {
            if (!string.IsNullOrEmpty(Dr_NFSA["SOURCE_ID"].ToString()) && !string.IsNullOrEmpty(Dr_NFSA["MEMBER_NAME"].ToString()))
            {
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParseExact(Dr_NFSA["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                Dt_NewMember.Rows.Add(
                    null                                        //ENROLLMENT_ID
                    , null                                      //OFF_ENROLLMENT_ID
                    , null                                      //MEMBER_ID                   
                    , Dr_NFSA["MEMBER_NAME"].ToString()         //MEMBER_NAME
                    , Dr_NFSA["FATHER_NAME"].ToString()         //FATHER_NAME
                    , Dr_NFSA["GENDER_CODE"].ToString()         //GENDER_CODE
                    , Dr_NFSA["GENDER"].ToString()              //GENDER
                    , Dr_NFSA["RELATION_CODE"].ToString()       //RELATION_CODE
                    , Dr_NFSA["RELATION"].ToString()            //RELATION
                    , Dr_NFSA["MOTHER_NAME"].ToString()         //MOTHER_NAME
                    , formattedDOB                              //Dr_NFSA["DOB"].ToString()//DOB
                    , Dr_NFSA["MOBILE_NO"].ToString()           //MOBILE_NO
                    , Dr_NFSA["AADHAAR_NO"].ToString()          //AADHAAR_NO
                    , Dr_NFSA["FAMILY_ID"].ToString()           //FAMILY_ID
                    , Ddl_Category.SelectedValue                //Dr_NFSA["SOURCE_TYPE"].ToString()//SOURCE_TYPE
                    , Dr_NFSA["SOURCE_ID"].ToString()           //SOURCE_ID
                    , Dr_NFSA["STATE_CODE"].ToString()          //STATE_CODE
                    , Dr_NFSA["DISTRICT_CODE"].ToString()       //DISTRICT_CODE
                    , Dr_NFSA["SUBDISTRICT_CODE"].ToString()    //SUBDISTRICT_CODE
                    , Dr_NFSA["BLOCK_CODE"].ToString()          //BLOCK_CODE
                    , Dr_NFSA["VILLAGE_CODE"].ToString()        //VILLAGE_CODE
                    , Dr_NFSA["ADDRESS"].ToString()             //ADDRESS
                    , Dr_NFSA["PINCODE"].ToString()             //PINCODE
                    , null
                    , ""                                        //Dr_NFSA["EKYC_STATUS"].ToString()//EKYC_STATUS
                    , ""                                        //Dr_NFSA["MUCHS_ID"].ToString()//MUCHS_ID
                    , ""                                        //Dr_NFSA["ABHA_ID"].ToString()//ABHA_ID
                    , ""                                        //Dr_NFSA["PMJAY_ID"].ToString()//PMJAY_ID
                    , "A"                                       //Dr_NFSA["ENROLLMENT_STATUS"].ToString()//ENROLLMENT_STATUS
                    , "N"                                       //Dr_NFSA["ENROLLMENT_BLOCKED"].ToString()//ENROLLMENT_BLOCKED
                    );
            }
            else
            {
                IsValidData = false;
            }
        }
        if (IsValidData)
        {
            ViewState["MemberDetails"] = Dt_NewMember;
            GV_MemberDetails_BindData("V");
            //BindMemberDetails();
        }
        else
        {
            ShowMessage("", "", "", "Data was discovered in an improper format; please contact the administrator.");
        }
    }
    //private void BindMemberDetails()
    //{
    //    DataTable Dt_MemberDetails = ViewState["MemberDetails"] as DataTable;
    //    if (Dt_MemberDetails != null)
    //    {
    //        if (Dt_MemberDetails.Rows.Count > 0)
    //        {
    //            Dt_MemberDetails.DefaultView.Sort = "RELATION_CODE ASC";
    //            GV_MemberDetails.DataSource = Dt_MemberDetails.DefaultView;
    //            GV_MemberDetails.DataBind();
    //        }
    //    }
    //    switch (Ddl_Category.SelectedValue)
    //    {
    //        case "1":
    //            break;
    //        case "2":
    //            break;
    //        case "3":
    //            break;
    //        case "4":
    //            break;
    //        case "5":
    //            {
    //                if (Session["BISLoginType"].ToString() == "B")
    //                {
    //                    Div_Plan.Visible = true;
    //                    Rbl_PaymentMode.Items[2].Enabled = false;
    //                    Rbl_PaymentMode.Items[3].Enabled = false;
    //                    Div_Attachment_PopUp.Visible = false;
    //                }
    //                else if (Session["BISLoginType"].ToString() == "O")
    //                {
    //                    Div_Plan.Visible = true;
    //                    Rbl_PaymentMode.Items[2].Enabled = false;
    //                    Div_Attachment_PopUp.Visible = true;
    //                }
    //                break;
    //            }
    //        case "6":
    //            {
    //                break;
    //            }
    //        case "7":
    //            break;
    //    }
    //    Upl_Member.Update();
    //}
    protected void Rbl_RationCardHolder_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (Rbl_RationCardHolder.SelectedValue == "Y")
        {
            Div_BIS5_Enroll_RationCard.Visible = true;
            Txt_RationCardNo_BIS5.Enabled = true;
        }
        else if (Rbl_RationCardHolder.SelectedValue == "N")
        {
            Txt_RationCardNo_BIS5.Text = "";
            Txt_RationCardNo_BIS5.Enabled = false;
            Btn_RationCard_Search_BIS5.Enabled = false;
            Div_BIS5_Enroll_RationCard.Visible = false;
            try
            {
                #region Check Ration Card Already Enrolled    
                bool objIsMUHCS = false;
                bool objIsEnrolled_RC = false;
                bool objIsEnrolled_AA = false;
                objIsEnrolled_RC = IsPMUHCS_Details(Txt_RationCardNo_BIS5.Text.Trim(), "Ration");
                objIsEnrolled_AA = IsPMUHCS_Details(Txt_AadhaarNo_BIS5.Text.Trim(), "Aadhar");
                //objIsMUHCS = IsEnrolled_Details(Session["userid"].ToString() ?? "", "Mobile");
                if (objIsMUHCS)
                {
                    //Display Enrollment ID & Member Details
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    ShowMessage("", "Enrollment already submitted with login mobile number, hence new enrollment can not be allowed with same login mobile number", "", "");
                }
                //else if (objIsEnrolled_RC)
                //{
                //    //Display Enrollment ID & Member Details
                //    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                //    ShowMessage("", "Enrollment Already Submitted with Given Rationcard Number, Hence New Enrollment can not be Allowed with Same Rationcard Number", "", "");
                //}
                else if (objIsEnrolled_AA)
                {
                    //Display Enrollment ID & Member Details
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    ShowMessage("", "Enrollment already submitted with given aadhaar number, hence new enrollment can not be allowed with same aadhaar number", "", "");
                }
                else
                {
                    //Check Ration Card With NFSA/Non-NFSA
                    bool objIsNFSABeneficiary = false;
                    DataTable DtResponse = new DataTable();
                    objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS5.Text.Trim(), Txt_AadhaarNo_BIS5.Text.Trim(), out DtResponse);
                    if (objIsNFSABeneficiary)
                    {
                        if (DtResponse != null)
                        {
                            if (DtResponse.Rows.Count > 0)
                            {
                                SaveValuesToHashtable_FromNFSA(DtResponse);
                                Btn_AddMemberPopup.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        if (Session["BISLoginType"].ToString() == "B")
                        {
                            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                            ShowMessage("", "Ration card details not found in nfsa/non-nfsa", "", "");
                        }
                        else if (Session["BISLoginType"].ToString() == "O")
                        {
                            Btn_AddMemberPopup.Visible = true;
                            Div_Attachment_PopUp.Visible = true;
                            Rbl_RationCardHolder.Enabled = false;
                            Upl_Member.Update();
                            //ivmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                            ShowMessage("", "Click (add member) to create member details manually.", "", "");
                        }

                        //switch (Ddl_Category.SelectedValue)
                        //{
                        //    case "1":
                        //        break;
                        //    case "2":
                        //        break;
                        //    case "3":
                        //        break;
                        //    case "4":
                        //        break;
                        //    case "5":
                        //        {

                        //            break;
                        //        }
                        //    case "6":
                        //        break;
                        //    case "7":
                        //        break;
                        //}
                    }
                }
                #endregion
            }
            catch (Exception Ex)
            {
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                //Lblmsg.Text = Ex.ToString();
            }
        }
    }
    static string GenerateRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        Random random = new Random();
        char[] stringChars = new char[length];
        for (int i = 0; i < length; i++)
        {
            stringChars[i] = chars[random.Next(chars.Length)];
        }
        return new string(stringChars);
    }
    protected void Btn_PayPremium_Click(object sender, EventArgs e)
    {
        if (Ddl_Plan.SelectedValue == "")
        {
            ShowMessage("", "", "Please select plan.", "");
            return;
        }
        else if (Rbl_PaymentMode.SelectedValue == "")
        {
            ShowMessage("", "", "Please select payment mode.", "");
            return;
        }
        else if (Session["userRole"].ToString().Trim() == "SHA DEO" && Session["BISLoginType"].ToString() == "O" && Txt_OfflineEnrollID.Text.Length < 5)
        {
            ShowMessage("", "", "Please enter offline enrollment ID.", "");
            return;
        }
        else
        {
            //List<BIS_MEMBER_PAYMENT_DETAILS> objLstPaymentDtls = new List<BIS_MEMBER_PAYMENT_DETAILS>();
            string strRefID = GenerateRandomString(16);
            ViewState["PaymentRefID"] = strRefID;
            BIS_MEMBER_PAYMENT_DETAILS objPaymentDtls = new BIS_MEMBER_PAYMENT_DETAILS();
            objPaymentDtls.Userid = Convert.ToString(Session["userid"]);
            objPaymentDtls.AadharNumber = Txt_AadhaarNo_BIS5.Text.Trim();
            objPaymentDtls.FamilyId = Txt_RationCardNo_BIS5.Text.Trim();
            objPaymentDtls.PaymentReferenceNumber = strRefID;
            objPaymentDtls.PaymentStatus = "S";
            objPaymentDtls.PaymentType = Rbl_PaymentMode.SelectedValue.Trim();
            objPaymentDtls.PaymentDate = DateTime.Now;
            switch (Ddl_Plan.SelectedValue)
            {
                case "G":
                    objPaymentDtls.Amount = 2500;
                    break;
                case "S":
                    objPaymentDtls.Amount = 5000;
                    break;
                case "P":
                    objPaymentDtls.Amount = 10000;
                    break;
            }
            objPaymentDtls.PlanType = Ddl_Plan.SelectedValue.Trim();
            objPaymentDtls.PlanDescription = Ddl_Plan.SelectedItem.Text.Trim();
            objPaymentDtls.IpAddress = "192.168.1.1";
            objPaymentDtls.EnrollmentStatus = "";
            objPaymentDtls.EnrollmentId = "";
            objPaymentDtls.Comments = "Testing";
            objPaymentDtls.CreatedBy = Convert.ToString(Session["userid"]);
            //objLstPaymentDtls.Add(objPaymentDtls);
            string strAppResponse = objModel_Member.BIS_Insert_Member_Payment_Details(objPaymentDtls);
            if (strAppResponse.ToLower().Contains("success"))
            {
                //Div_PaymentDetails.Style.Remove("display");
                //Div_AuditTrial.Style.Remove("display");
                //ShowMessage("Payment Completed, Please find the Details in Payment Details and Submit your Enrollment", "", "", "");
                //Btn_PayPremium.Visible = false;
                //BtnSave.Visible = true;
                //Upl_Member.Update();
                BtnSave_OnClick(sender, e);
            }
        }

        /*
        Lbl_UTRNumber.Text = "UTR00001";
        Lbl_PaymentDate.Text = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        switch (Ddl_Plan.SelectedValue)
        {
            case "G":
                Lbl_PaymentAmount.Text = "2500";
                break;
            case "S":
                Lbl_PaymentAmount.Text = "5000";
                break;
            case "P":
                Lbl_PaymentAmount.Text = "10000";
                break;
        }
        Lbl_DebitedFrom.Text = Rbl_PaymentMode.SelectedItem.Text.Trim();
        Lbl_AT_UserID.Text = Session["userid"].ToString();
        Lbl_AT_TimeStamp.Text = System.DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        Lbl_AT_IPAddress.Text = Request.UserHostAddress.ToString();
        Lbl_PlanSelected.Text = Ddl_Plan.SelectedItem.Text.Trim();
        //Div_PaymentDetails.Visible = true;
        */
    }
    protected void AssignValues_MemberPopUp(int iRow)
    {
        //Assign Values To PopUp
        string StrMemberID = string.Empty;
        StrMemberID = GV_MemberDetails.DataKeys[iRow].Values["MEMBER_ID"].ToString();
        Txt_FamilyID.Text = GV_MemberDetails.DataKeys[iRow].Values["FAMILY_ID"].ToString();
        Txt_MemberID.Text = GV_MemberDetails.DataKeys[iRow].Values["SOURCE_ID"].ToString();
        Txt_MemberName_Add.Text = GV_MemberDetails.DataKeys[iRow].Values["MEMBER_NAME"].ToString();
        Txt_FatherSpouse.Text = GV_MemberDetails.DataKeys[iRow].Values["FATHER_NAME"].ToString();
        if (Ddl_Gender.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["GENDER_CODE"].ToString()) != null)
        {
            Ddl_Gender.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["GENDER_CODE"].ToString();
        }
        if (Ddl_Relation.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["RELATION_CODE"].ToString()) != null)
        {
            Ddl_Relation.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["RELATION_CODE"].ToString();
        }
        Txt_MobileNumber.Text = GV_MemberDetails.DataKeys[iRow].Values["MOBILE_NO"].ToString();
        Txt_AadhaarNumber_Add.Text = GV_MemberDetails.DataKeys[iRow].Values["AADHAAR_NO"].ToString();
        //Ddl_SourceType.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values[""].ToString();
        //Ddl_RationCardType.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["Ration_Card_Type"].ToString();
        Txt_RationCardNumber.Text = GV_MemberDetails.DataKeys[iRow].Values["FAMILY_ID"].ToString();
        Txt_MotherName.Text = GV_MemberDetails.DataKeys[iRow].Values["MOTHER_NAME"].ToString();
        DateTime FormattedDOB; int FormattedAge = 0;
        if (DateTime.TryParseExact(GV_MemberDetails.DataKeys[iRow].Values["DOB"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
        {
            Txt_DOB.Text = FormattedDOB.ToString("dd/MM/yyyy");
            Txt_Age.Text = (DateTime.Now.Year - FormattedDOB.Year).ToString();
        }
        else
        {
            //string[] strADOB = GV_MemberDetails.DataKeys[iRow].Values["DOB"].ToString().Split(' ');
            //Txt_DOB.Text = strADOB[0].ToString();
            Txt_DOB.Text = GV_MemberDetails.DataKeys[iRow].Values["DOB"].ToString();
            Txt_Age.Text = "";
        }
        //Txt_DOB.Text = GV_MemberDetails.DataKeys[iRow].Values["DOB"].ToString();
        //Txt_Age.Text = GV_MemberDetails.DataKeys[iRow].Values["Age"].ToString();
        TxtAddress.Text = GV_MemberDetails.DataKeys[iRow].Values["ADDRESS"].ToString();
        //TxtAddress_1.Text = GV_MemberDetails.DataKeys[iRow].Values["Member_Address1"].ToString();
        //TxtAddress_2.Text = GV_MemberDetails.DataKeys[iRow].Values["Member_Address2"].ToString();
        if (DdlDistrict.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["DISTRICT_CODE"].ToString()) != null)
        {
            DdlDistrict.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["DISTRICT_CODE"].ToString();
        }
        if (DdlSubDistrict.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["SUBDISTRICT_CODE"].ToString()) != null)
        {
            DdlSubDistrict.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["SUBDISTRICT_CODE"].ToString();
        }
        if (DdlBlock.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["BLOCK_CODE"].ToString()) != null)
        {
            DdlBlock.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["BLOCK_CODE"].ToString();
        }
        if (ddlVillage.Items.FindByValue(GV_MemberDetails.DataKeys[iRow].Values["VILLAGE_CODE"].ToString()) != null)
        {
            ddlVillage.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["VILLAGE_CODE"].ToString();
        }
        Txt_PINCode.Text = GV_MemberDetails.DataKeys[iRow].Values["PINCODE"].ToString();

        DataTable Dt_Attachment = new DataTable();
        string Str_AttachemntResult = objModel_Member.BIS_FetchMemberAttachmentDetails(StrMemberID, out Dt_Attachment);
        if (Dt_Attachment != null)
        {
            if (Dt_Attachment.Rows.Count > 0)
            {
                Grd_MemberAttachment.DataSource = Dt_Attachment;
                Grd_MemberAttachment.DataBind();
            }
            else
            {
                Grd_MemberAttachment.DataSource = null;
                Grd_MemberAttachment.DataBind();
            }
        }
        else
        {
            Grd_MemberAttachment.DataSource = null;
            Grd_MemberAttachment.DataBind();
        }
        Upl_MemberModel.Update();
        Upl_Member.Update();
    }
    protected void EnableDisable_MemberPopUpControls(string strType)
    {
        //Show Hide Attachment Panel
        switch (Ddl_Category.SelectedValue)
        {
            case "":
                switch (strType)
                {
                    case "New":
                        {
                            if (Txt_RationCardNo_BIS5.Text.Trim() != "")
                            {
                                Txt_FamilyID.Text = Txt_RationCardNo_BIS5.Text.Trim();
                                Txt_RationCardNumber.Text = Txt_RationCardNo_BIS5.Text.Trim();
                            }
                            else
                            {
                                long random12DigitNumber = GenerateRandom12DigitNumber();
                                if (Txt_FamilyID.Text == "")
                                {
                                    Txt_FamilyID.Text = random12DigitNumber.ToString();
                                    Txt_RationCardNumber.Text = random12DigitNumber.ToString();
                                }
                            }

                            Txt_MemberID.Text = (GV_MemberDetails.Rows.Count + 1).ToString();
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            //Txt_RationCardNumber.Enabled = false;
                            //Txt_FamilyID.Enabled = true;
                            //Txt_MemberID.Enabled = true;
                            Txt_MemberName_Add.Enabled = true;
                            Txt_FatherSpouse.Enabled = true;
                            Ddl_Gender.Enabled = true;
                            if (GV_MemberDetails.Rows.Count == 0)
                            {
                                Ddl_Relation.Items.FindByValue("1").Enabled = true;
                                Ddl_Relation.SelectedValue = "1";
                                Ddl_Relation.Enabled = false;
                                Txt_AadhaarNumber_Add.Text = Txt_AadhaarNo_BIS5.Text.Trim();
                                Txt_AadhaarNumber_Add.Enabled = false;
                            }
                            else
                            {
                                Ddl_Relation.Enabled = true;
                                //Ddl_Relation.Items.FindByValue("1").Enabled = false;
                                //Ddl_Relation.Items.Remove(Ddl_Relation.Items.FindByValue("1"));
                                //ListItem item = Ddl_Relation.Items.FindByValue("1");
                                //if (item != null)
                                //{
                                //    item.Attributes.CssStyle.Add("disabled", "disabled");
                                //}
                                Txt_AadhaarNumber_Add.Enabled = true;
                            }
                            Txt_MobileNumber.Enabled = true;
                            //Txt_AadhaarNumber_Add.Enabled = true;
                            //Ddl_SourceType.Enabled = true;
                            Ddl_RationCardType.Enabled = true;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = true;
                            Txt_DOB.Enabled = true;
                            Txt_Age.Enabled = true;
                            TxtAddress.Enabled = true;
                            //TxtAddress_1.Enabled = true;
                            //TxtAddress_2.Enabled = true;
                            DdlDistrict.Enabled = true;
                            DdlBlock.Enabled = true;
                            ddlVillage.Enabled = true;
                            Txt_PINCode.Enabled = true;
                            break;
                        }
                    case "View":
                        {
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            Txt_MemberName_Add.Enabled = false;
                            Txt_FatherSpouse.Enabled = false;
                            Ddl_Gender.Enabled = false;
                            Ddl_Relation.Enabled = false;
                            Txt_MobileNumber.Enabled = false;
                            Txt_AadhaarNumber_Add.Enabled = false;
                            //Ddl_SourceType.Enabled = false;
                            Ddl_RationCardType.Enabled = false;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = false;
                            Txt_DOB.Enabled = false;
                            Txt_Age.Enabled = false;
                            TxtAddress.Enabled = false;
                            //TxtAddress_1.Enabled = false;
                            //TxtAddress_2.Enabled = false;
                            DdlDistrict.Enabled = false;
                            DdlBlock.Enabled = false;
                            ddlVillage.Enabled = false;
                            Txt_PINCode.Enabled = false;
                            Ddl_DocumentType.Enabled = false;
                            Fu_MemberDocument.Enabled = false;
                            Txt_AttachmentRemarks.Enabled = false;
                            break;
                        }
                    case "Edit":
                        {
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            Txt_MemberName_Add.Enabled = false;
                            Txt_FatherSpouse.Enabled = true;
                            Ddl_Gender.Enabled = true;
                            Ddl_Relation.Enabled = true;
                            Txt_MobileNumber.Enabled = true;
                            Txt_AadhaarNumber_Add.Enabled = true;
                            //Ddl_SourceType.Enabled = false;
                            Ddl_RationCardType.Enabled = true;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = true;
                            Txt_DOB.Enabled = true;
                            Txt_Age.Enabled = true;
                            TxtAddress.Enabled = true;
                            //TxtAddress_1.Enabled = true;
                            //TxtAddress_2.Enabled = true;
                            DdlDistrict.Enabled = true;
                            DdlBlock.Enabled = true;
                            ddlVillage.Enabled = true;
                            Txt_PINCode.Enabled = true;
                            Ddl_DocumentType.Enabled = true;
                            Fu_MemberDocument.Enabled = true;
                            Txt_AttachmentRemarks.Enabled = true;
                            break;
                        }
                }
                break;
            case "1":
                break;
            case "2":
                break;
            case "3":
                break;
            case "4":
                break;
            case "5":
                {
                    if (Session["userRole"].ToString().Trim() == "SHA DEO")
                    {
                        if (Session["BISLoginType"].ToString() == "O")
                            Div_Attachment_PopUp.Visible = true;
                        //Enable Disable Values To PopUp
                        switch (strType)
                        {
                            case "New":
                                {
                                    if (Txt_RationCardNo_BIS5.Text.Trim() != "")
                                    {
                                        Txt_FamilyID.Text = Txt_RationCardNo_BIS5.Text.Trim();
                                        Txt_RationCardNumber.Text = Txt_RationCardNo_BIS5.Text.Trim();
                                    }
                                    else
                                    {
                                        long random12DigitNumber = GenerateRandom12DigitNumber();
                                        if (Txt_FamilyID.Text == "")
                                        {
                                            Txt_FamilyID.Text = random12DigitNumber.ToString();
                                            Txt_RationCardNumber.Text = random12DigitNumber.ToString();
                                        }
                                    }

                                    Txt_MemberID.Text = (GV_MemberDetails.Rows.Count + 1).ToString();
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    Txt_MemberName_Add.Enabled = true;
                                    Txt_FatherSpouse.Enabled = true;
                                    Ddl_Gender.Enabled = true;
                                    if (GV_MemberDetails.Rows.Count == 0)
                                    {
                                        Ddl_Relation.Items.FindByValue("1").Enabled = true;
                                        Ddl_Relation.SelectedValue = "1";
                                        Ddl_Relation.Enabled = false;
                                        Txt_AadhaarNumber_Add.Text = Txt_AadhaarNo_BIS5.Text.Trim();
                                        Txt_AadhaarNumber_Add.Enabled = false;
                                    }
                                    else
                                    {
                                        Ddl_Relation.Enabled = true;
                                        Txt_AadhaarNumber_Add.Enabled = true;
                                    }
                                    Txt_MobileNumber.Enabled = true;
                                    //Ddl_SourceType.Enabled = true;
                                    Ddl_RationCardType.Enabled = true;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = true;
                                    Txt_DOB.Enabled = true;
                                    Txt_Age.Enabled = true;
                                    TxtAddress.Enabled = true;
                                    DdlDistrict.Enabled = true;
                                    DdlBlock.Enabled = true;
                                    ddlVillage.Enabled = true;
                                    Txt_PINCode.Enabled = true;
                                    break;
                                }
                            case "View":
                                {
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    Txt_MemberName_Add.Enabled = false;
                                    Txt_FatherSpouse.Enabled = false;
                                    Ddl_Gender.Enabled = false;
                                    Ddl_Relation.Enabled = false;
                                    Txt_MobileNumber.Enabled = false;
                                    Txt_AadhaarNumber_Add.Enabled = false;
                                    //Ddl_SourceType.Enabled = false;
                                    Ddl_RationCardType.Enabled = false;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = false;
                                    Txt_DOB.Enabled = false;
                                    Txt_Age.Enabled = false;
                                    TxtAddress.Enabled = false;
                                    //TxtAddress_1.Enabled = false;
                                    //TxtAddress_2.Enabled = false;
                                    DdlDistrict.Enabled = false;
                                    DdlBlock.Enabled = false;
                                    ddlVillage.Enabled = false;
                                    Txt_PINCode.Enabled = false;
                                    Ddl_DocumentType.Enabled = false;
                                    Fu_MemberDocument.Enabled = false;
                                    Txt_AttachmentRemarks.Enabled = false;
                                    break;
                                }
                            case "Edit":
                                {
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    Txt_MemberName_Add.Enabled = false;
                                    Txt_FatherSpouse.Enabled = true;
                                    Ddl_Gender.Enabled = true;
                                    Ddl_Relation.Enabled = true;
                                    Txt_MobileNumber.Enabled = true;
                                    Txt_AadhaarNumber_Add.Enabled = true;
                                    //Ddl_SourceType.Enabled = false;
                                    Ddl_RationCardType.Enabled = true;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = true;
                                    Txt_DOB.Enabled = true;
                                    Txt_Age.Enabled = true;
                                    TxtAddress.Enabled = true;
                                    //TxtAddress_1.Enabled = true;
                                    //TxtAddress_2.Enabled = true;
                                    DdlDistrict.Enabled = true;
                                    DdlBlock.Enabled = true;
                                    ddlVillage.Enabled = true;
                                    Txt_PINCode.Enabled = true;
                                    Ddl_DocumentType.Enabled = true;
                                    Fu_MemberDocument.Enabled = true;
                                    Txt_AttachmentRemarks.Enabled = true;
                                    break;
                                }
                        }
                        Upl_Member.Update();
                        break;
                    }
                    else
                    {

                        if (Session["BISLoginType"].ToString() == "B")
                            Div_Attachment_PopUp.Visible = false;
                        else if (Session["BISLoginType"].ToString() == "O")
                            Div_Attachment_PopUp.Visible = true;
                        Upl_Member.Update();
                        //Enable Disable Values To PopUp
                        switch (strType)
                        {
                            case "New":
                                {
                                    if (Txt_RationCardNo_BIS5.Text.Trim() != "")
                                    {
                                        Txt_FamilyID.Text = Txt_RationCardNo_BIS5.Text.Trim();
                                        Txt_RationCardNumber.Text = Txt_RationCardNo_BIS5.Text.Trim();
                                    }
                                    else
                                    {
                                        long random12DigitNumber = GenerateRandom12DigitNumber();
                                        if (Txt_FamilyID.Text == "")
                                        {
                                            Txt_FamilyID.Text = random12DigitNumber.ToString();
                                            Txt_RationCardNumber.Text = random12DigitNumber.ToString();
                                        }
                                    }

                                    Txt_MemberID.Text = (GV_MemberDetails.Rows.Count + 1).ToString();
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    //Txt_RationCardNumber.Enabled = false;
                                    //Txt_FamilyID.Enabled = true;
                                    //Txt_MemberID.Enabled = true;
                                    Txt_MemberName_Add.Enabled = true;
                                    Txt_FatherSpouse.Enabled = true;
                                    Ddl_Gender.Enabled = true;
                                    if (GV_MemberDetails.Rows.Count == 0)
                                    {
                                        Ddl_Relation.Items.FindByValue("1").Enabled = true;
                                        Ddl_Relation.SelectedValue = "1";
                                        Ddl_Relation.Enabled = false;
                                        Txt_AadhaarNumber_Add.Text = Txt_AadhaarNo_BIS5.Text.Trim();
                                        Txt_AadhaarNumber_Add.Enabled = false;
                                    }
                                    else
                                    {
                                        Ddl_Relation.Enabled = true;
                                        //Ddl_Relation.Items.FindByValue("1").Enabled = false;
                                        //Ddl_Relation.Items.Remove(Ddl_Relation.Items.FindByValue("1"));
                                        //ListItem item = Ddl_Relation.Items.FindByValue("1");
                                        //if (item != null)
                                        //{
                                        //    item.Attributes.CssStyle.Add("disabled", "disabled");
                                        //}
                                        Txt_AadhaarNumber_Add.Enabled = true;
                                    }
                                    Txt_MobileNumber.Enabled = true;
                                    //Txt_AadhaarNumber_Add.Enabled = true;
                                    //Ddl_SourceType.Enabled = true;
                                    Ddl_RationCardType.Enabled = true;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = true;
                                    Txt_DOB.Enabled = true;
                                    Txt_Age.Enabled = true;
                                    TxtAddress.Enabled = true;
                                    //TxtAddress_1.Enabled = true;
                                    //TxtAddress_2.Enabled = true;
                                    DdlDistrict.Enabled = true;
                                    DdlBlock.Enabled = true;
                                    ddlVillage.Enabled = true;
                                    Txt_PINCode.Enabled = true;
                                    break;
                                }
                            case "View":
                                {
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    Txt_MemberName_Add.Enabled = false;
                                    Txt_FatherSpouse.Enabled = false;
                                    Ddl_Gender.Enabled = false;
                                    Ddl_Relation.Enabled = false;
                                    Txt_MobileNumber.Enabled = false;
                                    Txt_AadhaarNumber_Add.Enabled = false;
                                    //Ddl_SourceType.Enabled = false;
                                    Ddl_RationCardType.Enabled = false;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = false;
                                    Txt_DOB.Enabled = false;
                                    Txt_Age.Enabled = false;
                                    TxtAddress.Enabled = false;
                                    //TxtAddress_1.Enabled = false;
                                    //TxtAddress_2.Enabled = false;
                                    DdlDistrict.Enabled = false;
                                    DdlBlock.Enabled = false;
                                    ddlVillage.Enabled = false;
                                    Txt_PINCode.Enabled = false;
                                    Ddl_DocumentType.Enabled = false;
                                    Fu_MemberDocument.Enabled = false;
                                    Txt_AttachmentRemarks.Enabled = false;
                                    break;
                                }
                            case "Edit":
                                {
                                    Txt_FamilyID.Enabled = false;
                                    Txt_MemberID.Enabled = false;
                                    Txt_MemberName_Add.Enabled = false;
                                    Txt_FatherSpouse.Enabled = true;
                                    Ddl_Gender.Enabled = true;
                                    Ddl_Relation.Enabled = true;
                                    Txt_MobileNumber.Enabled = true;
                                    Txt_AadhaarNumber_Add.Enabled = true;
                                    //Ddl_SourceType.Enabled = false;
                                    Ddl_RationCardType.Enabled = true;
                                    Txt_RationCardNumber.Enabled = false;
                                    Txt_MotherName.Enabled = true;
                                    Txt_DOB.Enabled = true;
                                    Txt_Age.Enabled = true;
                                    TxtAddress.Enabled = true;
                                    //TxtAddress_1.Enabled = true;
                                    //TxtAddress_2.Enabled = true;
                                    DdlDistrict.Enabled = true;
                                    DdlBlock.Enabled = true;
                                    ddlVillage.Enabled = true;
                                    Txt_PINCode.Enabled = true;
                                    Ddl_DocumentType.Enabled = true;
                                    Fu_MemberDocument.Enabled = true;
                                    Txt_AttachmentRemarks.Enabled = true;
                                    break;
                                }
                        }
                        break;
                    }
                }
            case "6":
                {
                    Div_Attachment_PopUp.Visible = true;
                    Upl_Member.Update();
                    //Enable Disable Values To PopUp
                    switch (strType)
                    {
                        case "New":
                            {
                                long random12DigitNumber = GenerateRandom12DigitNumber();
                                if (Txt_FamilyID.Text == "")
                                {
                                    Txt_FamilyID.Text = random12DigitNumber.ToString();
                                    Txt_RationCardNumber.Text = random12DigitNumber.ToString();
                                }

                                //Txt_FamilyID.Text = Txt_RationCardNo_BIS6.Text.Trim();
                                Txt_MemberID.Text = (GV_MemberDetails.Rows.Count + 1).ToString();
                                Txt_FamilyID.Enabled = false;
                                Txt_MemberID.Enabled = false;
                                //Txt_FamilyID.Enabled = true;
                                //Txt_MemberID.Enabled = true;
                                Txt_MemberName_Add.Enabled = true;
                                Txt_FatherSpouse.Enabled = true;
                                Ddl_Gender.Enabled = true;
                                if (GV_MemberDetails.Rows.Count == 0)
                                {
                                    Ddl_Relation.Items.FindByValue("1").Enabled = true;
                                    Ddl_Relation.SelectedValue = "1";
                                    Ddl_Relation.Enabled = false;
                                    //Txt_AadhaarNumber_Add.Text = Txt_AadhaarNo_BIS5.Text.Trim();
                                    //Txt_AadhaarNumber_Add.Enabled = false;
                                }
                                else
                                {
                                    Ddl_Relation.Enabled = true;
                                    //Ddl_Relation.Items.FindByValue("1").Enabled = false;
                                    //Ddl_Relation.Items.Remove(Ddl_Relation.Items.FindByValue("1"));
                                    //ListItem item = Ddl_Relation.Items.FindByValue("1");
                                    //if (item != null)
                                    //{
                                    //    item.Attributes.CssStyle.Add("disabled", "disabled");
                                    //}
                                    //Txt_AadhaarNumber_Add.Enabled = true;

                                }
                                Txt_MobileNumber.Enabled = true;
                                Txt_AadhaarNumber_Add.Enabled = true;
                                //Ddl_SourceType.Enabled = true;
                                Ddl_RationCardType.Enabled = true;
                                Txt_RationCardNumber.Enabled = false;
                                Txt_MotherName.Enabled = true;
                                Txt_DOB.Enabled = true;
                                Txt_Age.Enabled = true;
                                TxtAddress.Enabled = true;
                                //TxtAddress_1.Enabled = true;
                                //TxtAddress_2.Enabled = true;
                                DdlDistrict.Enabled = true;
                                DdlBlock.Enabled = true;
                                ddlVillage.Enabled = true;
                                Txt_PINCode.Enabled = true;
                                break;
                            }
                        case "View":
                            {
                                Txt_FamilyID.Enabled = false;
                                Txt_MemberID.Enabled = false;
                                Txt_MemberName_Add.Enabled = false;
                                Txt_FatherSpouse.Enabled = false;
                                Ddl_Gender.Enabled = false;
                                //Ddl_Relation.Enabled = false;
                                Txt_MobileNumber.Enabled = false;
                                Txt_AadhaarNumber_Add.Enabled = false;
                                //Ddl_SourceType.Enabled = false;
                                //Ddl_RationCardType.Enabled = false;
                                Txt_RationCardNumber.Enabled = false;
                                Txt_MotherName.Enabled = false;
                                Txt_DOB.Enabled = false;
                                Txt_Age.Enabled = false;
                                TxtAddress.Enabled = false;
                                //TxtAddress_1.Enabled = false;
                                //TxtAddress_2.Enabled = false;
                                //DdlDistrict.Enabled = false;
                                //DdlBlock.Enabled = false;
                                //ddlVillage.Enabled = false;
                                Txt_PINCode.Enabled = false;
                                break;
                            }
                        case "Edit":
                            {
                                Txt_FamilyID.Enabled = false;
                                Txt_MemberID.Enabled = false;
                                Txt_MemberName_Add.Enabled = false;
                                Txt_FatherSpouse.Enabled = true;
                                Ddl_Gender.Enabled = false;
                                //Ddl_Relation.Enabled = false;
                                Txt_MobileNumber.Enabled = true;
                                Txt_AadhaarNumber_Add.Enabled = true;
                                //Ddl_SourceType.Enabled = false;
                                //Ddl_RationCardType.Enabled = false;
                                Txt_RationCardNumber.Enabled = false;
                                Txt_MotherName.Enabled = true;
                                Txt_DOB.Enabled = true;
                                Txt_Age.Enabled = true;
                                TxtAddress.Enabled = true;
                                //TxtAddress_1.Enabled = true;
                                //TxtAddress_2.Enabled = true;
                                //DdlDistrict.Enabled = false;
                                //DdlBlock.Enabled = false;
                                //ddlVillage.Enabled = false;
                                Txt_PINCode.Enabled = true;
                                break;
                            }
                    }
                    break;
                }
            case "7":
                Div_Attachment_PopUp.Visible = true;
                Upl_Member.Update();
                //Enable Disable Values To PopUp
                switch (strType)
                {
                    case "New":
                        {
                            long random12DigitNumber = GenerateRandom12DigitNumber();
                            if (Txt_FamilyID.Text == "")
                            {
                                Txt_FamilyID.Text = random12DigitNumber.ToString();
                                Txt_RationCardNumber.Text = random12DigitNumber.ToString();
                            }

                            //Txt_FamilyID.Text = Txt_RationCardNo_BIS6.Text.Trim();
                            Txt_MemberID.Text = (GV_MemberDetails.Rows.Count + 1).ToString();
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            //Txt_FamilyID.Enabled = true;
                            //Txt_MemberID.Enabled = true;
                            Txt_MemberName_Add.Enabled = true;
                            Txt_FatherSpouse.Enabled = true;
                            Ddl_Gender.Enabled = true;
                            if (GV_MemberDetails.Rows.Count == 0)
                            {
                                Ddl_Relation.SelectedValue = "1";
                                Ddl_Relation.Enabled = false;
                            }
                            else
                            {
                                Ddl_Relation.Enabled = true;
                            }
                            Txt_MobileNumber.Enabled = true;
                            Txt_AadhaarNumber_Add.Enabled = true;
                            //Ddl_SourceType.Enabled = true;
                            Ddl_RationCardType.Enabled = true;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = true;
                            Txt_DOB.Enabled = true;
                            Txt_Age.Enabled = true;
                            TxtAddress.Enabled = true;
                            //TxtAddress_1.Enabled = true;
                            //TxtAddress_2.Enabled = true;
                            DdlDistrict.Enabled = true;
                            DdlBlock.Enabled = true;
                            ddlVillage.Enabled = true;
                            Txt_PINCode.Enabled = true;
                            break;
                        }
                    case "View":
                        {
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            Txt_MemberName_Add.Enabled = false;
                            Txt_FatherSpouse.Enabled = false;
                            Ddl_Gender.Enabled = false;
                            //Ddl_Relation.Enabled = false;
                            Txt_MobileNumber.Enabled = false;
                            Txt_AadhaarNumber_Add.Enabled = false;
                            //Ddl_SourceType.Enabled = false;
                            //Ddl_RationCardType.Enabled = false;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = false;
                            Txt_DOB.Enabled = false;
                            Txt_Age.Enabled = false;
                            TxtAddress.Enabled = false;
                            //TxtAddress_1.Enabled = false;
                            //TxtAddress_2.Enabled = false;
                            //DdlDistrict.Enabled = false;
                            //DdlBlock.Enabled = false;
                            //ddlVillage.Enabled = false;
                            Txt_PINCode.Enabled = false;
                            break;
                        }
                    case "Edit":
                        {
                            Txt_FamilyID.Enabled = false;
                            Txt_MemberID.Enabled = false;
                            Txt_MemberName_Add.Enabled = false;
                            Txt_FatherSpouse.Enabled = true;
                            Ddl_Gender.Enabled = false;
                            //Ddl_Relation.Enabled = false;
                            Txt_MobileNumber.Enabled = true;
                            Txt_AadhaarNumber_Add.Enabled = true;
                            //Ddl_SourceType.Enabled = false;
                            //Ddl_RationCardType.Enabled = false;
                            Txt_RationCardNumber.Enabled = false;
                            Txt_MotherName.Enabled = true;
                            Txt_DOB.Enabled = true;
                            Txt_Age.Enabled = true;
                            TxtAddress.Enabled = true;
                            //TxtAddress_1.Enabled = true;
                            //TxtAddress_2.Enabled = true;
                            //DdlDistrict.Enabled = false;
                            //DdlBlock.Enabled = false;
                            //ddlVillage.Enabled = false;
                            Txt_PINCode.Enabled = true;
                            break;
                        }
                }
                break;
        }
    }

    #region Member Details - Grid Events
    private DataTable GV_MemberDetails_GetData()
    {
        DataTable dataTable = new DataTable();
        return dataTable;
    }

    private void GV_MemberDetails_BindData(string Str_Type)
    {
        DataTable Dt_MemberDetails = new DataTable();
        Dt_MemberDetails = (DataTable)ViewState["MemberDetails"];
        if (Dt_MemberDetails != null)
        {
            if (Dt_MemberDetails.Rows.Count > 0)
            {
                if (Str_Type == "C")
                {
                    DataView DataView = new DataView(Dt_MemberDetails);
                    if(!string.IsNullOrEmpty(DataView[0]["MEMBER_ID"].ToString()))
                    {
                        Dt_MemberDetails.DefaultView.Sort = "RELATION_CODE ASC";
                        GV_MemberDetails.AllowPaging = false;
                        GV_MemberDetails.DataSource = Dt_MemberDetails.DefaultView;
                        GV_MemberDetails.DataBind();
                    }
                    else
                    {
                        Dt_MemberDetails.DefaultView.Sort = "RELATION_CODE ASC";
                        GridView1.AllowPaging = false;
                        GridView1.DataSource = Dt_MemberDetails.DefaultView;
                        GridView1.DataBind();
                    }
                }
                else if (Str_Type == "V")
                {
                    DataView dv = new DataView(Dt_MemberDetails);
                    dv.RowFilter = "MUHCS_Status = 'D'";
                    if (dv.Count > 0)
                    {
                        GrdShowDetails.DataSource = dv;
                        GrdShowDetails.DataBind();
                        Div_MemberSearch.Visible = true;
                        divEnrollmentdetails.Visible = true;
                        string Source_type = dv[0]["Source_Type"].ToString();
                        HdnSourceName.Value = dv[0]["MEMBER_NAME"].ToString();
                        if (!string.IsNullOrEmpty(Source_type))
                        {
                            string str = Source_type;
                            Ddl_Category.ClearSelection();
                            Ddl_Category.Items.FindByValue(str).Enabled = false;
                        }
                    }
                    else
                    {

                        GrdShowDetails.DataSource = null;
                        GrdShowDetails.DataBind();
                        Div_MemberSearch.Visible = false;
                        ShowMessage("", "There are no records to display.", "", "");
                    }
                }
            }
        }
        else
        {
            GV_MemberDetails.DataSource = null;
            GV_MemberDetails.DataBind();
        }
        switch (Ddl_Category.SelectedValue)
        {
            case "1":
                break;
            case "2":
                break;
            case "3":
                break;
            case "4":
                break;
            case "5":
                {
                    if (Session["BISLoginType"].ToString() == "B")
                    {
                        if (Str_Type == "C")
                        {
                            //Div_MemberDetails.Visible = true;
                            Div_Plan.Visible = true;
                        }
                        else
                        {
                            Div_Plan.Visible = false;
                        }
                        Rbl_PaymentMode.Items[2].Enabled = false;
                        Rbl_PaymentMode.Items[3].Enabled = false;
                        Div_Attachment_PopUp.Visible = false;
                    }
                    else if (Session["BISLoginType"].ToString() == "O")
                    {
                        if (Session["UserRole"].ToString().Trim() == "SHA DEO")
                        {
                            Div_OfflineEnrollID.Visible = true;
                            if (Str_Type == "C")
                            {
                                //Div_MemberDetails.Visible= true;
                                Div_Plan.Visible = true;
                            }
                            else
                                Div_Plan.Visible = false;
                            Rbl_PaymentMode.Items[0].Enabled = false;
                            Rbl_PaymentMode.Items[1].Enabled = false;
                            Rbl_PaymentMode.Items[3].Enabled = false;
                            Div_Attachment_PopUp.Visible = true;
                        }
                        else
                        {
                            if (Str_Type == "C")
                            {
                                //Div_MemberDetails.Visible= true;
                                Div_Plan.Visible = true;
                            }
                            else
                                Div_Plan.Visible = false;
                            Rbl_PaymentMode.Items[2].Enabled = false;
                            Div_Attachment_PopUp.Visible = true;
                        }
                    }
                    break;
                }
            case "6":
                {
                    break;
                }
            case "7":
                break;
        }
        Upl_Member.Update();
    }
    protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                string EnrollmentID = DataBinder.Eval(e.Row.DataItem, "ENROLLMENT_ID").ToString();
                string MemberID = DataBinder.Eval(e.Row.DataItem, "MEMBER_ID").ToString();
                string MuchsID = DataBinder.Eval(e.Row.DataItem, "MUCHS_ID").ToString();
                string PmjayID = DataBinder.Eval(e.Row.DataItem, "PMJAY_ID").ToString();
                string AbhaID = DataBinder.Eval(e.Row.DataItem, "ABHA_ID").ToString();
                string strDOB = DataBinder.Eval(e.Row.DataItem, "DOB").ToString();
                string strEkycStatus = DataBinder.Eval(e.Row.DataItem, "EKYC_STATUS").ToString();
                //string photoFileName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Photo_File"));


                //ImageButton img = (ImageButton)e.Row.FindControl("imgPhoto");
                //string base64String = string.Empty;
                //if (!string.IsNullOrEmpty(photoFileName))
                //{
                //    string fullPath = Path.Combine(uploadFolder, photoFileName);

                //    if (File.Exists(fullPath))
                //    {
                //        byte[] imageBytes = File.ReadAllBytes(fullPath);
                //        base64String = Convert.ToBase64String(imageBytes);
                //        string imageDataUrl = "data:image/png;base64," + base64String;

                //        img.ImageUrl = imageDataUrl;
                //    }
                //    else
                //    {
                        
                //        img.ImageUrl = "~/images/ICONS/Icon_User1.png";
                //    }
                //}
                //else
                //{                    
                //    img.ImageUrl = "~/images/ICONS/Icon_User1.png";
                //}
                //byte[] photo = DataBinder.Eval(e.Row.DataItem, "Photo") as byte[];
                //string base64String = DataBinder.Eval(e.Row.DataItem, "Photo") as string;
                //byte[] photo = null;
                //if (base64String != null)
                //{
                //    photo = Convert.FromBase64String(base64String);
                //}
                //byte[] photo = (byte[])DataBinder.Eval(e.Row.DataItem, "Photo");
                //Hide or Show Columns
                //if (strTranType == "C")
                //{
                //    //if (Session["BISLoginType"].ToString() == "B")
                //    //{
                //    //    for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
                //    //    {
                //    //        if (GV_MemberDetails.Columns[i] is BoundField)
                //    //        {
                //    //            BoundField boundField = (BoundField)GV_MemberDetails.Columns[i];
                //    //            if (boundField.DataField == "ENROLLMENT_ID" || boundField.DataField == "MOBILE_NO" || boundField.DataField == "EKYC_STATUS" || boundField.DataField == "MUCHS_ID" || boundField.DataField == "PMJAY_ID" || boundField.DataField == "ABHA_ID")
                //    //            {
                //    //                GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                e.Row.Cells[i].Visible = false;
                //    //            }
                //    //        }
                //    //        if (GV_MemberDetails.Columns[i] is ButtonField)
                //    //        {
                //    //            ButtonField buttonField = (ButtonField)GV_MemberDetails.Columns[i];
                //    //            if (buttonField.CommandName == "View")
                //    //            {
                //    //                if (Btn_AddMemberPopup.Visible == true)
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                //    //                    e.Row.Cells[i].Visible = true;
                //    //                }
                //    //                else
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                    e.Row.Cells[i].Visible = false;
                //    //                }
                //    //            }
                //    //            else if (buttonField.CommandName == "Change")
                //    //            {
                //    //                if (Btn_AddMemberPopup.Visible == true)
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                //    //                    e.Row.Cells[i].Visible = true;
                //    //                }
                //    //                else
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                    e.Row.Cells[i].Visible = false;
                //    //                }
                //    //            }
                //    //            else if (buttonField.CommandName == "eKyc" || buttonField.CommandName == "Abha" || buttonField.CommandName == "Download")
                //    //            {
                //    //                GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                e.Row.Cells[i].Visible = false;
                //    //            }
                //    //        }

                //    //    }
                //    //}
                //    // if (Session["BISLoginType"].ToString() == "O")
                //    //{
                //    //    for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
                //    //    {
                //    //        if (GV_MemberDetails.Columns[i] is BoundField)
                //    //        {
                //    //            BoundField boundField = (BoundField)GV_MemberDetails.Columns[i];
                //    //            if (boundField.DataField == "ENROLLMENT_ID" || boundField.DataField == "MOBILE_NO" || boundField.DataField == "EKYC_STATUS" || boundField.DataField == "MUCHS_ID" || boundField.DataField == "PMJAY_ID" || boundField.DataField == "ABHA_ID")
                //    //            {
                //    //                GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                e.Row.Cells[i].Visible = false;
                //    //            }
                //    //        }
                //    //        if (GV_MemberDetails.Columns[i] is ButtonField)
                //    //        {
                //    //            ButtonField buttonField = (ButtonField)GV_MemberDetails.Columns[i];
                //    //            if (buttonField.CommandName == "View")
                //    //            {
                //    //                if (Btn_AddMemberPopup.Visible == true)
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                //    //                    e.Row.Cells[i].Visible = true;
                //    //                }
                //    //                else
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                    e.Row.Cells[i].Visible = false;
                //    //                }
                //    //            }
                //    //            else if (buttonField.CommandName == "Change")
                //    //            {
                //    //                if (Btn_AddMemberPopup.Visible == true)
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                //    //                    e.Row.Cells[i].Visible = true;
                //    //                }
                //    //                else
                //    //                {
                //    //                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                    e.Row.Cells[i].Visible = false;
                //    //                }
                //    //            }
                //    //            else if (buttonField.CommandName == "eKyc" || buttonField.CommandName == "Abha" || buttonField.CommandName == "Download")
                //    //            {
                //    //                GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                //    //                e.Row.Cells[i].Visible = false;
                //    //            }
                //    //        }
                //    //    }
                //    //}

                //    //Hide Photo Column
                //    for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
                //    {
                //        if (GV_MemberDetails.Columns[i] is TemplateField)
                //        {
                //            TemplateField templateField = (TemplateField)GV_MemberDetails.Columns[i];

                //            if (templateField.HeaderText == "Photo")
                //            {
                //                GV_MemberDetails.Columns[i].Visible = false;
                //                break;
                //            }
                //        }
                //    }
                //}
                if (strTranType == "V")
                {
                    if (Session["BISLoginType"].ToString() == "B")
                    {
                        //Div_VEnrollID
                        for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
                        {
                            if (GV_MemberDetails.Columns[i] is BoundField)
                            {
                                BoundField boundField = (BoundField)GV_MemberDetails.Columns[i];
                                if (boundField.DataField == "ENROLLMENT_ID")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                                    e.Row.Cells[i].Visible = false;
                                    try
                                    {
                                        if (strBindMode == "B")
                                        {
                                            Div_VEnrollID.Visible = true;
                                            Lbl_VEnrollID.Text = EnrollmentID;
                                        }
                                        else
                                        {
                                            Div_VEnrollID.Visible = false;
                                            Lbl_VEnrollID.Text = "";
                                        }
                                    }
                                    catch
                                    {

                                    }
                                }
                                else if (boundField.DataField == "MOBILE_NO")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                                    e.Row.Cells[i].Visible = false;
                                }
                                else if (boundField.DataField == "EKYC_STATUS" || boundField.DataField == "MUCHS_ID" || boundField.DataField == "PMJAY_ID" || boundField.DataField == "ABHA_ID")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                    e.Row.Cells[i].Visible = true;
                                }
                                else if (boundField.DataField == "DOB")
                                {
                                    DateTime FormattedDOB;
                                    if (DateTime.TryParseExact(e.Row.Cells[i].Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                                    {
                                        e.Row.Cells[i].Text = FormattedDOB.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        //e.Row.Cells[i].Text = e.Row.Cells[i].Text.Substring(0,10);
                                    }
                                }
                            }
                            if (GV_MemberDetails.Columns[i] is ButtonField)
                            {
                                ButtonField buttonField = (ButtonField)GV_MemberDetails.Columns[i];
                                if (buttonField.CommandName == "Change")
                                {
                                    if (strEkycStatus.Trim().ToLower() == "unverified")
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        e.Row.Cells[i].Visible = true;
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ctrl.Visible = false;
                                            }
                                        }
                                    }
                                    //GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                                    //e.Row.Cells[i].Visible = false;
                                }
                                else if (buttonField.CommandName == "eKyc")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                    e.Row.Cells[i].ToolTip = "Perform eKYC";
                                    if (strEkycStatus.Trim().ToLower() == "pending isa" || strEkycStatus.Trim().ToLower() == "pending sha")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_pending.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Pending";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "verified")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_verified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Verified";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "rejected")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_rejected.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Rejected";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "unverified")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = true;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_unverified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "Perform E-KYC";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                //ctrl.Visible = false;
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_unverified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "Perform E-KYC";
                                            }
                                        }
                                    }
                                }
                                else if (buttonField.CommandName == "Abha")
                                {
                                    if (MuchsID.Trim() != "" && AbhaID == "")
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        e.Row.Cells[i].Visible = true;
                                        e.Row.Cells[i].ToolTip = "Create ABHA number";
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ctrl.Visible = false;
                                            }
                                        }
                                    }
                                }
                                else if (buttonField.CommandName == "Download")
                                {
                                    if (MuchsID.Trim() == "")
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ctrl.Visible = false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        e.Row.Cells[i].Visible = true;
                                        e.Row.Cells[i].ToolTip = "Download MUHCS PMAJAY card";
                                    }
                                }
                            }
                        }
                    }
                    else if (Session["BISLoginType"].ToString() == "O")
                    {
                        for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
                        {
                            if (GV_MemberDetails.Columns[i] is BoundField)
                            {
                                BoundField boundField = (BoundField)GV_MemberDetails.Columns[i];
                                if (boundField.DataField == "ENROLLMENT_ID" || boundField.DataField == "MOBILE_NO")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                                    e.Row.Cells[i].Visible = false;
                                    try
                                    {
                                        if (strBindMode == "B" && ViewState["NewEnrollmentID"].ToString() != "")
                                        {
                                            Div_VEnrollID.Visible = true;
                                            Lbl_VEnrollID.Text = EnrollmentID;
                                        }
                                        else
                                        {
                                            Div_VEnrollID.Visible = false;
                                            Lbl_VEnrollID.Text = "";
                                        }
                                    }
                                    catch
                                    {

                                    }
                                }
                                else if (boundField.DataField == "EKYC_STATUS" || boundField.DataField == "MUCHS_ID" || boundField.DataField == "PMJAY_ID" || boundField.DataField == "ABHA_ID")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                    e.Row.Cells[i].Visible = true;
                                }
                                else if (boundField.DataField == "DOB")
                                {
                                    DateTime FormattedDOB;
                                    if (DateTime.TryParseExact(e.Row.Cells[i].Text.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                                    {
                                        e.Row.Cells[i].Text = FormattedDOB.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        //e.Row.Cells[i].Text = e.Row.Cells[i].Text.Substring(0,10);
                                    }
                                }
                            }
                            if (GV_MemberDetails.Columns[i] is ButtonField)
                            {
                                ButtonField buttonField = (ButtonField)GV_MemberDetails.Columns[i];
                                if (buttonField.CommandName == "Change")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = false;
                                    e.Row.Cells[i].Visible = false;
                                }
                                else if (buttonField.CommandName == "eKyc")
                                {
                                    GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                    e.Row.Cells[i].ToolTip = "Perform eKYC";
                                    if (strEkycStatus.Trim().ToLower() == "pending isa" || strEkycStatus.Trim().ToLower() == "pending sha")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_pending.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Pending";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "verified")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_verified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Verified";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "rejected")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_rejected.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "E-KYC Rejected";
                                            }
                                        }
                                    }
                                    else if (strEkycStatus.Trim().ToLower() == "unverified")
                                    {
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ((WebControl)ctrl).Enabled = true;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_unverified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "Perform E-KYC";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                //ctrl.Visible = false;
                                                ((WebControl)ctrl).Enabled = false;
                                            }
                                            if (ctrl is ImageButton)
                                            {
                                                ImageButton imgCtrl = (ImageButton)ctrl;
                                                imgCtrl.ImageUrl = "~/images/ICONS/ekyc_unverified.png";
                                                imgCtrl.Height = 25;
                                                imgCtrl.Width = 25;
                                                imgCtrl.ToolTip = "Perform E-KYC";
                                            }
                                        }
                                    }
                                }
                                else if (buttonField.CommandName == "Abha")
                                {
                                    if (MuchsID.Trim() != "" && AbhaID == "")
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        e.Row.Cells[i].Visible = true;
                                        e.Row.Cells[i].ToolTip = "Create ABHA number";
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ctrl.Visible = false;
                                            }
                                        }
                                    }
                                }
                                else if (buttonField.CommandName == "Download")
                                {
                                    if (MuchsID.Trim() == "")
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        foreach (Control ctrl in e.Row.Cells[i].Controls)
                                        {
                                            if (ctrl is WebControl)
                                            {
                                                ctrl.Visible = false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        GV_MemberDetails.HeaderRow.Cells[i].Visible = true;
                                        e.Row.Cells[i].Visible = true;
                                        e.Row.Cells[i].ToolTip = "Download MUHCS PMAJAY card";
                                    }
                                }
                            }
                        }
                    }
                }
                var imgPhoto = (ImageButton)e.Row.FindControl("imgPhoto");
                string memberId = DataBinder.Eval(e.Row.DataItem, "MEMBER_ID").ToString();
                imgPhoto.Attributes["data-member-id"] = memberId;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Button btnUpload = (Button)e.Row.FindControl("btnHiddenUpload");

                    if (btnUpload != null)
                    {
                        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
                        if (scriptManager != null)
                        {
                            scriptManager.RegisterPostBackControl(btnUpload);
                        }
                    }

                    // Set image if photo exists
                    string photoFileName = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Photo_File"));
                    ImageButton img = (ImageButton)e.Row.FindControl("imgPhoto");
                    string base64String = string.Empty;
                    if (!string.IsNullOrEmpty(photoFileName))
                    {
                        string fullPath = Path.Combine(uploadFolder, photoFileName);

                        if (File.Exists(fullPath))
                        {
                            byte[] imageBytes = File.ReadAllBytes(fullPath);
                            base64String = Convert.ToBase64String(imageBytes);
                            string imageDataUrl = "data:image/png;base64," + base64String;

                            img.ImageUrl = imageDataUrl;
                        }
                        else
                        {

                            img.ImageUrl = "~/images/ICONS/Icon_User1.png";
                        }
                    }
                    else
                    {
                        img.ImageUrl = "~/images/ICONS/Icon_User1.png";
                    }
                    //if (photo != null && photo.Length > 0)
                    //{
                    //    ImageButton img = (ImageButton)e.Row.FindControl("imgPhoto");
                    //    string base64 = Convert.ToBase64String(photo);
                    //    img.ImageUrl = "data:image/png;base64," + base64;
                    //}
                }
                Div_MemberDetails.Visible = true;
            }
            catch (Exception ex)
            {

            }
            switch (Ddl_Category.SelectedValue)
            {
                case "1":
                    {
                        break;
                    }
                case "2":
                    {
                        break;
                    }
                case "3":
                    {
                        break;
                    }
                case "4":
                    {
                        break;
                    }
                case "5":
                    {
                        //if (strTranType == "C")
                        //{
                        //    BtnSave.Visible = true;
                        //}
                        //else if (strTranType == "V")
                        //{
                        //    BtnSave.Visible = false;
                        //}
                        Upl_Member.Update();
                        break;
                    }
                case "6":
                    {
                        if (strTranType == "C")
                        {
                            BtnSave.Visible = true;
                        }
                        else if (strTranType == "V")
                        {
                            BtnSave.Visible = false;
                        }
                        Upl_Member.Update();
                        break;
                    }
                case "7":
                    {
                        if (strTranType == "C")
                        {
                            BtnSave.Visible = true;
                        }
                        else if (strTranType == "V")
                        {
                            BtnSave.Visible = false;
                        }
                        Upl_Member.Update();
                        break;
                    }
            }
        }
        Upl_Member.Update();
    }
    protected void GV_MemberDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName.ToString())
        {
            case "View":
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    if (rowIndex >= 0 && rowIndex < GV_MemberDetails.Rows.Count)
                    {
                        GridViewRow row = GV_MemberDetails.Rows[rowIndex];

                        //Assign Values To PopUp
                        string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                        string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                        AssignValues_MemberPopUp(row.RowIndex);
                        EnableDisable_MemberPopUpControls("View");
                        Btn_AddMember.Visible = false;
                        Btn_UpdateMember.Visible = false;
                        Btn_CloseMemberPopup.Visible = true;
                        //string script = "ShowHide_MemberPopup('S');";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                        Upl_Member.Update();
                        MPE_ViewMember.Show();
                        //ClientScript.RegisterStartupScript(this.GetType(), "OpenPopupScript", script, true);
                        //string script = "OnUpdated();";
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                        //Upl_MemberModel.Update();


                    }
                    break;
                }
            //case "Update":
            //    {
            //        AssignValues_MemberPopUp(row.RowIndex);
            //        EnableDisable_MemberPopUpControls("View");
            //        Btn_AddMember.Visible = false;
            //        Btn_UpdateMember.Visible = false;
            //        //ClientScript.RegisterStartupScript(this.GetType(), "OpenPopupScript", script, true);
            //        string script = "ShowHide_MemberPopup('S');";
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
            //        break;
            //    }
            case "Change":
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    GridViewRow row = GV_MemberDetails.Rows[rowIndex];

                    //Assign Values To PopUp
                    string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                    string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                    AssignValues_MemberPopUp(row.RowIndex);
                    EnableDisable_MemberPopUpControls("Edit");
                    Btn_AddMember.Visible = false;
                    Btn_UpdateMember.Visible = true;
                    //ClientScript.RegisterStartupScript(this.GetType(), "OpenPopupScript", script, true);
                    //string script = "ShowHide_MemberPopup('S');";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    Upl_MemberModel.Update();
                    Upl_Member.Update();
                    MPE_NewMember.Show();
                    break;
                }
            case "Refresh":
                {
                    break;
                }
            case "Download":
                {
                    string strCardURL = Request.Url.ToString();
                    ClientScript.RegisterStartupScript(this.GetType(), "openWindow", "openPopup(" + strCardURL + ");", true);
                    break;
                }
            case "eKyc":
                {
                    if (Session["BISLoginType"].ToString() == "B" || (Session["BISLoginType"].ToString() == "O" && Lbl_VEnrollID.Text.Length > 5))
                    {
                        int rowIndex = Convert.ToInt32(e.CommandArgument);
                        GridViewRow row = GV_MemberDetails.Rows[rowIndex];
                        //Assign Values To PopUp
                        string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                        string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                        string strRelation = GV_MemberDetails.DataKeys[row.RowIndex].Values["RELATION"].ToString();
                        string base64String = GV_MemberDetails.DataKeys[row.RowIndex].Values["Photo"].ToString();
                        byte[] photo = Convert.FromBase64String(base64String);

                        if (photo != null && photo.Length > 0)
                        {
                            if (strRelation.ToLower() != "self")
                            {
                                if (IsSelfeKycDone())
                                {
                                    ViewState["eKycMemberRegNo"] = strMemberRegNo;
                                    string script = "ShowHide_eKycPopup('S');";
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                                    Upl_MemberModel.Update();
                                    Upl_Member.Update();
                                }
                                else
                                {
                                    ShowMessage("", "", "", "eKYC for self to be completed first.");
                                }
                            }
                            else
                            {
                                ViewState["eKycMemberRegNo"] = strMemberRegNo;
                                string script = "ShowHide_eKycPopup('S');";
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                                Upl_MemberModel.Update();
                                Upl_Member.Update();
                            }
                        }
                        else
                        {
                            ShowMessage("", "", "", "Kindly upload a photo prior to performing eKYC.");
                        }
                    }
                    else
                    {
                        int rowIndex = Convert.ToInt32(e.CommandArgument);
                        GridViewRow row = GV_MemberDetails.Rows[rowIndex];

                        //Assign Values To PopUp
                        string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                        string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                        string base64String = GV_MemberDetails.DataKeys[row.RowIndex].Values["Photo"].ToString();
                        byte[] photo = Convert.FromBase64String(base64String);
                        if (photo != null && photo.Length > 0)
                        {
                            ViewState["eKycMemberRegNo"] = strMemberRegNo;
                            string script = "ShowHide_eKycPopup('S');";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                            Upl_MemberModel.Update();
                            Upl_Member.Update();
                        }
                        else
                        {
                            ShowMessage("", "", "", "Kindly upload a photo prior to performing eKYC.");
                        }
                    }


                    break;
                }
            case "Abha":
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    GridViewRow row = GV_MemberDetails.Rows[rowIndex];

                    //Assign Values To PopUp
                    string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                    string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();

                    string strRedirectURL = "";
                    strRedirectURL = QueryStringModule.Encrypt("../CGHS/PreAuthDraftReq_ABHA.aspx?EID='" + strMemberRegNo + "'");
                    Response.Redirect(strRedirectURL);
                    break;
                }
                //case "SelectPhoto":
                //    {
                //        int rowIndex = Convert.ToInt32(e.CommandArgument);
                //        GridViewRow row = GV_MemberDetails.Rows[rowIndex];
                //        Hdn_MemberIDPhoto.Value= GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                //        break;
                //    }

        }
    }
    protected void GV_MemberDetails_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GV_MemberDetails.PageIndex = e.NewPageIndex;
        GV_MemberDetails_BindData(strTranType);
    }
    #endregion

    private bool IsSelfeKycDone()
    {
        for (int i = 0; i < GV_MemberDetails.Rows.Count; i++)
        {
            string strRelation = GV_MemberDetails.DataKeys[i].Values["RELATION"].ToString();// DataBinder.Eval(GV_MemberDetails.Rows[i].ge .DataItem, "RELATION").ToString();
            string strMUCHSID = GV_MemberDetails.DataKeys[i].Values["MUCHS_ID"].ToString();//DataBinder.Eval(GV_MemberDetails.Rows[i].DataItem, "MUCHS_ID").ToString();
            if (strRelation.ToLower() == "self" && strMUCHSID.Trim() != "")
            {
                return true;
            }
        }
        return false;
    }
    //protected void btnAdvSearch_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (FinalValidation_VerifySearch())
    //        {
    //            //ViewState["VerificationMode"] = "submit";
    //            strBindMode = "S";
    //            FillMemberDeatails("submit");
    //        }
    //        Upl_Member.Update();
    //    }
    //    catch (HttpException ex)
    //    {
    //        ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
    //        ShowMessage("", "", "", "There seems to be problem in network connectivity. please try again.");
    //    }
    //    catch (Exception ex)
    //    {
    //        ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
    //        ShowMessage("", "", "", "There seems to be an exception. please inform the it team. " + ex.Message);
    //    }
    //}



    //protected void Rbl_Type_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    //string reDirectURL = string.Empty;
    //    //if (Rbl_Type.SelectedValue == "C")
    //    //{
    //    //    reDirectURL = QueryStringModule.Encrypt("../Payer/BeneficiaryTypeChange.aspx?type=C");
    //    //}
    //    //else if (Rbl_Type.SelectedValue == "V")
    //    //{
    //    //    reDirectURL = QueryStringModule.Encrypt("../Payer/BeneficiaryTypeChange.aspx?type=V");
    //    //}
    //    //Response.Redirect(reDirectURL, false);
    //}



    protected void Btn_eKycSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Validation_eKycSubmit())
            {
                if (Fu_Aadhaar_Front.HasFile && Fu_Aadhaar_Back.HasFile)
                {
                    string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                    //string TempSaveLocation = SaveLocation + @"TEMP\";
                    if (!Directory.Exists(SaveLocation))
                    {
                        Directory.CreateDirectory(SaveLocation);
                    }
                    string strFileName_AadhaarFront = "", fextFileName_AadhaarFront = "";
                    string strFileName_AadhaarBack = "", fextFileName_AadhaarBack = "";

                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    fextFileName_AadhaarFront = System.IO.Path.GetExtension(this.Fu_Aadhaar_Front.PostedFile.FileName);
                    fextFileName_AadhaarBack = System.IO.Path.GetExtension(this.Fu_Aadhaar_Back.PostedFile.FileName);
                    strFileName_AadhaarFront = ViewState["eKycMemberRegNo"].ToString().Trim() + "_Aadhaar_Front_" + strDate.Trim().ToLower() + fextFileName_AadhaarFront;
                    strFileName_AadhaarBack = ViewState["eKycMemberRegNo"].ToString().Trim() + "_Aadhaar_Back_" + strDate.Trim().ToLower() + fextFileName_AadhaarBack;
                    Fu_Aadhaar_Front.PostedFile.SaveAs(SaveLocation + strFileName_AadhaarFront);
                    Fu_Aadhaar_Back.PostedFile.SaveAs(SaveLocation + strFileName_AadhaarBack);

                    BIS_MemberAttachmentDetails_eKYC obj_MemberAttachmentDetails_eKYC = new BIS_MemberAttachmentDetails_eKYC();
                    obj_MemberAttachmentDetails_eKYC.Member_Registration_No = ViewState["eKycMemberRegNo"].ToString().Trim();
                    List<BIS_MemberAttachmentDetails> lst_MemberAttachmentDetails = new List<BIS_MemberAttachmentDetails>();
                    BIS_MemberAttachmentDetails obj_MemberAttachmentDetails_Front = new BIS_MemberAttachmentDetails
                    {
                        Category_Type = "BIS_EKYC",
                        Member_Filename = strFileName_AadhaarFront,
                        Member_FileType = "BIS_EKYC_AADHAAR_FRONT",
                        Member_FilePath = SaveLocation + strFileName_AadhaarFront,
                        Member_FileStatus = "A",
                        Member_Comments = "eKyc Aadhaar Front Page"
                    };
                    lst_MemberAttachmentDetails.Add(obj_MemberAttachmentDetails_Front);
                    BIS_MemberAttachmentDetails obj_MemberAttachmentDetails_Back = new BIS_MemberAttachmentDetails
                    {
                        Category_Type = "BIS_EKYC",
                        Member_Filename = strFileName_AadhaarBack,
                        Member_FileType = "BIS_EKYC_AADHAAR_BACK",
                        Member_FilePath = SaveLocation + strFileName_AadhaarBack,
                        Member_FileStatus = "A",
                        Member_Comments = "eKyc Aadhaar Back Page"
                    };
                    lst_MemberAttachmentDetails.Add(obj_MemberAttachmentDetails_Back);
                    obj_MemberAttachmentDetails_eKYC.MemberAttachmentDetails = lst_MemberAttachmentDetails;
                    string StrResponse = objModel_Member.InsertMemberAttachmentDetails(obj_MemberAttachmentDetails_eKYC);
                    if (StrResponse.ToLower().Contains("success"))
                    {
                        InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                        objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
                        objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                        objFinalMem.VerifiedStatus = "R";
                        objFinalMem.VerifiedLevel = "1";
                        objFinalMem.Weightage = 0;
                        string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);

                        FillMemberDeatails("submit");
                        ShowMessage("", "Enrollment eKyc verification is submitted successfully. Your verification is pending with ISA BIS.", "", "");
                        //Upl_eKyc.Update();
                        Upl_Message.Update();
                    }
                    else
                    {
                        ShowMessage("", "Something went wrong Please reachout to IT team", "", "");
                    }
                    MPE_NewMember.Show();

                }
            }
        }
        catch
        {

        }

    }
    private bool Validation_eKycSubmit()
    {
        if (txt_Ekyc_AadhaarNo.Text.Trim() == "")
        {
            ShowMessage("", "", "Please enter Aadhaar Card Number.", "");
            return false;
        }
        if (!Fu_Aadhaar_Front.HasFile)
        {
            ShowMessage("", "", "Please Upload Aadhaar Card (Front Side).", "");
            return false;
        }
        if (!Fu_Aadhaar_Back.HasFile)
        {
            ShowMessage("", "", "Please Upload Aadhaar Card (Back Side).", "");
            return false;
        }
        if (Fu_Aadhaar_Front.HasFile)
        {
            int fileSize = Fu_Aadhaar_Front.PostedFile.ContentLength;
            double fileSizeInKB = fileSize / 1024.0;
            double fileSizeInMB = fileSizeInKB / 1024.0;
            if (Fu_Aadhaar_Front.PostedFile.ContentLength <= 0 && fileSizeInMB >= 5)
            {
                ShowMessage("", "", "Please Upload Aadhaar Card (Front Side) within 5.00 MB .", "");
                return false;
            }
        }
        if (Fu_Aadhaar_Back.HasFile)
        {
            int fileSize = Fu_Aadhaar_Back.PostedFile.ContentLength;
            double fileSizeInKB = fileSize / 1024.0;
            double fileSizeInMB = fileSizeInKB / 1024.0;
            if (Fu_Aadhaar_Back.PostedFile.ContentLength <= 0 && fileSizeInMB >= 5)
            {
                ShowMessage("", "", "Please Upload Aadhaar Card (Back Side) within 5.00 MB .", "");
                return false;
            }
        }
        return true;
    }
    private string getAadharToken()
    {
        string body = string.Empty;
        string response = string.Empty;
        string accesstoken = string.Empty;
        AadhaarIntegration aadhaar = new AadhaarIntegration();
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();
            string AadharAuthURL = Convert.ToString(ConfigurationManager.AppSettings["AadharAuthURL"]); ;
            aadhaar.deptCode = Convert.ToString(ConfigurationManager.AppSettings["deptCode"]); ;
            aadhaar.applnCode = Convert.ToString(ConfigurationManager.AppSettings["applnCode"]);
            aadhaar.schemeCode = Convert.ToString(ConfigurationManager.AppSettings["schemeCode"]);
            aadhaar.serviceCode = Convert.ToString(ConfigurationManager.AppSettings["serviceCode"]);
            aadhaar.integrationKey = Convert.ToString(ConfigurationManager.AppSettings["integrationKey"]);
            aadhaar.integrationPassword = Convert.ToString(ConfigurationManager.AppSettings["integrationPassword"]);
            aadhaar.responseRedirectURL = Convert.ToString(ConfigurationManager.AppSettings["responseRedirectURL"]);
            Guid newGuid = Guid.NewGuid();
            DateTime now = DateTime.Now;

            // Format the current date and time
            string formattedDateTime = now.ToString("MMddyyyyHHmmssffff");
            aadhaar.txnDateTime = formattedDateTime;
            aadhaar.txnNo = newGuid.ToString();
            ViewState["txnNo"] = aadhaar.txnNo;
            ViewState["txnDateTime"] = aadhaar.txnDateTime;
            body = JsonConvert.SerializeObject(aadhaar);
            //objPreauthDraftBAL.InsertAadharResponse(aadhaar.txnNo, aadhaar.txnDateTime);
            response = PostRequestABDM(AadharAuthURL, body, "");
            AadharToeknRespons3e accessToken = JsonConvert.DeserializeObject<AadharToeknRespons3e>(response);
            accesstoken = accessToken.Token;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        finally
        {
            aadhaar = null;
        }
        return accesstoken;
    }

    private string PostRequestABDM(string url, string postData, string token)
    {
        string result = string.Empty;
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            if (token != string.Empty)
            {
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }
            //var task = Task.Run(() =>
            //{
            //    try
            //    {
            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        throw ex;
            //    }
            //});
            //if (!task.Wait(TimeSpan.FromSeconds(30)))
            //{
            //    throw new Exception("Timeout");
            //}
        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
            // throw new Exception(Output);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    protected void Txt_GovermentID_TextChanged(object sender, EventArgs e)
    {

    }

    protected void Ddl_Category_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (Ddl_Category.SelectedValue)
        {
            case "1":
                {
                    Div_BIS1_Enroll.Visible = true;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "2":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = true;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "3":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = true;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "4":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = true;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "5":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = true;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "6":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = true;
                    Div_BIS7_Enroll.Visible = false;
                    break;
                }
            case "7":
                {
                    Div_BIS1_Enroll.Visible = false;
                    Div_BIS2_Enroll.Visible = false;
                    Div_BIS3_Enroll.Visible = false;
                    Div_BIS4_Enroll.Visible = false;
                    Div_BIS5_Enroll.Visible = false;
                    Div_BIS6_Enroll.Visible = false;
                    Div_BIS7_Enroll.Visible = true;
                    break;
                }
        }
        if (Ddl_Category.SelectedValue != "")
            Ddl_Category.Enabled = false;
    }

    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }

    protected void Btn_eKycSuccess_Click(object sender, EventArgs e)
    {
        DataTable DtResponse = new DataTable();
        try
        {
            if (FetchMemberAadhaarDetails(ViewState["eKycMemberRegNo"].ToString() ?? "", "", out DtResponse))
            {
                //Process For Weightage Calcualtion
                string script = string.Empty;
                DtResponse = new DataTable();
                decimal dPercentage = 0;
                string strResponse = objModel_Member.BIS_Fetch_WeightageDetails_DataAPI(ViewState["eKycMemberRegNo"].ToString() ?? "", out dPercentage);
                if (dPercentage >= 80)
                {
                    //Form Trans - Level 1 Approval
                    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                    objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
                    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                    objFinalMem.VerifiedStatus = "A";
                    objFinalMem.VerifiedLevel = "1";
                    objFinalMem.Weightage = dPercentage;
                    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);
                    ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                    FillMemberDeatails("load");
                    ShowMessage("Enrollment details matched with Aadhaar details. Your verification is successfully completed.", "", "", "");
                }
                else
                {
                    //Form Trans - Level 1 Reject
                    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                    objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
                    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                    objFinalMem.VerifiedStatus = "R";
                    objFinalMem.VerifiedLevel = "1";
                    objFinalMem.Weightage = dPercentage;
                    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);
                    ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                    FillMemberDeatails("load");
                    ShowMessage("", "Enrollment details not matched with Aadhaar details. Your verification is pending with ISA BIS.", "", "");
                    // Upl_eKyc.Update();
                    Upl_Message.Update();
                }
            }
            else
            {
                ShowMessage("", "", "Unable to fetch the aadhaar details from e-kyc for enrollment id=[" + ViewState["eKycMemberRegNo"].ToString() + "], kindly check and proceed again.", "");
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "Error occured while fetch aadhaar details.");
        }
        finally
        {
            // Upl_eKyc.Update();
        }
    }
    private bool FetchMemberAadhaarDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "Aadhar", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    protected void Btn_eKycFailed_Click(object sender, EventArgs e)
    {

    }

    protected void Btn_Search_BIS1_Click(object sender, EventArgs e)
    {

    }
    protected void Btn_Search_BIS2_Click(object sender, EventArgs e)
    {
        bool bGovEmp = false;
        DataTable DtResponse = new DataTable();
        bGovEmp = Fetch_Government_Regular_Details(Txt_GovermentID_BIS2.Text.Trim(), "", out DtResponse);
        if (bGovEmp)
        {
            if (DtResponse != null)
            {
                //Validate Already Submitted
                bool objIsMUHCSBeneficiary = false;
                objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_GovermentID_BIS2.Text.Trim(), "GovReg");
                if (objIsMUHCSBeneficiary)
                {
                    ShowMessage("", "", "", "Enrollment already submitted for this ID.");
                }
                else
                {
                    Txt_GovermentID_BIS2.Enabled = false;
                    if (DtResponse.Rows.Count > 0)
                    {
                        if (GrdShowDetails.Rows.Count > 0)
                        {
                            foreach (GridViewRow row in GrdShowDetails.Rows)
                            {
                                String name = GrdShowDetails.DataKeys[row.RowIndex].Values["MEMBER_NAME"].ToString() ?? null;
                                DataRow[] filteredRows = DtResponse.Select("MEMBER_NAME = '" + name + "'");
                                if (filteredRows.Length > 0)
                                {
                                    DataTable filteredDt = filteredRows.CopyToDataTable();
                                    SaveValuesToHashtable_FromGovtRegular(filteredDt);
                                    BtnSave_OnClick(sender, e);                                  
                                    if (ViewState["NewEnrollmentID"].ToString() != "")
                                    {
                                        FillMemberDeatails("load");
                                        Div_MemberDetails.Visible = true;
                                        GridView1.Visible = false;
                                    }
                                    else if (Session["BISLoginType"].ToString() == "B")
                                    {
                                        FillMemberDeatails("load");
                                        Div_MemberDetails.Visible = true;
                                        GridView1.Visible = false;
                                    }
                                }
                                else
                                {

                                    ShowMessage("", "No data found in IFMIS. Kindly check and proceed with valid ID", "", "");
                                }
                            }
                        }

                    }
                }
            }
        }
        else
        {
            ShowMessage("", "", "", "No data found in IFMIS. Kindly check and proceed with valid ID");
        }
    }
    protected void Btn_Search_BIS3_Click(object sender, EventArgs e)
    {
        bool bGovEmp = false;
        DataTable DtResponse = new DataTable();
        bGovEmp = Fetch_Government_ProTemp_Details(Txt_GovermentID_BIS3.Text.Trim(), "", out DtResponse);
        if (bGovEmp)
        {
            if (DtResponse != null)
            {
                //Validate Already Submitted
                bool objIsMUHCSBeneficiary = false;
                objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_GovermentID_BIS3.Text.Trim(), "GovTemp");
                if (objIsMUHCSBeneficiary)
                {
                    ShowMessage("", "", "", "Enrollment already submitted for this ID.");
                }
                else
                {
                    Txt_GovermentID_BIS3.Enabled = false;
                    if (DtResponse.Rows.Count > 0)
                    {
                        SaveValuesToHashtable_FromGovtProTemp(DtResponse);
                        BtnSave_OnClick(sender, e);
                        Btn_AddMemberPopup.Visible = false;
                    }
                }
                //// Old Logic
                ////Txt_GovermentID_BIS3.Enabled = false;
                ////if (DtResponse.Rows.Count > 0)
                ////{
                ////    string strBIS3_FamilyID = DtResponse.Rows[0]["FAMILY_ID"].ToString();
                ////    ViewState["View_BIS3_FamilyID"] = strBIS3_FamilyID;
                ////    Div_RationCardNo_BIS3.Visible = true;
                ////    Txt_AadhaarNo_BIS3.Text = DtResponse.Rows[0]["AADHAAR_NO"].ToString();
                ////    Hdn_AadhaarNo_BIS3.Value = DtResponse.Rows[0]["AADHAAR_NO"].ToString();
                ////    Upl_Member.Update();
                ////    //divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                ////    ShowMessage("", "Record found in IFMIS. Please enter ration-card number to proceed", "", "");

                ////    //SaveValuesToHashtable_FromGovtProTemp(DtResponse);
                ////    //BtnSave_OnClick(sender, e);
                ////    //Btn_AddMemberPopup.Visible = false;
                ////}
            }
        }
        else
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "No data found in IFMIS. Kindly check and proceed with valid ID");
        }
    }
    protected void Btn_Search_BIS4_Click(object sender, EventArgs e)
    {
        bool bGovEmp = false;
        DataTable DtResponse = new DataTable();
        try
        {
            bGovEmp = Fetch_Government_Pensioner_Details(Txt_PensionerID_BIS4.Text.Trim(), "", out DtResponse);
            if (bGovEmp)
            {
                if (DtResponse != null)
                {
                    //Validate Already Submitted
                    bool objIsMUHCSBeneficiary = false;
                    objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_PensionerID_BIS4.Text.Trim(), "GovPen");
                    if (objIsMUHCSBeneficiary)
                    {
                        ShowMessage("", "", "", "Enrollment already submitted for this ID.");
                    }
                    else
                    {
                        Txt_PensionerID_BIS4.Enabled = false;
                        if (DtResponse.Rows.Count > 0)
                        {
                            SaveValuesToHashtable_FromPensioner(DtResponse);
                            BtnSave_OnClick(sender, e);
                            Btn_AddMemberPopup.Visible = false;
                        }
                    }

                    //// Old Logic
                    ////Txt_PensionerID_BIS4.Enabled = false;
                    ////if (DtResponse.Rows.Count > 0)
                    ////{
                    ////    string strBIS4_FamilyID = DtResponse.Rows[0]["FAMILY_ID"].ToString();
                    ////    ViewState["View_BIS4_FamilyID"] = strBIS4_FamilyID;
                    ////    Div_RationCardNo_BIS4.Visible = true;
                    ////    Txt_AadhaarNo_BIS4.Text = DtResponse.Rows[0]["AADHAAR_NO"].ToString();
                    ////    Hdn_AadhaarNo_BIS4.Value = DtResponse.Rows[0]["AADHAAR_NO"].ToString();
                    ////    Upl_Member.Update();
                    ////    //divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                    ////    ShowMessage("Record found in IFMIS(Pensioner) with employee ID. kindly enter corresponding rationcard number to proceed", "", "", "");
                    ////}
                }
            }
            else
            {
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "No data found in IFMIS(Pensioner). kindly check and proceed with valid ID");
            }
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Error while fetch pensioner details :" + Ex.ToString());
        }
    }
    protected void Btn_Aadhaar_Search_BIS6_Click(object sender, EventArgs e)
    {
        bool objIsPMJAYBeneficiary = false;
        bool objIsEnrolled_AA = false;
        DataTable DtResponse = new DataTable();
        objIsPMJAYBeneficiary = IsPMJAY_Details(string.Empty, Txt_AadhaarNo_BIS6.Text.Trim(), out DtResponse);
        objIsEnrolled_AA = IsPMUHCS_Details(Txt_AadhaarNo_BIS6.Text.Trim(), "Aadhar");
        if (objIsPMJAYBeneficiary)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Existing PMJAY beneficiaries, can not be enrolled under this scheme.");
        }
        else if (objIsEnrolled_AA)
        {
            //Display Enrollment ID & Member Details
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Enrollment process completed for this aadhaar number.");
        }
        else
        {
            //Txt_AadhaarNo_BIS6.Enabled = false;
            //Txt_RationCardNo_BIS6.Enabled = true;
            ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
            //ShowMessage("","","","Please Enter Your Rationcard Number to Fetch Details from NFSA/Non NFSA.");

            Txt_AadhaarNo_BIS6.Enabled = false;
            Txt_RationCardNo_BIS6.Enabled = false;
            Btn_AddMemberPopup.Visible = true;
            Div_Attachment_PopUp.Visible = true;
            Upl_Member.Update();
            Upl_Member.Update();
            //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
            ShowMessage("", "Add senior citizen member information manually by clicking [Add Member] button", "", "");
        }
    }
    protected void Btn_RationCard_Search_BIS6_Click(object sender, EventArgs e)
    {
        try
        {
            #region Check Ration Card Already Enrolled    
            bool objIsMUHCSBeneficiary = false;
            objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_RationCardNo_BIS6.Text.Trim(), "Ration");
            if (objIsMUHCSBeneficiary)
            {
                //Display Enrollment ID & Member Details
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Beneficiary enrollment already completed, check details in verification tab");
            }
            else
            {
                //Check Ration Card With NFSA/Non-NFSA
                bool objIsNFSABeneficiary = false;
                DataTable DtResponse = new DataTable();
                objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS6.Text.Trim(), Txt_AadhaarNo_BIS6.Text.Trim(), out DtResponse);
                if (objIsNFSABeneficiary)
                {
                    if (DtResponse != null)
                    {
                        if (Session["BISLoginType"].ToString() == "B")
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                            ShowMessage("", "", "", "Beneficiary - senior citizen enrollment is restricted");
                        }
                        else if (Session["BISLoginType"].ToString() == "O")
                        {
                            Txt_AadhaarNo_BIS6.Enabled = false;
                            Txt_RationCardNo_BIS6.Enabled = false;
                            Btn_AddMemberPopup.Visible = true;
                            Div_Attachment_PopUp.Visible = true;
                            Upl_Member.Update();
                            Upl_Member.Update();
                            //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                            ShowMessage("", "Add senior citizen member information manually by clicking [Add Member] button", "", "");
                        }
                        //if (DtResponse.Rows.Count > 0)
                        //{
                        //    DateTime today = DateTime.Today;
                        //    DateTime cutoffDate = today.AddYears(-60);

                        //    DataRow[] filteredRows = DtResponse.Select("MBR_DOB <= #" + cutoffDate.ToString("MM/dd/yyyy") + "#");
                        //    if (filteredRows.Length > 0)
                        //    {
                        //        DataTable DtFiltered_Response = DtResponse.Clone();
                        //        foreach (DataRow row in filteredRows)
                        //        {
                        //            DtFiltered_Response.ImportRow(row);
                        //        }
                        //        SaveValuesToHashtable_FromNFSA(DtFiltered_Response);
                        //        Btn_AddMemberPopup.Visible = false;
                        //    }
                        //    else
                        //    {
                        //        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                        //        ShowMessage("","","","Unable to fetch the Senior Citizen Details.");
                        //    }
                        //}
                    }
                }
                else
                {
                    if (Session["BISLoginType"].ToString() == "B")
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                        ShowMessage("", "", "", "Ration card details not found in NFSA/Non-NFSA");
                    }
                    else if (Session["BISLoginType"].ToString() == "O")
                    {
                        Txt_AadhaarNo_BIS6.Enabled = false;
                        Txt_RationCardNo_BIS6.Enabled = false;
                        Btn_AddMemberPopup.Visible = true;
                        Div_Attachment_PopUp.Visible = true;
                        Upl_Member.Update();
                        Upl_Member.Update();

                        //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                        ShowMessage("", "", "", "Ration card details not found in NFSA/Non-NFSA, create member information manually");
                    }
                }
            }
            #endregion
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            //Lblmsg.Text = Ex.ToString();
        }
    }
    protected void Btn_Search_BIS7_Click(object sender, EventArgs e)
    {
        try
        {
            #region Check Ration Card Already Enrolled    
            bool objIsAadhaar = false;
            bool objIsRationcard = false;
            objIsAadhaar = IsPMUHCS_Details(Txt_AadhaarNo_BIS7.Text.Trim(), "Aadhar");
            objIsRationcard = IsPMUHCS_Details(Txt_RationCardNo_BIS7.Text.Trim(), "Ration");

            if (objIsAadhaar)
            {
                ShowMessage("", "", "", "Enrollment already submitted for this aadhaar number.");
            }
            else if (objIsRationcard)
            {
                ShowMessage("", "", "", "Enrollment already submitted for this ration-card number.");
            }
            else
            {
                //Check Ration Card With NFSA/Non-NFSA
                bool objIsNFSABeneficiary = false;
                DataTable DtResponse = new DataTable();
                objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS7.Text.Trim(), Txt_AadhaarNo_BIS7.Text.Trim(), out DtResponse);
                if (objIsNFSABeneficiary)
                {
                    if (DtResponse != null)
                    {
                        if (Session["BISLoginType"].ToString() == "B")
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                            ShowMessage("", "", "", "Beneficiary - senior citizen enrollment is restricted");
                        }
                        else if (Session["BISLoginType"].ToString() == "O")
                        {
                            Btn_AddMemberPopup.Visible = true;
                            Div_Attachment_PopUp.Visible = true;
                            Upl_Member.Update();
                            //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                            ShowMessage("", "Add Senior citizen member information manually by clicking [Add Member] button", "", "");
                        }
                    }
                }
                else
                {
                    if (Session["BISLoginType"].ToString() == "B")
                    {
                        ShowMessage("", "", "", "");
                    }
                    else if (Session["BISLoginType"].ToString() == "O")
                    {
                        Txt_AadhaarNo_BIS7.Enabled = false;
                        Txt_RationCardNo_BIS7.Enabled = false;
                        Btn_Search_BIS7.Enabled = false;
                        Btn_AddMemberPopup.Visible = true;
                        Div_Attachment_PopUp.Visible = true;
                        Rbl_RationCardHolder.Enabled = false;
                        //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                        ShowMessage("", "Add member(s) manually~You can add upto 7 members.", "Aadhaar details not found.", "");
                    }
                }
            }
            #endregion
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            //Lblmsg.Text = Ex.ToString();
        }
    }
    protected void Btn_Search_NFSA_BIS3_Click(object sender, EventArgs e)
    {
        try
        {
            #region Check Ration Card Already Enrolled    
            bool objIsMUHCSBeneficiary = false;
            objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_RationCardNo_BIS3.Text.Trim(), "Ration");

            if (ViewState["View_BIS3_FamilyID"].ToString() != Txt_RationCardNo_BIS3.Text.Trim())
            {
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Rationcard number not matched with ifmis record, please enter valid rationcard number");
            }
            else if (objIsMUHCSBeneficiary)
            {
                //Display Enrollment ID & Member Details
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Beneficiary enrollment already completed, check details in verification tab");
            }
            else
            {
                //Check Ration Card With NFSA/Non-NFSA
                bool objIsNFSABeneficiary = false;
                DataTable DtResponse = new DataTable();
                objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS3.Text.Trim(), Hdn_AadhaarNo_BIS3.Value.Trim(), out DtResponse);
                if (objIsNFSABeneficiary)
                {
                    if (DtResponse != null)
                    {
                        if (DtResponse.Rows.Count > 0)
                        {
                            SaveValuesToHashtable_FromGovtProTemp(DtResponse);
                            //SaveValuesToHashtable_FromNFSA(DtResponse);
                            BtnSave_OnClick(sender, e);
                            Btn_AddMemberPopup.Visible = false;
                        }
                    }
                }
                else
                {
                    ShowMessage("", "", "", "Ration card details not found in NFSA/Non-NFSA");
                    //if (Session["BISLoginType"].ToString() == "B")
                    //{
                    //    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    //    ShowMessage("", "", "", "Ration Card Details Not Found in NFSA/Non-NFSA");
                    //}
                    //else if (Session["BISLoginType"].ToString() == "O")
                    //{
                    //    Btn_AddMemberPopup.Visible = true;
                    //    Div_Attachment_PopUp.Visible = true;
                    //    Rbl_RationCardHolder.Enabled = false;
                    //    //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                    //    ShowMessage("", "", "", "Ration Card Details Not Found in NFSA/Non-NFSA, Create Member Information Manually");
                    //}
                }
            }
            #endregion
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            //Lblmsg.Text = Ex.ToString();
        }
    }
    protected void Btn_Search_NFSA_BIS4_Click(object sender, EventArgs e)
    {
        try
        {
            #region Check Ration Card Already Enrolled    
            bool objIsMUHCSBeneficiary = false;
            objIsMUHCSBeneficiary = IsPMUHCS_Details(Txt_RationCardNo_BIS4.Text.Trim(), "Ration");

            if (ViewState["View_BIS4_FamilyID"].ToString() != Txt_RationCardNo_BIS4.Text.Trim())
            {
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Rationcard number not matched with IFMIS record, please enter valid rationcard number");
            }
            else if (objIsMUHCSBeneficiary)
            {
                //Display Enrollment ID & Member Details
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Beneficiary enrollment already completed, check details in verification tab");
            }
            else
            {
                //Check Ration Card With NFSA/Non-NFSA
                bool objIsNFSABeneficiary = false;
                DataTable DtResponse = new DataTable();
                objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS4.Text.Trim(), Hdn_AadhaarNo_BIS4.Value.Trim(), out DtResponse);
                if (objIsNFSABeneficiary)
                {
                    if (DtResponse != null)
                    {
                        if (DtResponse.Rows.Count > 0)
                        {
                            SaveValuesToHashtable_FromPensioner(DtResponse);
                            //SaveValuesToHashtable_FromNFSA(DtResponse);
                            BtnSave_OnClick(sender, e);
                            Btn_AddMemberPopup.Visible = false;
                        }
                    }
                }
                else
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    ShowMessage("", "", "", "Ration card details not found in NFSA/Non-NFSA");
                    //if (Session["BISLoginType"].ToString() == "B")
                    //{
                    //    //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                    //    ShowMessage("","","","Ration Card Details Not Found in NFSA/Non-NFSA");
                    //}
                    //else if (Session["BISLoginType"].ToString() == "O")
                    //{
                    //    Btn_AddMemberPopup.Visible = true;
                    //    Div_Attachment_PopUp.Visible = true;
                    //    Rbl_RationCardHolder.Enabled = false;
                    //    //divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                    //    ShowMessage("","","","Ration Card Details Not Found in NFSA/Non-NFSA, Create Member Information Manually");
                    //}
                }
            }
            #endregion
        }
        catch (Exception Ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            //Lblmsg.Text = Ex.ToString();
        }
    }
    protected void Btn_SendVerification_Click(object sender, EventArgs e)
    {
        //string url = QueryStringModule.Encrypt("PayerNewMember.aspx?type=V&enrollid=" + ViewState["NewEnrollmentID"].ToString());
        //Response.Redirect(url);
    }
    //private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    //{
    //    if (strSuccess != "")
    //    {
    //        Div_AlertSuccess.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strSuccess.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertSuccess.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertSuccess.Visible = false;
    //    }

    //    if (strInfo != "")
    //    {
    //        Div_AlertInfo.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strInfo.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertInfo.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertInfo.Visible = false;
    //    }

    //    if (strWarning != "")
    //    {
    //        Div_AlertWarning.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strWarning.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertWarning.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertWarning.Visible = false;
    //    }

    //    if (strDanger != "")
    //    {
    //        Div_AlertDanger.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strDanger.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertDanger.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertDanger.Visible = false;
    //    }
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
    //    Upl_Message.Update();
    //}

    protected void Btn_AddMemberPopup_ServerClick(object sender, EventArgs e)
    {
        bool bAttachment = false;
        DataTable DtResponse = new DataTable();
        try
        {
            //Vignesh
            string strAttachmentCategory = string.Empty;
            int iMemberCount = 0;
            switch (Ddl_Category.SelectedValue)
            {
                case "1":
                    {
                        break;
                    }
                case "2":
                    {
                        break;
                    }
                case "3":
                    {
                        break;
                    }
                case "4":
                    {
                        break;
                    }
                case "5":
                    {
                        strAttachmentCategory = "BIS_CONTRIBUTORY";
                        Btn_AddMember.Visible = true;
                        Btn_UpdateMember.Visible = false;
                        Btn_CloseMemberPopup.Visible = true;
                        break;
                    }
                case "6":
                    {
                        strAttachmentCategory = "BIS_SENIORCITIZEN";
                        break;
                    }
                case "7":
                    {
                        strAttachmentCategory = "BIS_DIFFERENTLYABLED";
                        iMemberCount = GV_MemberDetails.Rows.Count + 1;
                        break;
                    }
            }



            bAttachment = Fetch_MasterAttachmentDetails(strAttachmentCategory, out DtResponse);
            if (DtResponse.Rows.Count > 0)
            {
                ViewState["MemberAttachmentMaster"] = DtResponse;
                Ddl_DocumentType.DataSource = DtResponse;
                Ddl_DocumentType.DataTextField = "ATTACHMENT_NAME";
                Ddl_DocumentType.DataValueField = "ATTACHMENT_CODE";
                Ddl_DocumentType.DataBind();
                Ddl_DocumentType.Items.Insert(0, new ListItem("Select", ""));
                Ddl_DocumentType.SelectedValue = "";
                //Grd_MemberAttachment.DataSource = DtResponse;
                //Grd_MemberAttachment.DataBind();
            }
            //Differently Abled People Validation
            if (Ddl_Category.SelectedValue == "7" && iMemberCount > 7)
            {
                ShowMessage("", "", "You can add upto 7 members only.", "");
            }
            else
            {
                EnableDisable_MemberPopUpControls("New");
            }
            #region Upload Common Documents for others

            try
            {
                if (DtResponse.Rows.Count > 0)
                {
                    var filteredRows = from row in DtResponse.AsEnumerable()
                                       where row.IsNull("IS_COMMON") == false && row.Field<string>("IS_COMMON") == "Y"
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    if (filteredDataTable != null)
                    {
                        if (filteredDataTable.Rows.Count > 0)
                        {
                            foreach (DataRow row in filteredDataTable.Rows)
                            {
                                string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                                string TempSaveLocation = SaveLocation + @"TEMP\";
                                List<BIS_MemberAttachmentDetails> Attachments = new List<BIS_MemberAttachmentDetails>();
                                Attachments = _attachmentTable
                                .Where(kvp => kvp.Value.FileType == row["ATTACHMENT_CODE"].ToString())
                                .Select(kvp => new BIS_MemberAttachmentDetails
                                {
                                    Category_Type = kvp.Value.CategoryType,
                                    Member_FileType = kvp.Value.FileType,
                                    Member_Filename = kvp.Value.FileName,
                                    Member_FilePath = kvp.Value.FilePath,
                                    Member_FileStatus = kvp.Value.FileStatus,
                                    Member_Comments = kvp.Value.FileComments
                                })
                                .ToList();
                                foreach (var attachment in Attachments)
                                {
                                    try
                                    {
                                        if (File.Exists(TempSaveLocation + attachment.Member_Filename))
                                        {
                                            string fext = String.Empty;
                                            string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                                            strDate = strDate.Replace(":", "_");
                                            strDate = strDate.Replace(" ", "_");
                                            fext = System.IO.Path.GetExtension(attachment.Member_Filename);
                                            string strFileName = attachment.Member_FileType.ToLower() + "_" + Txt_FamilyID.Text.Trim().ToLower() + "_" + Txt_MemberID.Text.Trim().ToLower() + "_" + strDate.Trim().ToLower() + fext;
                                            string newFilePath = Path.Combine(TempSaveLocation, strFileName);
                                            File.Copy(TempSaveLocation + attachment.Member_Filename, newFilePath, overwrite: true);
                                            FileInfo fileInfo = new FileInfo(newFilePath);
                                            long fileSize = fileInfo.Length;
                                            UploadAttachment(Txt_FamilyID.Text.Trim(), Txt_MemberID.Text.Trim(), strAttachmentCategory, attachment.Member_FileType, strFileName, SaveLocation, fileSize, "A", attachment.Member_Comments);
                                            //BindMemberAttachments();
                                            //MPE_NewMember.Show();
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                    }
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); ShowMessage("","","","There seems to be an Exception. Please inform the IT Team." + ex.Message);
            }
            finally
            {
                //Upl_MemberAttachment.Update();

                //string script = "ShowHide_MemberPopup('S');";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                //Upl_MemberModel.Update();
            }
            #endregion
            BindMemberAttachments();
            Upl_Member.Update();
            MPE_NewMember.Show();
        }
        catch (Exception Ex)
        {

        }
    }

    private bool Fetch_MasterAttachmentDetails(string strCategoryType, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_FetchMasterAttachmentDetails(strCategoryType, out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }



    protected void Grd_MemberAttachment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //HiddenField _Hdn_AttachmentMandatory = (HiddenField)e.Row.FindControl("Hdn_AttachmentMandatory");
                    //Label _Lbl_AttachmentMandatory = (Label)e.Row.FindControl("Lbl_AttachmentMandatory");
                    //if (_Hdn_AttachmentMandatory.Value == "Y")
                    //{
                    //    _Lbl_AttachmentMandatory.Visible = true;
                    //}
                    //else
                    //{
                    //    _Lbl_AttachmentMandatory.Visible = false;
                    //}
                    //HyperLink hyper = (HyperLink)e.Row.Cells[1].Controls[0];
                    //string url = hyper.NavigateUrl.ToString();
                    //hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
            catch (HttpException ex)
            {
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                //Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }

    protected void Btn_UploadMember_Click(object sender, EventArgs e)
    {
        bool isupload = false;
        string fext = String.Empty;
        try
        {
            string strAttachmentCategory = string.Empty;
            switch (Ddl_Category.SelectedValue)
            {
                case "5":
                    {
                        strAttachmentCategory = "BIS_CONTRIBUTORY";
                        break;
                    }
                case "6":
                    {
                        strAttachmentCategory = "BIS_SENIORCITIZEN";
                        break;
                    }
                case "7":
                    {
                        strAttachmentCategory = "BIS_DIFFERENTLYABLED";
                        break;
                    }
            }
            if (Fu_MemberDocument.HasFile)
            {
                string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                string TempSaveLocation = SaveLocation + @"TEMP\";
                if (!Directory.Exists(TempSaveLocation))
                {
                    Directory.CreateDirectory(TempSaveLocation);
                }
                string strFileName = "";
                int fileSize = Fu_MemberDocument.PostedFile.ContentLength;
                double fileSizeInKB = fileSize / 1024.0;  // Size in KB
                double fileSizeInMB = fileSizeInKB / 1024.0;  // Size in MB
                //string memberid = QueryStringModule.DecryptParam("memberid", Convert.ToString(Request.QueryString["memberid"]));
                if (Fu_MemberDocument.PostedFile.ContentLength > 0 && fileSizeInMB < 5)
                {
                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    fext = System.IO.Path.GetExtension(this.Fu_MemberDocument.PostedFile.FileName);
                    //Photo_URL = memberid + "_" + strDate + "_Photo" + fext;
                    strFileName = Ddl_DocumentType.SelectedValue.ToLower() + "_" + Txt_FamilyID.Text.Trim().ToLower() + "_" + Txt_MemberID.Text.Trim().ToLower() + "_" + strDate.Trim().ToLower() + fext;
                    SaveLocation = SaveLocation + strFileName;
                    TempSaveLocation = TempSaveLocation + strFileName;
                    Fu_MemberDocument.PostedFile.SaveAs(TempSaveLocation);
                    isupload = true;

                }
                else
                {
                    isupload = false;
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                    //ShowMessage("","","","Selected File Size is too large.");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Selected file size is too large');", true);
                }
                if (isupload)
                {

                    //objMembBAL = new MemberBAL();
                    //objMembBAL.updateMemberPhoto(memberid, Photo_URL);
                    UploadAttachment(Txt_FamilyID.Text.Trim(), Txt_MemberID.Text.Trim(), strAttachmentCategory, Ddl_DocumentType.SelectedValue, strFileName, SaveLocation, Fu_MemberDocument.PostedFile.ContentLength, "A", Txt_AttachmentRemarks.Text);
                    ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); 
                    //ShowMessage("","","","Your Image has been Uploaded .");
                    BindMemberAttachments();
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Document Attached Successfully!');", true);
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Document Attached Successfully! Please Click Add Member to View the Details.');", true);
                    //string scripth = "ShowHide_MemberPopup('H');";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", scripth, true);
                    //string script = "ShowHide_MemberPopup('S');";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    MPE_NewMember.Show();
                }
            }
            else
            {
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                //ShowMessage("","","","Please Select the document.");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the File.');", true);
                //string script = "ShowHide_MemberPopup('S');";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
            }
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show"); ShowMessage("","","","There seems to be an Exception. Please inform the IT Team." + ex.Message);
        }
        finally
        {
            //Upl_MemberAttachment.Update();

            //string script = "ShowHide_MemberPopup('S');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
            //Upl_MemberModel.Update();
        }
    }


    #region store member attachment details
    // Example: Uploading a new attachment
    public void UploadAttachment(string strFamilyID, string strMemberID, string strCategoryType, string strFileType, string strFileName, string strFilePath, long lngFileSize, string strFileStatus, string strFileComments)
    {
        MemberAttachmentDetails _attachment = new MemberAttachmentDetails
        {
            FamilyID = strFamilyID,
            MemberID = strMemberID,
            CategoryType = strCategoryType,
            FileType = strFileType,
            FileName = strFileName,
            FilePath = strFilePath,
            FileSize = lngFileSize,
            FileStatus = strFileStatus,
            FileComments = strFileComments
        };
        // Add attachment to the dictionary
        AddAttachment(strFamilyID + "_" + strMemberID + "_" + strFileType.ToLower(), _attachment); // 
    }

    //// Example: Retrieving an attachment
    //public MemberAttachmentDetails GetAttachment(int attachmentId)
    //{
    //    return _attachmentManager.GetAttachment(attachmentId);
    //}

    //// Example: Removing an attachment
    //public void RemoveAttachment(int attachmentId)
    //{
    //    _attachmentManager.RemoveAttachment(attachmentId);
    //}
    // Method to add attachment details to the dictionary
    public void AddAttachment(string attachmentId, MemberAttachmentDetails attachment)
    {
        if (!_attachmentTable.ContainsKey(attachmentId))
        {
            _attachmentTable.Add(attachmentId, attachment);
        }
        else
        {
            // Handle the case where the attachmentId already exists
            //Console.WriteLine("Attachment with this File Type already exists.");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Attachment details already exists.');", true);
            //string script = "ShowHide_MemberPopup('S');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
            //Upl_MemberAttachment.Update();
            //Upl_MemberModel.Update();
            Upl_Member.Update();
        }
    }

    // Method to get attachment details by ID
    public MemberAttachmentDetails GetAttachment(string attachmentId)
    {
        if (_attachmentTable.ContainsKey(attachmentId))
        {
            return _attachmentTable[attachmentId];
        }
        else
        {
            Console.WriteLine("Attachment not found.");
            return null;
        }
    }

    // Method to remove an attachment by ID
    public void RemoveAttachment(string attachmentId)
    {
        if (_attachmentTable.ContainsKey(attachmentId))
        {
            _attachmentTable.Remove(attachmentId);
        }
        else
        {
            Console.WriteLine("Attachment not found.");
        }
    }

    // Method to clear all attachments
    public void ClearAllAttachments()
    {
        _attachmentTable.Clear();
    }

    private void BindMemberAttachments()
    {
        // Retrieve attachment details for memberId 1
        List<MemberAttachmentDetails> attachments = new List<MemberAttachmentDetails>();

        // Fetch attachments using GetAttachmentsByMember
        var attachmentData = GetAttachmentsByMember(Txt_FamilyID.Text.Trim() + "_" + Txt_MemberID.Text.Trim()); // Assuming memberId = 1

        foreach (var entry in attachmentData)
        {
            attachments.Add(entry.Value);  // Add the MemberAttachmentDetails to the list
        }

        // Bind the data to the GridView
        Grd_MemberAttachment.DataSource = attachments;
        Grd_MemberAttachment.DataBind();
    }

    public Dictionary<string, MemberAttachmentDetails> GetAttachmentsByMember(string memberId)
    {
        var attachments = new Dictionary<string, MemberAttachmentDetails>();

        foreach (var entry in _attachmentTable)
        {
            if (entry.Key.Contains(memberId))
            {
                attachments.Add(entry.Key, entry.Value);
            }
        }
        return attachments;
    }
    #endregion





    protected void Btn_Aadhaar_Search_BIS5_Click(object sender, EventArgs e)
    {
        bool objIsPMJAYBeneficiary = false;
        bool objIsEnrolled_AA = false;
        DataTable DtResponse = new DataTable();
        objIsPMJAYBeneficiary = IsPMJAY_Details(string.Empty, Txt_AadhaarNo_BIS5.Text.Trim(), out DtResponse);
        objIsEnrolled_AA = IsPMUHCS_Details(Txt_AadhaarNo_BIS5.Text.Trim(), "Aadhar");
        if (objIsPMJAYBeneficiary)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Existing PMJAY beneficiaries, can not be enrolled under contributory.");
        }
        else if (objIsEnrolled_AA)
        {
            //Display Enrollment ID & Member Details
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "Enrollment process completed for this aadhaar number.");
        }
        else
        {
            Txt_AadhaarNo_BIS5.Enabled = false;
            Btn_Aadhaar_Search_BIS5.Enabled = false;
            Div_RationCardHolder.Visible = true;
            if (Session["BISLoginType"].ToString() == "O")
            {
                Rbl_RationCardHolder.Enabled = true;
            }
            else if (Session["BISLoginType"].ToString() == "B")
            {
                Rbl_RationCardHolder.SelectedValue = "Y";
                Rbl_RationCardHolder.Enabled = false;
                Div_BIS5_Enroll_RationCard.Visible = true;
                Txt_RationCardNo_BIS5.Enabled = true;
            }
            ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
            //ShowMessage("", "Please enter rationcard number to fetch details from NFSA/Non-NFSA.", "", "");
        }
    }

    protected void Btn_RationCard_Search_BIS5_Click(object sender, EventArgs e)
    {
        try
        {
            #region Check Ration Card Already Enrolled    
            bool objIsMUHCS = false;
            bool objIsEnrolled_RC = false;
            objIsEnrolled_RC = IsPMUHCS_Details(Txt_RationCardNo_BIS5.Text.Trim(), "Ration");
            objIsMUHCS = IsEnrolled_Details(Session["userid"].ToString() ?? "", "Mobile");
            if (objIsMUHCS && Session["BISLoginType"].ToString() == "B")
            {
                //Display Enrollment ID & Member Details
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Enrollment already submitted with login mobile number.");
            }
            else if (objIsEnrolled_RC)
            {
                //Display Enrollment ID & Member Details
                ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                ShowMessage("", "", "", "Enrollment already submitted for this rationcard number.");
            }
            else
            {
                //Check Ration Card With NFSA/Non-NFSA
                bool objIsNFSABeneficiary = false;
                DataTable DtResponse = new DataTable();
                objIsNFSABeneficiary = Fetch_NFSA_NonNFSA_Details(Txt_RationCardNo_BIS5.Text.Trim(), Txt_AadhaarNo_BIS5.Text.Trim(), out DtResponse);
                if (objIsNFSABeneficiary)
                {
                    if (DtResponse != null)
                    {
                        if (DtResponse.Rows.Count > 0)
                        {
                            SaveValuesToHashtable_FromNFSA(DtResponse);
                            Btn_AddMemberPopup.Visible = false;
                            Txt_RationCardNo_BIS5.Enabled = false;
                            Btn_RationCard_Search_BIS5.Enabled = false;
                        }
                    }
                }
                else
                {
                    if (Session["BISLoginType"].ToString() == "B")
                    {
                        ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
                        ShowMessage("", "", "", "Ration card details not found in NFSA/Non-NFSA");
                    }
                    else if (Session["BISLoginType"].ToString() == "O")
                    {
                        Txt_RationCardNo_BIS5.Enabled = false;
                        Btn_RationCard_Search_BIS5.Enabled = false;
                        Btn_AddMemberPopup.Visible = true;
                        Div_Attachment_PopUp.Visible = true;
                        Rbl_RationCardHolder.Enabled = false;
                        ////divmessage.Attributes.Add("class", "alert alert-warning alert-dismissible fade show");
                        ShowMessage("", "Add member(s) manually", "Your ration-card detail is not matched with NFSA.", "");
                    }

                    //switch (Ddl_Category.SelectedValue)
                    //{
                    //    case "1":
                    //        break;
                    //    case "2":
                    //        break;
                    //    case "3":
                    //        break;
                    //    case "4":
                    //        break;
                    //    case "5":
                    //        {

                    //            break;
                    //        }
                    //    case "6":
                    //        break;
                    //    case "7":
                    //        break;
                    //}
                }
            }
            #endregion
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "An internal error occurred during the operation. Reach out to the administrator.");
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            //Lblmsg.Text = Ex.ToString();
        }
    }

    protected void DdlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["BIS_SUBDISTRICT"] != null)
            {
                DataTable Dt_LGD_SubDistricts = new DataTable();
                Dt_LGD_SubDistricts = (DataTable)ViewState["BIS_SUBDISTRICT"];
                if (Dt_LGD_SubDistricts != null && Dt_LGD_SubDistricts.Rows.Count > 0)
                {
                    var filteredRows = from row in Dt_LGD_SubDistricts.AsEnumerable()
                                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                       && row.Field<string>("dlc") == DdlDistrict.SelectedValue.Trim()
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    DdlSubDistrict.DataSource = filteredDataTable;
                    DdlSubDistrict.DataTextField = "subdistrictNameEnglish";
                    DdlSubDistrict.DataValueField = "subdistrictCode";
                    DdlSubDistrict.DataBind();
                    DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlSubDistrict.ClearSelection();
                    DdlSubDistrict.SelectedValue = "0";
                }
            }
            if (ViewState["BIS_BLOCKS"] != null)
            {
                DataTable Dt_LGD_Blocks = new DataTable();
                Dt_LGD_Blocks = (DataTable)ViewState["BIS_BLOCKS"];
                if (Dt_LGD_Blocks != null && Dt_LGD_Blocks.Rows.Count > 0)
                {
                    //var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
                    //                   where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
                    //                   && row.Field<string>("districtCode") == DdlDistrict.SelectedValue.Trim()
                    //                   //let districtsJson = row.Field<string>("districts")
                    //                   //where !string.IsNullOrEmpty(districtsJson)
                    //                   //let districts = ParseJsonArray(districtsJson)
                    //                   //where districts != null && districts.Any(d => d["districtCode"] != null && d["districtCode"].ToString() == DdlDistrict.SelectedValue.Trim())
                    //                   select row;
                    var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
                                       where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
                                       && row.Field<int>("districtCode") == Convert.ToInt32(DdlDistrict.SelectedValue.Trim())
                                       group row by new
                                       {
                                           BlockNameEnglish = row.Field<string>("blockNameEnglish"),
                                           BlockCode = row.Field<string>("blockCode")
                                       } into grouped
                                       select grouped.First();
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    DdlBlock.DataSource = filteredDataTable;
                    DdlBlock.DataTextField = "blockNameEnglish";
                    DdlBlock.DataValueField = "blockCode";
                    DdlBlock.DataBind();
                    DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
                    DdlBlock.ClearSelection();
                    DdlBlock.SelectedValue = "0";
                }
            }
            Upl_MemberModel.Update();
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "An internal error occurred during the operation. Reach out to the administrator.");
        }
    }
    private JArray ParseJsonArray(string json)
    {
        try
        {
            return JsonConvert.DeserializeObject<JArray>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
    protected void DdlSubDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ViewState["BIS_VILLAGES"] != null)
            {
                DataTable Dt_LGD_Villages = new DataTable();
                Dt_LGD_Villages = (DataTable)ViewState["BIS_VILLAGES"];
                if (Dt_LGD_Villages != null && Dt_LGD_Villages.Rows.Count > 0)
                {
                    var filteredRows = from row in Dt_LGD_Villages.AsEnumerable()
                                       where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
                                       && row.Field<string>("subDistrictCode") == DdlSubDistrict.SelectedValue.Trim()
                                       select row;
                    DataTable filteredDataTable = filteredRows.CopyToDataTable();
                    if (filteredDataTable != null)
                    {
                        ddlVillage.DataSource = filteredDataTable;
                        ddlVillage.DataTextField = "villageNameEnglish";
                        ddlVillage.DataValueField = "villageCode";
                        ddlVillage.DataBind();
                        ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
                        ddlVillage.ClearSelection();
                        ddlVillage.SelectedValue = "0";
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "An internal error occurred during the operation. Reach out to the administrator.");
        }
    }
    static long GenerateRandom12DigitNumber()
    {
        Random rand = new Random();
        long min = 100000000000;
        long max = 999999999999;
        return rand.NextLong(min, max);
    }


    protected void Ddl_Plan_SelectedIndexChanged(object sender, EventArgs e)
    {
        Div_PaymentMode.Style.Remove("display");
        //Div_PaymentMode.Style.Add("display","block");
        Div_PayPremium.Style.Remove("display");
        //Div_PayPremium.Style.Add("display", "block");
    }

    protected void Grd_MemberAttachment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName.ToString())
        {
            case "View":
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    if (rowIndex >= 0 && rowIndex < Grd_MemberAttachment.Rows.Count)
                    {
                        //GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
                        string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                        string strFileName = Grd_MemberAttachment.DataKeys[rowIndex].Values["FileName"].ToString();
                        string path = SaveLocation + strFileName;
                        System.IO.FileInfo file = new System.IO.FileInfo(path);

                        if (file.Exists)
                        {
                            try
                            {
                                // Make sure the response is completely cleared before setting headers
                                Response.Clear();  // Clear any previous content and headers

                                // Set the content type and headers
                                Response.ContentType = "application/octet-stream"; // Set the content type
                                Response.AppendHeader("Content-Disposition", "attachment; filename=" + strFileName);
                                Response.AppendHeader("Content-Length", new FileInfo(path).Length.ToString());

                                // Transmit the file to the client
                                Response.TransmitFile(path);

                                // Ensure that the response is sent immediately
                                Response.Flush(); // Flush the response buffer
                                HttpContext.Current.ApplicationInstance.CompleteRequest(); // End the request without further processing
                            }
                            catch (Exception ex)
                            {
                                Response.Write("Error: " + ex.Message);
                            }
                            //if (System.IO.File.Exists(path))
                            //{
                            //    Response.ContentType = "application/octet-stream";
                            //    Response.AddHeader("Content-Disposition", "attachment; filename=" + path);
                            //    Response.TransmitFile(path);
                            //    Response.Flush();
                            //    //System.IO.File.Delete(filePath);


                            //    //Response.ContentType = "application/octet-stream";
                            //    //Response.AppendHeader("Content-Disposition", "attachment; filename=" + strFileName);
                            //    //Response.TransmitFile(path);
                            //    ////Response.End();
                            //    //HttpContext.Current.ApplicationInstance.CompleteRequest();
                            //}
                            //else
                            //{
                            //    //Response.Write("File not found.");
                            //}

                            //string filePath = Context.Server.MapPath(path);
                            //// Set the appropriate content type
                            ////Context.Response.ContentType = "application/pdf";  // Use the correct MIME type
                            //Context.Response.AddHeader("Content-Disposition", "inline; filename=" + System.IO.Path.GetFileName(filePath));
                            //// Send the file to the client
                            //Context.Response.TransmitFile(filePath);
                            //Context.Response.End();
                            //Response.Clear();
                            //Response.ContentType = "application/octet-stream";
                            //Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                            //Response.AddHeader("Content-Length", file.Length.ToString());
                            //Response.TransmitFile(file.FullName);
                            ////Response.End();
                            //HttpContext.Current.ApplicationInstance.CompleteRequest();

                            //Response.Clear();
                            //Response.ContentType = "application/octet-stream"; // For any file type
                            //Response.AddHeader("Content-Disposition", "attachment; filename=" + strFileName);
                            //Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());
                            //Response.TransmitFile(filePath);
                            //Response.End();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
                        }
                    }
                    break;
                }
        }
    }

    protected void Ddl_vDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void Ddl_vSubDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {

    }



    protected void Btn_VSearch_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (Validation_VerifySearch())
            {
                //ViewState["VerificationMode"] = "submit";
                strBindMode = "S";
                FillMemberDeatails("submit");
            }
            Upl_Member.Update();
        }
        catch (HttpException ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "There seems to be problem in network connectivity. please try again.");
        }
        catch (Exception ex)
        {
            ////divmessage.Attributes.Add("class", "alert alert-danger alert-dismissible fade show");
            ShowMessage("", "", "", "There seems to be an exception. please inform the it team. " + ex.Message);
        }
    }
    //protected void btnUploadPhoto_Click(object sender, EventArgs e)
    //{
    //    byte[] photoBytes;
    //    if (Fu_PhotoUpload.HasFile)
    //    {
    //        string fileName = Fu_PhotoUpload.FileName;
    //        string fileExtension = Path.GetExtension(fileName).ToLower();
    //        int maxFileSize = 512 * 1024; // 2MB
    //        int actualFileSize = Fu_PhotoUpload.PostedFile.ContentLength;
    //        string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };
    //        if (!allowedExtensions.Contains(fileExtension))
    //        {
    //            ShowMessage("", "", "", "Invalid file type. Only JPG, PNG are allowed.");
    //            return;
    //        }
    //        else if (actualFileSize > maxFileSize)
    //        {
    //            ShowMessage("", "", "", "File size exceeds 512KB limit.");
    //            return;
    //        }
    //        else
    //        {
    //            using (BinaryReader br = new BinaryReader(Fu_PhotoUpload.PostedFile.InputStream))
    //            {
    //                photoBytes = br.ReadBytes(Fu_PhotoUpload.PostedFile.ContentLength);
    //            }
    //            ViewState["MemberPhotoBytes"] = photoBytes;
    //            MemberPhotoUpload objMemberPhoto = new MemberPhotoUpload();
    //            objMemberPhoto.MemberID = Hdn_MemberIDPhoto.Value;// "202500002643-1";
    //            objMemberPhoto.BaseImage = photoBytes;
    //            string strResponse = objModel_Member.UploadMemberPhoto(objMemberPhoto);
    //            if (ViewState["NewEnrollmentID"].ToString() != "")
    //            {
    //                FillMemberDeatails("load");                  
    //            }

    //        }
    //    }
    //}

}
public static class RandomExtensions
{
    private static Random _random = new Random();

    public static long NextLong(this Random random, long minValue, long maxValue)
    {
        byte[] buffer = new byte[8];
        random.NextBytes(buffer);
        long longValue = BitConverter.ToInt64(buffer, 0);

        // Ensure the number is within the specified range
        return Math.Abs(longValue % (maxValue - minValue)) + minValue;
    }
}

public class AadhaarIntegration
{
    public string deptCode { get; set; }
    public string applnCode { get; set; }
    public string schemeCode { get; set; }
    public string integrationKey { get; set; }
    public string integrationPassword { get; set; }
    public string txnNo { get; set; }
    public string txnDateTime { get; set; }
    public string serviceCode { get; set; }
    public string responseRedirectURL { get; set; }
    public string RequestID { get; set; }
}
public class AadharToeknRespons3e
{
    public string ServiceURL { get; set; }
    public string Token { get; set; }
}
