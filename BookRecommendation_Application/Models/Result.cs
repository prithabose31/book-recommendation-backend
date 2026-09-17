using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRecommendation_Application.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public Book Data { get; set; }
        public string Message { get; set; }

    }
}
