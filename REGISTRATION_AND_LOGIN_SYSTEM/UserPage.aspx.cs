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
    public partial class UserPage : System.Web.UI.Page
    {
        ConnectionClass ob = new ConnectionClass();
        protected void Page_Load(object sender, EventArgs e)
        {
            string sel = "select * from UserTab where Uid='" + Session["userid"] + "'";
            SqlDataReader dr = ob.Fun_ExReader(sel);
            while (dr.Read())
            {
                lbname.Text = dr["Uname"].ToString();
                lbphn.Text = dr["Uphone"].ToString();
                lbgender.Text = dr["Ugender"].ToString();
                lbstate.Text = dr["Ustate"].ToString();
                Image1.ImageUrl = dr["Upic"].ToString();
                lbqual.Text = dr["Uqual"].ToString();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session.Clear();     
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}