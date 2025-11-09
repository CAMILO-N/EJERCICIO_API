using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Generic;

namespace ApiRestRandomUser.Models
{
    public class RandomUserResponse
    {
        public List<User> results { get; set; }
    }
    public class User
    {
        public Name name { get; set; }
        public string gender { get; set; }
        public Location location { get; set; }
        public Picture picture { get; set; }
        public string email { get; set; }
    }

    public class Name
    {
        public string title { get; set; }
        public string first { get; set; }
        public string last { get; set; }
    }

    public class Location
    {
        public string country { get; set; }
        public string city { get; set; }
    }

    public class Picture
    {
        public string large { get; set; }
    }
}
