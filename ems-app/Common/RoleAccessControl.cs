using System;
using System.Collections.Generic;
using System.Web;
using ems_app.Controllers;

namespace ems_app.Common
{
    public static class RoleAccessControl
    {
        public static void CheckAmbassadorAccess()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            if (userRoles == null || !RolePermissions.CanAccessAmbassadorModule(userRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckStudentIntakeAccess()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            if (userRoles == null || !RolePermissions.CanAccessStudentIntake(userRoles))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static void CheckInitiatorAccess()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            if (userRoles == null || !RolePermissions.HasRole(userRoles, "Initiator"))
            {
                HttpContext.Current.Response.Redirect("~/AccessDenied.aspx");
            }
        }

        public static bool IsPageReadOnly()
        {
            var userRoles = (List<string>)HttpContext.Current.Session["UserRoles"];
            return userRoles != null && RolePermissions.IsPageReadOnly(userRoles);
        }

        public static void SetPageReadOnly(System.Web.UI.Page page)
        {
            if (IsPageReadOnly())
            {
                SetControlsReadOnly(page);
            }
        }

        private static void SetControlsReadOnly(System.Web.UI.Control parent)
        {
            foreach (System.Web.UI.Control control in parent.Controls)
            {
                if (control is System.Web.UI.WebControls.TextBox textBox)
                    textBox.ReadOnly = true;
                else if (control is System.Web.UI.WebControls.DropDownList dropDown)
                    dropDown.Enabled = false;
                else if (control is System.Web.UI.WebControls.CheckBox checkBox)
                    checkBox.Enabled = false;
                else if (control is System.Web.UI.WebControls.Button button)
                    button.Enabled = false;
                else if (control is Telerik.Web.UI.RadButton radButton)
                    radButton.Enabled = false;
                
                // Recursively check child controls
                if (control.HasControls())
                    SetControlsReadOnly(control);
            }
        }
    }
}