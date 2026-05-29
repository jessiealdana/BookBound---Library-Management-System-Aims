Imports MySql.Data.MySqlClient

Public Class ReturnBooks
    Private connString As String = "server=127.0.0.1;port=3306;uid=root;pwd=;database=library_db;AllowUserVariables=True;UseAffectedRows=True;"

    Private Sub ReturnBooks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadActiveBorrows()
    End Sub

    Private Sub txtTransactionID_Leave(sender As Object, e As EventArgs) Handles txtReturnTransactionID.Leave
        If String.IsNullOrWhiteSpace(txtReturnTransactionID.Text) Then Exit Sub

        Try
            Using conn As New MySqlConnection(connString)
                Dim query As String = "SELECT t.student_id, t.book_id, b.title, t.transaction_type " &
                                     "FROM transactions t " &
                                     "INNER JOIN books b ON t.book_id = b.accession_number " &
                                     "WHERE t.transaction_id = @tId"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@tId", txtReturnTransactionID.Text.Trim())
                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            If reader("transaction_type").ToString() = "Return" Then
                                MessageBox.Show("Already returned!", "Notice")
                                ClearLeftFields()
                                Exit Sub
                            End If
                            txtReturnStudentID.Text = reader("student_id").ToString()
                            txtAccessionNumber.Text = reader("book_id").ToString()
                            txtReturnBookTitle.Text = reader("title").ToString()
                        Else
                            MessageBox.Show("Transaction ID not found!")
                            ClearLeftFields()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        If String.IsNullOrWhiteSpace(txtReturnTransactionID.Text) Then Exit Sub

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Dim updateTrans As String = "UPDATE transactions SET transaction_type = 'Return' WHERE transaction_id = @tId"
                Using cmdTrans As New MySqlCommand(updateTrans, conn)
                    cmdTrans.Parameters.AddWithValue("@tId", txtReturnTransactionID.Text.Trim())
                    cmdTrans.ExecuteNonQuery()

                End Using
                Dim updateBook As String = "UPDATE books SET quantity = quantity + 1 WHERE accession_number = @acc"
                Using cmdBook As New MySqlCommand(updateBook, conn)
                    cmdBook.Parameters.AddWithValue("@acc", txtAccessionNumber.Text.Trim())
                    cmdBook.ExecuteNonQuery()
                End Using

                MessageBox.Show("Return processed successfully!")
                ClearLeftFields()
                LoadActiveBorrows()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadActiveBorrows()
        Try
            Using conn As New MySqlConnection(connString)
                Dim query As String = "SELECT t.transaction_id AS 'Trans ID', t.student_id AS 'Student ID', s.full_name AS 'Borrower', b.title AS 'Book' " &
                                     "FROM transactions t " &
                                     "INNER JOIN students s ON t.student_id = s.student_id " &
                                     "INNER JOIN books b ON t.book_id = b.accession_number WHERE t.transaction_type = 'Borrow'"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvReturnList.DataSource = dt
            End Using
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ClearLeftFields()
        txtReturnTransactionID.Clear()
        txtReturnStudentID.Clear()
        txtAccessionNumber.Clear()
        txtReturnBookTitle.Clear()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DashboardForm.Show()
        Me.Close()
    End Sub
End Class