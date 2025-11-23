using System.ComponentModel;

namespace Projekt_1
{
    internal class Program
    {
        static List<string> korzina = new List<string>();

        static void Main(string[] args)
        {
            bool menu = true;
            while (menu)
            {
                Console.WriteLine("Добро пожаловать в онлайн магазин ВанекДоставистоБыстро :) ");
                Console.WriteLine("\n   Каталог товаров");
                Console.WriteLine("\n");
                Console.WriteLine("\n0  Открыть настройки приложения");
                Console.WriteLine("\n1  Новинки и хиты");
                Console.WriteLine("\n2  Десерты");
                Console.WriteLine("\n3  Овощи, грибы и зелень");
                Console.WriteLine("\n4  Молочное и яйца");
                Console.WriteLine("\n5  Пельмени и вареники");
                Console.WriteLine("\n6  Мороженое");
                Console.WriteLine("\n7  Сладкое к чаю");
                Console.WriteLine("\n8  Снеки и газировка");
                Console.WriteLine("\n9  Открыть Корзину");
                Console.WriteLine("\n10 Выйти");

                Console.WriteLine("\nВведите цифру выбранного пункта");
                string viborpynkta = Console.ReadLine();


                switch (viborpynkta)
                {
                    case "0":
                        NastroikiPrilosheniya();
                        break;
                    case "1":
                        NovinkiAndXiti();
                        break;
                    case "2":
                        Desert();
                        break;
                    case "3":
                        OvoshiGribiAndZelenushka();
                        break;
                    case "4":
                        MilkAndBolls();
                        break;
                    case "5":
                        PelmeshiAndVareniki();
                        break;
                    case "6":
                        IceCream();
                        break;
                    case "7":
                        SladkoeKChay();
                        break;
                    case "8":
                        SneckAndGaz();
                        break;
                    case "9":
                        PokazatKorzinu();
                        break;
                    case "10":
                        menu = false;
                        break;
                }



                //Настройки




                static void NastroikiPrilosheniya()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n   Вы зашли в настройки");
                        Console.WriteLine("\n0  Изменить Цвет");
                        Console.WriteLine("\n1  Настроить уровень громкости уведомлений");
                        
                        Console.WriteLine("\n2  Изменить Цвет фона");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n3  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("  Выберете пункт настройки:");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                Console.Clear();
                                Console.WriteLine("Выберите цвет текста:");
                                Console.WriteLine("1  Желтый");
                                Console.WriteLine("2  Красный");
                                Console.WriteLine("3  Синий");
                                Console.WriteLine("4  Зеленый");
                                Console.WriteLine("5  Темно-красный");
                                Console.WriteLine("6  Стандартный");

                                Console.Write("Ваш выбор: ");
                                string viborCveta = Console.ReadLine();

                                switch (viborCveta)
                                {
                                    case "1":
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine("  Цвет изменен на желтый");
                                        break;

                                    case "2":
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("  Цвет изменен на красный");
                                        break;

                                    case "3":
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        Console.WriteLine("  Цвет изменен на синий");
                                        break;

                                    case "4":
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        Console.WriteLine("  Цвет изменен на зеленый");
                                        break;
                                    case "5":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        Console.WriteLine("  Цвет изменен на Темно-красный");
                                        break;
                                    case "6":
                                        Console.ResetColor();
                                        Console.WriteLine("  Цвет сброшен на стандартный!");
                                        break;
                                    default:
                                        Console.WriteLine("  Неверный выбор!");
                                        break;
                                }

                                Console.WriteLine("Нажмите любую клавишу чтобы продолжить");
                                Console.ReadKey();
                                break;


                            case "1":
                                Console.Clear();
                                Console.WriteLine("Выберете уровень громкости уведомлений");
                                Console.WriteLine("1  10%");
                                Console.WriteLine("2  20%");
                                Console.WriteLine("3  30%");
                                Console.WriteLine("4  40%");
                                Console.WriteLine("5  50%");
                                Console.WriteLine("6  60%");
                                Console.WriteLine("7  70%");
                                Console.WriteLine("8  80%");
                                Console.WriteLine("9  90%");
                                Console.WriteLine("10 100%");
                                Console.Write("Введите число уровня громкости: ");
                                string gromkost = Console.ReadLine();

                                switch (gromkost)
                                {
                                    case "1":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 10%");
                                        Console.WriteLine("  Успешно!");
                                        break;

                                    case "2":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 20%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "3":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 30%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "4":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 40%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "5":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 50%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "6":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 60%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "7":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 70%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "8":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 80%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "9":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 90%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    case "10":
                                        Console.WriteLine("  Уровень громкости уведомлений изменен на 100%");
                                        Console.WriteLine("  Успешно!");
                                        break;
                                    default:
                                        Console.WriteLine("  Неверный выбор!");
                                        break;
                                }

                                Console.WriteLine("Нажмите любую клавишу чтобы продолжить");
                                Console.ReadKey();
                                break;                          
                            case "2":
                                Console.Clear();
                                Console.WriteLine("Выберите цвет текста:");
                                Console.WriteLine("1  Тифани");
                                Console.WriteLine("2  Голубой");
                                Console.WriteLine("3  Стандартный");

                                Console.Write("Ваш выбор: ");
                                string viborCvetafona = Console.ReadLine();

                                switch (viborCvetafona)
                                {
                                    case "1":
                                        Console.BackgroundColor = ConsoleColor.Cyan;
                                        Console.WriteLine("  Цвет изменен на Тифани");
                                        break;

                                    case "2":
                                        Console.BackgroundColor = ConsoleColor.Blue;
                                        Console.WriteLine("  Цвет изменен на Голубой");
                                        break;

                                    case "3":
                                        Console.ResetColor();
                                        Console.WriteLine("  Цвет сброшен на стандартный!");
                                        break;
                                    default:
                                        Console.WriteLine("  Неверный выбор!");
                                        break;
                                }

                                Console.WriteLine("Нажмите любую клавишу чтобы продолжить");
                                Console.ReadKey();
                                break;
                            case "3":
                                podmeni = false;
                                break;
                        }
                    }
                }




                //Новинки и хиты




                static void NovinkiAndXiti()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Новинки и хиты  ");
                        Console.WriteLine("\n0  Кола Добрый Зеро 2л                  139Руб");
                        Console.WriteLine("\n1  Черный бургер Город                  255Руб");
                        Console.WriteLine("\n2  Киевская котлета                     199Руб");
                        Console.WriteLine("\n3  Дубайский шоколад со стекловатой    1139Руб");
                        Console.WriteLine("\n4  Сырники                              219Руб");
                        Console.WriteLine("\n5  Торт Бельгийский шоколад             469Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Кола Добрый Зеро 2л - 139Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Черный бургер Город - 255Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add("Киевская котлета - 199Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Дубайский шоколад со стекловатой - 1139Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Сырники - 219Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Торт Бельгийский шоколад - 469Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }




                //Десерты



                static void Desert()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Десерты  ");
                        Console.WriteLine("\n0  Молочный ломтик                       75Руб");
                        Console.WriteLine("\n1  Крем десерт Коровка из кореновки      40Руб");
                        Console.WriteLine("\n2  Творожный десерт чудо                 75Руб");
                        Console.WriteLine("\n3  Шоколадный батончик Сникерс           85Руб");
                        Console.WriteLine("\n4  Батончик КИт-Кат                     129Руб");
                        Console.WriteLine("\n5  Шок.Батончик Твикс                    85Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add(" Молочный ломтик - 75Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Крем десерт Коровка из кореновки - 40Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add("Творожный десерт чудо - 75Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Шоколадный батончик Сникерс - 85Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Батончик КИт-Кат - 129Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Шок.Батончик Твикс - 85Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }



                //Овощи, грибы и зелень




                static void OvoshiGribiAndZelenushka()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Овощи, грибы и зелень");
                        Console.WriteLine("\n0  Розовые томаты Азербайджан           209Руб/500гр.");
                        Console.WriteLine("\n1  Огурцы среднеплодные гладкие         169Руб/600гр.");
                        Console.WriteLine("\n2  Перец ласточка                       99Руб/500гр.");
                        Console.WriteLine("\n3  Картофель Россия                     99Руб/1500гр.");
                        Console.WriteLine("\n4  Шампиньоны                           99Руб/250гр.");
                        Console.WriteLine("\n5  Белокочанная капуста                 99Руб/1500гр. - 2000гр.");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Розовые томаты Азербайджан - 209Руб/500гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Огурцы среднеплодные гладкие - 169Руб/600гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add("Перец ласточка - 99Руб/500гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Картофель Россия - 99Руб/1500гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Шампиньоны - 99Руб/250гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Белокочанная капуста - 99Руб/1500гр. - 2000гр.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }


                //Молочное и яйца



                static void MilkAndBolls()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Молочное и яйца  ");
                        Console.WriteLine("\n0  Молоко Домик в деревне 2.5%           97Руб");
                        Console.WriteLine("\n1  Молоко Агуша для детей 2.5%           59Руб");
                        Console.WriteLine("\n2  Перепелиное яйцо 20 шт.              145Руб");
                        Console.WriteLine("\n3  Куриное яйцо 10 шт.                  109Руб");
                        Console.WriteLine("\n4  Яичный белок                         139Руб");
                        Console.WriteLine("\n5  Сметана Простоквашено 10%            109Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Молоко Домик в деревне 2.5% - 97Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Молоко Агуша для детей 2.5% - 59Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add(" Перепелиное яйцо 20 шт - 145Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Куриное яйцо 10 шт. - 109Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Яичный белок - 139Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Сметана Простоквашено 10% - 109Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }


                //Пельмени и вареники



                static void PelmeshiAndVareniki()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Пельмени и вареники");
                        Console.WriteLine("\n0  Пельмени из говядины                  379Руб");
                        Console.WriteLine("\n1  Пельмени из свинины                   399Руб");
                        Console.WriteLine("\n2  Пельмени с мясом овощами и имбирем    385Руб");
                        Console.WriteLine("\n3  Микро пельмени с индейкой             279Руб");
                        Console.WriteLine("\n4  Вареники с кортофелем и грибами       285Руб");
                        Console.WriteLine("\n5  Вареники с вишней                     399Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Пельмени из говядины - 379Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Пельмени из свинины - 399Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add(" Пельмени с мясом овощами и имбирем - 385Руб\"");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Микро пельмени с индейкой - 279Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Вареники с кортофелем и грибами - 285Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Вареники с вишней - 399Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }


                //Мороженое



                static void IceCream()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Мороженое  ");
                        Console.WriteLine("\n0  Шоколадный пломбир в стаканчике       78Руб");
                        Console.WriteLine("\n1  Ванильный  пломбир в стаканчике       78Руб");
                        Console.WriteLine("\n2  Крем-брюле в рожке                    99Руб");
                        Console.WriteLine("\n3  Ведро пломбир с шок.крошкой          479Руб");
                        Console.WriteLine("\n4  Эскимо                               110Руб");
                        Console.WriteLine("\n5  Фруктовый лед                         69Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Шоколадный пломбир в стаканчике - 78Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Ванильный  пломбир в стаканчике - 78Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add(" Крем-брюле в рожке - 99Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Ведро пломбир с шок.крошкой - 479Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Эскимо - 110Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Фруктовый лед - 69Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }


                //Сладкое к чаю



                static void SladkoeKChay()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Сладкое к чаю");
                        Console.WriteLine("\n0  Медовик торт                         236Руб");
                        Console.WriteLine("\n1  Торт сникерс                         499Руб");
                        Console.WriteLine("\n2  Заварные трубочки                    120Руб/шт.");
                        Console.WriteLine("\n3  Бисквитный рулет                     125Руб");
                        Console.WriteLine("\n4  Круассан с шоколадом                 199Руб");
                        Console.WriteLine("\n5  Пончик                                69Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Медовик торт - 236Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Торт сникерс - 499Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add("Заварные трубочки - 120Руб/шт.");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add(" Бисквитный рулет - 125Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Круассан с шоколадом - 199Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Пончик - 69Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }



                //Снеки и газировка



                static void SneckAndGaz()
                {
                    bool podmeni = true;
                    while (podmeni)
                    {
                        Console.Clear();
                        Console.WriteLine("\n  Вы зашли в меню - Снеки и газировка");
                        Console.WriteLine("\n0  Кола Добрый 2л                       139Руб");
                        Console.WriteLine("\n1  Фанта Добрый 2л                      139Руб");
                        Console.WriteLine("\n2  Дюшес Черноголовка                   129Руб");
                        Console.WriteLine("\n3  Чипсы лэйс с крабом                  169Руб");
                        Console.WriteLine("\n4  Читос сырные                          79Руб");
                        Console.WriteLine("\n5  Арахис васаби                         69Руб");
                        Console.WriteLine("\n");
                        Console.WriteLine("\n6  Назад в главное меню");
                        Console.WriteLine("\n");
                        Console.WriteLine("Что вы хотите добавить в корзину?");
                        string viborpynktapodmenu = Console.ReadLine();

                        switch (viborpynktapodmenu)
                        {
                            case "0":
                                korzina.Add("Кола Добрый 2л - 139Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "1":
                                korzina.Add("Фанта Добрый 2л - 139Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "2":
                                korzina.Add("Дюшес Черноголовка - 129Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "3":
                                korzina.Add("Чипсы лэйс с крабом - 169Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "4":
                                korzina.Add("Читос сырные - 79Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "5":
                                korzina.Add("Арахис васаби - 69Руб");
                                Console.WriteLine("Добавлено в корзину!");
                                Console.ReadKey();
                                break;
                            case "6":
                                podmeni = false;
                                break;
                        }
                    }
                }


                //Корзина



                static void PokazatKorzinu()
                {
                    bool vKorzine = true;

                    while (vKorzine)
                    {
                        Console.Clear();
                        Console.WriteLine("  Ваша корзина  ");

                        if (korzina.Count == 0)
                        {
                            Console.WriteLine("Корзина пуста");
                        }
                        else
                        {
                            Console.WriteLine("Ваши товары:");
                            Console.WriteLine("\n");


                            int sum = 0;
                            for (int i = 0; i < korzina.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {korzina[i]}");
                                string tovar = korzina[i];
                                if (tovar.Contains("139Руб")) sum += 139;
                                else if (tovar.Contains("255Руб")) sum += 255;
                                else if (tovar.Contains("199Руб")) sum += 199;
                                else if (tovar.Contains("1139Руб")) sum += 1139;
                                else if (tovar.Contains("219Руб")) sum += 219;
                                else if (tovar.Contains("469Руб")) sum += 469;
                                else if (tovar.Contains("75Руб")) sum += 75;
                                else if (tovar.Contains("40Руб")) sum += 40;
                                else if (tovar.Contains("85Руб")) sum += 85;
                                else if (tovar.Contains("129Руб")) sum += 129;
                                else if (tovar.Contains("209Руб")) sum += 209;
                                else if (tovar.Contains("169Руб")) sum += 169;
                                else if (tovar.Contains("99Руб")) sum += 99;
                                else if (tovar.Contains("97Руб")) sum += 97;
                                else if (tovar.Contains("59Руб")) sum += 59;
                                else if (tovar.Contains("145Руб")) sum += 145;
                                else if (tovar.Contains("109Руб")) sum += 109;
                                else if (tovar.Contains("379Руб")) sum += 379;
                                else if (tovar.Contains("399Руб")) sum += 399;
                                else if (tovar.Contains("385Руб")) sum += 385;
                                else if (tovar.Contains("279Руб")) sum += 279;
                                else if (tovar.Contains("285Руб")) sum += 285;
                                else if (tovar.Contains("78Руб")) sum += 78;
                                else if (tovar.Contains("110Руб")) sum += 110;
                                else if (tovar.Contains("69Руб")) sum += 69;
                                else if (tovar.Contains("479Руб")) sum += 479;
                                else if (tovar.Contains("236Руб")) sum += 236;
                                else if (tovar.Contains("499Руб")) sum += 499;
                                else if (tovar.Contains("120Руб")) sum += 120;
                                else if (tovar.Contains("125Руб")) sum += 125;
                                else if (tovar.Contains("79Руб")) sum += 79;
                            }

                            Console.WriteLine($"\nОбщая сумма:{sum}Руб");
                            Console.WriteLine("\n");
                            Console.WriteLine("1 - Оформить заказ");
                            Console.WriteLine("0 - Назад");
                            string oformlenie = Console.ReadLine();

                            switch (oformlenie)
                            {
                                case "1":
                                    Console.WriteLine($"Заказ оформлен! Сумма:{sum}Руб");
                                    Console.WriteLine("Спасибо за покупку!");
                                    Console.WriteLine("Нажмите любую клавишу");
                                    Console.ReadKey();
                                    vKorzine = false;
                                    break;
                                case "0":
                                    vKorzine = false;
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }
}
