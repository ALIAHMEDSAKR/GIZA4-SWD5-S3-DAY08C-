namespace AssignmentDay08
{

    //Explicit implementation solves this by attaching the interface name directly to the method signature
    // It separates the logic: You can write completely different code for IDog.Bite() and IHuman.Bite().
    //It hides the method

    // 1. The Interface
    public interface IWalkable
    {
        void Walk();
    }

    // 2. The Class
    public class Robot : IWalkable
    {
        // The Robot's OWN public method. 
        // This is what happens when you treat the object purely as a Robot.
        public void Walk()
        {
            Console.WriteLine("Robot is moving its mechanical treads. (Class Method)");
        }

        // 3. EXPLICIT INTERFACE IMPLEMENTATION
        // Notice there is NO access modifier (like public or private) here.
        // It is explicitly tied to IWalkable.
        void IWalkable.Walk()
        {
            Console.WriteLine("Robot is simulating human steps to pass the IWalkable test. (Interface Method)");
        }
    }
}


