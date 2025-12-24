using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web;
using System.Web.UI.WebControls;

public partial class LabSync_TriggerMaster : System.Web.UI.Page
{
    TriggerMasterBAL MandatoryTriggerMasterBALobj = null;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "TriggerMasterData";
                grdTrigger.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    BindGrid();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !! " + ex.ToString();
        }
    }

    private void BindGrid()
    {

        MandatoryTriggerMasterBALobj = new TriggerMasterBAL();
        try
        {
            DataTable dt = new DataTable();
            //dt = MandatoryFieldMasterBALobj.FillGrid(webformid, entitycode);

            dt = MandatoryTriggerMasterBALobj.FillGrid();
            string cachekey = "triggerMaster_" + Convert.ToString(Session.SessionID);
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No items to show !!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (MandatoryTriggerMasterBALobj != null) MandatoryTriggerMasterBALobj = null;
        }
    }

    protected void grdTrigger_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ENABLED"));
                LinkButton link2 = (LinkButton)e.Row.FindControl("lnkmandaotory");
                link2.CommandArgument = Convert.ToString(e.Row.RowIndex);
                if (status.Equals("Y"))
                {
                    link2.Text = "Disable";
                }
                else
                {
                    link2.Text = "Enable";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
    }

    protected void grdTrigger_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        string message = "";

        try
        {
            if (e.CommandName == "Mandatory_Enable")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                LinkButton billstatus = (LinkButton)grdTrigger.Rows[index].FindControl("lnkmandaotory");
                string triggerId = Convert.ToString(grdTrigger.DataKeys[index].Values["TRIGGERID"]);
                string webControlID = Convert.ToString(grdTrigger.Rows[index].Cells[1].Text);

                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                string status = billstatus.Text.Equals("Enable") ? "Y" : "N";
                string ipAddress = Request.UserHostAddress; // Get the user's IP address

                MandatoryTriggerMasterBALobj = new TriggerMasterBAL();

                try
                {
                    // Call the updated method with the new parameters
                    MandatoryTriggerMasterBALobj.UpdateMandatoryFlag(triggerId, status, userid, DateTime.Now, ipAddress);
                    BindGrid(); // Rebind the GridView to reflect changes
                    Lblmsg.Text = "Mandatory flag updated successfully!";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "Error updating flag: " + ex.Message;
                }

                 message = string.Format("Mandatory validation has been {0} for {1}",
     status.Equals("Y") ? "Enabled" : "Disabled", webControlID);

            }

            Lblmsg.Text = message;

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception! " + ex.ToString();
        }
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        // string triggerId = "YourLogicToGenerateID"; // Implement your logic to generate or retrieve the Trigger ID
        string triggerName = txtTriggername.Text.Trim();
        string isMandatory = "Y";
        string updatedBy = Session["userid"] != null ? Session["userid"].ToString() : "Unknown";

        TriggerMasterBAL triggerMasterBAL = new TriggerMasterBAL();

        try
        {

            triggerMasterBAL.SaveDetails(triggerName, isMandatory, updatedBy);


            Lblmsg.Text = "Trigger saved successfully!";


            txtTriggername.Text = string.Empty;


            BindGrid();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "HttpException: " + ex.Message + " Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Exception: " + ex.Message + " Please inform the IT Team.";
        }
    }

}
