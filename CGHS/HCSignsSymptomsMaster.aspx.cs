using System;
using System.Data;
using System.Web;


public partial class CGHS_HCSignsSymptomsMaster : System.Web.UI.Page
{

    #region PRIVATE FIELDS
    HCSignsSymptomsBAL objHCSignsSymptomsBAL = new HCSignsSymptomsBAL();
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
                ObjectDataSource1.TypeName = "HCSignsSymptomsDt";
                GVSigns.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        GetSignsSymptoms();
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
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.ToString();
        }

    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            TxtSigns.Text = "";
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
                string SignsSymptoms = TxtSigns.Text.ToUpper().Trim(); ;
                string SignsSymptomsId = "";

                if (TxtSigns.Text.Length >= 2)
                {
                    bool isValid = objHCSignsSymptomsBAL.CheckSignsSymptoms(entitycode, SignsSymptoms);
                    if (isValid)
                    {
                        Lblmsg.Text = " The Signs And Symptoms " + TxtSigns.Text + " Already Exists!!";
                        TxtSigns.Text = "";
                    }
                    else
                    {
                        if (BtnType.Equals("Update"))
                        {
                            SignsSymptomsId = GVSigns.SelectedDataKey.Values[0].ToString();
                        }
                        objHCSignsSymptomsBAL.InsertUpdateSignsSymptoms(BtnType, entitycode, SignsSymptoms, userId, SignsSymptomsId);
                        string cachkey = entitycode + "_HCSignsSymptoms";
                        if (Cache[cachkey] != null)
                        {
                            Cache.Remove(cachkey);
                        }
                        Lblmsg.Text = "The Signs And Symptoms " + SignsSymptoms + " Has Been " + BtnType + "d !!";
                        BtnSaveUpdate.Text = "Save";
                    }
                }
                GetSignsSymptoms();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            TxtSigns.Text = "";
        }
    }

    protected void GVSigns_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtSigns.Text = GVSigns.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    #endregion

    #region PRIVATE METHODS
    private void GetSignsSymptoms()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = "";
            cachkey = entitycode + "_HCSignsSymptoms";

            if (Cache[cachkey] == null)
            {
                dt = objHCSignsSymptomsBAL.GetSignsSymptoms(entitycode);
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
            Lblmsg.Text = "There seems to be a Network Problem !!" + ex.ToString();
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

    public bool FinalValidation()
    {
        if (TxtSigns.Text.Trim().Length < 3)
        {
            Lblmsg.Text = "Please Enter Signs And Symptoms !!";
            return false;
        }
        else
        {
            return true;
        }
    }
    #endregion
}
