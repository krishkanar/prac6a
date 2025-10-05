using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace prac6a
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void button1_click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=Kaushal\\SQLEXPRESS;Initial Catalog=Test;Integrated Security=True;TrustServerCertificate=True";

            SqlCommand cmd = new SqlCommand(TextBox1.Text, conn);
            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();
            TextBox2.Text = "";

            while (reader.Read())
            {
                TextBox2.Text += reader["Eid"].ToString() + " "
                               + reader["Ename"].ToString() + " "
                               + reader["Esalary"].ToString() + "\n";
            }

            reader.Close();
            conn.Close();
        }
    }
}