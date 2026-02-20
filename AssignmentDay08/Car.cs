namespace AssignmentDay08
{
    class Car : IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Start The Car Engine");
        }

        public void StopEngine()
        {
            Console.WriteLine("Turn Off The Car Engine");
        }
    }

}
