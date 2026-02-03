using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.AppData
{
    internal class Connect
    {
        public static Database1Entities3 c;
        public static Database1Entities3 context
        {
            get
            {
                if (c == null)
                    c = new Database1Entities3();
                return c;
            }
        }

    }
}
