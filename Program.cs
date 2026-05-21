using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Public_AccessModifier
{
    class Accessmodifier
    {
        public int a = 10;
        public void Method()
        {
            Console.WriteLine("this is access modifer:" + a);
        }
    }
    class PublicAccessModifier
    {
        public void Method()
        {
            Accessmodifier accessmodifier = new Accessmodifier();
            Console.WriteLine("this is public access modifier:" + accessmodifier.a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Accessmodifier accessmodifier1 = new Accessmodifier();
            accessmodifier1.Method();
            Console.WriteLine("value unde the public access modifier:" + accessmodifier1.a);
            PublicAccessModifier publicAccessModifier = new PublicAccessModifier();
            publicAccessModifier.Method(); 
            
        }
    }
}
