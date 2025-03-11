using System;
using System.Web.UI;

namespace ems_app.UserControls
{
    /// <summary>
    /// #1255 - Creating articulation pop-up
    /// A user control to display when the user clicks the button to create an articulation.  Asks the user to confirm 
    /// whether they want to create the articulation. Used on multiple pages where an articulation can be created.
    /// Raises an event when the user clicks Ok or Cancel. These events needs to be handled in pages that implement this user control.
    /// </summary>
    public partial class ConfirmCreateArticulation : System.Web.UI.UserControl
    {
        public event EventHandler UserConfirmed;
        public event EventHandler UserCancelled;

        // Property is used to hide the Note area on the user control, when it doesn't apply (i.e., notify pop-up not shown after creating the articulation).  
        // Note is visbile by default; this only needs to be set if you want to hide the note.
        public bool ShowNote
        {
            get
            {
                return lblNote.Visible;
            }
            set
            {
                lblNote.Visible = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // hide gif icon when page is already loaded.
                ScriptManager.RegisterStartupScript(this, this.GetType(), "hideLoadingGif", "document.getElementById('loadingGif').style.display = 'none';", true);
            }
        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            EventHandler userConfirmed = UserConfirmed;
            if (userConfirmed != null)
            {
                userConfirmed(this, EventArgs.Empty);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            EventHandler userCancelled = UserCancelled;
            if (userCancelled != null)
            {
                userCancelled(this, EventArgs.Empty);
            }
        }
    }
}