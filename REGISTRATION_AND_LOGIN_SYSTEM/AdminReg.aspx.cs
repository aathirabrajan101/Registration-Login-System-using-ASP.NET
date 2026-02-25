using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace REGISTRATION_AND_LOGIN_SYSTEM
{
    public partial class AdminReg : System.Web.UI.Page
    {
        ConnectionClass ob = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            string sel = "select Max(RegId) from LogTab";
            string maxregid = ob.Fun_ExScalar(sel);
            int regid = 0;
            if (maxregid == "")
            {
                regid = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                regid = newregid + 1;
            }

            string ins = "Insert into AdminTab values(" + regid + ",'" + tbname.Text + "'," + tbage.Text + ",'"+tbmail.Text+"')";
            int i = ob.Fun_ExNonQuer(ins);
            if (i == 1)
            {
                string inslog = "insert into LogTab values(" + regid + ",'" + tbuser.Text + "','" + tbpass.Text + "','Admin')";
                int j = ob.Fun_ExNonQuer(inslog);
                if (i == 1 && j == 1)
                {
                    Label2.Visible = true;
                    Label2.Text = "Successfully Registered";
                    HyperLink1.Visible = true;

                }
                else
                {
                    Label2.Visible = true;
                    Label2.Text = "Invalid Entry";
                }

            }
        }
    }
}