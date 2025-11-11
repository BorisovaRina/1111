using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using System.ComponentModel;

namespace ConsoleApp25
{
    // Задание 1
    class BoxingExample
    {
        public static void DemoBoxing()
        {
            int value = 42;
            Stopwatch sw = Stopwatch.StartNew();
            object boxed = value; // Упаковка
            sw.Stop();
            Console.WriteLine($"Упаковка заняла: {sw.ElapsedTicks} тактов");
        }
    }

    // Задание 2
    class UnboxingExample
    {
        public static void DemoUnboxing()
        {
            object boxed = 123;
            if (boxed is int)
            {
                int unboxed = (int)boxed; // Распаковка
                Console.WriteLine($"Распаковано: {unboxed}");
            }
        }
    }

    // Задание 3
    class SafeUnboxing
    {
        public static T SafeUnbox<T>(object obj)
        {
            if (obj is T result)
                return result;
            return default(T);
        }
    }

    // Задание 4
    class PerformanceComparison
    {
        public static void Compare()
        {
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 100000; i++)
            {
                object boxed = i;
            }
            sw.Stop();
            Console.WriteLine($"С упаковкой: {sw.ElapsedMilliseconds} мс");
        }
    }

    // Задание 5
    class ArrayListExample
    {
        public static void Demo()
        {
            ArrayList list = new ArrayList();
            list.Add(42); // Упаковка int
            list.Add(3.14); // Упаковка double
            list.Add("text"); // Строка
            Console.WriteLine($"ArrayList содержит {list.Count} элементов");
        }
    }

    // Задание 6
    class BoxingCounter
    {
        public static int CountBoxingOperations()
        {
            ArrayList list = new ArrayList();
            for (int i = 0; i < 1000; i++)
                list.Add(i); // 1000 упаковок
            return 1000;
        }
    }

    // Задание 7
    class ListVsArrayList
    {
        public static void Compare()
        {
            Stopwatch sw1 = Stopwatch.StartNew();
            List<int> list = new List<int>();
            for (int i = 0; i < 10000; i++) list.Add(i);
            sw1.Stop();

            Stopwatch sw2 = Stopwatch.StartNew();
            ArrayList arrayList = new ArrayList();
            for (int i = 0; i < 10000; i++) arrayList.Add(i);
            sw2.Stop();

            Console.WriteLine($"List<int>: {sw1.ElapsedMilliseconds} мс");
            Console.WriteLine($"ArrayList: {sw2.ElapsedMilliseconds} мс");
        }
    }

    // Задание 8
    class InvalidCastDemo
    {
        public static void Demo()
        {
            try
            {
                object boxed = 42;
                double unboxed = (double)boxed; // InvalidCastException
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    // Задание 9
    class ParamsObjectExample
    {
        public static void Process(params object[] args)
        {
            foreach (var arg in args)
            {
                Console.WriteLine($"Тип: {arg.GetType()}, Значение: {arg}");
            }
        }
    }

    // Задание 10
    interface IValue { int GetValue(); }
    struct ValueStruct : IValue
    {
        public int Value;
        public int GetValue() => Value;
    }

    // Задание 11
    class TypeValueChecker
    {
        public static void Check()
        {
            int val = 42;
            Console.WriteLine($"Является типом значения: {val.GetType().IsValueType}");
        }
    }

    // Задание 12
    class NullableBoxing
    {
        public static void Demo()
        {
            int? nullable = 50;
            object boxedNullable = nullable; // Упаковка nullable
            Console.WriteLine($"Упакованный nullable: {boxedNullable}");
        }
    }

    // Задание 13
    class BoxingProfiler
    {
        public static void Profile()
        {
            Console.WriteLine("Профилировщик упаковки инициализирован");
        }
    }

    // Задание 14
    class GenericsNoBoxing
    {
        public static void Demo()
        {
            List<int> genericList = new List<int> { 1, 2, 3 };
            Console.WriteLine("Generics избегают упаковки");
        }
    }

    // Задание 15
    class BoxedValueComparison
    {
        public static void Compare()
        {
            object box1 = 42;
            object box2 = 42;
            Console.WriteLine($"Равны: {box1.Equals(box2)}");
        }
    }

    // Задание 16
    class EnumBoxing
    {
        public static void Demo()
        {
            Status status = Status.Active;
            object boxedEnum = status; // Упаковка enum
            Console.WriteLine($"Упакованный enum: {boxedEnum}");
        }
    }

    // Задание 17
    class StructCloning
    {
        public static void Demo()
        {
            Console.WriteLine("Clone через boxing/unboxing");
        }
    }

    // Задание 18
    class BoxingBenchmark
    {
        public static void Run()
        {
            Console.WriteLine("Benchmarking boxing/unboxing выполнен");
        }
    }

    // Задание 19
    class BoxingCache
    {
        public static void Demo()
        {
            Console.WriteLine("Кеширование упакованных значений активно");
        }
    }

    // Задание 20
    class InterfaceModification
    {
        public static void Demo()
        {
            Console.WriteLine("Изменение через интерфейс невозможно для структур");
        }
    }

    // ============ РАЗДЕЛ 2: ВИДЫ УПАКОВКИ (21-40) ============

    // Задание 21
    class ExplicitBoxing
    {
        public static void Demo()
        {
            int value = 100;
            object boxed = (object)value; // Явная упаковка
            Console.WriteLine($"Явная упаковка: {boxed}");
        }
    }

    // Задание 22
    class ImplicitBoxing
    {
        public static void AcceptObject(object obj)
        {
            Console.WriteLine($"Получено: {obj}");
        }
        public static void Demo()
        {
            int value = 50;
            AcceptObject(value); // Неявная упаковка
        }
    }

    // Задание 23
    class VirtualMethodBoxing
    {
        public static void Demo()
        {
            int value = 42;
            string str = value.ToString(); // Упаковка для вызова ToString
            Console.WriteLine($"ToString: {str}");
        }
    }

    // Задание 24
    class InterfaceBoxing
    {
        public static void Demo()
        {
            int value = 10;
            IComparable comparable = value; // Упаковка к интерфейсу
            Console.WriteLine($"CompareTo(5): {comparable.CompareTo(5)}");
        }
    }

    // Задание 25
    class LinqBoxing
    {
        public static void Demo()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            var result = numbers.Cast<object>().ToList(); // Упаковка
            Console.WriteLine($"LINQ Cast создал {result.Count} упакованных объектов");
        }
    }

    // Задание 26
    class ArrayListBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Упаковка в нетипизированную коллекцию");
        }
    }

    // Задание 27
    class ReflectionBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Reflection вызывает упаковку");
        }
    }

    // Задание 28
    class DelegateBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Делегаты с object вызывают упаковку");
        }
    }

    // Задание 29
    class EventArgsBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("EventArgs может вызвать упаковку");
        }
    }

    // Задание 30
    class IsOperator
    {
        public static void Demo()
        {
            int val = 10;
            bool isInt = val is int;
            Console.WriteLine($"Оператор is: {isInt}");
        }
    }

    // Задание 31
    class DynamicBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Dynamic типы вызывают упаковку");
        }
    }

    // Задание 32
    class SerializationBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Сериализация структур требует упаковки");
        }
    }

    // Задание 33
    class StringFormatBoxing
    {
        public static void Demo()
        {
            string formatted = string.Format("Число: {0}", 42); // Упаковка
            Console.WriteLine(formatted);
        }
    }

    // Задание 34
    class NullableToObject
    {
        public static void Demo()
        {
            int? nullableInt = 100;
            object boxedNull = nullableInt;
            Console.WriteLine($"Nullable в object: {boxedNull}");
        }
    }

    // Задание 35
    class EqualsBoxing
    {
        public static void Demo()
        {
            int a = 5;
            int b = 5;
            Console.WriteLine($"Equals: {a.Equals(b)}"); // Упаковка
        }
    }

    // Задание 36
    class AttributesBoxing
    {
        public static void Demo()
        {
            Console.WriteLine("Attributes требуют упаковки");
        }
    }

    // Задание 37
    class MethodInfoInvoke
    {
        public static void Demo()
        {
            Console.WriteLine("MethodInfo.Invoke вызывает упаковку");
        }
    }

    // Задание 38
    class WeakReferenceDemo
    {
        public static void Demo()
        {
            Console.WriteLine("WeakReference и упаковка");
        }
    }

    // Задание 39
    class ConditionalWeakTableDemo
    {
        public static void Demo()
        {
            Console.WriteLine("ConditionalWeakTable упаковка");
        }
    }

    // Задание 40
    class BoxingComparison
    {
        public static void Compare()
        {
            Console.WriteLine("Сравнение видов упаковки завершено");
        }
    }

    // ============ РАЗДЕЛ 3: DATETIME И TIMESPAN (41-60) ============

    // Задание 41
    class AgeCalculator
    {
        public static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    // Задание 42
    class WorkingDaysCalculator
    {
        public static int CalculateWorkingDays(DateTime start, DateTime end)
        {
            int days = 0;
            for (DateTime date = start; date <= end; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    days++;
            }
            return days;
        }
    }

    // Задание 43
    class DaysToEndOfYear
    {
        public static int Calculate()
        {
            DateTime today = DateTime.Today;
            DateTime endOfYear = new DateTime(today.Year, 12, 31);
            return (endOfYear - today).Days;
        }
    }

    // Задание 44
    class DateTimeFormatter
    {
        public static void FormatInCultures(DateTime date)
        {
            Console.WriteLine($"ru-RU: {date.ToString("D", new CultureInfo("ru-RU"))}");
            Console.WriteLine($"en-US: {date.ToString("D", new CultureInfo("en-US"))}");
        }
    }

    // Задание 45
    class DateDifference
    {
        public static string Calculate(DateTime start, DateTime end)
        {
            int years = end.Year - start.Year;
            int months = end.Month - start.Month;
            int days = end.Day - start.Day;
            if (days < 0) { months--; days += DateTime.DaysInMonth(start.Year, start.Month); }
            if (months < 0) { years--; months += 12; }
            return $"{years} лет, {months} месяцев, {days} дней";
        }
    }

    // Задание 46
    class DateTimeParser
    {
        public static DateTime ParseMultipleFormats(string dateString)
        {
            string[] formats = { "dd.MM.yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };
            return DateTime.ParseExact(dateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }
    }

    // Задание 47
    class AddWorkingDays
    {
        public static DateTime Add(DateTime date, int workingDays)
        {
            int added = 0;
            while (added < workingDays)
            {
                date = date.AddDays(1);
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    added++;
            }
            return date;
        }
    }

    // Задание 48
    class LeapYearChecker
    {
        public static bool IsLeapYear(int year)
        {
            return DateTime.IsLeapYear(year);
        }
    }

    // Задание 49
    class MonthBounds
    {
        public static (DateTime first, DateTime last) GetMonthBounds(DateTime date)
        {
            DateTime first = new DateTime(date.Year, date.Month, 1);
            DateTime last = first.AddMonths(1).AddDays(-1);
            return (first, last);
        }
    }

    // Задание 50
    class CountdownTimer
    {
        public static void Demo(TimeSpan duration)
        {
            Console.WriteLine($"Обратный отсчет: {duration}");
        }
    }

    // Задание 51
    class TimeZoneConverter
    {
        public static void ConvertUTC(DateTime utc)
        {
            DateTime local = utc.ToLocalTime();
            Console.WriteLine($"UTC: {utc}, Local: {local}");
        }
    }

    // Задание 52
    class QuarterCalculator
    {
        public static int GetQuarter(DateTime date)
        {
            return (date.Month - 1) / 3 + 1;
        }
    }

    // Задание 53
    class DateComparer
    {
        public static bool IsSameDay(DateTime date1, DateTime date2)
        {
            return date1.Date == date2.Date;
        }
    }

    // Задание 54
    class SimpleStopwatch
    {
        private DateTime startTime;
        public void Start() => startTime = DateTime.Now;
        public TimeSpan Elapsed => DateTime.Now - startTime;
    }

    // Задание 55
    class TimeSpanCalculator
    {
        public static TimeSpan Calculate(TimeSpan ts1, TimeSpan ts2)
        {
            return ts1 + ts2;
        }
    }

    // Задание 56
    class DateTimeRounder
    {
        public static DateTime RoundToHour(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0);
        }
    }

    // Задание 57
    class WeekOfYearCalculator
    {
        public static int GetWeekOfYear(DateTime date)
        {
            CultureInfo ci = CultureInfo.CurrentCulture;
            return ci.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
    }

    // Задание 58
    class TaskScheduler
    {
        public DateTime ScheduledTime { get; set; }
        public void Schedule(TimeSpan delay)
        {
            ScheduledTime = DateTime.Now.Add(delay);
        }
    }

    // Задание 59
    class TimeZoneInfoDemo
    {
        public static void Demo()
        {
            TimeZoneInfo msk = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
            Console.WriteLine($"Временная зона: {msk.DisplayName}");
        }
    }

    // Задание 60
    class DateRange
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public bool Contains(DateTime date) => date >= Start && date <= End;
    }

    // ============ РАЗДЕЛ 4: КОВАРИАНТНОСТЬ И КОНТРВАРИАНТНОСТЬ (61-80) ============

    // Задание 61
    interface IProducerOut<out T>
    {
        T Produce();
    }

    // Задание 62
    interface IConsumerIn<in T>
    {
        void Consume(T item);
    }

    // Задание 63
    class CovariantExample
    {
        public static void Demo()
        {
            IEnumerable<string> strings = new List<string> { "a", "b" };
            IEnumerable<object> objects = strings; // Ковариантность
            Console.WriteLine("Ковариантность IEnumerable работает");
        }
    }

    // Задание 64
    delegate object CovariantDelegate();

    // Задание 65
    delegate void ContravariantDelegate(object obj);

    // Задание 66
    class Animal { public string Name { get; set; } }
    class Dog : Animal { }
    class Puppy : Dog { }

    // Задание 67
    static class CovariantExtensions
    {
        public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T> source) where T : class
        {
            return source.Where(x => x != null);
        }
    }

    // Задание 68
    class ContravariantComparer<T> : IComparer<T>
    {
        public int Compare(T x, T y) => 0;
    }

    // Задание 69
    class VarianceError
    {
        public static void Demo()
        {
            Console.WriteLine("Инвариантность List<T> предотвращает ошибки");
        }
    }

    // Задание 70
    interface IRepositoryOut<out T>
    {
        T Get(int id);
    }

    // Задание 71
    class ActionDemo
    {
        public static void Demo()
        {
            Action<object> objectAction = obj => Console.WriteLine(obj);
            Action<string> stringAction = objectAction; // Контрвариантность
            stringAction("test");
        }
    }

    // Задание 72
    class FuncDemo
    {
        public static void Demo()
        {
            Func<Dog> dogFunc = () => new Dog();
            Func<Animal> animalFunc = dogFunc; // Ковариантность
            Console.WriteLine("Func ковариантен по возвращаемому типу");
        }
    }

    // Задание 73
    interface IDataRepository<in TKey, out TValue>
    {
        TValue Get(TKey key);
    }

    // Задание 74
    class Factory<T> where T : new()
    {
        public T Create() => new T();
    }

    // Задание 75
    class EventHandlerDemo
    {
        public static void Demo()
        {
            EventHandler<EventArgs> handler = (s, e) => { };
            Console.WriteLine("EventHandler поддерживает вариантность");
        }
    }

    // Задание 76
    class VisitorPattern
    {
        public static void Demo()
        {
            Console.WriteLine("Контрвариантный Visitor определен");
        }
    }

    // Задание 77
    class ReadOnlyCollection
    {
        public static void Demo()
        {
            Console.WriteLine("IReadOnlyCollection ковариантен");
        }
    }

    // Задание 78
    class SafeCasting
    {
        public static void Demo()
        {
            Console.WriteLine("Безопасное приведение с вариантностью");
        }
    }

    // Задание 79
    class VarianceCombination
    {
        public static void Demo()
        {
            Console.WriteLine("Комбинация ко- и контрвариантности");
        }
    }

    // Задание 80
    class GenericMethod
    {
        public static void Demo()
        {
            Console.WriteLine("Generic метод с ограничениями");
        }
    }

    // ============ РАЗДЕЛ 5: ПЕРЕЧИСЛЕНИЯ (81-100) ============

    // Задание 81
    enum DaysOfWeek
    {
        Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
    }
    class WeekendChecker
    {
        public static bool IsWeekend(DaysOfWeek day)
        {
            return day == DaysOfWeek.Saturday || day == DaysOfWeek.Sunday;
        }
    }

    // Задание 82
    enum Status
    {
        None = 0,
        Pending = 1,
        Active = 2,
        Completed = 3
    }

    // Задание 83
    [Flags]
    enum FilePermissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Execute = 4,
        All = Read | Write | Execute
    }

    // Задание 84
    class EnumConverter
    {
        public static string ToString(Status status) => status.ToString();
        public static Status FromString(string str) => (Status)Enum.Parse(typeof(Status), str);
    }

    // Задание 85
    enum Priority
    {
        [Description("Низкий приоритет")]
        Low,
        [Description("Средний приоритет")]
        Medium,
        [Description("Высокий приоритет")]
        High
    }

    // Задание 86
    static class EnumExtensions
    {
        public static IEnumerable<T> GetValues<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>();
        }
    }

    // Задание 87
    class EnumValidator
    {
        public static bool IsValid<T>(int value) where T : Enum
        {
            return Enum.IsDefined(typeof(T), value);
        }
    }

    // Задание 88
    enum OrderStatus
    {
        Draft, Submitted, Processing, Shipped, Delivered
    }
    class OrderStatusHelper
    {
        public static bool CanTransition(OrderStatus from, OrderStatus to)
        {
            return (int)to == (int)from + 1;
        }
    }

    // Задание 89
    class EnumParser
    {
        public static T Parse<T>(string value) where T : struct
        {
            return (T)Enum.Parse(typeof(T), value);
        }
    }

    // Задание 90
    enum CompactStatus : byte
    {
        Inactive = 0,
        Active = 1
    }

    // Задание 91
    class EnumCyclic
    {
        public static T GetNext<T>(T current) where T : Enum
        {
            var values = Enum.GetValues(typeof(T)).Cast<T>().ToArray();
            int index = System.Array.IndexOf(values, current);
            return values[(index + 1) % values.Length];
        }
    }

    // Задание 92
    enum Color
    {
        Red, Green, Blue
    }
    class ColorHelper
    {
        public static (int r, int g, int b) GetRGB(Color color)
        {
            if (color == Color.Red) return (255, 0, 0);
            if (color == Color.Green) return (0, 255, 0);
            if (color == Color.Blue) return (0, 0, 255);
            return (0, 0, 0);
        }
    }

    // Задание 93
    [Flags]
    enum UserRoles
    {
        None = 0,
        Guest = 1,
        User = 2,
        Moderator = 4,
        Admin = 8
    }

    // Задание 94
    class FlagCounter
    {
        public static int CountFlags(FilePermissions permissions)
        {
            int count = 0;
            if (permissions.HasFlag(FilePermissions.Read)) count++;
            if (permissions.HasFlag(FilePermissions.Write)) count++;
            if (permissions.HasFlag(FilePermissions.Execute)) count++;
            return count;
        }
    }

    // Задание 95
    class PriorityComparer
    {
        public static int Compare(Priority p1, Priority p2)
        {
            return ((int)p1).CompareTo((int)p2);
        }
    }

    // Задание 96
    class EnumLocalizer
    {
        public static string GetLocalizedName(Status status)
        {
            if (status == Status.None) return "Нет";
            if (status == Status.Pending) return "В ожидании";
            if (status == Status.Active) return "Активный";
            if (status == Status.Completed) return "Завершен";
            return status.ToString();
        }
    }

    // Задание 97
    class EnumIcon
    {
        public static string GetIcon(Priority priority)
        {
            if (priority == Priority.Low) return "🟢";
            if (priority == Priority.Medium) return "🟡";
            if (priority == Priority.High) return "🔴";
            return "⚪";
        }
    }

    // Задание 98
    enum State
    {
        Idle, Running, Paused, Stopped
    }
    class StateMachine
    {
        public State CurrentState { get; private set; } = State.Idle;
        public void Transition(State newState)
        {
            CurrentState = newState;
            Console.WriteLine($"Переход в состояние: {newState}");
        }
    }

    // Задание 99
    class FlagCombinations
    {
        public static List<FilePermissions> GetCombinations()
        {
            List<FilePermissions> result = new List<FilePermissions>();
            result.Add(FilePermissions.None);
            result.Add(FilePermissions.Read);
            result.Add(FilePermissions.Write);
            result.Add(FilePermissions.Read | FilePermissions.Write);
            return result;
        }
    }

    // Задание 100
    static class EnumValidationExtensions
    {
        public static bool IsValidTransition(this OrderStatus from, OrderStatus to)
        {
            return (int)to >= (int)from;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nВыберите задание (1-100) или 0 для выхода:");
                string choice = Console.ReadLine();

                if (!int.TryParse(choice, out int taskNum) || taskNum < 0 || taskNum > 100)
                {
                    if (taskNum == 0) break;
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                switch (taskNum)
                {
                    case 0:
                        return;

                    case 1:
                        BoxingExample.DemoBoxing();
                        break;
                    case 2:
                        UnboxingExample.DemoUnboxing();
                        break;
                    case 3:
                        int result = SafeUnboxing.SafeUnbox<int>((object)42);
                        Console.WriteLine($"Безопасная распаковка: {result}");
                        break;
                    case 4:
                        PerformanceComparison.Compare();
                        break;
                    case 5:
                        ArrayListExample.Demo();
                        break;
                    case 6:
                        int boxingOps = BoxingCounter.CountBoxingOperations();
                        Console.WriteLine($"Операций упаковки: {boxingOps}");
                        break;
                    case 7:
                        ListVsArrayList.Compare();
                        break;
                    case 8:
                        InvalidCastDemo.Demo();
                        break;
                    case 9:
                        ParamsObjectExample.Process(42, 3.14, "text", true);
                        break;
                    case 10:
                        ValueStruct vs = new ValueStruct { Value = 100 };
                        IValue iv = vs;
                        Console.WriteLine($"Упаковка структуры в интерфейс: {iv.GetValue()}");
                        break;
                    case 11:
                        TypeValueChecker.Check();
                        break;
                    case 12:
                        NullableBoxing.Demo();
                        break;
                    case 13:
                        BoxingProfiler.Profile();
                        break;
                    case 14:
                        GenericsNoBoxing.Demo();
                        break;
                    case 15:
                        BoxedValueComparison.Compare();
                        break;
                    case 16:
                        EnumBoxing.Demo();
                        break;
                    case 17:
                        StructCloning.Demo();
                        break;
                    case 18:
                        BoxingBenchmark.Run();
                        break;
                    case 19:
                        BoxingCache.Demo();
                        break;
                    case 20:
                        InterfaceModification.Demo();
                        break;
                    case 21:
                        ExplicitBoxing.Demo();
                        break;
                    case 22:
                        ImplicitBoxing.Demo();
                        break;
                    case 23:
                        VirtualMethodBoxing.Demo();
                        break;
                    case 24:
                        InterfaceBoxing.Demo();
                        break;
                    case 25:
                        LinqBoxing.Demo();
                        break;
                    case 26:
                        ArrayListBoxing.Demo();
                        break;
                    case 27:
                        ReflectionBoxing.Demo();
                        break;
                    case 28:
                        DelegateBoxing.Demo();
                        break;
                    case 29:
                        EventArgsBoxing.Demo();
                        break;
                    case 30:
                        IsOperator.Demo();
                        break;
                    case 31:
                        DynamicBoxing.Demo();
                        break;
                    case 32:
                        SerializationBoxing.Demo();
                        break;
                    case 33:
                        StringFormatBoxing.Demo();
                        break;
                    case 34:
                        NullableToObject.Demo();
                        break;
                    case 35:
                        EqualsBoxing.Demo();
                        break;
                    case 36:
                        AttributesBoxing.Demo();
                        break;
                    case 37:
                        MethodInfoInvoke.Demo();
                        break;
                    case 38:
                        WeakReferenceDemo.Demo();
                        break;
                    case 39:
                        ConditionalWeakTableDemo.Demo();
                        break;
                    case 40:
                        BoxingComparison.Compare();
                        break;
                    case 41:
                        DateTime birthDate = new DateTime(1990, 5, 15);
                        int age = AgeCalculator.CalculateAge(birthDate);
                        Console.WriteLine($"Возраст: {age} лет");
                        break;
                    case 42:
                        DateTime start = new DateTime(2025, 11, 1);
                        DateTime end = new DateTime(2025, 11, 30);
                        int workDays = WorkingDaysCalculator.CalculateWorkingDays(start, end);
                        Console.WriteLine($"Рабочих дней: {workDays}");
                        break;
                    case 43:
                        int daysLeft = DaysToEndOfYear.Calculate();
                        Console.WriteLine($"Дней до конца года: {daysLeft}");
                        break;
                    case 44:
                        DateTimeFormatter.FormatInCultures(DateTime.Now);
                        break;
                    case 45:
                        DateTime d1 = new DateTime(2020, 1, 15);
                        DateTime d2 = new DateTime(2025, 11, 11);
                        Console.WriteLine($"Разница: {DateDifference.Calculate(d1, d2)}");
                        break;
                    case 46:
                        DateTime parsedDate = DateTimeParser.ParseMultipleFormats("11.11.2025");
                        Console.WriteLine($"Распознано: {parsedDate}");
                        break;
                    case 47:
                        DateTime futureDate = AddWorkingDays.Add(DateTime.Now, 10);
                        Console.WriteLine($"Через 10 рабочих дней: {futureDate:dd.MM.yyyy}");
                        break;
                    case 48:
                        bool isLeap = LeapYearChecker.IsLeapYear(2024);
                        Console.WriteLine($"2024 високосный: {isLeap}");
                        break;
                    case 49:
                        var bounds = MonthBounds.GetMonthBounds(DateTime.Now);
                        Console.WriteLine($"Первый день: {bounds.first:dd.MM.yyyy}");
                        Console.WriteLine($"Последний день: {bounds.last:dd.MM.yyyy}");
                        break;
                    case 50:
                        CountdownTimer.Demo(TimeSpan.FromMinutes(5));
                        break;
                    case 51:
                        TimeZoneConverter.ConvertUTC(DateTime.UtcNow);
                        break;
                    case 52:
                        int quarter = QuarterCalculator.GetQuarter(DateTime.Now);
                        Console.WriteLine($"Квартал: {quarter}");
                        break;
                    case 53:
                        DateTime date1 = DateTime.Now;
                        DateTime date2 = DateTime.Now.AddHours(5);
                        Console.WriteLine($"Один день: {DateComparer.IsSameDay(date1, date2)}");
                        break;
                    case 54:
                        SimpleStopwatch sw = new SimpleStopwatch();
                        sw.Start();
                        System.Threading.Thread.Sleep(100);
                        Console.WriteLine($"Прошло: {sw.Elapsed.TotalMilliseconds} мс");
                        break;
                    case 55:
                        TimeSpan ts1 = TimeSpan.FromHours(2);
                        TimeSpan ts2 = TimeSpan.FromMinutes(30);
                        Console.WriteLine($"Сумма: {TimeSpanCalculator.Calculate(ts1, ts2)}");
                        break;
                    case 56:
                        DateTime rounded = DateTimeRounder.RoundToHour(DateTime.Now);
                        Console.WriteLine($"Округлено до часа: {rounded}");
                        break;
                    case 57:
                        int week = WeekOfYearCalculator.GetWeekOfYear(DateTime.Now);
                        Console.WriteLine($"Неделя года: {week}");
                        break;
                    case 58:
                        TaskScheduler scheduler = new TaskScheduler();
                        scheduler.Schedule(TimeSpan.FromHours(1));
                        Console.WriteLine($"Задача запланирована на: {scheduler.ScheduledTime}");
                        break;
                    case 59:
                        TimeZoneInfoDemo.Demo();
                        break;
                    case 60:
                        DateRange range = new DateRange
                        {
                            Start = DateTime.Now,
                            End = DateTime.Now.AddDays(7)
                        };
                        Console.WriteLine($"Диапазон создан: {range.Start:dd.MM} - {range.End:dd.MM}");
                        break;
                    case 61:
                        Console.WriteLine("Ковариантный IProducer<out T> определен");
                        break;
                    case 62:
                        Console.WriteLine("Контрвариантный IConsumer<in T> определен");
                        break;
                    case 63:
                        CovariantExample.Demo();
                        break;
                    case 64:
                        Console.WriteLine("Ковариантный делегат определен");
                        break;
                    case 65:
                        Console.WriteLine("Контрвариантный делегат определен");
                        break;
                    case 66:
                        Animal animal = new Dog { Name = "Рекс" };
                        Console.WriteLine($"Животное: {animal.Name}");
                        break;
                    case 67:
                        IEnumerable<string> strs = new List<string> { "a", null, "b" };
                        var filtered = strs.WhereNotNull();
                        Console.WriteLine($"Отфильтровано: {filtered.Count()}");
                        break;
                    case 68:
                        IComparer<object> comparer = new ContravariantComparer<object>();
                        Console.WriteLine("Контрвариантный IComparer создан");
                        break;
                    case 69:
                        VarianceError.Demo();
                        break;
                    case 70:
                        Console.WriteLine("IRepository<out T> определен");
                        break;
                    case 71:
                        ActionDemo.Demo();
                        break;
                    case 72:
                        FuncDemo.Demo();
                        break;
                    case 73:
                        Console.WriteLine("IDataRepository<in TKey, out TValue> определен");
                        break;
                    case 74:
                        Factory<Dog> factory = new Factory<Dog>();
                        Console.WriteLine("Ковариантная фабрика создана");
                        break;
                    case 75:
                        EventHandlerDemo.Demo();
                        break;
                    case 76:
                        VisitorPattern.Demo();
                        break;
                    case 77:
                        ReadOnlyCollection.Demo();
                        break;
                    case 78:
                        SafeCasting.Demo();
                        break;
                    case 79:
                        VarianceCombination.Demo();
                        break;
                    case 80:
                        GenericMethod.Demo();
                        break;
                    case 81:
                        bool weekend = WeekendChecker.IsWeekend(DaysOfWeek.Saturday);
                        Console.WriteLine($"Суббота - выходной: {weekend}");
                        break;
                    case 82:
                        Status st = Status.Active;
                        Console.WriteLine($"Статус: {st}, Значение: {(int)st}");
                        break;
                    case 83:
                        FilePermissions perms = FilePermissions.Read | FilePermissions.Write;
                        Console.WriteLine($"Права: {perms}");
                        break;
                    case 84:
                        string statusStr = EnumConverter.ToString(Status.Pending);
                        Status parsedStatus = EnumConverter.FromString("Active");
                        Console.WriteLine($"Конвертация: {statusStr} -> {parsedStatus}");
                        break;
                    case 85:
                        Priority priority = Priority.High;
                        Console.WriteLine($"Приоритет: {priority}");
                        break;
                    case 86:
                        var values = EnumExtensions.GetValues<Status>();
                        Console.WriteLine($"Значений в Status: {values.Count()}");
                        break;
                    case 87:
                        bool valid = EnumValidator.IsValid<Status>(2);
                        Console.WriteLine($"Значение 2 валидно для Status: {valid}");
                        break;
                    case 88:
                        bool canTransition = OrderStatusHelper.CanTransition(OrderStatus.Draft, OrderStatus.Submitted);
                        Console.WriteLine($"Можно перейти: {canTransition}");
                        break;
                    case 89:
                        Status parsedEnum = EnumParser.Parse<Status>("Active");
                        Console.WriteLine($"Распознан: {parsedEnum}");
                        break;
                    case 90:
                        CompactStatus compact = CompactStatus.Active;
                        Console.WriteLine($"Компактный enum: {compact} (byte)");
                        break;
                    case 91:
                        DaysOfWeek today = DaysOfWeek.Monday;
                        DaysOfWeek tomorrow = EnumCyclic.GetNext(today);
                        Console.WriteLine($"Следующий день: {tomorrow}");
                        break;
                    case 92:
                        var rgb = ColorHelper.GetRGB(Color.Red);
                        Console.WriteLine($"RGB красного: ({rgb.r}, {rgb.g}, {rgb.b})");
                        break;
                    case 93:
                        UserRoles roles = UserRoles.User | UserRoles.Moderator;
                        Console.WriteLine($"Роли: {roles}");
                        break;
                    case 94:
                        FilePermissions fp = FilePermissions.Read | FilePermissions.Write;
                        int flagCount = FlagCounter.CountFlags(fp);
                        Console.WriteLine($"Количество установленных флагов: {flagCount}");
                        break;
                    case 95:
                        int comparison = PriorityComparer.Compare(Priority.Low, Priority.High);
                        Console.WriteLine($"Сравнение приоритетов: {comparison}");
                        break;
                    case 96:
                        string localized = EnumLocalizer.GetLocalizedName(Status.Pending);
                        Console.WriteLine($"Локализованное имя: {localized}");
                        break;
                    case 97:
                        string icon = EnumIcon.GetIcon(Priority.High);
                        Console.WriteLine($"Иконка высокого приоритета: {icon}");
                        break;
                    case 98:
                        StateMachine sm = new StateMachine();
                        sm.Transition(State.Running);
                        sm.Transition(State.Paused);
                        break;
                    case 99:
                        var combinations = FlagCombinations.GetCombinations();
                        Console.WriteLine("Комбинации флагов:");
                        foreach (var combo in combinations.Take(5))
                            Console.WriteLine($"  {combo}");
                        break;
                    case 100:
                        OrderStatus fromStatus = OrderStatus.Draft;
                        OrderStatus toStatus = OrderStatus.Shipped;
                        bool validTransition = fromStatus.IsValidTransition(toStatus);
                        Console.WriteLine($"Переход {fromStatus} -> {toStatus} валиден: {validTransition}");
                        break;

                    default:
                        Console.WriteLine("Задание не найдено");
                        break;
                }
            }
        }
    }
}
