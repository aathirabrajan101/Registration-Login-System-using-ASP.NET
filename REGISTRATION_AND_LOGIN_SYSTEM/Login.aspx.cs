using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace REGISTRATION_AND_LOGIN_SYSTEM
{
    public partial class Login : System.Web.UI.Page
    {
        ConnectionClass ob = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "select count(RegId) from LogTab where Username='" + tbuser.Text + "' and Password='" + tbpass.Text + "'";
            string cid = ob.Fun_ExScalar(str);
            int cid1 = Convert.ToInt32(cid);
            if (cid1 == 1)
            {
                string str1 = "select RegId from LogTab where username='" + tbuser.Text + "' and Password='" + tbpass.Text + "'";
                string regid = ob.Fun_ExScalar(str1);
                Session["userid"] = regid;

                string str2 = "select Logtype from LogTab where username='" + tbuser.Text + "' and Password='" + tbpass.Text + "'";
                string logtype = ob.Fun_ExScalar(str2);
                if (logtype == "Admin")
                {
                    Response.Redirect("AdminPage.aspx");
                }
                else if (logtype == "User")
                {
                    Response.Redirect("UserPage.aspx");

                }


            }
            else
            {
                Label4.Visible = true;
                Label4.Text="Invalid Entry";
            }
        }
    }
}