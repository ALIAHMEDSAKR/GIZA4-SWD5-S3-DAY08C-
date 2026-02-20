namespace AssignmentDay08
{

    /*
  What is the key difference between encapsulation in structs and classes?
 In C#, the syntax and mechanisms for encapsulation (using private fields and public properties or methods) 
 are exactly the same for both structs and classes.
 The critical difference lies in how the encapsulated state behaves in memory when passed around:

 Mutation and Copying: Because structs are Value Types (living on the Stack), 
 passing a struct to a method or assigning it to a new variable creates a complete copy of the data.
 If you modify an encapsulated property on the copy, the original struct remains untouched. 
 Classes are Reference Types (living on the Heap),
 so modifying an encapsulated property on a copied reference alters the original object.

 Inheritance Restrictions: Structs do not support inheritance. Therefore,
 the protected access modifier (which encapsulates data so it is only visible to the class and its derived subclasses)
 is essentially meaningless and not allowed in structs.
  */

    //Question: what is abstraction as a guideline, what’s its relation with encapsulation?  
    /*
     In architecture, abstraction is about defining contracts (Interfaces or Abstract Classes). 
     It is a mental model. You are designing a system based on what objects do,
     entirely ignoring the messy reality of how they do it.

     The Guideline in Practice:
        Don't leak implementation details
        Decoupling
    The Relationship: Abstraction vs. Encapsulation
    
    If they both hide things, what is the difference?
    
    Abstraction hides Complexity. (Design Level)

    Encapsulation hides State. (Implementation Level)

    They work together as partners. Abstraction is the dashboard of a car (steering wheel, gas pedal).
    Encapsulation is the locked hood of the car (preventing you from manually twisting the engine's valves with a wrench).


     */
    struct Account
    {
        private int _accountId;
        private string _accountHolder;
        private decimal _balance;

        public Account(int accountId, string accountHolder, decimal initialBalance)
        {
            _accountId = accountId;
            _accountHolder = accountHolder;
            _balance = initialBalance >= 0 ? initialBalance : 0;
        }

        public int AccountId {
            get{ return _accountId; }
        }

        public string AccountHolder
        {
            get { return _accountHolder; }
        }

        public decimal Balance
        {
            get { return _balance; }
        }
    }
}


