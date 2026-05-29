<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReturnBooks
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtReturnTransactionID = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        lblAccessionNumber = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtReturnStudentID = New TextBox()
        txtAccessionNumber = New TextBox()
        txtReturnBookTitle = New TextBox()
        txtConditionNotes = New TextBox()
        Label7 = New Label()
        txtFilterDueDate = New TextBox()
        txtFilterbyDueDate = New Label()
        txtSearchandFilterList = New TextBox()
        label = New Label()
        btnSearchBorrows = New Button()
        btnReturn = New Button()
        dgvReturnList = New DataGridView()
        btnBack = New Button()
        CType(dgvReturnList, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(50, 227)
        Label1.Name = "Label1"
        Label1.Size = New Size(114, 20)
        Label1.TabIndex = 0
        Label1.Text = "Transaction ID:"
        ' 
        ' txtReturnTransactionID
        ' 
        txtReturnTransactionID.BorderStyle = BorderStyle.FixedSingle
        txtReturnTransactionID.CharacterCasing = CharacterCasing.Upper
        txtReturnTransactionID.Location = New Point(223, 224)
        txtReturnTransactionID.Name = "txtReturnTransactionID"
        txtReturnTransactionID.Size = New Size(230, 23)
        txtReturnTransactionID.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Maroon
        Label2.BorderStyle = BorderStyle.FixedSingle
        Label2.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(79, 142)
        Label2.Name = "Label2"
        Label2.Size = New Size(360, 32)
        Label2.TabIndex = 2
        Label2.Text = "PROCESS RETURN TRANSACTION"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(50, 292)
        Label3.Name = "Label3"
        Label3.Size = New Size(88, 20)
        Label3.TabIndex = 3
        Label3.Text = "Student ID:"
        ' 
        ' lblAccessionNumber
        ' 
        lblAccessionNumber.AutoSize = True
        lblAccessionNumber.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAccessionNumber.Location = New Point(50, 354)
        lblAccessionNumber.Name = "lblAccessionNumber"
        lblAccessionNumber.Size = New Size(145, 20)
        lblAccessionNumber.TabIndex = 4
        lblAccessionNumber.Text = "Accession Number:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(50, 417)
        Label5.Name = "Label5"
        Label5.Size = New Size(84, 20)
        Label5.TabIndex = 5
        Label5.Text = "Book Title:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(50, 476)
        Label6.Name = "Label6"
        Label6.Size = New Size(127, 20)
        Label6.TabIndex = 6
        Label6.Text = "Condition Notes:"
        ' 
        ' txtReturnStudentID
        ' 
        txtReturnStudentID.BorderStyle = BorderStyle.FixedSingle
        txtReturnStudentID.CharacterCasing = CharacterCasing.Upper
        txtReturnStudentID.Location = New Point(223, 289)
        txtReturnStudentID.Name = "txtReturnStudentID"
        txtReturnStudentID.Size = New Size(230, 23)
        txtReturnStudentID.TabIndex = 7
        ' 
        ' txtAccessionNumber
        ' 
        txtAccessionNumber.BorderStyle = BorderStyle.FixedSingle
        txtAccessionNumber.CharacterCasing = CharacterCasing.Upper
        txtAccessionNumber.Location = New Point(223, 351)
        txtAccessionNumber.Name = "txtAccessionNumber"
        txtAccessionNumber.Size = New Size(230, 23)
        txtAccessionNumber.TabIndex = 8
        ' 
        ' txtReturnBookTitle
        ' 
        txtReturnBookTitle.BorderStyle = BorderStyle.FixedSingle
        txtReturnBookTitle.CharacterCasing = CharacterCasing.Upper
        txtReturnBookTitle.Location = New Point(223, 414)
        txtReturnBookTitle.Name = "txtReturnBookTitle"
        txtReturnBookTitle.Size = New Size(230, 23)
        txtReturnBookTitle.TabIndex = 9
        ' 
        ' txtConditionNotes
        ' 
        txtConditionNotes.BorderStyle = BorderStyle.FixedSingle
        txtConditionNotes.CharacterCasing = CharacterCasing.Upper
        txtConditionNotes.Location = New Point(223, 473)
        txtConditionNotes.Name = "txtConditionNotes"
        txtConditionNotes.Size = New Size(230, 23)
        txtConditionNotes.TabIndex = 10
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Maroon
        Label7.BorderStyle = BorderStyle.FixedSingle
        Label7.Font = New Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ButtonFace
        Label7.Location = New Point(593, 27)
        Label7.Name = "Label7"
        Label7.Size = New Size(360, 32)
        Label7.TabIndex = 11
        Label7.Text = "PROCESS RETURN TRANSACTION"
        ' 
        ' txtFilterDueDate
        ' 
        txtFilterDueDate.BorderStyle = BorderStyle.FixedSingle
        txtFilterDueDate.CharacterCasing = CharacterCasing.Upper
        txtFilterDueDate.Location = New Point(668, 113)
        txtFilterDueDate.Name = "txtFilterDueDate"
        txtFilterDueDate.Size = New Size(373, 23)
        txtFilterDueDate.TabIndex = 15
        ' 
        ' txtFilterbyDueDate
        ' 
        txtFilterbyDueDate.AutoSize = True
        txtFilterbyDueDate.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtFilterbyDueDate.Location = New Point(495, 116)
        txtFilterbyDueDate.Name = "txtFilterbyDueDate"
        txtFilterbyDueDate.Size = New Size(139, 20)
        txtFilterbyDueDate.TabIndex = 14
        txtFilterbyDueDate.Text = "Filter by Due Date:"
        ' 
        ' txtSearchandFilterList
        ' 
        txtSearchandFilterList.BorderStyle = BorderStyle.FixedSingle
        txtSearchandFilterList.CharacterCasing = CharacterCasing.Upper
        txtSearchandFilterList.Location = New Point(668, 71)
        txtSearchandFilterList.Name = "txtSearchandFilterList"
        txtSearchandFilterList.Size = New Size(373, 23)
        txtSearchandFilterList.TabIndex = 13
        ' 
        ' label
        ' 
        label.AutoSize = True
        label.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label.Location = New Point(495, 74)
        label.Name = "label"
        label.Size = New Size(158, 20)
        label.TabIndex = 12
        label.Text = "Search and Filter List:"
        ' 
        ' btnSearchBorrows
        ' 
        btnSearchBorrows.BackColor = SystemColors.ActiveCaption
        btnSearchBorrows.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearchBorrows.Location = New Point(50, 541)
        btnSearchBorrows.Name = "btnSearchBorrows"
        btnSearchBorrows.Size = New Size(403, 42)
        btnSearchBorrows.TabIndex = 16
        btnSearchBorrows.Text = "Search Active Borrows"
        btnSearchBorrows.UseVisualStyleBackColor = False
        ' 
        ' btnReturn
        ' 
        btnReturn.BackColor = Color.FromArgb(CByte(128), CByte(255), CByte(128))
        btnReturn.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReturn.Location = New Point(50, 589)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(403, 42)
        btnReturn.TabIndex = 17
        btnReturn.Text = "Confirm Return"
        btnReturn.UseVisualStyleBackColor = False
        ' 
        ' dgvReturnList
        ' 
        dgvReturnList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReturnList.BackgroundColor = Color.White
        dgvReturnList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvReturnList.Location = New Point(495, 142)
        dgvReturnList.Name = "dgvReturnList"
        dgvReturnList.ReadOnly = True
        dgvReturnList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReturnList.Size = New Size(546, 578)
        dgvReturnList.TabIndex = 18
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = SystemColors.ActiveBorder
        btnBack.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(26, 717)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(95, 23)
        btnBack.TabIndex = 19
        btnBack.Text = "<-- Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' ReturnBooks
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Azure
        ClientSize = New Size(1084, 761)
        Controls.Add(btnBack)
        Controls.Add(dgvReturnList)
        Controls.Add(btnReturn)
        Controls.Add(btnSearchBorrows)
        Controls.Add(txtFilterDueDate)
        Controls.Add(txtFilterbyDueDate)
        Controls.Add(txtSearchandFilterList)
        Controls.Add(label)
        Controls.Add(Label7)
        Controls.Add(txtConditionNotes)
        Controls.Add(txtReturnBookTitle)
        Controls.Add(txtAccessionNumber)
        Controls.Add(txtReturnStudentID)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(lblAccessionNumber)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtReturnTransactionID)
        Controls.Add(Label1)
        ForeColor = SystemColors.ControlText
        Name = "ReturnBooks"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ReturnBooks"
        CType(dgvReturnList, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtReturnTransactionID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblAccessionNumber As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtReturnStudentID As TextBox
    Friend WithEvents txtAccessionNumber As TextBox
    Friend WithEvents txtReturnBookTitle As TextBox
    Friend WithEvents txtConditionNotes As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtFilterDueDate As TextBox
    Friend WithEvents txtFilterbyDueDate As Label
    Friend WithEvents txtSearchandFilterList As TextBox
    Friend WithEvents label As Label
    Friend WithEvents btnSearchBorrows As Button
    Friend WithEvents btnReturn As Button
    Friend WithEvents dgvReturnList As DataGridView
    Friend WithEvents btnBack As Button
End Class
