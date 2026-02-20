namespace AssignmentDay08
{
    //Question: How do default interface implementations affect backward compatibility in C#? 
    /*
     Default interface methods (introduced in C# 8.0) were created specifically to solve the backward compatibility problem of evolving APIs.

        Before C# 8.0, an interface was a rigid, unbreakable contract. If you published an ILogger interface in a library, and 500 different applications implemented it, you could never add a new method to ILogger. If you did, the moment those 500 applications updated to your new library version, their code would break because their classes were missing the new required method.

        Default implementations fix this. By providing a fallback body inside the interface itself, you can safely add new methods to existing interfaces.

        If the implementing class ignores the new method, the compiler silently uses the interface's default logic. No broken code.

        If the implementing class wants custom behavior, it overrides the method.
     */
    interface ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Log : " + message);
        }
    }
}


