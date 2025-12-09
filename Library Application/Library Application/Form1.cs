using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Library_Application
{
    public partial class frmBorrows : Form
    {
        private string connectionString = @"Data Source=LEMAR;Initial Catalog=library;Integrated Security=True;TrustServerCertificate=True";
        public frmBorrows()
        {
            InitializeComponent();
            dateTimePickerBORROW.Value = DateTime.Now;
            dateTimePickerDUE.Value = DateTime.Now.AddDays(14);
        }

        private void frmBorrows_Load(object sender, EventArgs e)
        {
            LoadBooksData();
            LoadMembersData();
        }

        private void LoadBooksData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM books";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable booksTable = new DataTable();

                    adapter.Fill(booksTable);
                    dataGridViewBOOKS.DataSource = booksTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }

        private void LoadMembersData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM members";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable membersTable = new DataTable();

                    adapter.Fill(membersTable);
                    dataGridViewMEMBERS.DataSource = membersTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message);
            }
        }

        private void textBoxSEARCHBOOKS_Enter(object sender, EventArgs e)
        {
            if (textBoxSEARCHBOOKS.Text == "Search Books")
            {
                textBoxSEARCHBOOKS.Text = "";

                textBoxSEARCHBOOKS.ForeColor = Color.Black;
            }
        }

        private void textBoxSEARCHBOOKS_Leave(object sender, EventArgs e)
        {
            if (textBoxSEARCHBOOKS.Enabled = false || string.IsNullOrWhiteSpace(textBoxSEARCHBOOKS.Text))
            {
                textBoxSEARCHBOOKS.Text = "Search Books";

                textBoxSEARCHBOOKS.ForeColor = Color.Silver;
            }
        }

        private void textBoxSEARCHMEMBERS_Enter(object sender, EventArgs e)
        {
            if (textBoxSEARCHMEMBERS.Text == "Search Members")
            {
                textBoxSEARCHMEMBERS.Text = "";

                textBoxSEARCHMEMBERS.ForeColor = Color.Black;
            }
        }

        private void textBoxSEARCHMEMBERS_Leave(object sender, EventArgs e)
        {
            if (textBoxSEARCHMEMBERS.Enabled = false || string.IsNullOrWhiteSpace(textBoxSEARCHMEMBERS.Text))
            {
                textBoxSEARCHMEMBERS.Text = "Search Members";

                textBoxSEARCHMEMBERS.ForeColor = Color.Silver;
            }
        }


        private void buttonMANAGE_Click(object sender, EventArgs e)
        {
            frmReturns displayform = new frmReturns();
            displayform.Show();
            this.Hide();
        }

        private void buttonLOGBORROW_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxBOOK.Text))
            {
                MessageBox.Show("Please select a book.",
                                "Error",
                                MessageBoxButtons.OK);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxMEMBER.Text))
            {
                MessageBox.Show("Please select a member.",
                                "Error",
                                MessageBoxButtons.OK);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertQuery = @"INSERT INTO borrowrecords (book_id, member_id, borrow_date, due_date, return_date) 
                                              VALUES (@book_id, @member_id, @borrow_date, @due_date, NULL)";

                            using (SqlCommand cmdSelect = new SqlCommand(insertQuery, conn, transaction))
                            {
                                cmdSelect.Parameters.AddWithValue("@book_id", int.Parse(textBoxBOOK.Text));
                                cmdSelect.Parameters.AddWithValue("@member_id", int.Parse(textBoxMEMBER.Text));

                                cmdSelect.Parameters.Add("@borrow_date", SqlDbType.Date).Value = dateTimePickerBORROW.Value.Date;
                                cmdSelect.Parameters.Add("@due_date", SqlDbType.Date).Value = dateTimePickerDUE.Value.Date;

                                cmdSelect.ExecuteNonQuery();
                            }

                            string updateQuery = @"UPDATE books 
                                              SET Available = 0 
                                              WHERE book_id = @book_id";

                            using (SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn, transaction))
                            {
                                cmdUpdate.Parameters.AddWithValue("@book_id", int.Parse(textBoxBOOK.Text));
                                cmdUpdate.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show("Borrow logged successfully!",
                                            "Success",
                                            MessageBoxButtons.OK);

                            LoadBooksData();
                            ClearBorrowForm();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Failed: " + ex.Message);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please select valid Book and Member.",
                                "Error",
                                MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK);
            }
        }

        private void ClearBorrowForm()
        {
            textBoxBOOK.Clear();
            textBoxTITLE.Clear();
            textBoxMEMBER.Clear();
            textBoxNAME.Clear();

            dateTimePickerBORROW.Value = DateTime.Now;
            dateTimePickerDUE.Value = DateTime.Now.AddDays(14);
        }

        private void dataGridViewBOOKS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewBOOKS.Rows[e.RowIndex];
                textBoxBOOK.Text = row.Cells["book_id"].Value.ToString();
                textBoxTITLE.Text = row.Cells["title"].Value.ToString();
            }
        }

        private void dataGridViewMEMBERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewMEMBERS.Rows[e.RowIndex];
                textBoxMEMBER.Text = row.Cells["member_id"].Value.ToString();
                textBoxNAME.Text = row.Cells["name"].Value.ToString();
            }
        }



        private void textBoxSEARCHBOOKS_TextChanged(object sender, EventArgs e)
        {

            string searchBook = textBoxSEARCHBOOKS.Text.Trim();

            if (searchBook == "Search Books" || textBoxSEARCHBOOKS.ForeColor == Color.Silver)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query;
                    SqlCommand cmd;

                    if (string.IsNullOrWhiteSpace(searchBook))
                    {
                        query = "SELECT * FROM books";
                        cmd = new SqlCommand(query, conn);
                    }
                    else
                    {
                        query = "SELECT * FROM books WHERE title LIKE @search";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@search", "%" + searchBook + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewBOOKS.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message);
            }
        }

        private void textBoxSEARCHMEMBERS_TextChanged(object sender, EventArgs e)
        {
            string searchMember = textBoxSEARCHMEMBERS.Text.Trim();

            if (searchMember == "Search Members" || textBoxSEARCHMEMBERS.ForeColor == Color.Silver)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query;
                    SqlCommand cmd;

                    if (string.IsNullOrWhiteSpace(searchMember))
                    {
                        query = "SELECT * FROM members";
                        cmd = new SqlCommand(query, conn);
                    }
                    else
                    {
                        query = "SELECT * FROM members WHERE name LIKE @search";
                        cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@search", "%" + searchMember + "%");
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewMEMBERS.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching members: " + ex.Message);
            }
        }
    }
}

