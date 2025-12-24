using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for WebFormMasterBAL
/// </summary>
public class WebFormMasterBAL
{
	#region PRIVATE FIELDS
    WebFormMasterDAL objWebFormMasterDAL = null;
    #endregion

    #region CONSTRUCTORS
    public WebFormMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateFormDetails(string status, string webForm, string webLoc, string userid, string id)
    {        
        try
        {
            objWebFormMasterDAL = new WebFormMasterDAL();
            objWebFormMasterDAL.InsertUpdateFormDetails(status, webForm, webLoc, userid, id);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objWebFormMasterDAL != null) { objWebFormMasterDAL = null; }
        }
    }

    public string GetFormID(string WebForm, string Location)
    {
        string formid = "";
        try
        {
            objWebFormMasterDAL = new WebFormMasterDAL();
            formid = objWebFormMasterDAL.GetFormID(WebForm, Location);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return formid;
    }
    #endregion
}
