<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardForm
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
        btnBookEntry = New Button()
        btnStudents = New Button()
        btnBorrow = New Button()
        btnReturn = New Button()
        Label2 = New Label()
        btnExportReport = New Button()
        SuspendLayout()
        ' 
        ' btnBookEntry
        ' 
        btnBookEntry.BackColor = SystemColors.ActiveCaption
        btnBookEntry.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBookEntry.Location = New Point(555, 384)
        btnBookEntry.Name = "btnBookEntry"
        btnBookEntry.Size = New Size(293, 58)
        btnBookEntry.TabIndex = 0
        btnBookEntry.Text = "Manage Book Entry"
        btnBookEntry.UseVisualStyleBackColor = False
        ' 
        ' btnStudents
        ' 
        btnStudents.BackColor = SystemColors.ActiveCaption
        btnStudents.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStudents.Location = New Point(202, 284)
        btnStudents.Name = "btnStudents"
        btnStudents.Size = New Size(293, 58)
        btnStudents.TabIndex = 1
        btnStudents.Text = "Manage Students"
        btnStudents.UseVisualStyleBackColor = False
        ' 
        ' btnBorrow
        ' 
        btnBorrow.BackColor = SystemColors.ActiveCaption
        btnBorrow.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBorrow.Location = New Point(202, 384)
        btnBorrow.Name = "btnBorrow"
        btnBorrow.Size = New Size(293, 58)
        btnBorrow.TabIndex = 2
        btnBorrow.Text = "Borrow Books"
        btnBorrow.UseVisualStyleBackColor = False
        ' 
        ' btnReturn
        ' 
        btnReturn.BackColor = SystemColors.ActiveCaption
        btnReturn.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReturn.Location = New Point(555, 282)
        btnReturn.Name = "btnReturn"
        btnReturn.Size = New Size(293, 58)
        btnReturn.TabIndex = 3
        btnReturn.Text = "Return Books"
        btnReturn.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(64), CByte(0), CByte(0))
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(12, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(301, 30)
        Label2.TabIndex = 5
        Label2.Text = "SYSTEM NAVIGATION MENU"
        ' 
        ' btnExportReport
        ' 
        btnExportReport.BackColor = SystemColors.ActiveCaption
        btnExportReport.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExportReport.Location = New Point(381, 486)
        btnExportReport.Name = "btnExportReport"
        btnExportReport.Size = New Size(293, 58)
        btnExportReport.TabIndex = 6
        btnExportReport.Text = "Generate Reports"
        btnExportReport.UseVisualStyleBackColor = False
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Azure
        ClientSize = New Size(1084, 761)
        Controls.Add(btnExportReport)
        Controls.Add(Label2)
        Controls.Add(btnReturn)
        Controls.Add(btnBorrow)
        Controls.Add(btnStudents)
        Controls.Add(btnBookEntry)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "DashboardForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnBookEntry As Button
    Friend WithEvents btnStudents As Button
    Friend WithEvents btnBorrow As Button
    Friend WithEvents btnReturn As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents btnExportReport As Button
End Class
