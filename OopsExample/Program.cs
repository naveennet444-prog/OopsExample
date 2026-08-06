using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample
{
    internal class Program
    {
        /* Oops Means Object Oriented Programming System. Oops is an approach which is used to design computer program by using class and object. 
         * A programming language which will support following principle‟s 
                     1. Encapsulation 
                     2. Abstraction 
                     3. Inheritance 
                     4. Polymorphism 
          then particular programming language will be called as object oriented programming language. 

        Class : It is a collection of Varriables and methods.Class is a logical representation, no memory will allocate for the class members at the time of defining the class.
               Syntax : <AccessModifier> class <ClassName>
                       {
                          Variables/data members//state;
                          Method/Member Function/behavior;
                       }
           Variable: variable is representing a value. In C#.Net variables can be classified into three types 
                     1) Local variable - A variable which is declared with in a method. This Variable having  access only within that method.
                     2) Instance variable/Non static variable - A variable which is declared within the class and outside the method.Here Instance is nothing but object.We have to access instance variables with the help of object. 
                     3) Static variable - A variable which is declared inside the class and outside the method by using static keyword.We can a ccess this static variable with the help of class name.
           Method: Method is a member of a class which will have some behaviour or functionality.
                  Syntax :<Access modifier><return type> (<type><arg1,<type><arg2>) 
                          { 
                             //functionality 
                          }
                  According to the parameters methods are classified into two types  
                  1) Parameter less method ():-According to the requirement if we don't want to pass any value to this method then it is called Parameter less method.
                  2) Parameterized method ():-According to the requirement if we want to pass any value to this method then it is called Parameterized method.
           According to the return types, methods are classified into two types: 
               1. Void method - it will not return any value.
               2. Non void method.it will return some value.expect void all return types will return some value.
          Mainly methods are classified into two types  
         1. Instance/non static method - Instance method,we have to access with the help of object.
         2. Static method - Static method,we have to access with the class name.

        Memory allocation: 
         No memory will be allocated for class. 
         No memory will be allocated for method. 
         Memory will be allocated for variables. 
         When the object is created,memory will be allocated for instance variable. 
         When the object is destroyed,memory will be deallocated for instance variable. 
         In dot net,object can be destroyed in two ways: 
          a) By garbage collector. 
             b) By programmer. 
         As a part of method execution,memory will be allocated for local variables and memory will be destroyed for local variables when the method execution is x`x  completed. 

        Object : An object is a instance of a class.To access instance method of a class,we require object.
        Syntax to create object: <ClassName> <ObjectName> = new <<ClassName()>;
                  New is a keyword, it will allocate the memory for instance variables of a class at the time of creating object.
        Syntax to access instance variables: <Object name>.<instance variable>; 
        Syntax to access instance methods: <Object name>.<method name()>;  */


        static void Main(string[] args)
        {
            Console.WriteLine("Hello");
            Console.WriteLine("Welcome");
            Oops obj1 = new Oops();
            obj1.Meth1();

            int IntResult = obj1.Meth2(100, 200);
            Console.WriteLine(IntResult);

            string StrResult = obj1.Meth3("Naveen", "Nani");
            Console.WriteLine(StrResult);

            double DouResult = obj1.Meth4(1.87,1236.55);
            Console.WriteLine(DouResult);

            bool Result = obj1.Meth5(4, 2);
            Console.WriteLine(Result);

            Console.WriteLine("End");
            Console.ReadLine();
        }
    }
}
