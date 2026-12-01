<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pnlSidebar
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
        Panel1 = New Panel()
        lblCityHospital = New Label()
        btnDashboard = New Button()
        btnMedical = New Button()
        btnPatients = New Button()
        btnDoctors = New Button()
        btnAppointments = New Button()
        btnPharmacy = New Button()
        btnBilling = New Button()
        btnReports = New Button()
        pnlMain = New Panel()
        lblWelcome = New Label()
        Panel2 = New Panel()
        Panel1.SuspendLayout()
        pnlMain.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.MediumTurquoise
        Panel1.Controls.Add(btnReports)
        Panel1.Controls.Add(btnBilling)
        Panel1.Controls.Add(btnPharmacy)
        Panel1.Controls.Add(btnAppointments)
        Panel1.Controls.Add(btnDoctors)
        Panel1.Controls.Add(btnPatients)
        Panel1.Controls.Add(btnMedical)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(lblCityHospital)
        Panel1.Location = New Point(0, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(206, 484)
        Panel1.TabIndex = 0
        ' 
        ' lblCityHospital
        ' 
        lblCityHospital.AutoSize = True
        lblCityHospital.Font = New Font("Segoe UI Symbol", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCityHospital.Location = New Point(12, 5)
        lblCityHospital.Name = "lblCityHospital"
        lblCityHospital.Size = New Size(131, 25)
        lblCityHospital.TabIndex = 1
        lblCityHospital.Text = "City Hospital"
        lblCityHospital.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.DarkBlue
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.WhiteSmoke
        btnDashboard.Location = New Point(-13, 33)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(200, 39)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnMedical
        ' 
        btnMedical.BackColor = Color.DarkBlue
        btnMedical.FlatStyle = FlatStyle.Flat
        btnMedical.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMedical.ForeColor = Color.WhiteSmoke
        btnMedical.Location = New Point(-13, 78)
        btnMedical.Name = "btnMedical"
        btnMedical.Size = New Size(200, 45)
        btnMedical.TabIndex = 1
        btnMedical.Text = "Medical Form"
        btnMedical.UseVisualStyleBackColor = False
        ' 
        ' btnPatients
        ' 
        btnPatients.BackColor = Color.DarkBlue
        btnPatients.Font = New Font("Arial Narrow", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPatients.ForeColor = Color.White
        btnPatients.Location = New Point(-13, 129)
        btnPatients.Name = "btnPatients"
        btnPatients.Size = New Size(200, 45)
        btnPatients.TabIndex = 1
        btnPatients.Text = "Patient Form"
        btnPatients.UseVisualStyleBackColor = False
        ' 
        ' btnDoctors
        ' 
        btnDoctors.BackColor = Color.DarkBlue
        btnDoctors.Font = New Font("Arial Narrow", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDoctors.ForeColor = Color.White
        btnDoctors.Location = New Point(-13, 180)
        btnDoctors.Name = "btnDoctors"
        btnDoctors.Size = New Size(200, 45)
        btnDoctors.TabIndex = 1
        btnDoctors.Text = "Doctors Form"
        btnDoctors.UseVisualStyleBackColor = False
        ' 
        ' btnAppointments
        ' 
        btnAppointments.BackColor = Color.DarkBlue
        btnAppointments.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAppointments.ForeColor = Color.White
        btnAppointments.Location = New Point(-13, 231)
        btnAppointments.Name = "btnAppointments"
        btnAppointments.Size = New Size(200, 45)
        btnAppointments.TabIndex = 1
        btnAppointments.Text = "Appointments Form"
        btnAppointments.UseVisualStyleBackColor = False
        ' 
        ' btnPharmacy
        ' 
        btnPharmacy.BackColor = Color.DarkBlue
        btnPharmacy.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPharmacy.ForeColor = Color.White
        btnPharmacy.Location = New Point(0, 282)
        btnPharmacy.Name = "btnPharmacy"
        btnPharmacy.Size = New Size(200, 45)
        btnPharmacy.TabIndex = 1
        btnPharmacy.Text = "Pharmacy"
        btnPharmacy.UseVisualStyleBackColor = False
        ' 
        ' btnBilling
        ' 
        btnBilling.BackColor = Color.DarkBlue
        btnBilling.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBilling.ForeColor = Color.White
        btnBilling.Location = New Point(3, 333)
        btnBilling.Name = "btnBilling"
        btnBilling.Size = New Size(200, 45)
        btnBilling.TabIndex = 1
        btnBilling.Text = "Billing"
        btnBilling.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.DarkBlue
        btnReports.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(3, 384)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(200, 45)
        btnReports.TabIndex = 1
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = Color.WhiteSmoke
        pnlMain.Controls.Add(Panel2)
        pnlMain.Controls.Add(lblWelcome)
        pnlMain.Location = New Point(248, 12)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(587, 377)
        pnlMain.TabIndex = 1
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.Location = New Point(16, 11)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(345, 37)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "Welcome to City Hospital"
        ' 
        ' Panel2
        ' 
        Panel2.Location = New Point(35, 87)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(120, 100)
        Panel2.TabIndex = 1
        ' 
        ' pnlSidebar
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.Ivory
        ClientSize = New Size(884, 476)
        Controls.Add(pnlMain)
        Controls.Add(Panel1)
        Name = "pnlSidebar"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hospital Management System"
        WindowState = FormWindowState.Maximized
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlMain.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblCityHospital As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnMedical As Button
    Friend WithEvents btnPatients As Button
    Friend WithEvents btnDoctors As Button
    Friend WithEvents btnAppointments As Button
    Friend WithEvents btnPharmacy As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnBilling As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents lblWelcome As Label
    Friend WithEvents Panel2 As Panel
End Class
