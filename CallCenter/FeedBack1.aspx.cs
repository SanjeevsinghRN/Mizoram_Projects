using System;
using System.Web.UI;

public partial class CallCenter_FeedBack : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string rating = Request.Form["rating"]; // Get the selected rating
        // Process the rating (save to database, send email, etc.)
        Response.Write("<script>alert('Thank you for your feedback! You rated us " + rating + " stars.');</script>");
    }
}
