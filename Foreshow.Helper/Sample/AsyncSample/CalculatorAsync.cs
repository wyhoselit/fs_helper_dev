using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncSample
{
    public class CalculatorAsync
    {
        //http://blogs.infosupport.com/c-5-0-async-explained-as-simple-as-possible/
        public async Task<int> Start(int n1,int n2)
        {
            var r =  await Calulate(n1, n2);
            return r;
        }
        public async Task<int> Calulate(int n1, int n2)
        {
            Task<int> t = new Task<int>(BackGroundCalculate, new Tuple<int,int>(n1,n2));
            
            t.Start();
            var r =  await t;
            return r;
        }

        
        private int BackGroundCalculate(object arg)
        {
            Thread.Sleep(2000);
            Tuple<int, int> numbers = (Tuple<int, int>)arg;
            return numbers.Item1 + numbers.Item2;
        }

        

    }
}
