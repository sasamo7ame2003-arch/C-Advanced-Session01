using System.ComponentModel;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //Q1: What is a generic class? Why use generics?
            //Generic Class is a class that can work with different data types using a type parameter
            //We use Generics to achieve code reusability and type safety.
            #endregion

            #region Question2
            ////Q2: Write a generic class Container<T> with Add and Get  methods
            //Container<int> obj = new Container<int>();

            //obj.Add(100);

            //Console.WriteLine(obj.Get());


            #endregion

            #region Question3

            //Q3:What are multiple type parameters? Write Pair<TKey,TValue >.


            //A generic class can have more than one type parameter
            // Pair<int, string> obj = new Pair<int, string>(23,"mostafa");

            //Console.WriteLine(obj.Key);
            // Console.WriteLine(obj.Value);
            #endregion

            #region Question4
            //Q4: What is a generic method? Write Swap<T> method.


            ////A Method can be generic even if the class is not generic
            //int x = 10;
            //int y = 20;
            //Console.WriteLine(x);
            //Console.WriteLine(y);

            //Console.WriteLine();

            //Pair.Swap(ref  x, ref y);

            //Console.WriteLine($"After  =>  {x}");

            //Console.WriteLine($"After  =>  {y}");
            #endregion

            #region Question5

            //Q5: Write a generic method FindMax<T> that finds maximum value


            //int[] numbers = { 10, 30, 50, 70, 100 };



            //Console.WriteLine(Pair.FindMax(numbers));

            #endregion

            #region Question6

            //A generic interface is an interface that uses a type parameter (T), allowing it to work with different data types.
            //IRepository<Pair> repository1= new Container();


            //repository1.Add(new Pair(1, "Iphone", 80000m);

            //repository1.Add(new Pair(2, "Iphone", 50000m);
            //Console.WriteLine(repository1.GetAll().Count());
            #endregion


            #region Question7

            //Q7: What is the 'struct' constraint? Write an example.

            //The struct constraint specifies that the generic type parameter must be a value type, such as int


            //Container container = new Container
            //{
            //    Id = 1,
            //    Name = "Iphone"
            //};

            //Pair<Container> obj = new Pair<Container>(container);

            //Console.WriteLine(obj.Value.Id);
            //Console.WriteLine(obj.Value.Name);
            #endregion


            #region Question8

            //Q8: What is the class constraint? Write an example.
            //The class constraint specifies that the generic type T must be a reference type, such as a class or string.

            //Pair<string> obj = new Pair<string>("Mostafa");

            //Console.WriteLine(obj.Value);
            #endregion


            #region Question9
            //Q9: What is the new() constraint? Write an example.
            //The new() constraint specifies that the generic type T must have a public parameterless constructor (constructor without parameters

            //Pair<Container> obj = new Pair<Container>();

            //Container container = obj.Create();


            //container.Name = "Iphone";


            //Console.WriteLine(container.Name);

            #endregion

            #region Question10
            //Q10: What is the interface constraint? Write an example.

            //Container container = new Container
            //{
            //    Id = 1,
            //    Name = "Iphone"
            //};

            //Pair<Container> obj = new Pair<Container>();

            //obj.Display(container);

            #endregion


            #region Question11

            //Q11: What is the base class constraint? Write an example.
            // The base class constraint specifies that the generic type T must inherit from a specific base class

            //Container container = new Container
            //{
            //    Id = 2,
            //    Name = "Iphone 18 pro max"
            //};

            //Pair<Container> obj = new Pair<Container>(container);

            //Console.WriteLine(obj.Value.Id);
            //Console.WriteLine(obj.Value.Name);
            #endregion
            #region Question12 

            //Q12: How do you apply multiple constraints? Write an example.
            //You can apply multiple constraints to a generic type using where followed by the constraints separated by commas
            //Container container = new Container
            //{
            //    Id =3,
            //    Name = "Iphone 18 pro max"
            //};

            //Pair<Container> obj = new Pair<Container>(container);

            //Console.WriteLine(obj.Value.Id);
            //Console.WriteLine(obj.Value.Name);
            #endregion
            #region Question13
            //Q13: What does the default keyword do in generics?
            //The default keyword returns the default value of a generic type t
            //Pair<int> obj1 = new Pair<int>();
            //Pair<string> obj2 = new Pair<string>();

            //Console.WriteLine(obj1.Value);
            //Console.WriteLine(obj2.Value == null);
            #endregion
            #region Question14
            //SafeList<int> numbers = new SafeList<int>();

            //numbers.Add(10);
            //numbers.Add(20);
            //numbers.Add(30);

            //Console.WriteLine(numbers.GetItem(1)); 
            //Console.WriteLine(numbers.GetItem(5)); 
            //Console.WriteLine(numbers.GetItem(-1)); 
            #endregion
            #region Question15
            //Q15: What is covariance? Explain the 'out' keyword.
            //Covariance allows you to use a more derived type (child class) instead of a less derived type (parent class) when working with generic interfaces or delegate
            //IRepository<Dog> dogRepo = new DogRepository();

            //IRepository<Animal> animalRepo = dogRepo;

            //Console.WriteLine(animalRepo.GetItem().GetType().Name);

            #endregion
            #region Question16
            //Q16: What is contravariance? Explain the 'in' keyword
            //Contravariance allows using a less derived type (Parent) instead of a more derived type (Child).
            //The in keyword allows a generic type parameter to be used only as an input parameter, not as a return type.
            //    public interface IRepository<in T>
            //{
            //    void Add(T item);
            //}
            #endregion
            #region Question17
            //Q17: What is the difference between covariance and
            //contravariance ?

            //Covariance(out): Allows using a Child type instead of a Parent type. Used for output(return types).
            //Contravariance(in): Allows using a Parent type instead of a Child type. Used for input(parameters).
            #endregion
            #region Question18
            //Static members in generic types have a separate copy for each closed generic type.
            //Container<int>.Count = 5;
            //Container<string>.Count = 10;

            //Console.WriteLine(Container<int>.Count);
            //Console.WriteLine(Container<string>.Count);
            #endregion
            #region Question19
            //Q19: How can you inherit from a generic class?

            //You can inherit from a generic class by specifying the data type in the derived class declaration.
            #endregion
            

          
        }
    }

}
      
  