using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._4
{
    using System;

    public class Course
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }

        public Course(string title, string description, string author, decimal price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Курс: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Цена: {Price:C}");
            Console.WriteLine($"Описание: {Description}");
        }

        public virtual void StartCourse()
        {
            Console.WriteLine($"Курс \"{Title}\" начат");
        }
    }

    public class VideoCourse : Course
    {
        public int VideoCount { get; set; }
        public int TotalDuration { get; set; }

        public VideoCourse(string title, string description, string author, decimal price, int videoCount, int totalDuration)
            : base(title, description, author, price)
        {
            VideoCount = videoCount;
            TotalDuration = totalDuration;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Видео: {VideoCount}, Общая длительность: {TotalDuration} мин");
        }

        public override void StartCourse()
        {
            base.StartCourse();
            Console.WriteLine("Загрузка видео материалов...");
        }
    }

    public class TextCourse : Course
    {
        public int ChapterCount { get; set; }
        public int TextVolume { get; set; }

        public TextCourse(string title, string description, string author, decimal price, int chapterCount, int textVolume)
            : base(title, description, author, price)
        {
            ChapterCount = chapterCount;
            TextVolume = textVolume;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Глав: {ChapterCount}, Объем текста: {TextVolume} стр");
        }

        public override void StartCourse()
        {
            base.StartCourse();
            Console.WriteLine("Открытие текстовых материалов...");
        }
    }

    public class InteractiveCourse : Course
    {
        public int ExerciseCount { get; set; }
        public string CheckSystem { get; set; }

        public InteractiveCourse(string title, string description, string author, decimal price, int exerciseCount, string checkSystem)
            : base(title, description, author, price)
        {
            ExerciseCount = exerciseCount;
            CheckSystem = checkSystem;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Упражнений: {ExerciseCount}, Система проверки: {CheckSystem}");
        }

        public override void StartCourse()
        {
            base.StartCourse();
            Console.WriteLine("Подключение к системе проверки...");
        }

        public void SubmitExercise(int exerciseNumber)
        {
            Console.WriteLine($"Упражнение {exerciseNumber} отправлено в систему {CheckSystem}");
        }
    }

    class Program
    {
        static void Main()
        {
            var videoCourse = new VideoCourse("C# для начинающих", "Основы программирования", "Иван Второй", 4999, 45, 720);
            var textCourse = new TextCourse("Алгоритмы и структуры данных", "Теория алгоритмов", "Дарья Елизарова", 2999, 12, 350);
            var interactiveCourse = new InteractiveCourse("Python продвинутый", "Продвинутые техники", "Донателло Ахматов", 7999, 25, "AutoCheck Pro");

            Course[] courses = { videoCourse, textCourse, interactiveCourse };

            foreach (var course in courses)
            {
                course.DisplayInfo();
                course.StartCourse();
                Console.WriteLine();
            }

            interactiveCourse.SubmitExercise(1);
        }
    }
}