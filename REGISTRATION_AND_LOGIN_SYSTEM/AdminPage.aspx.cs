using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace REGISTRATION_AND_LOGIN_SYSTEM
{
    public partial class AdminPage : System.Web.UI.Page
    {
        ConnectionClass ob = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            string sel = "select * from AdminTab where AdId='" + Session["userid"] + "'";
            SqlDataReader dr = ob.Fun_ExReader(sel);
            while (dr.Read())
            {
                lbname.Text = dr["AdName"].ToString();
                lbage.Text = dr["AdAge"].ToString();
                lbmail.Text = dr["Admail"].ToString();
            }
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            GridView1.Visible = true;
            string sel2 = "select * from UserTab";          
            DataSet ds = ob.Fun_ExAdapter(sel2);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}