using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Library
{
    internal class Member
    {
        public Member(string name): this(Guid.NewGuid().ToString(), name)
        {}

        [JsonConstructor]
        public Member(string ID, string name)
        {
            this.ID = ID;
            this.Name = name;
        }
        public string ID { get; set; }
        public string Name { get; set; }

    }
}
