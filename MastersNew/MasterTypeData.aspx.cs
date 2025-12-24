using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class MastersNew_MasterTypeData : System.Web.UI.Page
{
    # region PRIVATE FIELDS
    MasterTypeBAL objMasterTypeBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    # endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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

            Lblmsg.Text = "";
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "MasterTypeData";
            GVDocType.DataSourceID = "ObjectDataSource1";

            if (!IsPostBack)
            {
                //BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                loadmastertype();
                fillmastertypedata();
            }
        }

    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {

        objMasterTypeBAL = new MasterTypeBAL();
        string btntype = BtnSaveUpdate.Text.ToLower();
        string mastertypecode = DdlMasterType.SelectedItem.Value;
        string mastertypedata = TxtDocType.Text.Trim().ToUpper();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        string currentmastertypedata = "";
        string mastertypedataid = "";
        try
        {
            if (finalvalidation())
            {

                if (btntype.Equals("update"))
                {
                    currentmastertypedata = Convert.ToString(GVDocType.SelectedRow.Cells[1].Text.Replace("&nbsp;", "").Trim());
                }

                if (!(btntype.Equals("update") && mastertypedata.Equals(currentmastertypedata)))
                {
                    if (alreadyExistdescmaster())
                    {
                        Lblmsg.Text = "Master Type description  already exists. ";
                        return;
                    }

                }
                if (btntype.Equals("update"))
                {
                    mastertypedataid = Convert.ToString(GVDocType.SelectedDataKey["MASTER_TYPE_DATA_ID"]);
                }
                objMasterTypeBAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode, userid, btntype);
                string cachekey = "MasterTypeData_";
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                string Cachekey2 = entitycode + "Investigation";
                if (Cache[Cachekey2] != null)
                {
                    Cache.Remove(Cachekey2);
                }
                Lblmsg.Text = "Master Type Data has been " + BtnSaveUpdate.Text + "d successfully";
                clearmastertypedata();
                fillmastertypedata();
            }
            
           

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
        }
        finally
        {

            if (objMasterTypeBAL != null)
            {
                objMasterTypeBAL = null;
            }
        }


    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        clearmastertypedata();
    }

    protected void GVDocType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSaveUpdate.Text = "Update";

        DdlMasterType.ClearSelection();
        string category = GVDocType.SelectedRow.Cells[1].Text.Trim();

        if (DdlMasterType.Items.FindByText(category) != null)
        {
            DdlMasterType.Items.FindByText(category).Selected = true;
        }
        DdlMasterType.Enabled = false;
        TxtDocType.Text = GVDocType.SelectedRow.Cells[2].Text.Replace("&nbsp;", "").Trim();

    }

    #endregion

    # region PRIVATE METHODS
    private void loadmastertype()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        string cachekey = "MastertypeDDL";

        DataTable dt = new DataTable();
        if (Cache[cachekey] == null)
        {
            dt = objMasterTypeBAL.loadmastertype();
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        dt = (DataTable)Cache[cachekey];
        DdlMasterType.DataSource = dt;
        DdlMasterType.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DESC"]);
        DdlMasterType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_CODE"]);
        DdlMasterType.DataBind();
        DdlMasterType.Items.Insert(0, "Select");
        DdlMasterType.Items[0].Value = "Select";
        if (dt == null && dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no item to show";
        }
    }

    private bool finalvalidation()
    {
        bool valid = true;
        string texttype = TxtDocType.Text.Trim();
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (DdlMasterType.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Enter Master Type.";
            valid = false;
        }
        else if (texttype.Length == 0 || texttype.Length > 100)
        {
            Lblmsg.Text = "Master Type data should be greater than 0 and less than or equal to 100";
            valid = false;
        }
        else if (texttype.Length > 0 && !objHelperBAL.checkSpecialChar(texttype))
        {
            Lblmsg.Text = specialCharError + " in Master Type Data.";
            return false;
        }
        return valid;
    }

    private bool alreadyExistdescmaster()
    {
        bool exists = false;
        string mastertypecode = DdlMasterType.SelectedItem.Value;
        string mastertypedata = TxtDocType.Text.Trim().ToUpper();
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            exists = objMasterTypeBAL.alreadyExistsdescmaster(mastertypecode, mastertypedata, entitycode);
        }
        finally
        {

        }
        return exists;
    }

    private void fillmastertypedata()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objMasterTypeBAL = new MasterTypeBAL();
        string cachekey = "MasterTypeData_" + entitycode;

        DataTable dt = new DataTable();


        dt = objMasterTypeBAL.fillmastertypedata(entitycode);
        Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        dt = (DataTable)Cache[cachekey];
        if (dt == null || dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no item to show";
        }
    }

    private void clearmastertypedata()
    {
        BtnSaveUpdate.Text = "Save";
        DdlMasterType.SelectedIndex = 0;
        DdlMasterType.Enabled = true;
        TxtDocType.Text = "";

    }
    #endregion
}

    