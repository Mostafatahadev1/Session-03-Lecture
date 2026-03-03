using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_03_Lecture
{
    // Inheritance => is a relationship between classes where one class (called the child or derived class) inherits the properties and behaviors of another class (called the parent or base class). The child class can also have its own additional properties and behaviors, and it can override the inherited ones if needed.
    public class Employee: person
    {

        public decimal Salary { get; set; } = default!;
    }
}

// Is a relationship  // Inhertance is may be correctly described as an "is a" relationship, meaning that an instance of the child class (Employee) is also an instance of the parent class (person). This allows us to use an Employee object wherever a person object is expected, and it also means that Employee inherits all the properties and behaviors of person, while also adding its own unique features (like Salary in this case).
// Employee is a person

// person => Base class - Parent class
// Employee => Derived class - Child class



