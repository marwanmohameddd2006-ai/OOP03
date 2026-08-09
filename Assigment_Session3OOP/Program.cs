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
            #endregion
        }
    }
}
