using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Application
{
    public partial class frmReturns : Form
    {
        private string connectionString = @"Data Source=LEMAR;Initial Catalog=library;Integrated Security=True;TrustServerCertificate=True";

        public frmReturns()
        {
            InitializeComponent();
            buttonLOGRETURN.Click += buttonLOGRETURN_Click;
        }

        private void frmReturns_Load(object sender, EventArgs e)
        {
            LoadMembersData();
            LoadBorrowRecordsForMember();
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

        private void LoadBorrowRecordsForMember()
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT br.transaction_id AS id,
                                b.book_id,
                                b.title,
                                br.borrow_date,
                                br.due_date,
                                br.return_date
                            FROM borrowrecords br
                            INNER JOIN books b ON br.book_id = b.book_id
                                    ORDER BY borrow_date DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);


                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable borrowTable = new DataTable();

                        adapter.Fill(borrowTable);

                        dataGridViewBORROWRECORDS.DataSource = null;
                        dataGridViewBORROWRECORDS.DataSource = borrowTable;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrow records: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK);
            }
        }

        private void LoadBorrowRecordsForMember(int memberId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT br.transaction_id AS id,
                                b.book_id,
                                b.title,
                                br.borrow_date,
                                br.due_date,
                                br.return_date
                            FROM borrowrecords br
                            INNER JOIN books b ON br.book_id = b.book_id
                                    WHERE member_id = @member_id
                                    ORDER BY borrow_date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@member_id", memberId);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable borrowTable = new DataTable();

                        adapter.Fill(borrowTable);

                        dataGridViewBORROWRECORDS.DataSource = null;
                        dataGridViewBORROWRECORDS.DataSource = borrowTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrow records: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK);
            }
        }

        private void CalculateFines(int memberId)
        {
            try
            {
                decimal totalFines = 0;
                int overdue = 0;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT
                                    due_date
                            FROM borrowrecords
                            WHERE member_id = @member_id 
                            AND return_date IS NULL
                            AND due_date IS NOT NULL";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@member_id", memberId);

                    SqlDataReader reader = cmd.ExecuteReader();
                    {
                        while (reader.Read())
                        {
                            DateTime dueDate = reader.GetDateTime(0);
                            DateTime today = DateTime.Now;

                            if (today > dueDate)
                            {
                                int daysOverdue = (today - dueDate).Days;
                                decimal fine = daysOverdue * 5;
                                totalFines += fine;
                                overdue++;
                            }
                        }

                        reader.Close();
                    }
                }


                labelTOTAL.Text = "Total fines owed: R" + totalFines.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating total fines: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK);
                labelTOTAL.Text = "Total fines owed: R0.00";
            }
        }

        private void dataGridViewMEMBERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridViewMEMBERS.Rows[e.RowIndex];

                    textBoxMEMBERID.Text = row.Cells["member_id"].Value.ToString();
                    textBoxMEMBERID.ForeColor = SystemColors.ControlText;

                    textBoxNAME.Text = row.Cells["name"].Value.ToString();
                    textBoxNAME.ForeColor = SystemColors.ControlText;

                    int memberId = int.Parse(textBoxMEMBERID.Text);
                    LoadBorrowRecordsForMember(memberId);

                    CalculateFines(memberId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridViewBORROWRECORDS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridViewBORROWRECORDS.Rows[e.RowIndex];

                    textBoxRECORDID.Text = row.Cells["id"].Value.ToString();
                    textBoxRECORDID.ForeColor = SystemColors.ControlText;

                    textBoxBOOKID.Text = row.Cells["book_id"].Value.ToString();
                    textBoxBOOKID.ForeColor = SystemColors.ControlText;

                    textBoxBOOKTITLE.Text = row.Cells["title"].Value.ToString();
                    textBoxBOOKTITLE.ForeColor = SystemColors.ControlText;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void buttonLOGRETURN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxRECORDID.Text) ||
                string.IsNullOrWhiteSpace(textBoxBOOKID.Text) ||
                string.IsNullOrWhiteSpace(textBoxMEMBERID.Text))
            {
                MessageBox.Show("Please select a valid borrow record, book, and member.",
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
                            string updateBorrowQuery = @"UPDATE borrowrecords 
                                                SET return_date = @return_date 
                                                WHERE transaction_id = @transaction_id";

                            using (SqlCommand cmdBorrows = new SqlCommand(updateBorrowQuery, conn, transaction))
                            {
                                cmdBorrows.Parameters.Add("@return_date", SqlDbType.Date).Value = dateTimePickerRETURN.Value.Date;
                                cmdBorrows.Parameters.AddWithValue("@transaction_id", int.Parse(textBoxRECORDID.Text));

                                int rowsUpdated = cmdBorrows.ExecuteNonQuery();

                                if (rowsUpdated == 0)
                                {
                                    throw new Exception("Return Date failed to update.");
                                }
                                    
                            }

                            string updateBookQuery = @"UPDATE books 
                                              SET Available = 1 
                                              WHERE book_id = @book_id";

                            using (SqlCommand cmdBooks = new SqlCommand(updateBookQuery, conn, transaction))
                            {
                                cmdBooks.Parameters.AddWithValue("@book_id", int.Parse(textBoxBOOKID.Text));

                                int rowsUpdated = cmdBooks.ExecuteNonQuery();

                                if (rowsUpdated == 0)
                                {
                                    throw new Exception("Book availability failed to update.");
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Return has been logged successfully!");

                            int memberId = int.Parse(textBoxMEMBERID.Text);
                            LoadBorrowRecordsForMember(memberId);

                            CalculateFines(memberId);

                            ClearReturnForm();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception("Transaction failed: " + ex.Message);
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please select a valid borrow record.",
                                "Error",
                                MessageBoxButtons.OK);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Database error:\n\n" + sqlEx.Message,
                                "Error",
                                MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to log the return:\n\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK);
            }
        }

        private void ClearReturnForm()
        {
            textBoxRECORDID.Clear();
            textBoxBOOKID.Clear();
            textBoxBOOKTITLE.Clear();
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
            if (textBoxSEARCHMEMBERS.Enabled = false || string.IsNullOrWhiteSpace(textBoxSEARCHMEMBERS.Text) )
            {
                textBoxSEARCHMEMBERS.Text = "Search Members";

                textBoxSEARCHMEMBERS.ForeColor = Color.Silver;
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