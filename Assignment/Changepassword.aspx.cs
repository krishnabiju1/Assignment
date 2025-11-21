using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Assignment
{
    public partial class Changepassword : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-MH75373N\SQLEXPRESS;database=Reg;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sel = "select Password from table1 where Id=" + Session["uid"] + "";
                SqlCommand cmd = new SqlCommand(sel, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    TextBox1.Text = dr["Password"].ToString();
                }
                con.Close();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "update table1 set Password='" + TextBox2.Text + "' where Id=" + Session["uid"] + "";
            SqlCommand cmd1 = new SqlCommand(str, con);
            con.Open();
            int p = cmd1.ExecuteNonQuery();
            con.Close();
            if (p == 1)
            {
                Label4.Visible = true;
                Label4.Text = "Password Changed";
            }
        }
    }
}