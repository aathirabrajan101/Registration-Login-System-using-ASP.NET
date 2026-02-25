using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace REGISTRATION_AND_LOGIN_SYSTEM
{
    public partial class UserReg1 : System.Web.UI.Page
    {
        ConnectionClass ob = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string pic = "~/PHOTOS/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(pic));

            string cb = "";
            for (int p = 0; p < CheckBoxList1.Items.Count; p++)
            {
                if (CheckBoxList1.Items[p].Selected)
                {
                    cb += CheckBoxList1.Items[p].Text+",";
                }
            }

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

            string ins = "Insert into UserTab values(" + regid + ",'" + tbname.Text + "'," + tbphone.Text + ",'" + RadioButtonList1.SelectedItem.Text + "','"+DropDownList2.SelectedItem.Text+"','" + pic + "','"+cb+"')";
            int i = ob.Fun_ExNonQuer(ins);
            if (i == 1)
            {
                string inslog = "insert into LogTab values(" + regid + ",'" + tbuser.Text + "','" + tbpass.Text + "','User')";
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