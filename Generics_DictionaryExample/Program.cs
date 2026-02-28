using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics_DictionaryExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            C# Dictionary<TKey, TValue> class uses the concept of hashtable.
            C# Dictionary stores values on the basis of key. 
            C#Dictionary stors key ,value format of data.
            It contains unique keys only.(don't add duplicate key here.if you add duplicate key it will throw error.
            By the help of key, we can easily search or remove elements
            Synatx of Dictionary class:
            ===========================
            Dictionary<TKey, TValue> obj=new Dictionary<TKey, TValue>();
            ===============================================================
            Note:TKey  you can give any datatype,TValue you can give any datatype value
            Key must be unique.same key can't repeat multiple times.if you repeat it will throw error.
             */
            Dictionary<string, string> names = new Dictionary<string, string>();
            names.Add("1", "test");//key  should unique
            names.Add("2", "test2");
            names.Add("3", "test3");//Value place you can add duplicate values also.if value is duplicate it will not throw any error.
            names.Add("4", "test3");//Dictionary allow duplicate values
          //  names.Add("4", "test3");//in Dictionary key should be unique.if key duplicate it will throw error.
            names.Add("5", "test3");
            //whatever the order you registered same order it will add in the dictionary.
            //*to hold the values of Dictionary we  use KeyValuePair<key,value> in foreach loop.
            Console.WriteLine("==============I am printing string, string data starts here===============");
            foreach (KeyValuePair<string, string> kv in names)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============I am printing string, string data ends here===============");
            /*output:
1 - test
2 - test2
3 - test3
4 - test3
5 - test3
*/
            //Second combination  taken <int,string>
            //Here Key you can take any datatype and value you can take any datattype.
            //key should be unique.don't add duplicate key.it will throw error
            //value can be duplicate .if value is duplicate it will not throw any error.
            Dictionary<int, string> dictObj = new Dictionary<int, string>();
            dictObj.Add(1, "a");
            dictObj.Add(2, "b");
            dictObj.Add(3, "c");
            dictObj.Add(4, "d");
            dictObj.Add(5, "e");
            dictObj.Add(6, "f");
            dictObj.Add(7, "g");
            dictObj.Add(8, "h");
           // dictObj.Add(8, "i");//here it will throw run time error.key should not duplicate.compiletime it will not throw any error.only runtime it will hrow error.
            Console.WriteLine("==============I am printing int, string  data starts here===============");
            foreach (KeyValuePair<int, string> kv in dictObj)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============I am printing int, string  data ends here===============");


            //here combination is Dictionary<int, int> means key is int value and value should pass as int value.
            //Same combination of dattype values should be add here.but don't add duplicate key.
            Dictionary<int, int> dictintintObj = new Dictionary<int, int>();
            dictintintObj.Add(1, 11);
            dictintintObj.Add(2, 12);
            dictintintObj.Add(3, 13);
            dictintintObj.Add(4, 14);
            dictintintObj.Add(5, 15);
            dictintintObj.Add(6, 16);
            dictintintObj.Add(7, 17);
            dictintintObj.Add(8, 18);
            // dictintintObj.Add(8, "19");//here it will throw run time error.key should not duplicate.compiletime it will not throw any error.only runtime it will hrow error.
            Console.WriteLine("==============I am printing int, int data starts here===============");
            foreach (KeyValuePair<int, int> kv in dictintintObj)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============I am printing int, int  data ends here===============");

            /*
             Errors are 2 types
            1.compiletime error:if you write the code,in that time if you face any error ,we called that error is compiletime error.
            2.Runtime error:if you exceute the program if you face error at running the program that error we called runtime error.
            */
          
            Dictionary<string, int> dictstringintObj = new Dictionary<string, int>();
            dictstringintObj.Add("1", 11);
            dictstringintObj.Add("2", 12);
            dictstringintObj.Add("3", 13);
            dictstringintObj.Add("4", 14);
            dictstringintObj.Add("5", 15);
            dictstringintObj.Add("6", 16);
            dictstringintObj.Add("7", 17);
            dictstringintObj.Add("8", 18);
            //dictstringintObj.Add("8", 19);//here it will throw run time error.key should not duplicate.compiletime it will not throw any error.only runtime it will throw error.
            Console.WriteLine("==============I am printing string, int data starts here===============");
            foreach (KeyValuePair<string, int> kv in dictstringintObj)
            {
                Console.WriteLine(kv.Key + " - " + kv.Value);
            }
            Console.WriteLine("==============I am printing string, int  data ends here===============");



            Console.ReadLine();
        }
    }
}
