using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_03_Lecture
{
    public class student : person
    {
        // one => 3 (Name , Age , Major)
        public string Major { get; set; } = default!;
    }
}
