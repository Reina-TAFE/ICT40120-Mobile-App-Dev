using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAUIWeek5MVC;
using MAUIWeek5MVC.models;

namespace MAUIWeek5MVC.Controllers
{
    internal class PersonController
    {
        APIService apiService = new APIService();

        public List<Person> GetPeople(bool orderAlphabetically = true)
        {
            return apiService.GetPeople().OrderBy(equals => equals.FirstName).ToList();
        }
    }
}
