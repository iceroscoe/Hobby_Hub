using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.ViewModels;

namespace Hobby_Hub.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<Interest> Interests { get; set; } = new List<Interest>();

        public Category(int id, string name)
        {
            CategoryId = id;
            CategoryName = name;
        }
    }
}
