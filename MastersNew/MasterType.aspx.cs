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
using System.Data.OleDb;

public partial class MastersNew_MasterType : System.Web.UI.Page
{
    #region PRIVATEFIELDS
    MasterTypeBAL objMasterTypeBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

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
            ObjectDataSource1.TypeName = "MasterTypeDt";
            GVDocType.DataSourceID = "ObjectDataSource1";

            if (!IsPostBack)
            {
                BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                fillmastertype();
            }
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string btnType = BtnSaveUpdate.Text.ToLower();
        string mastertypecode = TxtMasterTypeCode.Text.Trim().ToUpper();
        string mastertypedesc = TxtDocType.Text.Trim().ToUpper();
        string userid = Convert.ToString(Session["userid"]);
        string vascurrentmastercode = "";
        string vascurrentmastertypedesc = "";
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            if (validate())
            {
                if (btnType.Equals("update"))
                {
                    vascurrentmastercode = Convert.ToString(GVDocType.SelectedDataKey.Values[0]);
                }
                if (!(btnType.Equals("update") && mastertypecode.Equals(vascurrentmastercode)))
                {
                    if (alreadyExist())
                    {
                        Lblmsg.Text = "Master Type Code " + mastertypecode + " already exists. ";
                        return;
                    }
                }
                if (btnType.Equals("update"))
                {
                    vascurrentmastertypedesc = Convert.ToString(GVDocType.SelectedDataKey.Values[0]);
                }

                if (!(btnType.Equals("update") && mastertypedesc.Equals(vascurrentmastertypedesc)))
                {
                    if (alreadyExistdesc())
                    {
                        Lblmsg.Text = "Master Type Desc " + mastertypedesc + " already exists. ";
                        return;
                    }
                }
                objMasterTypeBAL.SaveUpdateMasterType(mastertypecode, mastertypedesc, userid, btnType);

                string cachekey = "MasterType_";
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                cachekey = "MastertypeDDL";
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                Lblmsg.Text = "Master Type Code has been " + BtnSaveUpdate.Text + "d successfully";
                clearmastertype();
                fillmastertype();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (objMasterTypeBAL!= null)
            {
                objMasterTypeBAL = null;
            }
        }

    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        clearmastertype();
    }

    protected void GVDocType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtMasterTypeCode.Text = GVDocType.SelectedRow.Cells[0].Text;
            TxtDocType.Text = GVDocType.SelectedRow.Cells[1].Text.Replace("&nbsp;", "").Trim();
            TxtMasterTypeCode.Enabled = false;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception" + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private bool validate()
    {
        bool valid = true;
        string texttype = TxtMasterTypeCode.Text.Trim();
        string texttype1 = TxtDocType.Text.Trim();
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (texttype.Length < 2 || texttype.Trim().Length > 5)
        {
            Lblmsg.Text = "MasterType code length should be greater than 2 and less than or equal to 5";
            valid = false;
        }
        else if (texttype1.Length < 2 || texttype1.Length > 50)
        {
            Lblmsg.Text = " Master Type data should be greater than 2 and less than or equal to 50";
            valid = false;
        }
        else if (TxtMasterTypeCode.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtMasterTypeCode.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Master Type Code.";
            return false;
        }
        else if (TxtDocType.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocType.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Master Type Data Description.";
            return false;
        }
        return valid;
    }

    private bool alreadyExist()
    {
        bool exists = false;
        string mastertypecode = TxtMasterTypeCode.Text.Trim().ToUpper();
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            exists = objMasterTypeBAL.alreadyExists(mastertypecode);
        }
        finally
        {
            if (objMasterTypeBAL != null)
            {
                objMasterTypeBAL = null;
            }
        }
        return exists;
    }

    private bool alreadyExistdesc()
    {
        bool exists = false;
        string mastertypedesc = TxtDocType.Text.Trim().ToUpper();
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            exists = objMasterTypeBAL.alreadyExistsdesc(mastertypedesc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return exists;
    }

    private void fillmastertype()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        string cachekey = "MasterType_";
        DataTable dt = null;
        dt = new DataTable();
        if (Cache[cachekey] == null)
        {
            dt = objMasterTypeBAL.fillmastertype();
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        dt = (DataTable)Cache[cachekey];
        if (dt == null || dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no item to show";
        }
    }

    private void clearmastertype()
    {
        BtnSaveUpdate.Text = "Save";
        TxtMasterTypeCode.Text = "";
        TxtDocType.Text = "";
        TxtMasterTypeCode.Enabled = true;
    }
}

    # endregion
