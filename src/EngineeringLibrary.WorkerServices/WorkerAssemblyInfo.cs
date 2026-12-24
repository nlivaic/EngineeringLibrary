using System.Reflection;


namespace EngineeringLibrary.WorkerServices
{
    public static class WorkerAssemblyInfo
    {
        public static Assembly Value { get; } = typeof(WorkerAssemblyInfo).Assembly;
        public static string ServiceName { get; } = "EngineeringLibrary";
    }
}
