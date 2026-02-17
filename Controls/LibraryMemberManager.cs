using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class LibraryMemberManager
    {
        public LibraryMemberManager(List<Member> members)
        {
            this.Members = members; 
        }
        public List<Member> Members { get; set; }
        public void Register(string name)
        {
            Member member=new Member(name);
            Members.Add(member);
            Console.WriteLine($"Welcome {name} to our library your ID is :{member.ID} ");
        }
    }
}
