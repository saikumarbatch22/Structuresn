using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structuresn
{
    /*
     * Structure is value type when we create an object for structure
     * it will be allocated into stack memory.
     * To define structure we have to use struct keyword.
     * structure is a collection of members like varibales,
     * properties,constructors ,methods and so on...
     * syntax:
     * <access modifiers> struct <structurename>
     * {
     * members
     * }
     * DEfault access modifier of structure is internal.
     * default access modifier of structure members will be private.
     * we can create an object for structure without using new keyword
     * only when the structure doest not have any instance varibales.
     * we cannot define explicit parametersless constructor with in the structure.
     * we cannot initalize instance varibales of a structure by using instance field
     * initializes for this we have to go for either parameterized constructor 
     * or property.
     * structure can contain static members.
     * we cannot have static structure, we can not have abstract structure,we
     * cannot have sealed structure.
     * but we can have partial structuer and generic structure.
     * structure will not support inheritance due to the reason
     * using structure we cannot implement override but we can implement
     * function overloading.
     * Access modifier of structure and structure members can not be protected
     * and protected internal.
     * 
     * Differeence between structure and class.
     *    class                                     structure
     *  1)class keyword                             1)struct keyword.
     *  2)object will be creating                   2)object will be creating with
     *  with in heap memory                             in stack memory.
     *  3)Instance initializers are allowed.        3)Instance initalizers not allowrd.
     *  4)To create object we should use            4)without using new operator 
     *  new keyword.                                 also we can create object.
     *  5)Explict default constructor              5)we cannot have explicit default c
     *  we can have.                                 constructor.
     *  6)we can have static class,                6)we cannot have static,abstract and sealed classes
     *  abstract class and sealed class
     *  7)class will supports inheritance          7)will not support inheritance.
     *  8)class will support function              8)will not support function overriding.
     *  overriding.
     *  9)access modifier of a class               9)Access modifier of a structure cannot be 
     *  and class member can be any file.           protected and protected internal
     *  10)class is reference type.                 10)Structure is value type.
     */

    struct Employee
    {
        int eno;
        string ename;
        static string compname;
        static Employee()
        {
            compname = "Infosys";
        }
        internal Employee(int eno, string ename)
        {
            this.eno = eno;
            this.ename = ename;
        }
        internal void Display()
        {
            Console.WriteLine("Employee number is " + eno);
            Console.WriteLine("Employee name is " +ename);
            Console.WriteLine("Company name is "+compname);
        }
}
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee(101, "Raj");
            e.Display();
        }
    }
}
