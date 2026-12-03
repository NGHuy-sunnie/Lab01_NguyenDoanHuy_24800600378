using System;
using System.Collections.Generic;
using System.Text;

namespace Bai_01
{
    internal class GetFeedback
    {
        static public string GetFeed(string t, string g)
        {
            string feedback = "";
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == g[i])
                    feedback += "+";
                else if (t.Contains(g[i].ToString()));
                feedback += "?";
            }
            return feedback;
        }
    }
}
