namespace Lab8._2_OOAP
{
    public partial class Form1 : Form
    {
        private ProjectManager _manager;
        private Customer _customer;
        private Programmer _programmer;
        private Tester _tester;

        public Form1()
        {
            InitializeComponent();
            SetupTeam();
        }

        private void SetupTeam()
        {
            _manager = new ProjectManager();

            _manager.LogMessage = (msg) => lstLog.Items.Add(msg);

            _customer = new Customer(_manager);
            _programmer = new Programmer(_manager);
            _tester = new Tester(_manager);

            _manager.ProjectCustomer = _customer;
            _manager.ProjectProgrammer = _programmer;
            _manager.ProjectTester = _tester;
        }

        private void btnCustomerRequest_Click(object sender, EventArgs e)
        {
            lstLog.Items.Add("-----------------------------------");
            lstLog.Items.Add("Замовник робить запит");
            _customer.Send("Необхідно розробити систему");
        }

        private void btnProgrammerDone_Click(object sender, EventArgs e)
        {
            lstLog.Items.Add("-----------------------------------");
            lstLog.Items.Add("Програміст звітує");
            _programmer.Send("Розробку системи завершено");
        }

        private void btnTesterBug_Click(object sender, EventArgs e)
        {
            lstLog.Items.Add("-----------------------------------");
            lstLog.Items.Add("Тестувальник повідомляє про помилку");
            _tester.Send("Виявлено критичний баг!");
        }
    }
}
