/*'**************************************************************************************************
'   File Name			: OP_PatientDemographicInfoEditTrail.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 21/3/2013 
'   Summary				: OP PatientDemographicInfoEditTrail Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 21/3/2013          Raj Kumar Sharma         Page design and technical design for Audit Trail of OP PatientDemographicInfoEditTrail
 ** ' **************************************************************************************************/
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;


public partial class OP_PPN_OP_PatientDemographicInfoEditTrail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    EditPreauthBAL objEditPreauthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    #endregion

    #region PUBLIC METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            lblMsg.Text = "";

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
                if (!IsPostBack)
                {
                    dt = new DataTable();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    objEditPreauthBAL = new EditPreauthBAL();
                    dt = objEditPreauthBAL.getAllPatientDemographicInfoTrail(entitycode);
                    if (dt.Rows.Count > 0)
                    {
                        GVFillPatientDemoInfoDraft.DataSource = dt;
                        GVFillPatientDemoInfoDraft.DataBind();

                    }
                    else
                    {

                        lblMsg.Text = "There are no records.";
                        btnExcel.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string searchKey = Convert.ToString(txtSearch.Text.Trim());
            ViewState["SEARCHKEY"] = searchKey;
            string entitycode = Convert.ToString(Session["entitycode"]);
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (txtSearch.Text.ToString().Trim().Length < 3)
            {
                lblMsg.Text = "Please Enter Ref No (min 3 char.) for Update.";
                return;
            }
            if (txtSearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtSearch.Text.Trim()))
            {
                lblMsg.Text = specialCharError + " in Search textbox.";
                return;
            }
            if (searchKey.Length > 2)
            {
                dt = new DataTable();
                objEditPreauthBAL = new EditPreauthBAL();
                dt = objEditPreauthBAL.getPatientDemographicInfoTrail(searchKey, entitycode);
                if (dt.Rows.Count > 0)
                {
                    GVFillPatientDemoInfoDraft.Visible = true;
                    GVFillPatientDemoInfoDraft.DataSource = dt;
                    GVFillPatientDemoInfoDraft.PageIndex = 0;
                    GVFillPatientDemoInfoDraft.DataBind();

                }
                else
                {
                    GVFillPatientDemoInfoDraft.Visible = false;
                    lblMsg.Text = "There are no match records found..";
                }
            }
            else
            {

                lblMsg.Text = "Please enter Ref No, URN or Ration Card No..";
                GVFillPatientDemoInfoDraft.Visible = false;

            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        DataTable oDt = new DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objEditPreauthBAL = new EditPreauthBAL();
            if ( ViewState["SEARCHKEY"] != null)
                oDt = objEditPreauthBAL.getPatientDemographicInfoTrail(Convert.ToString(ViewState["SEARCHKEY"]), entitycode);
            else
                oDt = objEditPreauthBAL.getAllPatientDemographicInfoTrail(entitycode);
            oDt.Columns["Refno"].ColumnName = "Ref No";
            oDt.Columns["Hid"].ColumnName = "Hid";
            oDt.Columns["PayerZone"].ColumnName = "Payer Zone";
            oDt.Columns["URN"].ColumnName = "URN";
            oDt.Columns["FamilyCardNo"].ColumnName = "Family Card No";
            oDt.Columns["CardType"].ColumnName = "Card Type";
            oDt.Columns["UpdateBy"].ColumnName = "Update By";
            oDt.Columns["UpdatedOn"].ColumnName = "Updated On";
            oDt.Columns.Remove("Gender");
            string strBody = new HelperBAL().DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PatientDemographicInfo_AuditTrail.xls");
            Response.Write(strBody);

        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();

        }
    }

    protected void GVFillPatientDemoInfoDraft_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            objEditPreauthBAL = new EditPreauthBAL();
            if ( ViewState["SEARCHKEY"] != null)
                dt = objEditPreauthBAL.getPatientDemographicInfoTrail(Convert.ToString(ViewState["SEARCHKEY"]), entitycode);
            else
                dt = objEditPreauthBAL.getAllPatientDemographicInfoTrail(entitycode);

            GVFillPatientDemoInfoDraft.PageIndex = e.NewPageIndex;
            if (dt.Rows.Count > 0)
            {
                GVFillPatientDemoInfoDraft.DataSource = dt;
                GVFillPatientDemoInfoDraft.DataBind();
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = " There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = " There seems to be an Exception." + ex.ToString();
        }
    }

    #endregion
   
}
