using System;

namespace ems_app.UserControls
{
    public partial class ConfirmCreateArticulation : System.Web.UI.UserControl
    {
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

        }
    }
}