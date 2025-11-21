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
    public partial class Page1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-MH75373N\SQLEXPRESS;database=Reg;Integrated Security=true");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Panel1.Visible = true;
            string p = "~/Photo/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));

            Image1.ImageUrl = p;

            lblname.Text = TextBox1.Text;
            iblname1.Text = TextBox2.Text;
            lblname2.Text = TextBox3.Text;
            lblname3.Text = TextBox4.Text;
            lblname4.Text = TextBox5.Text;
            lblname5.Text = RadioButtonList1.SelectedItem.Text;
            lblname6.Text = DropDownList1.SelectedItem.Text;

            string items = " ";
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    items += CheckBoxList1.Items[i].Text + ",";
                }
            }
            lblname7.Text = items;

            lblname8.Text = TextBox6.Text;
            lblname9.Text = TextBox8.Text;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string f = "~/Phs/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(f));

            string checkitem = " ";
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    checkitem += CheckBoxList1.Items[i].Text + ",";
                }
            }
            
            string s="insert into table1 values('"+TextBox1.Text+"',"+TextBox2.Text+",'"+TextBox3.Text+"',"+TextBox4.Text+",'"+TextBox5.Text+"','"+ RadioButtonList1.SelectedItem.Text + "','"+ DropDownList1.SelectedItem.Text + "','"+checkitem+"','"+f+"','"+TextBox6.Text+"','"+TextBox8.Text+"')";
            SqlCommand cmd = new SqlCommand(s, con);
            con.Open();
            int i1 = cmd.ExecuteNonQuery();
            con.Close();
            if (i1 == 1)
            {
                Label24.Text = "inserted";
            }
        }

        protected void TextBox6_TextChanged(object sender, EventArgs e)
        {
            string strsel = "select count(Id) from table1 where Usename='" + TextBox6.Text + "'";
            SqlCommand cmd1 = new SqlCommand(strsel, con);
            con.Open();
            string cid = cmd1.ExecuteScalar().ToString();
            con.Close();
            int id1 = Convert.ToInt32(cid);
            if (id1 >= 1)
            {
                Label25.Visible = true;
                Label25.Text = "please choose another username";
            }
            else
            {
                Label25.Visible = false;
            }
        }
    }
}