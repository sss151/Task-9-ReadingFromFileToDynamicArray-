using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.RegularExpressions;

namespace task9
{
    public class MyArrayList<T>
    {
        private T[] elementData; 
        private int size; 

        public MyArrayList()
        {
            elementData = new T[10];
            size = 0;
        }

        public MyArrayList(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            elementData = new T[a.Length];
            Array.Copy(a, elementData, a.Length);
            size = a.Length;
        }

        public MyArrayList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Емкость не может быть отрицательной");

            elementData = new T[capacity];
            size = 0;
        }

        // 4) Добавление элемента в конец
        public void Add(T e)
        {
            if (size == elementData.Length)
            {
                int newCapacity = (int)(elementData.Length * 1.5) + 1;
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, size);
                elementData = newArray;
            }

            elementData[size] = e;
            size++;
        }

        // 5) Добавление массива элементов
        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            foreach (T item in a)
            {
                Add(item);
            }
        }

        // 6) Очистка массива
        public void Clear()
        {
            for (int i = 0; i < size; i++)
            {
                elementData[i] = default(T);
            }
            size = 0;
        }

        // 7) Проверка наличия элемента
        public bool Contains(object o)
        {
            return IndexOf(o) >= 0;
        }

        // 8) Проверка наличия всех элементов массива
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            foreach (T item in a)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }

        // 9) Проверка на пустоту
        public bool IsEmpty()
        {
            return size == 0;
        }

        // 10) Удаление элемента по значению
        public bool Remove(object o)
        {
            int index = IndexOf(o);
            if (index >= 0)
            {
                Remove(index);
                return true;
            }
            return false;
        }

        // 11) Удаление всех указанных элементов
        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            foreach (T item in a)
            {
                while (Remove(item)) { }
            }
        }

        // 12) Оставить только указанные элементы
        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            for (int i = size - 1; i >= 0; i--)
            {
                bool found = false;
                foreach (T item in a)
                {
                    if (Equals(item, elementData[i]))
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    Remove(i);
                }
            }
        }

        // 13) Получение размера массива
        public int Size()
        {
            return size;
        }

        // 14) Преобразование в массив
        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(elementData, result, size);
            return result;
        }

        // 15) Преобразование в массив с указанием массива
        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < size)
            {
                return ToArray();
            }

            Array.Copy(elementData, a, size);

            if (a.Length > size)
            {
                a[size] = default(T);
            }

            return a;
        }

        // 16) Добавление элемента по индексу
        public void Add(int index, T e)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

            if (size == elementData.Length)
            {
                int newCapacity = (int)(elementData.Length * 1.5) + 1;
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, size);
                elementData = newArray;
            }

            for (int i = size; i > index; i--)
            {
                elementData[i] = elementData[i - 1];
            }

            elementData[index] = e;
            size++;
        }

        // 17) Добавление массива элементов по индексу
        public void AddAll(int index, T[] a)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

            if (a == null)
                throw new ArgumentNullException(nameof(a), "Массив не может быть null");

            for (int i = 0; i < a.Length; i++)
            {
                Add(index + i, a[i]);
            }
        }

        // 18) Получение элемента по индексу
        public T Get(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

            return elementData[index];
        }

        // 19) Поиск первого вхождения элемента
        public int IndexOf(object o)
        {
            for (int i = 0; i < size; i++)
            {
                if (Equals(elementData[i], o))
                    return i;
            }
            return -1;
        }

        // 20) Поиск последнего вхождения элемента
        public int LastIndexOf(object o)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                if (Equals(elementData[i], o))
                    return i;
            }
            return -1;
        }

        // 21) Удаление элемента по индексу 
        public T Remove(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

            T removedElement = elementData[index];

            for (int i = index; i < size - 1; i++)
            {
                elementData[i] = elementData[i + 1];
            }

            elementData[size - 1] = default(T);
            size--;

            return removedElement;
        }

        // 22) Замена элемента по индексу
        public T Set(int index, T e)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне диапазона");

            T oldElement = elementData[index];
            elementData[index] = e;
            return oldElement;
        }

        // 23) Получение подсписка
        public MyArrayList<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > size || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Некорректный диапазон индексов");

            MyArrayList<T> subList = new MyArrayList<T>(toIndex - fromIndex);

            for (int i = fromIndex; i < toIndex; i++)
            {
                subList.Add(elementData[i]);
            }

            return subList;
        }

        private bool Equals(T x, object y)
        {
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;
            return x.Equals(y);
        }

        public void Print()
        {
            Console.Write("[");
            for (int i = 0; i < size; i++)
            {
                Console.Write(elementData[i]);
                if (i < size - 1)
                    Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }

    // Задача 9
    public class TagProcessor
    {
        public static bool IsValidTag(string tag)
        {
            if (tag.Length < 3) return false;

            char firstChar = tag[1];
            int startIndex = 1;

            if (firstChar == '/')
            {
                if (tag.Length < 4) return false; 
                firstChar = tag[2];
                startIndex = 2;
            }

            if (!char.IsLetter(firstChar))
                return false;

            for (int i = startIndex + 1; i < tag.Length - 1; i++)
            {
                char c = tag[i];
                if (!char.IsLetterOrDigit(c))
                    return false;
            }

            return true;
        }


        public static string NormalizeTag(string tag)
        {

            string content = tag.Substring(1, tag.Length - 2);

            if (content.StartsWith("/"))
                content = content.Substring(1);

            return content.ToLower();
        }

        public static bool ContainsTag(MyArrayList<string> tagsList, string normalizedTag)
        {
            for (int i = 0; i < tagsList.Size(); i++)
            {
                string currentTag = tagsList.Get(i);
                string currentNormalized = NormalizeTag(currentTag);

                if (currentNormalized == normalizedTag)
                    return true;
            }
            return false;
        }

        public static MyArrayList<string> ExtractTagsFromFile(string filename)
        {
            MyArrayList<string> tagsList = new MyArrayList<string>();

            try
            {

                string[] lines = File.ReadAllLines(filename);

                Regex tagRegex = new Regex(@"<[^>]+>");

                foreach (string line in lines)
                {
                    MatchCollection matches = tagRegex.Matches(line);

                    foreach (Match match in matches)
                    {
                        string tag = match.Value;

                        if (IsValidTag(tag))
                        {
                            string normalizedTag = NormalizeTag(tag);

                            if (!ContainsTag(tagsList, normalizedTag))
                            {
                                tagsList.Add(tag); 
                            }
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл {filename} не найден!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            }

            return tagsList;
        }

        // Сохранение тегов в файл
        public static void SaveTagsToFile(string filename, MyArrayList<string> tagsList)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    for (int i = 0; i < tagsList.Size(); i++)
                    {
                        writer.WriteLine(tagsList.Get(i));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Тестирование MyArrayList ===");
            TestMyArrayList();

            Console.WriteLine("\n=== Решение задачи 9: Извлечение тегов из файла ===");
            ProcessTags();
        }

        static void TestMyArrayList()
        {
            try
            {
                // Тестирование функциональности
                MyArrayList<int> list = new MyArrayList<int>();

                Console.WriteLine("Создаем пустой список:");
                list.Print();
                Console.WriteLine($"Пустой ли список? {list.IsEmpty()}");

                Console.WriteLine("\nДобавляем элементы 5, 10, 15, 20:");
                list.Add(5);
                list.Add(10);
                list.Add(15);
                list.Add(20);
                list.Print();

                Console.WriteLine($"\nРазмер списка: {list.Size()}");
                Console.WriteLine($"Содержит 10? {list.Contains(10)}");
                Console.WriteLine($"Содержит 25? {list.Contains(25)}");

                Console.WriteLine("\nДобавляем 99 на позицию 1:");
                list.Add(1, 99);
                list.Print();

                Console.WriteLine("\nУдаляем элемент 10:");
                list.Remove(10);
                list.Print();

                Console.WriteLine($"\nЭлемент на позиции 2: {list.Get(2)}");

                Console.WriteLine("\nУдаляем элемент по индексу 1:");
                int removed = list.Remove(1);
                Console.WriteLine($"Удаленный элемент: {removed}");
                list.Print();

                Console.WriteLine("\nСоздаем подсписок от 1 до 3:");
                MyArrayList<int> subList = list.SubList(1, 3);
                subList.Print();

                Console.WriteLine("\nЗаменяем элемент на позиции 0 на 100:");
                list.Set(0, 100);
                list.Print();

                Console.WriteLine($"\nИндекс элемента 15: {list.IndexOf(15)}");
                Console.WriteLine($"Последний индекс элемента 15: {list.LastIndexOf(15)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }

        static void ProcessTags()
        {
            // Извлекаем теги из файла
            MyArrayList<string> tags = TagProcessor.ExtractTagsFromFile("input.txt");

            // Выводим результат
            Console.WriteLine("Найденные уникальные теги:");
            if (tags.IsEmpty())
            {
                Console.WriteLine("Теги не найдены или файл пуст.");
            }
            else
            {
                for (int i = 0; i < tags.Size(); i++)
                {
                    Console.WriteLine(tags.Get(i));
                }
            }

            // Сохраняем результат в файл
            TagProcessor.SaveTagsToFile("output.txt", tags);
            Console.WriteLine($"\nРезультат сохранен в файл output.txt");
            Console.WriteLine($"Всего уникальных тегов: {tags.Size()}");
        }
    }
}