/*'**************************************************************************************************
'   File Name			: OP_DetailedTrail.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: OP_DetailedTrail Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 26/10/2012           Santhosh                 Initial webform and Logic Design for OP_DetailedTrail.
 * 26/10/2012           Santhosh                 Coding. 
' **************************************************************************************************/
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class OP_CGHS_OP_DetailedTrail : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPClaimsBAL objOPClaimsBAL = null;
    OPPreAuthBAL objOPPreAuthBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objOPClaimsBAL = new OPClaimsBAL();
        objOPPreAuthBAL = new OPPreAuthBAL();
        string type = "";
        DataTable dt = null;
        try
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
                if (!IsPostBack)
                {
                    if (Request.QueryString["refno"] != null)
                    {
                        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);  ;
                        LBLRefId.Text = refno;
                        if (Request.QueryString["type"] != null)
                        {
                            type = Convert.ToString(QueryStringModule.DecryptParam("type", Request.QueryString["type"]) );
                        }
                        dt = new DataTable();
                        if (type.Equals("C"))
                        {
                            LblPreauthClaim.Text = "Claims";
                            dt = objOPClaimsBAL.FillHsTransactionTrailDetailClaims(refno);
                        }
                        else
                        {
                            string entitycode = Convert.ToString(Session["entitycode"]);
                            LblPreauthClaim.Text = "Preauth";
                            dt = objOPPreAuthBAL.FillHsTransactionTrailDetail(refno);
                        }

                        if (dt.Rows.Count > 0)
                        {
                            DetailTTGridView.DataSource = dt;
                            DetailTTGridView.DataBind();

                            DataRow row = dt.Rows[0];
                            lblHospname.Text = row["DCNAME"].ToString();
                            lblpname.Text = row["PR_NAME"].ToString();
                            lbltpa.Text = row["PR_TPA"].ToString();
                        }
                        else
                        {
                            LBLRefId.Text = "Refno Is Invalid !!";
                        }
                    }
                    else
                    {
                        LBLRefId.Text = "Refno Is Invalid !!";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LBLRefId.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LBLRefId.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objOPClaimsBAL = null;
            objOPPreAuthBAL = null;
        }
    }
    #endregion
}
