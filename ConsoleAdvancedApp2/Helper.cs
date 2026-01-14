using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAdvancedApp2
{
    public class Helper
    {
        static bool ArePair(char opening, char closing)
        {
            if (opening == '(' && closing == ')') return true;
            else if (opening == '{' && closing == '}') return true;
            else if (opening == '[' && closing == ']') return true;
            else return false;
        }
        public static bool AreParenthesesBalanced(string expr)
        {
            Stack<char> stack = new Stack<char>();
            int length = expr.Length;
            for(int i=0;i<length;i++)
            {
                if (expr[i]=='(' || expr[i]=='{' || expr[i]=='[')
                {
                    stack.Push(expr[i]);
                }
                else if (expr[i]==')' || expr[i]=='}' || expr[i]==']')
                {
                    if(stack.Count==0 || !ArePair(stack.Peek(), expr[i]))
                    {
                        return false;
                    }
                    else
                    {
                        stack.Pop();
                    }
                }
            }
            return stack.Count == 0 ? true : false;
        }
    }
}
