using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lib
{
namespace LibrarySearch
    {
        class Program
        {
            static void Main(string[] args)
            {
                // دیتابیس کتاب‌ها (لیست نمونه)
                Dictionary<string, string> library = new Dictionary<string, string>()
            {
                { "me gefor you", "kage1 - radif A" },
                { "every thing is finish", "kage 2 - radif C" },
                { "me after you", "kage 5 - radif B" },
                { "vildorant history", "kage 3 - radif F" },
                { "shafae zendgi", "kage 6 - radif D" }
            };

                Console.OutputEncoding = System.Text.Encoding.UTF8; // برای نمایش درست فارسی
                Console.InputEncoding = System.Text.Encoding.UTF8;

                Console.Write("book name: ");
                string bookName = Console.ReadLine();

                // جستجو در کتابخانه
                if (library.ContainsKey(bookName))
                {
                    Console.WriteLine("✔ book is here.");
                    Console.WriteLine("📍 location: " + library[bookName]);
                }
                else
                {
                    Console.WriteLine("❌ book is not here.");
                }

                Console.WriteLine("\nEXIT...");
                Console.ReadKey();
            }
        }
    }
}
    

