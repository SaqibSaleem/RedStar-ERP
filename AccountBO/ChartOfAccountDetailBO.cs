using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountBO
{
    public class ChartOfAccountDetailBO
    {
        public List<AccountGroupBO> cAccountGroupBO { get; set; }
        public List<ParentAccount> cParentAccount { get; set; }

        public List<AccountNatureBO> cAccountNatureBO { set; get; }
    }
    public class ParentAccount
    {
        public int Id { get; set; }
        public string AccountName { get; set; }
    }
}