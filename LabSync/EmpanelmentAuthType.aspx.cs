using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class LabSync_EmpanelmentAuthType : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 10;
    ManageAffBAL objManageAffBAL = null;
    MasterTypeDataBaseBO ObjMasterTypeDataBaseBO = null;
    HospitalEmpanelmentMasterBAL objEmpanelmentMasterBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string MasterType = "";
        objEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        try
        {
            string userRole = Session["userrole"].ToString().Trim();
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
                Lblmsg.Text = "";
                string MasterTypeid = Convert.ToString(Request.QueryString["MasterType"]);

                if (!IsPostBack)
                {
                  
                    string entitycode = Convert.ToString(Session["entitycode"]).Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Admin") || userRole.Contains("Finance") || userRole.Contains("Empanel") || userRole.Contains("CampManager")|| userRole.Contains("CampViewer") || userRole.Equals("Payer Master Manager"))
                    {
                        GetEnityType();
                        MasterType = objEmpanelmentMasterBAL.MasterText(MasterTypeid);
                        ViewState["MASTERTEXT"] = Convert.ToString(MasterType);
                        LblMasterType.Text = MasterType;
                        LblMasterType1.Text = MasterType;
                        FillMasterData(entitycode, MasterTypeid, userRole);
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "EmpanelmentMaster_" + MasterTypeid;
                GVDocType.DataSourceID = "ObjectDataSource1";
                if (userRole.Contains("CampViewer"))
                {
                    BtnSaveUpdate.Visible = false;
                    BtnClear.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        ObjMasterTypeDataBaseBO = new MasterTypeDataBaseBO();
        string Btntext = BtnSaveUpdate.Text;
        string userRole = Session["userrole"].ToString().Trim();
        string EntityTypeText = DdlEntityType.SelectedItem.Text.Trim().ToString();
        try
        {
            if (FinalValidation())
            {
                ObjMasterTypeDataBaseBO.EntityCode = Convert.ToString(Session["entitycode"]).Trim();
                ObjMasterTypeDataBaseBO.EntityType = DdlEntityType.SelectedValue.ToString().Trim();
                ObjMasterTypeDataBaseBO.MasterTypeID = Convert.ToString(Request.QueryString["MasterType"]).Trim();
                ObjMasterTypeDataBaseBO.Updatedby = Session["userid"].ToString().Trim();
                ObjMasterTypeDataBaseBO.MasterTypeData = TxtDocType.Text.Trim().ToString().ToUpper();
                if (BtnSaveUpdate.Text == "Update")
                {
                    ObjMasterTypeDataBaseBO.MasterTypeDataID = Convert.ToDouble(ViewState["MASTER_TYPE_DATA_ID"]);
                }
                if (objEmpanelmentMasterBAL.IsMasterTypeExiest(ObjMasterTypeDataBaseBO, BtnSaveUpdate.Text))
                {
                    objEmpanelmentMasterBAL.SaveUpdateMasterTypeData(ObjMasterTypeDataBaseBO, Btntext);
                    Lblmsg.Text = Convert.ToString(ViewState["MASTERTEXT"])+" Data " + Btntext + "d For Entity Type :" + EntityTypeText;
                    BtnSaveUpdate.Text = "Save";
                    DdlEntityType.Enabled = true;
                    DdlEntityType.SelectedIndex = 0;
                    TxtDocType.Text = "";
                    string Cachekey = "EmpanelmentMaster_" + ObjMasterTypeDataBaseBO.MasterTypeID+"_"+ HttpContext.Current.Session["entitycode"];
                    if (Cache[Cachekey] != null)
                    {
                        Cache.Remove(Cachekey);
                    }
                    string cachekey = "HCCampType_" + entitycode;
                    if (Cache[Cachekey] != null)
                    {
                        Cache.Remove(Cachekey);
                    }
                    FillMasterData(ObjMasterTypeDataBaseBO.EntityCode, ObjMasterTypeDataBaseBO.MasterTypeID, userRole);
                }
                else
                {
                    Lblmsg.Text = "Master Type Data Already Exiest.";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            DdlEntityType.ClearSelection();
            DdlEntityType.SelectedIndex = 0;
            DdlEntityType.Enabled = true;
            TxtDocType.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void GVDocType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            string MasterTypeid = Convert.ToString(Request.QueryString["MasterType"]);
            if (e.Row.RowType == DataControlRowType.Header)
            {
                //if (MasterTypeid.Equals("AT"))
                //{
                //    e.Row.Cells[2].Text = "Authorization Master Type";
                //}
                //else if (MasterTypeid.Equals("VT"))
                //{
                //    e.Row.Cells[2].Text = "Validation Master Type";
                //}
                //else if (MasterTypeid.Equals("FT"))
                //{
                //    e.Row.Cells[2].Text = "Functionary Master Type";
                //}
                //else if (MasterTypeid.Equals("CF"))
                //{
                //    e.Row.Cells[2].Text = "Critical Facility Master Type";
                //}
                //else if (MasterTypeid.Equals("FC"))
                //{
                //    e.Row.Cells[2].Text = "Facility Category Type";
                //}
                //else if (MasterTypeid.Equals("AC"))
                //{
                //    e.Row.Cells[2].Text = "Accreditation Master Type";
                //}
                //else if (MasterTypeid.Equals("EQ"))
                //{
                //    e.Row.Cells[2].Text = "Equipment Master Type";
                //}
                e.Row.Cells[2].Text = Convert.ToString(ViewState["MASTERTEXT"]);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void GVDocType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ViewState["MASTER_TYPE_DATA_ID"] = Convert.ToString(GVDocType.SelectedDataKey["MASTER_TYPE_DATA_ID"]);
            string EntityType = GVDocType.SelectedDataKey.Values[1].ToString();
            DdlEntityType.Enabled = false;
            if (DdlEntityType.Items.FindByValue(EntityType) != null)
            {
                DdlEntityType.ClearSelection();
                DdlEntityType.Items.FindByValue(EntityType).Selected = true;
            }
            TxtDocType.Text = GVDocType.SelectedRow.Cells[2].Text.Trim();
            BtnSaveUpdate.Text = "Update";
            string MasterTypeid = Convert.ToString(Request.QueryString["MasterType"]);
            if (MasterTypeid.Equals("AT"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Authorization Master Type";
            }
            else if (MasterTypeid.Equals("VT"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Validation Master Type";
            }
            else if (MasterTypeid.Equals("FT"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Functionary Master Type";
            }
            else if (MasterTypeid.Equals("CF"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Critical Facility Master Type";
            }
            else if (MasterTypeid.Equals("FC"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Facility Category Type";
            }
            else if (MasterTypeid.Equals("AC"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Accreditation Master Type";
            }
            else if (MasterTypeid.Equals("EQ"))
            {
                GVDocType.HeaderRow.Cells[2].Text = "Equipment Master Type";
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }

    protected void GVDocType_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = Convert.ToString(Session["entitycode"]).Trim();
        string MasterTypeid = Convert.ToString(Request.QueryString["MasterType"]);
        try
        {
            string cachkey = "EmpanelmentMaster_" + MasterTypeid + HttpContext.Current.Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillMasterData(entitycode, MasterTypeid, userRole);
            }
            dt = (DataTable)Cache[cachkey];
            GVDocType.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void GetEnityType()
    {
        DataTable DT = null;
        objHelperBAL = new HelperBAL();
        try
        {
            string cachkey = "EmpanelmentProviders";
            if (Cache["cachkey"] == null)
            {
                objHelperBAL.EmpanelmentProviders();
            }
            DataTable hospDT = (DataTable)(Cache[cachkey]);
            DdlEntityType.DataSource = hospDT;
            DdlEntityType.DataTextField = Convert.ToString(hospDT.Columns["ENTITYTYPE_DISPLAY"]);
            DdlEntityType.DataValueField = Convert.ToString(hospDT.Columns["ENTITYTYPE"]);
            DdlEntityType.DataBind();
            DdlEntityType.Items.Insert(0, new ListItem("Select Entity Type", "0"));
        }
        finally
        {
            if (DT != null)
            {
                DT.Dispose();
            }
            objManageAffBAL = null;
        }
    }

    private bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (DdlEntityType.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Entity Type.";
            return false;
        }
        if (TxtDocType.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Master Type Data.";
            return false;
        }

        if (TxtDocType.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtDocType.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Master Type Data.";
                return false;
            }
        }
        return true;

    }

    private void FillMasterData(string Entitycode, string Mastertype, string userRole)
    {
        DataTable dt = null;
        objEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
        try
        {
            dt = new DataTable();
            string Cachekey = "EmpanelmentMaster_" + Mastertype + "_" + Entitycode;
            if (Cache[Cachekey] == null)
            {
                objEmpanelmentMasterBAL.FillMasterTypeData(Entitycode, Mastertype, userRole);
            }
            dt = (DataTable)Cache[Cachekey];
            // GVDocType.DataSource = dt;
            //  GVDocType.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There Is No Item To Show.";
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objEmpanelmentMasterBAL = null;
        }
    }
    #endregion
}
