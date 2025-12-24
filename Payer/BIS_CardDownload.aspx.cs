using iTextSharp.text.pdf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using PdfSharp.Pdf;
using System.Diagnostics;
using iTextSharp.text;
//using org.zefer.pd4ml;
using System.Web.Services;
using org.zefer.pd4ml;
using ListItem = System.Web.UI.WebControls.ListItem;

public partial class Payer_BIS_CardDownload : BasePage
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    string ABHA_BaseAddress = Convert.ToString(ConfigurationManager.AppSettings["ABHA_SERVER_URI"]);
    string Status = string.Empty;
    string accesstoken = string.Empty;
    string Url = string.Empty;
    string body = string.Empty;
    string response = string.Empty;
    string messageCreation = null;
    InsertRequestLog inertLog = null;
    InsertRequestLog insertRespLog = null;
    Err_Log appErr = new Err_Log();
    readonly BIS_Login_Model objModel_BISLogin = new BIS_Login_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //ImageButton BtnHome = (ImageButton)Master.FindControl("ButtonHome");
            //BtnHome.Visible = false;
            //ImageButton btnUserdetails = (ImageButton)Master.FindControl("userdetails1");
            //btnUserdetails.Visible = false;
            //((HtmlControl)Master.FindControl("sidebar")).Visible = false;
            if (!IsPostBack)
            {
                BindAllDropDownDetails();
            }
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }

    }
    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        try
        {
            FillMemberDeatails("Search");
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            //ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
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
            TwoFieldData twoFieldDataVillage = new TwoFieldData();
            twoFieldDataVillage.Type = "BIS_SEARCHBY";
            twoFieldDataVillage.Value = "4";
            twoFieldDataVillage.Text = "Village";
            TwoFieldData twoFieldDataDistrict = new TwoFieldData();
            twoFieldDataDistrict.Type = "BIS_SEARCHBY";
            twoFieldDataDistrict.Value = "3";
            twoFieldDataDistrict.Text = "District";
            objTwoFields.Add(twoFieldDataDistrict);
            objTwoFields.Add(twoFieldDataVillage);
            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();
            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
            Ddl_VCategory.SelectedValue = "";
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("3"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("4"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("5"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("6"));
            Ddl_VCategory.Items.Remove(Ddl_VCategory.Items.FindByValue("7"));

            // Bind Category DropDownList
            //Ddl_Category.DataSource = objTwoFields.Where(c => c.Type == "BIS_CATEGORY").ToList();
            //Ddl_Category.DataTextField = "Text";
            //Ddl_Category.DataValueField = "Value";
            //Ddl_Category.DataBind();
            //Ddl_Category.Items.Insert(0, new ListItem("Select", ""));
            //Ddl_Category.SelectedValue = "";

            // Bind Source Type DropDownList
            //Ddl_SourceType.DataSource = objTwoFields.Where(c => c.Type == "BIS_SOURCETYPE").ToList();
            //Ddl_SourceType.DataTextField = "Text";
            //Ddl_SourceType.DataValueField = "Value";
            //Ddl_SourceType.DataBind();

            // Bind Ration Card Type DropDownList
            //Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "FAMILY_TYPE").ToList();
            //Ddl_RationCardType.DataTextField = "Text";
            //Ddl_RationCardType.DataValueField = "Value";
            //Ddl_RationCardType.DataBind();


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
            //Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
            //Ddl_Gender.DataTextField = "Text";
            //Ddl_Gender.DataValueField = "Value";
            //Ddl_Gender.DataBind();
            //Ddl_Gender.Items.Insert(0, new ListItem("Select", "0"));
            //Ddl_Gender.SelectedValue = "0";
            //Ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
            //Ddl_vGender.DataTextField = "Text";
            //Ddl_vGender.DataValueField = "Value";
            //Ddl_vGender.DataBind();
            //Ddl_vGender.Items.Insert(0, new ListItem("Select", "0"));
            //Ddl_vGender.SelectedValue = "0";

            //// Bind Relation DropDownList
            //Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
            //Ddl_Relation.DataTextField = "Text";
            //Ddl_Relation.DataValueField = "Value";
            //Ddl_Relation.DataBind();
            ////Ddl_Relation.Items.Insert(0, new ListItem("Select", "0"));
            ////Ddl_Relation.SelectedValue = "0";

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

            //DataTable DtResponse_SubDistrict = new DataTable();
            //string strResponse_SubDistrict = objModel_Common.GetAllSubDistrict("", out DtResponse_SubDistrict);
            //if (strResponse_SubDistrict.ToLower() == "success")
            //{
            //    if (DtResponse_SubDistrict.Rows.Count > 0)
            //    {
            //        ViewState["BIS_SUBDISTRICT"] = DtResponse_SubDistrict;
            //        DdlSubDistrict.DataSource = DtResponse_SubDistrict;
            //        DdlSubDistrict.DataTextField = "SUBDISTRICT_NAME";
            //        DdlSubDistrict.DataValueField = "SUBDISTRICT_CODE";
            //        DdlSubDistrict.DataBind();
            //        DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
            //        DdlSubDistrict.SelectedValue = "0";
            //    }
            //}

            //DataTable DtResponse_Block = new DataTable();
            //string strResponse_Block = objModel_Common.GetAllBlock("", out DtResponse_Block);
            //if (strResponse_Block.ToLower() == "success")
            //{
            //    if (DtResponse_Block.Rows.Count > 0)
            //    {
            //        ViewState["BIS_BLOCKS"] = DtResponse_Block;
            //        DdlBlock.DataSource = DtResponse_Block;
            //        DdlBlock.DataTextField = "BLOCK_NAME";
            //        DdlBlock.DataValueField = "BLOCK_CODE";
            //        DdlBlock.DataBind();
            //        DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
            //        DdlBlock.SelectedValue = "0";
            //    }
            //}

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
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

    //private void BindAllDropDownDetails()
    //{
    //    try
    //    {

    //        List<InputData> objinput = new List<InputData>();
    //        objinput.Add(new InputData { Category = "DISTRICT" });
    //        objinput.Add(new InputData { Category = "BIS_BLOCK" });
    //        objinput.Add(new InputData { Category = "VILLAGE" });
    //        objinput.Add(new InputData { Category = "GENDER" });
    //        objinput.Add(new InputData { Category = "RELATION" });
    //        objinput.Add(new InputData { Category = "BIS_RATIONCARDTYPE" });
    //        objinput.Add(new InputData { Category = "STATUS" });
    //        objinput.Add(new InputData { Category = "REASON" });
    //        objinput.Add(new InputData { Category = "BIS_SEARCHBY_DASHBOARD" });
    //        string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
    //        List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
    //        TwoFieldData twoFieldDataVillage = new TwoFieldData();
    //        twoFieldDataVillage.Type = "BIS_SEARCHBY_DASHBOARD";
    //        twoFieldDataVillage.Value = "4";
    //        twoFieldDataVillage.Text = "Village";
    //        TwoFieldData twoFieldDataDistrict = new TwoFieldData();
    //        twoFieldDataDistrict.Type = "BIS_SEARCHBY_DASHBOARD";
    //        twoFieldDataDistrict.Value = "3";
    //        twoFieldDataDistrict.Text = "District";
    //        objTwoFields.Add(twoFieldDataDistrict);
    //        objTwoFields.Add(twoFieldDataVillage);
    //        Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY_DASHBOARD").ToList();
    //        Ddl_VCategory.DataTextField = "Text";
    //        Ddl_VCategory.DataValueField = "Value";
    //        Ddl_VCategory.DataBind();
    //        Ddl_VCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", ""));
    //        Ddl_VCategory.SelectedValue = "";
    //        //// Bind District DropDownList         
    //        //ddl_vdistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList(); ;
    //        //ddl_vdistrict.DataTextField = "Text";
    //        //ddl_vdistrict.DataValueField = "Value";
    //        //ddl_vdistrict.DataBind();

    //        //// Bind Block/Taluk DropDownList
    //        //ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList(); ;
    //        //ddl_vBlock.DataTextField = "Text";
    //        //ddl_vBlock.DataValueField = "Value";
    //        //ddl_vBlock.DataBind();

    //        //// Bind Village DropDownList
    //        //ddl_vvillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList(); ;
    //        //ddl_vvillage.DataTextField = "Text";
    //        //ddl_vvillage.DataValueField = "Value";
    //        //ddl_vvillage.DataBind();
    //        //BIND ALL THE RATION CARD TYPE
    //        //ddl_vRationCardType.DataSource = objTwoFields.Where(c => c.Type == "BIS_RATIONCARDTYPE").ToList();
    //        //ddl_vRationCardType.DataTextField = "Text";
    //        //ddl_vRationCardType.DataValueField = "Value";
    //        //ddl_vRationCardType.DataBind();

    //        // Bind Gender DropDownList
    //        //Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
    //        //Ddl_Gender.DataTextField = "Text";
    //        //Ddl_Gender.DataValueField = "Value";
    //        //Ddl_Gender.DataBind();
    //        // Bind Relation DropDownList
    //        //Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION").ToList();
    //        //Ddl_Relation.DataTextField = "Text";
    //        //Ddl_Relation.DataValueField = "Value";
    //        //Ddl_Relation.DataBind();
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
    //                DdlDistrict.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
    //                DdlDistrict.SelectedValue = "0";

    //            }
    //            else
    //            {
    //                DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "DISTRICT").ToList();
    //                DdlDistrict.DataTextField = "Text";
    //                DdlDistrict.DataValueField = "Value";
    //                DdlDistrict.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "DISTRICT").ToList();
    //            DdlDistrict.DataTextField = "Text";
    //            DdlDistrict.DataValueField = "Value";
    //            DdlDistrict.DataBind();
    //            //Ddl_vDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //            //Ddl_vDistrict.DataTextField = "Text";
    //            //Ddl_vDistrict.DataValueField = "Value";
    //            //Ddl_vDistrict.DataBind();
    //        }
    //        //BIND ALL BLOCKS
    //        try
    //        {
    //            DataTable Dt_LGD_Blocks = new DataTable();
    //            objModel_Common.GetAllDistrict("15", out Dt_LGD_Blocks);
    //            if (Dt_LGD_Blocks != null && Dt_LGD_Blocks.Rows.Count > 0)
    //            {
    //                var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
    //                                   where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                //ddl_vBlock.DataSource = filteredDataTable;
    //                //ddl_vBlock.DataTextField = "blockNameEnglish";
    //                //ddl_vBlock.DataValueField = "blockCode";
    //                //ddl_vBlock.DataBind();
    //                //ddl_vBlock.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
    //                //ddl_vBlock.SelectedValue = "0";

    //                ViewState["BIS_BLOCKS"] = filteredDataTable;
    //            }
    //            else
    //            {
    //                //ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                //ddl_vBlock.DataTextField = "Text";
    //                //ddl_vBlock.DataValueField = "Value";
    //                //ddl_vBlock.DataBind();

    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            //ddl_vBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            //ddl_vBlock.DataTextField = "Text";
    //            //ddl_vBlock.DataValueField = "Value";
    //            //ddl_vBlock.DataBind();

    //        }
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
    //                ddlVillage.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
    //                ddlVillage.SelectedValue = "0";

    //            }
    //            else
    //            {
    //                ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "VILLAGE").ToList();
    //                ddlVillage.DataTextField = "Text";
    //                ddlVillage.DataValueField = "Value";
    //                ddlVillage.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "VILLAGE").ToList();
    //            ddlVillage.DataTextField = "Text";
    //            ddlVillage.DataValueField = "Value";
    //            ddlVillage.DataBind();
    //            ddlVillage.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select", "0"));
    //            ddlVillage.SelectedValue = "0";
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
    //    }
    //    catch (Exception ex)
    //    {
    //        ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
    //    }

    //}

    private bool FinalValidation_VerifySearch()
    {
        //if (!(txtEnrollmentID.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtURN.Text.Trim().Length > 0 || txtMuhcs.Text.Trim().Length > 0))
        //{
        //    ShowMessage("", "", "For the search, please enter at least one value.", "");
        //    return false;
        //}
        //return true;
        //if (Ddl_VCategory.SelectedValue.Trim() == "")
        //{
        //    ShowMessage("", "", "Please select search by.", "");
        //    Div_MemberDetails.Visible = false;
        //    return false;
        //}
        //if (Txt_VRefID.Text.Trim().Length >= 0 && Txt_VRefID.Text.Trim().Length < 3)
        //{
        //    ShowMessage("", "", "Search by value should be greater then or equal to 3 digit.", "");
        //    Div_MemberDetails.Visible = false;
        //    return false;
        //}
        return true;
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
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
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
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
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
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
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
    //            sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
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
    private void FillMemberDeatails(string strType)
    {
        string btntype = string.Empty;
        string result = string.Empty;
        string SearchBy = string.Empty;
        string SearchValue = string.Empty;
        int Dist_Vilag = 0;
        DataTable MembDt = null;
        int flag = 0;
        try
        {
            btntype = Convert.ToString(ViewState["btntype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string cachekey = "PayerMembIbx_" + Session.SessionID;
            MembDt = new DataTable();

            if (strType.ToLower() == "load")
            {
                Div_MemberDetails.Visible = false;
            }
            else
            {
                SearchBy = Ddl_VCategory.SelectedValue;
                if (SearchBy == "1")
                {
                    SearchValue = Txt_VRefID.Text.Trim();

                }
                else if (SearchBy == "2")
                {
                    SearchValue = Txt_VRefID.Text.Trim();

                }
                else if (SearchBy == "3")
                {
                    Dist_Vilag = Convert.ToInt32(DdlDistrict.SelectedValue);

                }
                else if (SearchBy == "4")
                {
                    Dist_Vilag = Convert.ToInt32(ddlVillage.SelectedValue);
                    if (Dist_Vilag == 0)
                    {
                        flag = 1;
                    }

                }
                else
                {
                    SearchValue = string.Empty;
                }
                if (flag == 1)
                {
                    ShowMessage("", "", "", "No Item To Show.");
                }
                else
                {
                    result = objModel_Member.BIS_Fetch_BlocklistMembers(entitycode, SearchBy, SearchValue, Dist_Vilag, out MembDt);
                }
                if (MembDt != null)
                {
                    if (MembDt.Rows.Count == 1)
                    {
                        Div_SelectAll.Visible = false;
                    }
                    else
                    {
                        Div_SelectAll.Visible = true;
                    }
                    if (MembDt.Rows.Count > 0)
                    {
                        Session["BlocklistMembers"] = MembDt;
                        if (SearchBy == "3" || SearchBy == "4")
                        {
                            Div_MemberDetails.Visible = true;
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            GV_MemberDetails.Visible = false;
                            Lbl_RecordCount.Text = MembDt.Rows.Count + " " + "records found";
                            Lbl_RecordCount.Visible = true;
                            divDownload.Visible = true;
                            Div_SelectAll.Visible = false;
                        }
                        else
                        {
                            Div_MemberDetails.Visible = true;
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            GV_MemberDetails.Visible = true;
                            Lbl_RecordCount.Text = MembDt.Rows.Count + " " + "records found";
                            Lbl_RecordCount.Visible = true;
                            divDownload.Visible = true;
                            Div_SelectAll.Visible = true;
                        }
                        btn_download.Visible = true;
                    }
                    else
                    {
                        Div_MemberDetails.Visible = false;
                        GV_MemberDetails.DataSource = null;
                        GV_MemberDetails.DataBind();
                        GV_MemberDetails.Visible = false;
                        ShowMessage("", "", "", "No Item To Show.");
                    }
                }
                else
                {
                    GV_MemberDetails.DataSource = null;
                    GV_MemberDetails.DataBind();
                    ShowMessage("", "", "", "No Item To Show.");
                }

            }
            string cachekey1 = "PayerMembIbxAll_" + Session.SessionID;
            Cache.Remove(cachekey1);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void Btn_download_click(object sender, EventArgs e)
    {
        try
        {
            int checkedCount = 0;
            if (Ddl_VCategory.SelectedValue == "1" || Ddl_VCategory.SelectedValue == "2")
            {
                foreach (GridViewRow row in GV_MemberDetails.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        checkedCount++;
                    }
                }
            }
            else
            {
                foreach (GridViewRow row in GV_MemberDetails.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                    chkSelect.Checked = true;
                    if (chkSelect.Checked)
                    {
                        checkedCount++;
                    }
                }
            }
            if (checkedCount == 0)
            {
                Validation_VerifySearch(checkedCount);
            }
            else
            {
                ProcessAndGeneratePDFs();
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }


    }

    private bool Validation_VerifySearch(int count)
    {
        if (count == 0)
        {
            ShowMessage("", "", "Please select member(s)", "");
            return false;
        }

        return true;
    }
    protected void GV_MemberDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strMemberID = GV_MemberDetails.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                BindMemberDetails(strMemberID);
                FillMemberAttchmentDetails(strMemberID);
                //DisableFields();
                //UpdatePanel2.Update();
                //MemberBasicDetailsPopExtender.Show();
            }
            else if (e.CommandName == "Download")
            {
                //TxtAadhaarNumber.Text = string.Empty;
                //AdharNumberValidatePopUpExtender.Show();
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

    private void BindMemberDetails(string MemberRegNo)
    {
        DataTable DtResponse_Enrollment = new DataTable();
        try
        {
            if (FetchMemberEnrollmentDetails(MemberRegNo, "", out DtResponse_Enrollment))
            {
                //if (DtResponse_Enrollment.Rows.Count > 0)
                //{
                //    Txt_MemberName_Add.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
                //    Txt_EnrollmentID.Text = DtResponse_Enrollment.Rows[0]["ENROLLMENT_ID"].ToString();
                //    Txt_MemberID.Text = DtResponse_Enrollment.Rows[0]["MEMBER_ID"].ToString();
                //    Txt_FatherSpouse.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
                //    Ddl_Gender.SelectedValue = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
                //    Ddl_Relation.SelectedValue = DtResponse_Enrollment.Rows[0]["RELATION_CODE"].ToString();
                //    ddl_vdistrict.SelectedValue = DtResponse_Enrollment.Rows[0]["DISTRICT_CODE"].ToString();
                //    ddl_vBlock.SelectedValue = DtResponse_Enrollment.Rows[0]["BLOCK_CODE"].ToString();
                //    ddl_vvillage.SelectedValue = DtResponse_Enrollment.Rows[0]["VILLAGE_CODE"].ToString();
                //    ddl_vRationCardType.SelectedValue = DtResponse_Enrollment.Rows[0]["Ration_Card_Type"].ToString();
                //    Txt_MobileNumber.Text = DtResponse_Enrollment.Rows[0]["MOBILE_NO"].ToString();
                //    Txt_AadhaarNumber_Add.Text = DtResponse_Enrollment.Rows[0]["AADHAAR_NO"].ToString();
                //    Txt_RationCardNumber.Text = DtResponse_Enrollment.Rows[0]["FAMILY_ID"].ToString();
                //    Txt_MotherName.Text = DtResponse_Enrollment.Rows[0]["MOTHER_NAME"].ToString();
                //    Txt_PINCode.Text = DtResponse_Enrollment.Rows[0]["PINCODE"].ToString();
                //    //ddlGender.Text = DtResponse_Enrollment.Rows[0]["GENDER"].ToString();
                //    DateTime memberDob;
                //    string formattedDOB = "";
                //    if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
                //    {
                //        formattedDOB = memberDob.ToString("dd/MM/yyyy");
                //    }
                //    if (formattedDOB != "")
                //    {
                //        Txt_DOB.Text = formattedDOB;
                //    }
                //    else
                //    {
                //        Txt_DOB.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
                //    }
                //    TxtAddress.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
                //    DisableFields();
                //}
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }
    //private void DisableFields()
    //{
    //    Txt_MemberName_Add.Enabled = false;
    //    Txt_EnrollmentID.Enabled = false;
    //    Txt_MemberID.Enabled = false;
    //    Txt_FatherSpouse.Enabled = false;
    //    Ddl_Gender.Enabled = false;
    //    Ddl_Relation.Enabled = false;
    //    ddl_vdistrict.Enabled = false;
    //    ddl_vBlock.Enabled = false;
    //    ddl_vvillage.Enabled = false;
    //    ddl_vRationCardType.Enabled = false;
    //    Txt_MobileNumber.Enabled = false;
    //    Txt_AadhaarNumber_Add.Enabled = false;
    //    Txt_RationCardNumber.Enabled = false;
    //    Txt_MotherName.Enabled = false;
    //    Txt_PINCode.Enabled = false;
    //    Txt_DOB.Enabled = false;
    //    TxtAddress.Enabled = false;
    //}
    private bool FetchMemberEnrollmentDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        try
        {
            string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "MUHCS", out DtResponse);
            if (strResponse.ToLower() == "success")
                return true;
            else
                return false;
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            return false;
        }

    }

    private void FillMemberAttchmentDetails(string MemberRegNo)
    {
        string result;
        DataTable MembDt = null;
        try
        {
            result = objModel_Member.BIS_FetchMemberAttachmentDetails(MemberRegNo, out MembDt);
            if (MembDt != null)
            {
                if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                {
                    //Div_Attachment_PopUp.Visible = true;
                    //Grd_MemberAttachment.Visible = true;
                    //Grd_MemberAttachment.DataSource = MembDt;
                    //Grd_MemberAttachment.DataBind();
                    ViewState["MemberAttachment"] = MembDt;
                }
                else
                {
                    //Div_Attachment_PopUp.Visible = false;
                    //Grd_MemberAttachment.Visible = false;
                    //Grd_MemberAttachment.DataSource = null;
                    //Grd_MemberAttachment.DataBind();
                    //Grd_MemberAttachment.Visible = false;
                }
            }
            else
            {
                //Grd_MemberAttachment.DataSource = null;
                //Grd_MemberAttachment.DataBind();

            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
        }
    }
    protected void Grd_MemberAttachment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            //switch (e.CommandName.ToString())
            //{
            //    case "View":
            //        {
            //            int rowIndex = Convert.ToInt32(e.CommandArgument);

            //            if (rowIndex >= 0 && rowIndex < Grd_MemberAttachment.Rows.Count)
            //            {
            //                {
            //                    //GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
            //                    string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
            //                    GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
            //                    string strFileName = row.Cells[2].Text; ;
            //                    string path = SaveLocation + strFileName;
            //                    System.IO.FileInfo file = new System.IO.FileInfo(path);
            //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("openPopup('{0}');", path), true);
            //                    path = "~/Files/bis_contributory_vclc_912409578015_1_29-01-2025_18_54_22.pdf";
            //                    string filePath = Context.Server.MapPath(path);
            //                    if (!File.Exists(filePath))
            //                    {
            //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('File not found.');", true);
            //                        return;
            //                    }

            //                    // Set the appropriate content type based on the file type
            //                    string contentType = "application/octet-stream";  // Default content type for unknown files
            //                    string extension = Path.GetExtension(filePath).ToLower();

            //                    if (extension == ".pdf")
            //                    {
            //                        contentType = "application/pdf";
            //                    }
            //                    else if (extension == ".jpg" || extension == ".jpeg")
            //                    {
            //                        contentType = "image/jpeg";
            //                    }
            //                    // Add more content types as needed based on the file extension

            //                    Context.Response.ContentType = contentType;

            //                    // Set the Content-Disposition header
            //                    // 'inline' will display in the browser, 'attachment' will prompt the download
            //                    Context.Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));

            //                    // Set the Content-Length header
            //                    Context.Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());

            //                    // Transmit the file to the client
            //                    Context.Response.TransmitFile(filePath);

            //                    // Flush the response so that the file is sent
            //                    Context.Response.Flush();

            //                    // Complete the request without further processing
            //                    HttpContext.Current.ApplicationInstance.CompleteRequest();
            //                    //if (file.Exists)
            //                    //{
            //                    //    string filePath = Context.Server.MapPath(path);
            //                    //    // Set the appropriate content type
            //                    //    //Context.Response.ContentType = "application/pdf";  // Use the correct MIME type
            //                    //    Context.Response.AddHeader("Content-Disposition", "inline; filename=" + System.IO.Path.GetFileName(filePath));
            //                    //    // Send the file to the client
            //                    //    Context.Response.TransmitFile(filePath);
            //                    //    Context.Response.End();
            //                    //    Response.Clear();
            //                    //    Response.ContentType = "application/octet-stream";
            //                    //    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            //                    //    Response.AddHeader("Content-Length", file.Length.ToString());
            //                    //    Response.TransmitFile(file.FullName);
            //                    //    //Response.End();
            //                    //    HttpContext.Current.ApplicationInstance.CompleteRequest();
            //                    //    Response.Clear();
            //                    //    Response.ContentType = "application/octet-stream"; // For any file type
            //                    //    Response.AddHeader("Content-Disposition", "attachment; filename=" + strFileName);
            //                    //    Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());
            //                    //    Response.TransmitFile(filePath);
            //                    //    Response.End();
            //                    //}
            //                    //else
            //                    //{
            //                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            //                    //}
            //                }
            //            }
            //            break;
            //        }


            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void Grd_MemberAttachment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (!IsCallback)
        //{
        //    try
        //    {
        //        if (e.Row.RowType == DataControlRowType.DataRow)
        //        {

        //        }
        //    }
        //    catch (HttpException ex)
        //    {
        //        throw ex;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //    }
        //}
    }
    protected void Btn_CloseMemberPopup_Click(object sender, EventArgs e)
    {
        //MemberBasicDetailsPopExtender.Hide();
        //UpdatePanel2.Visible = false;
        //TxtAadhaarNumber.Text = string.Empty;
    }
    protected void Btn_SendMsg_Click(object sender, EventArgs e)
    {
        Login_BIS_Request_OTP objLoginOTP = new Login_BIS_Request_OTP();
        try
        {
            int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);

            //if (TxtMobileNumber.Text.Trim() == "")
            //{
            //    LBLMessage.ForeColor = System.Drawing.Color.Red;
            //    LBLMessage.Text = "Please Enter Mobile Number!";   
            //    MobileNumberValidatePopUpExtender.Show();

            //}
            //else if (TxtMobileNumber.Text.Trim().Length != 12)
            //{
            //    LBLMessage.ForeColor = System.Drawing.Color.Red;
            //    LBLMessage.Text = "Please Enter Valid 12 Digit Aadhar Number!";            
            //    MobileNumberValidatePopUpExtender.Show();
            //}
            //else
            //{
            //    string strResponse = string.Empty;
            //    objLoginOTP.LoginAs = "";
            //    objLoginOTP.MobileNumber = TxtMobileNumber.Text.Trim();
            //    strResponse = objModel_BISLogin.BIS_InsertUpdate_LoginOTP(objLoginOTP, "S");
            //    JObject objResponse = JObject.Parse(strResponse);
            //    string responseCode = objResponse["ResponseCode"].ToString();
            //    if (responseCode == "OK")
            //    {

            //        Txt_MobileNumber.Enabled = false;
            //        LBLMessage.Text = "OTP has been sent";
            //        LBLMessage.ForeColor = System.Drawing.Color.Green;
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "startTimer", "startCountdown();", true);
            //        lblOtp.Visible = true;
            //        txtMobileOTPValidate.Visible = true;
            //        btn_verify.Visible = true;
            //        btn_send.Visible = false;
            //        MobileNumberValidatePopUpExtender.Show();
            //    }
            //    else
            //    {
            //        LBLMessage.ForeColor = System.Drawing.Color.Red;
            //        LBLMessage.Text = "Can not send OTP, contact administrator";
            //    }
            //}
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }
    private void ProcessAndGeneratePDFs()
    {
        string totalhtmlText = string.Empty;
        string currentPageGroup = string.Empty;
        int cardCount = 0;

        try
        {
            foreach (GridViewRow row in GV_MemberDetails.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                if (chkSelect != null && chkSelect.Checked)
                {


                    string BISMembersId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                    string MUHCSId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString();

                    string url = "/Payer/MUHCSCard.aspx" +
                        "?memberid=" + QueryStringModule.EncryptParam("memberid", BISMembersId) +
                        "&urnno=" + QueryStringModule.EncryptParam("urnno", MUHCSId) +
                        "&entitycode=" + QueryStringModule.EncryptParam("entitycode", "ABC");

                    string htmlContent = GetPageHtml(url);
                    currentPageGroup += "<div class='card'>" + htmlContent + "</div>";
                    cardCount++;
                    if (cardCount == 4)
                    {
                        totalhtmlText += "<div class='pdf-page' style='page-break-after: always;'>" + currentPageGroup + "</div>";
                        currentPageGroup = string.Empty;
                        cardCount = 0;
                    }
                }
            }
            if (!string.IsNullOrEmpty(currentPageGroup))
            {
                totalhtmlText += "<div class='pdf-page'>" + currentPageGroup + "</div>";
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
        finally
        {
            Session["HTMLContent"] = totalhtmlText;
            string baseUrl = Request.Url.GetLeftPart(UriPartial.Authority) + Request.ApplicationPath.TrimEnd('/');
            string pdfUrl = string.Format("{0}/Download/DownloadPdf.aspx", baseUrl);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPdf", "window.open('" + pdfUrl + "', '_blank');", true);
            divDownload.Visible = false;
            Session.Remove("BlocklistMembers");
        }

    }
    protected void Submit1_ServerClick(object sender, EventArgs e)
    {
        try
        {
            ProcessAndGeneratePDFs();
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "Exception occurred: " + ex.ToString());

            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());

        }
    }

    //protected void Submit1_ServerClick(object sender, EventArgs e)
    //{
    //    System.IO.FileInfo fileinfo = null;

    //    try
    //    {          
    //        //if (txtMobileOTPValidate.Text.Trim() == "")
    //        //{
    //        //    string Text = "Enter 6 Digit Valid OTP!";
    //        //    ShowMessage("", "", "", Text);
    //        //}

    //        //else
    //        //{
    //        //    string strResponse = string.Empty;
    //        //    HttpRequest currentRequest = HttpContext.Current.Request;
    //        //    string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];
    //        //    Login_BIS_Request objLogin = new Login_BIS_Request();
    //        //    objLogin.LoginAs = "User";
    //        //    objLogin.MobileNumber = TxtMobileNumber.Text.Trim();
    //        //    objLogin.OTPType = "User";
    //        //    objLogin.OTP = txtMobileOTPValidate.Text.Trim();
    //        //    objLogin.Captcha = "123654";
    //        //    objLogin.IpAddress = "192.168.1.1";//ipAddress;
    //        //    objLogin.SystemInfo = "PC";

    //        //    strResponse = objModel_BISLogin.BIS_MemberLogin(objLogin);
    //        //    //dynamic objResponse = JsonConvert.DeserializeObject(strResponse);
    //        //    JObject objResponse = JObject.Parse(strResponse);
    //        //    string responseCode = objResponse["ResponseCode"].ToString();
    //        //    string responseMessage = objResponse["ResponseMessage"].ToString();

    //        //    if (responseCode == "OK")
    //        //    {
    //        //        if (responseMessage == "User Logged in  Successfully!!")
    //        //        {
    //        //            string pageHtml = "";
    //        //            MobileNumberValidatePopUpExtender.Hide();
    //                    //foreach (GridViewRow row in GV_MemberDetails.Rows)
    //                    //{
    //                    //    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
    //                    //    if (chkSelect.Checked)
    //                    //    {
    //                    //         string BISMembersId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
    //                    //        string MUHCSId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString();
    //                    //        string FileName = string.Empty;
    //                    //        FileName = MUHCSId+ ".pdf";
    //                    //        //string reDirectURL = string.Empty;                     
    //                    //        //string reDirectURL = "http://localhost/Mizoram/Payer/PayerCard.aspx";
    //                    //        string url = "/Payer/PayerCard.aspx";
    //                    //        //reDirectURL = reDirectURL + "?memberid=" + QueryStringModule.EncryptParam("memberid", BISMembersId) + "&urnno=" + QueryStringModule.EncryptParam("urnno", MUHCSId) + "&entitycode=" + QueryStringModule.EncryptParam("entitycode", "ABC");
    //                    //        url = url + "?memberid=" + QueryStringModule.EncryptParam("memberid", BISMembersId) + "&urnno=" + QueryStringModule.EncryptParam("urnno", MUHCSId) + "&entitycode=" + QueryStringModule.EncryptParam("entitycode", "ABC");
    //                    //        //pageHtml = GetPageHtml(reDirectURL);
    //                    //        pageHtml = "<br>" + pageHtml;
    //                    //        byte[] pdfBytes = Generate_Pdf(url, FileName);
    //                    //        if (pdfBytes == null || pdfBytes.Length == 0)
    //                    //        {
    //                    //            throw new InvalidOperationException("No PDF content available to download.");
    //                    //        }

    //                    //        // Store PDF in session
    //                    //        Session["PDFData"] = pdfBytes;
    //                    //        Session["PDFFileName"] = FileName;

    //                    //        // Open new tab to download PDF
    //                    //        string downloadUrl = "http://localhost/Mizoram/Download/DownloadPdf.aspx";
    //                    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPdf", "window.open('" + downloadUrl + "', '_blank');", true);
    //                    //    }

    //                    //}
    //                    string hTMLtEXT = string.Empty;
    //                    foreach (GridViewRow row in GV_MemberDetails.Rows)
    //                    {
    //                        CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
    //                        if (chkSelect != null && chkSelect.Checked)
    //                        {
    //                            string BISMembersId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
    //                            string MUHCSId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString();

    //                            string fileName = MUHCSId + ".pdf";
    //                            string baseUrl = HttpContext.Current.Request.ApplicationPath;
    //                            string url = baseUrl+"/Payer/PayerCard.aspx" +
    //                                "?memberid=" + QueryStringModule.EncryptParam("memberid", BISMembersId) +
    //                                "&urnno=" + QueryStringModule.EncryptParam("urnno", MUHCSId) +
    //                                "&entitycode=" + QueryStringModule.EncryptParam("entitycode", "ABC");
    //                //string htmlscript = GetPageHtml(url);
    //                //hTMLtEXT = hTMLtEXT + htmlscript;
    //                string downloadUrl = ResolveUrl("http://localhost/" + url); // URL that you want to open in the new tab
    //                string script = string.Format("window.open('{0}', '_blank');", downloadUrl);

    //                // Use ScriptManager to open the URL in a new tab
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPdf" + row.RowIndex, script, true);

    //            }

    //                    }
    //                    Session["HTMLContent"] = hTMLtEXT;
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenPdf", "window.open('http://localhost/Mizoram/Download/DownloadPdf.aspx', '_blank');", true);

    //                //}
    //                //else
    //                //{
    //                //    txtMobileOTPValidate.Text = string.Empty;
    //                //    TxtMobileNumber.Text = string.Empty;
    //                //    LBLMessage.Visible = false;
    //                //    btn_verify.Visible = false;                     
    //                //    string Text = responseMessage;
    //                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + Text + "');", true);
    //                //    MobileNumberValidatePopUpExtender.Hide();
    //                //}
    //            //}             
    //        //}
    //    }
    //    catch (HttpException ex)
    //    {            
    //        string Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + Text + "');", true);
    //    }
    //    catch (Exception ex)
    //    {
    //        string Text = "There seems to be an Exception." + ex.ToString();
    //        ShowMessage("", "", "", Text);
    //    }

    //}
    private void SavePdf(byte[] pdfBytes, string saveLocation, string fileName)
    {
        try
        {

            string fullFilePath = Path.Combine(saveLocation, fileName);
            if (!Directory.Exists(saveLocation))
            {
                Directory.CreateDirectory(saveLocation);
            }
            File.WriteAllBytes(fullFilePath, pdfBytes);
            Console.WriteLine("PDF saved successfully at: " + fullFilePath);
        }
        //catch (Exception ex)
        //{
        //    Console.WriteLine("Error saving PDF: " + ex.Message);
        //    ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //}
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

    //private byte[] Generate_Pdf(string url, string fileName)
    //{
    //    byte[] pdfBytes = null;

    //    try
    //    {
    //        // Render the ASP.NET page to an HTML string
    //        StringWriter sw = new StringWriter();
    //        HttpContext.Current.Server.Execute(url, sw);
    //        string htmlContent = sw.ToString();

    //        // Generate PDF from HTML
    //        PdfSharp.Pdf.PdfDocument pdf = PdfGenerator.GeneratePdf(htmlContent, PdfSharp.PageSize.A4);

    //        // Save PDF to memory stream
    //        using (MemoryStream ms = new MemoryStream())
    //        {
    //            pdf.Save(ms, false);
    //            pdfBytes = ms.ToArray(); // Get byte array directly from memory
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogMessage(ex, HttpContext.Current.Application["errorLogPath"].ToString());
    //    }

    //    return pdfBytes;
    //}

    //private byte[] Generate_Pdf(string url, string FileName)
    //{
    //    byte[] pdfBytes = null;

    //    string SaveLocationDir = ConfigurationManager.AppSettings["XMLPath"];
    //    //string url1 = "https://www.remediware.com/app/PayerTemplate/"; //ConfigurationManager.AppSettings["HTMLURL"];
    //    // objQueryStringEncryDescry = new QueryStringEncryDescry();
    //    //string strURL = url1 + path + "?refno=" + Refno;
    //    // strURL = strURL + objQueryStringEncryDescry.EncryptQueryString(string.Format("refno", Refno), Session["userid"].ToString());

    //    //string url = strURL;
    //    string InitialPath = @"D:\CMCHISTN_App\Backup\PAYERCARD";
    //    string FILE_PATH_NAME = InitialPath + "";
    //    string pdf_location = string.Empty;
    //    try
    //    {
    //        string baseUrl = HttpContext.Current.Request.ApplicationPath;
    //        StringWriter sw = new StringWriter();
    //        HttpContext.Current.Server.Execute(baseUrl + url, sw);
    //        string htmlText = sw.ToString();
    //        MemoryStream ms = null;
    //        // using (MemoryStream ms = new MemoryStream())
    //        {
    //            string FilePath = FILE_PATH_NAME + FileName;
    //            using (MemoryStream htmlStream = new MemoryStream())
    //            {
    //                using (StreamWriter sw1 = new StreamWriter(htmlStream))
    //                {

    //                    string framework = AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName;
    //                    string text = htmlText;
    //                    FileStream output = new FileStream(FILE_PATH_NAME + FileName, FileMode.Create);
    //                    pdf_location = FILE_PATH_NAME + FileName;
    //                    StringReader sr = new StringReader(text);
    //                    iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4);
    //                    PdfWriter.GetInstance(pdfDoc, output);
    //                    pdfDoc.Open();
    //                    byte[] b = new byte[text.Length];
    //                    b = System.Text.Encoding.UTF8.GetBytes(text);
    //                    ms = new MemoryStream(b, true);
    //                    string renderedPage = sw.ToString();

    //                    // Initialize PD4ML
    //                    PD4ML pd4ml = new PD4ML();
    //                    pd4ml.PageSize = PD4ML.A4;


    //                    // Create a MemoryStream for the output PDF
    //                     // Render the HTML content into PDF
    //                        pd4ml.render(text, ms);

    //                        // Get the PDF bytes from the MemoryStream
    //                        pdfBytes = ms.ToArray();

    //                    //PD4ML pd4ml = new PD4ML
    //                    //{
    //                    //    AdjustHtmlWidth = true
    //                    //};

    //                    //pd4ml.render(ms, output);

    //                    //pdfDoc.Close(); // Ensure the document is closed properly

    //                }
    //            }
    //            //pdfBytes = ms.ToArray();
    //            pdfBytes = File.ReadAllBytes(pdf_location);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // throw ex;
    //        ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //    }
    //    return pdfBytes;
    //}
    //    private byte[] Generate_Pdf(string html) 
    //   {
    //    byte[] pdfBytes = null;

    //    try
    //    {
    //        //string baseUrl = HttpContext.Current.Request.ApplicationPath;
    //        //StringWriter sw = new StringWriter();
    //        //HttpContext.Current.Server.Execute(baseUrl + url, sw);
    //        string htmlText = html.ToString();

    //        // Create a memory stream to hold the generated PDF
    //        MemoryStream ms = new MemoryStream();

    //        // Manually instantiate the Document object
    //        iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(PageSize.A4);

    //        try
    //        {
    //            // Create PdfWriter instance and attach it to the memory stream
    //            PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);

    //            // Open the PDF document
    //            pdfDoc.Open();

    //            // Add content to the PDF (In this case, just HTML text as a simple paragraph)
    //            pdfDoc.Add(new Paragraph(htmlText));

    //            // Close the document to finalize the PDF
    //            pdfDoc.Close();
    //        }
    //        catch (Exception ex)
    //        {
    //            // Log any errors during the PDF generation process
    //            ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //        }

    //        // Convert the MemoryStream to a byte array
    //        pdfBytes = ms.ToArray();
    //    }
    //    catch (Exception ex)
    //    {
    //        // Log any errors that occur during the overall PDF generation process
    //        ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //    }

    //    return pdfBytes;
    //}  
    private string GetPageHtml(string url)
    {
        try
        {
            string baseUrl = HttpContext.Current.Request.ApplicationPath;
            StringWriter sw = new StringWriter();
            HttpContext.Current.Server.Execute(baseUrl + url, sw);

            return sw.ToString();
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
    //private byte[] ConvertHtmlToPdf(string html)
    //{
    //   PdfSharp.Pdf.PdfDocument pdf = PdfGenerator.GeneratePdf(html, PdfSharp.PageSize.A4);

    //    // Save PDF to a memory stream
    //    using (MemoryStream stream = new MemoryStream())
    //    {
    //        pdf.Save(stream, false);
    //        return stream.ToArray();
    //    }
    //}
    private void SendPdfResponse(byte[] pdfBytes, string fileName)
    {
        try
        {
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", string.Format("attachment;filename={0}", fileName));
            Response.Headers["X-Content-Type-Options"] = "nosniff"; // Prevents MIME-type issues
            Response.Headers["Content-Length"] = pdfBytes.Length.ToString();
            Response.OutputStream.Write(pdfBytes, 0, pdfBytes.Length);
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            Response.Write("Error sending PDF: " + ex.Message);
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
        }

    }

    protected void Ddl_VCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {

            divid.Visible = false;
            divdist.Visible = false;
            divVillage.Visible = false;
            btn_download.Visible = false;

            Txt_VRefID.Text = "";
            DdlDistrict.ClearSelection();
            ddlVillage.ClearSelection();

            Div_MemberDetails.Visible = false;
            GV_MemberDetails.DataSource = null;
            GV_MemberDetails.DataBind();
            GV_MemberDetails.Visible = false;


            switch (Ddl_VCategory.SelectedValue)
            {
                case "1":
                case "2":
                    divid.Visible = true;
                    break;

                case "3":
                    divdist.Visible = true;
                    break;

                case "4":
                    divVillage.Visible = true;
                    break;
            }
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

}