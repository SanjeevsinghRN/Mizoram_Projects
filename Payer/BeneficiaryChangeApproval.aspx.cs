using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Threading;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using System.Text;
using RN.CLAIM_MODEL;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;
using System.Linq;
using System.IO;

public partial class Payer_BeneficiaryChangeApproval : BasePage
{
    #region PRIVATE FIELDS
    //MIZORAM - START
    string strLoginType = string.Empty;
    string strCache_Pending = string.Empty, strCache_Approved = string.Empty, strCache_Rejected = string.Empty;
    BIS_MemberRegistrationDetails objCommon_Member = new BIS_MemberRegistrationDetails();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    //MIZORAM - END

    //MemberBAL objMemberBAL = new MemberBAL();
    //SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    //ZoneBAL objZoneBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region PRIVATE METHODS
    private void SMSReminderCache()
    {
        Payer_MembdemographicBO objPmBO = null;
        DataTable SMSDt = null;

        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            //PayerMemberBAL objPmBAL = new PayerMemberBAL();
            objPmBO = new Payer_MembdemographicBO();
            objPmBO.entitycode = entitycode;
            SMSDt = new DataTable();
            //SMSDt = objMemberBAL.SMSReminderCache(entitycode);
            if (SMSDt.Rows.Count > 0)
            {
                DataRow drow = SMSDt.Rows[0];
                string cachekey = "PayerSMSDate_" + entitycode;
                Cache.Insert(cachekey, drow["SMSDATE"].ToString(), null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString();
        }
        finally
        {
            if (SMSDt != null) SMSDt.Dispose();
        }
    }
    private bool IsValidDate(string strDate)
    {
        DateTime date;

        if (DateTime.TryParseExact(strDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool ValidateSearch()
    {
        bool result = true;
        try
        {
            string Searchkey = "";// Textsearch.Text.Trim().ToLower();

            if (Searchkey.Length < 4)
            {
                result = false;
                Lblmsg.Text = "Please enter search input of atleast 4 characters.";
            }
            else
            {
                string[] InvalidKeys = { "active", "retail", "corporate", "government", "male", "female" };

                for (int i = 0; i < InvalidKeys.Length; i++)
                {
                    if (Searchkey.Contains(InvalidKeys[i]))
                    {
                        result = false;
                        Lblmsg.Text = "Key '" + InvalidKeys[i] + "' is not allowed. ";
                        break;
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

        return result;
    }
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            //ImageButton BtnHome = (ImageButton)Master.FindControl("ButtonHome");
            //BtnHome.Visible = false;
            //ImageButton btnUserdetails = (ImageButton)Master.FindControl("userdetails1");
            //btnUserdetails.Visible = false;
            //((HtmlControl)Master.FindControl("sidebar")).Visible = false;
            string ent = Session["entitytype"].ToString();
            string usl = Session["userrole"].ToString();
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            else
            {
                if (!IsPostBack)
                {
                    string count = string.Empty; int intLevel = 0;
                    BindAllDropDownDetails();
                    if (Session["userrole"].ToString() == "ISA BIS")
                    {
                        intLevel = 2;
                        li_searchtab4.Visible = false;
                        //Div_GetCase.Visible = true;
                        span_searchtab1.InnerText = "Pending ISA Verification";
                        span_searchtab3.InnerText = "Pending SHA verification";
                        Ddl_ApproverStatus.Items.FindByValue("R").Text = "Recommended for Rejection";
                        BindGrid_MembersDetail("LOAD");
                    }
                    else
                    {
                        intLevel = 3;
                        li_searchtab4.Visible = false;
                        //Div_GetCase.Visible = false;
                        span_searchtab1.InnerText = "Pending SHA Verification";
                        BindGrid_MembersDetail("LOAD");
                    }
                    //Err_Text = new MasterTypeBAL().GetMasterTypeDataSet("ERROR", "HSPRINT");
                    //txtVillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    //txtName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    //txtPincode.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //txtMobile.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //txtURN.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    //string entitycode = Session["entitycode"].ToString();
                    //string smscachekey = "PayerSMSDate_" + entitycode;
                    //string entitytype = Convert.ToString(Session["entitytype"]);
                    lblPendingCount.Text = objModel_Member.FetchPendingcount(intLevel, Session["userrole"].ToString());
                    //BindGrid_Members();
                    PageControls_Decode();
                }


                if (!IsPostBack)
                {



                }
                HideColumnsBasedOnRole();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    private void HideColumnsBasedOnRole()
    {
        if (Session["userrole"].ToString() == "ISA BIS")
        {
            Grd_ApprovedEnrollment.Columns[11].Visible = false;
            Grd_ApprovedEnrollment.Columns[12].Visible = false;

            Grd_RejectedEnrollment.Columns[11].Visible = false;
            Grd_RejectedEnrollment.Columns[12].Visible = false;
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
    //        objinput.Add(new InputData { Category = "BIS_BENEFICIARY" });
    //        //objinput.Add(new InputData { Category = "BANK" });
    //        objinput.Add(new InputData { Category = "BIS_SOURCETYPE" });
    //        objinput.Add(new InputData { Category = "FAMILY_TYPE" });
    //        objinput.Add(new InputData { Category = "BIS_DISTRICT" });
    //        objinput.Add(new InputData { Category = "BIS_BLOCK" });
    //        objinput.Add(new InputData { Category = "BIS_VILLAGE" });
    //        objinput.Add(new InputData { Category = "GENDER" });
    //        objinput.Add(new InputData { Category = "RELATION_TYPE" });
    //        objinput.Add(new InputData { Category = "BIS_SEARCHBY" });


    //        string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
    //        List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
    //        // Bind Category DropDownList
    //        //Ddl_Category.DataSource = objTwoFields.Where(c => c.Type == "BIS_BENEFICIARY").ToList();
    //        //Ddl_Category.DataTextField = "Text";
    //        //Ddl_Category.DataValueField = "Value";
    //        //Ddl_Category.DataBind();
    //        //Ddl_Category.Items.Insert(0, new ListItem("Select", ""));
    //        //Ddl_Category.SelectedValue = "";
    //        Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY").ToList();
    //        Ddl_VCategory.DataTextField = "Text";
    //        Ddl_VCategory.DataValueField = "Value";
    //        Ddl_VCategory.DataBind();
    //        Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
    //        Ddl_VCategory.SelectedValue = "";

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
    //                ViewState["BIS_DISTRICT"] = filteredDataTable;
    //            }
    //            else
    //            {
    //                DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //                DdlDistrict.DataTextField = "Text";
    //                DdlDistrict.DataValueField = "Value";
    //                DdlDistrict.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList();
    //            DdlDistrict.DataTextField = "Text";
    //            DdlDistrict.DataValueField = "Value";
    //            DdlDistrict.DataBind();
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
    //                var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
    //                                   where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                //DdlBlock.DataSource = filteredDataTable;
    //                //DdlBlock.DataTextField = "blockNameEnglish";
    //                //DdlBlock.DataValueField = "blockCode";
    //                //DdlBlock.DataBind();
    //                //DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
    //                //DdlBlock.SelectedValue = "0";

    //                DdlBlock.DataSource = filteredDataTable;
    //                DdlBlock.DataTextField = "blockNameEnglish";
    //                DdlBlock.DataValueField = "blockCode";
    //                DdlBlock.DataBind();
    //                DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
    //                DdlBlock.SelectedValue = "0";
    //                ViewState["BIS_BLOCKS"] = filteredDataTable;
    //            }
    //            else
    //            {
    //                //DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                //DdlBlock.DataTextField = "Text";
    //                //DdlBlock.DataValueField = "Value";
    //                //DdlBlock.DataBind();
    //                DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                DdlBlock.DataTextField = "Text";
    //                DdlBlock.DataValueField = "Value";
    //                DdlBlock.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            //dd.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            //DdlBlock.DataTextField = "Text";
    //            //DdlBlock.DataValueField = "Value";
    //            //DdlBlock.DataBind();
    //            DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            DdlBlock.DataTextField = "Text";
    //            DdlBlock.DataValueField = "Value";
    //            DdlBlock.DataBind();
    //        }
    //        // Bind Village DropDownList
    //        try
    //        {
    //            DataTable Dt_LGD_Villages = new DataTable();
    //            objModel_Common.Common_FetchAllVillages(15, out Dt_LGD_Villages);
    //            if (Dt_LGD_Villages != null && Dt_LGD_Villages.Rows.Count > 0)
    //            {
    //                var filteredRows = from row in Dt_LGD_Villages.AsEnumerable()
    //                                   where row.IsNull("isactive") == false && row.Field<string>("isactive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                //ddlVillage.DataSource = filteredDataTable;
    //                //ddlVillage.DataTextField = "villageNameEnglish";
    //                //ddlVillage.DataValueField = "villageCode";
    //                //ddlVillage.DataBind();
    //                //ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
    //                //ddlVillage.SelectedValue = "0";

    //                //ddlVillage.DataSource = filteredDataTable;
    //                //ddlVillage.DataTextField = "villageNameEnglish";
    //                //ddlVillage.DataValueField = "villageCode";
    //                //ddlVillage.DataBind();
    //                //ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
    //                //ddlVillage.SelectedValue = "0";
    //                ViewState["BIS_VILLAGES"] = filteredDataTable;
    //            }
    //            else
    //            {
    //                //ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //                //ddlVillage.DataTextField = "Text";
    //                //ddlVillage.DataValueField = "Value";
    //                //ddlVillage.DataBind();
    //                //ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //                //ddlVillage.DataTextField = "Text";
    //                //ddlVillage.DataValueField = "Value";
    //                //ddlVillage.DataBind();
    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            //ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //            //ddlVillage.DataTextField = "Text";
    //            //ddlVillage.DataValueField = "Value";
    //            //ddlVillage.DataBind();
    //            //ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList();
    //            //ddlVillage.DataTextField = "Text";
    //            //ddlVillage.DataValueField = "Value";
    //            //ddlVillage.DataBind();
    //        }

    //        // Bind Gender DropDownList
    //        //ddlGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
    //        //ddlGender.DataTextField = "Text";
    //        //ddlGender.DataValueField = "Value";
    //        //ddlGender.DataBind();
    //        Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
    //        Ddl_Gender.DataTextField = "Text";
    //        Ddl_Gender.DataValueField = "Value";
    //        Ddl_Gender.DataBind();
    //        //Ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
    //        //Ddl_vGender.DataTextField = "Text";
    //        //Ddl_vGender.DataValueField = "Value";
    //        //Ddl_vGender.DataBind();

    //        // Bind Relation DropDownList
    //        Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
    //        Ddl_Relation.DataTextField = "Text";
    //        Ddl_Relation.DataValueField = "Value";
    //        Ddl_Relation.DataBind();



    //    }
    //    catch (Exception Ex)
    //    {

    //    }
    //}
    //private void BindAllDropDownDetails()
    //{
    //    try
    //    {
    //        List<InputData> objinput = new List<InputData>();
    //        objinput.Add(new InputData { Category = "BIS_DISTRICT" });
    //        objinput.Add(new InputData { Category = "BIS_BLOCK" });
    //        objinput.Add(new InputData { Category = "BIS_VILLAGE" });
    //        objinput.Add(new InputData { Category = "GENDER" });
    //        objinput.Add(new InputData { Category = "RELATION" });
    //        objinput.Add(new InputData { Category = "BIS_RATIONCARDTYPE" });
    //        string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
    //        List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);

    //        // Bind District DropDownList
    //        ddlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList(); ;
    //        ddlDistrict.DataTextField = "Text";
    //        ddlDistrict.DataValueField = "Value";
    //        ddlDistrict.DataBind();
    //        DdlDistrict.DataSource = objTwoFields.Where(c => c.Type == "BIS_DISTRICT").ToList(); ;
    //        DdlDistrict.DataTextField = "Text";
    //        DdlDistrict.DataValueField = "Value";
    //        DdlDistrict.DataBind();

    //        // Bind Block/Taluk DropDownList
    //        ddlTaluk.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList(); ;
    //        ddlTaluk.DataTextField = "Text";
    //        ddlTaluk.DataValueField = "Value";
    //        ddlTaluk.DataBind();
    //        DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList(); ;
    //        DdlBlock.DataTextField = "Text";
    //        DdlBlock.DataValueField = "Value";
    //        DdlBlock.DataBind();

    //        // Bind Village DropDownList
    //        ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList(); ;
    //        ddlVillage.DataTextField = "Text";
    //        ddlVillage.DataValueField = "Value";
    //        ddlVillage.DataBind();
    //        ddlVillage.DataSource = objTwoFields.Where(c => c.Type == "BIS_VILLAGE").ToList(); ;
    //        ddlVillage.DataTextField = "Text";
    //        ddlVillage.DataValueField = "Value";
    //        ddlVillage.DataBind();
    //        //BIND ALL THE RATION CARD TYPE
    //        Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "BIS_RATIONCARDTYPE").ToList();
    //        Ddl_RationCardType.DataTextField = "Text";
    //        Ddl_RationCardType.DataValueField = "Value";
    //        Ddl_RationCardType.DataBind();

    //        // Bind Gender DropDownList
    //        ddlGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
    //        ddlGender.DataTextField = "Text";
    //        ddlGender.DataValueField = "Value";
    //        ddlGender.DataBind();
    //        Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
    //        Ddl_Gender.DataTextField = "Text";
    //        Ddl_Gender.DataValueField = "Value";
    //        Ddl_Gender.DataBind();
    //        // Bind Relation DropDownList
    //        Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION").ToList();
    //        Ddl_Relation.DataTextField = "Text";
    //        Ddl_Relation.DataValueField = "Value";
    //        Ddl_Relation.DataBind();
    //        //BIND ALL BLOCKS
    //        try
    //        {
    //            DataTable Dt_LGD_Blocks = new DataTable();
    //            objModel_Common.Common_FetchAllBlocks(15, out Dt_LGD_Blocks);
    //            if (Dt_LGD_Blocks != null && Dt_LGD_Blocks.Rows.Count > 0)
    //            {
    //                var filteredRows = from row in Dt_LGD_Blocks.AsEnumerable()
    //                                   where row.IsNull("isActive") == false && row.Field<string>("isActive") == "True"
    //                                   select row;
    //                DataTable filteredDataTable = filteredRows.CopyToDataTable();
    //                DdlBlock.DataSource = filteredDataTable;
    //                DdlBlock.DataTextField = "blockNameEnglish";
    //                DdlBlock.DataValueField = "blockCode";
    //                DdlBlock.DataBind();
    //                DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
    //                DdlBlock.SelectedValue = "0";

    //                ViewState["BIS_BLOCKS"] = filteredDataTable;
    //            }
    //            else
    //            {
    //                DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //                DdlBlock.DataTextField = "Text";
    //                DdlBlock.DataValueField = "Value";
    //                DdlBlock.DataBind();

    //            }
    //        }
    //        catch (Exception Ex)
    //        {
    //            DdlBlock.DataSource = objTwoFields.Where(c => c.Type == "BIS_BLOCK").ToList();
    //            DdlBlock.DataTextField = "Text";
    //            DdlBlock.DataValueField = "Value";
    //            DdlBlock.DataBind();

    //        }


    //    }
    //    catch (Exception Ex)
    //    {

    //    }
    //}
    protected void CheckBox_Load(object sender, EventArgs e)
    {
        try
        {
            ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }
    protected void BtnSMS_Click(object sender, EventArgs e)
    {

        String entitycode = Convert.ToString(Session["entitycode"]);
        DataTable MobDt = null;// objMemberBAL.selectMemberSMS(entitycode);
        CultureInfo culture = null;
        string sql = "";

        try
        {
            //objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            culture = new CultureInfo("ru-RU");
            DateTime fromdate = DateTime.Now.AddDays(-30);
            DateTime todate = DateTime.Now.AddDays(15);

            string duedate;
            int paidcount = 0;

            string tomob = "";
            string smssender = "iInsurance";
            string smsmsg = "";

            foreach (DataRow mobrow in MobDt.Rows)
            {
                duedate = mobrow["NEXTDUEDATE"].ToString();

                if (duedate.Trim().Length == 10)
                {
                    if ((DateTime.Compare(Convert.ToDateTime(duedate.Trim(), culture), fromdate) >= 0) && (DateTime.Compare(Convert.ToDateTime(duedate.Trim(), culture), todate) <= 0))
                    {
                        Lblmsg.Text = Lblmsg.Text + duedate;
                        tomob = mobrow["MEMB_MOB"].ToString().Trim();

                        if (tomob.Length > 9)
                        {
                            smsmsg = "Your Premium of Amt." + mobrow["POLICYPREMIUM"].ToString() + " for Policy No. " + mobrow["POLICYNO"].ToString() + " is due on " + duedate + ". Please Pay before due date to avoid policy expiration";
                            //objSMSEmailFooterMsgBAL.SMSGen(tomob, smsmsg, smssender);
                            Thread.Sleep(100);
                        }
                        break;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
        finally
        {
            culture = null;

        }

        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            //objMemberBAL.selectMemberSMSReader(entitycode);

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
        finally
        {
            //SMSReminderCache();
            Lblmsg.Text = "SMS Reminder has been Sent.";
            //objSMSEmailFooterMsgBAL = null;
        }
    }
    protected void GridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView grid = sender as GridView;
        if (grid != null)
        {
            grid.PageIndex = e.NewPageIndex;

            // Get Data from ViewState
            DataTable dt = null;
            if (grid.ID == "Grd_PendingEnrollment" && ViewState["PendingData"] != null)
                dt = (DataTable)ViewState["PendingData"];
            else if (grid.ID == "Grd_ApprovedEnrollment" && ViewState["ApprovedData"] != null)
                dt = (DataTable)ViewState["ApprovedData"];
            else if (grid.ID == "Grd_RejectedEnrollment" && ViewState["RejectedData"] != null)
                dt = (DataTable)ViewState["RejectedData"];

            // Bind from ViewState if available
            if (dt != null)
            {
                grid.DataSource = dt;
                grid.DataBind();
            }
        }
    }

    protected void BindGrid_MembersDetail(string strType)
    {

        string strResponse = string.Empty;

        DataTable Dt_Pending = new DataTable();
        DataTable Dt_Approved = new DataTable();
        DataTable Dt_Rejected = new DataTable();
        DataSet Ds_Member = new DataSet();

        try
        {
            // Determine User Role
            int intLevel = 0;
            if (Session["userrole"].ToString() == "ISA BIS")
            {
                intLevel = 2;
                Div_ISA_Details.Visible = false;
            }
            else if (Session["userrole"].ToString() == "SHA BIS")
            {
                intLevel = 3;
            }
            if (strType.ToUpper() == "ASSIGN")
            {
                strResponse = objModel_Member.BIS_AssignCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "A", out Ds_Member);

            }
            else if (strType.ToUpper() == "LOAD")
            {
                strResponse = objModel_Member.BIS_BeneficiaryTransaction(Session["userid"].ToString(), "", "", "", "", 0, "", 0, 0, 0, "", intLevel, "L", Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(), out Ds_Member);
            }
            else if (strType.ToUpper() == "SEARCH")
            {
                strResponse = objModel_Member.BIS_BeneficiaryTransaction(Session["userid"].ToString(), "", "", "", "", 0, "", 0, 0, 0, "", intLevel, "S", Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(), out Ds_Member);
            }
            //else
            //{
            //    strResponse = objModel_Member.BIS_AllocatedCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out Ds_Member);
            //}

            if (Ds_Member != null && Ds_Member.Tables.Count > 0)
            {
                Dt_Pending = Ds_Member.Tables[0];
                Dt_Rejected = Ds_Member.Tables.Count > 1 ? Ds_Member.Tables[1] : null;
                Dt_Approved = Ds_Member.Tables.Count > 2 ? Ds_Member.Tables[2] : null;
                // Store in ViewState
                ViewState["PendingData"] = Dt_Pending;
                ViewState["RejectedData"] = Dt_Rejected;
                ViewState["ApprovedData"] = Dt_Approved;

            }

            // Bind Data to Grids
            BindGridView(Grd_PendingEnrollment, Dt_Pending, span_searchtab1_count);
            BindGridView(Grd_ApprovedEnrollment, Dt_Approved, span_searchtab2_count);
            BindGridView(Grd_RejectedEnrollment, Dt_Rejected, span_searchtab3_count);
            BindGridView(Grd_ISAPendingEnrollment, Dt_Approved, span_searchtab4_count);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (Dt_Pending != null) Dt_Pending.Dispose();
            if (Dt_Approved != null) Dt_Approved.Dispose();
            if (Dt_Rejected != null) Dt_Rejected.Dispose();
            if (Dt_Approved != null) Dt_Approved.Dispose();
        }
        Upl_MemberDetails.Update();
    }
    private void BindGridView(GridView grid, DataTable dt, HtmlGenericControl countSpan)
    {
        if (dt != null && dt.Rows.Count > 0)
        {
            grid.DataSource = dt;
            grid.DataBind();
            countSpan.InnerText = dt.Rows.Count.ToString();
        }
        else
        {
            grid.DataSource = null;
            grid.DataBind();
            countSpan.InnerText = "0";
        }
    }

    //protected void BindGrid_PendingForApprovalMembers(object sender)
    //{
    //    int intLevel = 0;
    //    string strResponse_Pending = string.Empty;

    //    DataTable Dt_Pending = new DataTable();
    //    DataTable Dt_Approved = new DataTable();
    //    DataTable Dt_Rejected = new DataTable();
    //    DataSet dt = new DataSet();
    //    try
    //    {
    //        if (Session["userrole"].ToString() == "ISA BIS")
    //        {
    //            intLevel = 2;
    //            Div_ISA_Details.Visible = false;
    //        }
    //        else
    //        {
    //            intLevel = 3;
    //        }


    //        if (sender is Button)
    //        {
    //            Button btn = (Button)sender;
    //            if (btn.ID == "btngetCase")
    //            {
    //                strResponse_Pending = objModel_Member.BIS_AssignCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out Dt_Pending);
    //                if (Dt_Pending != null)
    //                {
    //                    if (Dt_Pending.Rows.Count > 0)
    //                    {
    //                        Grd_PendingEnrollment.DataSource = Dt_Pending;
    //                        Grd_PendingEnrollment.DataBind();
    //                        span_searchtab1_count.InnerText = Dt_Pending.Rows.Count.ToString();

    //                    }
    //                    else
    //                    {
    //                        Grd_PendingEnrollment.DataSource = null;
    //                        Grd_PendingEnrollment.DataBind();
    //                        span_searchtab1_count.InnerText = "0";
    //                    }

    //                }
    //                else
    //                {
    //                    Grd_PendingEnrollment.DataSource = null;
    //                    Grd_PendingEnrollment.DataBind();
    //                    span_searchtab1_count.InnerText = "0";
    //                }
    //            }
    //            else if (btn.ID == "Btnsearch")
    //            {
    //                strResponse_Pending = objModel_Member.BIS_FetchMembersTransaction(Session["userid"].ToString(),txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), 0, 0, 0, txtPincode.Text.Trim(), intLevel, "P", out dt);
    //            }
    //            else
    //            {
    //                strResponse_Pending = objModel_Member.BIS_AllocatedCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out dt);
    //                //if (dt != null && dt.Tables.Count > 0)
    //                //{
    //                //    Dt_Pending = dt.Tables[0];
    //                //}
    //                //strResponse_Pending = objModel_Member.BIS_FetchMembersTransaction(txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "P", out Dt_Pending);
    //            }
    //        }
    //        else
    //        {
    //            strResponse_Pending = objModel_Member.BIS_AllocatedCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out dt);
    //            if (dt != null && dt.Tables.Count > 0)
    //            {
    //                Dt_Pending = dt.Tables[0];
    //            }
    //            // strResponse_Pending = objModel_Member.BIS_FetchMembersTransaction(txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "P", out Dt_Pending);
    //        }
    //        if (dt != null && dt.Tables.Count > 0)
    //        {
    //            Dt_Pending = dt.Tables.Count > 0 ? dt.Tables[0] : null;
    //            Dt_Approved = dt.Tables.Count > 2 ? dt.Tables[2] : null;
    //            Dt_Rejected = dt.Tables.Count > 1 ? dt.Tables[1] : null;

    //            if (Dt_Pending != null)
    //            {
    //                if (Dt_Pending.Rows.Count > 0)
    //                {
    //                    Grd_PendingEnrollment.DataSource = Dt_Pending;
    //                    Grd_PendingEnrollment.DataBind();
    //                    span_searchtab1_count.InnerText = Dt_Pending.Rows.Count.ToString();

    //                }
    //                else
    //                {
    //                    Grd_PendingEnrollment.DataSource = null;
    //                    Grd_PendingEnrollment.DataBind();
    //                    span_searchtab1_count.InnerText = "0";
    //                }

    //            }
    //            else
    //            {
    //                Grd_PendingEnrollment.DataSource = null;
    //                Grd_PendingEnrollment.DataBind();
    //                span_searchtab1_count.InnerText = "0";
    //            }
    //            if (Dt_Approved != null)
    //            {
    //                if (Dt_Approved.Rows.Count > 0)
    //                {
    //                    Grd_ApprovedEnrollment.DataSource = Dt_Approved;
    //                    Grd_ApprovedEnrollment.DataBind();
    //                    span_searchtab2_count.InnerText = Dt_Approved.Rows.Count.ToString();
    //                }
    //                else
    //                {
    //                    Grd_ApprovedEnrollment.DataSource = null;
    //                    Grd_ApprovedEnrollment.DataBind();
    //                    span_searchtab2_count.InnerText = "0";
    //                }
    //            }
    //            else
    //            {
    //                Grd_ApprovedEnrollment.DataSource = null;
    //                Grd_ApprovedEnrollment.DataBind();
    //                span_searchtab2_count.InnerText = "0";
    //            }
    //            if (Dt_Rejected != null)
    //            {
    //                if (Dt_Rejected.Rows.Count > 0)
    //                {
    //                    Grd_RejectedEnrollment.DataSource = Dt_Rejected;
    //                    Grd_RejectedEnrollment.DataBind();
    //                    span_searchtab3_count.InnerText = Dt_Rejected.Rows.Count.ToString();
    //                }
    //                else
    //                {
    //                    Grd_RejectedEnrollment.DataSource = null;
    //                    Grd_RejectedEnrollment.DataBind();
    //                    span_searchtab3_count.InnerText = "0";
    //                }
    //            }
    //            else
    //            {
    //                Grd_RejectedEnrollment.DataSource = null;
    //                Grd_RejectedEnrollment.DataBind();
    //                span_searchtab3_count.InnerText = "0";
    //            }
    //            if (Dt_Approved != null)
    //            {
    //                if (Dt_Approved.Rows.Count > 0)
    //                {
    //                    Grd_ISAPendingEnrollment.DataSource = Dt_Approved;
    //                    Grd_ISAPendingEnrollment.DataBind();
    //                    span_searchtab4_count.InnerText = Dt_Approved.Rows.Count.ToString();
    //                }
    //                else
    //                {
    //                    Grd_ISAPendingEnrollment.DataSource = null;
    //                    Grd_ISAPendingEnrollment.DataBind();
    //                    span_searchtab4_count.InnerText = "0";
    //                }
    //            }
    //            else
    //            {
    //                Grd_ISAPendingEnrollment.DataSource = null;
    //                Grd_ISAPendingEnrollment.DataBind();
    //                span_searchtab4_count.InnerText = "0";
    //            }
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (Dt_Pending != null) Dt_Pending.Dispose();
    //    }
    //    Upl_MemberDetails.Update();
    //}
    //protected void BindGrid_ApprovedMembers(object sender)
    //{
    //    int intLevel = 0;
    //    string strResponse_Approved = string.Empty;
    //    DataTable Dt_Approved = new DataTable();
    //    DataSet dt =  new DataSet();
    //    try
    //    {
    //        if (Session["userrole"].ToString() == "ISA BIS")
    //        {
    //            intLevel = 2;
    //        }
    //        else
    //        {
    //            intLevel = 3;
    //        }
    //        if (sender is Button)
    //        {
    //            Button btn = (Button)sender;
    //            if (btn.ID == "btngetCase")
    //            {
    //                strResponse_Approved = objModel_Member.BIS_AssignCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out dt);
    //            }
    //            else
    //            {
    //                strResponse_Approved = objModel_Member.BIS_FetchMembersTransaction(Session["userid"].ToString(),txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "A", out dt);
    //            }
    //        }
    //        else
    //        {
    //            strResponse_Approved = objModel_Member.BIS_FetchMembersTransaction(Session["userid"].ToString(),txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "A", out dt);

    //        }
    //        Dt_Approved = dt.Tables[2];
    //        if (Dt_Approved != null)
    //        {
    //            if (Dt_Approved.Rows.Count > 0)
    //            {
    //                Grd_ApprovedEnrollment.DataSource = Dt_Approved;
    //                Grd_ApprovedEnrollment.DataBind();
    //                span_searchtab2_count.InnerText = Dt_Approved.Rows.Count.ToString();
    //            }
    //            else
    //            {
    //                Grd_ApprovedEnrollment.DataSource = null;
    //                Grd_ApprovedEnrollment.DataBind();
    //            }
    //        }
    //        else
    //        {
    //            Grd_ApprovedEnrollment.DataSource = null;
    //            Grd_ApprovedEnrollment.DataBind();
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (Dt_Approved != null) Dt_Approved.Dispose();
    //    }
    //}

    //private void BindGrid_RejectedMembers(object sender)
    //{
    //    int intLevel = 0;
    //    string strResponse_Rejected = string.Empty;
    //    DataTable Dt_Rejected = new DataTable();
    //    DataSet dt = new DataSet();
    //    try
    //    {
    //        if (Session["userrole"].ToString() == "ISA BIS")
    //        {
    //            intLevel = 2;
    //        }
    //        else
    //        {
    //            intLevel = 3;
    //        }
    //        if (sender is Button)
    //        {
    //            Button btn = (Button)sender;
    //            if (btn.ID == "btngetCase")
    //            {
    //                strResponse_Rejected = objModel_Member.BIS_AssignCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out Dt_Rejected);
    //            }
    //            else
    //            {
    //                strResponse_Rejected = objModel_Member.BIS_FetchMembersTransaction(Session["userid"].ToString(),txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "R", out dt);
    //            }
    //        }
    //        else
    //        {
    //            strResponse_Rejected = objModel_Member.BIS_FetchMembersTransaction(Session["userid"].ToString(),txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), intLevel, "R", out dt);

    //        }
    //        if (Dt_Rejected != null)
    //        {
    //            if (Dt_Rejected.Rows.Count > 0)
    //            {
    //                Grd_RejectedEnrollment.DataSource = Dt_Rejected;
    //                Grd_RejectedEnrollment.DataBind();
    //                span_searchtab3_count.InnerText = Dt_Rejected.Rows.Count.ToString();
    //            }
    //            else
    //            {
    //                Grd_RejectedEnrollment.DataSource = null;
    //                Grd_RejectedEnrollment.DataBind();
    //            }
    //        }
    //        else
    //        {
    //            Grd_RejectedEnrollment.DataSource = null;
    //            Grd_RejectedEnrollment.DataBind();
    //        }
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (Dt_Rejected != null) Dt_Rejected.Dispose();
    //    }
    //}

    //protected void BindGrid_ISAPendingMembers(object sender)
    //{
    //    string strResponse_Approved = string.Empty;
    //    DataTable Dt_Approved = new DataTable();
    //    try
    //    {
    //        if (sender is Button)
    //        {
    //            Button btn = (Button)sender;
    //            if (btn.ID == "btngetCase")
    //            {
    //                DataSet dt = new DataSet();
    //                strResponse_Approved = objModel_Member.BIS_AssignCase(Session["userid"].ToString(), Session["userrole"].ToString(), 1, "AS", out Dt_Approved);
    //            }
    //            else
    //            {
    //                strResponse_Approved = objModel_Member.BIS_FetchMembersTransaction(txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), 1, "P", out Dt_Approved);
    //            }
    //        }
    //        else
    //        {
    //            strResponse_Approved = objModel_Member.BIS_FetchMembersTransaction(txtEnrollment_ID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), txtName.Text.Trim(), Convert.ToInt32(ddlGender.SelectedValue), txtMobile.Text.Trim(), Convert.ToInt32(ddlDistrict.SelectedValue), Convert.ToInt32(ddlTaluk.SelectedValue), Convert.ToInt32(ddlVillage.SelectedValue), txtPincode.Text.Trim(), 2, "I", out Dt_Approved);

    //        }
    //        if (Dt_Approved != null)
    //        {
    //            if (Dt_Approved.Rows.Count > 0)
    //            {
    //                Grd_ISAPendingEnrollment.DataSource = Dt_Approved;
    //                Grd_ISAPendingEnrollment.DataBind();
    //                span_searchtab4_count.InnerText = Dt_Approved.Rows.Count.ToString();
    //            }
    //            else
    //            {
    //                Grd_ISAPendingEnrollment.DataSource = null;
    //                Grd_ISAPendingEnrollment.DataBind();
    //            }
    //        }
    //        else
    //        {
    //            Grd_ISAPendingEnrollment.DataSource = null;
    //            Grd_ISAPendingEnrollment.DataBind();
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    finally
    //    {
    //        if (Dt_Approved != null) Dt_Approved.Dispose();
    //    }
    //}
    #endregion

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
    //private bool FinalValidation()
    //{
    //    if (!(txtEnrollment_ID.Text.Trim().Length > 0 || txtURN.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtName.Text.Trim().Length > 0 || ddlGender.SelectedIndex > 0 || txtMobile.Text.Trim().Length > 0 || ddlDistrict.SelectedIndex > 0 || ddlVillage.SelectedIndex > 0 || ddlTaluk.SelectedIndex > 0 || txtPincode.Text.Trim().Length > 0))
    //    {
    //        Lblmsg.Text = "For the search, please enter at least one value.";
    //        return false;
    //    }

    //    //if (txtURN.Text.Trim().Length > 0 && txtURN.Text.Trim().Length != 22)
    //    //{
    //    //    Lblmsg.Text = "URN should be 22 digit";
    //    //    return false;
    //    //}

    //    //if (txtURN.Text.Trim().Length == 22 && IsNumeric(txtURN.Text.Trim()) == false)
    //    //{
    //    //    Lblmsg.Text = "URN should be Integer";
    //    //    return false;
    //    //}

    //    if (txtMobile.Text.Trim().Length > 0 && txtMobile.Text.Trim().Length != 10)
    //    {
    //        Lblmsg.Text = "Mobile No should be 10 digit";
    //        return false;
    //    }

    //    if (txtMobile.Text.Trim().Length == 10 && IsNumeric(txtMobile.Text.Trim()) == false)
    //    {
    //        Lblmsg.Text = "Mobile No should be Integer";
    //        return false;
    //    }

    //    if (txtPincode.Text.Trim().Length > 0 && txtPincode.Text.Trim().Length != 6)
    //    {
    //        Lblmsg.Text = "Pincode should be 6 digit";
    //        return false;
    //    }

    //    if (txtPincode.Text.Trim().Length == 6 && IsNumeric(txtPincode.Text.Trim()) == false)
    //    {
    //        Lblmsg.Text = "Pincode should be Integer";
    //        return false;
    //    }


    //    return true;
    //}
    //protected void Btnsearch_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        if (FinalValidation())
    //        {
    //            BindGrid_PendingForApprovalMembers(sender);
    //            //BindGrid_ApprovedMembers(sender);
    //            //BindGrid_RejectedMembers(sender);
    //            //BindGrid_ISAPendingMembers(sender);
    //            Div_MemberDetails.Visible = true;
    //            Upl_PendingEnrollment.Update();
    //            Upl_ISAEnrollment.Update();
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
    //    }
    //}
    protected void ddlDistrict_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string entitycode = Convert.ToString(Session["entitycode"]);
            //string DistrictCode = ddlDistrict.SelectedItem.Value;
            //FillTaluk(entitycode, DistrictCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }
    protected void GridMember_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                // Only process DataRows
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    // Retrieve the value of 'show_action' for the current row
                    var showAction = DataBinder.Eval(e.Row.DataItem, "show_action");

                    int showActionValue;

                    // Find the column index dynamically
                    int actionColumnIndex = GetColumnIndexByHeaderText(Grd_PendingEnrollment, "Action");

                    // Check if showAction can be parsed to an integer
                    if (showAction != null && int.TryParse(showAction.ToString(), out showActionValue))
                    {
                        // Find the button within the current row's cell
                        Button actionButton = (Button)e.Row.Cells[actionColumnIndex].FindControl("btnAction");

                        if (actionButton != null) // Ensure the button exists before trying to change visibility
                        {
                            if (showActionValue == 0)
                            {
                                e.Row.Cells[actionColumnIndex].Visible = false;
                                Grd_PendingEnrollment.Columns[actionColumnIndex].Visible = false;
                            }
                            else if (showActionValue == 1)
                            {
                                e.Row.Cells[actionColumnIndex].Visible = true;
                                Grd_PendingEnrollment.Columns[actionColumnIndex].Visible = true;
                            }
                        }
                    }
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound -> " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                Lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("GridMember_RowDataBound -> " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
    }
    private int GetColumnIndexByHeaderText(GridView grid, string headerText)
    {
        foreach (DataControlField column in grid.Columns)
        {
            if (column.HeaderText == headerText)
            {
                return grid.Columns.IndexOf(column);
            }
        }
        return -1; // Return -1 if not found
    }


    protected void GridMember_DataBound(object sender, EventArgs e)
    {
        if (Grd_PendingEnrollment.Rows.Count > 0)
        {
            btngetCase.Enabled = false;
        }
        else
        {
            btngetCase.Enabled = true;
        }
    }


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
                    if (ctrl.ID != "txtURN")
                    {
                        ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                    }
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
    protected void ddlTaluk_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //string entitycode = Session["entitycode"].ToString();
            //string DistrictCode = ddlDistrict.SelectedItem.Value;
            //string talukCode = ddlTaluk.SelectedItem.Value;
            //FillVillage(entitycode, DistrictCode, talukCode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }
    //protected void btnDataCollection_Click(object sender, EventArgs e)
    //{
    //    string tpacode = Session["entitycode"].ToString();
    //    string policyno = !String.IsNullOrEmpty(txtURN.Text.Trim()) ? txtURN.Text.Trim() : string.Empty;
    //    string rationcardno = !String.IsNullOrEmpty(txtRationCard.Text.Trim()) ? txtRationCard.Text.Trim() : string.Empty;

    //    string memberName = !String.IsNullOrEmpty(txtName.Text.Trim()) ? txtName.Text.Trim() : string.Empty;
    //    string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString() : string.Empty;
    //    string mobileNo = !String.IsNullOrEmpty(txtMobile.Text.Trim()) ? txtMobile.Text.Trim() : string.Empty;
    //    string district = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Value.ToString() : string.Empty;
    //    string village = ddlVillage.SelectedIndex > 0 ? ddlVillage.SelectedItem.Value.ToString() : string.Empty;
    //    string taluk = ddlTaluk.SelectedIndex > 0 ? ddlTaluk.SelectedItem.Value.Trim() : string.Empty;
    //    string pincode = !String.IsNullOrEmpty(txtPincode.Text.Trim()) ? txtPincode.Text.Trim() : string.Empty;
    //    string isPrimary = "Y";

    //    string pageUrl = QueryStringModule.Encrypt("DataCollectionPrint.aspx?payerCode=" + tpacode + "&district=" + district + "&taluk=" + taluk + "&village=" + village);

    //    StringBuilder sb = new StringBuilder();
    //    sb.Append("<script type = 'text/javascript'>");
    //    sb.Append("window.open('");
    //    sb.Append(pageUrl);
    //    sb.Append("');");
    //    sb.Append("</script>");

    //    ClientScript.RegisterStartupScript(this.GetType(), "script", sb.ToString());
    //}
    //protected void Grd_PendingEnrollment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    Grd_PendingEnrollment.PageIndex = e.NewPageIndex;
    //    try
    //    {
    //        BindGrid_PendingForApprovalMembers(sender);
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
    //    }
    //    finally
    //    {

    //    }
    //}

    //protected void Grd_ApprovedEnrollment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    Grd_ApprovedEnrollment.PageIndex = e.NewPageIndex;
    //    try
    //    {
    //        //BindGrid_ApprovedMembers(sender);
    //        BindGrid_PendingForApprovalMembers(sender);
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
    //    }
    //    finally
    //    {

    //    }
    //}

    //protected void Grd_RejectedEnrollment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    Grd_RejectedEnrollment.PageIndex = e.NewPageIndex;
    //    try
    //    {
    //        BindGrid_PendingForApprovalMembers(sender);
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
    //    }
    //    finally
    //    {

    //    }
    //}
    //protected void Grd_ISAPendingEnrollment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    Grd_ISAPendingEnrollment.PageIndex = e.NewPageIndex;
    //    try
    //    {
    //        BindGrid_PendingForApprovalMembers(sender);
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
    //    }
    //    finally
    //    {

    //    }
    //}
    protected void Grd_MemberAttachment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            switch (e.CommandName.ToString())
            {
                case "View":
                    {
                        int rowIndex = Convert.ToInt32(e.CommandArgument);

                        if (rowIndex >= 0 && rowIndex < Grd_MemberAttachment.Rows.Count)
                        {
                            {
                                //GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
                                string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                                GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
                                string strFileName = row.Cells[2].Text; ;
                                string path = SaveLocation + strFileName;
                                System.IO.FileInfo file = new System.IO.FileInfo(path);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("openPopup('{0}');", path), true);
                                path = "~/Files/bis_contributory_vclc_912409578015_1_29-01-2025_18_54_22.pdf";
                                string filePath = Context.Server.MapPath(path);
                                if (!File.Exists(filePath))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('File not found.');", true);
                                    return;
                                }

                                // Set the appropriate content type based on the file type
                                string contentType = "application/octet-stream";  // Default content type for unknown files
                                string extension = Path.GetExtension(filePath).ToLower();

                                if (extension == ".pdf")
                                {
                                    contentType = "application/pdf";
                                }
                                else if (extension == ".jpg" || extension == ".jpeg")
                                {
                                    contentType = "image/jpeg";
                                }
                                // Add more content types as needed based on the file extension

                                Context.Response.ContentType = contentType;

                                // Set the Content-Disposition header
                                // 'inline' will display in the browser, 'attachment' will prompt the download
                                Context.Response.AddHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));

                                // Set the Content-Length header
                                Context.Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());

                                // Transmit the file to the client
                                Context.Response.TransmitFile(filePath);

                                // Flush the response so that the file is sent
                                Context.Response.Flush();

                                // Complete the request without further processing
                                HttpContext.Current.ApplicationInstance.CompleteRequest();
                                //if (file.Exists)
                                //{
                                //    string filePath = Context.Server.MapPath(path);
                                //    // Set the appropriate content type
                                //    //Context.Response.ContentType = "application/pdf";  // Use the correct MIME type
                                //    Context.Response.AddHeader("Content-Disposition", "inline; filename=" + System.IO.Path.GetFileName(filePath));
                                //    // Send the file to the client
                                //    Context.Response.TransmitFile(filePath);
                                //    Context.Response.End();
                                //    Response.Clear();
                                //    Response.ContentType = "application/octet-stream";
                                //    Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                                //    Response.AddHeader("Content-Length", file.Length.ToString());
                                //    Response.TransmitFile(file.FullName);
                                //    //Response.End();
                                //    HttpContext.Current.ApplicationInstance.CompleteRequest();
                                //    Response.Clear();
                                //    Response.ContentType = "application/octet-stream"; // For any file type
                                //    Response.AddHeader("Content-Disposition", "attachment; filename=" + strFileName);
                                //    Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());
                                //    Response.TransmitFile(filePath);
                                //    Response.End();
                                //}
                                //else
                                //{
                                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
                                //}
                            }
                        }
                        break;
                    }


            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    //protected void Grd_PendingEnrollment_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    DataTable DtResponse_Aadhaar = new DataTable();
    //    DataTable DtResponse_Enrollment = new DataTable();
    //    try
    //    {
    //        ClearMemberModelControls();
    //        if (e.CommandName == "Click")
    //        {
    //            //LinkButton lbtn_enrollmentId = (LinkButton)e.CommandSource;
    //            int rowIndex = Convert.ToInt32(e.CommandArgument);
    //            string strMemberID = Grd_PendingEnrollment.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
    //            Lbl_Enrollment_Number.Text = strMemberID.Trim();
    //            if (FetchMemberAadhaarDetails(Lbl_Enrollment_Number.Text, "", out DtResponse_Aadhaar))
    //            {
    //                if (DtResponse_Aadhaar.Rows.Count > 0)
    //                {
    //                    Rb_Name_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["MEMBER_NAME"].ToString();
    //                    Lbl_Name_Verification.Text = Rb_Name_Aadhaar.Text;
    //                    Hdn_Name_Verification.Value = Rb_Name_Aadhaar.Text;
    //                    Rb_FatherName_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["FATHERSPOUSE_NAME"].ToString();
    //                    Lbl_FatherName_Verification.Text = Rb_FatherName_Aadhaar.Text;
    //                    Hdn_FatherName_Verification.Value = Rb_FatherName_Aadhaar.Text;
    //                    Hdn_Gender_Aadhaar.Value = DtResponse_Aadhaar.Rows[0]["GENDER"].ToString();
    //                    Rb_Gender_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["GENDER_NAME"].ToString();
    //                    Lbl_Gender_Verification.Text = Rb_Gender_Aadhaar.Text;
    //                    Hdn_Gender_Verification.Value = Hdn_Gender_Aadhaar.Value;
    //                    DateTime memberDob;
    //                    string formattedDOB = "";
    //                    if (DateTime.TryParse(DtResponse_Aadhaar.Rows[0]["DATEOFBIRTH"].ToString(), out memberDob))
    //                    {
    //                        formattedDOB = memberDob.ToString("dd/MM/yyyy");
    //                    }
    //                    if (formattedDOB != "")
    //                    {
    //                        Rb_DOB_Aadhaar.Text = formattedDOB;
    //                    }
    //                    else
    //                    {
    //                        Rb_DOB_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["DATEOFBIRTH"].ToString();
    //                    }
    //                    Lbl_DOB_Verification.Text = Rb_DOB_Aadhaar.Text;
    //                    Hdn_DOB_Verification.Value = Rb_DOB_Aadhaar.Text;
    //                    Rb_Address_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["MEMBER_ADDRESS"].ToString();
    //                    Lbl_Address_Verification.Text = Rb_Address_Aadhaar.Text;
    //                    Hdn_Address_Verification.Value = Rb_Address_Aadhaar.Text;
    //                }
    //            }
    //            if (FetchMemberEnrollmentDetails(Lbl_Enrollment_Number.Text, "", out DtResponse_Enrollment))
    //            {
    //                if (DtResponse_Enrollment.Rows.Count > 0)
    //                {
    //                    Rb_Name_Enroll.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
    //                    Rb_FatherName_Enroll.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
    //                    Hdn_Gender_Enroll.Value = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
    //                    Rb_Gender_Enroll.Text = DtResponse_Enrollment.Rows[0]["GENDER"].ToString();
    //                    DateTime memberDob;
    //                    string formattedDOB = "";
    //                    if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
    //                    {
    //                        formattedDOB = memberDob.ToString("dd/MM/yyyy");
    //                    }
    //                    if (formattedDOB != "")
    //                    {
    //                        Rb_DOB_Enroll.Text = formattedDOB;
    //                    }
    //                    else
    //                    {
    //                        Rb_DOB_Enroll.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
    //                    }
    //                    Rb_Address_Enroll.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
    //                    Lbl_ISAComments.Text = DtResponse_Enrollment.Rows[0]["APPROVER_REMARKS"].ToString();
    //                }
    //            }
    //            //Image Binding
    //            if (Rb_Name_Enroll.Text.Trim() == Rb_Name_Aadhaar.Text.Trim())
    //            {
    //                Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
    //                Chk_Tgl_Name.Enabled = false;
    //                Chk_Tgl_Name.Checked = false;
    //            }
    //            else
    //            {
    //                Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
    //                Chk_Tgl_Name.Enabled = true;
    //                Chk_Tgl_Name.Checked = false;
    //            }
    //            if (Rb_FatherName_Enroll.Text.Trim() == Rb_FatherName_Aadhaar.Text.Trim())
    //            {
    //                Img_Tgl_FatherName.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
    //                Chk_Tgl_FatherName.Enabled = false;
    //                Chk_Tgl_FatherName.Checked = false;
    //            }
    //            else
    //            {
    //                Img_Tgl_FatherName.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
    //                Chk_Tgl_FatherName.Enabled = true;
    //                Chk_Tgl_FatherName.Checked = false;
    //            }
    //            if (Rb_Gender_Enroll.Text.Trim() == Rb_Gender_Aadhaar.Text.Trim())
    //            {
    //                Img_Tgl_Gender.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
    //                Chk_Tgl_Gender.Enabled = false;
    //                Chk_Tgl_Gender.Checked = false;
    //            }
    //            else
    //            {
    //                Img_Tgl_Gender.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
    //                Chk_Tgl_Gender.Enabled = true;
    //                Chk_Tgl_Gender.Checked = false;
    //            }
    //            if (Rb_DOB_Enroll.Text.Trim() == Rb_DOB_Aadhaar.Text.Trim())
    //            {
    //                Img_Tgl_DOB.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
    //                Chk_Tgl_DOB.Enabled = false;
    //                Chk_Tgl_DOB.Checked = false;
    //            }
    //            else
    //            {
    //                Img_Tgl_DOB.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
    //                Chk_Tgl_DOB.Enabled = true;
    //                Chk_Tgl_DOB.Checked = false;
    //            }
    //            if (Rb_Address_Enroll.Text.Trim() == Rb_Address_Aadhaar.Text.Trim())
    //            {
    //                Img_Tgl_Address.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
    //                Chk_Tgl_Address.Enabled = false;
    //                Chk_Tgl_Address.Checked = false;
    //            }
    //            else
    //            {
    //                Img_Tgl_Address.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
    //                Chk_Tgl_Address.Enabled = true;
    //                Chk_Tgl_Address.Checked = false;
    //            }

    //            Lbl_Score.Text = "Match Score : " + Grd_PendingEnrollment.DataKeys[rowIndex].Values["WEIGHTAGE"].ToString() + " %";
    //            Hdn_Score.Value = Grd_PendingEnrollment.DataKeys[rowIndex].Values["WEIGHTAGE"].ToString();
    //            Upl_MemberModel.Update();
    //            Upl_PendingEnrollment.Update();
    //            MPE_EnrollmentDtls.Show();
    //            //string script = "ShowHide_MemberPopup('S');";
    //            //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
    //        }
    //        //else
    //        //{
    //        //    int rowIndex = Convert.ToInt32(e.CommandArgument);
    //        //    string strMemberID = Grd_PendingEnrollment.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
    //        //    BindMemberDetails(strMemberID);
    //        //    FillMemberAttchmentDetails(strMemberID);
    //        //    UpdatePanel2.Update();
    //        //    .MemberBasicDetailsPopExtender.Show();
    //        //}
    //    }
    //    catch (Exception ex)
    //    {
    //        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
    //    }
    //    finally
    //    {

    //    }
    //}

    protected void GridView_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {

            GridView gridView = sender as GridView; // Identify the GridView

            if (gridView != null)
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                switch (e.CommandName.ToString())
                {
                    case "View":
                        {

                            if (rowIndex >= 0 && rowIndex < gridView.Rows.Count)
                            {
                                string strMemberID = null;
                                if (gridView.DataKeys[rowIndex] != null && gridView.DataKeys[rowIndex].Values["MEMBER_ID"] != null)
                                {
                                    strMemberID = gridView.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                                }

                                if (!string.IsNullOrEmpty(strMemberID))
                                {
                                    BindMemberDetails(strMemberID);
                                    FillMemberAttchmentDetails(strMemberID);
                                    UpdatePanel2.Update();
                                    MemberBasicDetailsPopExtender.Show();
                                }
                            }
                            break;
                        }
                    case "Download":
                        {
                            if (rowIndex >= 0 && rowIndex < gridView.Rows.Count)
                            {
                                string filePath = gridView.DataKeys[rowIndex].Values["Filepath"].ToString();
                                // filePath = @"D:\pdftest\test.pdf"; // Your file path (replace with dynamic value)

                                if (!string.IsNullOrWhiteSpace(filePath))
                                {
                                    // Encode the file path
                                    string fileUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(filePath));

                                    // Open the PDF in a new tab using window.open, and ensure it doesn't affect the popup
                                    string script = "window.open('" + fileUrl + "', '_blank');";
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenFileInNewTab", script, true);

                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "FileNotFound",
                                        "alert('File not found!');", true);
                                }
                            }
                            MemberBasicDetailsPopExtender.Show();
                            break;
                        }
                    case "Click":
                        {
                            DataTable DtResponse_Aadhaar = new DataTable();
                            DataTable DtResponse_Enrollment = new DataTable();
                            //bool chkAddress = false; bool chkDOB = false;
                            //bool chkFatherName = false; bool chkGender = false; bool chkName = false;
                            ClearMemberModelControls();
                            string strMemberID = gridView.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                            Lbl_Member_Reg_No.Text = strMemberID.Trim();
                            if (FetchMemberAadhaarDetails(Lbl_Member_Reg_No.Text, "", out DtResponse_Aadhaar))
                            {
                                if (DtResponse_Aadhaar.Rows.Count > 0)
                                {
                                    Rb_Name_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["MEMBER_NAME"].ToString();
                                    Lbl_Name_Verification.Text = Rb_Name_Aadhaar.Text;
                                    Hdn_Name_Verification.Value = Rb_Name_Aadhaar.Text;
                                    Rb_FatherName_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["FATHERSPOUSE_NAME"].ToString();
                                    Lbl_FatherName_Verification.Text = Rb_FatherName_Aadhaar.Text;
                                    Hdn_FatherName_Verification.Value = Rb_FatherName_Aadhaar.Text;
                                    Hdn_Gender_Aadhaar.Value = DtResponse_Aadhaar.Rows[0]["GENDER"].ToString();
                                    Rb_Gender_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["GENDER_NAME"].ToString();
                                    Lbl_Gender_Verification.Text = Rb_Gender_Aadhaar.Text;
                                    Hdn_Gender_Verification.Value = Hdn_Gender_Aadhaar.Value;
                                    DateTime memberDob;
                                    string formattedDOB = "";
                                    if (DateTime.TryParse(DtResponse_Aadhaar.Rows[0]["DATEOFBIRTH"].ToString(), out memberDob))
                                    {
                                        formattedDOB = memberDob.ToString("dd/MM/yyyy");
                                    }
                                    if (formattedDOB != "")
                                    {
                                        Rb_DOB_Aadhaar.Text = formattedDOB;
                                    }
                                    else
                                    {
                                        Rb_DOB_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["DATEOFBIRTH"].ToString();
                                    }
                                    Lbl_DOB_Verification.Text = Rb_DOB_Aadhaar.Text;
                                    Hdn_DOB_Verification.Value = Rb_DOB_Aadhaar.Text;
                                    Rb_Address_Aadhaar.Text = DtResponse_Aadhaar.Rows[0]["MEMBER_ADDRESS"].ToString();
                                    Lbl_Address_Verification.Text = Rb_Address_Aadhaar.Text;
                                    Hdn_Address_Verification.Value = Rb_Address_Aadhaar.Text;

                                    string base64String = DtResponse_Aadhaar.Rows[0]["Photo"].ToString();
                                    byte[] photo = Convert.FromBase64String(base64String);
                                    if (photo != null && photo.Length > 0)
                                    {
                                        //Image img = (Image)e.Row.FindControl("imgPhoto");
                                        string base64 = Convert.ToBase64String(photo);
                                        imgPhoto_Aadhaar.ImageUrl = "data:image/png;base64," + base64;
                                        imgPhoto_Verification.ImageUrl = "data:image/png;base64," + base64;
                                    }
                                }
                            }
                            if (FetchMemberEnrollmentDetails(Lbl_Member_Reg_No.Text, "", out DtResponse_Enrollment))
                            {
                                if (DtResponse_Enrollment.Rows.Count > 0)
                                {
                                    Rb_Name_Enroll.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
                                    Rb_FatherName_Enroll.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
                                    Hdn_Gender_Enroll.Value = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
                                    Rb_Gender_Enroll.Text = DtResponse_Enrollment.Rows[0]["GENDER"].ToString();
                                    DateTime memberDob;
                                    string formattedDOB = "";
                                    if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
                                    {
                                        formattedDOB = memberDob.ToString("dd/MM/yyyy");
                                    }
                                    if (formattedDOB != "")
                                    {
                                        Rb_DOB_Enroll.Text = formattedDOB;
                                    }
                                    else
                                    {
                                        Rb_DOB_Enroll.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
                                    }
                                    Rb_Address_Enroll.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
                                    Lbl_ISAComments.Text = DtResponse_Enrollment.Rows[0]["APPROVER_REMARKS"].ToString();

                                    string base64String = DtResponse_Enrollment.Rows[0]["Photo"].ToString();
                                    byte[] photo = Convert.FromBase64String(base64String);
                                    if (photo != null && photo.Length > 0)
                                    {
                                        //Image img = (Image)e.Row.FindControl("imgPhoto");
                                        string base64 = Convert.ToBase64String(photo);
                                        imgPhoto_Enrollment.ImageUrl = "data:image/png;base64," + base64;
                                    }
                                    // Fetch values from the DataTable as you already did
                                    // Fetch values from the DataTable
                                    // Fetch values from the DataTable
                                    //bool chkAddress = false;

                                    //if (DtResponse_Enrollment.Rows[0]["ISA_CHKADDRESS"] != DBNull.Value)
                                    //{
                                    //    chkAddress = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKADDRESS"]);
                                    //}
                                    //else
                                    //{
                                    //    // Handle the case where the value is DBNull (optional)
                                    //    chkAddress = false; // or you can set it to a default value
                                    //}
                                    ////chkAddress = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKADDRESS"]);
                                    ////bool chkAddress = false;

                                    //if (DtResponse_Enrollment.Rows[0]["ISA_CHKDOB"] != DBNull.Value)
                                    //{
                                    //    chkDOB = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKDOB"]);
                                    //}
                                    //else
                                    //{
                                    //    // Handle the case where the value is DBNull (optional)
                                    //    chkDOB = false; // or you can set it to a default value
                                    //}
                                    //// chkDOB = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKDOB"]);
                                    //if (DtResponse_Enrollment.Rows[0]["ISA_CHKFNAME"] != DBNull.Value)
                                    //{
                                    //    chkFatherName = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKFNAME"]);
                                    //}
                                    //else
                                    //{
                                    //    // Handle the case where the value is DBNull (optional)
                                    //    chkFatherName = false; // or you can set it to a default value
                                    //}
                                    ////chkFatherName = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKFNAME"]);
                                    //if (DtResponse_Enrollment.Rows[0]["ISA_CHKGENDER"] != DBNull.Value)
                                    //{
                                    //    chkGender = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKGENDER"]);
                                    //}
                                    //else
                                    //{
                                    //    // Handle the case where the value is DBNull (optional)
                                    //    chkGender = false; // or you can set it to a default value
                                    //}
                                    //// chkGender = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKGENDER"]);
                                    //if (DtResponse_Enrollment.Rows[0]["ISA_CHKNAME"] != DBNull.Value)
                                    //{
                                    //    chkName = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKNAME"]);
                                    //}
                                    //else
                                    //{
                                    //    // Handle the case where the value is DBNull (optional)
                                    //    chkName = false; // or you can set it to a default value
                                    //}
                                    //chkName = Convert.ToBoolean(DtResponse_Enrollment.Rows[0]["ISA_CHKNAME"]);
                                    //if (chkName)
                                    //{
                                    //    Chk_Tgl_Name.Checked = true;
                                    //    Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                    //    //Chk_Tgl_Name.Enabled = false;
                                    //    //Chk_Tgl_Name.Checked = false;
                                    //}
                                    //else
                                    //{
                                    //    Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                    //    Chk_Tgl_Name.Enabled = true;
                                    //    Chk_Tgl_Name.Checked = false;
                                    //}


                                    //Page.ClientScript.RegisterStartupScript(this.GetType(), "callEnrollmentToggleChanged", script, true);
                                }
                            }
                            ////Image Binding
                            if (Rb_Name_Enroll.Text.Trim() == Rb_Name_Aadhaar.Text.Trim())
                            {
                                Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                Chk_Tgl_Name.Enabled = false;
                                Chk_Tgl_Name.Checked = false;
                            }
                            //else if (chkName)
                            //{
                            //    Chk_Tgl_Name.Checked = true;
                            //    //Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                            //}
                            else
                            {
                                Img_Tgl_Name.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                Chk_Tgl_Name.Enabled = true;
                                Chk_Tgl_Name.Checked = false;
                            }
                            if (Rb_FatherName_Enroll.Text.Trim() == Rb_FatherName_Aadhaar.Text.Trim())
                            {
                                Img_Tgl_FatherName.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                Chk_Tgl_FatherName.Enabled = false;
                                Chk_Tgl_FatherName.Checked = false;
                            }
                            //else if (chkFatherName)
                            //{
                            //    Chk_Tgl_FatherName.Checked = true;
                            //    //Img_Tgl_FatherName.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                            //}
                            else
                            {
                                Img_Tgl_FatherName.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                Chk_Tgl_FatherName.Enabled = true;
                                Chk_Tgl_FatherName.Checked = false;
                            }
                            if (Rb_Gender_Enroll.Text.Trim() == Rb_Gender_Aadhaar.Text.Trim())
                            {
                                Img_Tgl_Gender.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                Chk_Tgl_Gender.Enabled = false;
                                Chk_Tgl_Gender.Checked = false;
                            }
                            //else if (chkGender)
                            //{
                            //    Chk_Tgl_Gender.Checked = true;
                            //    // Img_Tgl_Gender.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                            //}
                            else
                            {
                                Img_Tgl_Gender.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                Chk_Tgl_Gender.Enabled = true;
                                Chk_Tgl_Gender.Checked = false;
                            }
                            if (Rb_DOB_Enroll.Text.Trim() == Rb_DOB_Aadhaar.Text.Trim())
                            {
                                Img_Tgl_DOB.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                Chk_Tgl_DOB.Enabled = false;
                                Chk_Tgl_DOB.Checked = false;
                            }
                            //else if (chkDOB)
                            //{
                            //    Chk_Tgl_DOB.Checked = true;
                            //    // Img_Tgl_DOB.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                            //}
                            else
                            {
                                Img_Tgl_DOB.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                Chk_Tgl_DOB.Enabled = true;
                                Chk_Tgl_DOB.Checked = false;
                            }
                            if (Rb_Address_Enroll.Text.Trim() == Rb_Address_Aadhaar.Text.Trim())
                            {
                                Img_Tgl_Address.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                                Chk_Tgl_Address.Enabled = false;
                                Chk_Tgl_Address.Checked = false;
                            }
                            //else if (chkAddress)
                            //{
                            //    Chk_Tgl_Address.Checked = true;
                            //    // Img_Tgl_Address.ImageUrl = "~/images/ICONS/Icon_Green_Tick.svg";
                            //}
                            else
                            {
                                Img_Tgl_Address.ImageUrl = "~/images/ICONS/Icon_Red_Tick.svg";
                                Chk_Tgl_Address.Enabled = true;
                                Chk_Tgl_Address.Checked = false;
                            }

                            Lbl_Score.Text = "Match Score : " + gridView.DataKeys[rowIndex].Values["WEIGHTAGE"].ToString() + " %";
                            Hdn_Score.Value = gridView.DataKeys[rowIndex].Values["WEIGHTAGE"].ToString();
                            Upl_MemberModel.Update();
                            Upl_PendingEnrollment.Update();
                            MPE_EnrollmentDtls.Show();

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "CallMyFunction", "EnrollmentToggleChanged();", true);

                            break;
                        }


                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    private void DownloadFile(string filePath)
    {
        FileInfo file = new FileInfo(filePath);

        if (file.Exists)
        {
            Response.Clear();
            Response.ContentType = "application/pdf"; // Set correct MIME type for PDFs
            Response.AddHeader("Content-Disposition", string.Format("inline; filename=\"{0}\"", file.Name)); // Use 'inline' for displaying in a new tab
            Response.WriteFile(file.FullName);
            Response.Flush();
            Response.End();
        }
    }




    protected void ClearMemberModelControls()
    {
        Ddl_ApproverStatus.SelectedValue = "";
        Txt_ApproverComments.Text = "";
        Lbl_Name_Verification.Text = "";
        Lbl_FatherName_Verification.Text = "";
        Lbl_Gender_Verification.Text = "";
        Lbl_DOB_Verification.Text = "";
        Lbl_Address_Verification.Text = "";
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
                    Div_Attachment_PopUp.Visible = true;
                    Grd_MemberAttachment.Visible = true;
                    Grd_MemberAttachment.DataSource = MembDt;
                    Grd_MemberAttachment.DataBind();
                    ViewState["MemberAttachment"] = MembDt;
                }
                else
                {
                    Div_Attachment_PopUp.Visible = false;
                    Grd_MemberAttachment.Visible = false;
                    Grd_MemberAttachment.DataSource = null;
                    Grd_MemberAttachment.DataBind();
                    Grd_MemberAttachment.Visible = false;
                }
            }
            else
            {
                Grd_MemberAttachment.DataSource = null;
                Grd_MemberAttachment.DataBind();

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    private void BindMemberDetails(string MemberRegNo)
    {
        try
        {

            DataTable DtResponse_Enrollment = new DataTable();
            if (FetchMemberEnrollmentDetails(MemberRegNo, "", out DtResponse_Enrollment))
            {
                if (DtResponse_Enrollment.Rows.Count > 0)
                {
                    Txt_MemberName_Add.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
                    Txt_EnrollmentID.Text = DtResponse_Enrollment.Rows[0]["ENROLLMENT_ID"].ToString();
                    Txt_MemberID.Text = DtResponse_Enrollment.Rows[0]["MEMBER_ID"].ToString();
                    Txt_FatherSpouse.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
                    try
                    {
                        Ddl_Gender.SelectedValue = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
                        Ddl_Relation.SelectedValue = DtResponse_Enrollment.Rows[0]["RELATION_CODE"].ToString();
                        DdlDistrict.SelectedValue = DtResponse_Enrollment.Rows[0]["DISTRICT_CODE"].ToString();
                        DdlSubDistrict.SelectedValue = DtResponse_Enrollment.Rows[0]["SUBDISTRICT_CODE"].ToString();
                        DdlBlock.SelectedValue = DtResponse_Enrollment.Rows[0]["BLOCK_CODE"].ToString();
                        ddlVillage.SelectedValue = DtResponse_Enrollment.Rows[0]["VILLAGE_CODE"].ToString();
                        Ddl_RationCardType.SelectedValue = DtResponse_Enrollment.Rows[0]["Ration_Card_Type"].ToString();
                    }
                    catch (Exception Ex)
                    {

                    }

                    Txt_MobileNumber.Text = DtResponse_Enrollment.Rows[0]["MOBILE_NO"].ToString();
                    Txt_AadhaarNumber_Add.Text = DtResponse_Enrollment.Rows[0]["AADHAAR_NO"].ToString();
                    Txt_RationCardNumber.Text = DtResponse_Enrollment.Rows[0]["FAMILY_ID"].ToString();
                    Txt_MotherName.Text = DtResponse_Enrollment.Rows[0]["MOTHER_NAME"].ToString();
                    Txt_PINCode.Text = DtResponse_Enrollment.Rows[0]["PINCODE"].ToString();
                    //ddlGender.Text = DtResponse_Enrollment.Rows[0]["GENDER"].ToString();
                    DateTime memberDob;
                    string formattedDOB = "";
                    if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
                    {
                        formattedDOB = memberDob.ToString("dd/MM/yyyy");
                    }
                    if (formattedDOB != "")
                    {
                        Txt_DOB.Text = formattedDOB;
                    }
                    else
                    {
                        Txt_DOB.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
                    }
                    TxtAddress.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
                    Lbl_ISAComments.Text = DtResponse_Enrollment.Rows[0]["APPROVER_REMARKS"].ToString();
                    DisableFields();
                }
            }
        }
        catch (Exception Ex)
        {

        }
    }
    private void DisableFields()
    {
        Txt_MemberName_Add.Enabled = false;
        Txt_EnrollmentID.Enabled = false;
        Txt_MemberID.Enabled = false;
        Txt_FatherSpouse.Enabled = false;
        Ddl_Gender.Enabled = false;
        Ddl_Relation.Enabled = false;
        DdlDistrict.Enabled = false;
        DdlBlock.Enabled = false;
        ddlVillage.Enabled = false;
        Ddl_RationCardType.Enabled = false;
        Txt_MobileNumber.Enabled = false;
        Txt_AadhaarNumber_Add.Enabled = false;
        Txt_RationCardNumber.Enabled = false;
        Txt_MotherName.Enabled = false;
        Txt_PINCode.Enabled = false;
        Txt_DOB.Enabled = false;
        TxtAddress.Enabled = false;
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
    private bool FetchMemberEnrollmentDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "Enrollment", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    protected void Btn_CloseMember_Click(object sender, EventArgs e)
    {
        string script = "ShowHide_MemberPopup('H');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
    }

    protected void Btn_ApproveMember_Click(object sender, EventArgs e)
    {
        Lbl_Message_MemberModel.Text = "";
        if (ValidateApproverDetails())
        {
            int intLevel = 0;
            if (Session["userrole"].ToString().ToUpper() == "ISA BIS")
            {
                intLevel = 2;
            }
            else
            {
                intLevel = 3;
            }
            if (Ddl_ApproverStatus.SelectedValue == "A")
            {
                if (ValidateFinalEnrollmentDetails())
                {
                    DataTable DtResponse = new DataTable();
                    if (FetchMemberEnrollmentDetails(Lbl_Member_Reg_No.Text.Trim(), "", out DtResponse))
                    {
                        if (DtResponse.Rows.Count > 0)
                        {
                            List<BIS_MemberApprovalDetails> objLstMemAppDtls = new List<BIS_MemberApprovalDetails>();
                            foreach (DataRow row in DtResponse.Rows)
                            {
                                BIS_MemberApprovalDetails objMemAppDtls = new BIS_MemberApprovalDetails();
                                objMemAppDtls.Member_EnrollmentID = row["ENROLLMENT_ID"].ToString() ?? null;
                                objMemAppDtls.Member_Registration_no = row["MEMBER_ID"].ToString() ?? null;
                                objMemAppDtls.Member_Seq_ID = row["Member_Seq_ID"].ToString() ?? null;
                                objMemAppDtls.Member_Name = Hdn_Name_Verification.Value.Trim() ?? null;
                                objMemAppDtls.FatherSpouse_Name = Hdn_FatherName_Verification.Value.Trim() ?? null;
                                objMemAppDtls.Gender = Convert.ToInt32(Hdn_Gender_Verification.Value ?? null);
                                objMemAppDtls.Relation = Convert.ToInt32(row["RELATION_CODE"].ToString() ?? null);
                                objMemAppDtls.Mother_Name = row["MOTHER_NAME"].ToString() ?? null;
                                DateTime FormattedDOB;
                                if (DateTime.TryParseExact(Hdn_DOB_Verification.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                                {
                                    objMemAppDtls.DateOfBirth = FormattedDOB;
                                    objMemAppDtls.Age = DateTime.Now.Year - FormattedDOB.Year;
                                }
                                else
                                {
                                    objMemAppDtls.DateOfBirth = null;
                                    objMemAppDtls.Age = Convert.ToInt32(row["Age"].ToString() ?? null);
                                }
                                objMemAppDtls.Mobile_no = row["MOBILE_NO"].ToString() ?? null;
                                objMemAppDtls.Aadhar_no = row["AADHAAR_NO"].ToString() ?? null;
                                objMemAppDtls.Family_ID = row["FAMILY_ID"].ToString() ?? null;
                                //objMemAppDtls.Ration_Card_Type = Convert.ToInt32(row["Ration_Card_Type"].ToString() ?? null);
                                //objMemAppDtls.Beneficiary_Type = Convert.ToInt32(row["Beneficiary_Type"].ToString() ?? null);
                                //objMemAppDtls.Source_Type = Convert.ToInt32(row["SOURCE_TYPE"].ToString() ?? null);
                                objMemAppDtls.State_ID = Convert.ToInt32(row["STATE_CODE"].ToString() ?? null);
                                objMemAppDtls.District_ID = Convert.ToInt32(row["DISTRICT_CODE"].ToString() ?? null);
                                objMemAppDtls.Block_ID = Convert.ToInt32(row["BLOCK_CODE"].ToString() ?? null);
                                objMemAppDtls.Village_ID = Convert.ToInt32(row["VILLAGE_CODE"].ToString() ?? null);
                                //objMemAppDtls.Member_Address = row["Member_Address"].ToString() ?? null;
                                objMemAppDtls.Member_Address = Hdn_Address_Verification.Value.Trim() ?? null;
                                //objMemAppDtls.Member_Address1 = row["Member_Address1"].ToString() ?? null;
                                //objMemAppDtls.Member_Address2 = row["Member_Address2"].ToString() ?? null;
                                objMemAppDtls.PinCode = row["PinCode"].ToString() ?? null;
                                string dataUrl = imgPhoto_Verification.ImageUrl;
                                if (dataUrl.StartsWith("data:image"))
                                {
                                    var base64Data = dataUrl.Substring(dataUrl.IndexOf(",") + 1);
                                    objMemAppDtls.Photo = Convert.FromBase64String(base64Data);
                                }
                                objMemAppDtls.Created_by = Convert.ToString(Session["userid"]) ?? null;
                                objMemAppDtls.Approver_Level = intLevel;
                                objMemAppDtls.Approver_Status = Ddl_ApproverStatus.SelectedValue.Trim();
                                objMemAppDtls.Approver_Remarks = Txt_ApproverComments.Text.Trim();
                                try
                                {
                                    objMemAppDtls.Weightage = Convert.ToDecimal(Hdn_Score.Value);
                                }
                                catch
                                {
                                    objMemAppDtls.Weightage = 0;
                                }
                                //objMemAppDtls.ISA_ChkAadharName = Chk_Tgl_Name.Checked ? "1" : "0";
                                //objMemAppDtls.ISA_ChkFname = Chk_Tgl_FatherName.Checked ? "1" : "0";
                                //objMemAppDtls.ISA_ChkGender = Chk_Tgl_Gender.Checked ? "1" : "0";
                                //objMemAppDtls.ISA_ChkDOB = Chk_Tgl_DOB.Checked ? "1" : "0";
                                //objMemAppDtls.ISA_ChkAddress = Chk_Tgl_Address.Checked ? "1" : "0";
                                //objMemAppDtls.actiontype = "insert";
                                objLstMemAppDtls.Add(objMemAppDtls);
                            }
                            string strAppResponse = objModel_Member.BIS_Insert_BISApproval_Details(objLstMemAppDtls);
                            if (strAppResponse.ToLower().Contains("success"))
                            {
                                //lblPendingCount.Text = objModel_Member.FetchPendingcount(intLevel);
                                BindGrid_MembersDetail("LOAD");
                                //string script = "ShowHide_MemberPopup('H');";
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                                ShowMessage("Enrollment Approval Action Submitted Successfully.", "", "", "");
                                MPE_EnrollmentDtls.Hide();
                                btngetCase.Enabled = true;
                            }
                            else if (strAppResponse.ToLower().Contains("Member Allocattion Not Available"))
                            {
                                ShowMessage("Enrollment Approval Details not found. Please refresh the page.", "", "", "");
                                MPE_EnrollmentDtls.Hide();
                            }
                            else
                            {
                                ShowMessage("", "", "", "Error While Submit Approval Details, Please Contact Admin!");
                                MPE_EnrollmentDtls.Hide();
                            }
                            //else
                            //{
                            //    ShowMessage("", "", "", "Error While Submit Approval Action, Please Contact Admin!");
                            //    MPE_EnrollmentDtls.Hide();
                            //}
                            //if (strAppResponse.ToLower().Contains("success"))
                            //{
                            //    //Form Trans - Approve

                            //    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                            //    objFinalMem.Member_Registration_no = Lbl_Member_Reg_No.Text.Trim();
                            //    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                            //    objFinalMem.VerifiedStatus = Ddl_ApproverStatus.SelectedValue.Trim();
                            //    objFinalMem.VerifiedLevel = intLevel.ToString();
                            //    objFinalMem.Weightage = 100;
                            //    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);
                            //    if (strFinalResponse.ToLower().Contains("success"))
                            //    {
                            //        //lblPendingCount.Text = objModel_Member.FetchPendingcount(intLevel);
                            //        BindGrid_MembersDetail("LOAD");
                            //        //string script = "ShowHide_MemberPopup('H');";
                            //        //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                            //        ShowMessage("Enrollment Approval Action Submitted Successfully.", "", "", "");
                            //        MPE_EnrollmentDtls.Hide();
                            //        btngetCase.Enabled = true;
                            //    }
                            //    else
                            //    {
                            //        ShowMessage("", "", "", "Error While Submit Approval Action, Please Contact Admin!");
                            //        MPE_EnrollmentDtls.Hide();
                            //    }
                            //}

                        }
                    }
                }
                else
                {
                    Lbl_Message_MemberModel.Text = "Please Select All Required Attributes!";
                    MPE_EnrollmentDtls.Show();
                    //string script = "ShowHide_MemberPopup('S');";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                }
            }
            else if (Ddl_ApproverStatus.SelectedValue == "R")
            {
                DataTable DtResponse = new DataTable();
                if (FetchMemberEnrollmentDetails(Lbl_Member_Reg_No.Text.Trim(), "", out DtResponse))
                {
                    if (DtResponse.Rows.Count > 0)
                    {
                        List<BIS_MemberApprovalDetails> objLstMemAppDtls = new List<BIS_MemberApprovalDetails>();
                        foreach (DataRow row in DtResponse.Rows)
                        {
                            BIS_MemberApprovalDetails objMemAppDtls = new BIS_MemberApprovalDetails();
                            objMemAppDtls.Member_EnrollmentID = row["ENROLLMENT_ID"].ToString() ?? null;
                            objMemAppDtls.Member_Registration_no = row["MEMBER_ID"].ToString() ?? null;
                            objMemAppDtls.Member_Seq_ID = row["Member_Seq_ID"].ToString() ?? null;
                            objMemAppDtls.Member_Name = Hdn_Name_Verification.Value.Trim() ?? null;
                            objMemAppDtls.FatherSpouse_Name = Hdn_FatherName_Verification.Value.Trim() ?? null;
                            objMemAppDtls.Gender = Convert.ToInt32(Hdn_Gender_Verification.Value ?? null);
                            objMemAppDtls.Relation = Convert.ToInt32(row["RELATION_CODE"].ToString() ?? null);
                            objMemAppDtls.Mother_Name = row["MOTHER_NAME"].ToString() ?? null;
                            DateTime FormattedDOB; int FormattedAge = 0;
                            if (DateTime.TryParseExact(Hdn_DOB_Verification.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out FormattedDOB))
                            {
                                objMemAppDtls.DateOfBirth = FormattedDOB;
                                objMemAppDtls.Age = DateTime.Now.Year - FormattedDOB.Year;
                            }
                            else
                            {
                                objMemAppDtls.DateOfBirth = null;
                                objMemAppDtls.Age = Convert.ToInt32(row["Age"].ToString() ?? null);
                            }
                            //DateTime pDateOfBirth; int FormattedAge = 0;
                            //if (DateTime.TryParse(Hdn_DOB_Verification.Value.Trim(), out pDateOfBirth))
                            //{
                            //    objMemAppDtls.DateOfBirth = pDateOfBirth;
                            //    FormattedAge = DateTime.Now.Year - pDateOfBirth.Year;
                            //}
                            //else
                            //{
                            //    objMemAppDtls.DateOfBirth = null;
                            //}                            
                            objMemAppDtls.Mobile_no = row["MOBILE_NO"].ToString() ?? null;
                            objMemAppDtls.Aadhar_no = row["AADHAAR_NO"].ToString() ?? null;
                            objMemAppDtls.Family_ID = row["FAMILY_ID"].ToString() ?? null;
                            //objMemAppDtls.Ration_Card_Type = Convert.ToInt32(row["Ration_Card_Type"].ToString() ?? null);
                            //objMemAppDtls.Beneficiary_Type = Convert.ToInt32(row["Beneficiary_Type"].ToString() ?? null);
                            //objMemAppDtls.Source_Type = Convert.ToInt32(row["SOURCE_TYPE"].ToString() ?? null);
                            objMemAppDtls.State_ID = Convert.ToInt32(row["STATE_CODE"].ToString() ?? null);
                            objMemAppDtls.District_ID = Convert.ToInt32(row["DISTRICT_CODE"].ToString() ?? null);
                            objMemAppDtls.Block_ID = Convert.ToInt32(row["BLOCK_CODE"].ToString() ?? null);
                            objMemAppDtls.Village_ID = Convert.ToInt32(row["VILLAGE_CODE"].ToString() ?? null);
                            //objMemAppDtls.Member_Address = row["Member_Address"].ToString() ?? null;
                            objMemAppDtls.Member_Address = Hdn_Address_Verification.Value.Trim() ?? null;
                            //objMemAppDtls.Member_Address1 = row["Member_Address1"].ToString() ?? null;
                            //objMemAppDtls.Member_Address2 = row["Member_Address2"].ToString() ?? null;
                            objMemAppDtls.PinCode = row["PinCode"].ToString() ?? null;
                            string dataUrl = imgPhoto_Verification.ImageUrl;
                            if (dataUrl.StartsWith("data:image"))
                            {
                                var base64Data = dataUrl.Substring(dataUrl.IndexOf(",") + 1);
                                objMemAppDtls.Photo = Convert.FromBase64String(base64Data);
                            }
                            objMemAppDtls.Created_by = Convert.ToString(Session["userid"]) ?? null;
                            objMemAppDtls.Approver_Level = intLevel;
                            objMemAppDtls.Approver_Status = Ddl_ApproverStatus.SelectedValue.Trim();
                            objMemAppDtls.Approver_Remarks = Txt_ApproverComments.Text.Trim();
                            try
                            {
                                objMemAppDtls.Weightage = Convert.ToDecimal(Hdn_Score.Value);
                            }
                            catch
                            {
                                objMemAppDtls.Weightage = 0;
                            }
                            //objMemAppDtls.ISA_ChkAadharName = Chk_Tgl_Name.Checked ? "1" : "0";
                            //objMemAppDtls.ISA_ChkFname = Chk_Tgl_FatherName.Checked ? "1" : "0";
                            //objMemAppDtls.ISA_ChkGender = Chk_Tgl_Gender.Checked ? "1" : "0";
                            //objMemAppDtls.ISA_ChkDOB = Chk_Tgl_DOB.Checked ? "1" : "0";
                            //objMemAppDtls.ISA_ChkAddress = Chk_Tgl_Address.Checked ? "1" : "0";
                            //objMemAppDtls.actiontype = "insert";
                            objLstMemAppDtls.Add(objMemAppDtls);
                        }
                        string strAppResponse = objModel_Member.BIS_Insert_BISApproval_Details(objLstMemAppDtls);
                        if (strAppResponse.ToLower().Contains("success"))
                        {

                            lblPendingCount.Text = objModel_Member.FetchPendingcount(intLevel, Session["userrole"].ToString());
                            BindGrid_MembersDetail("LOAD");
                            //string script = "ShowHide_MemberPopup('H');";
                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                            ShowMessage("Enrollment Approval Action Submitted Successfully.", "", "", "");
                            MPE_EnrollmentDtls.Hide();
                            btngetCase.Enabled = true;
                        }
                        //else
                        //{
                        //    ShowMessage("", "", "", "Error While Submit Approval Action, Please Contact Admin!");
                        //    MPE_EnrollmentDtls.Hide();
                        //}
                        //if (strAppResponse.ToLower().Contains("success"))
                        //{
                        //    //Form Trans - Reject

                        //    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                        //    objFinalMem.Member_Registration_no = Lbl_Member_Reg_No.Text.Trim();
                        //    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                        //    objFinalMem.VerifiedStatus = Ddl_ApproverStatus.SelectedValue.Trim();
                        //    objFinalMem.VerifiedLevel = intLevel.ToString();
                        //    objFinalMem.Weightage = Convert.ToDecimal(Hdn_Score.Value.Trim());
                        //    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);

                        //}
                        else if (strAppResponse.ToLower().Contains("Member Allocattion Not Available"))
                        {
                            ShowMessage("Enrollment Approval Details not found. Please refresh the page.", "", "", "");
                            MPE_EnrollmentDtls.Hide();
                        }
                        else
                        {
                            ShowMessage("", "", "", "Error While Submit Approval Details, Please Contact Admin!");
                            MPE_EnrollmentDtls.Hide();
                        }
                    }
                }

            }
        }
        else
        {
            Lbl_Message_MemberModel.Text = "Please Select Status/Enter Remarks!";
            MPE_EnrollmentDtls.Show();
            //string script = "ShowHide_MemberPopup('S');";
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
        }
        Upl_MemberModel.Update();
        Upl_PendingEnrollment.Update();
    }

    //protected void Btn_RejectMember_Click(object sender, EventArgs e)
    //{
    //    if (ValidateApproverDetails())
    //    {
    //        DataTable DtResponse = new DataTable();
    //        if (FetchMemberEnrollmentDetails(Lbl_Enrollment_Number.Text.Trim(), "", out DtResponse))
    //        {
    //            if (DtResponse.Rows.Count > 0)
    //            {

    //                //Form Trans - Level 2 Reject
    //                InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
    //                objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
    //                objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
    //                objFinalMem.VerifiedStatus = "R";
    //                objFinalMem.VerifiedLevel = "2";
    //                objFinalMem.Weightage = 100;
    //                string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment(objFinalMem);


    //                string script = "ShowHide_MemberPopup('H');";
    //                ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
    //                ShowMessage("", "", "","Success!");
    //            }
    //        }
    //    }
    //    else
    //    {
    //        Lbl_Message_MemberModel.Text = "Please Select Status/Enter Comments!";
    //        string script = "ShowHide_MemberPopup('S');";
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
    //    }
    //}

    protected bool ValidateFinalEnrollmentDetails()
    {
        try
        {
            if (Hdn_Name_Verification.Value.Trim() == "" || Hdn_FatherName_Verification.Value.Trim() == "" || Hdn_Gender_Verification.Value.Trim() == "" ||
                Hdn_DOB_Verification.Value.Trim() == "" || Hdn_Address_Verification.Value.Trim() == "")
            {
                return false;
            }
            return true;
        }
        catch (Exception Ex)
        {
            return false;
        }
    }
    protected bool ValidateApproverDetails()
    {
        try
        {
            if (Ddl_ApproverStatus.SelectedValue == "" || Txt_ApproverComments.Text.Trim() == "")
            {
                return false;
            }
            return true;
        }
        catch (Exception Ex)
        {
            return false;
        }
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


    protected void btngetCase_Click(object sender, EventArgs e)
    {
        try
        {
            BindGrid_MembersDetail("ASSIGN");
        }
        catch (Exception Ex)
        {

        }
        finally
        {
            Upl_MemberDetails.Update();
        }

    }
    //protected void BindGrid_Members()
    //{
    //    int intLevel = 0;
    //    string strResponse = string.Empty;
    //    DataSet Ds_Member = new DataSet();

    //    try
    //    {
    //        if (Session["userrole"].ToString() == "ISA BIS")
    //        {
    //            intLevel = 2;
    //            Div_ISA_Details.Visible = false;
    //        }
    //        else
    //        {
    //            intLevel = 3;
    //        }
    //        strResponse = objModel_Member.BIS_AllocatedCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out Ds_Member);            
    //        //ViewState["AllocatedData"] = Ds_Member;
    //        //if (ViewState["AllocatedData"] == null)
    //        //{
    //        //    strResponse_Pending = objModel_Member.BIS_AllocatedCase(Session["userid"].ToString(), Session["userrole"].ToString(), intLevel, "AS", out dt);
    //        //    ViewState["AllocatedData"] = dt;
    //        //}
    //        //else
    //        //{
    //        //    dt = (DataSet)ViewState["AllocatedData"];
    //        //}
    //        if (Ds_Member != null && Ds_Member.Tables.Count > 0)
    //        {
    //            DataTable Dt_Pending = Ds_Member.Tables.Count > 0 ? Ds_Member.Tables[0] : null;
    //            DataTable Dt_Approved = Ds_Member.Tables.Count > 1 ? Ds_Member.Tables[1] : null;
    //            DataTable Dt_Rejected = Ds_Member.Tables.Count > 2 ? Ds_Member.Tables[2] : null;

    //            BindGridView(Grd_PendingEnrollment, Dt_Pending, span_searchtab1_count);
    //            BindGridView(Grd_ApprovedEnrollment, Dt_Approved, span_searchtab2_count);
    //            BindGridView(Grd_RejectedEnrollment, Dt_Rejected, span_searchtab3_count);
    //            BindGridView(Grd_ISAPendingEnrollment, Dt_Approved, span_searchtab4_count);

    //            ViewState["PendingData"] = Dt_Pending;
    //            ViewState["ApprovedData"] = Dt_Approved;
    //            ViewState["RejectedData"] = Dt_Rejected;
    //        }
    //    }
    //    catch (Exception Ex)
    //    {
    //        throw Ex;
    //    }
    //    Upl_MemberDetails.Update();
    //}

    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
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
    protected void Btn_VSearch_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (Validation_VerifySearch())
            {
                BindGrid_MembersDetail("SEARCH");
                Div_MemberDetails.Visible = true;
                Upl_PendingEnrollment.Update();
                Upl_ISAEnrollment.Update();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

}
