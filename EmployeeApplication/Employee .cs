using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EmployeeApplication
{
    public class Employee
    {

        private string empID;
        private string fnameline;
        private string lnameline;
        private string positionline;



        public Employee()
        {
            this.empID = "";
            this.fnameline = "";
            this.lnameline = "";
            this.positionline = "";


        }
        public string ID
        {
            get { return this.empID; }
            set { this.empID = value; }
        }

        public string FirstName 
        {
            get { return this.fnameline; }
            set { this.fnameline = value; }
        }

        public string LastName
        {
            get { return this.lnameline; }
            set { this.lnameline = value; }
        }

        public string Position
        {
            get { return this.positionline; }
            set { this.positionline = value; }
        }


        public Employee(string id, string fName, string lName, string pos)
        {
            this.empID = id;
            this.fnameline = fName;
            this.lnameline = lName;
            this.positionline = pos;

        }
    }
}
