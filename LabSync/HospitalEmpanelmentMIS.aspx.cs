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
using System.Text;

public partial class LabSync_HospitalEmpanelmentMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;
    HelperBAL objHelperBAL = null;
    MISBAL objMISBAL = new MISBAL();
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL=null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string DefaultPayerCode = "T_18193";
    string DefaultPayerSchemeCode = "116935";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class");
        if (Session["userid"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
        {
            Response.Redirect(logoutUrl);
        }
        else
        {
            objHelperBAL = new HelperBAL();
            Lblmsg.Text ="";
            try
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HospitalEmpanelmentMIS";
                GridEntity.DataSourceID = "ObjectDataSource1";
                string Cachekey = Session.SessionID + "_HospitalEmpanelmentMIS";

                if (!IsPostBack)
                {
                    string payercode = Request.QueryString["payercode"] != null ? QueryStringModule.DecryptParam("payercode", Request.QueryString["payercode"].ToString()) : DefaultPayerCode;

                    if (payercode.Length > 2)
                    {
                        payercode = payercode.Trim();
                        bool flag = false;
                        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
                        string payername = objHospitalEmpanelmentBAL.getEntityName(payercode);
                        flag = objHospitalEmpanelmentBAL.CheckAvailabePayerCode(payercode);
                        if (objHelperBAL.CheckBlackList(payercode) || flag == false)
                        {
                            Session["msg"] = "Payer is not valid.";
                            Response.Redirect("SearchOnlineEmpanellmentRequest.aspx", false);
                        }
                        else
                        {
                            ViewState["PayerCode"] = payercode;

                            FillHospitalType();
                            fillMasterTypeData(ViewState["PayerCode"].ToString(), DdlHospitaltype.SelectedItem.Text.ToString(), "HT");
                            ddlState.Items.AddRange(objHelperBAL.GetState());
                            ddlState_SelectedIndexChanged(null, null);
                            Cache.Remove(Cachekey);
                            ViewState["Exceldt"] = null;
                        }
                    }
                }
            }
            catch (HttpException ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
            }
            finally
            {
                
            }
        }
    }

    protected void GridEntity_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMIS";
            if (Cache[Cachekey] == null)
            {
                FillEmplementGrid();
            }
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text ="There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text ="There seems to be an Exception." + ex.ToString();
        }
    }

    private void FillHospitalType()
    {
        objHelperBAL = new HelperBAL();
        DataTable hospDT = objHelperBAL.getMasterTypeDate(ViewState["PayerCode"].ToString(), "H", "HS");
        DdlHospitalSpeciality.DataSource = hospDT;
        DdlHospitalSpeciality.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
        DdlHospitalSpeciality.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
        DdlHospitalSpeciality.DataBind();
        DdlHospitalSpeciality.ClearSelection();
        DdlHospitalSpeciality.Items.Insert(0, new ListItem("Select Speciality", "0"));
    }

    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            objHelperBAL = new HelperBAL();

            ddlDistrict.Items.Clear();
            if (ddlState.SelectedItem.Text == "TAMILNADU")
            {
                if (ViewState["PayerCode"] != null)
                {
                    FillDistrict(ViewState["PayerCode"].ToString());
                }
            }
            else if (ddlState.SelectedItem.Text != "TAMILNADU")
            {
                ddlDistrict.Items.AddRange(objHelperBAL.GetDistrict(ddlState.SelectedItem.Text));
            }

        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
        finally
        {
            if (objHelperBAL != null) objHelperBAL = null;
        }
    }

    private void FillDistrict(string entitycode)
    {
        DataTable dt = null;
        EntityMemberDistrictBAL objDistrictBAL = null;
        try
        {
            string cachekey = "EntityDistrict_" + entitycode;
            objDistrictBAL = new EntityMemberDistrictBAL();
            if (Cache[cachekey] == null)
            {
                objDistrictBAL.GetPayerDistrict(entitycode);
            }
            dt = (DataTable)Cache[cachekey];
            ddlDistrict.Items.Clear();
            ddlDistrict.DataSource = dt;

            if (dt != null)
            {
                ddlDistrict.DataTextField = Convert.ToString(dt.Columns[0]);
                ddlDistrict.DataValueField = Convert.ToString(dt.Columns[1]);
                ddlDistrict.DataBind();
            }
            ddlDistrict.Items.Insert(0, "SELECT");
            ddlDistrict.Items[0].Value = "SELECT";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objDistrictBAL != null)
                objDistrictBAL = null;
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void DdlHospitaltype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillMasterTypeData(ViewState["PayerCode"].ToString(), DdlHospitaltype.SelectedItem.Text, "HT");
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
        finally
        {
            if (objHelperBAL != null) objHelperBAL = null;
        }
    }

    private void fillMasterTypeData(string entitycode, string entityType, string MasterType)
    {
        if (entityType == "DIAGNOSTIC CENTER")
        {
            entityType = "D";
        }
        else if (entityType == "AUTISM TREATING CENTER")
        {
            entityType = "A";
        }
        else
        {
            entityType = "H";
        }
        objHelperBAL = new HelperBAL();
        DataTable hospDT = objHelperBAL.getMasterTypeDate(entitycode, entityType, MasterType);
        ddlHospSubType.DataSource = hospDT;

        ddlHospSubType.DataTextField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
        ddlHospSubType.DataValueField = Convert.ToString(hospDT.Columns["MASTER_TYPE_DATA"]);
        ddlHospSubType.DataBind();

        ddlHospSubType.ClearSelection();
        ddlHospSubType.Items.Insert(0, new ListItem("Select Hospital Type", "0"));
    }
    protected void BtnGenerateMis_Click(object sender, EventArgs e)
    {
        divmessage.Attributes.Remove("class"); Lblmsg.Text ="";
        try
        {
            FillEmplementGrid();
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }

    }

    private void FillEmplementGrid()
    {
        DataTable dt = null;
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string userRole = Convert.ToString(Session["userrole"]);
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            string refno = txtRefNo.Text.Trim().Length > 3 ? txtRefNo.Text : String.Empty;
            string hospName = txtHospName.Text.Trim().Length > 3 ? txtHospName.Text : String.Empty;
            string providerType = DdlHospitaltype.SelectedIndex > 0 ? DdlHospitaltype.SelectedItem.Value : String.Empty;
            string ownership = DdlProvOwnership.SelectedIndex > 0 ? DdlProvOwnership.SelectedItem.Value : String.Empty;
            string hospType = ddlHospSubType.SelectedIndex > 0 ? ddlHospSubType.SelectedItem.Value : String.Empty;
            string speciality = DdlHospitalSpeciality.SelectedIndex > 0 ? DdlHospitalSpeciality.SelectedItem.Value : String.Empty;
            string state = ddlState.SelectedIndex > 0 ? ddlState.SelectedItem.Value : String.Empty;
            string district = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Value : String.Empty;
            string city = TxtCity.Text.Trim().Length > 3 ? TxtCity.Text : String.Empty;
            string pincode = txtPincode.Text.Trim().Length > 3 ? txtPincode.Text : String.Empty;
            string mdMobile = txtMD_Mobile.Text.Trim().Length > 3 ? txtMD_Mobile.Text : String.Empty;
            string mdEmail = txtMD_Email.Text.Trim().Length > 3 ? txtMD_Email.Text : String.Empty; 
            string datetype = ddlDate.SelectedItem.Value;
            string fromDate = txtFromDate.Value.Trim().Length == 10 ? txtFromDate.Value : String.Empty;
            string ToDate = txtToDate.Value.Trim().Length == 10 ? txtToDate.Value : String.Empty;

            dt = objHospitalEmpanelmentBAL.FillEmpanelmentMIS(entitycode, refno, hospName, providerType, ownership, hospType, speciality, state, district, city, pincode, mdMobile, mdEmail, datetype, fromDate, ToDate);
            if (dt.Rows.Count < 1)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text ="There Is no Item To Show";
            }
            string Cachekey = Session.SessionID + "_HospitalEmpanelmentMIS";
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            ViewState["Exceldt"] = dt;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    protected void BtnDownload_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();
        divmessage.Attributes.Remove("class"); Lblmsg.Text ="";
        try
        {
            InsertMIS_DownoloadTrail();
            if (ViewState["Exceldt"] != null)
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            }
            else
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text ="Please Generate MIS and proceed to download";
            }
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); Lblmsg.Text =ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }

    }

    private void InsertMIS_DownoloadTrail()
    {
        MISDownloadTrailBO BO = new MISDownloadTrailBO();
        try
        {
            string payer = "";
            string provider = "";
            string entitytype = Session["entitytype"].ToString();
            string entitycode = Session["entitycode"].ToString();
            payer = Session["entityname"].ToString();

            BO.PAYER = "";
            BO.PROVIDER = "";
            BO.ENTITYCODE = entitycode;
            BO.USERID = Convert.ToString(Session["userid"]);
            BO.USERNAME = Convert.ToString(Session["username"]);
            BO.USERROLE = Convert.ToString(Session["userrole"]);
            BO.ENTITYNAME = Convert.ToString(Session["entityname"]);
            if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
            {
                BO.TIMEFROM = txtFromDate.Value.Trim().ToString();
                BO.TIMETO = txtToDate.Value.Trim().ToString();
            }
            else
            {
                BO.TIMETO = DateTime.Now.ToString("dd/MM/yyyy");
                BO.TIMEFROM = DateTime.Now.AddDays(-60).ToString("dd/MM/yyyy");
            }
            objMISBAL.InsertMISDownloadTrail(BO);
        }
        finally
        {
            if (BO != null) BO = null;
        }
    } 
    #endregion
}
   
