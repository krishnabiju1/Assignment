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
    public partial class Page2 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-MH75373N\SQLEXPRESS;database=Reg;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select count(Id) from table1 where Usename= '" + TextBox1.Text + "'" + "and Password='" + TextBox2.Text + "'";
            SqlCommand cmd = new SqlCommand(sel, con);
            con.Open();
            string cid = cmd.ExecuteScalar().ToString();
            con.Close();
            if (cid == "1")
            {
                string selid = "select Id from table1 where Usename= '" + TextBox1.Text + "'" + "and Password='" + TextBox2.Text + "'";
                SqlCommand cmd1 = new SqlCommand(selid, con);
                con.Open();
                SqlDataReader dr = cmd1.ExecuteReader();
                int id = 0;
                while (dr.Read())
                {
                    id=Convert.ToInt32(dr["Id"]);
                }
                //string id = cmd1.ExecuteScalar().ToString();
                con.Close();
                Session["uid"] = id;
                Response.Redirect("Profile.aspx");
                //Label1.Text = "Success";
            }
            else
            {
                Label1.Text = "Invalid usename and password";
            }
        }
    }
}