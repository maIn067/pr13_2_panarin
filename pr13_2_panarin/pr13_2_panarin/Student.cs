using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_2_panarin
{
    class Student
    {
        private string name;
        private string surname;
        private string recordBookNumber;
        private string Facultet;
        private string Group;
        public Student(string name, string surname, string recordBookNumber, string Facultet, string Group)
        {
            this.name = name;
            this.surname = surname;
            this.recordBookNumber = recordBookNumber;
            this.Facultet = Facultet;
            this.Group = Group;
        }
        public string getName()
        {
            return this.name;
        }
        public string getSurname()
        {
            return this.surname;
        }
        public string getRecordBookNumber()
        {
            return this.recordBookNumber;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setSurname(string surname)
        {
            this.surname = surname;
        }
        public void setRecordBookNumber(string recordBookNumber)
        {
            this.recordBookNumber = recordBookNumber;
        }

        public string getFacultet()
        {
            return this.Facultet;
        }

        public string getGroup()
        {
            return this.Group;
        }

        public void setFacultet(string Facultet)
        {
            this.Facultet = Facultet;
        }

        public void setGroup(string Group)
        {
            this.Group = Group;
        }
    }
}
