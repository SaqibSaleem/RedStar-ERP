using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SecurityBO
{
    public class UserBOLookup
    {
        public List<SecZoneBO> cSecZoneBO { set; get; }
        public List<UserBranch> cUserBranch { set; get; }
    }
    public class UserBranch
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}