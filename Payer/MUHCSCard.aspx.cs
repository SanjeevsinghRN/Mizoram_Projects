using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RN.CLAIM_COMMON;
using System.Globalization;
using System.Configuration;
using System.IO;
using iTextSharp.text.html.simpleparser;

public partial class Payer_MUHCSCard : System.Web.UI.Page
{
    HelperBAL objHelperBAL = null;
    MemberBAL objMemberBAL = null;
    DownloadBAL fBAL = new DownloadBAL();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    string uploadFolder = ConfigurationManager.AppSettings["MemberPhotoUploadPath"];
    protected void Page_Load(object sender, EventArgs e)
    {

        objHelperBAL = new HelperBAL();
        objMemberBAL = new MemberBAL();
        try
        {
            // DataTable dt = null;
            if (!IsPostBack)
            {
                if (Request.QueryString["memberid"] != null)
                {
                    string memberid = QueryStringModule.DecryptParam("memberid", Convert.ToString(Request.QueryString["memberid"]));
                  
                    DataTable dt = new DataTable();
                    dt = Session["BlocklistMembers"] as DataTable;
                    if (dt.Rows.Count > 0 && !string.IsNullOrEmpty(memberid))
                    {
                        DataView dv = new DataView(dt);
                        dv.RowFilter = "MEMBER_ID = '" + memberid + "'";
                        if (dv.Count > 0)
                        {
                            lblName.Text = dv[0]["Member_Name"].ToString();
                            DateTime dob;
                            string dobStr = dv[0]["DOB"].ToString();
                            if (DateTime.TryParseExact(dobStr, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
                            {
                                lblYOB.Text = dob.Year.ToString();
                            }
                            else
                            {
                                lblYOB.Text = dobStr;
                            }
                            lblGender.Text = dv[0]["GENDER"].ToString();
                            if (dv.Table.Columns.Contains("BeneficiaryTypeName"))
                            {                                
                                lblType.Text = dv[0]["BeneficiaryTypeName"].ToString();
                            }
                            else
                            {
                                lblType.Text = "";
                            }
                                lblMUHCSID.Text = dv[0]["MUCHS_ID"].ToString();
                            lblABHANumber.Text = string.Empty;//dv[0]["MEMBER_NAME"].ToString();
                            if (dv.Table.Columns.Contains("Catagory"))
                            {
                                lblCategory.Text = dv[0]["Catagory"].ToString();
                            }
                            else
                            {
                                lblCategory.Text = "";
                            }
                            if (!string.IsNullOrWhiteSpace(dv[0]["Photo_File"].ToString()))
                            {
                                //object photoObj = dv[0]["Photo_File"];
                                //if (photoObj != DBNull.Value)
                                //{
                                //    if (photoObj is byte[])
                                //    {
                                //        byte[] photoBytes = (byte[])photoObj;
                                //        string base64 = Convert.ToBase64String(photoBytes);
                                //        string imgSrc = "data:image/gif;base64," + base64;
                                //        img1.Src = imgSrc;
                                //    }
                                //    else if (photoObj is string)
                                //    {
                                //        string base64Str = photoObj.ToString();
                                //        if (!string.IsNullOrWhiteSpace(base64Str))
                                //        {
                                //            string imgSrc = "data:image/gif;base64," + base64Str;
                                //            img1.Src = imgSrc;
                                //        }
                                //        else
                                //        {
                                //            img1.Src = "../NewUI_V4/img/user.png";
                                //        }
                                //    }
                                //    else
                                //    {
                                //        img1.Src = "../NewUI_V4/img/user.png";
                                //    }
                                //}
                                string photoFileName = dv[0]["Photo_File"].ToString(); 
                                string fullPath = Path.Combine(uploadFolder, photoFileName);

                                if (File.Exists(fullPath))
                                {
                                    byte[] imageBytes = File.ReadAllBytes(fullPath);
                                    string base64Str = Convert.ToBase64String(imageBytes);
                                    string imageDataUrl = "data:image/png;base64," + base64Str;
                                    img1.Src = imageDataUrl;
                                }
                                else
                                {
                                    img1.Src = "../NewUI_V4/img/user.png";
                                }

                                //byte[] photoBytes = (byte[])dv[0]["Photo"];
                                //string base64 = Convert.ToBase64String(photoBytes);
                                //string imgSrc = String.Format("data:image/gif;base64,{0}", base64);
                                //img1.Src = imgSrc;
                            }
                            else
                            {
                                img1.Src = "../NewUI_V4/img/user.png";
                            }
                        }
                    }
                  
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }
    private bool FetchMemberEnrollmentDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "MUHCS", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }

}