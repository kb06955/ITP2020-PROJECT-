namespace E_API.model.Entities
{
    public static class IdGenerator
    {
        public static string GenerateStudentNumber()
        {
            return "STU" + DateTime.Now.Ticks.ToString().Substring(10);
        }

        public static string GenerateStaffNumber()
        {
            return "STF" + DateTime.Now.Ticks.ToString().Substring(10);
        }

        public static string GenerateTaskId()
        {
            return "TSK" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
        }
    }
}
