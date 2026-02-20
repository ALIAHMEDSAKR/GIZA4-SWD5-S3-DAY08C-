namespace AssignmentDay08
{
    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Logger : " + message);
        }
    }
}


