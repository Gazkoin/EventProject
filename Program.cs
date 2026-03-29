using System;
using System.Linq;
using System.Collections.Generic;

// класс, который должен передавать информацию о событии. 
public class MyEventArgs : EventArgs
{
    public int Value { get; }
    public List<Person> SortedPeople { get; }

    public MyEventArgs(int value, List<Person> sortedPeople)
    {
        Value = value;
        SortedPeople = sortedPeople ?? new List<Person>();
    }
}

// Класс-Издатель 
public class PersonSorted
{
    private List<Person> people = new List<Person>
    {
        new Person() { Name = "Анна" },
        new Person() { Name = "Андрей" },
        new Person() { Name = "Дима" },
        new Person() { Name = "Миша" },
        new Person() { Name = "Евгений" }
    };

    // Событие
    public event EventHandler<MyEventArgs> ListSorted;

    // Основной метод
    public void PeopleSort(int value)
    {
        List<Person> sortedList;

        if (value == 1)
        {
            sortedList = people.OrderBy(p => p.Name).ToList();
        }
        else if (value == 2)
        {
            sortedList = people.OrderByDescending(p => p.Name).ToList();
        }
        else
        {
            Console.WriteLine("Некорректное значение");
            return;
        }

        // Обновляем основной список 
        people = sortedList;

        // Вызываем событие и передаём информацию
        ListSorted?.Invoke(this, new MyEventArgs(value, sortedList));
    }
       
}

public class Person
{
    public string Name { get; set; }
}

public class ListDisplayer
{
    // Метод-обработчик события
    public void OnListSorted(object sender, MyEventArgs e)
    {
        Console.WriteLine($"\nСортировка выполнена! Выбрано направление: {e.Value}");

        if (e.Value == 1)
            Console.WriteLine("Результат (А → Я):");
        else
            Console.WriteLine("Результат (Я → А):");

        // Выводим список, который пришёл в EventArgs
        foreach (var person in e.SortedPeople)
        {
            Console.WriteLine(person.Name);
        }

        Console.WriteLine("------------------------");
    }
}

public class MyException : Exception
{
    public MyException(string _exceptionMessage) : base(_exceptionMessage) { }

}

class Program
{
    static void Main()
    {
        PersonSorted personSorted = new PersonSorted();
        ListDisplayer listDisplayer = new ListDisplayer();

        personSorted.ListSorted += listDisplayer.OnListSorted;

        string input = Console.ReadLine();

        try
        {
            int value = Int32.Parse(input);
            personSorted.PeopleSort(value);
        }
        catch (FormatException)
        {
            throw new MyException("Ошибка: введите цифру 1 или 2");
        }
        catch (OverflowException)
        {
            throw new MyException("Слишком большое число. Введите 1 или 2.");
        }
        catch (ArgumentNullException)
        {
            throw new MyException("Значение не может быть null.");
        }
        catch (Exception ex)
        {
            throw new MyException("Произошла ошибка: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Попытка обработки ввода завершена.");
        }

        Console.ReadKey();
    }
}
