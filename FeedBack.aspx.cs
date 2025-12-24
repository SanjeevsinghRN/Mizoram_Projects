using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FeedBack : System.Web.UI.Page
{
    WellnessBAL objWellnessBAL = new WellnessBAL();
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    string WEBAPI = ConfigurationManager.AppSettings["APIURL"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
               // AATFillZone();
                getAffHospitals();
                ddlHospDC.SelectedValue = "Private";
                ddlHospDC.Enabled = false;
            }
            catch (Exception ex)
            {
                // Handle or log the exception
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtURN_Number.Text.Trim()))
            {
                // Create the feedback object
                var feedback = new
                {
                    URN_Number = txtURN_Number.Text,
                    AADHAAR_Number = txtaadhaar.Text,
                    Mobile_Number = txtMobile.Text,
                    Beneficiary_Name = Beneficiary.Text,
                    Beneficiary_Ref_Number = txtBeneficiaryref.Text,
                    Ration_Card_Number = txtRationCard.Text,
                    Hospital_Name = ddlHospname.SelectedValue,
                    Ownership_Type = ddlOwnership.SelectedValue,
                    Hospital_DC = ddlHospDC.SelectedValue,
                    Hospital_District = ddlhospDist.SelectedValue,
                    Beneficiary_District = ddlBenDist.SelectedValue,
                    Email = txtEmail.Text,
                    Treatment_Quality = Convert.ToInt32(ddltreQuality.SelectedValue),
                    Healthcare_Rating = GetRating("healthcareRating"),
                    Muchs_Rating = GetRating("muchsRating"),
                    Staff_Courteous = RadEligibility.SelectedValue,
                    Access_Ease = Convert.ToInt32(ddlmuchusfac.SelectedValue),
                    Additional_Comments = txtWadh.Value.ToString()
                };

                // Serialize the feedback object to JSON
                string jsonData = JsonConvert.SerializeObject(feedback);

                // Define the URL of the API
                string apiUrl = string.Format(WEBAPI + "/api/Feedback/SubmitFeedback");

                // Call the PostRequest method to send the data
                string response = PostRequest(apiUrl, jsonData);

                // Optionally handle the response (e.g., check if it indicates success)
                if (!string.IsNullOrEmpty(response))
                {
                    Response.Write("<script>alert('Feedback submitted successfully!');</script>");

                    // Clear all input fields
                    ClearFields();
                }
                else
                {
                    Response.Write("<script>alert('Error submitting feedback. Please try again.');</script>");
                }
            }

            else
            {
                Response.Write("<script>alert('Please Enter URN Number.');</script>");
                ClearFields();
            }
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
    }

    // Method to clear all fields
    private void ClearFields()
    {
        txtURN_Number.Text = string.Empty;
        txtaadhaar.Text = string.Empty;
        txtMobile.Text = string.Empty;
        Beneficiary.Text = string.Empty;
        txtBeneficiaryref.Text = string.Empty;
        txtRationCard.Text = string.Empty;
        ddlHospname.SelectedIndex = 0; // Select default "Select Hospital"
        ddlOwnership.SelectedIndex = 0; // Select default
        ddlHospDC.SelectedIndex = 0; // Select default
        ddlhospDist.SelectedIndex = 0; // Select default
        ddlBenDist.SelectedIndex = 0; // Select default
        txtEmail.Text = string.Empty;
        ddltreQuality.SelectedIndex = 0; // Select default
                                         // Clear other dropdowns and controls as necessary
        txtWadh.Value = string.Empty; // If this is a textarea or similar
        RadEligibility.ClearSelection(); // Clear the selected radio button
        ddlmuchusfac.SelectedIndex = 0; // Select default
    }


    private int GetRating(string name)
    {
        try
        {
            var rating = Request.Form[name];
            return string.IsNullOrEmpty(rating) ? 0 : Convert.ToInt32(rating);
        }
        catch (Exception ex)
        {
            // Handle or log the exception
            return 0; // Default rating if there's an error
        }
    }

    private void getAffHospitals()
    {
        DataTable hospDT = new DataTable();
        try
        {
            hospDT = objNewEntityBAL.GetALLHospitals();
            ddlHospname.DataSource = hospDT;
            ddlHospname.DataTextField = Convert.ToString(hospDT.Columns[1]);
            ddlHospname.DataValueField = Convert.ToString(hospDT.Columns[0]);
            ddlHospname.DataBind();
            ddlHospname.Items.Insert(0, "Select Hospital");
            ddlHospname.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
    }

    private void AATFillZone()
    {
        DataTable getAffAATdT = null;
        try
        {
            ddlhospDist.Items.Clear();
            if (Cache["AATAffZone"] == null)
            {
                objWellnessBAL.GetAATAffZone();
            }
            getAffAATdT = (DataTable)Cache["AATAffZone"];
            ddlhospDist.DataSource = getAffAATdT;
            ddlhospDist.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlhospDist.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlhospDist.DataBind();
            ddlhospDist.Items.Insert(0, "Select District");

            ddlBenDist.DataSource = getAffAATdT;
            ddlBenDist.DataTextField = Convert.ToString(getAffAATdT.Columns[1]);
            ddlBenDist.DataValueField = Convert.ToString(getAffAATdT.Columns[0]);
            ddlBenDist.DataBind();
            ddlBenDist.Items.Insert(0, "Select District");
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
    }

    private string PostRequest(string url, string jsonData)
    {
        string result = string.Empty;
        HttpWebResponse response = null;
        HttpWebRequest request;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json"; // Set the content type to JSON
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/81.0.4044.138 Safari/537.36";

            // Write the JSON data to the request stream
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(jsonData);
                streamWriter.Flush();
            }

            // Send the request and get the response
            var task = Task.Run(() =>
            {
                response = (HttpWebResponse)request.GetResponse();
                using (Stream dataStream = response.GetResponseStream())
                {
                    if (dataStream != null)
                    {
                        using (StreamReader reader = new StreamReader(dataStream))
                        {
                            result = reader.ReadToEnd();
                        }
                    }
                }
            });

            if (!task.Wait(TimeSpan.FromSeconds(180)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
        finally
        {
            if (response != null)
                response.Close();
        }
        return result;
    }

    private string GetRequest(string url)
    {
        string Result = string.Empty;
        HttpWebResponse response = null;
        HttpWebRequest request;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/81.0.4044.138 Safari/537.36";
            var task = Task.Run(() =>
            {
                response = (HttpWebResponse)request.GetResponse();
                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                Result = reader.ReadToEnd();
            });
            if (!task.Wait(TimeSpan.FromSeconds(180)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
        finally
        {
            if (response != null)
                response.Close();
        }
        return Result;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        DataTable dtSearch = null;
        try
        {
            // Assuming txtURN_Number is the TextBox where the user enters the URN
            if (!string.IsNullOrEmpty(txtURN_Number.Text.Trim()))
            {
                string response = GetSearchDetail(txtURN_Number.Text.Trim());
                dtSearch = JsonConvert.DeserializeObject<DataTable>(response);
                if (dtSearch != null && dtSearch.Rows.Count > 0)
                {
                    DataRow row = dtSearch.Rows[0];

                    // Populate the form fields with data
                    txtaadhaar.Text = row["AADHAR_CARD_NO"].ToString();
                    txtMobile.Text = row["MEMB_MOB"].ToString();
                    Beneficiary.Text = row["MEMBERNAME"].ToString();
                    txtBeneficiaryref.Text = row["REFNO"].ToString();
                    txtRationCard.Text = row["IDCARD_NO"].ToString();
                    string hospitalCode = row["HOSPCODE"].ToString();

                    ListItem matchingItem = ddlHospname.Items.Cast<ListItem>()
                        .FirstOrDefault(item => item.Value.Equals(hospitalCode, StringComparison.OrdinalIgnoreCase));

                    if (matchingItem != null)
                    {
                        ddlHospname.SelectedValue = matchingItem.Value;
                    }
                    else
                    {
                        ddlHospname.SelectedIndex = 0;
                    }
                    ddlOwnership.Items.Clear();

                    string ownerType = row["OWNERTYPE"].ToString();
                    ddlOwnership.Items.Add(new ListItem(ownerType, ownerType));
                    ddlOwnership.Items.Insert(0, "Select");
                    ddlOwnership.Items[0].Value = "0";
                    ddlOwnership.SelectedValue = ownerType;

                    string MEMB_DISTRICT = row["MEMB_DISTRICT"].ToString();
                    ddlBenDist.Items.Add(new ListItem(MEMB_DISTRICT, MEMB_DISTRICT));
                    ddlBenDist.Items.Insert(0, "Select");
                    ddlBenDist.Items[0].Value = "0";
                    ddlBenDist.SelectedValue = MEMB_DISTRICT;

                    ddlhospDist.Items.Add(new ListItem(MEMB_DISTRICT, MEMB_DISTRICT));
                    ddlhospDist.SelectedValue = MEMB_DISTRICT;
                    ddlhospDist.Items.Insert(0, "Select");
                    ddlhospDist.Items[0].Value = "0";
                    txtEmail.Text = row["PR_MAILID"].ToString();
                }
                else
                {
                    string script = string.Format("<script>alert('No Record Found for {0}');</script>", txtURN_Number.Text.Trim());
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", script, false);
                    ClearFields();
                }
            }
            else
            {
                Response.Write("<script>alert('Please Enter URN Number.');</script>");
                ClearFields();
            }
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
    }

    public string GetSearchDetail(string URN_Number)
    {
        string responseJson = string.Empty;
        try
        {
            string uri = string.Format(WEBAPI + "/api/Feedback/GetSearchDetail?URN_Number={0}", URN_Number);
            responseJson = GetRequest(uri);
        }
        catch (Exception ex)
        {
            // Handle or log the exception
        }
        return responseJson;
    }
}
