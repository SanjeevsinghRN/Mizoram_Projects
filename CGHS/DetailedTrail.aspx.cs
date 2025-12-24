using System;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class CGHS_DetailedTrail : System.Web.UI.Page
{
   #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    #endregion

   #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        objPreAuthBAL = new PreAuthBAL();
        string type = "";
        DataTable dt = null;
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    string refno = Request.QueryString["refno"].ToString();
                    LBLRefId.Text = refno;
                    if (Request.QueryString["type"] != null)
                    {
                        type = Convert.ToString(Request.QueryString["type"]);
                    }
                    dt = new DataTable();
                    if (type.Equals("C"))
                    {
                        LblPreauthClaim.Text = "Claims";
                        dt = objClaimsBAL.FillHsTransactionTrailDetailClaims(refno);
                    }
                    else
                    {
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            LblPreauthClaim.Text = "Intimation";
                        }
                        else
                        {
                            LblPreauthClaim.Text = "Preauth";
                        }
                        dt = objPreAuthBAL.FillHsTransactionTrailDetail(refno);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        DetailTTGridView.DataSource = dt;
                        DetailTTGridView.DataBind();

                        DataRow row = dt.Rows[0];
                        lblHospname.Text = row["HOSPNAME"].ToString();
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
            objClaimsBAL = null;
            objPreAuthBAL = null;
        }
    }
    #endregion
}
