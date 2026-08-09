namespace Assigment_Session3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q01
            //QA:
            //Q: What is the difference between Method Overloading and Method Overriding?

            /*Ans
             * 
             * Overloding=> .you use same name but chang (count, typ , order) *return type never part of it*
             *              .not inheritance required
             *              .static Compile-time (static polymorphism)
             *              
             * Overriding=> . you use same name and same pramters dont chang any thing (just extend)
             *              . inheritance required
             *              . Runtime (dynamic polymorphism)
             * 
             */


            //QB:
            //Q: What is the difference between Static Binding and Dynamic Binding?

            /*Ans

             * Static Binding=> .resolved	At compile time
                                .performs it	The compiler
                                .Decided by	The reference type
                                .Keywords	new — or nothing at all
                                .Used with	Method Overloading, Method Hiding, non-virtual methods, static methods
                                .Flexibility	Less flexible — one fixed target
                                .Performance	Faster — the target is fixed early

             * Dynamic Binding=> .resolved	At run time
                                 .performs it	The CLR
                                 .Decided by	The actual object in memory
                                 .Keywords	virtual + override
                                 .Used with	Method Overriding, abstract methods, interface methods
                                 .Flexibility	More flexible — enables polymorphism
                                 .Performance	Slightly slower — a lookup per call
            */
            #endregion

            #region Q02
            //QA
            //Q: What is the purpose of the sealed keyword when applied to a class?

            /*Ans:
             * No other class can inherit from this class.
             */
          //============================================================================
            //QB
            //Q: What is the difference between a sealed class and a sealed method?

            /*Ans:
             * With a class: Using sealed prevents other classes from inheriting from that class
             * With a method or property: Using sealed prevents that method or property from being overridden in a derived class
             */
         //=====================================================================================
            //QC
            //Q: Can a sealed method be overridden? Why?

            /*Ans:
             * Normally, a sealed method or property cannot be overridden because the purpose of sealed is to prevent further overriding in derived classes.
             * However, if you use the (new) keyword with that method or property, you can hide the inherited member. This is called method hiding not overriding.
             */
            #endregion
            #endregion
        }
    }
}
