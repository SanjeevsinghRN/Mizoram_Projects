using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Web.UI.WebControls;
using System.Configuration;
public partial class Payer_epaymentbulkupdate : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    ReadCSVFile objReadCSVFile = null;
    EPaymentBAL objEPaymanetBAl = null;
    HelperDateUI objHelperDateUI = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTIONS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            MessageLBL.Text = "";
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
                    DataTable dt1 = new DataTable();
                    string cachekey = "EPaymentBulkUpdate_" + Session.SessionID;
                    if (Cache[cachekey] != null)
                    {
                        dt1 = (DataTable)Cache[cachekey];
                        GridViewUploadPaymentFileListing.DataSource = dt1;
                        GridViewUploadPaymentFileListing.DataBind();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        objHelperDateUI = new HelperDateUI();
        objEPaymanetBAl = new EPaymentBAL();
        string filepath = "";
        string filename = "";
        string id = "";
        string REFNO = "";
        string EFTFIELID = "";
        double amount = 0;
        string transactionDate = "";//from bank side
        string ConfirmedBy = "";
        string remarks = "";
        string mergeREFNO = "";
        string BANKEFTFIELID = "";
        string UserId = "";
        DataTable dt1 = null;
        DataTable dt = null;
        objReadCSVFile = new ReadCSVFile();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string fileextntion = "";
        try
        {
            filepath = ConfigurationManager.AppSettings["multicashLocation"] + "\\";
            if ((FileUpload1.PostedFile != null) && (FileUpload1.PostedFile.ContentLength > 0))
            {
                filename = Path.GetFileName(FileUpload1.PostedFile.FileName);
                fileextntion = Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (filename.Contains("&"))
                {
                    filename = filename.Replace("&", "_");
                }
                if (filename.Contains(" "))
                {
                    filename = filename.Replace(" ", "_");
                }
                if (filename.Contains("'"))
                {
                    filename = filename.Replace("'", "_");
                }
                string SaveLocation = filepath + "_" + filename + "_" + DateTime.Now.ToString("dd-MM-yyyy") + fileextntion;
                FileUpload1.SaveAs(SaveLocation);
            }
            UserId = Convert.ToString(Session["userid"]);
            dt1 = new DataTable();
            dt = objReadCSVFile.ReadFile(filepath, filename, fileextntion);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                id = Convert.ToString(dt.Rows[i][16]);
                amount = Convert.ToDouble(dt.Rows[i][10].ToString());
                if (amount < 0)//need to verification for faild cases 
                {
                    if (id.Length > 2)
                    {
                        transactionDate = Convert.ToString(objHelperDateUI.IndiaToUS(Convert.ToString(dt.Rows[i][3])));

                        //  remarks = Convert.ToString(dt.Rows[i][11]);//need to clear with scb
                        //  if (remarks.Length > 1000)
                        // {
                        //     remarks = remarks.Remove(0, 1000);
                        //  }
                        remarks = "Payment successful !!";
                        if (id.Contains("-"))
                        {
                            string[] field = id.ToString().Split(("-").ToCharArray());
                            REFNO = field[0].ToString().Trim();
                            //if (REFNO.Contains("_"))
                            //{
                            //}
                            //else
                            //{
                            //    if (REFNO.Contains("DEMOH01"))
                            //    {
                            //    }
                            //    else
                            //    {
                            //        REFNO = REFNO.Insert(REFNO.LastIndexOf("H") + 1, "_");
                            //    }
                            //}
                            BANKEFTFIELID = field[1].ToString().Trim();//bank eft id 
                            EFTFIELID = objEPaymanetBAl.GetEFTFILEID(REFNO);
                            if (EFTFIELID.Length > 3)
                            {
                                objEPaymanetBAl.IndConfirmClaimPayment(REFNO, EFTFIELID, UserId, transactionDate, BANKEFTFIELID, remarks, entitycode);
                                mergeREFNO += "'" + REFNO + "',";
                            }
                            else
                            {
                                EFTFIELID = objEPaymanetBAl.GetOtherPaymentEFTFILEID(REFNO);
                                if (EFTFIELID.Length > 3)
                                {
                                    objEPaymanetBAl.IndConfirmClaimOtherPayment(REFNO, EFTFIELID, UserId, transactionDate, BANKEFTFIELID, remarks, entitycode);
                                    mergeREFNO += "'" + REFNO + "',";
                                }
                            }
                        }
                    }
                }
            }
            if (mergeREFNO.Length > 3)
            {
                dt1 = objEPaymanetBAl.GetAllRecord(mergeREFNO.Trim(','));
                if (dt1.Rows.Count > 0)
                {
                    GridViewUploadPaymentFileListing.DataSource = dt1;
                    GridViewUploadPaymentFileListing.DataBind();
                    string cachekey = "EPaymentBulkUpdate_" + Session.SessionID;
                    Cache.Insert(cachekey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(15));
                }
            }
            else
            {
                MessageLBL.Text = "There Is No Data To Show!!";
                string cachekey = "EPaymentBulkUpdate_" + Session.SessionID;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt1 != null)
            {
                dt1.Dispose();
            }
        }
    }
    #endregion

}
