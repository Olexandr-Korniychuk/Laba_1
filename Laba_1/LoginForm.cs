namespace Laba_1
{
    public partial class LoginForm : Form
    {
        private readonly Service.AuthSC _authService = new Service.AuthSC();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = Login.Text;
            string password = Password.Text;
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Будь ласка, введіть логін та пароль.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            User authenticatedUser = _authService.Authenticate(login, password);
            if (authenticatedUser != null)
            {
                MessageBox.Show($"Вхід успішний! Ласкаво просимо, {authenticatedUser.userName} {authenticatedUser.userSurname}.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Тут можна додати логіку переходу до іншої форми залежно від ролі користувача     
            switch (authenticatedUser.Role)
            {
                case UserRole.Admin:
                    AdminForm adminForm = new AdminForm();
                    adminForm.Show();
                    this.Hide();
                    break;
                case UserRole.Teacher:
                    TeacherForm teacherForm = new TeacherForm();
                    teacherForm.Show();
                    this.Hide();
                    break;
                case UserRole.Student:
                    StudentForm studentForm = new StudentForm();
                    studentForm.Show();
                    this.Hide();
                    break;
                case UserRole.User:
                    UserForm userForm = new UserForm();
                    userForm.Show();
                    this.Hide();
                    break;
                default:
                    MessageBox.Show("У вас немає доступу до цієї частини програми.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }
            else
            {
                MessageBox.Show("Невірний логін або пароль. Спробуйте ще раз.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }



    }
    }

