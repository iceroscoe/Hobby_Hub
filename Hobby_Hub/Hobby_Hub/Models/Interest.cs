using System;
using System.Collections.Generic;
using System.Text;

namespace Hobby_Hub.Models
{
    public class Interest
    {
        public int InterestId { get; set; }
        public string InterestName { get; set; }

        public Interest(int id, string name)
        {
            InterestId = id;
            InterestName = name;
        }
    }
}
