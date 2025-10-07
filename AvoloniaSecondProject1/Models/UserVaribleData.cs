using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvoloniaSecondProject1.Data;

namespace AvoloniaSecondProject1.Models
{
    static class UserVaribleData
    {
        public static User selectedUserInMainWindow { get; set; }
        public static Item selectedItemOutMainWindow { get; set; }

        public static Roli selectedroliInProject { get; set; }
        public static Baskets selectedBsketInMainWindow { get; set; }
    }
}
