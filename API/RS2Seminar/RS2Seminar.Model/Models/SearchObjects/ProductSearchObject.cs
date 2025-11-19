using System;
using System.Collections.Generic;
using System.Text;

namespace RS2Seminar.Application.Models.SearchObjects
{
    public class ProductSearchObject : BaseSearchObject
    {
        public string? Code { get; set; }

        public string? CodeGTE { get; set; }
    }
}
