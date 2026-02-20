namespace AssignmentDay08
{
    class Bike : IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Start The Bike Engine");
        }

        public void StopEngine()
        {
            Console.WriteLine("Turn Off The Bike Engine");
        }
    }

}
