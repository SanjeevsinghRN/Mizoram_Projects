using System;
using System.Data;
using System.Web;

public partial class CGHS_HCOprationProcedureMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HCOprationProcedureMasterBAL objOprationBAL = new HCOprationProcedureMasterBAL();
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
                ObjectDataSource1.TypeName = "HCOprationProcedureMasterDt";
                GVOpProcedure.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userrole"]);
                    if ((userrole.Contains("Manager")) || (userrole.Contains("HealthCamp")) || (userrole.Contains("Finance")) || (userrole.Contains("Power")))
                    {
                        GetOpProcedure();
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
            TxtOpProcedure.Text = "";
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
                string OpProcdure = TxtOpProcedure.Text.ToUpper().Trim(); ;
                string OpProcdureID = "";

                if (OpProcdure.Length >= 2)
                {
                    bool isValid = objOprationBAL.CheckOpProcedure(entitycode,OpProcdure);
                    if (isValid)
                    {
                        Lblmsg.Text = " The Opration Procedure " + OpProcdure + " Already Exists!!";
                        TxtOpProcedure.Text = "";
                    }
                    else
                    {
                        if (BtnType.Equals("Update"))
                        {
                            OpProcdureID = GVOpProcedure.SelectedDataKey.Values[0].ToString();
                        }
                        objOprationBAL.InsertUpdateOpProcedure(BtnType, entitycode, OpProcdure, userId, OpProcdureID);
                        string cachkey = entitycode + "_HCOpProcedure";
                        if (Cache[cachkey] != null)
                        {
                            Cache.Remove(cachkey);
                        }
                        Lblmsg.Text = "The Opration Procedure " + OpProcdure + " Has Been " + BtnType + "d !!";
                        BtnSaveUpdate.Text = "Save";
                    }
                }
                GetOpProcedure();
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
            TxtOpProcedure.Text = "";
        }
    }

    protected void GVOpProcedure_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            TxtOpProcedure.Text = GVOpProcedure.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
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
    private void GetOpProcedure()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = "";
            cachkey = entitycode + "_HCOpProcedure";

            if (Cache[cachkey] == null)
            {
                dt = objOprationBAL.GetOpProcedure(entitycode);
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
        if (TxtOpProcedure.Text.Trim().Length < 3)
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
