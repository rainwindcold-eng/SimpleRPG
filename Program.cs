using System;

class Program
{
    const int MAP_SIZE = 5;

    static void Main()
    {
        // Игровые характеристики
        int health = 100;
        int enemyHealth = 60;
        int score = 0;
        int potions = 3;

        // Координаты игрока и противника
        int playerRow = 2;
        int playerCol = 2;

        int enemyRow = 2;
        int enemyCol = 3;

        bool isPlaying = true;
        bool victory = false;
        bool defeat = false;

        int turns = 0;

        // Массив для хранения игровых сообщений
        string[] logs = new string[10];
        int logCount = 0;

        AddLog(logs, ref logCount, "Игра началась!");
        AddLog(logs, ref logCount, "Ты встретил скелета.");

        Console.WriteLine("================================");
        Console.WriteLine("          SIMPLE RPG");
        Console.WriteLine("================================");

        // Основной игровой цикл
        while (isPlaying && !victory && !defeat)
        {
            turns++;

            Console.WriteLine("\n--- ХОД " + turns + " ---");

            Console.WriteLine("Здоровье: " + health);
            Console.WriteLine("Здоровье скелета: " + enemyHealth);
            Console.WriteLine("Зелья: " + potions);
            Console.WriteLine("Очки: " + score);

            // Проверка состояния здоровья
            if (health <= 0)
            {
                health = 0;
                defeat = true;
            }
            else if (health <= 30)
            {
                Console.WriteLine("Внимание! Здоровье критически низкое!");
            }
            else
            {
                Console.WriteLine("Состояние: всё хорошо.");
            }

            if (defeat)
                break;

            DrawMap(playerRow, playerCol, enemyRow, enemyCol);

            Console.WriteLine("\nДоступные команды:");
            Console.WriteLine("move up/down/left/right - движение");
            Console.WriteLine("attack skeleton - атака");
            Console.WriteLine("heal - лечение");
            Console.WriteLine("wait - пропустить ход");
            Console.WriteLine("map - показать карту");
            Console.WriteLine("logs - журнал событий");
            Console.WriteLine("help - помощь");
            Console.WriteLine("exit или q - выход");

            Console.Write("\nКоманда: ");

            // Обработка строк
            string input = Console.ReadLine() ?? "";

            input = input.Trim().ToLower();

            string[] parts = input.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );

            if (parts.Length == 0)
            {
                Console.WriteLine("Ты ничего не ввёл.");
                continue;
            }

            string command = parts[0];

            // Обработка игровых команд
            switch (command)
            {
                case "move":

                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Укажи направление движения.");
                        break;
                    }

                    int newRow = playerRow;
                    int newCol = playerCol;

                    string direction = parts[1];

                    if (direction == "up")
                        newRow--;
                    else if (direction == "down")
                        newRow++;
                    else if (direction == "left")
                        newCol--;
                    else if (direction == "right")
                        newCol++;
                    else
                    {
                        Console.WriteLine("Неизвестное направление.");
                        break;
                    }

                    // Проверка границ массива
                    if (newRow < 0 ||
                        newRow >= MAP_SIZE ||
                        newCol < 0 ||
                        newCol >= MAP_SIZE)
                    {
                        Console.WriteLine("Нельзя выйти за границы карты!");
                        break;
                    }

                    // Нельзя занять клетку противника
                    if (newRow == enemyRow && newCol == enemyCol)
                    {
                        Console.WriteLine("На пути стоит скелет!");
                        break;
                    }

                    playerRow = newRow;
                    playerCol = newCol;

                    AddLog(logs, ref logCount, "Игрок переместился.");

                    Console.WriteLine("Ты переместился.");

                    break;

                case "attack":

                    string target = "скелет";

                    if (parts.Length > 1)
                        target = parts[1];

                    if (target != "скелет" && target != "skeleton")
                    {
                        Console.WriteLine("Такого противника нет.");
                        break;
                    }

                    // Проверяем расстояние до противника
                    int distance =
                        Math.Abs(playerRow - enemyRow) +
                        Math.Abs(playerCol - enemyCol);

                    if (distance > 1 || enemyHealth <= 0)
                    {
                        Console.WriteLine("Скелет слишком далеко!");
                        break;
                    }

                    enemyHealth -= 30;
                    score += 10;

                    if (enemyHealth < 0)
                        enemyHealth = 0;

                    Console.WriteLine("Ты нанёс 30 урона!");

                    AddLog(logs, ref logCount, "Игрок атаковал скелета.");

                    if (enemyHealth == 0)
                    {
                        victory = true;

                        AddLog(logs, ref logCount, "Скелет побеждён!");

                        Console.WriteLine("Ты победил скелета!");
                    }
                    else
                    {
                        health -= 20;

                        if (health < 0)
                            health = 0;

                        Console.WriteLine("Скелет нанёс тебе 20 урона!");
                    }

                    break;

                case "heal":

                    if (potions > 0 && health < 100)
                    {
                        health += 30;

                        if (health > 100)
                            health = 100;

                        potions--;

                        Console.WriteLine("Ты восстановил здоровье!");

                        AddLog(logs, ref logCount, "Игрок использовал зелье.");
                    }
                    else
                    {
                        Console.WriteLine("Лечение невозможно.");
                    }

                    break;

                case "wait":

                    int enemyDistance =
                        Math.Abs(playerRow - enemyRow) +
                        Math.Abs(playerCol - enemyCol);

                    if (enemyDistance <= 1 && enemyHealth > 0)
                    {
                        health -= 35;

                        if (health < 0)
                            health = 0;

                        Console.WriteLine("Скелет атаковал тебя!");
                    }
                    else
                    {
                        Console.WriteLine("Ты пропустил ход.");
                    }

                    break;

                case "map":

                    DrawMap(playerRow, playerCol, enemyRow, enemyCol);

                    break;

                case "logs":

                    ShowLogs(logs, logCount);

                    break;

                case "help":

                    Console.WriteLine("Используй команды из списка.");
                    break;

                case "exit":
                case "q":

                    isPlaying = false;

                    AddLog(logs, ref logCount, "Игрок покинул игру.");

                    break;

                default:

                    Console.WriteLine("Неизвестная команда!");
                    break;
            }

            // Проверка поражения
            if (health <= 0)
            {
                health = 0;
                defeat = true;
            }

            // Защита счёта
            if (score < 0)
                score = 0;
        }

        // Завершение игры
        Console.WriteLine("\n================================");

        if (victory)
        {
            Console.WriteLine("ПОБЕДА! Ты победил скелета!");
        }
        else if (defeat)
        {
            Console.WriteLine("ПОРАЖЕНИЕ! Твоё здоровье закончилось.");
        }
        else
        {
            Console.WriteLine("Ты покинул игру.");
        }

        Console.WriteLine("Итоговый счёт: " + score);
        Console.WriteLine("Количество ходов: " + turns);

        Console.WriteLine("================================");

        Console.WriteLine("Нажми любую клавишу для выхода.");
        Console.ReadKey();
    }

    // Отображение игрового поля
    static void DrawMap(
        int playerRow,
        int playerCol,
        int enemyRow,
        int enemyCol)
    {
        char[,] map = new char[MAP_SIZE, MAP_SIZE];

        // Заполняем карту
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int col = 0; col < map.GetLength(1); col++)
            {
                map[row, col] = '.';
            }
        }

        map[playerRow, playerCol] = 'P';
        map[enemyRow, enemyCol] = 'S';

        Console.WriteLine("\n--- КАРТА ---");

        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int col = 0; col < map.GetLength(1); col++)
            {
                Console.Write(map[row, col] + " ");
            }

            Console.WriteLine();
        }

        Console.WriteLine("P - игрок");
        Console.WriteLine("S - скелет");
    }

    // Добавление сообщения в журнал
    static void AddLog(
        string[] logs,
        ref int logCount,
        string message)
    {
        if (logCount < logs.Length)
        {
            logs[logCount] = message;
            logCount++;
        }
        else
        {
            for (int i = 1; i < logs.Length; i++)
            {
                logs[i - 1] = logs[i];
            }

            logs[logs.Length - 1] = message;
        }
    }

    // Вывод журнала
    static void ShowLogs(string[] logs, int logCount)
    {
        Console.WriteLine("\n--- ЖУРНАЛ СОБЫТИЙ ---");

        for (int i = 0; i < logCount; i++)
        {
            Console.WriteLine(logs[i]);
        }
    }
}