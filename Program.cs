namespace AdvancedCSharpTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var container = new Container<int>();
            container.Add(10);
            container.Add(20);
            Console.WriteLine($"Container[1]: {container.Get(1)}");

            var pair = new Pair<string, int>("Age", 25);
            Console.WriteLine($"Pair: {pair.Key} = {pair.Value}");

            int a = 5, b = 10;
            Swap(ref a, ref b);
            Console.WriteLine($"After Swap: a={a}, b={b}");

            int max = FindMax(new[] { 3, 9, 2, 15, 7 });
            Console.WriteLine($"FindMax: {max}");

            var safeList = new SafeList<string>();
            safeList.Add("Hello");
            Console.WriteLine($"SafeList[0]: {safeList.Get(0)}");
            Console.WriteLine($"SafeList[99] (default): {safeList.Get(99) ?? "null"}");

            Counter<int>.Count = 5;
            Counter<string>.Count = 99;
            Console.WriteLine($"Static Counter<int>: {Counter<int>.Count}, Counter<string>: {Counter<string>.Count}");
        }

        // task 1
        // Generic Class: A class that takes a type parameter <T> specified at usage time.
        // Why use generics?
        // 1. Type Safety (catches errors at compile time).
        // 2. No Boxing/Unboxing (better performance).
        // 3. Code Reusability (write once, use with any type).

        // task 2
        public class Container<T>
        {
            private readonly List<T> _items = new();

            public void Add(T item) => _items.Add(item);

            public T Get(int index) => _items[index];
        }

        // task 3
        public class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }

            public Pair(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }

        // task 4
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        // task 5
        public static T FindMax<T>(IEnumerable<T> items) where T : IComparable<T>
        {
            using var enumerator = items.GetEnumerator();
            if (!enumerator.MoveNext())
                throw new InvalidOperationException("Sequence is empty.");

            T max = enumerator.Current;
            while (enumerator.MoveNext())
            {
                if (enumerator.Current.CompareTo(max) > 0)
                    max = enumerator.Current;
            }
            return max;
        }

        // task 6
        public interface IRepository<T>
        {
            void Add(T entity);
            T? GetById(int id);
            IEnumerable<T> GetAll();
            void Delete(T entity);
        }

        // task 7
        public class ValueBox<T> where T : struct
        {
            public T Value { get; set; }
        }

        // task 8
        public class ReferenceBox<T> where T : class
        {
            public T? Value { get; set; }
        }

        // task 9
        public class Factory<T> where T : new()
        {
            public T Create() => new T();
        }

        // task 10
        public class Logger<T> where T : IDisposable
        {
            public void DisposeItem(T item) => item.Dispose();
        }

        // task 11
        public class Animal
        {
            public string Name { get; set; } = "";
        }

        public class Shelter<T> where T : Animal
        {
            public void PrintName(T animal) => Console.WriteLine(animal.Name);
        }

        // task 12
        public class Repository<T> where T : class, IRepository<T>, new()
        {
            public T CreateNew() => new T();
        }

        // task 13
        // 'default' keyword: Returns the default value for type T:
        // - null for reference types
        // - 0 / false / zeroed struct for value types.

        // task 14
        public class SafeList<T>
        {
            private readonly List<T> _items = new();

            public void Add(T item) => _items.Add(item);

            public T? Get(int index)
            {
                if (index < 0 || index >= _items.Count)
                    return default;

                return _items[index];
            }
        }

        // task 15
        public interface IProducer<out T>
        {
            T Produce();
        }

        // task 16
        public interface IConsumer<in T>
        {
            void Consume(T item);
        }

        // task 17
        // - Covariance (out): Derived -> Base (output / return types), e.g., IEnumerable<T>, Func<out TResult>
        // - Contravariance (in): Base -> Derived (input / parameters), e.g., IComparer<T>, Action<in T>

        // task 18
        public class Counter<T>
        {
            public static int Count { get; set; }
        }
    }
}
