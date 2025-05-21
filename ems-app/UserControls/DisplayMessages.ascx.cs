using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ems_app.UserControls
{
    public partial class DisplayMessages : System.Web.UI.UserControl
    {
        // Optional: Add properties for CSS classes if you want to configure them from the ASPX page
        // or set default values here.
        public string ErrorCssClass { get; set; } = "message-error"; // Example default CSS class for errors
        public string InfoCssClass { get; set; } = "message-info";   // Example default CSS class for info messages

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // You might want to ensure labels are hidden initially if they don't default to that.
                // this.Label1.Visible = false;
                // this.Label2.Visible = false;
            }
        }

        public void DisplayMessage(bool isError, string message)
        {
            Label labelToShow = isError ? this.Label1 : this.Label2;
            Label labelToHide = isError ? this.Label2 : this.Label1;
            string cssClassToApply = isError ? this.ErrorCssClass : this.InfoCssClass;

            labelToShow.Text = message;
            labelToShow.CssClass = cssClassToApply; // Apply the appropriate CSS class
            labelToShow.Visible = true;

            labelToHide.Visible = false;
            labelToHide.CssClass = ""; // Clear CSS class from the hidden label

            if (isError)
            {
                this.RadToolTip1.Show(); // Assuming RadToolTip1 is configured to show errors or has specific styling for Label1
            }
            // else
            // {
            //     // If RadToolTip1 is modal and shown by .Show(), you might need to explicitly hide it here
            //     // to ensure it doesn't persist from a previous error message.
            //     // For example: this.RadToolTip1.Hide();
            //     // However, RadToolTip often auto-hides or is tied to a target control's visibility/state.
            //     // The current logic only shows it for errors, which might be the intended behavior.
            // }
        }
    }
}
