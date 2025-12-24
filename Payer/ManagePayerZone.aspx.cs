/*'**************************************************************************************************
'   File Name			: ManagePayerZone.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Master Zone
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *   06/04/2011           Shilpa                  Code Managebility to 3 tier architecture
 *  21/06/2011           Amit Dixit              Convert Oracal To Oledb 
**************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class Payer_ManagePayerZone : System.Web.UI.Page
{
    #region PRIVATE FIELD
     ZoneBAL ObjZoneBal = new ZoneBAL();
    Aff_ZoneBO objZoneBo = new Aff_ZoneBO();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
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
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    TxtZone.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    Fillzonedetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        DataTable Gdt = null;
        bool isUpdate = false;
        bool isDuplicate = false;
        string payerzone = "";
        try
        {
            if (TxtZone.Text.Trim().Length > 2)
            {
                string specialCharError = "";
                HelperBAL objHelperBAL = new HelperBAL();
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (TxtZone.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtZone.Text.Trim()))
                {
                    Lblmsg.Text = specialCharError + " in Payer Zone.";
                    return;
                }

                payerzone = TxtZone.Text.Trim().ToUpper();
                if (payerzone.Contains("|"))
                {
                    payerzone = payerzone.Replace("|", "");
                }
                if (payerzone.Length > 2)
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string entityname = Convert.ToString(Session["entityname"]);
                    string Cachekey = "Entity_Payerzone" + Session.SessionID;
                    if (Cache[Cachekey] == null)
                    {
                        Fillzonedetails();
                    }
                    Gdt = (DataTable)Cache[Cachekey];

                    foreach (DataRow Grow in Gdt.Rows)
                    {
                        if (Grow[0].ToString().Equals(entitycode))
                        {
                            isUpdate = true;
                            if (Grow[2].ToString().ToUpper().Equals(payerzone))
                            {
                                isDuplicate = true;
                                break;
                            }
                        }
                    }
                    if (isDuplicate)
                    {
                        Lblmsg.Text = "Payer Zone '" + payerzone + "' is already Added to " + entityname + ".";
                    }
                    else
                    {
                        if (payerzone.Length > 2000)
                        {
                            payerzone = payerzone.Substring(0, 2000);
                        }
                        objZoneBo.ZoneName = payerzone;
                        objZoneBo.PayerCode = entitycode;
                        objZoneBo.Type = isUpdate;

                        ObjZoneBal.SaveZone(objZoneBo);
                        Fillzonedetails();
                        Lblmsg.Text = "Payer Zone " + payerzone + " has been added to " + entityname + ".";
                        ObjZoneBal.GetAffZone();
                    }
                }
                else
                {
                    Lblmsg.Text = "Please Enter Payer Zone.";
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Payer Zone.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResetFields();", true);
        }
    }

    protected void GV_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "Entity_Payerzone" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                Fillzonedetails();
            }
            dt = (DataTable)Cache[Cachekey];
            GridView1.PageIndex = e.NewPageIndex;
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitycode = GridView1.SelectedRow.Cells[1].Text;
        string Del_payerzone = GridView1.SelectedRow.Cells[2].Text;
        string Cachekey = "Entity_Payerzone" + Session.SessionID;
        DataTable Gdt = null;
        string payerzone = "";
        try
        {
            if (Cache[Cachekey] == null)
            {
                Fillzonedetails();
            }
            Gdt = (DataTable)Cache[Cachekey];

            foreach (DataRow Grow in Gdt.Rows)
            {
                if (Grow[0].ToString().Equals(entitycode))
                {
                    if (!Grow[2].ToString().Equals(Del_payerzone))
                    {
                        payerzone += "|" + Grow[2].ToString();
                    }
                }
            }
            payerzone = payerzone.Trim('|');

            objZoneBo.PayerCode = entitycode;
            objZoneBo.ZoneName = payerzone.Trim('|');


            ObjZoneBal.DeleteZone(objZoneBo);
            Fillzonedetails();
            Lblmsg.Text = "Payer Zone " + Del_payerzone + " has been Deleted.";

            ObjZoneBal.GetAffZone();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
        }
    }

    protected void GV_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[3].Controls[0];
                string zonename = e.Row.Cells[2].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Payer Zone " + zonename + " ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHOD
    private void Fillzonedetails()
    {
        DataTable globalDataTable = new DataTable();
        string query_main = "";
        string userRole = Session["userrole"].ToString().Trim();
        string entitycode = Convert.ToString(Session["entitycode"]);

        objZoneBo.PayerCode = entitycode;
        try
        {
            globalDataTable = ObjZoneBal.Fillzonedetails(objZoneBo);

            string Cachekey = "Entity_Payerzone" + Session.SessionID;
            DataTable DistDt = globalDataTable.Clone();
            string[] zonename = null;
            DataRow grow = null;
            foreach (DataRow Grow in globalDataTable.Rows)
            {
                zonename = Grow[2].ToString().Split('|');
                Array.Sort((Array)zonename);
                for (int i = 0; i < zonename.Length; i++)
                {
                    grow = DistDt.NewRow();
                    grow["ENTITYCODE"] = Grow[0].ToString();
                    grow["entityname"] = Grow[1].ToString();
                    grow["ZONENAME"] = zonename[i];
                    DistDt.Rows.Add(grow);
                }
            }
            Cache.Insert(Cachekey, DistDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            GridView1.DataSource = DistDt;
            GridView1.DataBind();
            if (DistDt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
    }

    protected void GVRoomType_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string Cachekey = "Entity_Payerzone" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                Fillzonedetails();
            }
            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridView1.DataSource = dv;
            GridView1.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }
    #endregion
}
