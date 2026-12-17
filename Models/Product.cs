using System;

namespace MyMvcProject.Models;

public class Product
{
        public int Id {set; get;}

        public string Name {set; get;} = string.Empty;

        public float Price {set; get;}

        public string Category {set; get;}  = string.Empty;

        public string Description {set; get;} = string.Empty;



}
