using InvoiceApp.DataAccess;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace InvoiceApp
{
    internal partial class FrmLogin : Form
    {
        bool firstSetup;
        private void FormLoad(object s, EventArgs e) { try { firstSetup = new UserRepository().CountUsers() == 0; if (firstSetup) { lblFullName.Visible = true; txtFullName.Visible = true; btnAction.Text = "ساخت حساب مدیر اولیه"; Height = 405; } } catch (Exception ex) { MessageBox.Show("اتصال به دیتابیس برقرار نشد:\n" + ex.Message); } }
        public FrmLogin()
        {
            InitializeComponent();
            btnAction.Click += ActionClick;
            Load += FormLoad;
        }
        void ActionClick(object s,EventArgs e)
        {
            string u=txtUser.Text.Trim(),p=txtPassword.Text;
            if(u.Length==0||p.Length<6){MessageBox.Show("نام کاربری را وارد کنید و رمز عبور حداقل ۶ کاراکتر باشد.");return;}
            try
            {
                var repo=new UserRepository();
                if(firstSetup)
                {
                    if(string.IsNullOrWhiteSpace(txtFullName.Text)){MessageBox.Show("نام مدیر را وارد کنید.");return;}
                    repo.CreateUser(u,txtFullName.Text.Trim(),p,"Admin");
                    firstSetup=false; lblFullName.Visible=false;txtFullName.Visible=false;btnAction.Text="ورود";MessageBox.Show("حساب مدیر ساخته شد. اکنون وارد شوید.");return;
                }
                var user=repo.Authenticate(u,p);
                if(user==null){try{new AuditLogRepository().Write("LOGIN_FAILED","Users",null,"ورود ناموفق",null,null,null,u);}catch{} MessageBox.Show("نام کاربری یا رمز عبور اشتباه است.");return;}
                CurrentUser.Set(user); new AuditLogRepository().Write("LOGIN","Users",user.Id,"ورود به سیستم",null,null,user.Id,user.Username); DialogResult=DialogResult.OK;Close();
            }
            catch(Exception ex){MessageBox.Show("خطا: "+ex.Message);}
        }
    }
}
