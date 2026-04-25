using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class EmployeeNamespace : Form
    {
        private List<Employee> employeeList = new List<Employee>();
        public EmployeeNamespace()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Employee newEmployee = new Employee(
                empID.Text,
                fnameline.Text,
                fnameline.Text,
                positionline.Text

            );

            employeeList.Add(newEmployee);

            datagridviewemployeyees.DataSource = null;
            datagridviewemployeyees.DataSource = employeeList;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            empID.Clear();
            fnameline.Clear();
            lnameline.Clear();
            positionline.Clear();
            empID.Focus();
            datagridviewemployeyees.ClearSelection();
        }

    }
}
