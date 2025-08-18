using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAUIWeek5MVC.models;

namespace MAUIWeek5MVC
{
    internal class APIService
    {

        List<Person> people = [
            new() {FirstName = "Aaron", LastName = "Rogers"},
            new() {FirstName = "Reina", LastName = "Rowalnds"},
            new() {FirstName = "Jacob", LastName = "Peters"},
            new() {FirstName = "Jeremy", LastName = "Briggs"}
            ];

        public List<Person> GetPeople() 
        { 
            return people;
        }

    }
}
