using System;
using System.Data;
using System.Web;


public partial class CGHS_HCChiefComplaintMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HCChiefComplaintMasterBAL objHCChiefComplaintBAL = new HCChiefComplaintMasterBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string logOutURL = "~/hConnect/SessionExpiredhCon.htm";
            if (Session["userid"] == null)
            {
                Response.Redirect(logOutURL);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HCChiefComplaintDt";
                GVChiefComplaint.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        GetChiefComplaint();
                    }
                    else
                    {
                        Response.Redirect(logOutURL);
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }

    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtChiefComplaint.Text = "";
            BtnSaveUpdate.Text = "Save";
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                string BtnType = BtnSaveUpdate.Text.Trim();
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userId = Convert.ToString(Session["userid"]);
                string ChiefComplaint = TxtChiefComplaint.Text.ToUpper().Trim();
                string ChiefComplaintId= "";
               
                if (TxtChiefComplaint.Text.Length >= 2)
                {
                    bool isValid = objHCChiefComplaintBAL.CheckChiefComplaint(entitycode,ChiefComplaint);
                    if (isValid)
                    {
                        Lblmsg.Text = "Chief Complaint " + TxtChiefComplaint.Text + " Already Exists!!";
                        TxtChiefComplaint.Text = "";
                    }
                    else
                    {
                        if (BtnType.Equals("Update"))
                        {
                            ChiefComplaintId = GVChiefComplaint.SelectedDataKey.Values[0].ToString();
                        }
                        objHCChiefComplaintBAL.InsertUpdateChiefComplaint(BtnType, entitycode, ChiefComplaint, userId, ChiefComplaintId);
                        string cachkey = entitycode + "_HCChiefComplaint";
                        if (Cache[cachkey] != null)
                        {
                            Cache.Remove(cachkey);
                        }
                        Lblmsg.Text = "The Chief Complaint " + ChiefComplaint + " Has Been " + BtnType + "d !!";
                        BtnSaveUpdate.Text = "Save";
                    }
                }
                GetChiefComplaint();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            TxtChiefComplaint.Text = "";
        }
    }

    protected void GVChiefComplaint_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtChiefComplaint.Text = GVChiefComplaint.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void GetChiefComplaint()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = "";
            cachkey = entitycode + "_HCChiefComplaint";
            
            if (Cache[cachkey] == null)
            {
                dt = objHCChiefComplaintBAL.GetChiefComplaint(entitycode);
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item To Show !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    public bool FinalValidation()
    {
        if (TxtChiefComplaint.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Chief Complaint !!";
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion
}
