using System;
using System.Collections.Generic;
using System.IO;

class Question
{
    public string Category;
    public string Text;
    public List<string> Answers;
    public List<int> CorrectAnswers;
}

class Program
{
    static string currentUser = "";

    static List<Question> questions = new List<Question>();

    static void Main()
    {
        LoadQuestions();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nQUIZ APP");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("0. Exit");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login();
                    break;

                case "2":
                    Register();
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("error");
                    break;
            }
        }
    }

    static void Register()
    {
        Console.Write("enter login: ");
        string login = Console.ReadLine();

        if (File.Exists("users.txt"))
        {
            string[] users = File.ReadAllLines("users.txt");

            foreach (string user in users)
            {
                string[] parts = user.Split('|');

                if (parts.Length >= 1 && parts[0] == login)
                {
                    Console.WriteLine("login already exists");
                    return;
                }
            }
        }

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        Console.Write("Enter date of birth DD.MM.YYYY ");
        string birthDate = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter("users.txt", true))
        {
            writer.WriteLine(login + "|" + password + "|" + birthDate);
        }

        Console.WriteLine("successful");
    }

    static void Login()
    {
        Console.Write("Enter login: ");
        string login = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        if (!File.Exists("users.txt"))
        {
            Console.WriteLine("error");
            return;
        }

        string[] users = File.ReadAllLines("users.txt");

        foreach (string user in users)
        {
            string[] parts = user.Split('|');

            if (parts.Length >= 3 &&
                parts[0] == login &&
                parts[1] == password)
            {
                currentUser = login;
                Console.WriteLine("Login successful!");
                UserMenu();
                return;
            }
        }

        Console.WriteLine("error");
    }

    static void UserMenu()
    {
        bool menu = true;

        while (menu)
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1. Start quiz");
            Console.WriteLine("2. Previous results");
            Console.WriteLine("3. Top 20");
            Console.WriteLine("4. Settings");
            Console.WriteLine("0. Logout");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ChooseCategory();
                    break;

                case "2":
                    ShowResults();
                    break;

                case "3":
                    ShowTop20();
                    break;

                case "4":
                    Settings();
                    break;

                case "0":
                    menu = false;
                    break;

                default:
                    Console.WriteLine("error");
                    break;
            }
        }
    }

    static void ChooseCategory()
    {
        Console.WriteLine("\nQUIZ CATEGORIES");
        Console.WriteLine("1. History");
        Console.WriteLine("2. Geography");
        Console.WriteLine("3. Biology");
        Console.WriteLine("4. Mixed quiz");

        Console.Write("Choose category: ");
        string choice = Console.ReadLine();

        string category = "";

        switch (choice)
        {
            case "1":
                category = "History";
                break;

            case "2":
                category = "Geography";
                break;

            case "3":
                category = "Biology";
                break;

            case "4":
                category = "Mixed";
                break;

            default:
                Console.WriteLine("error");
                return;
        }

        StartQuiz(category);
    }

    static void StartQuiz(string category)
    {
        List<Question> selectedQuestions = new List<Question>();

        foreach (Question question in questions)
        {
            if (category == "Mixed" || question.Category == category)
            {
                selectedQuestions.Add(question);
            }
        }

        if (selectedQuestions.Count < 20)
        {
            Console.WriteLine("Not enough questions! You need at least 20.");
            return;
        }

        Random random = new Random();

        for (int i = 0; i < selectedQuestions.Count; i++)
        {
            int randomIndex = random.Next(i, selectedQuestions.Count);

            Question temp = selectedQuestions[i];
            selectedQuestions[i] = selectedQuestions[randomIndex];
            selectedQuestions[randomIndex] = temp;
        }

        int score = 0;

        for (int i = 0; i < 20; i++)
        {
            Question question = selectedQuestions[i];

            Console.WriteLine("\nQuestion " + (i + 1) + "/20");
            Console.WriteLine(question.Text);

            for (int j = 0; j < question.Answers.Count; j++)
            {
                Console.WriteLine((j + 1) + ". " + question.Answers[j]);
            }

            Console.WriteLine("Enter answer numbers separated by commas:");
            Console.Write("Your answer  ");

            string answer = Console.ReadLine();

            string[] parts = answer.Split(',');

            List<int> userAnswers = new List<int>();

            foreach (string part in parts)
            {
                int number;

                if (int.TryParse(part.Trim(), out number))
                {
                    userAnswers.Add(number);
                }
            }

            userAnswers.Sort();

            List<int> correctAnswers = new List<int>(question.CorrectAnswers);
            correctAnswers.Sort();

            if (userAnswers.Count == correctAnswers.Count)
            {
                bool correct = true;

                for (int j = 0; j < userAnswers.Count; j++)
                {
                    if (userAnswers[j] != correctAnswers[j])
                    {
                        correct = false;
                    }
                }

                if (correct)
                {
                    score++;
                }
            }
        }

        Console.WriteLine("\nQUIZ RESULT");
        Console.WriteLine("Correct answers: " + score + "/20");

        SaveResult(category, score);
    }

    static void SaveResult(string category, int score)
    {
        using (StreamWriter writer = new StreamWriter("results.txt", true))
        {
            writer.WriteLine(currentUser + "|" + category + "|" + score);
        }

        Console.WriteLine("Result saved!");
    }

    static void ShowResults()
    {
        Console.WriteLine("\nYOUR RESULTS");

        if (!File.Exists("results.txt"))
        {
            Console.WriteLine("error");
            return;
        }

        string[] results = File.ReadAllLines("results.txt");

        foreach (string result in results)
        {
            string[] parts = result.Split('|');

            if (parts.Length >= 3 && parts[0] == currentUser)
            {
                Console.WriteLine(
                    "Category: " + parts[1] +
                    " | Score: " + parts[2] + "/20"
                );
            }
        }
    }

    static void ShowTop20()
    {
        Console.WriteLine("\nTOP 20");

        if (!File.Exists("results.txt"))
        {
            Console.WriteLine("error");
            return;
        }

        List<string> results = new List<string>(
            File.ReadAllLines("results.txt")
        );

        results.Sort((a, b) =>
        {
            int scoreA = Convert.ToInt32(a.Split('|')[2]);
            int scoreB = Convert.ToInt32(b.Split('|')[2]);

            return scoreB.CompareTo(scoreA);
        });

        int count = 0;

        foreach (string result in results)
        {
            string[] parts = result.Split('|');

            if (parts.Length >= 3)
            {
                count++;

                Console.WriteLine(
                    count + ". " + parts[0] +
                    " - " + parts[2] + "/20"
                );

                if (count == 20)
                {
                    break;
                }
            }
        }
    }

    static void Settings()
    {
        Console.WriteLine("\nSETTINGS");
        Console.WriteLine("1. Change password");
        Console.WriteLine("2. Change date of birth");

        Console.Write("Choose an option: ");
        string choice = Console.ReadLine();

        if (!File.Exists("users.txt"))
        {
            return;
        }

        string[] users = File.ReadAllLines("users.txt");

        for (int i = 0; i < users.Length; i++)
        {
            string[] parts = users[i].Split('|');

            if (parts.Length >= 3 && parts[0] == currentUser)
            {
                if (choice == "1")
                {
                    Console.Write("Enter new password: ");
                    parts[1] = Console.ReadLine();
                }
                else if (choice == "2")
                {
                    Console.Write("Enter new date of birth: ");
                    parts[2] = Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("error");
                    return;
                }

                users[i] = parts[0] + "|" + parts[1] + "|" + parts[2];

                File.WriteAllLines("users.txt", users);

                Console.WriteLine("Settings update");
                return;
            }
        }
    }

    static void LoadQuestions()
    {
        if (!File.Exists("questions.txt"))
        {
            return;
        }

        string[] lines = File.ReadAllLines("questions.txt");

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts.Length < 4)
            {
                continue;
            }

            Question question = new Question();

            question.Category = parts[0];
            question.Text = parts[1];

            question.Answers = new List<string>(
                parts[2].Split(';')
            );

            question.CorrectAnswers = new List<int>();

            string[] correct = parts[3].Split(',');

            foreach (string number in correct)
            {
                int answerNumber;

                if (int.TryParse(number, out answerNumber))
                {
                    question.CorrectAnswers.Add(answerNumber);
                }
            }

            questions.Add(question);
        }
    }
}
