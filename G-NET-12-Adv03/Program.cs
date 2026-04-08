using System;
using System.Collections.Generic;

namespace G_NET_12_Adv03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1

            //List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //Console.WriteLine("Grades:");
            //Console.WriteLine(string.Join(", ", grades));

            //Console.WriteLine("Count: " + grades.Count);
            //Console.WriteLine("First: " + grades[0]);
            //Console.WriteLine("Last: " + grades[grades.Count - 1]);

            //grades.Sort();
            //Console.WriteLine("\nAfter Sorting:");
            //Console.WriteLine(string.Join(", ", grades));

            //int g = grades.Find(x => x > 90);
            //Console.WriteLine("First grade > 90: " + g);

            //var fail = grades.FindAll(x => x < 75);
            //Console.WriteLine("Failing Grades:");
            //Console.WriteLine(string.Join(", ", fail));

            //grades.RemoveAll(x => x < 75);
            //Console.WriteLine("After removing failing:");
            //Console.WriteLine(string.Join(", ", grades));

            //Console.WriteLine("Has 100? " + grades.Contains(100));

            //var list = grades.ConvertAll(x => "Grade: " + x);
            //Console.WriteLine(string.Join(" | ", list));

            #endregion

            #region Exercise 2

            //Console.WriteLine("\n--- Leaderboard ---");

            //SortedList<int, string> board = new();

            //board[500] = "Ahmed";
            //board[200] = "Sara";
            //board[800] = "Ali";
            //board[350] = "Mona";

            //foreach (var item in board)
            //{
            //    Console.WriteLine(item.Key + " : " + item.Value);
            //}

            //Console.WriteLine("First Key: " + board.Keys[0]);
            //Console.WriteLine("First Value: " + board.Values[0]);

            //Console.WriteLine("Has 500? " + board.ContainsKey(500));

            //if (board.TryGetValue(999, out string name))
            //    Console.WriteLine(name);
            //else
            //    Console.WriteLine("Player not found");

            //board.Remove(200);

            //Console.WriteLine("After remove 200:");
            //foreach (var item in board)
            //{
            //    Console.WriteLine(item.Key + " : " + item.Value);
            //}

            #endregion

            #region Exercise 3

            //Console.WriteLine("\n--- Phone Book ---");

            //Dictionary<string, string> phone = new();

            //phone["Ali"] = "111";
            //phone["Sara"] = "222";
            //phone["Mona"] = "333";
            //phone["Omar"] = "444";

            //phone["Ali"] = "999"; // update

            //try
            //{
            //    phone.Add("Ali", "000");
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine("Error: " + e.Message);
            //}

            //bool ok = phone.TryAdd("Ali", "555");
            //Console.WriteLine("TryAdd: " + ok);

            //Console.WriteLine("Has 'Test'? " + phone.ContainsKey("Test"));

            //Console.WriteLine(phone.GetValueOrDefault("Test", "Not Found"));

            //Console.WriteLine("Keys:");
            //Console.WriteLine(string.Join(", ", phone.Keys));

            //Console.WriteLine("Values:");
            //Console.WriteLine(string.Join(", ", phone.Values));

            #endregion

            #region Exercise 4

            //Console.WriteLine("\n--- Emails ---");

            //HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase);

            //emails.Add("ahmed@test.com");
            //emails.Add("AHMED@test.com");
            //emails.Add("sara@test.com");
            //emails.Add("Sara@Test.com");

            //Console.WriteLine("Count: " + emails.Count);

            //HashSet<int> A = new() { 1, 2, 3, 4, 5 };
            //HashSet<int> B = new() { 4, 5, 6, 7, 8 };

            //var u = new HashSet<int>(A);
            //u.UnionWith(B);
            //Console.WriteLine("Union: " + string.Join(", ", u));

            //var i = new HashSet<int>(A);
            //i.IntersectWith(B);
            //Console.WriteLine("Intersect: " + string.Join(", ", i));

            //var e1 = new HashSet<int>(A);
            //e1.ExceptWith(B);
            //Console.WriteLine("Except: " + string.Join(", ", e1));

            //Console.WriteLine("Is {1,2} subset? " + new HashSet<int> { 1, 2 }.IsSubsetOf(A));

            #endregion

            #region Exercise 5

            //Console.WriteLine("\n--- Queue ---");

            //Queue<string> q = new();

            //q.Enqueue("Report.pdf");
            //q.Enqueue("Invoice.pdf");
            //q.Enqueue("Letter.docx");
            //q.Enqueue("Resume.pdf");
            //q.Enqueue("Photo.jpg");

            //Console.WriteLine(string.Join(", ", q));
            //Console.WriteLine("Count: " + q.Count);

            //Console.WriteLine("Next: " + q.Peek());

            //while (q.Count > 0)
            //{
            //    Console.WriteLine("Printing: " + q.Dequeue());
            //}

            //if (!q.TryDequeue(out string item2))
            //    Console.WriteLine("Queue empty");

            #endregion

            #region Exercise 6

            //Console.WriteLine("\n--- Browser ---");

            //Stack<string> st = new();

            //st.Push("google.com");
            //st.Push("github.com");
            //st.Push("stackoverflow.com");
            //st.Push("youtube.com");
            //st.Push("claude.ai");

            //Console.WriteLine("Current: " + st.Peek());

            //for (int x = 0; x < 3; x++)
            //{
            //    Console.WriteLine("Back from: " + st.Pop());
            //}

            //Console.WriteLine("Now: " + st.Peek());

            //st.Clear();

            //if (!st.TryPop(out string page))
            //    Console.WriteLine("No pages");

            #endregion
        }
    }
}