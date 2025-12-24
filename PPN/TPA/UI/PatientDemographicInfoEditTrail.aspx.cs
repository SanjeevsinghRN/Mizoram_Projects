/*'**************************************************************************************************
'   File Name			: PatientDemographicInfoEditTrail.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 29/10/2012  
'   Summary				: PatientDemographicInfoEditTrail Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 29/10/2012           Shyjith KV               Page design and technical design
 * 30/10/2012           Raj Kumar Sharma         Incorporated Audit Trail for PatientDemographicInfoEditTrail
 * 02/11/2012           Shyjith KV               Code Review
 * ' **************************************************************************************************/
/*'**************************************************************************************************
 * Code Review Comments
 * 02/11/2012           Database Connection,Command,DataAdapter object need to declare in corresponding DAL class
 ** ' **************************************************************************************************/

using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_TPA_UI_PatientDemographicInfoEditTrail : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    #region PUBLIC EVENTS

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
                        dt = PreauthDraftBAL.getAllPatientDemographicInfoTrail(entitycode);
                        if (dt.Rows.Count > 0)
                        {
                            GVFillPatientDemoInfoDraft.DataSource = dt;
                            GVFillPatientDemoInfoDraft.DataBind();
                        }
                        else
                        {
                            //If by default Audit Trail is empty then also it shows this msg
                            lblMsg.Text = "There are no records to display..";
                        } 
                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team !!" + ex.ToString();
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
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            string searchKey = Convert.ToString(txtSearch.Text.Trim());
            ViewState["SEARCHKEY"] = searchKey;
            string entitycode = Convert.ToString(Session["entitycode"]);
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
            if (searchKey.Length > 2 && searchKey != null)
            {
                dt = new DataTable();
                dt = PreauthDraftBAL.getPatientDemographicInfoTrail(searchKey, entitycode);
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
                    lblMsg.Text = "There are no records to display..";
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
            lblMsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please Inform the IT Team !!" + ex.ToString();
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
            if (Convert.ToString(ViewState["SEARCHKEY"]).Length > 0 && ViewState["SEARCHKEY"] !=null)
                oDt = PreauthDraftBAL.getPatientDemographicInfoTrail(Convert.ToString(ViewState["SEARCHKEY"]), entitycode);
            else
                oDt = PreauthDraftBAL.getAllPatientDemographicInfoTrail(entitycode);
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
            lblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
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
            
            if (Convert.ToString(ViewState["SEARCHKEY"]).Length > 0 && ViewState["SEARCHKEY"] != null)
                dt = PreauthDraftBAL.getPatientDemographicInfoTrail(Convert.ToString(ViewState["SEARCHKEY"]), entitycode);
            else
                dt = PreauthDraftBAL.getAllPatientDemographicInfoTrail(entitycode);
           
            GVFillPatientDemoInfoDraft.PageIndex = e.NewPageIndex;
            if (dt.Rows.Count > 0)
            {
                GVFillPatientDemoInfoDraft.DataSource = dt;
                GVFillPatientDemoInfoDraft.DataBind();
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text =  " There seems to be problem in Network Connectivity. Please try again." + ex.ToString() ;
        }
        catch (Exception ex)
        {
            lblMsg.Text = " There seems to be an Exception.  !! "+ ex.ToString() ;
        }
    }

    #endregion
   
}
