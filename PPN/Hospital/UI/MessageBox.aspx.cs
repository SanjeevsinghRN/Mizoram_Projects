using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Chatroom : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuthBAL = null;
    public string refno;   
    public String message= "";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                refno = Request.QueryString["refno"].ToString();
                string userid = Session["userid"].ToString();
                string getview = Session["getview"].ToString();
                if (!IsPostBack)
                {
                    objPreAuthBAL = new PreAuthBAL();

                    try
                    {
                        // string statusquery = "select mailstatus,lastpostedby from " + getview + "  where refno=?";

                        string[] strArr1 = new string[2];
                        strArr1 = objPreAuthBAL.mailstatus(getview, refno);
                        String status = strArr1[0].ToString();
                        String lastpost = strArr1[1].ToString();

                        if (status.Equals("new") && lastpost.CompareTo(Session["userid"].ToString()) == 1 || lastpost.CompareTo(Session["userid"].ToString()) == -1)
                        {
                            objPreAuthBAL = new PreAuthBAL();
                            objPreAuthBAL.Updatepatientinfodetails(refno);
                        }


                        string[] strArr = new string[5];
                        strArr = objPreAuthBAL.Patientinfodetails(getview, refno);
                        PatientNameLBL.Text = strArr[0].ToString();
                        HospnameLBL.Text = strArr[1].ToString();
                        TPAnameLBL.Text = strArr[2].ToString();
                        TPAidLBL.Text = strArr[3].ToString();
                        refnoLBL.Text = strArr[4].ToString();

                        MessageBox();

                    }
                    catch (System.Exception ex)
                    {
                        Response.Write("ERROR" + ex.Message);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            objPreAuthBAL = null;
        }
    
    }       

    protected void submitbutton_Click(object sender, ImageClickEventArgs e)
    {

        objPreAuthBAL = new PreAuthBAL();
        refno = refnoLBL.Text;
        string message = Message_entry.Text.ToString();
        string date = DateTime.Now.ToString();
        string Username = Session["userid"].ToString();      
        try
        {
            objPreAuthBAL.InsertMessageboxDetails(refno, message, Username);
            objPreAuthBAL.UpdateMessageboxDetails(Username, refno);          
            MessageBox();
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
         finally
        {
            objPreAuthBAL = null;
            Message_entry.Text = "";
        }       

    }

    protected void cancelbutton_Click(object sender, ImageClickEventArgs e)
    {
        Server.Transfer("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
    }
    #endregion

    #region PRIVATE METHODS
    public void MessageBox()
    {
        objPreAuthBAL = new PreAuthBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreAuthBAL.messagebox(refno);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        finally
        {
            objPreAuthBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }

    }
    #endregion
}
