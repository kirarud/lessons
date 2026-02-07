using System;

namespace lessons
{
    class MainClass
    {
        public static void Main(string[] args)
        {
          
           
            Console.WriteLine(Car.instance.ls.ToString());
            Car.instance.go();
        }
    }
    class Car
    {
        public static Car instance = new Car(100);
        public int ls = 100;
        private Car(int input)
        {
            ls = input;

        }
        public void go()
        {
            var array = new int[] { 9,76,3,123,4245,23,53,2,52 };
            var minIndex1 = -1;
            var minIndex2 = -1;
            var minValue = int.MaxValue;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < minValue)
                {
                    minIndex2 = minIndex1;
                    minIndex1 = i;
                    minValue = array[i];
                }

            }
            Console.WriteLine((array[minIndex1]+array[minIndex2]).ToString());
                
        }
        public bool IsTriangle(int a,int b,int c)
        {
            bool result = false;

            if (a > b && a > c)
            {
                result = a < b + c;
            }
            if (b > a && b > c)
            {
                result = b < a + c;
            }
            if (c > b && c > a)
            {
                result = c < b + a;
            }

            return result;
        }
    }
}
