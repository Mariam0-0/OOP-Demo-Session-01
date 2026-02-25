namespace OOP_Demo_Session_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Custom Data Types
            // Main types:
            // 1- Struct
            // 2- Enum
            // 3- Class
            // 4- Interface
            // 5- Record ==> New C# 9
            // 6- Delegate ==> New 



            #region Namespaces

            // Access modifiers allowed inside namespace ==> internal, public
            // Default ==> internal
            // namespace cannot have access modifiers

            // Can write inside namespace:
            // 1- Struct
            // 2- Enum
            // 3- Class
            // 4- Interface
            // 5- Record ==> New C# 9
            // 6- Delegate ==> New 

            // Cannot write inside namespace
            // Mathod, property, field, constructor, destructor, indexer, event

            #endregion

            #region Class

            // Can write inside class:
            // 1- Method
            // 2- fields
            // 3- constructors
            // 4- property
            // 5- indexer
            // 6- event


            // default access modifier for class ==> internal

            // Allowed access modifiers inside class ==> all

            // by default class members access modifier ==> private

            #endregion

            #region Struct
            // same types as class are allowed

            // default access modifier for struct ==> internal

            // default access modifiers for members ==> private

            // access modifiers allowed inside struct ==> public, private, internal

            #endregion

            #region Enum
            // access modifiers allowed is public by default and cannot be changed

            #endregion

            #region Interface

            // only has method signatures without implementation 

            // can write inside interface ==> method signatures, property signatures, events, indexers

            // default access modifiers for interface members by default ==> public


            #endregion

            #region Record

            // same as class but smaller and less features
            // and faster

            // record struct ==> C# 10+
            #endregion

            #endregion


            //////////////////

            #region Class
            // reference type

            //Student s1;

            //s1 = new Student();

            #endregion

            #region Constructors
            // called when 'new' is called in initialization

            // empty parameterless constructor is made by default

            // once you define a new constructor the default one will not be created

            //Student s2 = new Student("Ahmed", 20);

            //Student s1 = new Student("Mariam", 20);
            //Student s2 = s1;

            //Console.WriteLine($"Student 01: {s1.Name} - {s1.Age}");
            //Console.WriteLine($"Student 02: {s2.Name} - {s2.Age}");

            //s1.Age = 21;
            //Console.WriteLine($"Student 01: {s1.Name} - {s1.Age}");
            //Console.WriteLine($"Student 02: {s2.Name} - {s2.Age}");



            #endregion

            #region Struct
            //Point p1 = new Point(); // default CTOR still exist

            //Point p1 = new Point(3, 4);
            //Console.WriteLine(p1);
            //Console.WriteLine(p1.DistanceFromOrigin);

            //Point p2 = new Point();
            //Console.WriteLine(p2);

            //Point p3 = new() { X = 10, Y = 0 };

            //Point p4 = new(10, 20);
            //Point p5 = p4;

            //Console.WriteLine(p4);
            //Console.WriteLine(p5);

            //p5.X = 100;
            //Console.WriteLine(p4);
            //Console.WriteLine(p5);

            // struct is a value type not reference type


            #endregion

            #region Access Modifiers

            // - Private
            // - Internal
            // - Public
            // - Protected
            // - Private protected
            // - Protected internal

            // Private ==> accessibility only in class that it belongs to
            // Internal ==> accessed in same solution
            // Public ==> accessed anywhere

            #endregion
        }
    }
}
