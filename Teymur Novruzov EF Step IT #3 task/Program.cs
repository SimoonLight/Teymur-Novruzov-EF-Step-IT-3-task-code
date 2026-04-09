using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Teymur_Novruzov_EF_Step_IT__3_task
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string KartNumber { get; set; }
        public double Money { get; set; }

        public User(int id, string name, string surname, string kartNumber, double money)
        {
            this.Id = id;
            this.Name = name;
            this.Surname = surname;
            this.KartNumber = kartNumber;
            this.Money = money;
            File.AppendAllText("Users.txt", $"Id:{this.Id},Name:{this.Name},Surname:{this.Surname},KartNumber:{this.KartNumber},Money:{this.Money}" + "\n");
        }
        public void Show()
        {
            Console.WriteLine($" Id : {this.Id}");
            Console.WriteLine($" Name : {this.Name}");
            Console.WriteLine($" Surname : {this.Surname}");
            Console.WriteLine($" Cart Number : {this.KartNumber}");
        }
    }

    internal class Program
    {
        static int Moving_(List<string> values, ref int number)
        {
            ConsoleKeyInfo first_page_chose_line = Console.ReadKey();
            if ((first_page_chose_line.Key == ConsoleKey.DownArrow) && number < values.Count - 1)
            {
                number++;
            }
            else if ((first_page_chose_line.Key == ConsoleKey.UpArrow) && number > 0)
            {
                number--;
            }
            else if (first_page_chose_line.Key == ConsoleKey.Enter)
            {
                return -1;
            }
            return number;
        }

        static int First_page()
        {
            int first_page_chose_number = 0;
            while (true)
            {

                Console.Clear();
                Console.WriteLine($"               ATM \n\n\n");

                for (int i = 0; i < first_page_options.Count; i++)
                {
                    Console.Write(first_page_options[i]);
                    if (first_page_chose_number == i)
                    {
                        Console.Write("   <--- ");
                    }
                    Console.WriteLine();
                }

                if ((Moving_(first_page_options, ref first_page_chose_number) == -1))
                {
                    return first_page_chose_number;
                }

            }
        }

        static int Second_page()
        {
            Console.Clear();
            Console.WriteLine($"               ATM \n\n\n");
            Console.Write(" Enter Cart code : ");
            string user_eter_code = Console.ReadLine();
            for (int i = 0; i < users.Count; i++)
            {
                if (user_eter_code == users[i].KartNumber)
                {
                    loading_page();
                    return i;
                }
            }

            void loading_page()
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("##################################");
                    Console.WriteLine("#                                #");
                    Console.WriteLine("#            Loading . . .       #");
                    Console.WriteLine("#                                #");
                    Console.WriteLine("##################################");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                }
            }

            return -1;
        }

        static int Third_page(int in_id)
        {
            List<string> third_page_options = new List<string>();
            third_page_options.Add(" Transfer money ");
            third_page_options.Add(" Exit ");
            int third_page_chose_number = 0;
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"               ATM \n\n\n");
                Console.WriteLine($"     Welcome {users[in_id].Name} {users[in_id].Surname} \n     Your money : {users[in_id].Money}\n\n");
                for (int i = 0; i < first_page_options.Count; i++)
                {
                    Console.Write(third_page_options[i]);
                    if (third_page_chose_number == i)
                    {
                        Console.Write("   <--- ");
                    }
                    Console.WriteLine();
                }


                if ((Moving_(third_page_options, ref third_page_chose_number) == -1))
                {
                    return third_page_chose_number;
                }

            }

            return 0;
        }

        static int Fourth_page(int user_id)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"               ATM \n\n\n");
                Console.WriteLine("    Select account : \n");
                for (int i = 0; i < users.Count; i++)
                {
                    if (i != user_id)
                    {
                        users[i].Show();
                        if (i != (users.Count) - 1)
                        {
                            Console.WriteLine("\n ---------------------------------------------- \n");
                        }

                    }
                }
                Console.WriteLine($" Exit [{users.Count}]\n\n");
                Console.Write(" Enter : ");
                string fourth_page_choose = Console.ReadLine();
                int fourth_page_choose_int = Int32.Parse(fourth_page_choose);
                if (fourth_page_choose_int == users.Count)
                {
                    break;
                }
                else if (fourth_page_choose_int >= 0 && fourth_page_choose_int < users.Count && fourth_page_choose_int != user_id)
                {
                    return fourth_page_choose_int;
                }
            }
            return users.Count;
        }

        static double Fifth_page(int user_id, int to_id)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"               ATM \n\n\n");
                Console.WriteLine($" Honorable {users[user_id].Name} {users[user_id].Surname} ");
                Console.WriteLine($" Your balance : {AskMoney(user_id)}\n");
                Console.Write(" Enter transfer money : ");
                string user_transfer_money = Console.ReadLine();
                int user_transfer_money_int = Int32.Parse(user_transfer_money);
                if (user_transfer_money_int <= users[user_id].Money)
                {
                    bool createNew = false;
                    string Teymur_mutex_name = "TN_Mutex_09042026";
                    using (var m = new Mutex(false, Teymur_mutex_name, out createNew))
                    {
                        if (m.WaitOne())
                        {
                            if (AskMoney(user_id) >= user_transfer_money_int)
                            {
                                Transfer_animation(user_transfer_money_int);
                                users[user_id].Money = users[user_id].Money - user_transfer_money_int;
                                users[to_id].Money = users[to_id].Money + user_transfer_money_int;
                                ChangeMoney(user_id, users[user_id].Money.ToString());
                            }
                            else
                            {
                                for (int i = 0; i < 2; i++)
                                {
                                    Console.Clear();
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("##################################");
                                    Console.WriteLine("#                                #");
                                    Console.WriteLine("#     Inappropriate Amount !!!   #");
                                    Console.WriteLine("#                                #");
                                    Console.WriteLine("##################################");
                                    Console.ResetColor();
                                    Thread.Sleep(2000);
                                }
                            }
                            m.ReleaseMutex();
                        }
                        else
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("##################################");
                            Console.WriteLine("#                                #");
                            Console.WriteLine("#  Has another proses, Wait !!!  #");
                            Console.WriteLine("#                                #");
                            Console.WriteLine("##################################");
                            Console.ResetColor();
                            Thread.Sleep(2000);
                        }
                    }

                }
                else
                {
                    for (int i = 0; i < 2; i++)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("##################################");
                        Console.WriteLine("#                                #");
                        Console.WriteLine("#     Inappropriate Amount !!!   #");
                        Console.WriteLine("#                                #");
                        Console.WriteLine("##################################");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                    }
                }

            }
            return 0;
        }

        static void Transfer_animation(double cost)
        {
            string str1;
            string str2;
            string str3;
            string str4;
            int num1 = 90;
            int num2 = 0;
            for (int i = 0; i < 10; i++)
            {
                str1 = "     ";
                str2 = "         ";
                str3 = "      ";
                str4 = "     ";
                if (num2 >= 10)
                {
                    if (str3.Length > 0)
                    {
                        str3 = str3.Remove(str3.Length - 1, 1);
                    }
                }
                if (num1 < 10)
                {
                    str4 += " ";
                }
                for (int j = 0; j < 5; j++)
                {
                    Console.Clear();
                    Console.WriteLine("                         Transfer \n\n");

                    Console.WriteLine($"  ______________   {str1}    _______________   {str2}    ______________  ");
                    Console.WriteLine($" |              |  {str1}   |     $$$$$     |  {str2}   |              | ");
                    Console.WriteLine($" |              |  {str1}   |    $$   $$    |  {str2}   |              | ");
                    Console.WriteLine($" |              |  {str1}   |    $$         |  {str2}   |              | ");
                    Console.WriteLine($" |{str4}{num1}%      |  {str1}   |     $$$$$     |  {str2}   |      {num2}%{str3}| ");
                    Console.WriteLine($" |              |  {str1}   |         $$    |  {str2}   |              | ");
                    Console.WriteLine($" |              |  {str1}   |    $$   $$    |  {str2}   |              | ");
                    Console.WriteLine($" |              |  {str1}   |     $$$$$     |  {str2}   |              | ");
                    Console.WriteLine($"  ______________   {str1}    _______________   {str2}    ______________  ");

                    str1 += " ";
                    if (str2.Length > 0)
                    {
                        str2 = str2.Remove(str2.Length - 1, 1);
                    }



                    //Thread.Sleep(1500);
                    Thread.Sleep(300);
                }

                num1 -= 10;
                num2 += 10;

            }

        }

        static List<string> first_page_options = new List<string>();
        static List<string> second_page_options = new List<string>();
        static List<User> users = new List<User>();


        static void DateBase_()
        {
            File.WriteAllText("Users.txt", "");
            first_page_options.Add(" Insert Cart ");
            first_page_options.Add(" Exit ");
            File.WriteAllText("cartNumbers.txt", "");
            User user_1 = new User(0, "Teymur", "Novruzov", "1234123412341234", 100);
            users.Add(user_1);
            User user_2 = new User(1, "Elnur", "Mensimov", "4321432143214321", 150);
            users.Add(user_2);
            User user_3 = new User(2, "Arif", "Quliyev", "1234432112344321", 200);
            users.Add(user_3);
            User user_4 = new User(3, "Cemil", "Huseynov", "4321123443211234", 250);
            users.Add(user_4);


        }

        static double AskMoney(int id_money)
        {
            string[] lines_str = File.ReadAllLines("Users.txt");
            for (int i = 0; i < lines_str.Length; i++)
            {
                bool checkker = false;
                string my_id = "";
                for (int k = 0; k < lines_str[i].Length; k++)
                {
                    if (lines_str[i][k] == 'I' && lines_str[i][k + 1] == 'd' && lines_str[i][k + 2] == ':')
                    {
                        for (int j = k + 3; j < lines_str[i].Length && lines_str[i][j] != ','; j++)
                        {
                            my_id += lines_str[i][j];
                        }
                        int my_od_int;
                        int.TryParse(my_id, out my_od_int);
                        if (id_money == my_od_int)
                        {
                            checkker = true;

                        }
                    }
                    if (checkker == true)
                    {


                        if (lines_str[i][k] == 'M' && lines_str[i][k + 1] == 'o' && lines_str[i][k + 2] == 'n' && lines_str[i][k + 3] == 'e' && lines_str[i][k + 4] == 'y' && lines_str[i][k + 5] == ':')
                        {
                            string mny = "";
                            for (int j = k + 6; j < lines_str[i].Length && lines_str[i][j] != '\n'; j++)
                            {
                                mny += lines_str[i][j];
                            }

                            double mny_num = Convert.ToDouble(mny);
                            if (double.TryParse(mny, out mny_num))
                            {
                                return mny_num;
                            }
                        }
                    }

                    my_id = "";
                }
            }
            return 0;
        }

        static void ChangeMoney(int sent_id, string sent_new_money)
        {
            string[] lines = File.ReadAllLines("Users.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');

                int id = int.Parse(parts[0].Split(':')[1]);
                if (id == sent_id)
                {
                    parts[4] = "Money:" + sent_new_money;

                    lines[i] = string.Join(",", parts);

                    break;
                }
            }
            File.WriteAllLines("Users.txt", lines);
        }

        static void Main(string[] args)
        {
            DateBase_();

            while (true)
            {
                int main_first_page_chouse = First_page();

                if (main_first_page_chouse == 0)
                {
                    while (true)
                    {

                        int main_second_page_chouse = Second_page();
                        if (main_second_page_chouse == -1)
                        {
                            break;
                        }
                        else
                        {

                            while (true)
                            {
                                int main_third_page_chouse = Third_page(main_second_page_chouse);
                                if (main_third_page_chouse == 1)
                                {
                                    break;
                                }
                                else
                                {
                                    while (true)
                                    {
                                        int main_fourth_page_chouse = Fourth_page(main_second_page_chouse);
                                        if (main_fourth_page_chouse == users.Count)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            Fifth_page(main_second_page_chouse, main_fourth_page_chouse);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                }
            }

        }
    }
}
