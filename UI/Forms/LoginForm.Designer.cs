#nullable enable
namespace QuanLyStudioCS.UI.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlBanner = new Panel();
        lblSub = new Label();
        lblBrand = new Label();
        pnlForm = new Panel();
        lblHint = new Label();
        chkDemoMode = new CheckBox();
        txtPassword = new TextBox();
        lblPass = new Label();
        txtUsername = new TextBox();
        lblUser = new Label();
        pnlActions = new FlowLayoutPanel();
        btnLogin = new Button();
        btnDbConfig = new Button();
        pnlBanner.SuspendLayout();
        pnlForm.SuspendLayout();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBanner
        // 
        pnlBanner.BackColor = Color.FromArgb(30, 41, 59);
        pnlBanner.Controls.Add(lblSub);
        pnlBanner.Controls.Add(lblBrand);
        pnlBanner.Dock = DockStyle.Top;
        pnlBanner.Location = new Point(0, 0);
        pnlBanner.Name = "pnlBanner";
        pnlBanner.Size = new Size(510, 86);
        pnlBanner.TabIndex = 2;
        // 
        // lblSub
        // 
        lblSub.Dock = DockStyle.Fill;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Color.FromArgb(148, 163, 184);
        lblSub.Location = new Point(0, 48);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(510, 38);
        lblSub.TabIndex = 0;
        lblSub.Text = "Phần mềm Quản lý Studio chụp ảnh (C# .NET 10 + SQL Server)";
        lblSub.TextAlign = ContentAlignment.TopCenter;
        // 
        // lblBrand
        // 
        lblBrand.Dock = DockStyle.Top;
        lblBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(0, 0);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(510, 48);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "AURA MEDIA STUDIO";
        lblBrand.TextAlign = ContentAlignment.BottomCenter;
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Color.White;
        pnlForm.Controls.Add(lblHint);
        pnlForm.Controls.Add(chkDemoMode);
        pnlForm.Controls.Add(txtPassword);
        pnlForm.Controls.Add(lblPass);
        pnlForm.Controls.Add(txtUsername);
        pnlForm.Controls.Add(lblUser);
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Location = new Point(0, 86);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(510, 221);
        pnlForm.TabIndex = 0;
        // 
        // lblHint
        // 
        lblHint.AutoSize = true;
        lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblHint.Location = new Point(50, 177);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(398, 20);
        lblHint.TabIndex = 0;
        lblHint.Text = "Tài khoản mẫu: ql_studio / tv_minhanh / photo_duy / kt_linh ";
        // 
        // chkDemoMode
        // 
        chkDemoMode.AutoSize = true;
        chkDemoMode.Font = new Font("Segoe UI", 9F);
        chkDemoMode.ForeColor = Color.FromArgb(100, 116, 139);
        chkDemoMode.Location = new Point(32, 150);
        chkDemoMode.Name = "chkDemoMode";
        chkDemoMode.Size = new Size(161, 24);
        chkDemoMode.TabIndex = 1;
        chkDemoMode.Text = "Chạy chế độ Demo ";
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(32, 108);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(446, 30);
        txtPassword.TabIndex = 2;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPass.Location = new Point(32, 84);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(86, 21);
        lblPass.TabIndex = 3;
        lblPass.Text = "Mật khẩu:";
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.Location = new Point(32, 44);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(446, 30);
        txtUsername.TabIndex = 4;
        txtUsername.Text = "ql_studio";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUser.Location = new Point(32, 20);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(127, 21);
        lblUser.TabIndex = 5;
        lblUser.Text = "Tên đăng nhập:";
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.FromArgb(248, 250, 252);
        pnlActions.Controls.Add(btnLogin);
        pnlActions.Controls.Add(btnDbConfig);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.FlowDirection = FlowDirection.RightToLeft;
        pnlActions.Location = new Point(0, 307);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(12, 10, 24, 10);
        pnlActions.Size = new Size(510, 58);
        pnlActions.TabIndex = 1;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(396, 13);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(75, 23);
        btnLogin.TabIndex = 0;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // btnDbConfig
        // 
        btnDbConfig.BackColor = Color.FromArgb(100, 116, 139);
        btnDbConfig.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDbConfig.ForeColor = Color.White;
        btnDbConfig.Location = new Point(315, 13);
        btnDbConfig.Name = "btnDbConfig";
        btnDbConfig.Size = new Size(75, 23);
        btnDbConfig.TabIndex = 1;
        btnDbConfig.Text = "Cấu hình DB";
        btnDbConfig.UseVisualStyleBackColor = false;
        btnDbConfig.Click += BtnDbConfig_Click;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        ClientSize = new Size(510, 365);
        Controls.Add(pnlForm);
        Controls.Add(pnlActions);
        Controls.Add(pnlBanner);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập — Hệ thống Quản lý Studio (Aura Media Studio)";
        pnlBanner.ResumeLayout(false);
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlBanner = null!;
    private Label lblBrand = null!;
    private Label lblSub = null!;
    private Panel pnlForm = null!;
    private Label lblUser = null!;
    private TextBox txtUsername = null!;
    private Label lblPass = null!;
    private TextBox txtPassword = null!;
    private CheckBox chkDemoMode = null!;
    private Label lblHint = null!;
    private FlowLayoutPanel pnlActions = null!;
    private Button btnLogin = null!;
    private Button btnDbConfig = null!;
}
