using System;
using System.Collections.Generic;
using System.Text;

namespace Hobby_Hub.Models
{
    public class City
    {
        public int CityId { get; set; }
        public string CityName { get; set; }

        public City(int id, string name)
        {
            CityId = id;
            CityName = name;
        }
    }
}
